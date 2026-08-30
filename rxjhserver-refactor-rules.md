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

1. build the affected project
2. grep for old symbol names
3. record failures

After each major phase:

1. test DB connectivity
2. test GS startup
3. test at least one DB-backed feature

### R11. Vietnamese method documentation (mandatory)

Every newly introduced or renamed English method must have a concise Vietnamese comment immediately above its declaration. The comment must describe the business purpose; for a Chinese compatibility wrapper, it must explicitly identify the method as a compatibility wrapper. This rule applies to all future batches and to any previously migrated method touched again.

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

## Mandatory Files

- `D:\V24 cu\refactor-english-migration-plan.md`
- `D:\V24 cu\rxjhserver-refactor-rules.md`
- `D:\V24 cu\rxjhserver-progress-log.md`
- `D:\V24 cu\rxjhserver-change-ledger.md`
