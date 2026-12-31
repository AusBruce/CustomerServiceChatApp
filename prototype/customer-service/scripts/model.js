import { seed, minute, createCase, assign, finish, post, person, categories } from '../fixtures/seed.js';
export { minute, person, categories };
// Shared fixture data lives in this origin. Each tab keeps its own reviewer and drafts.
export const key = 'harbour-cs005-v1';
export let db = JSON.parse(localStorage.getItem(key)) || seed();
export const view = JSON.parse(sessionStorage.getItem(key)) || {
  id: 'a0',
  phase: 1,
  drafts: {},
  sid: '',
  login: 'a0',
};
export const user = () => db.users[view.id],
  agents = () => Object.values(db.users).filter((u) => u.role === 'Agent');
export const mine = (id = view.id) => db.cases.filter((c) => c.agent === id);
export const active = (id = view.id) => db.cases.find((c) => c.customer === id && !c.ended);
export const queue = () =>
  db.cases.filter((c) => c.status === 'Waiting').sort((a, b) => a.queued - b.queued || a.id - b.id);
export const getCase = (id) => db.cases.find((c) => c.id === Number(id));
export const allowed = (c) =>
  !!c &&
  !!user() &&
  (user().role === 'Admin'
    ? !!view.phase
    : c.customer === view.id || c.agent === view.id || c.final === view.id);
export const demoCustomer = () => (db.scenario === 1 ? 'c16' : 'c0');
export const available = (a) =>
  a.state !== 'Active' || !a.connections || a.locked
    ? 'Offline'
    : mine(a.id).length >= 3
      ? 'Busy'
      : a.preference;
export const connection = () => db.connection[view.id] || 'Connected';
export const visible = (c) => c.messages.slice(0, db.hidden[view.id]?.[c.id] ?? c.messages.length);
export const incoming = (c, id = view.id) =>
  c.messages.filter(
    (m) =>
      m.by &&
      m.by !== id &&
      m.seq > Math.max(c.reads[id] || 0, id === c.customer ? 0 : c.intervals.at(-1)?.lower || 0),
  );
export const unread = (c) =>
  view.phase && user()?.role !== 'Admin' && (c.agent === view.id || c.customer === view.id)
    ? incoming(c).length
    : 0;
