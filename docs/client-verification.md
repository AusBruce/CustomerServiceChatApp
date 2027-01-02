# Client verification

[CS-014](https://github.com/AusBruce/CustomerServiceChatApp/issues/30) and the client portion of [CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) exercise the existing Angular app. Use Node 24.24.0, npm 11.21.3 and sandboxed Chrome for the Angular 22 target. The [migration strategy](architecture/migration-strategy.md) records the original assumptions. The [Angular matrix](https://angular.dev/reference/versions) permits Node 24.15+ within 24, TypeScript 6.0.x and RxJS 7.4+ within 7. Check the [support window](https://angular.dev/reference/releases) before release.

## Reproduce

From the repository root, run the following in a clean checkout. Set `CHROME_BIN` to the installed browser executable if automatic discovery fails.

```sh
cd client
export NG_CLI_ANALYTICS=false
npm ci --no-audit --no-fund
npm ls --all > /dev/null
node_modules/.bin/tsc -p tsconfig.app.json --noEmit
node_modules/.bin/tsc -p tsconfig.spec.json --noEmit
npm run build -- --configuration production --output-path dist/verification
npm run test:ci
test -s coverage/client/lcov.info
npm audit
```

The default output is now `dist/client/browser`. The explicit path above builds under `dist/verification/browser` and protects the historical bundle in `API/wwwroot`. That bundle still contains the original login logger. Use [the development client](../client/README.md) with fresh disposable credentials only. The build retains Bootswatch's Ubuntu stylesheet import for the browser and skips its Google Fonts fetch during compilation. Offline browsers can use the existing fallback fonts.

## Phase 2 checkpoints · 1 January 2027

Each row is a separate rollback point. Restore the matching Git revision, runtime and npm lock in an isolated checkout and rerun the commands above. Do not deploy intermediate versions. The baseline used Node 20.18.1 and npm 10.8.2 locally. Angular 18–20 used Node 22.18.0 and npm 10.9.3, then Angular 21–22 used Node 24.24.0 and npm 11.21.3. Each migration used the matching CLI, core and CDK schematics where applicable. No peer overrides remain after the baseline.

| Issue and revision | Core and compiler / CLI and builder / CDK | TypeScript | Lock entries | Chrome / measured lines | JS + CSS bytes / gzip level 9 | Audit low / moderate / high / critical |
| --- | --- | --- | ---: | --- | ---: | --- |
| Baseline `694da50` | 17.3.12 / 17.3.11 / 17.3.10 | 5.4.5 | 994 | 4/4 · 56/471 | 1,291,554 / 308,084 | 5 / 32 / 55 / 7 |
| [CS-018](https://github.com/AusBruce/CustomerServiceChatApp/issues/32) `253740e` | 18.2.14 / 18.2.21 / 18.2.14 | 5.4.5 | 1,051 | 7/7 · 138/506 | 1,323,846 / 312,615 | 7 / 29 / 32 / 4 |
| [CS-019](https://github.com/AusBruce/CustomerServiceChatApp/issues/35) `79dc5a7` | 19.2.25 / 19.2.27 / 19.2.19 | 5.7.3 | 1,118 | 7/7 · 138/506 | 1,319,684 / 313,403 | 2 / 24 / 22 / 4 |
| [CS-020](https://github.com/AusBruce/CustomerServiceChatApp/issues/38) `6b46ba5` | 20.3.36 / 20.3.43 / 20.2.14 | 5.8.3 | 1,068 | 8/8 · 184/506 | 1,331,450 / 318,016 | 0 / 23 / 7 / 3 |
| [CS-021](https://github.com/AusBruce/CustomerServiceChatApp/issues/41) `dc1d07f` | 21.2.28 / 21.2.34 / 21.2.14 | 5.9.3 | 1,080 | 11/11 · 205/506 | 1,341,875 / 320,994 | 0 / 24 / 7 / 1 |
| [CS-022](https://github.com/AusBruce/CustomerServiceChatApp/issues/46) `ca7da45` | 22.3.4 / 22.3.2 / 22.3.6 | 6.0.3 | 636 | 14/14 · 255/522 | 1,356,037 / 327,091 | 0 / 0 / 0 / 0 |

Bundle totals sum separately compressed JS and CSS files using Node zlib. Audit counts include tooling and depend on registry data at check time. The lock files are the complete resolved graph for each revision. Compare with `git diff REV^ REV -- client/package-lock.json` after substituting the desired checkpoint.

- Angular 18 removed the upload override. Clean resolution retained ng2-file-upload 7.0.1 with ngx-bootstrap 18.1.3. Synthetic file selection, manual upload callbacks, public navigation, guard refusal and reactive validation ran in Chrome.
- Angular 19 adopted the standalone default and removed unused imports. The legacy routes are eager, so no lazy chunks required migration. Upload and Bootstrap adapters moved to 8.0.0 and 19.0.2. RxJS moved to 7.8.2 at 18 and zone.js to 0.15.1 at 19.
- Angular 20 retained the application builder. The first inbox test exposed an invalid two-way optional-chain assignment. Local pagination references fixed messages, members and lists. The browser test advances the page and verifies the asynchronous result. Upload and Bootstrap adapters moved to 9.0.0 and 20.0.2.
- Angular 21 moved to explicit zone-based detection and signal tab headings. Upload and Bootstrap adapters moved to 10.0.0 and 21.2.2. Check the root modal, required login fields, rejected credentials and one HTTP loading, error and bearer chain.
- Angular 22 uses `@angular/build` with Karma 6.4.4, Jasmine 5.1.2, Chrome and LCOV. The migration keeps XHR and eager change detection explicit. Empty and deliberately failing suites each exited 1 in isolation. CDK and Material match at 22.3.6 without changing the global theme. Upload and Bootstrap adapters are 12.0.0 and 22.1.0. SignalR JS moved from 7.0.14 to 10.0.11.
- The Angular 22 production build rejected ngx-toastr 19's removed `ComponentFactoryResolver` import. The published 20.0.5 package requires Angular 21. A local [notification component](../client/src/app/notifications.ts) retains bottom-right success, error and interactive message notices. Exercise text escaping, activation, hover, stacking and expiry. No peer bypass is needed.
- Check the rendered production output at 390 and 1366 pixels, including direct route refresh, anonymous denial, form feedback, restored member navigation and thread rejoin. The isolated browser rehearsal used an ASP.NET Core 10 test hub with synthetic responses. SQL-backed transport results require a separate combined run.

At `f6b8b77`, the final fixes avoid a blank second notice on a non-text 401 and select the Messages tab after its directives register. Direct navigation worked on Angular 17 but selected About on the initial Angular 22 build. The regression test failed before correction. After correction, all 14 Chrome tests passed with 258/525 lines and 31/39 changed lines. Notification activation, message delivery and rejoining passed against the synthetic hub. Counting attempted socket connections alone could not establish the transport. The revised bundles measure 1,356,157 bytes and 327,146 compressed, up 19,062 bytes (+6.19%) from Angular 17.

At 390 × 900 the fixed navigation bar intercepted the Interests tab on both Angular 17 and 22. Below the Bootstrap medium breakpoint, the existing profile card now sits above the tabs so both remain usable. The 1366-pixel layout is unchanged. With a synthetic hub, open the member, click Message, send and receive, click Interests, then reopen Message and verify a second connection and history. Both widths passed without forced clicks. The updated production build measured 1,356,181 bytes and 327,153 compressed, up 19,069 bytes (+6.19%) from Angular 17. Chrome and coverage counts were unchanged.

Transport recheck at `6bb14e3` used two fresh Chrome contexts at 390 and 1366 pixels. With a document served from Playwright memory, Chrome blocked loopback sockets and SignalR fell back to Server-Sent Events. Granting local network access only for the isolated fixture origin in each temporary context allowed real WebSocket traffic. At both widths the test observed two incoming `ReceiveMessageThread` frames and one matching `NewMessage` frame, plus the rendered history and message. No application permissions changed.

The security scan accepts only the exact reviewed prompt dependency line in the npm lock. Separate tests reject altered values, extra literals and other files. npm still warns about deprecated glob 7 and package installation scripts. Review future changes to those scripts before approval.

Preserve third-party notices. Angular, CDK, Material and SignalR carry MIT metadata. RxJS and TypeScript use Apache-2.0. The lock also includes other licences including MPL-2.0. No distribution clearance is implied.

### Angular 20 production manifest

The isolated macOS build produced `3rdpartylicenses.txt` (28,535 bytes), `prerendered-routes.json` (18 bytes) and the following files under `browser/` in bytes.

```text
assets/user.png 2662
favicon.ico 15086
index.html 570
main-RTKCJ24Z.js 972021
media/fontawesome-webfont-3KIJVIEY.svg 444379
media/fontawesome-webfont-5GKVPAEF.woff2 77160
media/fontawesome-webfont-FMJ3VJ65.eot 165742
media/fontawesome-webfont-RJ6LE7IU.ttf 165548
media/fontawesome-webfont-Z4ARLA73.woff 98024
polyfills-5CFQRCPP.js 34585
styles-WLUTBEJI.css 324844
```

## Angular 17 rehearsal on 1 January 2027

The baseline at `6285418` reproduced TS2339 on the missing scaffold title, three import casing warnings and a production failure fetching the external stylesheet. Before removing the login model log, the console assertion alone failed in Chrome, with three other specs passing.

The corrected source passed both TypeScript checks and the production build (1.23 MB initial output) on macOS arm64 with a clean cached install using the commands above plus `--offline` on `npm ci`. Chrome Headless 159 discovered and executed four specs. All four passed. They cover the public form, restored member links, moderator link and form submission with a stubbed account service. These navigation checks cannot establish server authorisation.

Karma reported 56/471 instrumented lines (11.88%), 79/525 statements, 3/93 branches and 9/208 functions. The LCOV paths are relative to `client/` and cover the modules loaded by the spec. Review changed executable lines against this report and add positive and failure cases for changed behaviour. Flag missing files or unmeasured paths explicitly. Keep server coverage separate.

A second copy with every spec temporarily marked pending printed `0 SUCCESS` and exited 1 as required by `failOnEmptyTestSuite`. A non-empty LCOV file alone cannot prove that tests ran.

The clean case-sensitive Linux arm64 rehearsal used a disposable non-root `node:20.20.2-bookworm-slim` container at `sha256:2cf067cfed83d5ea958367df9f966191a942351a2df77d6f0193e162b5febfc0`. Only source, manifests and build/test configuration were copied into its filesystem. Only the correctly cased helper path resolved. Locked installation (929 packages), both TypeScript checks and the production build passed, with the same initial bundle filenames as macOS. Linux Chrome results require the verification workflow.
