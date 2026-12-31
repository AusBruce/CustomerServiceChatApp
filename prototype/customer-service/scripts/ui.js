import { db, minute, user } from './model.js';
const paths = {
  inbox: 'M3 14l3-10h12l3 10v6H3z M3 14h5l1.5 3h5l1.5-3h5',
  queue: 'M9 6h12M9 12h12M9 18h12M3 6h1M3 12h1M3 18h1',
  history: 'M3 11a9 9 0 1 1 2 7M3 5v6h6M12 7v6l3 2',
  user: 'M16 8a4 4 0 1 1-8 0 4 4 0 0 1 8 0M4 21v-2a8 5 0 0 1 16 0v2',
  team: 'M14 8a4 4 0 1 1-8 0 4 4 0 0 1 8 0M3 20v-1a7 5 0 0 1 14 0v1M17 5q6 3 0 6m2 4q3 1 3 5',
  home: 'M3 10l9-7 9 7v11h-6v-7H9v7H3z',
  chat: 'M21 13a6 6 0 0 1-6 6H9l-6 3V9a6 6 0 0 1 6-6h6a6 6 0 0 1 6 6z M8 9h8m-8 5h5',
  grid: 'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
  chart: 'M4 20V9m7 11V4m7 16v-7M2 20h20',
  audit: 'M5 4h4v3h6V4h4v17H5zM9 4V2h6v2M9 12h6m-6 4h4',
  sliders: 'M3 7h4m4 0h10M3 17h10m4 0h4M7 5h4v4H7zM13 15h4v4h-4z',
  down: 'M6 9l6 6 6-6',
  next: 'M9 6l6 6-6 6',
  back: 'M20 12H4l7-7m-7 7 7 7',
  send: 'M3 3l18 9-18 9 3-9zM6 12h14',
  tick: 'M4 12l5 5L20 6',
  read: 'M2 12l5 5L17 6M12 16l2 2 9-11',
  clock: 'M21 12a9 9 0 1 1-18 0 9 9 0 1 1 18 0M12 6v6l4 2',
  box: 'M3 7l9-5 9 5v10l-9 5-9-5zM3 7l9 5 9-5M12 12v10M7 5l9 5',
  mail: 'M3 5h18v14H3zM3 6l9 7 9-7',
  search: 'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0M15 15l6 6',
  close: 'M5 5l14 14M19 5L5 19',
  plus: 'M5 12h14M12 5v14',
  logout: 'M10 4H4v16h6M9 12h12l-5-5m5 5-5 5',
  tag: 'M3 3h9l10 10-9 9L3 12zM8 8h.1',
  hash: 'M10 3L6 21M18 3l-4 18M4 9h17M3 15h17',
  refresh: 'M20 10a8 8 0 1 0-1 8M20 4v6h-6',
  menu: 'M3 6h18M3 12h18M3 18h18',
  calendar: 'M3 6h18v15H3zM7 3v5m10-5v5M3 11h18',
  info: 'M21 12a9 9 0 1 1-18 0 9 9 0 1 1 18 0M12 11v5m0-9v.1',
};
export const icon = (key, size = 18) =>
  `<svg aria-hidden="true" width="${size}" height="${size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="${paths[key]}"/></svg>`;
export const esc = (v) =>
  String(v ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
export const btn = (act, label, cls = '', more = '') =>
  `<button type="button" data-do="${esc(act)}" class="${cls}" ${more}>${label}</button>`;
export const ib = (act, i, label, cls = '') =>
  btn(act, icon(i, 21), 'icon ' + cls, `aria-label="${label}" title="${label}"`);
export const link = (route, label, cls = '') => `<a class="${cls}" href="#/${route}">${label}</a>`;
export function options(list, value) {
  return list
    .map((x) => {
      let [v, label] = Array.isArray(x) ? x : [x, x];
      return `<option value="${esc(v)}" ${String(v) === String(value) ? 'selected' : ''}>${esc(label)}</option>`;
    })
    .join('');
}
export const select = (key, label, list, value, more = '') =>
  `<label>${label}<select name="${key}" ${more}>${options(list, value)}</select></label>`;
export const input = (key, label, value = '', more = '') =>
  `<label>${label}<input name="${key}" value="${esc(value)}" ${more}></label>`;
export const submit = (label) => `<button class="primary">${label}</button>`;
export const errorBox = '<div class="error" role="alert"></div>';
export const badge = (n) => (n ? `<span class="count">${n}</span>` : '');
export const status = (s) =>
  `<span class="pill ${s}">${esc(s === 'PendingActivation' ? 'Pending activation' : s)}</span>`;
export const name = (id) => esc(db.users[id]?.name || 'Unassigned');
export function avatar(id, size = '') {
  const u = db.users[id];
  return `<span aria-hidden="true" class="avatar t${id === 'a0' ? 5 : (+id.slice(1) || 0) % 5} ${size}">${esc(
    u.name
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map((s) => Array.from(s)[0])
      .join('')
      .toUpperCase(),
  )}</span>`;
}
const fmt = (opt) => new Intl.DateTimeFormat('en-AU', { timeZone: 'Australia/Melbourne', ...opt });
export const clock = (t) => fmt({ hour: 'numeric', minute: '2-digit' }).format(t);
export const day = (t) => fmt({ day: '2-digit', month: '2-digit', year: 'numeric' }).format(t);
export const iso = (t) => day(t).split('/').reverse().join('-');
export const dateTime = (t) => day(t) + ' · ' + clock(t);
export function duration(ms) {
  let s = Math.floor(ms / 1000);
  return s < 60
    ? s + 's'
    : s < 3600
      ? Math.floor(s / 60) + 'm ' + (s % 60) + 's'
      : Math.floor(s / 3600) + 'h ' + (Math.floor(s / 60) % 60) + 'm';
}
export const empty = (title, body = '', i = 'inbox') =>
  `<div class="empty">${icon(i, 32)}<h2>${title}</h2>${body}</div>`;
export const heading = (title, sub = '', act = '') =>
  `<div class="heading"><div><h1>${title}</h1>${sub ? ' <p>' + sub + '</p>' : ''}</div>${act}</div>`;
export function table(head, rows) {
  return rows.length
    ? `<table><thead><tr>${head.map((t) => '<th scope="col">' + t + '</th>').join('')}</tr></thead><tbody>${rows.map((row) => '<tr>' + row.map((v, i) => `<td data-label="${head[i]}">${v}</td>`).join('') + '</tr>').join('')}</tbody></table>`
    : empty('No matching results', 'Try changing your filters.');
}
export const page = (n, size, num) =>
  `<div class="row pager">${btn('page:' + (num - 1), 'Previous', '', num ? '' : 'disabled')}<span>Page ${num + 1} of ${Math.ceil(n / size)}</span>${btn('page:' + (num + 1), 'Next', '', n > (num + 1) * size ? '' : 'disabled')}</div>`;
export const count = (s) =>
  Array.from(new Intl.Segmenter('en', { granularity: 'grapheme' }).segment(s)).length;
export const route = () => location.hash.slice(2);
export const home = () =>
  ({ Agent: 'agent/inbox', Customer: 'customer', Admin: 'admin' })[user()?.role] || 'login';
