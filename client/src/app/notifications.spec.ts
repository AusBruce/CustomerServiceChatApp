import { TestBed, fakeAsync, tick } from '@angular/core/testing';
import { Notifications, NotificationsComponent } from './notifications';

describe('Notifications', () => {
  it('renders the newest notice first as plain text and activates only on click', () => {
    const fixture = TestBed.createComponent(NotificationsComponent);
    const notices = TestBed.inject(Notifications);
    const openThread = jasmine.createSpy('openThread');
    notices.error('Unauthorised', 401);
    notices.info('<b>New message</b>', openThread);
    fixture.detectChanges();
    const host = fixture.nativeElement as HTMLElement;
    expect(host.getAttribute('aria-live')).toBe('polite');
    const buttons = host.querySelectorAll('button');
    expect(buttons.length).toBe(2);
    expect(buttons[0].textContent).toContain('<b>New message</b>');
    expect(buttons[0].querySelector('b')).toBeNull();
    expect(buttons[1].textContent).toContain('401');
    expect(openThread).not.toHaveBeenCalled();
    buttons[0].click();
    fixture.detectChanges();
    expect(openThread).toHaveBeenCalledTimes(1);
    expect(host.querySelectorAll('button').length).toBe(1);
    expect(host.textContent).toContain('Unauthorised');
  });

  it('expires notices independently, pausing on hover and dismissing without activation', fakeAsync(() => {
    const fixture = TestBed.createComponent(NotificationsComponent);
    const notices = TestBed.inject(Notifications);
    const openThread = jasmine.createSpy('openThread');
    notices.success('Saved');
    notices.info('New message', openThread);
    fixture.detectChanges();
    const message = fixture.nativeElement.querySelector('button.info') as HTMLButtonElement;
    message.dispatchEvent(new MouseEvent('mouseenter'));
    tick(5000);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Saved');
    expect(fixture.nativeElement.textContent).toContain('New message');
    message.dispatchEvent(new MouseEvent('mouseleave'));
    tick(1000);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('button')).toBeNull();
    expect(openThread).not.toHaveBeenCalled();
  }));
});