export const saveView = () => sessionStorage.setItem(key, JSON.stringify(view));
export function save() {
  saveView();
  localStorage.setItem(key, JSON.stringify(db));
}
export function load() {
  db = JSON.parse(localStorage.getItem(key)) || seed();
}
export function audit(action, resource, actor = view.id, result = 'Success', at = db.now) {
  const who = db.users[actor];
  db.events.unshift({
    id: db.events.length + 1,
    actor: who?.name || 'System',
    role: who?.role || 'System',
    action,
    resource,
    at,
    result,
  });
}
export function reset(n = 0) {
  db = seed();
  view.email = '';
  view.drafts = {};
  view.sid = '';
  view.pending = null;
  view.login = 'a0';
  view.id = '';
  db.scenario = n;
  for (const c of db.cases) for (const i of c.intervals) audit('Assigned', c.id, i.agent, 'Success', i.start);
  db.events.sort((a, b) => b.at - a.at);
}
export function signIn(id) {
  advance(0);
  const u = db.users[id];
  if (
    !u ||
    u.locked ||
    u.state !== 'Active' ||
    (!view.phase && u.role === 'Admin') ||
    (view.phase && !u.verified)
  )
    return false;
  view.id = id;
  view.login = id;
  view.email = '';
  view.sid = 's' + ++db.serial;
  db.tickets[view.sid] = { id, start: db.now, last: db.now, ticket: db.now + 15 * minute };
  if (u.role === 'Agent') {
    u.connections = Math.max(1, u.connections);
    delete u.offline;
  }
  db.connection[id] = 'Connected';
  delete db.hidden[id];
  if (u.role !== 'Customer') audit('Staff sign-in', id);
  return true;
}
export const session = () => db.tickets[view.sid];
export function checkSession() {
  const s = session(),
    t = db.now;
  if (!s || s.id !== view.id || !user() || user().state !== 'Active' || s.revoked) return false;
  const staff = user().role !== 'Customer';
  if (t >= s.start + (staff ? 480 : 10080) * minute || (staff && t >= s.last + 30 * minute)) return false;
  if (t >= s.ticket) {
    if (!view.phase) return false;
    s.ticket = Math.min(t + 15 * minute, s.start + (staff ? 480 : 10080) * minute);
    s.renewed = t;
  }
  return true;
}
export function logout() {
  if (session()) session().revoked = true;
  if (user()?.role === 'Agent' && user().connections) {
    if (user().connections > 1) user().connections--;
    else disconnect(user());
  }
  view.id = '';
  view.sid = '';
  view.drafts = {};
  view.pending = null;
}
export function create(customer, cat, order, first) {
  if (active(customer)) return;
  const c = createCase(db.cases.at(-1).id + 1, customer, cat, order, first, db.now);
  db.cases.push(c);
  return c;
}
export function accept(c, id = view.id, epoch = c.queued) {
  const a = db.users[id];
  if (!c || c.status !== 'Waiting' || epoch !== c.queued)
    return 'This conversation has changed. Choose another waiting case.';
  if (available(a) !== 'Available')
    return available(a) === 'Busy'
      ? 'Capacity reached. Close an active conversation first.'
      : 'Set your availability to Available before accepting.';
  assign(c, a, db.now);
  audit('Assigned', c.id, id);
}
// Only Connected represents a usable command channel. Missed hints alone keep it usable.
export function terminalError(c, intent) {
  if (
    !intent ||
    !checkSession() ||
    intent.sid !== view.sid ||
    intent.by !== view.id ||
    !allowed(c) ||
    c.id !== intent.caseId ||
    c.status !== intent.status ||
    c.intervals.length !== intent.interval ||
    c.agent !== intent.agent ||
    !(
      (c.status === 'Waiting' && c.customer === view.id) ||
      (c.status === 'Active' && (c.customer === view.id || c.agent === view.id))
    )
  ) {
    return 'The case or your access changed. Review the current conversation.';
  }
  if (connection() !== 'Connected') {
    return 'Reconnect to ' + (c.status === 'Waiting' ? 'cancel this enquiry.' : 'close this conversation.');
  }
}

export function finishConfirmed(c, intent) {
  advance(0);
  const error = terminalError(c, intent);
  if (error) return error;
  end(c, intent.status === 'Active' ? 'Closed' : 'Cancelled');
  delete view.drafts[view.id + '-' + c.id];
}

