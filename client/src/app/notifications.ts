import { Component, Injectable, OnDestroy, inject, signal } from '@angular/core';

interface Notice {
  kind: 'success' | 'error' | 'info';
  message: string;
  title?: string | number;
  activate?: () => void;
  timer?: number;
}

@Injectable({ providedIn: 'root' })
export class Notifications implements OnDestroy {
  private readonly notices = signal<Notice[]>([]);
  readonly visible = this.notices.asReadonly();

  error(message: string, title?: string | number) {
    this.show({ kind: 'error', message, title });
  }

  success(message: string) {
    this.show({ kind: 'success', message });
  }

  info(message: string, activate: () => void) {
    this.show({ kind: 'info', message, activate });
  }

  private show(notice: Notice) {
    this.notices.update(list => [notice, ...list]);
    this.expire(notice, 5000);
  }

  pause(notice: Notice) {
    window.clearTimeout(notice.timer);
  }

  expire(notice: Notice, delay = 1000) {
    this.pause(notice);
    notice.timer = window.setTimeout(() => this.dismiss(notice), delay);
  }

  dismiss(notice: Notice) {
    this.pause(notice);
    this.notices.update(list => list.filter(item => item !== notice));
  }

  ngOnDestroy() {
    this.visible().forEach(notice => this.pause(notice));
  }
}

@Component({
  selector: 'app-notifications',
  host: { 'aria-live': 'polite' },
  template: `
    @for (notice of notifications.visible(); track notice) {
      <button type="button" [class]="notice.kind" #button
              (click)="notifications.dismiss(notice); notice.activate?.()"
              (mouseenter)="notifications.pause(notice)" (focus)="notifications.pause(notice)"
              (mouseleave)="!button.matches(':focus') && notifications.expire(notice)"
              (blur)="!button.matches(':hover') && notifications.expire(notice)">
        <i class="fa" aria-hidden="true"></i>
        @if (notice.title) { <strong>{{ notice.title }}</strong> }
        <span>{{ notice.message }}</span>
      </button>
    }
  `,
  styles: `
    :host { position: fixed; right: 12px; bottom: 12px; z-index: 999999; pointer-events: none; }
    button {
      display: block; position: relative; width: min(300px, 100vw - 24px);
      margin-bottom: 6px; padding: 15px 15px 15px 50px; border: 0; border-radius: 3px;
      color: white; text-align: left; overflow-wrap: anywhere; pointer-events: auto;
      box-shadow: 0 0 12px #999;
    }
    button:hover, button:focus-visible { box-shadow: 0 0 12px black; }
    strong { display: block; }
    i { position: absolute; left: 15px; top: 50%; transform: translateY(-50%); font-size: 24px; }
    .error { background: #bd362f; }
    .success { background: #51a351; }
    .info { background: #2f96b4; }
    .error i::before { content: "\\f05c"; }
    .success i::before { content: "\\f00c"; }
    .info i::before { content: "\\f05a"; }
  `
})
export class NotificationsComponent {
  readonly notifications = inject(Notifications);
}
