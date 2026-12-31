import { db, view, user, active, unread, incoming, connection, agents } from './model.js';
import {
  name,
  avatar,
  status,
  clock,
  dateTime,
  icon,
  esc,
  btn,
  link,
  input,
  select,
  submit,
  errorBox,
  empty,
  heading,
  page,
} from './ui.js';

import { session, demoCustomer } from './model.js';
export function accountPage(r) {
  const staff = r === 'staff/login',
    login = staff || r === 'login',
    reg = r === 'register',
    forgot = r === 'account/forgot',
    verify = r === 'account/verify',
    activation = r === 'account/activate';
  const headingText = login
    ? staff
      ? 'Staff sign in'
      : 'Customer sign in'
    : reg
      ? 'Create your account'
      : forgot
        ? 'Forgot password'
        : verify
          ? 'Verify email'
          : activation
            ? 'Activate agent account'
            : 'Reset password';
  const pre = db.users[view.login];
  const email = login
    ? !staff && view.email
      ? view.email
      : pre && (pre.role === 'Customer') !== staff
        ? pre.email
        : staff
          ? 'alex.morgan@example.test'
          : 'mia.chen@example.test'
    : reg
      ? 'tess.green@example.test'
      : 'mia.chen@example.test';
  const pw = select('pass', login ? 'Password' : 'New password', ['Demo password', 'Incorrect entry']);
  const fields =
    (reg
      ? input('first', 'First name', 'Tess', 'required maxlength="40"') +
        input('last', 'Last name', 'Green', 'required maxlength="40"')
      : '') +
    (reg || login || forgot
      ? input(
          'email',
          'Email',
          email,
          'type="email" pattern=".+@example[.]test" required title="Use a fictional @example.test address"',
        )
      : '') +
    (verify || forgot
      ? ''
      : pw + (login ? '' : select('confirm', 'Confirm password', ['Demo password', 'Incorrect entry'])));
  return `<div class="auth panel"><div class="symbol">${icon(verify || forgot ? 'mail' : 'user', 26)}</div>${heading(headingText, 'Simulation only · use fictional names and @example.test addresses. Password choices are simulated.')}
<form id="auth" class="stack" autocomplete="off">${fields}${errorBox}${submit(login ? 'Sign in' : reg ? 'Register' : forgot ? 'Request reset' : verify ? 'Verify email' : activation ? 'Activate account' : 'Reset password')}</form>
<div class="stack">${login && view.phase ? link('account/forgot', 'Forgot password?') : ''}
${r === 'login' ? link('register', 'Create a customer account') + link('staff/login', 'Staff sign in') : link(activation ? 'staff/login' : 'login', activation ? 'Staff sign in' : 'Customer sign in')}</div></div>`;
}
export function profile() {
  return `<div class="narrow">${heading('My profile')}<div class="panel stack">${avatar(view.id, 'big')}<h2>${name(view.id)}</h2>${esc(user().email)}<p>${user().role} · ${status(user().state)}</p>${btn('change', 'Change password')}${btn('logout', 'Sign out')}</div></div>`;
}
export const scenarios = [
  'New customer',
  'Waiting · no agents online',
  'Active chat',
  'At capacity',
  'Competing acceptance',
  'Failed send',
  'Lost acknowledgement',
  'Missed message · retry connection',
  'Offline 4 min · reconnect now',
  'Requeued after 5 min',
  'Closed · final agent',
  'Cancelled',
  'Long transcript · unread gap',
  'Disable an active agent',
  'Wake after 20 min · renewed',
  'Analytics · empty period',
];
export function review() {
  const role = user()?.role;
  const people = Object.values(db.users).filter((u) => view.phase || u.role !== 'Admin');
  const s = session();
  return `<p>Local simulation · use fictional data only. Changing identities keeps the shared cases.</p>
<div class="stack">${select(
    'preview',
    'Release preview',
    [
      [0, 'P0 · Walking skeleton'],
      [1, 'P1 · Portfolio MVP'],
    ],
    view.phase,
  )}
${select('identity', 'Review as', [['', 'Select identity'], ...people.map((u) => [u.id, u.role + ' · ' + u.name + ' · ' + u.state])], view.id)}
<div class="actions">${btn('switch:' + demoCustomer(), 'Customer') + btn('switch:a0', 'Agent') + (view.phase ? btn('switch:d', 'Admin') : '') + btn('login', 'Sign in page')}</div>
<hr><h3>Scenarios · replaces demo data</h3>
${select(
  'scenario',
  'Scenario',
  scenarios.map((x, i) => [i + 1, 'S' + String(i + 1).padStart(2, '0') + ' · ' + x]),
  db.scenario || 1,
)}
<div class="actions">${btn('load', 'Load scenario', 'primary')}${btn('reset', 'Reset demo')}</div>
<small>S08–10 and S13–16 open in P1. All others use the selected preview.</small>
${
  role
    ? `<hr><h3>Simulation clock</h3>${dateTime(db.now)} Melbourne
<small>Ticket until ${clock(s.ticket)} · last activity ${clock(s.last)}${s.renewed ? ' · renewed ' + clock(s.renewed) : ''}</small>
<div class="actions">${[1, 4, 5, 15, 20, 30, 480, 10080].map((t) => btn('time:' + t, t === 480 ? '+8 hours' : t === 10080 ? '+7 days' : '+' + t + ' min')).join('')}${btn('expire', 'Expire session')}</div>
${view.phase && role === 'Agent' ? `<div>Agent connections · ${user().connections}</div><div class="actions">${btn('extraTab', 'Add connection') + btn('dropTab', 'Drop one connection')}</div>` : ''}
<h3>Simulate an event</h3>
<div class="actions">${
        btn('new', 'Queue arrival') +
        btn('remove', 'Queue removal') +
        btn('fail', 'Fail next send') +
        btn('lost', 'Lose next acknowledgement') +
        btn('incoming', 'Incoming message') +
        btn('conflict', 'Conflict on next accept') +
        btn('capacity', 'Fill agent capacity') +
        (view.phase
          ? btn('offline', 'Disconnect') +
            btn('crash', 'Process failure') +
            btn('recover', 'Recover') +
            btn('exhaust', 'Exhaust retries') +
            btn('miss', 'Miss notification') +
            btn('reverse', 'Reverse notifications') +
            btn('sync', 'Reconcile') +
            btn('disableDemo', 'Disable agent') +
            btn('partial', 'Partial retention') +
            btn('reportError', 'Reporting error')
          : '')
      }</div>
<small>Connection · ${connection()}. ${db.fault ? 'Armed · ' + db.fault + '. ' : ''}Use an active chat for message events. Agent controls target the selected agent or Alex Morgan.</small>`
    : ''
}
${view.phase ? btn('activate', 'Open latest pending activation') : ''}</div>`;
}