// Authoritative changes (including requeue and disablement) do not depend on the viewer's connection.
export function end(c, state, actor = view.id, at = db.now) {
  const prev = c.agent;
  finish(c, state, at);
  if (prev) {
    delete db.failures[prev + '-' + c.id];
    delete view.drafts[prev + '-' + c.id];
  }
  if (c.ended) delete db.failures[c.customer + '-' + c.id];
  audit(state === 'Waiting' ? 'Requeued' : state, c.id, actor, 'Success', at);
}
export function disable(a) {
  a.pending = a.state === 'PendingActivation';
  a.state = 'Disabled';
  a.connections = 0;
  for (const s of Object.values(db.tickets)) if (s.id === a.id) s.revoked = true;
  mine(a.id).forEach((c) => end(c, 'Waiting'));
  audit('Disabled', a.id);
}
export function disconnect(a, crash = false) {
  db.connection[a.id] = 'Disconnected';
  if (a.role === 'Agent') {
    a.connections = 0;
    a.offline ??= crash ? Math.floor(db.now / 15000) * 15000 : db.now;
  }
}
export function advance(minutes) {
  db.now += minutes * minute;
  if (view.phase)
    for (const a of agents()) {
      if (a.offline != null && !a.connections && db.now >= a.offline + 5 * minute) {
        mine(a.id).forEach((c) => end(c, 'Waiting', null, a.offline + 5 * minute));
        delete a.offline;
      }
    }
}
export function recover() {
  if (user().role === 'Agent') {
    user().connections = 1;
    delete user().offline;
  }
  db.connection[view.id] = 'Connected';
  delete db.hidden[view.id];
}
export function send(c, item, fault) {
  // A lost acknowledgement leaves a committed post and the original retry identity.
  if (
    !checkSession() ||
    !allowed(c) ||
    ![c.customer, c.agent].includes(view.id) ||
    c.ended ||
    (item.caseId != null && c.id !== item.caseId) ||
    (!fault && connection() !== 'Connected') ||
    item.by !== view.id ||
    (item.interval !== c.intervals.length && c.customer !== view.id)
  )
    return;
  const k = item.by + '-' + c.id;
  if (fault !== 'fail') post(c, item.by, item.text, db.now, item.id);
  if (fault) db.failures[k] = { ...item, caseId: c.id, fault };
  else delete db.failures[k];
  return true;
}
export function receive(c, miss = false, message) {
  if (!c?.agent) return;
  const by = view.id === c.customer ? c.agent : c.customer;
  if (miss || connection() !== 'Connected') {
    db.hidden[view.id] ??= {};
    db.hidden[view.id][c.id] ??= c.messages.length;
  }
  post(
    c,
    by,
    message ?? (by === c.agent ? 'I’ll check that for you now.' : 'Thanks. Can you confirm the next step?'),
    db.now,
  );
}
export function scenario(n) {
  reset(n);
  if ([8, 9, 10, 13, 14, 15, 16].includes(n)) view.phase = 1;
  const c = active('c0'),
    a = db.users.a0;
  let id = 'a0',
    route = 'agent/chat/' + c.id;
  if (n === 1) {
    end(c, 'Closed', 'a0');
    id = 'c16';
    db.users[id] = person(id, 'Tess Green');
    route = 'customer';
  }
  if (n === 2) {
    end(c, 'Closed', 'a0');
    agents().forEach((u) => disconnect(u));
    id = 'c0';
    const waiting = create(id, 0, 'AU-9921', 'Can I update the address for this order?');
    db.now += 2 * minute;
    route = 'customer/chat/' + waiting.id;
  }
  if (n === 3) {
    id = 'c0';
    route = 'customer/chat/' + c.id;
  }
  if (n === 4 || n === 5) {
    if (n === 4) accept(queue()[0], 'a0');
    else db.fault = 'conflict';
    route = 'agent/queue';
  }
  if (n === 11) end(c, 'Closed', 'c0');
  if (n === 12) {
    id = 'c2';
    const w = active(id);
    end(w, 'Cancelled', id);
    route = 'customer/chat/' + w.id;
  }
  if (n === 13) {
    id = 'c7';
    route = 'customer/chat/' + active(id).id;
  }
  if (n === 14 || n === 16) {
    id = 'd';
    route = n === 14 ? 'admin/agents/a0' : 'admin/analytics';
  }
  signIn(id);
  if (n === 6 || n === 7)
    send(
      c,
      { by: id, text: 'You’ll receive a text once it arrives.', id: 'demo-retry', interval: 1 },
      n === 6 ? 'fail' : 'lost',
    );
  if ([8, 9, 10].includes(n)) {
    disconnect(a);
    if (n === 8) receive(c, true);
    advance(n === 10 ? 5 : n === 9 ? 4 : 1);
  }
  if (n === 15) advance(20);
  return route;
}
if (!localStorage.getItem(key)) {
  reset();
  signIn('a0');
  save();
} else if (!view.sid && view.id) {
  signIn(view.id);
  save();
}
