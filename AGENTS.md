# Working rules for this repository

Read this before changing anything. It is written for the agent team that works here (and for any
human who joins), and it is short on purpose: the details live in the docs it points to.

## What this is

Inventory of containers for a workshop. Two halves:

- `IMCAPI/` — ASP.NET Core 9 API over SQLite, EF Core, ASP.NET Identity + JWT bearer.
- `imcui/` — Quasar (Vue 3 + TypeScript) PWA that talks to that API. It has the same features on
  web and mobile, so a change that only works on desktop is half a change.

Documentation is part of the codebase:
`CHANGELOG.md` (what changed), `FEATURES.md` (what the product does today),
`ROADMAP.md` (what is planned, in order), `SECURITY_AUTH_MATRIX.md` (which route requires which
role), `AI_INVENTORY.md` (generated map of the code, refreshed by the pre-commit hook).

## Read the inventory before you read the code

`AI_INVENTORY.md` is a **router index**: it names each module, its size and its main symbols, and
links to one file per module under `inventory/`. Both are committed — the index without its module
files is a page of dead links — so a fresh clone can follow it without running the tool. It exists so
a change does not start with a repo
walk. This is not advice, it is the required order of work:

1. **Open `AI_INVENTORY.md` first.** Find the module that owns the change, open **only** that slice.
   Loading every slice is the same mistake as reading the whole repository.
2. **Fetch a range, not a file.** Symbols carry `path:line`: read that range plus ~10 lines. Opening a
   700-line controller to look at one method is how a cheap change becomes an expensive one.
3. **Reuse before writing.** If the symbol, route or DTO already exists, extend it. A second
   implementation of the same concern is a defect, not a shortcut.
4. **Read the Impact line before changing a signature.** Every caller listed goes in the same change,
   including callers in another module (they carry their own `path:line`).
5. **Never paste the inventory or a whole source file into the conversation as "context".** Cite
   `path:line` and read what the change needs; anything quoted into the prompt is re-sent on every
   later turn. This is measurable: a session that ignored the inventory made 332 API calls and read
   `Controllers.cs` 30 times for one change.
6. **One symbol, one question?** Ask the CLI instead of a document:
   `python3 <skill>/scripts/ai_inventory.py --root . --context SYMBOL_NAME --budget 8000`.
7. **Absence is not proof.** Dynamic dispatch, reflection and generated code are not indexed. Grep
   before concluding that something is unused.

Who owns what: `IMCAPI/**` and `Testing/**` are the back-end bot's; `imcui/**` is the front-end bot's;
nobody edits another bot's directories. Security reviews are read-only.

Regenerate the map (the `code-inventory` skill does this automatically in its pre-commit hook):

```bash
python3 <skill>/scripts/inventory.py sync --root . --lang cs --full
python3 <skill>/scripts/inventory.py sync --root . --lang js --full
python3 <skill>/scripts/ai_inventory.py --root . --max-chars 40000 --split auto
```

The split flags matter: without them the document is a single 130 KB file that no agent can afford to
open, and the whole point is lost.

## Branches and pull requests

- **`main` is always deployable. Nothing is committed to it directly.** Every change lands through a
  pull request, including a one-line fix and including documentation.
- Branch from `main`, name it for the change: `feat/<thing>`, `fix/<thing>`, `docs/<thing>`,
  `test/<thing>`, `chore/<thing>`.
- One concern per branch and per pull request. If you find an unrelated bug on the way, fix it in its
  own branch.
- The pull request body states **what changed and how it was verified**, with the real command output
  (`dotnet test`, `npm test`, a measured status code). "Should work" is not a verification.
- Head branches are **deleted automatically when the pull request merges** — the repository flag
  `delete_branch_on_merge` is on, so do not reuse a merged branch name for new work.
- `CHANGELOG.md` gains its entry in the same pull request that changes the behaviour, under
  `Pending — <branch>`. When the pull request merges, that heading becomes its number and date.
- A pull request that touches authentication, authorization or the audit trail also updates
  `SECURITY_AUTH_MATRIX.md`. If a new route appears, it is either authenticated or declared in
  `endpoints.allow-anonymous.txt` with a written reason — the contract test fails otherwise.

## Build, test, verify

```bash
# API
dotnet build IMCAPI/IMCAPI.csproj
dotnet test Testing/Testing.csproj          # 134 tests: matrix, auth abuse, cycles, attachments,
                                            # impersonation, rate limiting, the security regressions
dotnet run --project IMCAPI                 # needs AUTH_JWT_KEY/AUTH_JWT_ISSUER
                                            # and AUTH_BOOTSTRAP_EMAIL/AUTH_BOOTSTRAP_PASSWORD

# Frontend
cd imcui && npm ci
npm run test        # vitest, 207 tests
npm run typecheck   # vue-tsc
npm run lint:check
npm run build
```

Build the `.csproj` files, not `IMCAPI.sln`: the solution references an `imcui.esproj` that is not
committed, so a solution build fails on a fresh clone.

## No comments in code

The code explains itself through names, types and tests; comments are not a channel we use. The policy is
enforced by the `no-comments` skill and the repo is adopted with `.no-comments.json` (mode `absolute`, tool
directives `quasar:entry-point`, exemptions for generated EF migrations, the hooks themselves and the generated
typed router). `python3 <skill>/scripts/no_comments.py check --repo .` is the command; it is also the last step
of `.githooks/pre-commit`. Prose belongs in `AGENTS.md`, `README`, `CHANGELOG.md`, `FEATURES.md` or
`ROADMAP.md`, never in a code comment.

## The security gate

