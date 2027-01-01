import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideRouter, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { of } from 'rxjs';
import { AppComponent } from './app.component';
import { routes } from './app.routes';
import { AccountService } from './_services/account.service';

describe('Application navigation', () => {
  const member = { knownAs: 'Casey', roles: ['Member'] };
  const currentUser = signal<typeof member | null>(null);
  let getItem: jasmine.Spy;
  const login = jasmine.createSpy('login').and.returnValue(of(undefined));

  beforeEach(async () => {
    currentUser.set(null);
    login.calls.reset();
    getItem = spyOn(Storage.prototype, 'getItem').and.returnValue(null);

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter(routes),
        provideNoopAnimations(),
        { provide: ToastrService, useValue: {} },
        { provide: AccountService, useValue: {
          currentUser,
          roles: () => currentUser()?.roles,
          setCurrentUser: currentUser.set,
          login
        } }
      ]
    }).compileComponents();
  });

  function render() {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    const nav = fixture.nativeElement.querySelector('nav') as HTMLElement;
    return { fixture, nav };
  }

  it('shows the public navigation and sign-in form without private links', () => {
    const { nav } = render();
    expect(nav.querySelector('a[href="/"]')?.textContent).toContain('Dating App');
    expect(nav.querySelector('a[href="/errors"]')).not.toBeNull();
    expect(nav.querySelector('input[name="username"]')).not.toBeNull();
    expect(nav.querySelector('input[type="password"]')).not.toBeNull();
    expect(nav.querySelector('a[href="/messages"], a[href="/admin"]')).toBeNull();
  });

  it('restores member navigation from storage without showing admin controls', () => {
    getItem.withArgs('user').and.returnValue(JSON.stringify(member));
    const { nav } = render();
    expect(nav.textContent).toContain('Welcome Casey');
    expect(nav.querySelector('a[href="/messages"]')?.textContent).toContain('Messages');
    expect(nav.querySelector('a[href="/admin"], form')).toBeNull();
  });

  it('shows the admin link for a moderator', () => {
    currentUser.set({ ...member, roles: ['Moderator'] });
    const { nav } = render();
    expect(nav.querySelector('a[href="/admin"]')?.textContent).toContain('Admin');
  });

  it('submits sign-in without logging the model and opens members on success', async () => {
    const navigate = spyOn(TestBed.inject(Router), 'navigateByUrl').and.resolveTo(true);
    const { fixture, nav } = render();
    await fixture.whenStable();
    const log = spyOn(console, 'log');
    const inputs = Array.from(nav.querySelectorAll('input'));
    for (const input of inputs) {
      input.value = crypto.randomUUID();
      input.dispatchEvent(new Event('input'));
    }
    nav.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    expect(login).toHaveBeenCalledTimes(1);
    const [model] = login.calls.mostRecent().args;
    expect(inputs.every(input => model[input.name] === input.value)).toBeTrue();
    expect(log.calls.any()).toBeFalse();
    expect(navigate).toHaveBeenCalledOnceWith('/members');
  });
});
