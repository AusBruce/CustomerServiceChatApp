import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { ToastrService } from 'ngx-toastr';
import { appConfig } from './app.config';
import { TestErrorsComponent } from './errors/test-errors/test-errors.component';
import { HomeComponent } from './home/home.component';
import { PhotoEditorComponent } from './members/photo-editor/photo-editor.component';
import { RegisterComponent } from './register/register.component';

describe('Legacy client contracts', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...appConfig.providers, provideHttpClientTesting()]
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('keeps the public route and refuses anonymous message navigation', async () => {
    const notice = spyOn(TestBed.inject(ToastrService), 'error');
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
});
