import {
  db,
  view,
  user,
  active,
  mine,
  queue,
  unread,
  visible,
  incoming,
  allowed,
  available,
  connection,
  categories,
  agents,
} from './model.js';
import {
  name,
  esc,
  badge,
  status,
  clock,
  ib,
  btn,
  link,
  input,
  select,
  submit,
  errorBox,
  empty,
  heading,
  page,
  home,
  route,
  count,
} from './ui.js';

import {
  key,
  load,
  save,
  saveView,
  reset,
  scenario,
  audit,
  person,
  session,
  signIn,
  logout,
  checkSession,
  create,
  accept,
  end,
  terminalError,
  finishConfirmed,
  disable,
  disconnect,
  advance,
  recover,
  send,
  receive,
  getCase,
} from './model.js';
import {
  shell,
  chatPath,
  caseTile,
  draftKey,
  inbox,
  chat,
  messages,
  waiting,
  customerHome,
  enquiry,
  historyView,
} from './workspace.js';
import { staff, staffForm, cases, logs, reports } from './admin.js';
import { accountPage, profile, review } from './account.js';
const $ = (s) => document.querySelector(s),
  modal = $('dialog');
let confirmation;
let filters = {},
  num = 0,
  limit = 30,
  last = '',
  timer,
  busy = false,
  renderID = 0;
const selected = () => getCase($('.chat')?.dataset.case);
const target = () => db.users[route().split('/').at(-1)];
const focusMain = () => $('#main').focus({ preventScroll: true });
function notice(t, spokenOnly = false) {
  $('#notice').classList.toggle('sr', spokenOnly);
  clearTimeout(timer);
  $('#notice').textContent = t;
  timer = setTimeout(() => ($('#notice').textContent = ''), 4200);
}
function popup(title, body) {
  confirmation = undefined;
  modal.classList.toggle('drawer', title === 'Case information');
  modal.innerHTML =
    `<div class="heading"><h2 id="dialogTitle">${title}</h2>${ib('dismiss', 'close', 'Dismiss')}</div>` +
    body;
  modal.showModal();
  modal.scrollTop = 0;
}
function confirmAction(title, body, action, label) {
  popup(
    title,
    `<p>${body}</p><div class="actions">${btn('dismiss', 'Go back') + btn(action, label, 'danger')}</div>`,
  );
}
function go(path, replace = false) {
  modal.close();
  if (path !== route()) history[replace ? 'replaceState' : 'pushState']({}, '', '#/' + path);
  render(true);
}
function expire() {
  logout();
  go(db.users[view.login]?.role === 'Customer' ? 'login' : 'staff/login', true);
  notice('Your session ended. Sign in again to continue.');
}
const deny = () =>
  empty(
    'Access unavailable',
    '<p>Your access may have changed.</p>' + link(home(), 'Return to workspace', 'button primary'),
    'info',
  );
