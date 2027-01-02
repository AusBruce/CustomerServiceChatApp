import { HttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { firstValueFrom, of } from 'rxjs';
import { AccountService } from './_services/account.service';
import { BusyService } from './_services/busy.service';
import { ConfirmService } from './_services/confirm.service';
import { MessageService } from './_services/message.service';
import { appConfig } from './app.config';
import { TestErrorsComponent } from './errors/test-errors/test-errors.component';
import { HomeComponent } from './home/home.component';
import { MemberDetailComponent } from './members/member-detail/member-detail.component';
import { PhotoEditorComponent } from './members/photo-editor/photo-editor.component';
import { MessagesComponent } from './messages/messages.component';
import { NavComponent } from './nav/nav.component';
import { Notifications } from './notifications';
import { RegisterComponent } from './register/register.component';

describe('Legacy client contracts', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...appConfig.providers, provideHttpClientTesting()]
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('keeps the public route and refuses anonymous message navigation', async () => {
    const notice = spyOn(TestBed.inject(Notifications), 'error');
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/', HomeComponent);
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toContain('Find your match');
    await harness.navigateByUrl('/errors', TestErrorsComponent);
    expect(await TestBed.inject(Router).navigateByUrl('/messages')).toBeFalse();
    expect(TestBed.inject(Router).url).toBe('/errors');
    expect(notice).toHaveBeenCalledTimes(1);
  });

  it('renders reactive required feedback and clears it when the user edits the field', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    fixture.detectChanges();
    const field = fixture.nativeElement.querySelector('input[placeholder="Username"]') as HTMLInputElement;
    field.dispatchEvent(new Event('blur'));
    fixture.detectChanges();
    expect(field.classList.contains('is-invalid')).toBeTrue();
    expect(field.parentElement?.textContent).toContain('Please enter a Username');
    field.value = 'example';
    field.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(field.classList.contains('is-invalid')).toBeFalse();
    expect(field.parentElement?.textContent).not.toContain('Please enter a Username');
    expect(fixture.componentInstance.registerForm.get('username')?.value).toBe('example');
    expect(fixture.nativeElement.querySelector('button[type=submit]').disabled).toBeTrue();
  });

  it('queues only images for manual upload and emits the simulated response', () => {
    const fixture = TestBed.createComponent(PhotoEditorComponent);
    fixture.componentRef.setInput('member', { photos: [] });
    fixture.detectChanges();
    const editor = fixture.componentInstance;
    const uploader = editor.uploader!;
    uploader.addToQueue([
      new File(['text'], 'sample.txt', { type: 'text/plain' }),
      new File(['image'], 'sample.png', { type: 'image/png' })
    ]);
    fixture.detectChanges();
    expect(uploader.queue.length).toBe(1);
    expect(uploader.queue[0].withCredentials).toBeFalse();
    expect(uploader.isUploading).toBeFalse();
    expect(fixture.nativeElement.querySelector('tbody').textContent).toContain('sample.png');
    const changed = jasmine.createSpy('changed');
    editor.memberChange.subscribe(changed);
    const photo = { id: 42, url: 'assets/user.png', isMain: false };
    uploader.onSuccessItem(uploader.queue[0], JSON.stringify(photo), 200, {});
    expect(changed).toHaveBeenCalledOnceWith({ photos: [photo] });
  });

  it('renders the asynchronous inbox result and links to the sender thread', async () => {
    const fixture = TestBed.createComponent(MessagesComponent);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('h3').textContent).toContain('No messages');
    const request = TestBed.inject(HttpTestingController).expectOne(req =>
      req.method === 'GET' && req.url === 'api/messages' && req.params.get('Container') === 'Inbox');
    expect(request.request.params.get('pageNumber')).toBe('1');
    request.flush([{
      id: 42, content: 'Sample message', senderUsername: 'sample', messageSent: new Date().toISOString()
    }], { headers: { Pagination: JSON.stringify({ currentPage: 1, itemsPerPage: 5, totalItems: 6 }) } });
    await fixture.whenStable();
    fixture.detectChanges();
    // Flush NgModel's deferred write before paging. Timeago keeps a timer active.
    await Promise.resolve();
    const row = fixture.nativeElement.querySelector('tbody tr') as HTMLElement;
    expect(row.textContent).toContain('Sample message');
    const navigate = spyOn(TestBed.inject(Router), 'navigateByUrl').and.resolveTo(true);
    row.click();
    expect(navigate.calls.mostRecent().args[0].toString()).toBe('/members/sample?tab=Messages');
    const next = fixture.nativeElement.querySelector('pagination .pagination-next a') as HTMLElement;
    next.click();
    const second = TestBed.inject(HttpTestingController).expectOne(req =>
      req.url === 'api/messages' && req.params.get('pageNumber') === '2');
    await Promise.resolve();
    second.flush([]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('h3').textContent).toContain('No messages');
  });

  it('shows required login fields before posting and keeps the form on rejection', async () => {
    const notice = spyOn(TestBed.inject(Notifications), 'error');
    const navigate = spyOn(TestBed.inject(Router), 'navigateByUrl');
    const fixture = TestBed.createComponent(NavComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    const nav = fixture.nativeElement as HTMLElement;
    const submit = nav.querySelector<HTMLButtonElement>('button[type="submit"]')!;
    const http = TestBed.inject(HttpTestingController);
    submit.click();
    fixture.detectChanges();
    expect(nav.querySelectorAll('[role="alert"]').length).toBe(2);
    http.expectNone('api/account/login');

    const credentials = { username: 'example', password: crypto.randomUUID() };
    for (const [name, value] of Object.entries(credentials)) {
      const input = nav.querySelector<HTMLInputElement>(`input[name="${name}"]`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    }
    fixture.detectChanges();
    expect(nav.querySelectorAll('[role="alert"]').length).toBe(0);
    submit.click();
    const request = http.expectOne({ method: 'POST', url: 'api/account/login' });
    expect(Object.keys(request.request.body).sort()).toEqual(['password', 'username']);
    expect(request.request.body.username === credentials.username).toBeTrue();
    expect(request.request.body.password === credentials.password).toBeTrue();
    expect(request.request.headers.has('Authorization')).toBeFalse();
    request.flush('Invalid login', { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();
    expect(notice.calls.allArgs()).toEqual([['Unauthorised', 401], ['Invalid login']]);
    for (const body of [null, { status: 401, title: 'Unauthorized' }, '   ']) {
      notice.calls.reset();
      submit.click();
      http.expectOne({ method: 'POST', url: 'api/account/login' })
        .flush(body, { status: 401, statusText: 'Unauthorized' });
      fixture.detectChanges();
      expect(notice).toHaveBeenCalledOnceWith('Unauthorised', 401);
    }
    expect(navigate).not.toHaveBeenCalled();
    expect(nav.querySelector('form')).not.toBeNull();
    expect(TestBed.inject(AccountService).currentUser()).toBeNull();
  });

  it('runs one loading, bearer and error chain for an authenticated request', () => {
    const busy = TestBed.inject(BusyService);
    const start = spyOn(busy, 'busy');
    const finish = spyOn(busy, 'idle');
    const notice = spyOn(TestBed.inject(Notifications), 'error');
    const token = crypto.randomUUID();
    TestBed.inject(AccountService).currentUser.set({
      token, username: 'example', knownAs: 'Example', roles: ['Member'], gender: '', photoUrl: ''
    });
    const failed = jasmine.createSpy('failed');
    TestBed.inject(HttpClient).get('api/messages').subscribe({ error: failed });
    const request = TestBed.inject(HttpTestingController).expectOne('api/messages');
    expect(start).toHaveBeenCalledTimes(1);
    const headers = request.request.headers.getAll('Authorization');
    expect(headers?.length).toBe(1);
    expect(headers?.[0] === 'Bearer ' + token).toBeTrue();
    request.flush(null, { status: 401, statusText: 'Unauthorized' });
    expect(failed).toHaveBeenCalledTimes(1);
    expect(notice).toHaveBeenCalledTimes(1);
    expect(notice.calls.first().args[0]).toBe('Unauthorised');
    expect(finish).toHaveBeenCalledTimes(1);
  });

  it('uses the root modal provider to return a declined confirmation', async () => {
    const confirm = TestBed.inject(ConfirmService);
    const result = firstValueFrom(confirm.confirm('Test confirmation')!);
    expect(document.querySelector('.modal-title')?.textContent).toContain('Test confirmation');
    document.querySelector<HTMLButtonElement>('.modal-footer .btn-danger')!.click();
    expect(await result).toBeFalse();
  });

  it('opens the deep-linked message tab once, disconnects and supports explicit re-entry', async () => {
    TestBed.overrideProvider(ActivatedRoute, {
      useValue: {
        data: of({ member: { userName: 'sample', photos: [], lastActive: new Date() } }),
        paramMap: of({}),
        queryParams: of({ tab: 'Messages' })
      }
    });
    TestBed.inject(AccountService).currentUser.set({
      username: 'example', knownAs: 'Example', roles: ['Member'], gender: '', photoUrl: '', token: ''
    });
    const service = TestBed.inject(MessageService);
    const connect = spyOn(service, 'createHubConnection');
    const disconnect = spyOn(service, 'stopHubConnection');
    const navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);
    const fixture = TestBed.createComponent(MemberDetailComponent);
    fixture.detectChanges();
    await Promise.resolve();
    fixture.detectChanges();
    expect(connect).toHaveBeenCalledTimes(1);
    expect(connect.calls.first().args[1]).toBe('sample');
    expect(navigate.calls.mostRecent().args[1]?.queryParams?.['tab']).toBe('Messages');
    disconnect.calls.reset();
    fixture.componentInstance.selectTab('Interests');
    expect(disconnect).toHaveBeenCalledTimes(1);
    expect(navigate.calls.mostRecent().args[1]?.queryParams?.['tab']).toBe('Interests');
    fixture.componentInstance.selectTab('Messages');
    fixture.detectChanges();
    expect(connect).toHaveBeenCalledTimes(2);
    expect(navigate.calls.mostRecent().args[1]?.queryParams?.['tab']).toBe('Messages');
  });
});
