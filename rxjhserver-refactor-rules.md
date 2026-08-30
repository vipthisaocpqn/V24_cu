# RxjhServer English Refactor Rules

Date: 2026-08-28
Primary scope: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`
Secondary related scope:

- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.DbClss`
- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.Network`
- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.bbg`
- `D:\V24 cu\RxjhServer\RxjhServer\RxjhVer24`
- `D:\V24 cu\loginServer\loginServer`
- restored SQL Server databases from `D:\V24 cu\DB\DB`
- codebase map: `D:\V24 cu\CODEBASE_MAP.md`

## Purpose

These rules define how to refactor Chinese identifiers into English without breaking the game server, its database integration, or LS/GS communication.

## Rule Set

### R1. Refactor scope comes from runtime coupling, not folder names

The main code lives under `RxjhServer\RxjhServer\RxjhServer`, but any rename must also check:

- shared database helpers
- packet code
- LS and GS protocol strings
- feature code that is referenced from `World.cs`, `Players.cs`, `NpcClass.cs`, and `Form1.cs`

### R2. Phase 1 only renames C# identifiers

Allowed:

- class names
- file names
- method names
- property names
- field names
- enum names and enum members
- delegate names

Not allowed in phase 1:

- SQL table names
- SQL column names
- stored procedure names
- database names
- config keys
- packet opcodes
- protocol command strings
- user-facing text

### R3. Every rename must be meaning-based

Do not convert names by pinyin or literal character fragments when a clearer domain meaning exists.

Preferred examples:

- `攻城战` -> `CastleSiegeEvent`
- `野外BOSS` -> `FieldBossEvent`
- `时间结束事件1` -> `HandlePreparationTimerElapsed`

Avoid vague names like:

- `Function1`
- `TempBoss`
- `ChineseNameFix`

### R4. No mass blind replace

Every rename batch must be reviewed before edit:

1. identify declaration
2. identify references
3. identify DB or protocol coupling
4. rename declaration and all references together
5. test immediately

### R5. DB-facing strings stay stable

If a method or property touches SQL with Chinese schema names, keep the SQL string unchanged unless there is an explicit DB migration plan and a restored test DB.

### R6. CODEBASE_MAP is the mapping authority

Before every batch, update and review `CODEBASE_MAP.md` for the affected GS/LS owners, callers, protocol boundary and compatibility direction. A rename is not considered mapped from a declaration search alone.

### R7. Small and legacy-risk batches

The normal target remains 20 or more related methods. A smaller batch is allowed only with complete caller/overload/collision mapping. A legacy-risk batch must include an explicit mapping table and expanded protocol, reflection and protected-surface audit.

### R6. Add comments only where they add real value

Comment when one of these is true:

- timer or state-machine logic is non-obvious
- method name still needs domain context
- function depends on DB schema or packet structure
- feature behavior is easy to misread

Comment format:

- one short sentence above the method or block
- explain purpose or dependency
- do not narrate trivial assignments

### R7. Track exact evidence for every batch

Every implementation batch must update:

- the progress log
- the change ledger
- baseline or follow-up test results

Each record must include:

- date
- batch id
- file path
- line numbers affected
- what changed
- why it changed
- test result

### R8. Stop conditions

Stop the batch and do not continue if any of these happen:

- build starts failing in unrelated files and the cause is unclear
- a renamed symbol is also used inside SQL, config, or packet text
- dependency DLL paths are unresolved
- restored DB schema contradicts assumptions

### R9. Priority order for this project

Refactor order should follow project risk:

1. small data classes in `RxjhServer`
2. self-contained feature classes in `RxjhServer`
3. helper classes under `RxjhServer.DbClss`, `RxjhServer.Network`, `RxjhServer.bbg`
4. medium-risk gameplay modules
5. high-risk hubs:
   - `World.cs`
   - `Players.cs`
   - `NpcClass.cs`
   - `Form1.cs`

### R10. Build and runtime verification standards

After each batch:

1. build both GS and LoginServer with `Debug|x86`; a cross-server batch is not verified by only one project
2. grep for old symbol names
3. record failures
4. update `CODEBASE_MAP.md`, the migration plan, progress log and change ledger with verified facts

After each major phase:

1. test DB connectivity
2. test GS startup
3. test at least one DB-backed feature

### R11. Vietnamese method documentation (mandatory)

Every newly introduced or renamed English method must have a concise Vietnamese comment immediately above its declaration. The comment must describe the business purpose; for a Chinese compatibility wrapper, it must explicitly identify the method as a compatibility wrapper. This rule applies to all future batches and to any previously migrated method touched again.

### R12. Git backup before risky changes (mandatory)

Before every batch that changes runtime symbols, network callers, packet adapters, or shared state, verify that the current source is committed and pushed to the configured remote. If relevant changes are uncommitted, create a checkpoint commit before starting the risky batch.

### R13. Git checkpoint after every batch (mandatory)

After audit and both `Debug|x86` builds pass, commit the batch with a clear message and push it to `origin/main`. Verify that the remote branch points to the pushed commit before starting the next batch. A build pass without a remote checkpoint is not a completed batch.

### R14. Git history protection (mandatory)

Never use force-push, `git reset --hard`, history rewriting, or destructive checkout commands during refactoring. Restore work only from an identified commit or tag, and preserve later commits unless the user explicitly requests another recovery strategy.

### R15. Git scope and secret protection (mandatory)

Keep runtime configuration, credentials, private endpoints, generated output, archives and unrelated workspace data out of the source repository unless explicitly approved. Review staged paths and diff statistics before every commit; do not commit secrets merely because a file is present locally.

## Naming Standard

- Classes: PascalCase nouns
- Methods: PascalCase verbs or verb phrases
- Properties: PascalCase nouns
- Fields: keep existing project style unless the containing file is being cleaned safely
- Enums: PascalCase singular type names and PascalCase members

## Documentation Standard

- Plan file: strategy and phase status
- Rules file: stable governance
- Progress log: chronological narrative
- Change ledger: file and line evidence

### R16. GitHub account selection and automatic backup (mandatory)

- The canonical GitHub account is `vipthisaocpqn`; `origin` must remain `https://github.com/vipthisaocpqn/V24_cu.git` without an embedded username or token.
- Git Credential Manager must use one persisted credential for this host. Remove stale credentials for other GitHub usernames; never embed a PAT in a remote URL, source file, command log, or commit.
- If Git asks `Select an account`, do not retry blindly: clean stale credentials, authenticate the canonical account once, then verify with a non-interactive remote check.
- A batch is incomplete until its local commit is pushed to `origin/main` and the remote commit is verified.

### R17. Continuous execution (mandatory)

- A passing build is a checkpoint, not the end of the work session. After recording the batch and verifying its remote commit, immediately select the next mapped GS/LS workflow.
- Do not ask for confirmation between safe batches. Pause only for a concrete compiler, protocol, reflection, credential or protected-surface risk that cannot be resolved without changing scope.

## Mandatory Files

- `D:\V24 cu\refactor-english-migration-plan.md`
- `D:\V24 cu\rxjhserver-refactor-rules.md`
- `D:\V24 cu\rxjhserver-progress-log.md`
- `D:\V24 cu\rxjhserver-change-ledger.md`