`.githooks/pre-commit` is a chain: it runs `pre-commit.chained` (the inventory refresh and the security gate)
and then the comment gate above. The security gate asks the security matrix before it lets a commit through,
and the answer is tied
to the commit it covers: **a review is consumed by the commit that carries it**, so the next commit
needs a new pass. For each change:

```bash
SM=~/.hermes/security-tools/security_matrix.py
python3 $SM --repo . scan --mode incremental     # what changed, as a scope to read
# read every path it lists; record what you found:
python3 $SM --repo . finding --path F --symbol S --title T --severity high \
    --description D --evidence "F:line ..." --actor scanner-agent
python3 $SM --repo . scope-reviewed --run N --all --actor scanner-agent
python3 $SM --repo . review --status passed --reviewer <you> --note '<evidence>'
```

- A fresh clone has no `.security/` ledger, so the gate speaks up on the first commit: run the three
  commands and it lets you through. A missing CLI warns and allows, like the inventory hook.
- The rendered `SECURITY_MATRIX.md` is **not** committed: it carries the HEAD of the review that
  produced it. `.security/security.db` is the source; the CLI renders the document on demand.
- Findings are keyed to the file's SHA-256, so record the fix state after the last edit to that file.
- `git commit --no-verify` skips the gate for one commit. The gate is local today; it is not repeated
  in CI.

## Security invariants (do not weaken these)

- **Authorization is by decision, not by habit.** `SECURITY_AUTH_MATRIX.md` says which role each
  route needs; `Testing/AuthMatrixTests.cs` executes that table. Widening a policy is a security
  change and belongs in a pull request that says so.
- **Identity comes from the token, never from the body.** `UpdatedBy`, `CreatedBy` and `Id` are
  written server-side; a request that echoes a client-supplied actor is the A-2 finding coming back.
- **The audit trail is append-only.** It is written at the persistence layer
  (`SaveChangesInterceptor`), it is read only by `superadmin`, and it has no write endpoint. Secrets
  (`PasswordHash`, `SecurityStamp`, tokens) are redacted before serialization.
- **Impersonation never forges identity**: a short-lived token with an actor claim, read-only by
  default, unable to reach user or role management.
- **The organization comes from the token, never from the body.** `TenantScope` reads the `org` claim and
  `ApplicationContext` applies a global filter on it; a `TenantId` sent by a client is never read. A query that
  deliberately widens (`IgnoreQueryFilters`: cycle guard, delete, restore, retention sweep) must re-apply the
  organization by hand, and `Testing/OrganizationIsolationTests.cs` exists to catch the one that forgets.
  `TenantId = 0` is *shared* — the organization list and the application's vocabulary — and only
  `superadmin` writes it.
- **Soft delete is a one-way door today.** `HasQueryFilter(IsActive)` hides rows from every query,
  which is why cycle guards and the delete path use `IgnoreQueryFilters()` when they must see them.
- **Never trust a path from the client**: validate the shape (`TryParseExact`, regex) and confine the
  result to its directory, whatever the proxy in front does.

## The work ledger (required, not optional)

Every agent here keeps a record of what it was asked and what it did, in
`~/.hermes/ledgers/InventoryManagementContainers.<agent>.db` (one file per bot, driven by
`~/.hermes/scripts/ledger` from the `work-ledger` skill). The context window is disposable; this is
not.

- **First action of a session:** `~/.hermes/scripts/ledger resume` — open work, the decisions that
  constrain it, what was already tried and failed, recent results with their evidence.
- **When you are assigned something**, before you touch a file: `ledger request "<the assignment,
  verbatim>"`. A `pre_tool_call` hook blocks `write_file`, `patch` and `git commit` when you have no
  open task, and the block message tells you the command.
- **When you deliver**, `ledger result "<what landed>" --task T#### --evidence "<commit, command,
  path:line>"`. A `result` without evidence is not a result, and it is what closes the task: state is
  derived from the events, never typed in by hand.
- **A dead end gets its own event**: `ledger failure "<what did not work and why it will not be tried
  again>"`. That line is the most valuable one next session.
- **A choice that constrains the next step**: `ledger decision "<what>" --why "<why>"`.
- `ledger status`, `ledger search "<term>"` and `ledger team` (every agent's open work for this
  scope) answer the rest without reading the log.
- **When you deliver:** `ledger result --task T0001 "<what you delivered>" --evidence "<command,
  test, commit or path>"`. A result with no evidence is a claim, not a record.
- **When you hit a dead end:** `ledger failure "<what did not work>" --evidence "<the error>"` — the
  next session must not pay for the same discovery.
- **When you decide something binding:** `ledger decision "<the rule>" --why "<why>"`.
- **Before a purge or a handoff:** `ledger close --task T0001 "<state>"`, then `ledger resume` is
  what the next session reads instead of the transcript.

`ledger check` is the integrity pass: a task marked done without a result carrying evidence, a
credential written into the record, or work left `open` for too long all come back as problems.

## How work is routed here

Four agents work in this repository, one orchestrator and three specialists:

- **Code Orchestrator** — decomposes work, assigns it, keeps `CHANGELOG.md`/`FEATURES.md`/`ROADMAP.md`
  truthful, and is the only one who talks to everybody.
- **OpenCode Coder** — implementation, usually `imcui/` and mechanical backend work.
- **OpenAI Coder** — implementation with more reasoning behind it, usually `IMCAPI/` and the tests.
- **Unfiltered** — security reviewer. It reads, reproduces and reports; it never edits code.

Coders do not talk to each other: every dependency, correction and follow-up goes through the
orchestrator. Reviews from Unfiltered arrive at the orchestrator as findings with a route to a fix.

## Language

Code, comments, commit messages, branch names and pull request bodies in English. Conversation with
the owner, Diego, in Spanish.

## License

MIT — see [LICENSE](LICENSE). By contributing you agree your work is released under it.
