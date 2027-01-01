# Verification on pull requests

[CS-012](https://github.com/AusBruce/CustomerServiceChatApp/issues/33) runs [verification](../.github/workflows/verify.yml) on GitHub-hosted Ubuntu x64 with read-only contents access, no stored checkout credentials, secrets or deployment. It cancels superseded runs for the same PR. The legacy Azure workflow remains outside this pipeline and must stay disabled.

The repository job checks all changed Markdown paths and local links, whitespace, tracked credentials and configuration, the backlog, offline delivery tests, verification controls and the new workflow. A diff containing only documentation under docs or named root guides skips both application jobs. Deletions and renames are included. Unknown paths or an empty diff select both. Use the [authenticated delivery validator](sprints/github-project-verification.md) separately for live Project comparisons.

Backend verification restores locked packages, builds Release, runs the full offline security suite and rehearses [Compose](security/fixture.md) including stop, restart and removal. [Regression tests](regression.md) then use an independent SQL Testcontainer. The [client](client-verification.md) installs the lock, compiles app and specs, builds production output outside tracked assets and runs Chrome. The retired toolchains are for legacy characterisation only.

Both jobs report measured and changed executable lines against the PR base, plus counts of changed source files absent from instrumentation. A stack layer can have no changed application lines. Review each layer and any missing files separately. No test logs, configuration or coverage files are uploaded. For failure diagnosis reproduce in a clean disposable environment. Do not publish raw exceptions. Exercise an intentional failure only in a throwaway PR and close it unmerged. Recover by reverting CI-only changes with owner approval.

## Initial hosted rehearsal · 1 January 2027

[Implementation run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121232808) on 58c9b3f passed all three jobs. Ubuntu x64 ran `scripts/local.py` check, start, ready, setup, verify, stop, start, ready, verify and remove. The independent SQL Testcontainer and two authenticated hub clients passed. Seven server tests executed, 1250/2257 lines. Linux Chrome 158 passed 4/4, 56/471 lines. These figures describe the measured legacy suite only. No application lines were added by the CI layer. The first runner selected preinstalled SDK 11.0.100. The follow-up selects SDK 10.0.405 in the job workspace, adds a Kestrel HTTPS denial check without installing trust and reports changed lines across the stack as well.

[Negative control](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121318269) failed the repository job at the isolated assertion on f79ad67. The assertion was reverted. [Documentation control](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121425227) on 0beb91a passed repository checks and skipped the two builds. Control work belongs only to [draft #121](https://github.com/AusBruce/CustomerServiceChatApp/pull/121).

This isolated documentation control expects the repository job only.
