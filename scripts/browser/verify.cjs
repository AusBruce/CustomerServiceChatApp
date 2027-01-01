// Isolated verification branch only. Use the generated loopback certificate and two clean sessions.
const { chromium } = require('playwright-core');
const { createHash, randomBytes, X509Certificate } = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');
const origin = 'https://localhost:5001';
const dir = 'client/dist/verification/browser';
const files = new Set(fs.readdirSync(dir, {recursive:true})
  .filter(name => fs.statSync(path.join(dir, name)).isFile()));
let stage = 'initialization';

async function signIn(browser, username, width) {
  stage = 'registration';
  const page = await browser.newPage({viewport:{width,height:900}});
  page.setDefaultTimeout(15000);
  await page.route('**/*', route => {
    const request = route.request();
    const url = new URL(request.url());
    if (url.origin !== origin) return route.abort();
    const file = url.pathname.slice(1);
    if (files.has(file)) return route.fulfill({path:path.join(dir,file)});
    if (file.startsWith('api/') || file.startsWith('hubs/')) return route.continue();
    if (request.isNavigationRequest()) return route.fulfill({path:path.join(dir,'index.html')});
    return route.abort();
  });
  await page.goto(origin);
  const password = randomBytes(2).toString('hex') + 'Az1!';
  const registered = await page.evaluate(async body => {
    const response = await fetch('/api/account/register', {
      method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(body)
    });
    return response.status;
  }, {username,password,knownAs:username,city:'City',country:'Country',gender:'test',dateOfBirth:'1990-01-01'});
  if (registered !== 200) throw new Error();
  stage = 'browser sign-in';
  await page.locator('input[name=username]').fill(username);
  await page.locator('input[name=password]').fill(password);
  await page.locator('nav button[type=submit]').click();
  await page.waitForURL('**/members');
  await page.locator('a[href="/messages"]').waitFor();
  return page;
}

async function thread(page, peer) {
  stage = 'restored session and peer profile';
  await page.goto(origin + '/members/' + peer);
  await page.getByText('Online now').waitFor();
  stage = 'WebSocket handshake and history';
  const history = new Promise(resolve => {
    page.on('websocket', socket => {
      if (new URL(socket.url()).pathname === '/hubs/message')
        socket.on('framereceived', frame => {
          if (String(frame.payload).includes('ReceiveMessageThread')) resolve();
        });
    });
  });
  await page.getByRole('button',{name:'Message', exact:true}).click();
  await Promise.race([history, new Promise((_, reject) => setTimeout(reject,15000))]);
}

async function main() {
  const cert = new X509Certificate(fs.readFileSync('client/ssl/localhost.pem'));
  const pin = createHash('sha256').update(cert.publicKey.export({type:'spki',format:'der'})).digest('base64');
  const browser = await chromium.launch({channel:'chrome', headless:true, chromiumSandbox:true,
    args:['--ignore-certificate-errors-spki-list=' + pin]});
  try {
    const first = await signIn(browser,'first',1366);
    const second = await signIn(browser,'second',390);
    await thread(first,'second');
    await thread(second,'first');
    stage = 'two-client delivery';
    const content = randomBytes(12).toString('hex');
    await first.locator('input[name=messageContent]').fill(content);
    await first.getByRole('button',{name:'Send', exact:true}).click();
    for (const page of [first,second]) await page.getByText(content,{exact:true}).waitFor();
    await thread(second,'first');
    stage = 'reloaded conversation';
    await second.getByText(content,{exact:true}).waitFor();
    console.log('Browser WebSocket verification passed: login, presence, delivery, reload on SQL Server');
  } finally {
    await browser.close();
  }
}
main().catch(() => { console.error('Browser check failed during ' + stage); process.exitCode = 1; });