function content(r, preferred) {
  const id = r.split('/').at(-1),
    c = getCase(id);
  const fail = () => [deny()];
  if (!user()) {
    return [
      [
        ...['login', 'staff/login', 'register'],
        ...(view.phase ? ['account/forgot', 'account/reset', 'account/verify', 'account/activate'] : []),
      ].includes(r)
        ? accountPage(r)
        : deny(),
    ];
  }
  const prefix = user().role.toLowerCase();
  if (r.split('/')[0] !== prefix) return fail();
  if (r === prefix + '/profile' && view.phase) return [profile()];
  if (r === prefix + '/history' && prefix !== 'admin' && view.phase) return [historyView(filters, num)];
  if (r === 'customer') return [customerHome()];
  if (r === 'customer/new') return [enquiry()];
  if (r === 'agent/inbox') return [inbox(null, preferred), true];
  if (r === 'agent/queue') return [waiting(filters)];
  if (r === prefix + '/chat/' + id && prefix !== 'admin')
    return allowed(c) ? [prefix === 'agent' ? inbox(c) : chat(c), true] : fail();
  if (!view.phase || prefix !== 'admin') return fail();
  if (r === 'admin') return [reports(filters, true)];
  if (r === 'admin/agents') return [staff(filters)];
  if (r === 'admin/agents/' + id) return [staffForm(id)];
  if (r === 'admin/conversations') return [cases(filters, num)];
  if (r === 'admin/conversations/' + id && allowed(c)) return [chat(c), true];
  if (r === 'admin/analytics') return [reports(filters, false)];
  if (r === 'admin/audit') return [logs(filters, num)];
  return fail();
}
// The sequence is stable within one case. Never share a viewport between logins or cases.
const nearBottom = 64;
let position;
function capture(list) {
  if (!list?.clientHeight) return position;
  const top = list.getBoundingClientRect().top;
  const anchor = [...list.querySelectorAll('[data-seq]')].find(
    (el) => el.getBoundingClientRect().bottom > top,
  );
  const following = list.scrollHeight - list.clientHeight - list.scrollTop <= nearBottom;
  return {
    sid: view.sid,
    caseId: selected()?.id,
    head: +list.lastElementChild?.dataset.seq,
    seq: anchor?.dataset.seq,
    offset: anchor ? anchor.getBoundingClientRect().top - top : 0,
    following,
    arrivals: following ? 0 : position?.arrivals || 0,
  };
}
function restore(list, previous) {
  if (!previous || previous.following) list.scrollTop = list.scrollHeight;
  else {
    const anchor = list.querySelector('[data-seq="' + previous.seq + '"]');
    if (anchor)
      list.scrollTop +=
        anchor.getBoundingClientRect().top - list.getBoundingClientRect().top - previous.offset;
  }
  position = capture(list);
}
function arrivals(list, c, previous) {
  const extra =
    previous && !previous.following && user().role !== 'Admin'
      ? visible(c).filter((m) => m.seq > previous.head && m.by && m.by !== view.id).length
      : 0;
  const total = (previous?.arrivals || 0) + extra;
  if (total) {
    const label = total + (total === 1 ? ' new message ↓' : ' new messages ↓');
    if ($('.arrivals')) $('.arrivals').textContent = label;
    else list.insertAdjacentHTML('afterend', btn('latest', label, 'arrivals'));
  }
  restore(list, previous);
  if (position) position.arrivals = total;
}
const resized = new ResizeObserver(([entry]) => {
  if (entry.target === $('.transcript') && entry.target.clientHeight) {
    restore(entry.target, position);
    markSoon();
  }
});
function render(navigation = false) {
  if (user() && !checkSession()) return expire();
  const r = route(),
    changed = r !== last;
  if (changed) {
    num = 0;
    filters = {};
    last = r;
  }
  if (navigation || changed) {
    modal.close();
    limit = 30;
    if (user()?.role === 'Admin' && /^admin\/conversations\/\d+$/.test(r) && getCase(r.split('/').at(-1)))
      audit('Transcript viewed', r.split('/').at(-1));
  }
  const previous = !navigation && !changed ? capture($('.transcript')) : null;
  resized.disconnect();
  position = undefined;
  const [body, wide] = content(r, previous?.caseId);
  $('#app').innerHTML = shell(body, wide);
  renderID++;
  tall = null;
  document.title = ($('#main h1, #main h2')?.textContent || 'Workspace') + ' · Harbour simulation';
  if (navigation) focusMain();
  const list = $('.transcript'),
    c = selected();
  if (list) {
    const same = previous?.sid === view.sid && previous?.caseId === c.id;
    if (!same) limit = 30;
    else limit += Math.max(0, visible(c).length - previous.head);
    if (limit > 30) list.innerHTML = messages(c, limit);
    arrivals(list, c, same ? previous : null);
    resized.observe(list);
    list.onscroll = () => {
      if (list !== $('.transcript') || !list.clientHeight) return;
      position = capture(list);
      if (position.following) $('.arrivals')?.remove();
      if (list.scrollTop === 0 && view.phase && $('.earlier')) older();
      markSoon();
    };
    markSoon();
  }
  if ($('textarea')) updateCounter($('textarea'));
  save();
}
let reading;
// Track the continuous portion of a single over-height bubble during this render.
let tall = null;
function markSoon() {
  clearTimeout(reading);
  reading = setTimeout(readVisible, 450);
}
function readVisible() {
  const c = selected(),
    list = $('.transcript');
  if (
    !c ||
    !allowed(c) ||
    !unread(c) ||
    document.hidden ||
    modal.open ||
    !list.clientHeight ||
    connection() !== 'Connected' ||
    !checkSession()
  )
    return;
  const box = list.getBoundingClientRect();
  let moved = false;
  for (const m of incoming(c)) {
    const el = list.querySelector('[data-seq="' + m.seq + '"] .bubble');
    if (!el) break;
    const rect = el.getBoundingClientRect();
    if (rect.height > box.height) {
      if (rect.bottom <= box.top || rect.top >= box.bottom) break;
      if (tall?.el !== el) tall = { el, seen: 0 };
      if (box.top - rect.top > tall.seen + 1) break;
      tall.seen = Math.max(tall.seen, box.bottom - rect.top);
      if (tall.seen < rect.height - 1) break;
    } else if (rect.top < box.top - 1 || rect.bottom > box.bottom + 1) break;
    c.reads[view.id] = m.seq;
    moved = true;
  }
  if (!moved) return;
  save();
  const n = unread(c);
  if (n) $('.jump').textContent = 'Jump to first unread · ' + n;
  else $('.jump')?.remove();
  const tile = $('.thread.selected .count');
  if (tile) n ? (tile.textContent = n) : tile.remove();
  if ($('[data-total]'))
    $('[data-total]').textContent = mine().reduce((n, x) => n + unread(x), 0) + ' unread';
  if ($('.Customer nav .count'))
    n ? ($('.Customer nav .count').textContent = n) : $('.Customer nav .count').remove();
}
function older(jump = false) {
  const c = selected(),
    list = $('.transcript'),
    before = list.scrollHeight,
    scroll = list.scrollTop;
  const seq = incoming(c)[0]?.seq;
  do {
    limit += 30;
  } while (jump && visible(c).length - limit >= seq);
  list.innerHTML = messages(c, limit);
  list.scrollTop = scroll + list.scrollHeight - before;
  if (jump) list.querySelector('[data-seq="' + seq + '"]')?.scrollIntoView({ block: 'start' });
  list.focus({ preventScroll: true });
  position = capture(list);
  markSoon();
}
function updateCounter(el) {
  $('.counter').textContent = count(el.value).toLocaleString('en-AU') + ' / 2,000';
}
function switchRole(id) {
  if (!signIn(id)) {
    modal.close();
    notice('Account unavailable. Check release, activation or account state.');
    return;
  }
  view.pending = null;
  go(home(), true);
}
function update(flash) {
  modal.close();
  render();
  if (flash) notice(flash);
}
function incomingEvent(c, action) {
  if (!c?.agent || user().role === 'Admin' || !$('.chat').clientHeight) {
    modal.close();
    return notice('Open an active participant chat first.');
  }
  if (action === 'reverse') {
    if (connection() !== 'Connected') return update('Reconnect before testing notification order.');
    receive(c, true, 'One more detail about delivery…');
    receive(c, true, 'The side entrance is open until 5 pm.');
    // Later hint first. Fetch the contiguous prefix once and ignore the stale hint.
    const head = c.messages.length;
    for (const hint of [head, head - 1]) {
      if (hint > visible(c).length) db.hidden[view.id][c.id] = hint;
    }
    if (visible(c).length === head) delete db.hidden[view.id][c.id];
    if (!Object.keys(db.hidden[view.id]).length) delete db.hidden[view.id];
  } else receive(c, action !== 'incoming');
  modal.close();
  if (action === 'miss' || connection() !== 'Connected') {
    save();
    return notice('Event missed. Reconcile to fetch the message.');
  }
  // Preserve existing message nodes and any text selection during live arrivals.
  const list = $('.transcript'),
    previous = capture(list);
  const added = visible(c).length - previous.head;
  if (added > 0) {
    limit += added;
    list.insertAdjacentHTML('beforeend', messages(c, added, true));
    const n = unread(c);
    if (n) {
      const label = 'Jump to first unread · ' + n;
      if ($('.jump')) $('.jump').textContent = label;
      else list.insertAdjacentHTML('beforebegin', btn('jump', label, 'jump'));
      const navChat = $('.Customer nav a[aria-current]');
      if (navChat) {
        navChat.querySelector('.count')?.remove();
        navChat.insertAdjacentHTML('beforeend', badge(n));
      }
    }
    if ($('.thread.selected')) $('.thread.selected').outerHTML = caseTile(c, true);
    if ($('[data-total]'))
      $('[data-total]').textContent = mine().reduce((sum, x) => sum + unread(x), 0) + ' unread';
    arrivals(list, c, previous);
    markSoon();
  }
  notice('');
  save();
}
function simulate(act, arg) {
  const a = user()?.role === 'Agent' ? user() : db.users.a0,
    c = selected();
  if (act === 'reset' || act === 'load') {
    const n = act === 'reset' ? 0 : Number($('[name=scenario]').value);
    if (!n) view.phase = 1;
    const path = scenario(n);
    last = '';
    go(n ? path : 'agent/inbox', true);
    if (n === 16) {
      filters = { range: 'Custom', from: '2026-11-01', to: '2026-11-03' };
      render();
    }
    notice(
      n === 15
        ? 'Wake after 20 minutes · ticket renewed'
        : n
          ? 'Scenario S' + String(n).padStart(2, '0') + ' loaded'
          : 'Demo reset',
    );
    return;
  }
  if (act === 'switch') return switchRole(arg);
  if (act === 'activate') {
    const agent = agents()
      .reverse()
      .find((x) => x.state === 'PendingActivation');
    if (!agent) {
      modal.close();
      return notice('No pending invitation.');
    }
    logout();
    view.pending = { id: agent.id, type: 'activate' };
    return go('account/activate');
  }
  if (act === 'login' || act === 'logout') {
    const path = act === 'logout' && user()?.role !== 'Customer' ? 'staff/login' : 'login';
    logout();
    return go(path, true);
  }
  if (!user()) return;
  if (act === 'time') {
    advance(+arg);
    return update('Clock advanced · ' + clock(db.now));
  }
  if (act === 'expire') {
    session().revoked = true;
    return expire();
  }
  if (['lost', 'fail', 'conflict'].includes(act)) {
    db.fault = act;
    return update('Simulation armed · ' + act);
  }
  if (act === 'capacity') {
    while (queue().length && available(a) === 'Available') accept(queue()[0], a.id);
    return update('Agent load · ' + mine(a.id).length + ' / 3');
  }
  if (act === 'new') {
    const u = Object.values(db.users).find((x) => x.role === 'Customer' && !active(x.id));
    if (!u) {
      modal.close();
      return notice('All customers already have open cases.');
    }
    create(u.id, 4, '', 'Can I collect my order from the city store?');
    return update('New enquiry added to the queue.');
  }
  if (act === 'remove') {
    const first = queue()[0];
    if (first) end(first, 'Cancelled', first.customer);
    return update('Queue refreshed.');
  }
  if (['incoming', 'miss', 'reverse'].includes(act)) return incomingEvent(c, act);
  if (!view.phase) return;
  if ((act === 'extraTab' || act === 'dropTab') && user().role === 'Agent') {
    if (act === 'extraTab') {
      const previous = a.connections;
      recover();
      a.connections = previous + 1;
    } else if (a.connections > 1) a.connections--;
    else disconnect(a);
    return update(a.connections + ' simulated connections remaining');
  }
  if (act === 'disableDemo') {
    if (a.state === 'Disabled') return update('Already disabled.');
    disable(a);
    return update('Agent disabled.');
  }
  if (['offline', 'crash', 'exhaust'].includes(act)) {
    disconnect(user(), act === 'crash');
    if (act === 'exhaust') db.connection[view.id] = 'Failed';
    return update(connection() + ' · ' + name(view.id));
  }
  if (act === 'recover' || act === 'sync') {
    if (act === 'sync') {
      if (connection() !== 'Connected') return update('Reconnect first to restore missed messages.');
      delete db.hidden[view.id];
      return update('Messages reconciled.');
    }
    const sid = view.sid,
      original = user().id;
    db.connection[original] = 'Reconnecting';
    update('Reconnecting…');
    setTimeout(() => {
      if (sid !== view.sid || !checkSession()) return;
      db.connection[original] = 'Restoring';
      update('Restoring…');
      setTimeout(() => {
        if (sid !== view.sid || !checkSession()) return;
        recover();
        update('Connected · messages reconciled.');
      }, 650);
    }, 650);
    return;
  }
  if (['partial', 'reportError'].includes(act)) {
    if (user().role !== 'Admin') switchRole('d');
    go('admin/analytics');
    filters = act === 'partial' ? { range: 'Custom', from: '2026-09-01', to: '2026-11-25' } : { error: true };
    render();
  }
}
function action(code) {
  const [act, arg, extra] = code.split(':'),
    c = selected(),
    a = target();
  if (act === 'menu') {
    document.body.classList.toggle('collapsed');
    return;
  }
  if (act === 'review') return popup('Prototype review', review());
  if (act === 'dismiss') {
    modal.close();
    markSoon();
    return;
  }
  if (act === 'account')
    return popup(
      'Your account',
      `<p>${name(view.id)} · ${user().role}</p><div class="stack">${view.phase ? link(user().role.toLowerCase() + '/profile', 'My profile') : ''}${btn('logout', 'Sign out')}</div>`,
    );
  if (act === 'availability')
    return popup(
      'Agent availability',
      `<p>${connection()} · ${mine().length} / 3 active · Preference: ${user().preference}</p><div class="actions">${btn('pref:Available', 'Available') + btn('pref:Away', 'Away')}</div>`,
    );
  if (
    ['pref', 'accept', 'confirmDisable', 'reactivate', 'resend'].includes(act) &&
    connection() !== 'Connected'
  ) {
    modal.close();
    return notice('Reconnect before making changes.');
  }
  if (act === 'pref') {
    user().preference = arg;
    return update('Preference saved · ' + arg);
  }
  if (act === 'details') return popup('Case information', $('.context').innerHTML);
  if (act === 'page') {
    num = +arg;
    render(true);
    return;
  }
  if (act === 'refresh' || act === 'clear') {
    if (act === 'clear') {
      filters = {};
      num = 0;
    }
    delete filters.error;
    return update('Results refreshed');
  }
  if (act === 'latest') {
    const list = $('.transcript');
    $('.arrivals').remove();
    restore(list, null);
    list.focus({ preventScroll: true });
    markSoon();
    return;
  }
  if (act === 'older' || act === 'jump') return older(act === 'jump');
  if (act === 'retry' || act === 'inspect') {
    const item = c && db.failures[draftKey(c)];
    if (
      !item ||
      !allowed(c) ||
      c.ended ||
      item.by !== view.id ||
      // Older fixtures store the case only in the actor-and-case key.
      (item.caseId != null && item.caseId !== c.id) ||
      item.id !== $('.failure [data-item]')?.dataset.item
    )
      return update('This message is no longer available.');
    if (act === 'inspect')
      return popup('Original message', '<div class="original">' + esc(item.text) + '</div>');
    if (connection() !== 'Connected') return notice('Reconnect before retrying.');
    if (!send(c, item)) return update('Access changed. Review the conversation.');
    update();
    notice('Sent · one copy in the transcript.', true);
    $('#message textarea')?.focus({ preventScroll: true });
    return;
  }
  if (act === 'accept') {
    const item = getCase(arg);
    if (db.fault === 'conflict') {
      db.fault = '';
      const other = agents().find((x) => x.id !== view.id && available(x) === 'Available');
      if (other && !accept(item, other.id))
        return update('Already accepted by another agent. Choose a different conversation.');
    }
    const error = accept(item, view.id, +extra);
    return error ? update(error) : go(chatPath(item));
  }
  if (act === 'end') {
    if (!c) return;
    const intent = {
      sid: view.sid,
      by: view.id,
      caseId: c.id,
      status: c.status,
      agent: c.agent,
      interval: c.intervals.length,
    };
    const error = terminalError(c, intent);
    if (error) return notice(error);
    const label = c.agent ? 'Close chat' : 'Cancel enquiry';
    confirmAction(
      label + '?',
      'The transcript will become read-only. This cannot be undone.',
      'finish:' + c.id,
      label,
    );
    confirmation = intent;
    return;
  }
  if (act === 'finish') {
    if (!modal.open || !confirmation || confirmation.caseId !== +arg) return;
    const intent = confirmation;
    confirmation = undefined;
    const error = finishConfirmed(c, intent);
    if (error) return update(error);
    return go(chatPath(c));
  }
  if (act === 'change')
    return popup(
      'Change password',
      `<form id="change" class="stack">${select('current', 'Current password', ['Demo password', 'Incorrect entry'])}${select('next', 'New password', ['Replacement demo password'])}${errorBox}${submit('Confirm change')}</form>`,
    );
  if (user()?.role === 'Admin' && a?.role === 'Agent') {
    if (act === 'disable')
      return confirmAction(
        'Disable agent?',
        'Access will end immediately and active cases will return to the queue.',
        'confirmDisable',
        'Disable agent',
      );
    if (act === 'confirmDisable') {
      disable(a);
      return update('Agent disabled. Assignments released.');
    }
    if (act === 'reactivate') {
      a.state = a.pending ? 'PendingActivation' : 'Active';
      audit('Reactivated', a.id);
      return update('Account reactivated.');
    }
    if (act === 'resend') {
      audit('Activation resent', a.id);
      return update('Local invitation refreshed.');
    }
  }
  simulate(act, arg);
}
function auth(f, fail) {
  const r = route(),
    email = f.email?.trim().toLowerCase(),
    u = Object.values(db.users).find((x) => x.email === email);
  if ((f.pass && f.pass !== 'Demo password') || (f.confirm && f.confirm !== f.pass)) {
    if (r === 'staff/login') audit('Staff sign-in', 'Staff portal', null, 'Denied');
    save();
    return fail('Check your demo credentials and password confirmation.');
  }
  if (r === 'register') {
    if (!f.first.trim() || !f.last.trim()) return fail('Enter a first and last name.');
    if (!u) {
      const id = 'c' + (100 + ++db.serial);
      db.users[id] = person(id, f.first.trim() + ' ' + f.last.trim());
      Object.assign(db.users[id], { email, verified: false });
    }
    view.email = email;
    view.pending = { type: 'verify', email };
    save();
    return popup(
      'Registration received',
      `<p>If eligible, your account will be created. ${view.phase ? 'Check your simulated mailbox before signing in.' : 'Sign in to continue.'}</p><div class="stack">${view.phase ? link('account/verify', 'Open local verification') : ''}${link('login', 'Customer sign in')}</div>`,
    );
  }
  if (r === 'account/forgot') {
    view.pending = { type: 'reset', email };
    saveView();
    return popup(
      'Request received',
      `<p>If eligible, you’ll receive reset instructions in the simulation.</p>${link('account/reset', 'Open local reset')}</p>`,
    );
  }
  if (r.startsWith('account/')) {
    const p = view.pending;
    if (!p || !r.endsWith('/' + p.type))
      return fail('This link is unavailable. Request another invitation or reset.');
    const x = db.users[p.id] || Object.values(db.users).find((x) => x.email === p.email);
    if (p.type === 'activate' && x?.state === 'PendingActivation') {
      x.verified = true;
      x.state = 'Active';
      view.login = x.id;
    }
    if (p.type === 'verify' && x?.role === 'Customer') x.verified = true;
    if (p.type === 'reset' && x)
      for (const s of Object.values(db.tickets)) if (s.id === x.id) s.revoked = true;
    view.pending = null;
    go(p.type === 'activate' ? 'staff/login' : 'login');
    return notice('Local request processed. Sign in to continue.');
  }
  if (!u || (u.role === 'Customer') !== (r === 'login') || !signIn(u.id)) {
    if (r === 'staff/login') audit('Staff sign-in', 'Staff portal', null, 'Denied');
    save();
    return fail('Sign-in unavailable. Check the portal, credentials, verification and account access.');
  }
  view.pending = null;
  go(home(), true);
}
function formData(form) {
  return Object.fromEntries(new FormData(form));
}
function filter(form) {
  filters = formData(form);
  num = 0;
  render();
}
// Recheck identity after the synthetic send delay. A different page cannot send this draft.
document.addEventListener('submit', (e) => {
  e.preventDefault();
  if (busy) return;
  const form = e.target,
    f = formData(form),
    fail = (t) => {
      form.querySelector('.error').textContent = t;
    };
  if (form.id === 'auth') return auth(f, fail);
  if (!checkSession()) return expire();
  session().last = db.now;
  if (form.id === 'filter') return filter(form);
  if (['change', 'staff'].includes(form.id) && connection() !== 'Connected')
    return fail('Reconnect before making changes.');
  if (form.id === 'change') {
    if (f.current !== 'Demo password') return fail('Check your current demo password.');
    for (const s of Object.values(db.tickets)) if (s.id === view.id) s.revoked = true;
    return expire();
  }
  if (form.id === 'staff' && user().role === 'Admin') {
    if (!f.name.trim() || !f.email.endsWith('@example.test'))
      return fail('Use a fictional name and an @example.test address.');
    if (target()) {
      target().name = f.name.trim();
      audit('Name edited', target().id);
      return update('Name saved.');
    }
    if (Object.values(db.users).some((u) => u.email === f.email.toLowerCase()))
      return fail('Choose a unique demo email.');
    const id = 'a' + (100 + ++db.serial);
    db.users[id] = {
      ...person(id, f.name.trim(), 'Agent', 'PendingActivation'),
      email: f.email.toLowerCase(),
    };
    audit('Agent created', id);
    return go('admin/agents/' + id);
  }
  const text = f.body ?? f.message;
  if (!text?.trim() || count(text) > 2000)
    return fail('Enter 1–2,000 characters, including some non-space text.');
  if (f.order && count(f.order) > 50) return fail('Use at most 50 characters in the order reference.');
  const c = selected(),
    sid = view.sid,
    version = renderID;
  if (c && db.failures[draftKey(c)])
    return fail('Retry the earlier message first. Your draft will stay here.');
  const item = { by: view.id, id: 'm' + ++db.serial, text, interval: c?.intervals.length };
  const button = form.querySelector('button');
  busy = true;
  button.disabled = true;
  form.querySelector('textarea').readOnly = true;
  button.textContent = 'Sending…';
  save();
  setTimeout(() => {
    busy = false;
    if (sid !== view.sid || version !== renderID) return;
    if (!checkSession()) return expire();
    const fault = connection() !== 'Connected' ? 'fail' : ['fail', 'lost'].includes(db.fault) ? db.fault : '';
    if (fault) db.fault = '';
    if (form.id === 'enquiry') {
      if (fault === 'fail') {
        save();
        button.disabled = false;
        form.querySelector('textarea').readOnly = false;
        button.textContent = 'Send enquiry';
        return fail('Could not save the enquiry. Your text is safe here. Try again.');
      }
      const made = create(view.id, categories.indexOf(f.category), f.order, text);
      delete view.drafts[view.id + '-new'];
      go(chatPath(made || active()));
      if (fault === 'lost') notice('Acknowledgement lost. Recovered your existing conversation.');
    } else {
      send(c, item, fault);
      delete view.drafts[draftKey(c)];
      render();
      if (fault)
        notice(
          (fault === 'lost' ? 'Acknowledgement lost' : 'Failed') + '. Review the original message or retry.',
          true,
        );
      $('textarea')?.focus({ preventScroll: true });
      // A keyboard resize can leave the document panned to the old composer.
      // Only the transcript should scroll inside this viewport-sized workspace.
      if (fault && window.scrollY && window.visualViewport?.scale === 1) window.scrollTo(0, 0);
    }
  }, 320);
});
document.addEventListener('input', (e) => {
  const el = e.target;
  if (el.form?.id === 'message') view.drafts[draftKey(selected())] = el.value;
  if (el.form?.id === 'enquiry') view.drafts[view.id + '-new'] = formData(el.form);
  if (el.matches('textarea')) updateCounter(el);
  saveView();
});
document.addEventListener('change', (e) => {
  const el = e.target;
  if (el.name === 'identity' && el.value) return switchRole(el.value);
  if (el.name === 'preview') {
    view.phase = Number(el.value);
    if (!view.phase) {
      for (const a of agents()) a.preference = 'Available';
      if (user()) recover();
    }
    if (view.phase && user()?.role === 'Customer' && !user().verified) return expire();
    if (!view.phase && user()?.role === 'Admin') {
      const availableAgent = agents().find((a) => a.state === 'Active' && !a.locked);
      switchRole(availableAgent?.id || 'c0');
    } else go(home(), true);
    return;
  }
  if (el.form?.id === 'filter' && el.matches('select')) {
    filter(el.form);
    $('[name="' + el.name + '"]')?.focus();
  }
});
document.addEventListener('click', (e) => {
  const el = e.target.closest('a,button');
  if (!el) return;
  if (el.classList.contains('skip')) {
    e.preventDefault();
    return focusMain();
  }
  if (user() && !checkSession()) {
    e.preventDefault();
    return expire();
  }
  if (user() && !modal.open && el.dataset.do !== 'review' && !['recover', 'sync'].includes(el.dataset.do))
    session().last = db.now;
  if (el.matches('a')) {
    e.preventDefault();
    return go(el.hash.slice(2));
  }
  if (el.dataset.do) action(el.dataset.do);
});
document.addEventListener('keydown', (e) => {
  if (e.target.name === 'message' && e.key === 'Enter' && !e.shiftKey && !e.isComposing) {
    e.preventDefault();
    e.target.form.requestSubmit();
  }
});
window.addEventListener('popstate', () => render(true));
window.addEventListener('storage', (e) => {
  if (e.key !== key || e.newValue === e.oldValue) return;
  load();
  if (view.id && !checkSession()) return expire();
  modal.close();
  render();
});
document.addEventListener('visibilitychange', markSoon);
window.addEventListener('resize', markSoon);
if (window.visualViewport) {
  const fit = () => document.documentElement.style.setProperty('--height', visualViewport.height + 'px');
  visualViewport.addEventListener('resize', fit);
  fit();
}
// Repair a missed hint even without a connection transition.
setInterval(() => {
  if (
    !view.phase ||
    !user() ||
    document.hidden ||
    modal.open ||
    connection() !== 'Connected' ||
    !db.hidden[view.id]
  )
    return;
  delete db.hidden[view.id];
  update('New messages recovered.');
}, 15000);
if (!route()) go(home(), true);
else render(true);
