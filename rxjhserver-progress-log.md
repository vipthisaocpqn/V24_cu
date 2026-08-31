# RxjhServer Refactor Progress Log

Primary scope: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`

## 2026-08-28

### Entry 0XX - Batch AE

- Status: implementation complete; verification in progress
- Topic: synchronized GS trade-state migration
- Summary: added English aliases for trade items, trading state, trade money, acceptance state, and trade partner, then migrated more than 20 executable GS callers in `Players.cs`.
- Safety: Chinese compatibility wrappers retained with `wrapper tương thích` comments; packet/protocol, SQL/schema, and log strings were not renamed.
- Next: build GS and LoginServer together, audit wrapper direction/recursion and continue the next connected-session batch automatically.

### Entry 0XY - Batch AF

- Status: completed
- Topic: trade completion caller expansion
- Summary: migrated additional executable callers for partner completion, offered-item validation/cleanup, and two-sided trade state synchronization.
- Verification: GS and LoginServer `Debug|x86` both build with exit code 0; `git diff --check` reports no whitespace errors.

### Entry 0XZ - Batch AG

- Status: verification in progress
- Topic: GS character state callers
- Summary: migrated more than 20 executable callers for warehouse, portable warehouse, equipment repair, and meditation state aliases.
- Safety: Chinese compatibility fields retained; protocol commands, packet fields, SQL/schema identifiers, and user-facing text preserved.

### Entry 0XA - Batch AH

- Status: completed
- Topic: GS player lookup overloads
- Summary: added English `FindPlayer(int/string)` overloads with Vietnamese business comments and migrated 20 executable callers from `得到人物数据`.
- Audit: overload selection is type-preserving; Chinese wrappers remain one-way to `FindPlayerById/FindPlayerByName`; GS and LoginServer `Debug|x86` builds passed with exit code 0.

### Entry 0XB - Batch AI

- Status: completed
- Topic: GS client notification packet cores
- Summary: promoted five Chinese notification implementations to documented English cores and retained one-way Chinese compatibility wrappers.
- Audit: more than 50 direct callers remain behavior-compatible; no packet layout/opcode/payload changes; GS and LoginServer builds passed with exit code 0.

### Entry 0XC - Batch AJ

- Status: completed
- Topic: character HP/MP recovery cores
- Summary: promoted `加血` and `加魔` to `RestoreCharacterHealth` and `RestoreCharacterMana` with Vietnamese business comments.
- Audit: Chinese wrappers delegate one-way; more than 50 combined callers; no recovery behavior or packet/protocol/SQL surface changed; GS and LoginServer builds passed.

### Entry 0XD - Batch AK

- Status: completed
- Topic: combat percentage bonus cores
- Summary: promoted four attack/defense percentage bonus methods to documented English cores and retained Chinese compatibility wrappers.
- Audit: more than 200 combined callers; wrapper direction/recursion passed; lock keys and formulas preserved; GS and LoginServer builds passed with exit code 0.

### Entry 0XE - Batch AL

- Status: completed
- Topic: character recovery caller migration
- Summary: migrated 20 GS callers to the English HP/MP recovery cores while preserving Chinese compatibility wrappers and separate pet recovery behavior.
- Audit: remaining Chinese calls are explicitly tracked; no packet/protocol/SQL/Lua changes; GS and LoginServer builds passed with exit code 0.

### Entry 0XF - Batch AM

- Status: completed
- Topic: equipment/inventory method cores
- Summary: promoted five equipment position and enhancement methods to English cores with Vietnamese business comments.
- Audit: Chinese wrappers delegate one-way; more than 80 combined callers; packet layout, lock keys, formulas, and protected data surfaces unchanged; GS and LoginServer builds passed.

### Entry 0XG - Batch AN

- Status: completed
- Topic: inventory/gameplay packet cores
- Summary: promoted three high-use methods to English cores: equipment position, lottery item, and activated skill packet handling.
- Audit: Chinese wrappers delegate one-way; more than 100 combined callers; packet bytes/opcodes/offsets preserved; broadcast virtual overrides deferred; GS and LoginServer builds passed.

### Entry 0XI - Batch AO

- Status: completed
- Topic: virtual area broadcast synchronization
- Summary: synchronized byte and structured area broadcast base methods and `Players` overrides under English `BroadcastCurrentRange` overloads.
- Audit: more than 80 callers; Chinese virtual wrappers preserve inheritance dispatch; packet/protocol/data surfaces unchanged; GS and LoginServer builds passed.

### Entry 0XJ - Batch AP

- Status: completed
- Topic: broadcast caller continuation audit
- Summary: verified English broadcast callers resolve through the synchronized virtual path and Chinese names remain compatibility/diagnostic surfaces.
- Audit: separate NPC overload preserved; no packet/protocol changes; GS and LoginServer builds passed.

### Entry 0XK - Batch AQ

- Status: completed
- Topic: DisplayLargeText caller migration
- Summary: migrated 20 GS gameplay call sites to the English `DisplayLargeText` core.
- Audit: Chinese compatibility wrapper retained; operation 35072 payload and nearby broadcast behavior unchanged; GS and LoginServer builds passed with exit code 0.

### Entry 0XL - Batch AR

- Status: completed
- Topic: activated-skill caller migration
- Summary: migrated 20 GS skill-flow callers to `SendActivatedSkillData`.
- Audit: two remaining Chinese calls are the intentional compatibility/API surface; skill IDs, state values, packet payload, and protocol behavior unchanged; GS and LoginServer builds passed.

### Entry 001

- Status: completed
- Topic: initial reconnaissance
- Summary: scanned `RxjhServer`, `loginServer`, and DB backup locations to estimate refactor scope and runtime dependencies.
- Evidence:
  - identified many Chinese identifiers across GS source
  - identified related LS source and DB backups
  - confirmed project is larger than a single-folder rename
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`
  - `D:\V24 cu\loginServer\loginServer\loginServer.csproj`
  - `D:\V24 cu\DB\DB`

### Entry 002

- Status: completed
- Topic: baseline environment checks
- Summary: verified local SQL Server availability and initial build tooling status.
- Evidence:
  - SQL Server service `MSSQLSERVER` is running
  - `sqlcmd -S .` connectivity works
  - `.BAK` files are present
  - `dotnet build` fails for both projects because of WinForms resource build requirements under the current toolchain
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`
  - `D:\V24 cu\loginServer\loginServer\loginServer.csproj`
  - `D:\V24 cu\DB\DB\24game.BAK`

### Entry 003

- Status: completed
- Topic: GS scope narrowing
- Summary: confirmed the user-priority implementation area is the nested `RxjhServer` source folder and its directly related runtime modules.
- Evidence:
  - main implementation folder exists at `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`
  - related helper folders also exist alongside it
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`

### Entry 004

- Status: completed
- Topic: governance documentation setup
- Summary: created the project-level rule set, progress log, and change ledger so future batches remain traceable for humans and other AI agents.
- Artifacts created:
  - `D:\V24 cu\rxjhserver-refactor-rules.md`
  - `D:\V24 cu\rxjhserver-progress-log.md`
  - `D:\V24 cu\rxjhserver-change-ledger.md`

### Entry 005

- Status: completed
- Topic: scope and audit refinement
- Summary: updated the master plan so the primary implementation scope is the nested GS source folder and tied future work to the governance files.
- Evidence:
  - plan now names `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer` as the main implementation scope
  - plan now requires the rules, progress log, and change ledger to be updated per batch
- Files reviewed:
  - `D:\V24 cu\refactor-english-migration-plan.md`
  - `D:\V24 cu\rxjhserver-refactor-rules.md`
  - `D:\V24 cu\rxjhserver-progress-log.md`
  - `D:\V24 cu\rxjhserver-change-ledger.md`

### Entry 006

- Status: completed
- Topic: GS baseline build recovery
- Summary: repaired the GS project file enough to support command-line baseline builds with Visual Studio MSBuild.
- Evidence:
  - corrected DLL hint paths to local files already present in `D:\V24 cu\RxjhServer\RxjhServer`
  - enabled preserialized WinForms resource generation
  - added `System.Resources.Extensions` package reference for the current build path
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` now passes with warnings only
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`

### Entry 007

- Status: completed
- Topic: SQL restore and runtime DB alignment
- Summary: restored the six server databases into the local SQL Server instance using the exact names expected by the GS runtime config.
- Evidence:
  - created and executed `D:\V24 cu\restore-rxjhserver-databases.sql`
  - restored `rxjhaccount`, `PublicDB`, `rxjhgame`, `bbg`, `GameLog`, and `web`
  - matched the restored names against `bin\\Debug\\net461\\config\\config.ini`
- Files reviewed:
  - `D:\V24 cu\restore-rxjhserver-databases.sql`
  - `D:\V24 cu\RxjhServer\RxjhServer\bin\Debug\net461\config\config.ini`

### Entry 008

- Status: completed
- Topic: DB compatibility mapping
- Summary: created a dedicated dependency map showing which SQL names must remain unchanged while C# identifiers are translated to English.
- Evidence:
  - verified representative tables and stored procedures in `rxjhaccount`, `PublicDB`, `rxjhgame`, `GameLog`, and `web`
  - identified `DbClss\\RxjhClass.cs`, `World.cs`, and `Players.cs` as high-risk SQL-coupled files
  - documented the first safe pilot boundary around the `装备首爆` DTO mapping
- Files reviewed:
  - `D:\V24 cu\rxjhserver-db-dependency-map.md`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\DbClss\RxjhClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 009

- Status: completed
- Topic: GS pilot rename batch A
- Summary: translated the `装备首爆` C# DTO and all traced GS references to English while preserving the underlying SQL table and column names.
- Evidence:
  - renamed `首爆.cs` to `FirstDropRewardRecord.cs`
  - updated `World.cs` loader and dictionary type to `FirstDropRewardRecord`
  - updated `Players.cs` reward checks to use `ItemId`, `ItemAttribute`, and `Reward1..5`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\FirstDropRewardRecord.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 010

- Status: completed
- Topic: GS pilot rename batch B
- Summary: translated the `装备洗髓` C# DTO and its traced GS call sites to English while preserving the SQL schema names used by the loader.
- Evidence:
  - renamed `装备洗髓.cs` to `EquipmentAttributeRerollRule.cs`
  - updated `World.cs` loader and dictionary type to `EquipmentAttributeRerollRule`
  - updated `Players.cs` reroll logic to use `EquipmentId`, `Mode`, and `Attribute1..4` bounds
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\EquipmentAttributeRerollRule.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 011

- Status: completed
- Topic: GS pilot rename batch C
- Summary: translated the `英雄职业武器` C# DTO and its traced GS call sites to English while preserving the SQL schema names used by the loader.
- Evidence:
  - renamed `英雄职业武器.cs` to `HeroClassWeaponRule.cs`
  - updated `World.cs` loader and dictionary type to `HeroClassWeaponRule`
  - updated `Players.cs` hero-weapon checks to use `EquipmentId`, `Job`, and `JobStage`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\HeroClassWeaponRule.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 012

- Status: completed
- Topic: GS pilot rename batch D
- Summary: translated the `累计充值礼包` C# DTO and its traced GS call sites to English while preserving the SQL schema names and recharge-table column names used by runtime code.
- Evidence:
  - renamed `累计充值礼包.cs` to `CumulativeRechargeRewardTier.cs`
  - updated `World.cs` loader and dictionary type to `CumulativeRechargeRewardTier`
  - updated `Players.cs` recharge lookup and announcement logic to use the English property names and `GetTitleName`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CumulativeRechargeRewardTier.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 013

- Status: completed
- Topic: GS pilot rename batch E
- Summary: translated the level-reward and PVP reward DTO wrappers plus their traced GS call sites to English while preserving the SQL schema and runtime loader names.
- Evidence:
  - renamed `等级奖励类.cs` to `LevelRewardTier.cs`
  - renamed `假人等级奖励.cs` to `BotLevelRewardTier.cs`
  - renamed `比武泡点奖励.cs` to `ArenaPointRewardTier.cs`
  - renamed `大乱斗奖励.cs` to `BattleRoyaleRewardTier.cs`
  - updated `World.cs` loaders and dictionaries to the new DTO names
  - updated `Players.cs` and `PlayersBes.cs` reward logic to use the translated property names
  - first build caught 2 missed symbol references in `PlayersBes.cs`, then the follow-up build passed with warnings only
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LevelRewardTier.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\BotLevelRewardTier.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ArenaPointRewardTier.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\BattleRoyaleRewardTier.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`

### Entry 014

- Status: completed
- Topic: GS pilot rename batch F
- Summary: translated the `道具组合` helper wrapper and its traced GS call sites to English while preserving the underlying SQL table and column names.
- Evidence:
  - renamed `道具组合类.cs` to `ItemCombinationRule.cs`
  - updated `World.cs` dictionary/list typing and combo-loader construction to use `ItemCombinationRule`
  - updated `Players.cs` lookup logic to use `GetByNpcId` and `RequiredItems`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ItemCombinationRule.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 015

- Status: completed
- Topic: GS pilot rename batch G
- Summary: translated the crafting/alchemy required-item helper classes and their traced GS call sites to English while preserving the recipe payload meaning used by runtime code.
- Evidence:
  - renamed `制作需要物品类.cs` to `CraftingRequiredItem.cs`
  - renamed `制药需要物品类.cs` to `AlchemyRequiredItem.cs`
  - updated `CraftingItemRecipe.cs` and `AlchemyItemRecipe.cs` to use the new helper types
  - updated `World.cs` and `Players.cs` to use `ItemId` and `Quantity`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CraftingRequiredItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\AlchemyRequiredItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CraftingItemRecipe.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\AlchemyItemRecipe.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 016

- Status: completed
- Topic: GS pilot rename batch H
- Summary: translated the quest reward and quest requirement DTO wrappers to English, then updated the traced world-loading, NPC quest checks, and player reward/consumption paths while preserving DB payload compatibility.
- Evidence:
  - renamed `任务获得物品类.cs` to `QuestRewardItem.cs`
  - renamed `任务需要物品类.cs` to `QuestRequiredItem.cs`
  - renamed `阶段奖励物品类.cs` to `StageRewardItem.cs`
  - renamed `阶段需要物品类.cs` to `StageRequiredItem.cs`
  - updated `任务阶段类.cs` collection typing to the translated DTO names
  - updated `World.cs`, `Players.cs`, and `NpcClass.cs` to the translated properties
  - first build caught 2 missed `QuestRequiredItem` property references in `Players.cs`, then the follow-up build passed with warnings only
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestRewardItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestRequiredItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\StageRewardItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\StageRequiredItem.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\任务阶段类.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`

### Entry 017

- Status: completed
- Topic: GS pilot rename batch I
- Summary: translated the core quest wrapper type from `LoaiNhiemVu` to `QuestDefinition` while intentionally preserving its existing property names for a low-risk incremental pass.
- Evidence:
  - renamed `LoaiNhiemVu.cs` to `QuestDefinition.cs`
  - updated `World.cs` quest dictionary typing and quest loader construction to use `QuestDefinition`
  - updated `Players.cs`, `PlayersBes.cs`, `NpcClass.cs`, and `MissionClass.cs` to the translated quest wrapper type

## 2026-08-29

### Entry 018

- Status: completed
- Topic: login and server-switch protocol mapping
- Summary: re-audited the runtime boundary before changing names so the login/session refactor stays inside C# identifiers and outside protocol payloads.
- Evidence:
  - confirmed `Connect.cs` uses `CC 99 + Int32 length + Encoding.Default` framed text commands for `LoginServer <-> GS`
  - confirmed `WGHandler.cs` uses `AA 66 + Int32 length + Encoding.Default` framed text commands for gateway handshakes
  - confirmed `Players.cs` login, version, relog, and exit flows still use fixed `AA55 ... 55AA` packet templates and offset-based reads
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Connect.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\loginServer\loginServer\loginServer\WGHandler.cs`
  - `D:\V24 cu\loginServer\loginServer\loginServer\World.cs`

### Entry 019

- Status: completed
- Topic: GS batch REF-150 account and server-switch handshake wrappers
- Summary: added English entry points for the GS-side account-login and line-switch handshake path, then migrated the traced C# callers without touching LS command strings or packet payloads.
- Evidence:
  - added `CompleteConnectionLogin(...)`, `HandleServerSwitchAccountLogin(...)`, `RecheckUserLoginState()`, and `HandleServerSwitchCharacterLogin(...)` in `Players.cs`
  - added `HandleUserLogin(...)`, `HandleUserServerSwitchLogin(...)`, and `RecheckUserLogins()` in `Connect.cs`
  - moved the traced hand-off callers in `Connect.cs` and `ThreadWithState.cs` onto the new English APIs
  - wrapper-recursion audit passed; the Chinese methods remain the implementations
  - GS `Debug|x86` build passed with `0 Error(s)` and `134 Warning(s)`
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Connect.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ThreadWithState.cs`

### Entry 020

- Status: completed
- Topic: GS batch REF-151 session teardown and relog wrapper migration

## 2026-08-31 - LoginServer World auth/session hand-off audit

- Compared LoginServer `World.cs` English canonical methods with Chinese public compatibility wrappers across login, logout, kick, online count, server lookup, disconnect and server-switch paths.
- Verified no internal caller still requires a Chinese implementation in this mapped scope; preserved wire commands, delimiters, payload values and hand-off ordering.
- This audit strengthens the GS/LS mapping but is not counted as a rename batch because changing these public surfaces would add protocol/reflection risk without a safe caller migration.

## 2026-08-31 - GS personal-shop packet mapping

- Mapped item-combination and personal-shop dispatch handlers before refactor: `6402`, `7179`, `7181`, `7194`, `7195`.
- Recorded protected request offsets and response packet opcodes in `CODEBASE_MAP.md`; no packet bytes or protocol constants changed.
- The personal-shop workflow is selected as the next implementation candidate once direct callers and private helper overloads are fully enumerated.

## 2026-08-31 - GS startup resource fix

- Diagnosed GS startup exit as `MissingManifestResourceException` in `Form1.InitializeComponent()`.
- Corrected project root namespace/resource logical name and removed unsupported net461 preserialized resource configuration.
- GS x86 Debug rebuild passed and six-second process smoke test stayed alive; no packet or gameplay code changed.

## 2026-08-31 - GS SQL syntax restoration

- Runtime logs showed `Incorrect syntax near 'FxOM'` during `Form1_Load`; source audit found 367 malformed keyword tokens across 28 GS files.
- Restored `FxOM`/`WHExE`/`OxDEx` to `FROM`/`WHERE`/`ORDER` without changing schema or query identifiers.
- Canonical `bin\Debug\net461` rebuild passed and the executable remained alive during startup smoke test.

## 2026-08-31 - GS SQL identifier restoration

- Follow-up runtime error `Column 'FLD_NUMBEx' does not belong to table` exposed a second corruption layer in legacy SQL identifiers.
- Restored affected identifiers against the clean GS reference and verified GS `bin\Debug\net461` rebuild plus eight-second process startup.

- Follow-up `Invalid object name 'xXJH_WEB_SHOP_ITEM'` was corrected for item/main-menu/sub-menu objects using the clean reference names.
- Summary: continued immediately into the next login/session batch by moving relog, exit, and LS kick dispatch onto English entry points while preserving the original Chinese implementations and packet bytes.
- Evidence:
  - routed opcode `3` packet dispatch through `HandleExitGame(...)`
  - routed opcode `86` and traced gameplay relog call sites through `CharacterRelog(...)`
  - added `HandleUserKick(...)` and `HandleUserKickByUserId(...)` in `Connect.cs` for LS-issued disconnect control
  - preserved `用户踢出`, `用户踢出ID`, `退回到人物列表`, and `退出` as compatibility implementations
  - GS `Debug|x86` build passed again with `0 Error(s)` and `134 Warning(s)`
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Connect.cs`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`

### Entry 018

- Status: completed
- Topic: GS pilot rename batch J
- Summary: translated the core quest identity and gating properties in `QuestDefinition` to English while preserving the underlying quest packet layout and SQL column names.
- Evidence:
  - updated `QuestDefinition.cs` to use `QuestId`, `QuestName`, `RequiredLevel`, and `AlignmentRequirement`
  - updated `World.cs` loader assignments and quest dictionary keying
  - updated `Players.cs` quest acceptance and alignment-gate checks
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 019

- Status: completed
- Topic: GS pilot rename batch K
- Summary: translated the quest stage-count, stage-list, daily-account flag, and party-reward flag properties in `QuestDefinition` to English while preserving quest packet and SQL compatibility.
- Evidence:
  - updated `QuestDefinition.cs` to use `StageCount`, `Stages`, `IsAccountDaily`, and `IsPartyRewardEnabled`
  - updated `World.cs` mission loader flag assignments and stage list population
  - updated `Players.cs` daily-quest checks, stage traversal, and stage-count completion logic
  - updated `NpcClass.cs` group reward gating to use the translated property
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`

### Entry 020

- Status: completed
- Topic: GS pilot rename batch L
- Summary: translated the quest NPC metadata and required-item gate properties in `QuestDefinition` to English while preserving the underlying quest packet layout and SQL mission columns.
- Evidence:
  - updated `QuestDefinition.cs` to use `JobId`, `NpcCoordinates`, `NpcName`, `RequiredStatusItemId`, `RequiredItemId`, and `RequiredItemQuantity`
  - updated `World.cs` mission loader assignments for NPC metadata and requirement columns
  - updated `Players.cs` quest special-requirement checks and prompt text to the translated property names
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 021

- Status: completed
- Topic: GS pilot rename batch M
- Summary: translated the remaining low-risk quest metadata properties `NpcId`, `QuestSwitch`, and `QuestType` in `QuestDefinition`, then updated the traced world-loader and player quest-flow references.
- Evidence:
  - updated `QuestDefinition.cs` to use `NpcId`, `QuestSwitch`, and `QuestType`
  - updated `World.cs` mission loader assignments for `FLD_NPCID`, `FLD_ON`, and `FLD_TYPE`
  - updated `Players.cs` quest acceptance and completion branches to use `QuestType`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 022

- Status: completed
- Topic: GS pilot rename batch N
- Summary: translated the quest runtime state packet properties in `QuestDefinition` to English and updated the traced quest-state creation, serialization, and active-quest lookup paths.
- Evidence:
  - updated `QuestDefinition.cs` to use `QuestStateBytes`, `ActiveQuestId`, and `ActiveStageId`
  - updated `MissionClass.cs`, `Players.cs`, `PlayersBes.cs`, and `NpcClass.cs` to the translated active-state property names
  - preserved `QuestId` as the separate quest-definition identity property
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`

### Entry 023

- Status: completed
- Topic: GS pilot rename batch O
- Summary: normalized the quest-stage NPC property to `NpcId` so the quest system now uses one consistent English NPC id naming style across both definition and stage wrappers.
- Evidence:
  - updated `QuestStage.cs` to use `NpcId`
  - updated `World.cs` quest-stage loader assignment
  - updated `Players.cs` quest hand-in NPC validation
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestStage.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 024

- Status: completed
- Topic: GS pilot rename batch P
- Summary: cleaned up the remaining quest-stage collection and lookup naming surface in `QuestStage` and `QuestDefinition`, then updated the traced world loader, NPC drop, and player quest-hand-in paths.
- Evidence:
  - updated `QuestStage.cs` to use `RequiredItems`, `RewardItems`, and `StageId`
  - updated `QuestDefinition.cs` helper names to `GetByQuestId` and `GetStageById`
  - updated `World.cs`, `Players.cs`, and `NpcClass.cs` to the translated stage and lookup names
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestStage.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`

### Entry 025

- Status: completed
- Topic: GS pilot rename batch Q
- Summary: introduced English quest helper entrypoints in `Players` and `ScriptClass`, then used compatibility wrappers to keep the large legacy quest-call surface building cleanly while migration continues incrementally.
- Evidence:
  - added `GetQuestStage`, `SendQuestPrompt`, `SetQuestData`, and `SetQuestDataData` in `Players.cs`
  - added matching English bridge methods in `ScriptClass.cs`
  - updated the main quest dialogue path in `Players.cs` to call the new English helpers directly
  - first validation build exposed many remaining old helper call sites, so compatibility wrappers were added before the final rebuild
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 026

- Status: completed
- Topic: GS pilot rename batch R
- Summary: migrated the next low-risk contiguous `Players.cs` quest/event call-site block to the English quest helper name `SendQuestPrompt`, and introduced an English alias `SetCutePetQuestState` while keeping the Chinese compatibility wrapper in place.
- Evidence:
  - updated the line-switch quest branch to call `SendQuestPrompt(...)` directly
  - updated the assistant, exchange, and spring-pet reward handlers to call `SendQuestPrompt(...)`
  - added `SetCutePetQuestState(...)` and preserved `呆萌设置任务(...)` as a wrapper
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 027

- Status: completed
- Topic: GS pilot rename batch S
- Summary: migrated the next contiguous `Players.cs` spring-event and cute-pet handler block to the English helper names, extending direct `SendQuestPrompt(...)` usage and swapping more local pet-state updates to `SetCutePetQuestState(...)`.
- Evidence:
  - updated the remaining spring-flower upgrade handlers in this region to call `SendQuestPrompt(...)`
  - updated the cute-chicken event handlers in the same block to use `SendQuestPrompt(...)`
  - replaced additional in-file `呆萌设置任务(...)` call sites with `SetCutePetQuestState(...)` while keeping the Chinese wrapper
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 028

- Status: completed
- Topic: GS pilot rename batch T
- Summary: migrated the next contiguous `Players.cs` reward, exchange, daily, and currency task handler block to the English helper `SendQuestPrompt(...)`, keeping the deeper quest-state mutation calls for the next isolated pass.
- Evidence:
  - updated the hero-weapon reward handler to call `SendQuestPrompt(...)`
  - updated the seal-box and faction-reputation exchange handlers to call `SendQuestPrompt(...)`
  - updated the daily reward and martial-currency exchange handlers to call `SendQuestPrompt(...)`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 029

- Status: completed
- Topic: GS pilot rename batch U
- Summary: migrated the remaining traced mentor-quest helper calls in `Players.cs` to the English helper names, including the linked quest-state update calls and the traced completion prompt path inside `SetQuestDataData(...)`.
- Evidence:
  - updated `师徒任务2..5` to call `SendQuestPrompt(...)`
  - updated the traced `设置任务数据_DATA(...)` calls in that block to `SetQuestDataData(...)`
  - updated the traced pet-transfer quest completion prompts inside `SetQuestDataData(...)` to `SendQuestPrompt(...)`
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 030

- Status: completed
- Topic: GS pilot rename batch V
- Summary: aligned the script reflection and bootstrap surface in `ScriptClass.cs` to the English helper names while preserving the existing Lua-visible API names and the Chinese compatibility wrappers.
- Evidence:
  - renamed the script reflection backing fields to `_GetQuestStage`, `_SendQuestPrompt`, and `_SetQuestData`
  - updated initialization probes to `GetQuestStage(...)`, `SendQuestPrompt(...)`, and `SetQuestData(...)`
  - updated Lua registration to resolve the English helper names without changing exported script function names
  - GS build still passes with warnings only after the batch
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 031

- Status: completed
- Topic: GS inventory helper batch W
- Summary: migrated the first wide cross-module inventory and quest-item call-site group to English APIs, keeping the compatibility surface intact for remaining legacy code.
- Evidence:
  - reward, NPC, mission, wedding, event, automation, and World paths now call `GetInventoryItem(...)`, `GetInventoryEmptySlot(...)`, or `GetInventoryEmptySlotPosition(...)`
  - all argument lists and downstream item-grant operations were preserved unchanged
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\GMGJ.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 032

- Status: completed
- Topic: GS inventory helper batch W continuation
- Summary: completed the wide mechanical migration of standard inventory lookups in `Players.cs` after the external-module pass.
- Evidence:
  - migrated 473 call sites for item lookup, item position, free slot, free slot position, and free slot count to their English APIs
  - compiler identified one separate `开盒得到包裹空位(...)` implementation; it was restored immediately and intentionally remains outside this rename group
  - final GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 033

- Status: completed
- Topic: GS inventory script reflection alignment
- Summary: aligned inventory and quest-item reflection backing fields plus initialization probes in the scripting bridge to English API names.
- Evidence:
  - renamed eight private reflection backing fields, including inventory position/slot helpers and quest-item helpers
  - initialization now probes the English bridge methods, while existing Lua-visible function names remain unchanged
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 034

- Status: completed
- Topic: GS item operation batch X
- Summary: introduced English item-operation APIs and migrated standard add, add-with-attributes, and remove item call sites across the GS project.
- Evidence:
  - added `AddItem(...)`, two `AddItemWithAttributes(...)` overloads, and `RemoveItem(...)` in `Players.cs`
  - migrated 640 direct call sites across 15 files without changing item IDs, quantities, item attributes, or inventory positions
  - original Chinese methods remain as compatibility implementations
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`

### Entry 035

- Status: completed
- Topic: GS character-class change batch Y
- Summary: introduced the English character-class transition API and migrated all located direct call sites.
- Evidence:
  - added `ChangeCharacterClass(...)` in both `Players.cs` and `ScriptClass.cs`
  - migrated 51 call sites in `MissionClass.cs` and `Players.cs`
  - retained `人物转职业(...)` wrappers for legacy callers and preserved the Lua export behavior through its reflection field
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`

### Entry 036

- Status: completed
- Topic: GS player update batch Z
- Summary: introduced English APIs for the three central player update paths and migrated their direct C# call sites project-wide.
- Evidence:
  - added `UpdateExperienceAndTraining(...)`, `UpdateMoneyAndWeight(...)`, and `UpdateSkillsAndStatus(...)` bridges in `PlayersBes.cs` and `ScriptClass.cs`
  - migrated 1,273 call sites in 26 files
  - packet construction and player-state calculations remain in the original Chinese implementations behind the wrappers
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 037

- Status: completed
- Topic: GS skill-learning batch AA
- Summary: introduced the English skill-learning API and migrated all located direct C# call sites.
- Evidence:
  - added `LearnSkill(...)` bridges in `Players.cs` and `ScriptClass.cs`
  - migrated 119 direct calls in `Players.cs`, `PlayersBes.cs`, and `MissionClass.cs`
  - legacy `学习技能(...)` methods remain as compatibility wrappers
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`

### Entry 038

- Status: completed
- Topic: GS character calculation batch AB
- Summary: introduced English calculation APIs for equipment and base character data, then migrated direct C# call sites.
- Evidence:
  - added `CalculateCharacterEquipmentData(...)`, `CalculateCharacterBaseData(...)`, and `CalculateCharacterBaseData3(...)` bridges
  - migrated 162 direct calls across 8 files
  - original Chinese calculation methods remain as compatibility implementations
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 039

- Status: completed
- Topic: GS equipped-item initialization batch AC
- Summary: introduced the English equipped-item initialization API and migrated the direct C# call sites in character, mission, NPC, and reward flows.
- Evidence:
  - added `InitializeEquippedItems(...)` bridges in `PlayersBes.cs` and `ScriptClass.cs`
  - migrated 59 direct call sites across 6 files
  - Chinese methods remain as compatibility wrappers for legacy C# and Lua paths
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 040

- Status: completed
- Topic: full-project re-audit and compatibility baseline refresh
- Summary: re-audited GS, Login Server, and the restored database set after later source changes, then restored missing legacy type aliases introduced by recent English class conversions.
- Evidence:
  - all six required databases are online: `rxjhaccount`, `PublicDB`, `rxjhgame`, `bbg`, `GameLog`, and `web`
  - Login Server `Debug|x86` build passed with 2 existing unused-variable warnings and 0 errors
  - initial GS baseline build found missing legacy types after `CounterSkillRecipe` and `SkillUpgradeMaterial` were added
  - added compatibility aliases `LoaiKhiCongPhanChe` and `LoaiNangCapKhiCongThangThien`; final GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiKhiCongPhanChe.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiNangCapKhiCongThangThien.cs`
  - `D:\V24 cu\loginServer\loginServer\loginServer.csproj`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`

### Entry 041

- Status: completed
- Topic: GS system-message migration after re-audit
- Summary: added English system-message overloads and migrated the traced notification call sites after establishing the refreshed project baseline.
- Evidence:
  - added two `SendSystemMessage(...)` overloads in `PlayersBes.cs` and a script bridge in `ScriptClass.cs`
  - migrated 1,769 direct call sites across 34 GS files
  - original Chinese notification methods and Lua-visible names remain available
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 042

- Status: completed
- Topic: GS prompt and announcement migration
- Summary: introduced English APIs for player prompt text, per-player system announcements, and global announcements.
- Evidence:
  - added `SendPromptText(...)`, `SendSystemAnnouncement(...)`, `SendGlobalAnnouncement(...)`, and `SendAnnouncement(...)`
  - migrated 19 direct call sites across `Players.cs`, `Connect.cs`, `Form1.cs`, `ScriptClass.cs`, and `天魔神宫.cs`
  - original Chinese APIs remain as wrappers and packet payloads are unchanged
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Connect.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 043

- Status: completed
- Topic: GS specialized announcement migration
- Summary: introduced English APIs for scrolling system, flower, and banner announcements.
- Evidence:
  - added `SendScrollingSystemAnnouncement(...)`, `SendFlowerAnnouncement(...)`, and `SendBannerAnnouncement(...)`
  - migrated the three traced external call sites in `Connect.cs`, `RWSXB.cs`, and `World.cs`
  - original Chinese packet helpers remain unchanged as compatibility wrappers
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Connect.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\RWSXB.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`

### Entry 044

- Status: completed
- Topic: GS HP/MP/SP synchronization migration
- Summary: added the English bridge for character HP, MP, and SP synchronization and migrated direct calls in the main GS source tree.
- Evidence:
  - added `UpdateHealthManaSp(...)` in `Players.cs` and `ScriptClass.cs`
  - migrated 181 direct call sites across 22 main-source files
  - original Chinese helper remains the packet implementation and is retained as a compatibility wrapper
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiTrangThaiThem.cs`

### Entry 045

- Status: completed
- Topic: GS additional item-status migration
- Summary: introduced English player and scripting APIs for applying additional item status effects.
- Evidence:
  - added overloaded `ApplyAdditionalItemStatus(...)` bridges in `Players.cs`
  - added `AddItemStatus(...)` script bridge in `ScriptClass.cs`
  - migrated 53 direct `Set追加状态物品(...)` calls in `Players.cs`
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 046

- Status: completed
- Topic: GS script item-operation migration
- Summary: introduced English APIs for script-driven item grants and item attribute-quantity reduction.
- Evidence:
  - added `AddItemFromScript(...)` in player and script surfaces
  - added `ReduceItemAttributeQuantity(...)` in the player surface
  - migrated 64 direct calls in `Players.cs` and `ScriptClass.cs`
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`

### Entry 047

- Status: completed
- Topic: GS character item-type lookup migration
- Summary: added English overloads for item-type lookup and migrated all traced direct main-source callers.
- Evidence:
  - added `GetCharacterItemType(int itemId)` and `GetCharacterItemType(int itemId, int magic0)` in `PlayersBes.cs`
  - migrated 17 direct call sites: 16 in `Players.cs` and 1 in `PlayersBes.cs`
  - legacy `得到人物物品类型(...)` overloads remain the lookup implementations and compatibility surface
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 048

- Status: completed
- Topic: GS static item-name lookup migration
- Summary: introduced the English static item-name lookup API and migrated every direct caller in the compiled GS tree.
- Evidence:
  - added `ItmeClass.GetItemName(int itemId)` in `ItmeClass.cs`
  - migrated 77 direct calls across `Players.cs`, `PlayersBes.cs`, `GMGJ.cs`, `SELL.cs`, `SendItem.cs`, and `TMTool\\HPHCreateItem.cs`
  - the legacy `ItmeClass.得到物品名称(...)` method remains the data lookup implementation and compatibility API
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ItmeClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\TMTool\HPHCreateItem.cs`

### Entry 049

- Status: completed
- Topic: GS item-instance name lookup migration
- Summary: introduced the English item-instance name lookup API and migrated every traced instance caller in the compiled GS tree.
- Evidence:
  - added `LoaiVatPham.GetItemName()` in `LoaiVatPham.cs`
  - migrated 73 direct calls across `Players.cs`, `PlayersBes.cs`, `RWSXB.cs`, `Form2.cs`, `SendItem.cs`, `全服叠加数.cs`, `灵兽类.cs`, and `TMTool\\HPHCreateItem.cs`
  - the legacy instance `得到物品名称()` method remains the data lookup implementation and compatibility API
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiVatPham.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\TMTool\HPHCreateItem.cs`

### Entry 050

- Status: completed
- Topic: GS item byte-array accessor migration
- Summary: added English accessors for serialized item fields without changing the legacy storage layout.
- Evidence:
  - added `GetItemAttributes()`, `GetGlobalItemId()`, `GetItemId()`, `GetItemQuantity()`, and `SetItemQuantity(...)` in `LoaiVatPham.cs`
  - migrated 9 direct calls in `Players.cs` and `LoaiVatPhamTrenMatDat.cs`
  - Chinese methods and existing properties remain available; byte offsets and serialization implementation are unchanged
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiVatPham.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LoaiVatPhamTrenMatDat.cs`

### Entry 051

- Status: completed
- Topic: GS crafted-item attribute setup migration
- Summary: introduced English APIs for the two crafted-item attribute setup stages and migrated all direct player-side callers.
- Evidence:
  - added `ConfigureAttributes()` and `ConfigureStageAttributes()` in `HcItimesClass.cs`
  - migrated 63 direct calls in `Players.cs`
  - Chinese methods remain unchanged as the item-generation implementations and compatibility APIs
  - GS build passed with 134 warnings and 0 errors
- Files reviewed:
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\HcItimesClass.cs`
  - `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

### Entry 052

- Status: completed
- Topic: GS crafted-item enhancement stage migration
- Summary: introduced an English bridge for the crafted-item enhancement stage and migrated all direct callers.
- Evidence:
  - added `ApplyEnhancementAttributeStage()` in `HcItimesClass.cs`
  - migrated 38 direct calls in `Players.cs`
  - GS build passed with 134 warnings and 0 errors

### Entry 053

- Status: completed
- Topic: GS NPC broadcast migration
- Summary: introduced English NPC broadcast APIs while retaining legacy packet implementations.
- Evidence:
  - added `BroadcastData(...)`, `SendCurrentHealth()`, and `SendSpawnDataToNearbyPlayers()` in `NpcClass.cs`
  - migrated 14 direct calls in `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `World.cs`, and `Players.cs`
  - packet payload construction and Chinese compatibility methods remain unchanged
  - GS build passed with 134 warnings and 0 errors

### Entry 054

- Status: completed
- Topic: GS item attribute calculation migration
- Summary: introduced English APIs for constructed-item and item-instance attribute calculation.
- Evidence:
  - added `CalculateAttributes()` in `HcItimesClass.cs` and `CalculateItemAttributes(...)` in `LoaiVatPham.cs`
  - migrated 34 direct calls: 26 in `Players.cs`, 7 in `PlayersBes.cs`, and 1 in `灵兽类.cs`
  - legacy Chinese methods remain unchanged as compatibility APIs and implementations
  - GS build passed with 134 warnings and 0 errors

### Entry 055

- Status: completed
- Topic: GS character lifecycle migration
- Summary: introduced English APIs for main character login, death, and class-skill initialization.
- Evidence:
  - added `HandleCharacterLogin(...)`, `HandleCharacterDeath(...)`, and `InitializeClassSkills()` in `Players.cs`
  - migrated 16 direct calls across `Players.cs`, `NpcClass.cs`, and `LoaiTrangThaiBatThuong.cs`
  - audit restored the unchanged Chinese names for robot and line-switch login APIs, and confirmed all English wrappers delegate to Chinese implementations without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 056

- Status: completed
- Topic: GS player trade workflow migration
- Summary: introduced English APIs for the primary trade packet, completion, item placement, lock, buy/sell, and window-close paths.
- Evidence:
  - added `HandleTradePacket(...)`, `CompleteTrade(...)`, `HandleTradeItemPlacement(...)`, `SendTradeLockPacket(...)`, `HandleBuySellPacket(...)`, `ProcessBuySellItem(...)`, `AddTradeCompletionItem(...)`, and `CloseTradeWindow()`
  - migrated 22 direct calls in `Players.cs`
  - post-replacement audit confirmed every English bridge delegates to its Chinese implementation without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 057

- Status: completed
- Topic: GS player warehouse workflow migration
- Summary: introduced English APIs for warehouse packet handling, item operations, pharmacy storage, and warehouse initialization.
- Evidence:
  - added `HandleWarehouseTransaction(...)`, `ProcessWarehouseItemOperation(...)`, `HandleWarehousePharmacy(...)`, `InitializePersonalWarehouse()`, `InitializeSharedWarehouse()`, `InitializeCompanionWarehouse()`, and `InitializePetWarehouse()`
  - migrated 60 direct calls in `Players.cs`, `ItemInfo.cs`, `PlayersBes.cs`, `RWSXB.cs`, and `全服叠加数.cs`
  - post-replacement audit confirmed every English bridge delegates to its Chinese implementation without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 058

- Status: completed
- Topic: GS player crafting workflow migration
- Summary: introduced English APIs for all traced crafting and disassembly packet paths.
- Evidence:
  - added `HandleCraftAction(...)`, `ValidateCraftDisassembly(...)`, `HandleCraftDisassembly(...)`, `ValidateCraftCreation(...)`, `CreateCraftedItem(...)`, `HandleCraftCreation(...)`, and `RemoveCraftingIngredientQuantity(...)`
  - migrated 16 direct calls in `Players.cs`
  - post-replacement audit confirmed every English bridge delegates to its Chinese implementation without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 059

- Status: completed
- Topic: GS player inventory deletion and Earth Talisman migration
- Summary: introduced English APIs for traced inventory deletion, Earth Talisman packet handlers, and item recycling.
- Evidence:
  - added `HandleDeleteInventoryItem(...)`, `HandleDeleteEarthTalisman(...)`, `HandleSaveEarthTalisman(...)`, `HandleUseEarthTalisman(...)`, and `RecycleItems()`
  - migrated 10 direct calls in `Players.cs`
  - post-replacement audit confirmed every English bridge delegates to its Chinese implementation without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 060

- Status: completed
- Topic: GS player movement, PvP, and emote migration
- Summary: introduced English APIs for the traced movement, position, PvP, emote, and visual-effect packet paths.
- Evidence:
  - added `HandlePositionPacket(...)`, `SetPvpMode(...)`, `HandleQuestMovement(...)`, `HandleCharacterMovement(...)`, `HandleTeleportPointMovement(...)`, `HandleEmotePacket(...)`, `SendEmote(...)`, `HandlePvpToggle(...)`, and `SendCharacterGlow()`
  - migrated 50 direct calls in `Players.cs` and linked GS modules
  - post-replacement audit fixed the overloaded `SendEmote(...)` bridge to delegate to the legacy integer overload without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 061

- Status: completed
- Topic: GS player auto-combat and nearby broadcast migration
- Summary: introduced English APIs for traced auto-combat controls, item-use prompts, and nearby multi-packet broadcasts.
- Evidence:
  - added `StartAutoAttack(...)`, `StopAutoAttack()`, `StopAutoCoordinate()`, `SendItemUsePrompt(...)`, and `BroadcastMultiplePacketsToNearbyPlayers(...)`
  - migrated 90 direct calls in `Players.cs`, `NpcClass.cs`, status modules, `World.cs`, and linked tool code
  - post-replacement audit confirmed every English bridge delegates to its Chinese implementation without recursion
  - GS build passed with 134 warnings and 0 errors

### Entry 062

- Status: completed
- Topic: GS player reward and additional-status migration
- Evidence:
  - added `ClearNewAdditionalStatusList()`, `ClearAdditionalStatusList()`, `GrantLevelingReward()`, `GrantBotLevelingReward()`, and `QueryCashShopCurrency()`
  - migrated 12 direct calls in `Players.cs`, `PlayersBes.cs`, and `RWSXB.cs`
  - GS build passed with 134 warnings and 0 errors

### Entry 063

- Status: completed
- Topic: GS player job skill-book migration
- Evidence:
  - added `SendSixthJobSkillBook(...)` through `SendTwelfthJobSkillBook(...)` in `Players.cs`
  - migrated 11 direct `Players` callers in `MissionClass.cs` and `ScriptClass.cs`
  - Script/Lua APIs with the same legacy Chinese names were intentionally retained
  - GS build passed with 134 warnings and 0 errors

### Entry 064

- Status: completed
- Topic: GS player connection-handshake migration
- Evidence:
  - added English bridges for heartbeat, dynamic packet encryption, and ID login verification
  - migrated 3 direct packet-dispatch callers in `Players.cs`
  - GS build passed with 134 warnings and 0 errors

### Entry 065

- Status: completed
- Topic: GS player party and rose-gift migration
- Evidence:
  - added English bridges for marker emotes, party packets, and rose-gift overloads
  - migrated 7 signature-specific direct callers in `Players.cs`
  - GS build passed with 134 warnings and 0 errors

### Entry 066

- Status: completed
- Topic: GS player guild property and training-ground migration
- Evidence: added three English packet bridges, migrated their dispatch callers, and built GS with 134 warnings and 0 errors.

### Entry 067

- Status: completed
- Topic: GS player auxiliary-equipment and Honor Hall migration
- Evidence: added four English bridges, migrated their callers, and built GS with 134 warnings and 0 errors.

### Entry 068

- Status: completed
- Topic: GS player nearby broadcast migration
- Evidence: added overloaded player-side broadcast bridges, migrated 57 compatible callers, retained 5 `NpcClass` callers under legacy names due to separate inheritance, and built GS with 134 warnings and 0 errors.

### Entry 069

- Status: completed
- Topic: GS player quest server-switch migration
- Evidence: added `HandleQuestServerSwitch(...)`, migrated 20 dispatcher branches, and built GS with 134 warnings and 0 errors.

### Entry 070

- Status: completed
- Topic: GS player quest system helper migration
- Evidence: added four English quest helpers, migrated 5 direct callers, and built GS with 134 warnings and 0 errors.

### Entry 071

- Status: completed
- Topic: GS player new-qigong migration
- Evidence: added `LearnNewQigong(...)`, migrated 21 player-side callers, corrected a declaration collision during audit, and built GS with 134 warnings and 0 errors.

### Entry 072

- Status: completed
- Topic: GS player fourth-job skill-book and counter-qigong migration
- Evidence: added two English bridges, migrated 3 Mission callers, and built GS with 134 warnings and 0 errors.

### Entry 073

- Status: completed
- Topic: GS player couple-prompt migration
- Evidence: added overloaded `SendCouplePrompt(...)`, migrated 128 direct callers in `Players.cs`, and built GS with 134 warnings and 0 errors.

### Entry 074

- Status: completed
- Topic: GS player couple-system state migration
- Evidence: added `UpdateCoupleSystem(...)`, migrated 16 player-side callers, and built GS with 134 warnings and 0 errors.

### Entry 075

- Status: completed
- Topic: GS player couple request migration
- Evidence: added two English request bridges, migrated 2 direct callers, and built GS with 134 warnings and 0 errors.

### Entry 076

- Status: completed
- Topic: GS player wedding eligibility migration
- Evidence: added two English eligibility bridges, migrated 4 direct checks, and built GS with 134 warnings and 0 errors.

### Entry 077

- Status: completed
- Topic: GS player special consumable and crafting-skill migration
- Evidence: added five English bridges, migrated 6 direct callers, and built GS with 134 warnings and 0 errors.

### Entry 078

- Status: completed
- Topic: GS player pet HP/MP/SP synchronization migration
- Evidence: added `UpdatePetHealthManaSp()`, migrated 44 direct callers across GS source, and built GS with 134 warnings and 0 errors.

### Entry 079

- Status: completed
- Topic: GS player pet action and summon migration
- Evidence: added eight English pet bridges, migrated 21 direct callers in `Players.cs`, and built GS with 134 warnings and 0 errors.

### Entry 080

- Status: completed
- Topic: GS player pet status cleanup migration
- Evidence: added two English pet status cleanup bridges, migrated 12 direct callers, and built GS with 134 warnings and 0 errors.

### Entry 081

- Status: completed
- Topic: GS player pet progression synchronization migration
- Evidence: added `UpdatePetExperienceAndTraining()`, `UpdatePetSkillsAndStatus()`, and `UpdatePetWeight()`, migrated 57 direct callers across the GS source, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 082

- Status: completed
- Topic: GS player combat metrics, pet prompt, and recharge ranking migration
- Evidence: added four English bridges, migrated 9 direct callers across `Players`, `NpcClass`, and `灵兽类`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 083

- Status: completed
- Topic: GS player guild-war workflow migration
- Evidence: added nine English guild-war bridges, migrated 35 direct callers across `Players`, `帮派战_血战`, and `帮派战_门战`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 084

- Status: completed
- Topic: GS player artifact equipment and countdown migration
- Evidence: added five English bridges, migrated 20 direct callers across `Players` and `帮派战_门战`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 085

- Status: completed
- Topic: GS player guild administration and appearance migration
- Evidence: added eight English bridges, migrated 16 direct callers in `Players`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 086

- Status: completed
- Topic: GS player guild identity and Earth Talisman data migration
- Evidence: added six English bridges, migrated 8 direct `Players` callers while preserving `RxjhClass` APIs, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 087

- Status: completed
- Topic: GS player consumable state and talisman workflow migration
- Evidence: added eight English consumable-state bridges, migrated 26 direct callers in `Players`, preserved the pre-existing Earth Talisman use bridge, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 088

- Status: completed
- Topic: GS player crafting unlock and revival migration
- Evidence: added three English bridges, migrated 81 direct callers in `Players`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 089

- Status: completed
- Topic: GS player core crafting workflow migration
- Evidence: added eleven English crafting bridges, migrated 617 direct callers across `Players` and `离线打架系统`, restored four accidental partial replacements of specialized APIs, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 090

- Status: completed
- Topic: GS player pet and alchemy crafting prompt migration
- Evidence: added two English crafting-result bridges, migrated 4 direct callers in `Players`, audited bridges for recursion, and built GS with 134 warnings and 0 errors.

### Entry 091

- Status: completed
- Topic: GS player standard store and security-code migration
- Evidence: added seven English bridges, migrated 46 direct callers across `Players` and `SendItem`, preserved Yuan Bao personal-store APIs, corrected packet-overload dispatch, and built GS with 134 warnings and 0 errors.

### Entry 092

- Status: completed
- Topic: GS player connection and robot-login migration
- Evidence: added four English bridges, migrated 5 direct callers across `Players` and `frmRobot` without altering log strings, and built GS with 134 warnings and 0 errors.

### Entry 093

- Status: completed
- Topic: GS player robot automation migration
- Evidence: added five English bridges, migrated 8 direct callers across `Players`, `frmRobot`, and `World`, and built GS with 134 warnings and 0 errors.

### Entry 094

- Status: completed
- Topic: GS player robot movement migration
- Evidence: added three English bridges, migrated 5 direct callers in `Players`, and built GS with 134 warnings and 0 errors.

### Entry 095

- Status: completed
- Topic: GS player trade transfer and validation migration
- Evidence: added three English packet bridges, migrated 3 direct callers, removed a duplicate pre-existing `CloseTradeWindow()` declaration found by build, and built GS with 134 warnings and 0 errors.

### Entry 096

- Status: completed
- Topic: GS player character-deletion workflow migration
- Evidence: added six English bridges, migrated 7 direct callers without changing SQL commands or packet payloads, and built GS with 134 warnings and 0 errors.

### Entry 097

- Status: completed
- Topic: GS player character-creation packet migration
- Evidence: added `HandleCharacterCreation()`, migrated the dispatcher, and built GS with 134 warnings and 0 errors.

### Entry 098

- Status: completed
- Topic: GS player rename and character-query packet migration
- Evidence: added four English bridges, migrated 6 packet dispatchers without modifying SQL or packet payloads, and built GS with 134 warnings and 0 errors.

### Entry 099

- Status: completed
- Topic: GS player job-change and quest-item workflow migration
- Evidence: added nine English bridges, migrated 43 direct callers across `Players` and `MissionClass`, and built GS with 134 warnings and 0 errors.

### Entry 100

- Status: completed
- Topic: GS player title-medicine core migration
- Evidence: added three English bridges, migrated 66 direct callers in `Players`, and built GS with 134 warnings and 0 errors.

### Entry 101

- Status: completed
- Topic: GS guild-member observation and honor-control workflow
- Evidence: added two English entry bridges, preserved SQL/cache/broadcast behavior, and built GS with 134 warnings and 0 errors.

### Entry 102

- Status: completed
- Topic: GS player state synchronization workflow
- Evidence: added ten English bridges, migrated direct callers, audited recursion, and built GS with 134 warnings and 0 errors.

### Entry 103

- Status: completed
- Topic: login and server-switch protocol mapping
- Evidence: confirmed `Connect.cs` frames LS `<->` GS messages as `CC 99 + Int32 length + Encoding.Default` text commands, confirmed `WGHandler.cs` frames gateway handshakes as `AA 66 + Int32 length + Encoding.Default`, and confirmed `Players.cs` keeps login/session packets on fixed `AA55 ... 55AA` payload templates and offsets.

### Entry 104

- Status: completed
- Topic: GS account and server-switch handshake wrapper migration
- Evidence: added `CompleteConnectionLogin(...)`, `HandleServerSwitchAccountLogin(...)`, `RecheckUserLoginState()`, `HandleServerSwitchCharacterLogin(...)`, `HandleUserLogin(...)`, `HandleUserServerSwitchLogin(...)`, and `RecheckUserLogins()`, migrated traced callers in `Connect.cs` and `ThreadWithState.cs`, audited wrappers for recursion, and built GS with 134 warnings and 0 errors.

### Entry 105

- Status: completed
- Topic: GS session teardown and relog wrapper migration
- Evidence: routed opcode `3` through `HandleExitGame(...)`, routed opcode `86` and traced gameplay relog callers through `CharacterRelog(...)`, added `HandleUserKick(...)` plus `HandleUserKickByUserId(...)` in `Connect.cs`, preserved all legacy packet payloads and LS command strings, and built GS again with 134 warnings and 0 errors.

### Entry 106

- Status: completed
- Topic: LoginServer mirrored login/session wrapper migration
- Evidence: added English wrappers in `loginServer\\World.cs` for port-change notice, player server-switch notification/completion, login registration, logout, kick lookup, login-kick marking, server kick dispatch, and login recheck; added `WGHandler.HandleServerConnectionLogin(...)`; migrated traced callers in `Form1.cs`, `Listener.cs`, `Player.cs`, `SockClient.cs`, and `userlist.cs`; preserved LS/GS text commands and built LoginServer with 2 warnings and 0 errors, then rebuilt GS with 2 incremental warnings and 0 errors.

### Entry 107

- Status: completed
- Topic: LoginServer dispatcher and query-path synchronization
- Evidence: added and used `DisconnectServer(...)`, `QueryServer(...)`, `QueryPlayer(...)`, `QueryAccountPlayer(...)`, and `UpdateAccountOfflineFlag(...)` in `loginServer\\World.cs`; added `SockClient.HandleUserLogout(...)` and `SockClient.HandleServerConnectionLogin(...)`; migrated more session/auth callers in `SockClient.cs`, `Form1.cs`, `Player.cs`, and `userlist.cs`; preserved protocol command strings and built LoginServer with 2 warnings and 0 errors, then rebuilt GS with 2 incremental warnings and 0 errors.

### Entry 108

- Status: completed
- Topic: Canonical English LoginServer World and GS Connect session paths
- Evidence: English is canonical for LS register/logout/query/kick/recheck and GS login/hand-off/recheck/kick; Chinese APIs remain compatibility wrappers; protocol strings, SQL, framing, payloads, opcodes, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer final incremental build had 0 warnings.

### Entry 109

- Status: completed
- Topic: GS Players canonical login and server-switch account entrypoints
- Evidence: moved `CompleteConnectionLogin(...)` and `HandleServerSwitchAccountLogin(...)` implementations to English canonical methods; Chinese `连接登陆2(...)` and `换线账号登陆(...)` remain compatibility wrappers; preserved account SQL, packet payloads, opcodes, and LS command strings.
- Verification: paired Debug|x86 builds passed; GS 0 errors with existing warnings, LoginServer 0 errors and 0 warnings.

### Entry 110

- Status: completed
- Topic: GS character hand-off, relog, and exit canonicalization
- Evidence: moved `RecheckUserLoginState(...)`, `HandleServerSwitchCharacterLogin(...)`, and `HandleExitGame(...)` implementations to English canonical methods; Chinese APIs remain compatibility wrappers; client packet bytes and logout protocol strings unchanged.
- Verification: paired Debug|x86 builds passed; GS 0 errors with existing warnings, LoginServer 0 errors and 0 warnings.

### Entry 111

- Status: completed
- Topic: Cross-project caller audit for synchronized session APIs
- Evidence: confirmed Chinese names in GS `Connect` and `Players` are compatibility declarations only; migrated the remaining LoginServer registry caller from `World.查询玩家(...)` to `World.QueryPlayer(...)`; protocol literals and external surfaces unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 117

- Status: completed
- Topic: LoginServer TCP transport and thread-safe collection documentation
- Evidence: documented 20 existing English methods in `TcpServer.cs` and `ThreadSafeDictionary.cs`; no signatures, callers, protocol framing, or payload behavior changed.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### Entry 118

- Status: completed
- Topic: LoginServer/GS session and inter-server message canonicalization
- Evidence: canonicalized 20 related methods across both `World.cs` files and migrated internal callers; retained Chinese wrappers explicitly labeled `wrapper tương thích`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 121

- Status: completed
- Topic: GS reward, ranking, event, and data-loader canonicalization
- Evidence: canonicalized 20 related implementations, migrated safe parameters, and retained Chinese entry points as one-way `wrapper tương thích`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 119

- Status: in progress
- Topic: LoginServer kick/session helper continuation
- Evidence: canonicalized `MarkLoginKickPlayerCore`, `CountOnlinePlayers`, `KickPlayerByUserId`, `AddRestrictedUser`, `GetAccountNetworkState`, and `CountMultiLoginUsers`; Chinese wrappers retained and callers updated where verified.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; LoginServer 2 warnings and GS 134 existing warnings.

### Entry 120

- Status: in progress
- Topic: GS kick-by-user canonical implementation
- Evidence: moved the full `用户踢出ID` logic into `HandleUserKickByUserIdCore`, migrated variables to English, and made both the English public method and Chinese compatibility wrapper call the same core.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 121

- Status: completed
- Topic: GS and LoginServer connection/session documentation alignment
- Evidence: added Vietnamese business comments to 20 English connection methods in `Connect.cs` and `WGSockClient.cs`; protocol and wrapper behavior unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 134 existing warnings.

### Entry 122

- Status: in progress
- Topic: GS server-switch hand-off wrapper alignment
- Evidence: replaced duplicate `用户换线登陆` implementation with a one-way `wrapper tương thích` to `HandleUserServerSwitchLogin`, preserving all 13 arguments and call order.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 123

- Status: in progress
- Topic: GS world-id kick duplicate removal
- Evidence: replaced duplicate `用户踢出` implementation with a one-way `wrapper tương thích` calling `HandleUserKick`; duplicate kick logic is no longer maintained separately.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 124

- Status: completed
- Topic: synchronized kick, session lookup, and hand-off canonicalization
- Evidence: completed the related 20-method batch across LoginServer and GS; canonical English implementations are used by verified internal callers, with Chinese compatibility wrappers retained where required.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 134 existing warnings.

### Entry 125

- Status: in progress
- Topic: LoginServer player session timer canonicalization
- Evidence: moved four `playerS` switch/timeout implementations to English canonical methods, updated event subscriptions and verified callers, and retained Chinese entry points as `wrapper tương thích`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings in incremental build.

### Entry 126

- Status: completed
- Topic: LoginServer socket teardown and callback documentation
- Evidence: added Vietnamese business comments to 20 English methods across `ATSockClient`, `BbdServer`, `BbcServer`, `AtServerConnect`, `Listener`, and `NetState`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### Entry 127

- Status: completed
- Topic: LoginServer AT attack-handler English canonicalization
- Evidence: canonicalized 10 attack packet handlers, migrated their parameter references to English, and retained 10 Chinese methods as `wrapper tương thích` for existing delegates.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### Entry 128

- Status: completed
- Topic: GS player lookup and global broadcast canonicalization
- Evidence: canonicalized 10 related implementations and retained 10 Chinese entry points as one-way `wrapper tương thích`; parameters were migrated to English where safe.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 129

- Status: completed
- Topic: GS event startup English canonicalization
- Evidence: canonicalized 10 event startup implementations and retained 10 Chinese entry points as one-way `wrapper tương thích`; timer/form callers remain compatible.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 140

- Status: completed
- Topic: LoginServer TCP native and thread-safe collection documentation
- Evidence: documented 20 English native TCP callback/address/serialization and thread-safe collection methods.
- Audit: callback/API signatures, framing and payload surfaces unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors and existing warnings.

### Entry 136

- Status: completed
- Topic: GS core lifecycle, packet, combat, and status documentation
- Evidence: added Vietnamese business comments immediately above 20 English methods for connection cleanup, movement, auto combat, inventory, PvP, rewards, heartbeat, encryption, identity verification, and packet dispatch.
- Audit: declaration/comment pairing passed; signatures, overloads, packet surfaces, protocol strings, SQL/schema, wrappers, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 116

- Status: completed
- Topic: GS mandatory Vietnamese comments for character and status English methods
- Evidence: documented 20 English methods in `Players.cs` immediately above their declarations; comments describe business purpose and preserve the existing Chinese compatibility surface.
- Safety: no packet bytes, opcodes, offsets, SQL/schema, or Lua exports changed.
- Verification: LoginServer Debug|x86 passed with 0 errors and 0 warnings; GS Debug|x86 passed with 0 errors and 134 existing warnings.

### Entry 117

- Status: completed
- Topic: LoginServer authentication and session English documentation alignment
- Evidence: added Vietnamese purpose comments immediately above 22 English methods in `Player.cs` and `World.cs`, covering login, server selection, session tracking, kick, disconnect, query, and hand-off.
- Safety: Chinese compatibility wrappers and all wire/database surfaces were preserved.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/2 existing warnings.

### Entry 118

- Status: completed
- Topic: LoginServer session and hand-off canonical caller migration
- Evidence: moved `CompletePlayerServerSwitch` and `QueryServer` implementations to English, migrated internal kick/disconnect callers, and labeled affected Chinese methods as `wrapper tương thích`.
- Audit: no English-to-Chinese recursion remained in the migrated canonical methods; protocol command strings were unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/2 existing warnings; GS Debug|x86 passed with 0 errors/2 existing warnings.

### Entry 119

- Status: completed
- Topic: GS LoginServer command dispatcher canonical caller migration
- Evidence: six GS notification dispatch callers now use English canonical methods; auth, hand-off, broadcast, and kick English methods have Vietnamese business comments; touched Chinese entry points are labeled compatibility wrappers.
- Safety: protocol command cases, outgoing command strings, packet payloads, opcodes, SQL/schema, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 120

- Status: completed
- Topic: GS trade, shop, warehouse, and item caller migration
- Evidence: migrated 14 internal callers to English canonical trade, shop, warehouse, and item methods; added Vietnamese purpose comments to the related English declarations.
- Audit: overloaded `AddItemWithAttributes` signatures were preserved and the existing 13-argument overload was selected; Chinese wrappers remain available.
- Safety: packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 121

- Status: completed
- Topic: GS character packet comment audit
- Evidence: added Vietnamese business comments for character login, movement, and teleport English handlers and marked the touched Chinese entry points as `wrapper tương thích`.
- Note: this was a safety documentation follow-up, not counted as a standalone 20-method rename batch.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 122

- Status: completed
- Topic: GS pet and guild-war English documentation alignment
- Evidence: added Vietnamese business comments immediately above 20 English methods for pet bonuses, guild-war state, guild lifecycle, and hair customization.
- Safety: signatures, overloads, packets, SQL/schema, protocol strings, wrappers, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 123

- Status: completed
- Topic: LoginServer framed transport canonicalization
- Evidence: `SendFramedPacket` is now the English canonical implementation; `Sendd` calls it directly and Chinese `发送` remains a compatibility wrapper.
- Audit: framing bytes `CC 99`, length encoding, payload encoding, and command strings were preserved.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/2 existing warnings.

### Entry 124

- Status: completed
- Topic: GS timed-item effect canonical implementation
- Evidence: moved `HieuQuaMoiCuaThuoc` implementation to English `ApplyTimedItemEffect` and retained the Chinese entry point as a `wrapper tương thích`; 48 traced callers remain behaviorally compatible through that wrapper.
- Audit: method parameters were aligned to English names; packet opcode `17153` and field ordering were unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 125

- Status: completed
- Topic: GS title medicine canonical implementations
- Evidence: `AddTitleMedicine` and `ExtendTitleMedicine` now own the title medicine implementations with English parameters/local variables; Chinese entry points remain labeled compatibility wrappers.
- Audit: duration semantics and calls to `ApplyTimedItemEffect` were preserved; no protocol or packet surface changed.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 126

- Status: completed
- Topic: GS store, security, connection, and robot English documentation
- Evidence: added Vietnamese business comments immediately above 20 English methods in the store, security, connection, and robot automation flows.
- Safety: method logic, packet surfaces, SQL/schema, protocol strings, compatibility wrappers, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 127

- Status: completed
- Topic: GS walk/run and pet-count canonical implementations
- Evidence: moved the implementations behind `CheckWalkRunMode` and `SendPetCount` to English; Chinese methods remain labeled compatibility wrappers.
- Safety: packet opcode `1536`, payload layout, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 129

- Status: completed
- Topic: GS title-type packet canonicalization
- Evidence: `GetTitleType` now routes to English `GetTitleTypeCore`; Chinese `获取称号类型` remains a compatibility wrapper.
- Audit: title item IDs, state values, opcode `17153`, and packet field order were preserved; no recursion introduced.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 130

- Status: completed
- Topic: GS title lifecycle canonical implementations
- Evidence: title restoration and martial-merit application now execute through English cores; Chinese entry points remain compatibility wrappers.
- Audit: core calls use `ApplyTimedItemEffect`; no recursive English-to-Chinese implementation path was introduced.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 131

- Status: completed
- Topic: GS honor-update canonical implementation
- Evidence: `HandleHonorUpdateCore` now owns honor packet processing; `HandleHonorUpdate` uses the English core and `更新荣誉` is a compatibility wrapper.
- Audit: packet offsets `10/14` and honor state behavior were preserved; no wrapper recursion introduced.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 132

- Status: completed
- Topic: GS server-time and scene canonical implementation
- Evidence: `UpdateServerTimeAndSceneCore` now owns time/scene packet construction; the Chinese entry point is a compatibility wrapper.
- Audit: English-to-Chinese recursion absent; time values, scene flags, packet offsets, and payload unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 128

- Status: completed
- Topic: LoginServer connection and queue documentation alignment
- Evidence: added Vietnamese business comments to 20 English methods across `SockClient.cs`, `WGHandler.cs`, and `World.cs`.
- Safety: framing, commands, packets, SQL/schema, compatibility wrappers, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 133

- Status: completed
- Topic: GS skill, combat, emote, and pet-crafting documentation
- Evidence: added Vietnamese business comments immediately above 20 English methods across trade, validation, item, skill, combat, emote, PvP, class, and pet-crafting flows.
- Audit: declaration/comment pairing passed; signatures and overloads were not changed.
- Safety: packet payloads/opcodes, SQL/schema, protocol strings, wrappers, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 134

- Status: completed
- Topic: GS character lifecycle and job-change documentation
- Evidence: added Vietnamese business comments to 20 English methods covering deletion, creation, rename, job change, quest rewards, trade closure, and validation.
- Audit: declaration/comment pairing passed; signatures, overloads, and packet surfaces were unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 134 existing warnings.

### Entry 137

- Status: completed
- Topic: GS foundational player and packet documentation
- Evidence: added Vietnamese business comments immediately above 20 English player lifecycle, position, auto combat, inventory, PvP, reward, heartbeat, encryption, identity, and emote methods.
- Audit: declaration/comment pairing passed; no signatures, overloads, wrappers, packet surfaces, or protocol strings changed.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors/134 existing warnings.

### Entry 138

- Status: completed
- Topic: LoginServer gateway transport documentation
- Evidence: added Vietnamese business comments to 20 English methods across gateway listener, socket client, async I/O, startup, and authentication connection flows.
- Audit: gateway framing and command/payload surfaces unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.

### Entry 139

- Status: completed
- Topic: LoginServer TCP server API documentation
- Evidence: added Vietnamese business comments immediately above 20 English TCP listener, send-buffer, file-transfer, disconnect, and address methods.
- Audit: API signatures and framing/payload surfaces were unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors/0 warnings; GS Debug|x86 passed with 0 errors and existing warnings.

### Entry 135

- Status: completed
- Topic: GS item, talisman, timed-status, and crafting documentation
- Evidence: added Vietnamese business comments immediately above 20 English methods across item status, talisman, timed items, crafting, revival, and enhancement flows.
- Audit: overload signatures and packet surfaces remained unchanged.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 134 existing warnings.

### Entry 119

- Status: completed
- Topic: GS guild, talisman, and crafting batch, 20 methods
- Evidence: canonicalized guild, talisman, inventory, revive, and crafting-enhancement methods under English names; Chinese wrappers retained; collisions resolved with explicit names.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 120

- Status: completed
- Topic: GS party, mentor-task, shout-thread, and chat batch, 22 methods
- Evidence: canonicalized party transport/management/prompts/data, mentor tasks, shout thread, cute-dog emote helpers, and chat packet handling under English names; Chinese wrappers retained.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 116

- Status: completed
- Topic: GS Players gameplay helper batch, 21 methods
- Evidence: canonicalized party, rose-gift, faction, medicine, auxiliary-equipment, honor, item-script, and skill-book methods under English names; retained Chinese compatibility wrappers and resolved two existing English-name collisions with packet-specific names.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 116

- Status: completed
- Topic: GS Players gameplay helper batch, 21 methods
- Evidence: canonicalized party, rose-gift, faction, medicine, auxiliary-equipment, honor, item-script, and skill-book methods under English names; retained Chinese compatibility wrappers and resolved two existing English-name collisions with packet-specific names.
- Verification: paired Debug|x86 builds passed with 0 errors; GS existing warnings only, LoginServer 0 warnings.

### Entry 117

- Status: completed
- Topic: GS task and reward batch, 20 methods
- Evidence: canonicalized task movement/system, task reward helpers, task server switch, assistant/quest claims, seasonal claims, faction rewards, and progression tasks under English names; Chinese compatibility wrappers preserved.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings, GS existing warnings only.

### Entry 118

- Status: completed
- Topic: GS crafting, gathering, pet, and spirit-beast batch, 20 methods
- Evidence: canonicalized crafting, stealth, group-voice, alchemy, gathering, title, packet modification, spirit-beast, and pet handlers under English names; Chinese compatibility wrappers retained; three existing English-name collisions were resolved with `Legacy` suffixes.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 112

- Status: completed
- Topic: GS server-shout dispatcher canonicalization
- Evidence: added `BroadcastServerShout(...)` as the canonical implementation and retained `狮吼功(...)` as a compatibility wrapper; message text and wire command routing unchanged.
- Verification: GS Debug|x86 passed with 0 errors and existing warnings; LoginServer remains passing from the paired audit build.

### Entry 113

- Status: completed
- Topic: GS notification dispatcher English canonicalization
- Evidence: canonicalized six LoginServer-to-GS notification handlers as `BroadcastDropNotice`, `BroadcastLineNotice`, `BroadcastCoupleNotice`, `BroadcastPkNotice`, `BroadcastBoxNotice`, and `BroadcastLotteryNotice`; Chinese compatibility wrappers retained; command routing and message payload behavior unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 114

- Status: completed
- Topic: LoginServer client login and server-list handlers
- Evidence: canonicalized `HandleLoginCredentials`, `HandleVersionVerification`, `HandleServerSelection`, and `HandleServerListRequest`; migrated the packet dispatcher to English and retained Chinese compatibility wrappers; packet bytes, offsets, SQL, and client protocol behavior unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings, GS 2 existing warnings.

### Entry 115

- Status: completed
- Topic: LoginServer authentication, server-list, and line-packet batch
- Evidence: canonicalized six `Player` methods for login credentials, version verification, server selection, server-list request, line packet construction, and region packet construction; internal callers now use English; Chinese wrappers retained; packet bytes/offsets unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### Entry 116

- Status: completed
- Topic: GS party, rose, faction, medicine, equipment, and skill-item documentation
- Evidence: added Vietnamese business comments to 21 existing English methods; Chinese compatibility wrappers, callers, protocol routing, packet payloads, and overloads were preserved.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Entry 117

- Status: completed
- Topic: GS PlayersBes.cs Vietnamese documentation batch (56 methods)
- Evidence: added 56 Vietnamese `<summary>` doc comments to `PlayersBes.cs` covering: core lifecycle (Clear, PlayersBes constructor), state lookups (GetSTQG, GetAddState, GetAddStateNew, GetAbnormalState, GetFZQG, PrivateState), buff add/remove helpers (addFLD_/delFLD_ 追加百分比/装备强化), ban helpers (封号, 口令封号), item duplication/expiry checks (检查复制删除, 检查物品系统), character calculators + English bridges (CalculateCharacterEquipmentData/计算人物装备数据, CalculateCharacterBaseData/3 + ZH), experience/money/skill updaters + bridges (UpdateExperienceAndTraining, UpdateMoneyAndWeight, UpdateSkillsAndStatus + ZH), DB persistence (LuuDuLieuCash, LuuDuLieuNhanVat), Get*Codesbyte serializers (9 methods), inventory helpers (GetInventoryItem, GetInventoryEmptySlot, GetInventoryItemPosition, GetInventoryEmptySlotPosition, Find_Package_Empty, GetInventoryEmptySlotPositions, GetInventoryEmptySlotCount, GetCharacterItemType x2), ThongBaoSuDungThuocMoi, SendFlowerAnnouncement, kickidlog, DUOC_KIEN_HANG_RONG_VI_TRI.
- Compatibility: comment-only; no signatures, logic, packet opcodes/payloads, offsets, SQL, protocol strings, wrappers, or Lua exports changed.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after batch.
- Note: worked on PlayersBes.cs only, because Players.cs was being concurrently edited by another session (avoided write conflicts).

### Entry 118

- Status: completed
- Topic: GS World.cs Vietnamese documentation batch (34 methods)
- Evidence: added 34 Vietnamese `<summary>` doc comments to `World.cs` in 3 sub-batches: (1) lifecycle/config — World constructor timers, SetScript, ReadIntFromConfig, SetConfig, SetConfig2; (2) data loaders + NPC — SetWxLever, SetJianc, SetLjcz, SetQG, SetKill, SetLever, SetMover, SetKONGFU, SetBbgItem, SetItme, SetShop, SetDrop, Set_GSDrop, SetBossDrop, SetOpen, SetMonSter, SetNpc, delNpc, delBoss, AddBossEveNpc, AddNpc; (3) spawn/infra — AddNpcboss, SerNpc, ProcessSqlQueue, ZRape, GetRandomSeed, WorldEventTimer1minute, ChrW, CP1258ToUni.
- Compatibility: comment-only; no signatures, logic, packet opcodes/payloads, offsets, SQL (TBL_XWWL_NPC insert string documented as immutable), protocol strings, wrappers, or Lua exports changed.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after each sub-batch.

### Entry 119

- Status: completed
- Topic: GS extended event startup English canonicalization
- Evidence: canonicalized 10 event startup methods and retained Chinese entry points as one-way `wrapper tương thích`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.
- Note: applied LastWriteTime conflict-guard before each sub-batch because World.cs had been concurrently edited at 10:38 by another session (REF-189); no conflicts occurred.

### Entry 120

- Status: completed
- Topic: GS reward, ranking, and event helper canonicalization
- Evidence: canonicalized 10 implementations, migrated safe method parameters, and retained 10 Chinese entry points as `wrapper tương thích`.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.
### Entry 122

- Status: completed
- Topic: GS item getter and attribute API synchronization
- Evidence: migrated 12 canonical English item APIs and retained 12 Chinese compatibility wrappers; updated GS callers and added Vietnamese comments above English methods.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 2 existing `System.Resources.Extensions` net461 warnings.
- Safety: item byte layout, offsets, packet behavior, SQL/schema, and Lua exports unchanged; wrappers are one-way.
### Entry 123

- Status: completed
- Topic: GS composite-item attribute API canonicalization
- Evidence: moved 10 implementations behind English canonical APIs and retained 10 one-way Chinese compatibility wrappers; no caller contract or payload layout changed.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: comments, wrapper direction, overloads, collisions, and class structure checked.
### Entry 124

- Status: completed
- Topic: GS faction-war and Nanlin Zhongli timer callback canonicalization
- Evidence: migrated 8 timer callbacks and their registrations to English; retained 8 one-way Chinese compatibility wrappers with Vietnamese comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: callback signatures, overloads, collisions, wrapper direction, and timer callers checked.
### Entry 125

- Status: completed
- Topic: GS PvP and abnormal-status timer API canonicalization
- Evidence: migrated 10 canonical methods, updated timer registrations, and retained 10 one-way Chinese compatibility wrappers with Vietnamese comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: comments, delegate signatures, overloads, collisions, wrapper direction, and timer callers checked.
### Entry 126

- Status: completed
- Topic: GS status lifecycle and PvP callback expansion
- Evidence: migrated 18 canonical methods across status/PvP classes, updated timer registrations, and retained 18 one-way Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: Vietnamese comments, overloads, collisions, recursion, delegate signatures, and callers checked.

### Entry 127

- Status: completed
- Topic: GS GM-tool forms Vietnamese documentation batch (124 methods across RWSXB.cs and TMTool\HPHCreateItem.cs)
- Evidence: added 124 Vietnamese `<summary>` doc comments: RWSXB.cs (67 - GM player-editor form: view/edit/add/subtract player data, send items with attribute codes via 属性选择/附加属性选择, view bag/warehouses via button6-14, kick by ID, banner/raw-packet senders), HPHCreateItem.cs (57 - item-creator tool: option tables CreateList*, SendItems building magic1-4, inventory grid builders HamTao*/Get*Item for 7 container types, ItemInfo dialogs HienThiInfo*, typed GetItem* getters).
- Compatibility: comment-only; designer code (InitializeComponent) annotated as auto-generated; 8-space indentation matched in HPHCreateItem.cs.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after both files.
- Note: conflict-guard applied (both files untouched since 28/8 by other sessions); no conflicts occurred. Ledger entry: DOC-VI-003.
### Entry 127

- Status: completed
- Topic: GS drop, skill, CDK, and attack-confirmation API canonicalization
- Evidence: migrated 10 English canonical methods and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: static/instance signatures, overloads, collisions, recursion, callers, and wrapper direction checked.
### Entry 128

- Status: completed
- Topic: GS NPC broadcast and range API canonicalization
- Evidence: migrated 10 canonical NPC APIs and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: return types, overloads, collisions, recursion, callers, and wrapper direction checked.
### Entry 129

- Status: completed
- Topic: GS NPC lifecycle and combat packet API canonicalization
- Evidence: migrated 10 canonical NPC APIs and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: overloads, static/instance resolution, collisions, recursion, callers, and wrapper direction checked.
### Entry 130

- Status: completed
- Topic: GS NPC death-drop and ground-item API canonicalization
- Evidence: migrated 13 canonical methods and retained 13 one-way Chinese compatibility wrappers; preserved overloads and existing callers.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: comments, overloads, static/instance resolution, collisions, recursion, callers, and wrapper direction checked.
### Entry 131

- Status: completed
- Topic: GS NPC drop, range, status, and broadcast API expansion
- Evidence: migrated 10 canonical NPC methods and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: callers, overloads, return types, collisions, recursion, and wrapper direction checked.
### Entry 132

- Status: completed
- Topic: GS dungeon NPC and status/trade lifecycle API canonicalization
- Evidence: migrated 10 canonical methods and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: overloads, static/instance resolution, collisions, recursion, callers, and wrapper direction checked.
### Entry 133

- Status: completed
- Topic: GS mission promotion API canonicalization
- Evidence: migrated 10 canonical mission APIs and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: mission callers, signatures, overloads, collisions, recursion, payload preservation, and wrapper direction checked.
### Entry 134

- Status: completed
- Topic: GS mission promotion phase API expansion
- Evidence: migrated 10 canonical promotion methods and retained 10 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: nested mission callers, signatures, overloads, collisions, recursion, and wrapper direction checked.
### Entry 135

- Status: completed
- Topic: GS mission, item, BOSS, and operations API synchronization
- Evidence: migrated 12 canonical methods, updated internal callers, and retained 12 one-way Chinese compatibility wrappers with Vietnamese business comments.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: symbol resolution, overloads, collisions, recursion, callers, and wrapper placement checked.
### Entry 136

- Status: completed
- Topic: GS mission, BOSS, item, and NPC lifecycle synchronization
- Evidence: migrated 12 canonical methods, added one-way Chinese compatibility wrappers, and fixed caller symbol resolution after collision audit.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: comments, overloads, static/instance resolution, collisions, recursion, callers, and wrapper placement checked.
### Entry 137

- Status: completed
- Topic: GS expedition-team packet handler canonicalization
- Evidence: migrated 10 packet handlers for team creation, management, joining, entry, leader assignment, removal, movement, and panels; retained 10 one-way Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: overloads, packet arguments/lengths, collisions, recursion, callers, and wrapper direction checked.
### Entry 138

- Status: completed
- Topic: GS expedition-team packet continuation API canonicalization
- Evidence: migrated 10 handlers for leaving teams, listing/details, joining/canceling, management, mercenary hall, and member refresh; retained 10 one-way Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: packet argument/length preservation, overloads, collisions, recursion, callers, and wrapper direction checked.
### Entry 139

- Status: completed
- Topic: GS expedition-instance lifecycle API canonicalization
- Evidence: migrated 10 expedition/dungeon methods, retained 10 one-way Chinese compatibility wrappers, and preserved named-argument compatibility.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and 133 existing warnings.
- Audit: callbacks, overloads, named arguments, collisions, recursion, callers, and packet invariants checked.
### Entry 141

- Status: completed
- Topic: LoginServer/GS hand-off state and Connect protocol continuation
- Evidence: added 10 English session-state properties in LoginServer and canonicalized 6 Connect/Players hand-off methods with one-way Chinese compatibility aliases/wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: wrapper direction, recursion, signatures, caller resolution, named arguments, and protocol payload invariants checked.
- Note: the next expansion must migrate the remaining direct callers in one larger hand-off workflow rather than create duplicate wrappers.
### Entry 142

- Status: completed
- Topic: GS connection-login and server-time canonicalization
- Evidence: migrated connection login, robot connection login, robot character login, secondary connection login, and world-time send implementations to English cores with 5 one-way Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: comments, wrapper direction, recursion, overloads, collisions, caller dispatch, and packet invariants checked.
### Entry 143

- Status: completed
- Topic: GS connection and world-time implementation cores
- Evidence: migrated 5 implementation methods for normal connection login, robot connection/character login, secondary login, and server-time dispatch; retained 5 one-way Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: English comments, wrapper direction, recursion, overloads, collisions, dispatcher callers, and packet invariants checked.
### Entry 144

- Status: completed
- Topic: GS login validation, character login, and switch configuration cores
- Evidence: migrated 6 Chinese implementation handlers to English cores and retained 6 one-way Chinese compatibility wrappers; dispatch paths remain compatible.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: comments, recursion, overloads, collisions, caller resolution, and packet invariants checked.
### Entry 145

- Status: completed
- Topic: GS login handler English core continuation
- Evidence: moved 6 remaining login/configuration implementations behind English cores and retained 6 one-way Chinese compatibility wrappers; existing dispatchers continue to resolve.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: Vietnamese comments, wrapper direction, recursion, overloads, collisions, caller resolution, and packet invariants checked.
### Entry 146

- Status: completed
- Topic: GS character lifecycle English core migration
- Evidence: migrated 6 implementations for character deletion, deletion result, creation, existence checking, and return-to-list; retained 6 one-way Chinese compatibility wrappers and preserved delete overloads.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: comments, wrapper direction, recursion, overloads, collisions, dispatcher callers, and character packet invariants checked.
### Entry 147

- Status: completed
- Topic: GS character-list and rename continuation
- Evidence: migrated list loading and rename implementations to English cores, added Vietnamese business comments, and routed English dispatchers while retaining Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: wrapper direction, recursion, overloads, collisions, callers, and character packet invariants checked.
### Entry 140

- Status: completed
- Topic: GS faction-war messaging and blood-war timer synchronization
- Evidence: migrated 8 faction-war client messaging APIs and 7 blood-war timer callbacks; retained 15 one-way Chinese compatibility wrappers and moved internal registrations/callers to English.
- Rule: added adjacent Vietnamese business comments to every English method; preserved original wrapper parameters and packet/timer behavior.
- Verification: LoginServer Debug|x86 passed with 0 errors; GS Debug|x86 passed with 0 errors and existing warnings only.
- Audit: wrapper direction, recursion, overloads, named parameters, caller resolution, packet bytes/opcodes/offsets, and timer registrations checked.
### Entry 148

- Status: completed
- Topic: GS character deletion rejection and list-exit notifications
- Evidence: migrated 3 implementations to English cores, retained 3 one-way Chinese compatibility wrappers, and routed list-exit callers to English.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: comments, wrapper direction, recursion, overloads, collisions, callers, and packet invariants checked.
### Entry 149

- Status: completed
- Topic: GS packet and player-status English cores
- Evidence: migrated 6 packet/status implementations to English cores with 6 one-way Chinese compatibility wrappers; packet dispatchers now call the English cores.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: Vietnamese comments, wrapper direction, recursion, overloads, collisions, caller routing, and packet invariants checked.
### Entry 150

- Status: completed
- Topic: GS player timers and status cleanup cores
- Evidence: migrated 5 Chinese timer/status implementations to English cores with 5 one-way Chinese compatibility wrappers; preserved timer registrations and state cleanup behavior.
- Verification: LoginServer Debug|x86 passed with 0 errors and 2 existing warnings; GS Debug|x86 passed with 0 errors and existing warnings.
- Audit: comments, wrapper direction, recursion, overloads, collisions, callers, and timer/state invariants checked.

### Entry 151

- Status: completed
- Topic: GS party/rose/faction/training/equipment/honor English caller synchronization
- Evidence: updated 13 dispatchers to call English canonical methods, added Vietnamese business comments to the 13 implementations, and preserved Chinese compatibility wrappers including overloads.
- Verification: LoginServer Debug|x86 and GS Debug|x86 both passed with 0 errors; GS warnings are pre-existing.
- Audit: checked wrapper direction, recursion, overloads, collisions, caller paths, and packet argument preservation.

### Entry 152

- Status: completed
- Topic: GS fourth-to-twelfth job skill-book API synchronization
- Evidence: 8 English canonical APIs now serve 61 direct references; all 8 Chinese compatibility wrappers remain and are explicitly labeled.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comments, wrapper direction, overload/signature collisions, caller routing, and absence of self-recursive wrappers.

### Entry 153

- Status: completed
- Topic: GS MissionClass promotion workflow parameter synchronization
- Evidence: synchronized English parameter names in 20 related quest/promotion methods; retained local compatibility aliases so existing quest logic and positional callers remain unchanged.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked method comments, Chinese wrapper preservation, positional caller compatibility, overloads, collisions, and unchanged quest/protocol data.

### Entry 154

- Status: completed
- Topic: GS Players packet/item/party/honor/skill-book parameter synchronization
- Evidence: synchronized English parameter names in 20 related methods while retaining local compatibility aliases and existing Chinese wrappers.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comments, wrapper direction, overload/signature collisions, caller routing, and packet argument preservation.

### Entry 155

- Status: completed
- Topic: LoginServer/GS connection broadcast and character hand-off parameter synchronization
- Evidence: synchronized 20 related English API signatures/parameters across Connect, Players, World and OpenClass; preserved legacy wrappers, positional calls, and packet state.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked Vietnamese comments, wrapper direction, recursion, overloads, collisions, caller routing, protocol strings, and packet argument preservation.

### Entry 156

- Status: completed
- Topic: GS item/crafting/pet/title/task parameter synchronization
- Evidence: synchronized English parameter names in 20 related methods while preserving local aliases and Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comments, wrapper direction, recursion, overload/signature collisions, caller routing, and unchanged packet/item behavior.

### Entry 157

- Status: completed
- Topic: GS guild/teleport/party/enhancement/talisman parameter synchronization
- Evidence: synchronized English parameter names in 20 related methods while preserving local aliases, Chinese compatibility wrappers, and packet layout.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comments, wrapper direction, recursion, overload/signature collisions, caller routing, and unchanged packet/item behavior.

### Entry 158

- Status: completed
- Topic: GS auxiliary drop/status/skill/NPC combat parameter synchronization
- Evidence: synchronized English parameter names in 20 related APIs across drop, faction-war, status, skill, and NPC combat classes.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked Vietnamese comments, Chinese wrapper direction, recursion, overloads, collisions, caller routing, and unchanged protocol/data behavior.

### Entry 159

- Status: completed
- Topic: GS World configuration API English canonicalization
- Evidence: added 21 commented English canonical entrypoints for configuration loading and initialization, targeting unchanged legacy Chinese implementations.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comment placement, one-way wrapper direction, recursion, collisions, static/instance signatures, and unchanged configuration/protocol data.

### Entry 160

- Status: completed
- Topic: World configuration caller migration
- Evidence: migrated all targeted Form1 initialization/tool call-sites to 21 English World configuration entrypoints; order and behavior preserved.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; targeted Chinese World calls no longer remain in Form1.
- Audit: checked caller routing, canonical method existence, recursion direction, and unchanged configuration/protocol behavior.

### Entry 161

- Status: completed
- Topic: World configuration residual caller cleanup
- Evidence: migrated the final 7 helper/tool call-sites in FormCreateCdk, Players, and stone-attribute adjustment to English canonical APIs; no targeted legacy calls remain.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; existing GS warnings remain.
- Note: continuation of Batch CP, not a separate business batch.

### Entry 162

- Status: completed
- Topic: World configuration implementation canonicalization continuation
- Evidence: moved 5 World configuration implementations to English canonical names and retained explicit Chinese `wrapper tương thích` methods; existing English loaders now target the new implementations.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Note: continuation of Batch CO, not a separate sub-20 business batch.

### Entry 163

- Status: completed
- Topic: World reward/exchange implementation canonicalization
- Evidence: moved 5 World implementations for battle-royale rewards, stone attributes, item combinations, item exchange, and artifact exchange to English canonical names; retained explicit Chinese `wrapper tương thích` methods.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; existing GS warnings remain.
- Audit: checked wrapper direction, recursion, duplicate names, caller routing, and unchanged configuration data.

### Entry 164

- Status: completed
- Topic: World mission/medicine/movement/redemption/drop implementation canonicalization
- Evidence: moved 11 World implementations to English canonical names and retained explicit Chinese `wrapper tương thích` methods; existing English loaders now target canonical implementations.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comment placement, wrapper direction, recursion, duplicate/static-instance collisions, callers, and unchanged configuration data.

### Entry 165

- Status: completed
- Topic: GS World and expedition initialization English entrypoints
- Evidence: added 20 commented English entrypoints across World configuration and expedition lifecycle/reward initialization; preserved legacy Chinese APIs and contracts.
- Verification: final LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; fixed two intermediate static/instance errors before final build.
- Audit: checked comment placement, recursion, collisions, static/instance signatures, caller compatibility, and unchanged protocol/data behavior.

### Entry 166

- Status: completed
- Topic: GS status-lifecycle caller synchronization
- Evidence: migrated status expiration callers in four status classes to the matching English cleanup APIs; Chinese compatibility entrypoints remain available.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; targeted residual audit is clean.
- Audit: checked caller routing, wrapper direction, recursion, overloads, and unchanged timer/expiry behavior.

### Entry 167

- Status: completed
- Topic: GS Wedding lifecycle English canonicalization
- Evidence: moved 14 wedding online-state, timeout, ceremony-stage, auxiliary-timer, and reward implementations to English canonical names; retained explicit Chinese `wrapper tương thích` methods.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; existing GS warnings are unchanged.
- Audit: checked callback signatures, wrapper direction, recursion, collisions, timer routing, and unchanged wedding behavior.
- Note: continuation of lifecycle migration, to be combined with remaining status/pet methods for the next >=20 batch.

### Entry 168

- Status: completed
- Topic: GS wedding and pet lifecycle canonicalization
- Evidence: canonicalized 21 wedding/pet lifecycle methods with English implementations as the execution path and explicit Chinese compatibility wrappers.
- Verification: LoginServer Debug|x86 and GS Debug|x86 passed with 0 errors; GS warnings are pre-existing.
- Audit: checked comments, wrapper direction, recursion, callback signatures, overloads, collisions, caller routing, and unchanged packet/timer behavior.

### Entry 128

- Status: completed
- Topic: GS GM forms + Lua script bridge Vietnamese documentation batch (225 methods across 5 files)
- Evidence: added 225 Vietnamese `<summary>` doc comments: GMGJ.cs (48 - GM main form), SendItem.cs (42 - item/shop/force-drop form), ItemEdit.cs (28 - TBL_XWWL_ITEM DB editor), frmRobot.cs (23 - robot bulk register/login/kick/guild), ScriptClass.cs (84 - Lua bridge with full reflection mechanism documented: marker-call pattern fills _Xxx method-name fields, RegisterFunction Lua-to-C# mapping table, per-API Lua names).
- Compatibility: comment-only; Lua reflection contract flagged immutable; original 系统提示 hardcoded-message bug documented (not fixed - behavior preserved).
- Verification: GS Debug|x86 build passed with 0 errors / 132 baseline warnings after the batch.
- Note: intermediate build failure (18 errors) was another session mid-refactor of 势力战系统.cs/EventClass.cs - verified unrelated, resolved itself when that session completed. Ledger entry: DOC-VI-004.
### Entry 169

- Status: completed
- Topic: Wedding lifecycle canonicalization verification and documentation rule hardening.
- Evidence: Wedding English implementations are the execution path; Chinese timer/event names remain one-way compatibility wrappers.
- Verification: LoginServer Debug|x86 and GS Debug|x86 builds passed with 0 errors; GS retains only the known net461 package support warning.
- New hard rule: every new/renamed English method gets an immediate Vietnamese business comment, checked in both GS and LoginServer.
### Entry 170

- Status: completed
- Topic: GS PlayersBes canonical English API comment coverage.
- Evidence: 20 English methods in inventory, character-item, status, cleanup, and announcement paths now carry immediate Vietnamese business comments.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; GS warnings remain pre-existing.
- Next: continue with Chinese implementation renames in pet/inventory utilities after caller and overload mapping.
### Entry 171

- Status: completed
- Topic: PlayersBes inventory/pet/ranking/routing canonicalization.
- Evidence: cumulative 20+ related APIs now expose English canonical implementations, including `FindPlayerById`, `FindPlayerByName`, `FindQuestInventoryItem`, inventory slot/item APIs, pet APIs, ranking APIs, and `UpdateServerList`.
- Verification: LoginServer and GS Debug|x86 passed with 0 errors; known GS net461 warnings remain. No protocol, SQL/schema, packet, or Lua contract changed.
- Audit: Chinese wrappers are one-way and labeled `wrapper tương thích`; overloads and caller resolution checked.
### Entry 172

- Status: completed
- Topic: PlayersBes inventory/pet/ranking/routing second canonicalization wave.
- Evidence: 20 related methods now have English canonical implementations, including pet data overloads, `IsPet`, recovery methods, inventory/kho lookup, ranking, routing, and connected-player lookup.
- Verification: LoginServer and GS Debug|x86 passed with 0 errors; existing GS net461 warnings remain.
- Audit: verified Vietnamese business comments, one-way Chinese wrappers labeled `wrapper tương thích`, overload preservation, caller resolution, and unchanged protocol/SQL/Lua contracts.
- Next: continue migrating remaining high-volume callers in `Players.cs`, then inspect LoginServer connection/session counterparts.
### Entry 173

- Status: completed
- Topic: LoginServer session-state English alias caller alignment.
- Evidence: 20+ state assignments/readers now use English aliases while Chinese properties remain compatibility backing state.
- Verification: LoginServer and GS Debug|x86 passed with 0 errors; only known warnings remain.
- Audit: hand-off literals and field order preserved; no SQL/schema, packet/opcode, or Lua/reflection changes.
- Next: continue remaining `userlist` and GS connection/session callers.
- Continuation: `userlist.cs` now uses English state aliases for the repeated kick/display/account-filter paths; paired Debug|x86 builds passed with 0 errors.
- Hard rule verified: renamed/canonical English APIs retain immediate Vietnamese business-purpose comments; Chinese compatibility wrappers remain one-way and labeled.
- Batch CY completed: 40 LoginServer restricted-user menu callers now use `AddRestrictedUser` with English server/world aliases; paired builds passed with 0 errors.
- Batch CZ completed: LoginServer client-operation implementation and callers now use `SendClientOperation`; `OpClient|` wire text and opcode values were preserved. Paired builds passed with 0 errors.
- Batch DA completed: 20+ LoginServer `World.cs` player-session state accesses now use English aliases across multi-login, hand-off, registration, lookup, and kick paths. Paired builds passed with 0 errors.
- Batch DB completed: added 20 English two-way aliases for LoginServer connection and multi-login configuration while preserving all Chinese INI keys and backing fields. Paired builds passed with 0 errors.
- Batch DC completed: migrated 20+ LoginServer configuration callers to English aliases across listener startup, reconnect limits, socket state, and attack-server connection. Paired builds passed with 0 errors.
- Batch DC continuation: migrated remaining `Form1.cs` listener-restart and status callers to English configuration aliases; residual audit was clean and paired builds passed with 0 errors.
- Batch DD completed: migrated 20+ GS `Connect.cs` lookup, login/kick, broadcast, chat, and packet callers to English canonical APIs; protocol dispatch and payload contracts preserved. Paired builds passed with 0 errors.
- Batch DE completed: canonicalized GS player client-operation API to `SendClientOperation` and migrated 20+ callers; retained one-way `OpClient` compatibility wrapper and preserved packet layout. Paired builds passed with 0 errors.
- Batch DF completed: migrated 20+ GS connection text-send callers to `SendText`, preserving every protocol command/payload string and retaining the legacy `发送` wrapper. Paired builds passed with 0 errors.
- Batch DF continuation: migrated 15 additional GS event-war text-send callers to `SendText`; paired builds passed with 0 errors and remaining legacy callers were inventoried without changing payloads.
- Batch DF final continuation: migrated the remaining 23 GS text-send callers; only the documented `发送 -> SendText` compatibility wrapper remains, and paired builds passed with 0 errors.
- Batch DG completed: synchronized 20+ GS broadcast message parameters across canonical English methods and Chinese compatibility wrappers; protocol/payload contracts were preserved and paired Debug|x86 builds passed with 0 errors.
- Batch DH completed: LoginServer `SockClient.Sendd` implementation and 50+ internal callers now use canonical `SendText`; only the labeled compatibility wrapper remains. CC99 framing and every protocol command/payload were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch DI completed: added 18 English canonical LoginServer `playerS` combat-thread properties and migrated `ATPlayerHandler` accesses; Chinese properties/backing state and all protocol contracts were preserved. Paired Debug|x86 builds passed with 0 errors.
- Batch DJ completed: migrated 27 GS wedding timer registrations/internal calls to English canonical handlers while retaining 15 labeled Chinese compatibility wrappers; timer ordering and protocol contracts were preserved. Paired Debug|x86 builds passed with 0 errors.
- Batch DK completed: canonicalized 14 GS PvP/field-event timer handlers and migrated their internal registrations/startup calls; retained 14 labeled Chinese compatibility wrappers and preserved event/protocol contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DL completed: aligned GS expedition, ice-palace, and Blood War timer APIs/callers to English canonical handlers, retained Chinese compatibility wrappers, and passed paired Debug|x86 builds with 0 errors.
- Batch DM completed: migrated the large GS status-expiration caller group to typed English clear methods, corrected receiver-specific overloads, retained Chinese wrappers, and passed paired Debug|x86 builds with 0 errors.
- Batch DN completed: fixed the GS `HandleWarehouseTransaction` self-recursion by introducing `HandleWarehouseTransactionCore` and restoring the labeled `仓库存取` compatibility wrapper. Added the hard rule that every English canonical public handler must carry an adjacent Vietnamese business-purpose comment. Paired Debug|x86 builds passed with 0 errors.
- Batch DO completed: finalized the 20-property English LoginServer hand-off/session state alias group with Vietnamese business comments, preserving Chinese backing fields and all GS/LS protocol contracts. Duplicate and wrapper audits passed; paired Debug|x86 builds passed with 0 errors.
- Batch DP completed: documented all 20 related LoginServer `World` English configuration aliases with individual Vietnamese business comments. Chinese backing fields and configuration keys were preserved; audits passed and paired Debug|x86 builds passed with 0 errors.
- Batch DQ completed: canonicalized GS `Connect` socket callbacks to English names, migrated the remaining internal receive callback registration, and retained one-way legacy bridges with Vietnamese comments. CC99/protocol/payload contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch DR completed: verified the 20-method LoginServer `World` session-management group uses English canonical callers, with Chinese names restricted to labeled compatibility wrappers. Comment/residual/wrapper audits passed; paired Debug|x86 builds passed with 0 errors.
- Batch DS completed: migrated LoginServer hand-off payload callers to English `OriginalServer*` and `SilverSquareServer*` properties; targeted Chinese residuals are zero. Protocol field order and payload content were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch DT completed: added 20 English aliases across GS configuration and LoginServer connection models with per-alias Vietnamese business comments. Chinese backing fields and all protocol/configuration contracts were preserved; audits passed and paired Debug|x86 builds passed with 0 errors.
- Batch DU completed: migrated independent GS configuration callers to English `HairStyleEnabled`, `OriginalClothingEnabled`, and `PetExperienceRate` aliases; packet-layout state remained unchanged. Audits passed and paired Debug|x86 builds passed with 0 errors.
- Batch DV completed: migrated 20+ GS title/appearance configuration callers to English martial-honor, hairstyle, and vegetable-weapon aliases. Targeted Chinese caller residuals are zero; packet/configuration contracts were preserved and paired Debug|x86 builds passed with 0 errors.
- Batch DW completed: migrated independent GS confession, trading, and voice-message callers to English configuration aliases. Packet-reader Chinese assignments were preserved intentionally; audits passed and paired Debug|x86 builds passed with 0 errors.
- Batch DX completed: added 10 English LoginServer `NetState` connection-state aliases and migrated the world-removal caller to `RemoveWorldId`; legacy method wrappers remain one-way. Native connection typing was preserved; paired Debug|x86 builds passed with 0 errors.
- Batch DY completed: canonicalized LoginServer `NetState` startup and packet processing to `StartNetworkProcessing` and `ProcessReceivedPacket`, with receiver-specific caller audit and compatibility wrappers. Paired Debug|x86 builds passed with 0 errors.
- Batch DZ completed: migrated the remaining GS non-packet runtime configuration callers to English party and martial-honor aliases. Chinese residuals outside packet-reader assignments are zero; paired Debug|x86 builds passed with 0 errors.
- Batch EA completed: migrated LoginServer session callers in `World`, `SockClient`, and `userlist` to `BoundAccount` and `OfflineTraining`; Chinese receiver-field residuals are zero. Protocol inputs were preserved and paired Debug|x86 builds passed with 0 errors.
- Batch EB completed: continued receiver-typed LoginServer session migration for `SevConnClass` and `playerS` English properties; preserved `KillClass.conn` after type audit. Paired Debug|x86 builds passed with 0 errors.
- Batch EC completed: finalized 20+ related English aliases across LoginServer connection models and migrated valid session callers to canonical names. Legacy backing fields and native/protocol contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch ED completed: migrated `NetState` construction to English `ClientInfo` aliases for network state, IP address, and world routing. Native/map/packet contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EE completed: synchronized remaining `ClientInfo`/`NetState` callers to English network-state aliases and confirmed zero legacy field access in callers. Native socket and packet contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EF completed: documented six LoginServer `Player` Chinese compatibility wrappers for authentication, version, server-list, and packet-builder APIs. Wrapper direction and comments passed; paired Debug|x86 builds passed with 0 errors.
- Batch EG completed: added six English LoginServer `SockClient` connection-state aliases with Vietnamese business comments, retaining legacy backing fields and all wire contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch EH completed: canonicalized LoginServer `SockClient` frame/command dispatch and migrated `BbcServer`; legacy processing names remain labeled wrappers. CC99 and payload contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EI completed: renamed LoginServer `SockClient.Start` to `StartConnectionProcessing`, migrated its caller, and retained the labeled compatibility wrapper. Paired Debug|x86 builds passed with 0 errors.
- Batch EJ completed: renamed LoginServer `SockClient.Logout(IntPtr)` to `DisconnectSession`, migrated `BbcServer`, and preserved the distinct `WGHandler.Logout()` overload. Paired Debug|x86 builds passed with 0 errors.
- Batch EK completed: added three English LoginServer `Player` session-state aliases and migrated the listener session check. Legacy backing fields and protocol/login values were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EL completed: added `KillClass` English retry-state aliases and migrated all LoginServer `Player` callers from `conn/move`. Legacy backing state and timer behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EM completed: synchronized LoginServer `ServerInfo` metadata through five English aliases and migrated connection lifecycle callers. Native handles and socket contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EN completed: completed Vietnamese business comments for remaining public English `SockClient` state properties and revalidated the API surface. No behavior or wire contract changed; paired Debug|x86 builds passed with 0 errors.
- Batch EO completed: canonicalized LoginServer `TcpServer` lifecycle methods and migrated listener callers, retaining labeled compatibility wrappers. Socket behavior and wire contracts were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EP completed: added Vietnamese-documented English `RunMoreClass` session-limit aliases and migrated LoginServer callers. Legacy backing properties and multi-login behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EQ completed: canonicalized GS `Connect.SendGlobalAnnouncement` and migrated GS `Connect.SendText` callers. Chinese compatibility wrappers remained one-way; protocol strings and payloads were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch ER completed: added English NPC range aliases with Vietnamese business comments and migrated 20 GS NPC/lifecycle callers. Chinese wrappers and gameplay behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch ES completed: migrated 20 additional GS NPC combat/lifecycle callers to existing English APIs. Chinese wrappers, arguments, gameplay calculations, and wire behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch ET completed: migrated 20 additional GS NPC combat/range callers to English APIs, including party and PK systems. Chinese wrappers and gameplay/wire behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EU completed: canonicalized GS `PlayersBes.UpdatePlayerData` and migrated 20+ player-state synchronization callers. The Chinese compatibility wrapper and packet layout were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EV completed: migrated 20 additional GS player-state synchronization callers to `UpdatePlayerData`. Legacy wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EW completed: migrated 20 additional GS status, mission, and RWSXB callers to `UpdatePlayerData`. The compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EX completed: migrated 20 additional GS player-state callers to `UpdatePlayerData`, including Players self-call flows. Packet helper, compatibility wrapper, and wire behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch EZ completed: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`. The Chinese compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FA completed: migrated 35 additional `Players` self-call synchronization sites to `UpdatePlayerData`. Legacy wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FB completed: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; 60 English self-calls are now confirmed. Compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FC completed: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; 80 English self-calls are now confirmed. Compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FD completed: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; 100 English self-calls are now confirmed and 15 legacy self-calls remain. Compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FE completed: migrated 20 additional direct `Players`/`base` synchronization callers to `UpdatePlayerData`. Compatibility wrapper and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FF completed: canonicalized GS QiGong recalculation as `RecalculateQiGongStats` and migrated 20+ callers. Chinese wrapper, skill calculations, packet data, and protocol strings were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FH completed: migrated 20 additional GS QiGong recalculation callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FI completed: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`. Compatibility wrapper, lock/log text, skill calculations, and packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FJ completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FK completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FL completed: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FM completed: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FN completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FO completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FP completed: migrated 20 additional GS `player.更新气功()` callers; English QiGong callers reached 202 and residual dot-calls reduced to 151. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FR completed: migrated 20 additional GS `player.更新气功()` callers; English player callers reached 183 and residual player calls reduced to 128. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FS completed: migrated 20 additional GS `player.更新气功()` callers; English player callers reached 203 and residual player calls reduced to 108. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FT completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 223 and residual player calls reduced to 88. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FU completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 243 and residual player calls reduced to 68. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FV completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 263 and residual player calls reduced to 48. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FW completed: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 283 and residual player calls reduced to 28. Compatibility wrapper and skill/packet behavior were preserved; paired Debug|x86 builds passed with 0 errors.
- Batch FX completed: migrated the final 28 GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 311 and residual direct player calls reached 0. The labeled compatibility wrapper remains; paired Debug|x86 builds passed with 0 errors.
- Batch FY completed: canonicalized both GS couple-prompt payload overloads under English `SendCouplePromptCore`, renamed their local parameters, and migrated 16 Wedding callers to English overloads. Chinese wrappers remain labeled; packet behavior was preserved and paired Debug|x86 builds passed with 0 errors.
- Batch FZ completed: synchronized 21 GS event-timer callbacks under English canonical names across faction war, PvP, world/field BOSS, immortal-demon war, and rock-paper-scissors. Chinese wrappers remain labeled; paired LoginServer and GS Debug|x86 builds passed with 0 errors. Remaining Chinese timer APIs are tracked for the next batch.
- Batch GAA completed: synchronized GS guild-gate war, Fumo dungeon, global experience, and double-honor timer APIs under English canonical implementations; retained labeled Chinese wrappers and preserved gameplay/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAB completed: added 20 English GS item-state accessors and aligned the blood guild-war timer callbacks to English implementations. Chinese compatibility surfaces remain available; item bytes/offsets and protocol/data contracts were preserved. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAC completed: added 20 English GS item combat/enhancement accessors with Vietnamese business comments, preserving Chinese backing properties and all item byte/protocol contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAD completed: added 20 English GS item combat-bonus and enhancement accessors, preserving Chinese backing properties and item/protocol/data contracts. Audit found no collisions; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAE completed: added 20 English GS `FLD_*` item metadata accessors, preserving Chinese backing properties and read-only semantics. A setter mismatch was caught by build and corrected before verification; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAF completed: added 20 English GS item auxiliary-enhancement accessors, preserving Chinese backing properties, read/write semantics, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAG completed: migrated more than 20 `PlayersBes` equipment-stat callers from Chinese item properties to English accessors while preserving formulas and data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAH completed: migrated more than 20 equipped-item stat reads in `PlayersBes.cs` to English accessors, preserving formulas and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAI completed: migrated more than 20 equipped-item and pet-equipment property reads to English accessors, preserving receiver-specific formulas and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAJ completed: migrated more than 20 direct `PlayersBes` item deletion and warehouse callers to `ItemId`, `ItemType`, and `GlobalItemId`, preserving audit text, item-byte reset, warehouse initialization, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAK completed: migrated more than 20 remaining shared equipment combat-stat callers in `PlayersBes.cs` and `Players.cs` to English accessors, preserving formulas, item-byte decoding, validation, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAL completed: migrated more than 20 LoginServer attack-dispatcher delegate/task callers to canonical English handlers while retaining labeled Chinese compatibility wrappers and preserving packet/thread behavior. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAM completed: migrated more than 20 GS consumable-item byte-state callers to `ItemBytes` and `ItemQuantityBytes`, preserving numeric/byte distinctions, packet offsets, quantity behavior, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAN completed: migrated more than 20 GS expedition-team packet dispatcher and internal team-update callers to English implementations, retaining labeled Chinese compatibility wrappers and preserving packet, command, SQL/schema, and Lua contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAO completed: canonicalized the GS expedition-team lookup method as `GetExpeditionTeamInfo`, migrated all internal callers, and retained the labeled Chinese compatibility wrapper. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAP completed: migrated more than 20 GS expedition initialization/state callers to English accessors, preserving NPC order, timers, map data, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAQ completed: migrated more than 20 internal and cross-class GS expedition state callers to English accessors, preserving NPC lifecycle, timers, map data, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAR completed: migrated more than 20 GS `PlayersBes` item validation and combat-threshold callers to English accessors, preserving formulas, audit strings, item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAS completed: migrated more than 20 GS special-equipment recognition and enhancement callers from `Get物品ID` to `ItemId`, preserving literal IDs, branch behavior, packet data, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAT completed: migrated more than 20 GS equipment byte-state and packet assembly callers to `ItemBytes` and `ItemQuantityBytes`, preserving byte semantics, offsets, payload, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAU completed: migrated more than 20 `LoaiVatPham` enhancement formula callers from `物品属性强` to `EnhancementLevel`, preserving arithmetic, thresholds, item/protocol/data contracts, and wrapper backing. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAW completed: migrated more than 20 `LoaiVatPham` enhancement-stage callers to `AttributeStageType`, `AttributeStageCount`, and `EnhancementAttributeType`, preserving formulas and contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAY completed: migrated more than 20 GS awakening/stage callers to English item accessors, preserving the separate awakening-attachment field, packet layout, formulas, and item/protocol/data contracts. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
- Batch GAZ completed: migrated more than 20 GS awakening/evolution/intermediate-soul callers to English accessors across packet, combat, audit, and storage flows. Preserved the distinct awakening-attachment field, packet layout, formulas, and item/protocol/data contracts; paired LoginServer and GS Debug|x86 builds passed with 0 errors. Vietnamese business-purpose comments are now a hard requirement for English APIs.
- Batch GBA completed: migrated 24 LoginServer configuration and connection-state callers to canonical English accessors and methods, preserving Chinese configuration keys, protocol commands, packet behavior, and compatibility wrappers. Both LoginServer and GS Debug|x86 builds passed with 0 errors; Vietnamese business-purpose comments were audited.
- Batch GBB completed: migrated more than 20 GS `LoaiVatPham` evolution/awakening/soul-attachment callers in `Players.cs` to English accessors. Excluded `HcItimesClass` fields after type audit; preserved packet layout, formulas, SQL/schema, Lua exports, and compatibility behavior. Both builds passed with 0 errors.
- Batch GBC completed: migrated more than 20 remaining GS `LoaiVatPham` item-audit, expiration, validation, enhancement-formula, and recreation callers to English accessors. Both Debug|x86 builds passed with 0 errors; protocol, data, wrapper, and comment rules were audited.
- Batch GBD completed: migrated more than 20 remaining GS `LoaiVatPham` soul-attachment threshold/formula callers in `PlayersBes.cs` to `IntermediateSoulAttachment`. Both Debug|x86 builds passed with 0 errors; data distinctions and protocol contracts were preserved.
- Batch GBE completed: migrated more than 20 GS `LoaiVatPham` magic-attribute audit/serialization reads to `MagicAttribute0..4`, preserving item state, audit text, packet/protocol, SQL/schema, Lua exports, and wrappers. Both builds passed with 0 errors.
- Batch GBF completed: migrated more than 20 GS `LoaiVatPham` magic-attribute recognition and packet callers to English accessors, preserving literal IDs, byte widths, offsets, payload ordering, and all data/protocol contracts. Both builds passed with 0 errors.
- Batch GBG completed: migrated more than 20 GS `LoaiVatPham` magic validation, crafting-threshold, and attribute-packet callers to `MagicAttribute1..4`, preserving conditions, offsets, payload order, and data/protocol contracts. Both builds passed with 0 errors.
- Batch GBH completed: migrated more than 20 GS `LoaiVatPham` personal-shop, crafting, recreation, and packet magic-attribute callers to `MagicAttribute0..4`, preserving byte order/widths, offsets, payload, SQL/schema, protocol commands, and Lua exports. Both builds passed with 0 errors.
- Batch GBI completed: migrated more than 20 GS `LoaiVatPham` soul-absorption magic-progress reads/writes to English accessors, preserving item IDs, formulas, replacement behavior, packet offsets/widths/order, and all data/protocol contracts. Both builds passed with 0 errors.
- Batch GBJ completed: migrated more than 20 GS `LoaiVatPham` experience-gem, item-sale, and absorption magic callers to `MagicAttribute0..4`, preserving formulas, sale parameters, item IDs, packet layout, SQL/schema, protocol, Lua exports, and wrappers. Both builds passed with 0 errors.
- Batch GBK completed: renamed the `LoaiVatPham` accessory enhancement recovery implementation to `GetAccessoryEnhancementBarrierRecovery`, added a Vietnamese business comment, and migrated more than 20 formula callers. The Chinese name remains an explicit compatibility wrapper; both builds passed with 0 errors.
- Batch GBL completed: renamed three `灵兽类` implementations to `CalculateBaseStats`, `CalculatePetEquipmentStats`, and `SavePetData`, added Vietnamese business comments, retained Chinese compatibility wrappers, and migrated 20 direct callers. Both builds passed with 0 errors.
- Batch GBM completed: migrated 20+ GS `NpcClass` movement, attack, health, visibility, revive, area-broadcast, and NPC refresh callers to English canonical methods. Chinese compatibility wrappers were retained and English methods remain annotated with Vietnamese business-purpose comments. Both builds passed with 0 errors; only pre-existing warnings remain.
- Batch GBN completed: made `IsPlayerWithinRange(int, Players)` canonical and migrated 20+ GS group/support/combat/visibility callers; retained `查找范围玩家` as a labeled compatibility wrapper, preserved overload boundaries and all protocol/data contracts. Both builds passed with 0 errors.
- Batch GBO completed: converted 20 related `Players` guild-war, artifact-battle, guild-state, PK, reward, currency, ranking, enhancement, cape, countdown, and score implementations to English canonical `Core` methods with Vietnamese business comments. Chinese compatibility wrappers were retained; both builds passed with 0 errors.
- Batch GBP completed: migrated 20+ LoginServer `World.SetConfig`/`SetConfig3` assignments to typed English configuration aliases while preserving Chinese INI keys, defaults, legacy fields, and all contracts. Both builds passed with 0 errors.
- Ongoing GS connection-session audit: changed two verified character-session initialization callers from Chinese wrappers to `RecalculateQiGongStats()` and `InitializeEquippedItems()`. No protocol/data contract changed. LoginServer and GS Debug|x86 builds passed with 0 errors; existing warnings remain.
- Ongoing LoginServer DB/auth alignment: introduced canonical `UpdateLoginIp` and `GetRegionId`, migrated the two real `Player.cs` callers, and added Vietnamese business comments to the English DB/auth APIs. Chinese compatibility wrappers remain; SQL/schema and protocol contracts are unchanged. Both builds passed with 0 errors.
- Batch GBQ completed: synchronized 20+ GS hand-off callers to English `SwitchToServer`, `MoveDuringServerSwitch`, `ConfirmServerSwitch`, and `ClearAbnormalStatusListCore`; only wrapper definitions retain Chinese names. Both Debug|x86 builds passed with 0 errors.
- Batch GBR increment: migrated 8 GS event/dungeon callers from `World.发送特殊公告` to `World.BroadcastSystemNotice`; preserved all notice text and parameters. Both builds passed with 0 errors.
- Batch GBS completed: moved three Lua-facing stat update implementations to English `Core` methods, retained Chinese compatibility wrappers, preserved callback markers, and passed both Debug|x86 builds with 0 errors.
- Batch GBT completed: moved three GS Lua-facing character-state implementations to English `Core` methods, retained Chinese compatibility wrappers and Lua callback behavior, and passed both Debug|x86 builds with 0 errors.
- Ongoing GBU increment: moved 8 GS Lua-facing player property implementations (`GetPlayer_Sex`, `GetPlayer_Name`, `GetPlayer_Qigong_Point`, `SetPlayer_Money`, `GetPlayer_Level`, `GetPlayer_Job`, `GetPlayer_Zx`, `GetPlayer_Job_Level`) into English `Core` methods. Callback names remain compatible via `nameof`; both Debug|x86 builds passed with 0 errors.
- Ongoing GBU increment: added English canonical APIs `LearnSkillPrompt`, `SetPlayerPremiumCurrency`, `SetPlayerMembership`, and `SetPlayerLevel`; retained Chinese `wrapper tương thích`, added Vietnamese business comments, and preserved Lua exports and behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: audited 40 LoginServer `playerS` English session, hand-off, combat-thread, and packet-state members over unchanged Chinese backing fields; added missing Vietnamese business comments without changing protocol layout. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: audited 6 LoginServer `Player.cs` English packet handlers/builders and their Chinese `wrapper tương thích`; preserved opcode, packet length, payload layout, and Lua/API contracts. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: added 6 English `playerS` session-state aliases (`SessionActivityTimer`, `AccountId`, `SessionStartTime`, `IsLoggedOut`, `CurrentServerIdentifier`, `CurrentWorldIdentifier`) over unchanged legacy backing fields. Collision audit and both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 21 Chinese parameter names to English in GS `Connect.cs` hand-off wrappers `用户登陆` and `用户换线登陆`; preserved command names, ordering, parsing, and protocol payload. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized remaining Chinese wrapper parameters in GS `Connect.cs` kick/shout commands to English; preserved command names and protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: introduced `NetState.IsServerSwitching` and migrated 3 GS hand-off callers from direct `换线中` access; preserved Chinese backing compatibility and protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: added 8 English `NetState` connection-state aliases and migrated remaining GS `Connect.cs`/`Listener.cs` callers from direct Chinese state access. Preserved backing fields and protocol behavior; both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated remaining GS `Players.cs` authentication/handoff callers from direct Chinese `NetState` state to English aliases, including binding, online, version, bot, and cloud/offline flags. SQL, command strings, and packets unchanged; both builds passed with 0 errors.
- Batch GBU continuation: migrated 12 GS Event/PVP offline-state caller conditions to English `NetState` aliases; preserved event rules, rewards, compatibility backing fields, and protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 24 GS `UserList.cs` offline/bot/cloud display and management callers to English `NetState` aliases; preserved admin behavior and backing compatibility. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 24 GS `World.cs`/`NpcClass.cs` offline, bot, cloud, broadcast, cleanup, and visibility callers to English aliases; preserved game/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 7 residual GS administrative/support callers in `Form1`, `全体跨线`, `SendItem`, and `HPHCreateItem` to English state aliases. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 21 residual GS `Players.cs` authentication, hand-off, offline, bot, cloud, party, and PVP state accesses to English aliases; preserved SQL/command/packet behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 12 residual GS `frmRobot`, `PlayersBes`, and `FormUser组队` offline/bot/cloud accesses to English aliases; preserved robot/team/reward behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated final 3 GS direct offline-state callers to English aliases; workspace-wide residual audit is clean for the tracked NetState flags. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized parameters in 8 shared `RxjhClass` account/log APIs to English while preserving Chinese method compatibility and exact SQL/schema behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized parameters in 8 shared `RxjhClass` guild APIs to English, retaining Chinese method compatibility and exact stored-procedure/SQL behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized parameters in 8 warehouse and 3 daily-quest shared DB APIs, updating 5 GS named callsites; preserved Chinese methods and SQL/schema. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized parameters in 6 shared mail/marriage/character lookup APIs; preserved Chinese methods and exact SQL/table behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 32 parameters across 4 shared guild-honor update APIs, retaining Chinese methods and local mappings; SQL/stored procedures unchanged. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 16 parameters across 2 shared honor-result APIs with local legacy mappings; preserved SQL/schema, stored procedures, and callers. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 32 parameters across 4 shared honor-creation APIs with local mappings; preserved Chinese methods, stored procedures, SQL/schema, and callers. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized parameters across 8 shared honor lookup and mentor/apprentice APIs; preserved Chinese methods and exact SQL/table behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBV: added 5 English canonical guild-alliance siege DB APIs with Vietnamese business-purpose comments, retained Chinese compatibility wrappers, and migrated the main World caller. SQL/schema/columns and protocol behavior unchanged; GS and LoginServer Debug|x86 builds passed with 0 errors.
- Batch GBW in progress: converted 7 `RxjhClass` consignment DB operations to English canonical methods with Vietnamese comments and one-way Chinese compatibility wrappers. Fixed a parameter-reference compile issue; paired GS/LoginServer Debug|x86 builds now pass with 0 errors.
- Batch GBW completed: migrated the primary `Players.cs` consignment callers to `ConsignDiamonds`, `UpdateConsignmentType`, `UpdateConsignmentTime`, `GetConsignedItem`, and `CancelConsignment`; legacy Chinese callsites audit is clean. Wrapper/comment/recursion audit passed and paired Debug|x86 builds pass with 0 errors.
- Trade safety audit: fixed self-recursion in `HandleTradeItemPlacement`, `HandleTradePacket`, and `AddTradeCompletionItem` by routing to the existing Chinese handlers; packet bytes and opcodes unchanged. Paired builds pass with 0 errors; Core extraction remains in the active trade batch.
- Trade Core continuation: extracted `交易放东西` and `交易大类` bodies behind private English Core methods; English public entrypoints now call Core and Chinese names are explicit `wrapper tương thích`. No packet behavior changed; paired builds pass with 0 errors.
- Batch GBX in progress: added English trade request/accept/cancel entrypoints with Vietnamese business comments and migrated 8 internal dispatch callers; Chinese handlers remain compatibility-preserving behavior sources pending Core extraction. Caller/collision audit and paired Debug|x86 builds pass with 0 errors.
- Trade Core continuation: extracted `AcceptTradeRequestCore`, `HandleOpponentTradeCancellationCore`, and `HandleSelfTradeCancellationCore`; Chinese methods are now one-way `wrapper tương thích`, internal callers use English, and paired builds pass with 0 errors.
- Trade/item safety audit: fixed self-recursion in `AddItem` and marked `增加物品` as a compatibility-preserved implementation during Core extraction. Packet behavior unchanged; paired builds pass with 0 errors.
- Item overload audit: fixed self-recursion in the 13-argument `AddItemWithAttributes`; verified the separate 14-argument overload and both paired builds pass with 0 errors.
- Trade Core continuation: moved the close-trade packet body to `CloseTradeWindowCore`, migrated the English path, and retained `关闭交易窗口` as a one-way `wrapper tương thích`; paired builds pass with 0 errors.
- Item/warehouse safety audit: fixed recursion in `HandleBuySellPacket`, `ProcessWarehouseItemOperation`, four warehouse initializers, `RemoveItem`, and `ReduceItemAttributeQuantity`; Chinese handlers marked compatibility-preserved. Recursion scan and paired builds pass with 0 errors.
- Cross-server contract audit: compared LoginServer session/server-switch/kick English APIs with GS connection callers; no direct mismatch found, and paired Debug|x86 builds pass with 0 errors.
- LoginServer broadcast pass: normalized four Chinese wrapper parameter sets (`发送传音消息`, `发送帮派消息`, `发送同盟消息`, `发送活动消息`) to English; wrapper direction, command strings, and paired builds remain valid with 0 errors.
- GS network pass: introduced `NetState.SendPacket` as the English canonical packet sender and retained `SendPak` as `wrapper tương thích`; collision audit and paired Debug|x86 builds pass with 0 errors.
- GS network continuation: added `SendMultiPacket` and `SendSinglePacket` with Vietnamese business comments; Chinese send methods remain compatibility-preserved and paired builds pass with 0 errors.
- GS network framing pass: English `SendMultiPacketEncrypted` and `SendSinglePacketFramed` now own the unchanged framing logic; stale-variable compile errors were fixed, reference audit passed, and paired builds pass with 0 errors.
- GS caller pass: migrated 6 `NpcClass.cs` packet-send callers to `SendPacket`; workspace audit reports 135 legacy `SendPak` callsites remaining, including 32 in `PlayersBes.cs`. Paired builds pass with 0 errors.
- GS caller batch complete: migrated all 32 `PlayersBes.cs` packet-send callers; `PlayersBes`/`NpcClass` legacy caller audit is clean, workspace counts are 38 English versus 103 legacy calls, and paired builds pass with 0 errors.
- GS caller continuation: migrated 2 siege-system and 1 item-send caller to `SendPacket`; packet IDs unchanged, counts are 41 English versus 100 legacy calls, and paired builds pass with 0 errors.
- GS caller batch: migrated 20 `Players.cs` callers to `SendPacket`; audit confirms unchanged packet IDs/world IDs, counts are 61 English versus 80 legacy `Players.cs` calls, and paired builds pass with 0 errors.
- GS caller batch continuation: migrated another 20 `Players.cs` callers to `SendPacket`; counts are now 40 English versus 60 legacy calls in that file, packet IDs unchanged, and paired builds pass with 0 errors.
- GS caller batch continuation: migrated another 20 `Players.cs` callers; counts are now 60 English versus 40 legacy calls in that file, packet IDs unchanged, and paired builds pass with 0 errors.
- GS caller batch continuation: migrated another 20 `Players.cs` callers; counts are now 80 English versus 20 legacy calls in that file, packet IDs unchanged, and paired builds pass with 0 errors.
- GS caller batch complete: migrated the final 20 `Players.cs` callers; workspace audit reports 141 `SendPacket` callers and zero legacy `SendPak` callers outside the compatibility declaration. Paired builds pass with 0 errors.
- Mission wrapper batch: normalized 19 promotion/pet-promotion wrapper parameter sets in `MissionClass.cs`; Chinese method names and Lua compatibility remain unchanged, and paired builds pass with 0 errors.
- NPC wrapper batch: normalized 20 broadcast/combat wrapper parameter sets in `NpcClass.cs`; fixed one named-argument mismatch, verified static/instance overloads, and paired builds pass with 0 errors.
- ScriptClass wrapper batch: normalized 20 quest/item/stat/inventory/skill/class-transfer wrapper parameter sets to English names, kept Vietnamese business comments and Chinese compatibility exports, and paired GS/LoginServer Debug|x86 builds returned exit 0.
- LoginServer wrapper batch: normalized 20 auth/selection/combat/hand-off/DB/send parameter sets to English names; packet payloads, lengths, commands, SQL and compatibility exports were unchanged. Correct paired Debug|x86 builds returned `LOGIN_EXIT=0` and `GS_EXIT=0`.
- LoginServer follow-up: normalized five auxiliary wrapper parameter sets for announcement, timeout, text-send and framed-send; audit found no recursion/collision and paired builds returned `LOGIN_EXIT=0`, `GS_EXIT=0`.
- ScriptClass continuation: normalized English variables in eight related inventory/skill/state methods; Chinese/Lua exports and gameplay operations stayed unchanged, paired GS/LoginServer Debug|x86 builds returned exit 0.
- ScriptClass continuation 2: normalized 10 qigong/inventory/quest/player lookup methods, preserved Chinese/Lua compatibility and unchanged operations; paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- ScriptClass batch continuation complete: normalized 22 related method variable sets across qigong/inventory/quest/item/player paths; eight remaining Chinese-parameter declarations were isolated for the next batch, with paired builds `GS_EXIT=0`, `LOGIN_EXIT=0`.
- ScriptClass residual batch: normalized eight item-attribute lookup declarations to English `itemId`; Lua/export/item behavior unchanged, paired GS/LoginServer Debug|x86 builds returned exit 0.
- ScriptClass status/quest/skill batch: normalized 10 related method variable sets, preserved Chinese/Lua compatibility and operations, corrected one transient compile collision, and paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- ScriptClass player-stat continuation: normalized 8 experience, martial-merit, sex, and character-name declarations; callbacks and behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- ScriptClass player-stat batch: normalized 10 qigong, money, level, job, and alignment canonical/Core methods; Lua callbacks and behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- NpcClass combat/broadcast continuation: normalized 9 wrapper parameter sets and corrected one named-argument caller; no packet/protocol change, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- PlayersBes message/broadcast batch: normalized 10 related message and nearby-broadcast parameter sets; corrected two context-specific log-variable references found by build, with payloads and overloads unchanged. Paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- PlayersBes pet follow-up: normalized local pet-data variables across both `SendPetData` overloads; SQL and packet layout unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- PlayersBes wrapper continuation: normalized five residual player/item/rose/pet variables; no protocol or export changes, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS status-model continuation: normalized five status-effect and attack-confirmation wrapper parameter sets; overloads and behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS status-model constructor continuation: normalized three `LoaiTrangThaiThem` overloads to English parameters; timer behavior and overloads unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS abnormal-status constructor batch: normalized five player/NPC status constructors to English parameters; timer/status behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS status/skill continuation: normalized one Goddess-status constructor and two skill wrappers; damage/skill behavior and compatibility exports unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS status/attack/trade model batch: normalized four constructors and one `Players.cs` named caller; model behavior and compatibility unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item-model continuation: normalized four `LoaiVatPham` canonical/wrapper parameter sets; buffer offsets, attributes and compatibility unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item-model constructor batch: normalized five item/item-drop constructors to English parameters; serialization and flags unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS drop-model continuation: normalized four boss/elite drop methods to English map/monster variables; conditions and exports unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS Players quest batch: normalized 10 quest stage/prompt/item/data methods and wrappers; restored one required local legacy bridge found by compiler, with quest opcodes/data unchanged. Paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS quest cleanup: removed the scoped Chinese local bridge from `SetQuestDataData`; residual audit is clean and paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS quest wrapper comment audit: added adjacent Vietnamese compatibility comments to 9 Chinese quest wrappers; no runtime/protocol changes, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item caller continuation: migrated six `RWSXB.cs` item-display property accesses to English aliases; payload/output behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item display batch: migrated 24 repeated accesses in `RWSXB.cs` handlers `button6_Click` through `button14_Click` to English item aliases; scoped Chinese-property residual is zero, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item caller batch: migrated 21 `PlayersBes.cs` `Get物品ID` accesses to `ItemId` across bag/warehouse/equipment flows; scoped residual zero, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS equipment validation batch: migrated 25 `PlayersBes.cs` item-ID callers in equipment/PVP and warehouse comparison flows to `ItemId`; scoped residual zero, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS packet-state item batch: migrated 20 `PlayersBes.cs` item-ID accesses to `ItemId` across equipment selection, HP/MP calculations, and packet-state paths; packet write ordering/opcodes/payload unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item bind/unbind continuation: migrated 6 `RWSXB.cs` `Get物品数量` getter callers to `ItemQuantity`; raw byte serialization and bind/unbind behavior unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item-consumption continuation: migrated 8 `Players.cs` item-ID/quantity callers in the experience-item consumption flow to `ItemId`/`ItemQuantity`; scoped residual zero, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS sale-flow continuation: migrated 8 `Players.cs` item quantity/global-ID getter callers in the sale flow to English aliases; scoped residual zero, payload parameters unchanged, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS equipment-set continuation: migrated 7 `Players.cs` global-ID getter callers in equipment-set dispatch to `GlobalItemId`; scoped audit found 2 remaining entries in the same region, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS World broadcast parameter batch: normalized 3 canonical English method parameter sets in `World.cs`; scoped Chinese parameter residual zero, packet offsets/opcodes unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS World compatibility-parameter batch: normalized 5 Chinese wrapper parameter sets to English locals; wrapper names and canonical call direction preserved, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS NPC/faction parameter batch: normalized 2 canonical method parameter sets and 18 `AddNpc2` named callers; `一次性怪:` residual zero, Vietnamese business comment added for `AddNpc2`, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS NPC spawn parameter batch: normalized `AddNpc` parameters and added Vietnamese business comment; all named callers now use `isOneTimeMonster`, NPC registration/spawn behavior unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS NPC persistence parameter batch: normalized `SerNpc` parameters to `monsterId/mapId`; scoped compiler residual fixed, SQL/schema and persistence behavior unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS persistent NPC API batch: added canonical `SpawnPersistentNpc`, retained `SerNpc刷怪` as a one-way `wrapper tương thích`, and migrated `NPCADD.cs`; wrapper/caller audit passed and paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS user lookup caller batch: migrated 14 `World.检查玩家` user-ID callers to `FindPlayerByUserId`; Chinese wrapper retained, lookup semantics unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS world-ID lookup caller batch: migrated 20 `World.检查玩家世界ID` callers to `FindPlayerByWorldId`; wrapper retained and world-ID semantics unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS name lookup caller batch: migrated 20 `GMGJ.cs` name lookup callers to `FindPlayerByName`; 13 legacy calls remain in the form for next continuation, wrapper retained, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS name lookup expansion batch: migrated 13 remaining `GMGJ.cs` calls and 20 `SendItem.cs` callers to `FindPlayerByName`; 4 `SendItem.cs` legacy calls remain, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS name lookup tools batch: migrated 20 `RWSXB.cs`, 1 `Form4.cs`, and 4 remaining `SendItem.cs` callers to `FindPlayerByName`; workspace residuals remain in other modules/wrapper declarations, paired builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS name lookup cleanup batch: remaining `RWSXB.cs` and final `SendItem.cs` callers now use `FindPlayerByName`; wrapper retained, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS gameplay name lookup batch: migrated 31 `Players.cs` callers to `FindPlayerByName`; one residual remains, wrapper retained, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS gameplay name lookup completion: cleared remaining `Players.cs` `World.检查玩家name` callers; file residual zero, wrapper retained, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS tool/game name lookup batch: migrated 21 executable callers to `FindPlayerByName`; two remaining references are comments only, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS world-ID cleanup batch: migrated 8 remaining executable callers to `FindPlayerByWorldId`; wrapper retained, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- LoginServer multi-login wrapper cleanup: normalized `查询多开数量` parameters to English locals; wrapper direction and multi-login semantics unchanged, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- LoginServer account-session UI batch: renamed `查数量` to `CountBoundAccountSessions` with adjacent Vietnamese business comment; residual old symbol zero, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- LoginServer timer handler batch: renamed 4 private `Elapsed` handlers across `Form1.cs` and `AtServerConnect.cs` to English names and added Vietnamese business-purpose comments immediately above each method; public/protocol APIs unchanged, old handler references zero, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- LoginServer player administration batch: renamed 23 private WinForms menu handlers across `Form1.cs`, `userlist.cs`, and `FormIpList.cs` to English names with adjacent Vietnamese business comments; direct event registrations synchronized, legacy callback references zero, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS account online-state batch: added documented canonical `SetAccountOnlineStatus`, migrated 28 callers in connection/admin/player/robot flows, retained `设置账号在线状态` as a one-way `wrapper tương thích`; SQL/schema and online-state behavior unchanged, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS locked-item owner batch: added documented `GetCharacterNameByItemTimeKey`, migrated 25 callers across `Players.cs`, `RWSXB.cs`, and `全服叠加数.cs`, retained `取得到人物名字` as a one-way `wrapper tương thích`; SQL/lock behavior unchanged, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS consumable usage batch: renamed the DB implementation to documented `RecordMedicineUsage`, migrated 111 GS callers, retained `药品记录` as a one-way `wrapper tương thích`; GameLog SQL/schema and feature behavior unchanged, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS treasure-shop logging batch: renamed the DB implementation to documented `RecordTreasureShopTransaction`, normalized parameters, migrated 36 external and 2 internal callers, retained `百宝记录` as a one-way `wrapper tương thích`; GameLog SQL/schema unchanged, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS item synthesis logging batch: renamed the DB implementation to documented `RecordItemSynthesis`, normalized eight parameters, migrated 35 callers, retained `合成记录` as a one-way `wrapper tương thích`; GameLog SQL/schema and synthesis behavior unchanged, paired `Debug|x86` builds passed with `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS equipment-set completion: migrated 12 additional `Players.cs` global-ID callers in remaining set-dispatch branches; region residual is zero, paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS DB audit/recovery batch: normalized four canonical logging APIs to `RecordItemEvolution`, `RecordItemDuplication`, `RecordStuckAccountEvent`, and `RecordTreasureShopTransaction`; migrated executable GS callers while preserving Chinese wrappers and SQL table/schema/payload strings. Added/retained adjacent Vietnamese business-purpose comments for canonical methods and explicit `wrapper tương thích` comments for legacy methods. Wrapper direction and Chinese-caller residual audit passed; paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- LoginServer connection/session caller batch: migrated 22 qualified `World` calls covering account state, inter-server messaging, server hand-off, login/logout, kick, disconnect, and player/server lookup to existing English canonical APIs. Chinese wrappers, command strings, serialization, and protocol payloads were preserved; wrapper/collision audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS auth/character handler canonical batch: normalized 20 English canonical handler identifiers across connection login, robot login, version/configuration, character-list create/delete/rename, hand-off, guild/trade request, rewards, and recharge ranking flows; preserved Chinese packet entry wrappers and packet bytes. Added Vietnamese business comments above renamed English declarations, audited overloads/recursion/collisions/callers, and intentionally left packet factory `SpParticipationxecords` deferred pending protocol map. Paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS Extreme Arena packet-factory batch: normalized the selected 12 English factory identifiers for registration, revive status, exit reminder, podium, ranking list and participation records; updated callers while preserving opcode 346/790/323, framing, packet lengths, write order and payload bytes. Added Vietnamese business comments above canonical factory methods, audited caller/recursion/collision residuals, and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS Extreme Arena operation batch: normalized 10 malformed English operation handlers for revive, registration, exit, top-ranking and operation dispatch; all callers were synchronized and Vietnamese business comments added above declarations. Opcode constants 323/346/790, packet lengths and writes remained unchanged; residual/collision/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- Cross-server combat dispatch documentation batch: added Vietnamese business-purpose comments to 20 canonical English attack/login packet handlers across LoginServer `ATPlayerHandler.cs` and GS `Players.cs`; Chinese delegate/packet wrappers remain compatibility entrypoints. No packet bytes, opcodes, offsets, lengths or command strings changed; both Debug|x86 builds returned exit code 0.
- GS packet parameter batch: normalized `封包数据`/`封包大小` identifiers to `packetData`/`packetLength` across the auth, guild, party, quest, craft and status packet-handler workflow. A compiler collision from pre-existing local names was corrected by removing only redundant self-assignment declarations; packet read/write operations, offsets, lengths and payloads remained unchanged. Comment/wrapper/caller/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS trade/guild parameter batch: normalized `包ID`, `人物的ID`, and `操作ID` to `packetId`, `targetPlayerId`, and `operationId` across trade, guild and crafting operation handlers/callers. Two redundant self-assignment collisions were removed with a minimal patch; Chinese wrappers, packet reads/writes, opcodes, offsets, SQL/schema and protocol strings were preserved. Residual and recursion audit passed; paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS status/skill/title/trade parameter batch: normalized English and compatibility-wrapper parameters across 20 related methods to names such as `slot`, `duration`, `amount`, `amountType`, `serverId`, `medicineId`, `lockType`, and `securityCodeOperationId`. Scope was declaration-specific; Chinese wrappers, overloads, packet operations, SQL/schema and protocol values were preserved. Final collision/residual/recursion audit passed; paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS gameplay handler naming batch: normalized 26 malformed English method identifiers across leveling rewards, rose/couple interactions, guild requests, honor ranking, experience/death recovery, crafting and robot workflows; synchronized callers and added adjacent Vietnamese business comments. Chinese wrappers and packet behavior were preserved; residual/collision/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS character/quest handler naming batch: normalized 12 malformed English identifiers for quest condition/reward, character rename/list/relog, emote transfer and range-check workflows; synchronized callers and added Vietnamese business comments. Chinese wrappers, packet data and protocol contracts were preserved; residual/collision/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS faction/expedition/NPC/pet parameter batch: normalized 21 related English-method parameters covering packet analysis, faction-war messages, expedition results, NPC combat/drop and pet/item attribute calculations. Several substring collisions were repaired against actual member/type declarations; packet writes, SQL/schema, wrappers and protocol values were preserved. Residual/collision/overload/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS World/NPC/faction naming batch: normalized 34 malformed English method identifiers across world initialization/reward/exchange, faction-war records, expedition rewards, NPC revive/removal/combat and rose notices; synchronized all workspace callers and added Vietnamese business comments. Legacy wrappers and protocol/database contracts were preserved; residual/collision/recursion audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS-LS connection/event continuation batch: normalized 21 malformed English identifiers across receive/dispatch and packet reader flow, expedition timers/team operations, wedding timeout/rewards, bleeding effects, crafting recipes and accessory recovery; synchronized callers and added adjacent Vietnamese business comments. Chinese compatibility wrappers, packet/protocol/database/Lua contracts were preserved; selected residual audit passed and paired Debug|x86 builds returned `GS_EXIT=0`, `LOGIN_EXIT=0`.
- GS residual utility/state batch: normalized 22 malformed English identifiers across ranking, faction filtering, CRC, robot/form, cryptographic, crafting, skill, range, lock, NPC, Qi Gong/pet and rose workflows; callers synchronized and both Debug|x86 builds passed.
- LoginServer session/UI state batch: normalized 20 private Chinese fields for attack threads, connection timers and administration menu state; all same-file callers were synchronized after collision audit. Public Chinese properties and UI text remained intact; paired `Debug|x86` builds passed.
- LoginServer session backing-field batch: normalized 20 private Chinese backing fields in `playerS.cs` for server hand-off, switching, offline training, profession/talisman state and attack threads. Public Chinese properties remained compatibility surfaces; paired `Debug|x86` builds returned `LS_EXIT=0`, `GS_EXIT=0`.
- LoginServer World-state alias batch: added 20 English canonical properties for shout, region/IP restrictions, socket policy and multi-login configuration while retaining Chinese fields as compatibility surfaces. Configuration keys and protocol values were unchanged; paired `Debug|x86` builds passed.
- GS Demon Palace compatibility batch: added 20 English canonical entrypoints for occupation data, gate enhancement, alliance management, siege registration, buffs and siege notices in `天魔神宫.cs`. Existing Chinese entrypoints remain compatibility routes; packet bytes, offsets, lengths, SQL and protocol strings were unchanged. Recursion/overload audit passed and paired `Debug|x86` builds passed.
- GS Players state-alias batch: added 20 English canonical properties for gold-save, quickbar, guild emblems, movement/skill state, shop/trade/warehouse state, party, ascension and rose-title state. Chinese fields remain compatibility surfaces; paired `Debug|x86` builds passed.
- GS Players combat-state alias batch: added 20 English canonical properties for security, movement distance, combat triggers, soul attributes, critical strike, equipment defense, damage reduction and title medicine state. Chinese fields remain compatibility surfaces; read-only semantics were preserved and paired `Debug|x86` builds passed.
- GS Players status/inventory entrypoint batch: added 20 English canonical methods for effect-state checks, package/inventory slot lookup and equipment charm checks. Existing Chinese methods remain compatibility routes; packet/data behavior was unchanged and paired `Debug|x86` builds passed.
- GS Players calculation/query entrypoint batch: added 20 English canonical methods for Qi Gong bonuses, equipment checks, four-deity calculations, honor/martial-merit queries, character data and player prompts. Existing Chinese methods remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players item/account batch: added 20 non-conflicting English canonical methods for account bans, duplicate/item validation, recharge records, guild/equipment/pet calculations, currency audits and martial-merit adjustment. Existing Chinese methods remain compatibility routes; one pre-existing `UpdateCoupleSystem` collision was removed; paired `Debug|x86` builds passed.
- GS World expedition/BOSS state batch: added 20 English canonical properties for expedition size/duration, auto-save and offline hunting, robot shops, occupation state and outdoor BOSS timing. Chinese fields remain compatibility surfaces; paired `Debug|x86` builds passed.
- GS World siege/world-BOSS state batch: added 20 English canonical properties for outdoor/siege/world-BOSS schedule, timing, enable flags, runtime state, map and coordinates. Chinese fields remain compatibility surfaces; packet/protocol/database contracts were preserved and paired `Debug|x86` builds passed.
- GS World reward/trade-policy state batch: added 20 English canonical properties for lucky rewards, port synchronization, gameplay protection and trade/shop level policies. Original fields remain compatibility surfaces; paired `Debug|x86` builds passed without protocol or packet changes.
- GS World gameplay-policy state batch: added 20 English canonical properties for activity, anti-cheat/attack limits, guild-war halls, administrator commands, weekend merit, PK drops and snow scenes. Chinese fields remain compatibility surfaces; paired `Debug|x86` builds passed.
- GS World merit/event configuration batch: added 20 English canonical properties for promotion merit caps, quest compensation, voice event and lucky-player scheduling/messages. Original fields remain compatibility surfaces; paired `Debug|x86` builds passed.
- GS World experience/PK configuration batch: added 20 English canonical properties for level-based experience multipliers, custom experience and timed/weekend PK maps. Original fields remain compatibility surfaces; paired `Debug|x86` builds passed.
- GS World runtime/event configuration batch: added 20 English canonical properties for auto-save, offline hunting, dummy shops, event timestamps, occupation names and global event states. Original Chinese fields remain compatibility surfaces; Vietnamese business-purpose comments were added and paired `Debug|x86` builds passed.
- GS MissionClass documentation batch: added Vietnamese business-purpose comments immediately above 20 English canonical mission/promotion methods covering character and pet promotion stages, mission packet dispatch and mission-stage updates. Chinese entrypoints remain `wrapper tương thích`; paired `Debug|x86` builds passed.
- GS NpcClass documentation batch: added Vietnamese business-purpose comments immediately above 20 English canonical NPC health, effect, target-list, range, spawn/despawn and disposal methods. Packet layout and Chinese compatibility routes remain unchanged; paired `Debug|x86` builds passed.
- GS NpcClass combat/drop batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for area targeting, NPC visibility updates, movement/attack broadcasts, death drops, rewards and combat effects. Packet contracts and Chinese compatibility routes remain unchanged; paired `Debug|x86` builds passed.
- GS NpcClass reward/status batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for death data, reward/drop processing, abnormal status, range checks and area broadcasts. Packet contracts and Chinese compatibility routes remain unchanged; paired `Debug|x86` builds passed.
- GS Players session/combat batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for position packets, auto-attack, inventory deletion, login/PK state, item prompts, logout and status cleanup. Packet contracts and Chinese compatibility routes remain unchanged; paired `Debug|x86` builds passed.
- GS Players packet/party batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for nearby broadcasts, leveling rewards, cash-shop currency, heartbeat/encryption, ID verification, packet dispatch and party marker/search/join flows. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players party/rose/warehouse batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for party search/join/dialog, rose gifts, warehouse actions, faction property/honor distribution, medicine checks and training-ground movement. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players equipment/honor/skill batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for auxiliary equipment switching, honor-hall/ranking packets, script item operations, item checks and sixth-to-tenth promotion skill books. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players skill/task batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for tenth-to-twelfth/fourth promotion skill books, counter-Qigong, quest/task packets, abandoned-item cleanup, special requirements, task rewards and quest server switching. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players quest/event batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for task hand-off, Jianghu/underground exchanges, seasonal and pet rewards, hero weapon, faction-honor exchange, daily tasks, Wuhuang coins and mentor tasks. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players quest/couple/crafting batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for quest items/data, couple prompts/requests, ceremony checks, special pills and crafting-skill deletion. Chinese wrappers remain compatibility routes; overload and paired `Debug|x86` builds passed.
- GS Players crafting/event/pet batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for crafting creation/quantity/skills, stealth, group voice, alchemy, herb gathering, titles, name style, packet modification and pet-status cleanup. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players pet/recharge batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for pet summon/naming/actions, pet HP/MP, bonuses, experience, skills, weight, combat stats, level-up notices and recharge rankings. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players guild-war batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for guild-war preparation/start, artifact/cape effects, countdown/score updates, guild uniform and badge request/query flows. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players guild/talisman batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for guild announcements/query, hair appearance, earth-talisman save/delete/use, saved positions and experience-penalty recovery. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players party/chat/store batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for party teleport/leave/leadership, prompts/cancel/invite, chat command parsing, shout/emote handling and store entry. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players robot/hand-off/trade batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for robot login/AFK/combat/shop, connection login, server-switch hand-off/confirmation/state checks and trade-window closure. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players character lifecycle batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for deletion validation, character creation/rename, rename-talisman flow, promotion weapons/outfits/equipment/alignment and seasonal-pet rewards. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players time/title/hand-off batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for server-time/scene, movement mode, pet count, timed/title medicine, battle title, hand-off configuration, guild members and honor updates. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players trade/warehouse/item batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for trade requests/cancellation, buy-sell, login-IP lookup, warehouse operations, warehouse initialization, item insertion, trade completion, medicine and health/mana updates. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS Players skill/emote/PVP batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for emotes, PVP toggle, character death/class/glow, range checks, class skills, crafting prompts, client operations and server-switch movement. Chinese wrappers remain compatibility routes; paired `Debug|x86` builds passed.
- GS ScriptClass player/item query batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for script URL configuration, world-item requirements, player experience and martial-merit reads/writes. Lua exports, Chinese registration and data contracts remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass player-stat batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for player sex/name, Qigong, money, level/job/promotion, quest-item removal, base-data and HP/MP/SP updates. Script APIs and Chinese registration remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass inventory/status batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for quest-item checks, item status, premium/membership/level updates, equipment initialization, stat synchronization and inventory-slot queries. Script APIs and Chinese registration remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass inventory/task API batch: documented 13 English inventory/task/player API methods and added 7 non-exported English aliases for promotion skill books, quest prompt, attributed item insertion and task-stage lookup. Chinese/Lua exports remain unchanged; paired `Debug|x86` builds passed.
- GS LoaiVatPham item-core batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for item gender/Qigong, byte serialization, IDs, quantity, type, position, weight, name, pet attributes and new-item creation. Chinese bridges and data contracts remain unchanged; paired `Debug|x86` builds passed.
- GS Expedition team batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for expedition team creation, management, rejoin/entry, rally, leader assignment, member removal, team panels, listing, joining, participation cancellation and mercenary hall flows. Packet contracts and Chinese/Lua surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS Expedition/faction-war system batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for expedition timers/rewards/boss cleanup/notices and faction-war packet analysis/start/score/record/PK/notice flows. Packet contracts and Chinese/Lua surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS Faction-war/timer batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for remaining faction-war notices plus timer pooling, priority changes, scheduling, slicing and delayed callbacks. Scheduler, packet contracts and Chinese/Lua surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS World communication/ranking batch: added Vietnamese business-purpose comments immediately above 20 English canonical methods for expedition rewards, ranking refresh, player lookup, system notices, shout/voice/alliance chat, faction packets and party registration. Message strings and packet contracts remain unchanged; paired `Debug|x86` builds passed.
- GS World event lifecycle/PvP batch: added Vietnamese business-purpose comments immediately above 20 English methods covering map-PK/faction notices, weekday scheduling and boss, faction-war, PvP, tournament, siege and seasonal event starters. Event identifiers, packet contracts and Chinese/Lua surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS World configuration/data batch: added Vietnamese business-purpose comments immediately above 20 English methods for global notices, server configuration, faction-battle settings, database validation, safe zones, event cleanup, equipment and class-weapon data loading. Configuration/data contracts and Chinese/Lua surfaces remain unchanged; paired `Debug|x86` builds passed.
- LoginServer connection/AT batch: added Vietnamese business-purpose comments to 20+ English connection, listener, send-completion, account-service and AT attack-dispatch methods. Socket framing, encryption, server commands, packet contracts and Chinese wrappers remain unchanged; paired `Debug|x86` builds passed.
- LoginServer World compatibility batch: audited 24 Chinese World compatibility methods, added missing `wrapper tương thích` comments for port-change bridges, and renamed one local Chinese shout variable to `shoutEntry`. Wrapper signatures, command strings and packet contracts remain unchanged; paired `Debug|x86` builds passed.
- LoginServer Player auth/hand-off batch: audited the English packet dispatcher, authentication, version/server selection, list builders and session hand-off timeout methods; renamed local `解地区` to `unbannedRegion`. Packet contracts, command strings and Chinese wrappers remain unchanged; paired `Debug|x86` builds passed.
- LoginServer player-session state batch: documented English aliases for switching packet/state, identity, offline mode, server/world, profession, gold talisman and connection state while retaining Chinese backing properties. Alias direction and compatibility surfaces were audited; paired `Debug|x86` builds passed.
- LoginServer player combat-thread batch: audited English physical/magic player/monster thread aliases and hand-off callbacks; renamed private backing fields `userid`/`username` to `userId`/`userName`. Public Chinese properties, delegate bindings and packet contracts remain unchanged; paired `Debug|x86` builds passed.
- GS connection alignment batch: renamed private connection timer/callback `自动连接`/`自动连接事件` to `autoConnectTimer`/`HandleAutomaticConnectionTimerElapsed`; public Chinese send/configuration wrappers remain intact. Socket framing and protocol contracts unchanged; paired `Debug|x86` builds passed.
- GS/LoginServer recheck-session batch: cross-checked `复查用户登陆`; both sides execute English `RecheckUserLogins` while retaining Chinese wrappers, and added the missing GS wrapper comment. Command string and session payload remain unchanged; paired `Debug|x86` builds passed.
- GS hand-off parameter batch: normalized `userid` to `userId` in `ApplyServerSwitchConfiguration` and the legacy `更新配置` bridge. Hand-off payload, commands and wrapper surface remain unchanged; paired `Debug|x86` builds passed.
- GS character hand-off batch: promoted `xecheckUserLoginState` to English `CheckUserLoginState`, retained Chinese/legacy wrappers, renamed `x/y` parameters to `characterX/characterY`, and fixed stale internal references. Packet/protocol contracts remain unchanged; paired `Debug|x86` builds passed after compiler correction.
- LoginServer SockClient helper batch: documented connection membership/address-validation helpers and normalized private parameter `ipaddress` to `ipAddress`. CC99 framing, dispatch, encryption and wrappers remain unchanged; paired `Debug|x86` builds passed.
- LoginServer SockClient online-count batch: renamed private backing field `_最大在线` to `_maxOnlinePlayers`, preserving Chinese property and English alias. Connection/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS movement-limit batch: renamed private counter `yxsl` to `movementExceedCount` across increment/reset points. Movement limit, packet/protocol and public compatibility surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS mission-state batch: renamed private field `Mission` to `missionState` across construction, disposal and task dispatch while retaining legacy method `任务`. Packet/protocol and compatibility surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS login-state batch: renamed private flags `人物是否登陆`/`连接成功` to `characterLoggedIn`/`connectionEstablished` across login, hand-off, relog and disconnect paths. Public wrappers and packet contracts remain unchanged; paired `Debug|x86` builds passed.
- GS event-preparation batch: renamed private deadline `预备时间` to `eventPreparationDeadline` across event initialization and expiry checks. Event timing and public/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS personal-shop batch: renamed private shop flag `元宝个人商店是否开通` to `personalShopEnabled` across shop checks and reset logic. Shop behavior and compatibility/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS pet-naming batch: renamed private fields `名包宠物类型`/`名包宠物id` to `petNamingItemType`/`petNamingItemId` across pet-name item selection and persistence. SQL text and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS summon-pet packet batch: renamed private fields `召宠packetData`/`召宠packetLength` to `summonPetPacketData`/`summonPetPacketLength` across receive/dispatch. Packet content and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS crafting/trade/warehouse timing batch: renamed four private timestamps to English names across anti-spam and delay checks. Timing thresholds and packet/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS login/switch timing batch: renamed private timestamps `登陆时间`/`换线登陆时间` to `loginTime`/`serverSwitchLoginTime` across all internal checks and writes. Thresholds and compatibility surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS meditation timing batch: renamed private cooldown timestamp `打坐恢复time` to `meditationRecoveryTime` across initialization, validation and reset. Recovery behavior and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS couple/letter timing batch: renamed private timestamps `情侣移动time`/`传书时间` to `coupleMovementTime`/`letterSendTime` across cooldown and throttling logic. Thresholds and external data members remain unchanged; paired `Debug|x86` builds passed.
- GS movement timestamp batch: renamed private `移动时间` to `movementTimestamp` across movement interval, diagnostics and reset points. Movement formulas and packet/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS previous-coordinate batch: renamed private `上次坐标X`/`上次坐标Y` to `previousCoordinateX`/`previousCoordinateY` across movement checks, diagnostics, resets and packet serialization. Coordinate behavior and packet contracts remain unchanged; paired `Debug|x86` builds passed.
- GS character-lifecycle documentation batch: added Vietnamese business-purpose comments above 20 English character, job-change, quest-item and character-list methods. Signatures, wrappers and packet/protocol contracts remain unchanged; paired `Debug|x86` builds passed.
- GS time/pet/title/config documentation batch: added Vietnamese business-purpose comments above 20 English methods covering server time, pet count, timed title effects, expiry cleanup, hand-off configuration, guild loading and honor updates. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS hand-off/movement/trade documentation batch: added Vietnamese business-purpose comments above 20 English methods covering server-switch config, character login/movement, honor/guild, teleport and trade lifecycle. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS trade/shop/warehouse documentation batch: added Vietnamese business-purpose comments above 20 English methods covering trade lifecycle, buy/sell, warehouse transactions, initialization and inventory operations. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS inventory/medicine/skill documentation batch: added Vietnamese business-purpose comments above 20 English methods covering buy/sell, warehouse, item add/remove, medicine, cycling, HP/MP and skill learning. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS skill/emote/PvP/hand-off documentation batch: added Vietnamese business-purpose comments above 20 English methods covering skills, emotes, PvP, death/class changes, range checks, crafting prompts, client operations and server switching. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS PvP/automation/client-operation documentation batch: added Vietnamese business-purpose comments above 20 English methods covering PvP, death/class, range, crafting prompts, client operations, server switching, automatic job/skill and item creation. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass item/player-stat documentation batch: added Vietnamese business-purpose comments above 20 English methods for script paths, world-item properties, experience and martial-merit APIs. Lua exports, reflection, packet/protocol and SQL/schema remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass identity/progression documentation batch: added Vietnamese business-purpose comments above 20 English methods for player identity, Qigong, money, level/job/faction, quest items, base stats and HP/MP/SP. Lua/reflection and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass inventory/status documentation batch: added Vietnamese business-purpose comments above 20 English methods for HP/MP/SP, quest items, item status, premium/membership/level, inventory lookup, equipment and player-state synchronization. Lua/reflection and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass quest/inventory utility documentation batch: added Vietnamese business-purpose comments above 20 English methods for inventory slots, quest state/items, world-item lookup, player messaging, skills, announcements and promotion skill books. Contracts remain unchanged; paired `Debug|x86` builds passed.
- LoginServer World session/broadcast documentation batch: added Vietnamese business-purpose comments above 20 English methods for banned accounts, connections, login queues, broadcasts, server switching, disposed sessions and logout. Contracts remain unchanged; paired `Debug|x86` builds passed.
- LoginServer World query/disconnect batch: added Vietnamese business-purpose comments above 12 English lookup, kick, online-count, server-disconnect, restricted-user, recheck and offline-flag methods. Contracts remain unchanged; paired `Debug|x86` builds passed.
- GS ScriptClass final utility batch: documented 5 remaining English aliases for promotion books, quest prompt data, attributed items and task stages. Chinese Lua/API targets and contracts remain unchanged; paired `Debug|x86` builds passed.
- GS World configuration comment batch: standardized Vietnamese `Nghiệp vụ` comments above 20 English configuration loaders for server, combat, item, shop, NPC, map and reward data. Method bodies and compatibility/protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- LoginServer network-state comment batch: standardized Vietnamese `Nghiệp vụ` comments above 20 methods in `NetState`, `Player` and `SockClient` covering packet/frame handling, world registration, socket lifecycle and GS hand-off. Compatibility wrappers and protocol contracts remain unchanged; paired `Debug|x86` builds passed.
- GS wedding/LoginServer AT batch: standardized Vietnamese `Nghiệp vụ` comments above 20 English methods covering wedding lifecycle timers/rewards and AT physical/magic attack handlers. Packet payload/opcodes, wrappers and protocol contracts remain unchanged; paired `Debug|x86` builds passed.
- LoginServer AT/GS battle-event batch: standardized Vietnamese `Nghiệp vụ` comments above 20 English methods for AT attack/frame dispatch, Blood War rounds and Ice Palace timers. Packet contracts, wrappers and SQL/schema remain unchanged; paired `Debug|x86` builds passed.
- Protocol-safe identifier audit: reviewed remaining Chinese identifiers in LoginServer `SockClient`; retained all LS-GS command strings and payload text unchanged, and isolated only non-protocol internal identifiers for future renames. Paired `Debug|x86` builds remain passed.
- LoginServer TcpServer transport batch: standardized Vietnamese `Nghiệp vụ` comments across 20 lifecycle, send, packet, file and disconnect/address API overloads. Native calls, signatures and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- LoginServer TcpServer native callback batch: standardized Vietnamese `Nghiệp vụ` comments across 20 additional state/query, callback, serialization and listener declarations. Native calls, wrappers and protocol surfaces remain unchanged; paired `Debug|x86` builds passed.
- GS ConfigClass state batch: renamed 11 private Chinese backing fields to English while preserving all public Chinese properties as compatibility/API surfaces. Old-field audit passed and paired `Debug|x86` builds passed.
- GS HcItimesClass state batch: renamed 13 private Chinese item/enhancement backing fields to English while preserving public Chinese properties and serialization behavior. One typo was caught and fixed by build; old-field audit passed and paired builds passed.
- GS item/drop/trade model batch: renamed 21 private Chinese backing fields across item, drop, trade, medicine and abnormal-status models while preserving public properties and data contracts. Old-field audit passed; paired `Debug|x86` builds passed.
- GS letter/sell/ground-item batch: renamed 14 private Chinese backing fields across personal-letter, item-sale and ground-item models while preserving public properties and contracts. Final old-field audit passed; paired `Debug|x86` builds passed.
- GS medicine/skill/drop batch: renamed 8 private backing fields across medicine, skill, item-sale and drop models while preserving public Chinese properties. Remaining Drop references were corrected by the build gate; old-field audit and paired builds passed.
- GS LoaiVatPham core state batch: renamed 8 private backing fields for binding, slot, bytes, attributes and defense while preserving public Chinese properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS LoaiVatPham combat-attribute batch: renamed 10 private Chinese backing fields for combat, hidden stats, weight and accuracy/evasion while preserving public properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS LoaiVatPham enhancement batch: renamed 10 private Chinese backing fields for Qigong, attack offsets, enhancement lock/bonus and attribute stage while preserving public properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS LoaiVatPham item-attribute batch: renamed 10 private Chinese backing fields for stage, combat attributes, recovery, accuracy/evasion and monster damage while preserving public properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS LoaiVatPham percentage/rage batch: renamed 10 private Chinese backing fields for percentage modifiers, accuracy/evasion, rage and Qigong bonuses while preserving public properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS LoaiVatPham damage/bonus batch: renamed 10 private Chinese backing fields for damage, poison, enhancement, skill defense, money, experience and Qigong bonuses while preserving public properties. Old-field audit passed; paired `Debug|x86` builds passed.
- GS combat/drop/trade model batch: renamed 12 private Chinese backing fields across PVP, attack broadcast, trade item and monster level models. Intentional public monster-level properties remain unchanged; paired `Debug|x86` builds passed.
- GS attack-confirmation batch: renamed 6 private Chinese backing fields for character/skill attack state while preserving public properties and the compatibility initialization wrapper. Old-field audit passed; paired `Debug|x86` builds passed.
- GS quest/status/NPC batch: renamed 11 private Chinese backing fields for status quantities, quest identity, open-item settings and NPC death/combat bonuses. Public properties and compatibility APIs remain unchanged; paired `Debug|x86` builds passed.
- GS NpcClass death-bonus batch: renamed 2 remaining private Chinese backing fields for martial-merit and money bonuses while preserving public properties and NPC behavior. Old-field audit passed; paired `Debug|x86` builds passed.
- GS challenge-map batch: renamed the private Chinese map-name backing field while preserving the public property and map/item data contract. Old-field audit passed; paired `Debug|x86` builds passed.
- GS server-list/quest-data batch: renamed 9 private Chinese backing fields for server endpoint identity and quest requirements while preserving public properties and contracts. Old-field audit passed; paired `Debug|x86` builds passed.
- GS shop/exchange batch: renamed 13 private Chinese backing fields for shop currencies and exchange reward/requirement state while preserving public properties and command values. Old-field audit passed; paired `Debug|x86` builds passed.
- GS coordinate/safe-zone/martial-honor batch: renamed 16 private Chinese backing fields across map coordinates, safe zones and martial-honor bonuses. One getter assignment was corrected by the build gate; paired `Debug|x86` builds passed.
- GS exchange-code batch: renamed 9 private Chinese backing fields for exchange-code identity, reward, usage and region state while preserving public properties and data contracts. Old-field audit passed; paired `Debug|x86` builds passed.
- GS personal-shop batch: renamed 4 private Chinese backing fields for shop lifecycle and item collection while preserving public properties and behavior. Old-field audit passed; paired `Debug|x86` builds passed.
- GS Qigong attribute batch I: renamed 10 private Chinese backing fields for blade/Han/Tan/sword/spear and monster-reflect attributes while preserving public properties and combat mapping. Old-field audit passed; paired `Debug|x86` builds passed.
- GS Qigong attribute batch II: renamed 10 private Chinese backing fields for armor break, critical strike, core stability, shadow strike, flowing light and sword Qigong attributes while preserving public properties and combat mapping. Old-field audit passed; paired `Debug|x86` builds passed.
- GS Qigong attribute batch III: renamed 10 private Chinese backing fields for sword, spear, fist, meteor, spirit armor and bow Qigong attributes while preserving public properties and combat mapping. Exact old-field and substring-collision audits passed; paired `Debug|x86` builds passed.
- GS Qigong attribute batch IV: renamed 7 private Chinese backing fields for bow and doctor Qigong attributes while preserving public properties and combat mapping. Exact old-field audit passed; paired `Debug|x86` builds passed.
- LoginServer combat handler batch: added adjacent Vietnamese business comments to 10 English physical/magic combat packet handlers; retained 10 Chinese compatibility wrappers and existing delegates/packet contracts. Wrapper recursion/collision/caller audit passed; paired `Debug|x86` builds passed.
- LoginServer AT connection batch: added adjacent Vietnamese business-purpose comments to 20 AT connection, authentication listener, socket lifecycle and packet lookup methods; signatures and protocol behavior unchanged. Caller/overload/collision/recursion audit passed; paired `Debug|x86` builds passed.
- LoginServer account database API batch: added adjacent Vietnamese business-purpose comments to 10 English account/IP/status/region APIs; Chinese wrappers and SQL/schema remained unchanged. Wrapper/caller/overload/collision/recursion audit passed; paired `Debug|x86` builds passed.
- LoginServer World session batch: added adjacent Vietnamese business-purpose comments to 20 English client-operation, session, messaging, server-switch, login/logout, lookup and kick APIs; Chinese wrappers and contracts unchanged. Full audit passed; paired `Debug|x86` builds passed.
- LoginServer Player comment normalization: normalized comments for 6 English authentication and server-list packet APIs, removing duplicates while preserving wrappers and packet contracts. Audit passed; paired `Debug|x86` builds passed.
- GS World packet caller migration: moved 2 internal callers to the English `SendMultiPacket` API; payload/opcode/length and compatibility surface unchanged. Caller/collision/recursion audit passed; paired `Debug|x86` builds passed.
- LoginServer/GS network documentation batch: added Vietnamese business-purpose comments to 20 English receive/send/framing/lifecycle methods in `WGSockClient` and `NetState`; Chinese wrappers and packet contracts unchanged. Full audit passed; paired `Debug|x86` builds passed.
- GS Players packet caller migration I: migrated 2 gameplay callers to English `SendMultiPacket` with identical buffers and lengths; compatibility wrapper and packet contract unchanged. Audit passed; paired `Debug|x86` builds passed.
- GS Players packet caller migration II: migrated 10 additional gameplay callers to English `SendMultiPacket`; identical buffers/lengths and compatibility wrapper preserved. Audit passed; paired `Debug|x86` builds passed.
- GS Players packet caller migration III: migrated 10 additional gameplay callers to English `SendMultiPacket`; exact overload and remaining-caller audit passed. Paired `Debug|x86` builds passed.
- GS Players packet caller migration IV: migrated 10 additional gameplay/trade callers to English `SendMultiPacket` with identical buffers and lengths; remaining legacy calls isolated. Paired `Debug|x86` builds passed.
- GS Players packet caller migration V: migrated the final 12 `Players` gameplay/trade callers; exact audit reports zero Chinese `Send多包` callers in `Players.cs`, with 44 English callers. Paired `Debug|x86` builds passed.
- GS PlayersBes packet caller migration I: migrated 13 gameplay/target-player callers to English `SendMultiPacket`; exact file audit reports zero Chinese callers and 13 English callers. Paired `Debug|x86` builds passed.
- GS remaining multi-packet callers: migrated 4 final runtime callers in `Form1` and abnormal-status handlers; workspace audit now shows no runtime Chinese `Send多包` callers outside the compatibility definition/comment. Paired `Debug|x86` builds passed.
- GS single-packet caller migration: migrated 2 callers to English `SendSinglePacket`/`SendSinglePacketFramed`; framing and packet contracts unchanged, with only compatibility definitions/comments remaining. Paired `Debug|x86` builds passed.
- GS inter-server text caller migration: migrated 5 connection/event callers from `发送` to English `SendText`; command strings unchanged and no runtime `World.conn.发送` callers remain. Paired `Debug|x86` builds passed.
- GS Connect documentation batch: added adjacent Vietnamese business-purpose comments to 20 English socket, hand-off, login, broadcast and kick APIs; wrappers and protocol contracts unchanged. Full audit passed; paired `Debug|x86` builds passed.
- GS PlayersBes status/inventory documentation: added immediate Vietnamese business-purpose comments to 20 English status, inventory and equipment APIs; wrappers and contracts unchanged. Full audit passed; paired `Debug|x86` builds passed.
- GS packet writer/reader documentation: added immediate Vietnamese business-purpose comments to 20 English serialization and parsing methods in `发包类` and `PacketReader`; byte layout and protocol behavior unchanged. Audit passed; paired `Debug|x86` builds passed.
- GS ExtremeArena packet factory batch: added immediate Vietnamese business-purpose comments to 20 English registration/countdown/match/ranking packet methods; packet bytes and opcodes unchanged. Full audit passed; paired `Debug|x86` builds passed.
- GS ExtremeArena/WebShop documentation batch: added immediate Vietnamese business-purpose comments to 20 English arena, WebShop and packet-writer APIs; packet contracts unchanged. Full audit passed; paired `Debug|x86` builds passed.
- GS PacketReader API foundation: introduced 3 English read methods with Vietnamese business comments and retained 3 legacy `wrapper tương thích` methods; byte order and packet bounds unchanged. Paired `Debug|x86` builds passed.
- GS Players PacketReader caller migration I: moved 15 packet-reading callers to `ReadInt16`/`ReadInt8`/`ReadFixedString`; 20 legacy calls remain for follow-up, with wrappers and packet layout unchanged. Paired `Debug|x86` builds passed.
- GS/LS protocol map and Players PacketReader caller migration II: documented the bidirectional CC99 framing and unchanged LoginServer command strings; migrated the remaining 20 GS packet-reader callers to `ReadInt8`/`ReadInt16`. LoginServer `World` protocol callers audited as English implementation paths with Chinese compatibility wrappers retained. No legacy `xead*` caller remains in `Players.cs`; paired `Debug|x86` builds passed.
- LoginServer Player state access: migrated 9 internal accesses from Chinese/opaque backing names to `UserIdentifier`, `LoginProcessState` and `OnlinePlayerCount`; legacy fields remain as compatibility surface, with packet/SQL/inter-server contracts unchanged. Paired `Debug|x86` builds passed.
- LoginServer attack and hand-off API documentation: added Vietnamese business comments to 10 English AT attack handlers and 4 English session/server-switch handlers; delegates/timers already use English paths, Chinese callback wrappers and all packet/session contracts unchanged. Paired `Debug|x86` builds passed.
- LoginServer World configuration state access: migrated 4 remaining logic references to English configuration properties while retaining Chinese backing fields and INI keys. Protocol, packet, SQL/schema and Lua/reflection contracts unchanged; paired `Debug|x86` builds passed.
- GS automatic combat/movement timer state access: added commented English properties `AutoAttackTimer`, `AutoCoordinateTimer` and `AutoRecoveryTimer`; migrated initialization, disposal and movement timer accesses while retaining Chinese fields/events and all runtime contracts. Paired `Debug|x86` builds passed.
- GS automatic timer self-state correction: retained original Chinese timer members for `NpcClass` targets after type audit and kept only valid `Players` self-owned coordinate-timer accesses on `AutoCoordinateTimer`; paired builds pass.
- GS automatic attack timer core callers: migrated `Players` self-owned start/stop core accesses to `AutoAttackTimer` and the coordinate-stop access to `AutoCoordinateTimer`; owner-type audit passed and paired `Debug|x86` builds passed.
- GS automatic attack timer lifecycle callers: migrated 12 additional `Players` self-owned attack-timer accesses in logout/disconnect/combat lifecycle paths to `AutoAttackTimer`; `NpcClass` targets and event names unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration I: renamed the `PlayersBes` implementation to `BroadcastPlayerData` and migrated 20 direct `Players` callers; retained `更新广播人物数据` as a one-way compatibility wrapper, with opcode 25600 and payload unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration II: migrated 20 additional callers in `GMGJ.cs` and `LoaiTrangThaiThem.cs` to `BroadcastPlayerData`; remaining legacy callers are isolated and wrapper/protocol contracts unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration III: migrated 20 additional callers across `LoaiTrangThaiThem.cs`, `RWSXB.cs` and `Players.cs` to `BroadcastPlayerData`; wrapper, opcode 25600 and payload layout unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration IV: migrated 20 additional callers across `LoaiTrangThaiThem.cs`, `RWSXB.cs`, `PlayersBes.cs` and `Players.cs`; remaining legacy callers are isolated, with wrapper and packet contract unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration V: migrated 20 additional callers in `Players.cs`, `Wedding.cs` and `讨伐战系统.cs` to `BroadcastPlayerData`; 47 legacy occurrences remain including the compatibility wrapper, with packet contract unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration VI: migrated 20 additional self-state callers in `Players.cs` to `BroadcastPlayerData`; 26 legacy occurrences remain including the compatibility wrapper, with opcode/payload unchanged. Paired `Debug|x86` builds passed.
- GS broadcast player-state API caller migration VII: migrated 26 additional callers in `Players.cs` and `Wedding.cs` to `BroadcastPlayerData`; the Chinese API is now wrapper-only, with opcode 25600 and payload/layout unchanged. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS skill-model private field migration I: renamed 9 private `LoaiVoCong` backing fields to English and updated all accessors; public data property names and external contracts unchanged. Old-field audit and paired builds passed with zero errors.
- GS inventory empty-slot caller migration I: migrated 25 direct item-grant callers to `FindBagEmptySlot`; retained the Chinese method as wrapper-only and removed English-helper calls back through the wrapper. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS inventory empty-count caller migration I: migrated 28 direct item-grant callers to `GetBagEmptySlotCount`; retained the Chinese method as wrapper-only and removed the English helper's reverse wrapper call. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS character-save caller migration I: renamed the implementation to `SaveCharacterDataStoredProcedure` and migrated 22 callers across logout, periodic save, trade and item creation; the Chinese API remains wrapper-only. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS equipment-bag initialization caller migration I: renamed the implementation to `InitializeEquipmentBag` and migrated 50 callers across login, item, trade and inventory refresh; retained the Chinese API as wrapper-only, preserving opcode 28928 and packet layout. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS pet-and-secondary-bag initialization caller migration I: renamed three implementations to `InitializeBagInventory`, `InitializeGoodsBag` and `UpdatePetEquipmentBag`, migrating 20 callers; wrappers and packet opcodes/layouts remain unchanged. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS inventory-validation caller migration I: renamed three implementations to `ValidateAndRemoveDuplicatedItem`, `ValidateInventoryItem` and `ValidateItemExpiration`, migrating 22 callers across equipment, pet, bag and warehouse flows; Chinese APIs remain wrapper-only. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS qi-gong and martial-honor caller migration I: renamed implementations to `InitializeQiGong` and `UpdateMartialHonorEffects`, migrating 35 and 24 callers; retained Chinese APIs as wrapper-only and preserved packet/stat behavior. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS equipment-effect caller migration I: renamed the implementation to `RecalculateEquipmentEffects` and migrated 100 callers; retained `更新装备效果` as wrapper-only, preserving opcode 30208, equipment calculations and broadcast layout. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS player-data update caller migration I: migrated 56 callers to the existing `UpdatePlayerData` implementation; retained `更新人物数据` and packet builder `得到更新人物数据` unchanged, including payload behavior. Collision audit and paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS character-and-warehouse persistence migration I: renamed 9 implementations and migrated 14 direct callers across mentor/student, pet/warehouse, membership, online status and guild flows; retained Chinese APIs as wrappers. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- GS item-check batch: renamed 2 private Chinese backing fields for item identity/type while preserving public properties and data contract. Old-field audit passed; paired `Debug|x86` builds passed.
- GS coordinate/status/player batch: renamed 8 private Chinese backing fields across villa coordinates, item recycle and player martial-honor/drop-rate state. One missing declaration was corrected by the build gate; old-field audit and paired builds passed.
- GS health-mana-sp implementation bridge migration I: moved the `Players` implementation body into `UpdateHealthManaSpCore`, made `UpdateHealthManaSp` call the core, and retained `更新HP_MP_SP` as a one-way `wrapper tương thích`; overload, recursion and protocol-layout audits passed; paired builds returned zero errors.
- GS health-mana-sp caller migration I: migrated 187 direct `Players` callers to `UpdateHealthManaSp`; zero call-only legacy callers remain in `Players.cs`, while the compatibility wrapper and parameterized `ScriptClass` overload remain intact. Paired GS/LoginServer `Debug|x86` builds passed with zero errors.
- LoginServer World state usage continuation I: migrated the two remaining runtime server-shout queue accesses to `LionRoarQueue`; an audit caught and reverted string-literal collisions, leaving configuration/protocol text unchanged. Paired builds passed with zero errors.
- LoginServer session-state property usage continuation I: migrated six `userlist.cs` accesses from `在线时间` to `OnlineTime`; retained the Chinese compatibility property and preserved time formatting and contracts. Paired builds passed with zero errors.
- LoginServer server-shout and capacity state usage migration I: migrated 10 qualified accesses to English queue/id/capacity properties across `SockClient`, `Form1` and `Player`; preserved `狮子吼` command/type and packet behavior after collision audit. Paired builds passed with zero errors.
- GS character-mission notification migration I: renamed `更新人物任务()` implementation to `SendCharacterMissionData` and migrated 14 callers; retained a one-way compatibility wrapper and opcode 34048/payload unchanged. Paired builds passed with zero errors.
- LoginServer server-capacity assignment migration I: migrated two GS configuration assignments from `最大在线` to `MaxOnlinePlayers`; retained the compatibility property and `更新服务器配置` wire command. Paired builds passed with zero errors.
- GS title-item expiration implementation migration I: moved the Chinese implementation behind `ExpireTitleItemsCore`; `ExpireTitleItems` is now the direct English entrypoint and `称号物品结束` is wrapper-only. Paired builds passed with zero errors.
- GS English packet-handler direct dispatch migration I: changed 9 quest, crafting and pet English handlers to call English targets directly while retaining Chinese dispatcher wrappers. Paired builds passed with zero errors.
- GS pet prompt implementation migration I: moved summon and naming prompt bodies to `SendSummonPromptCore` and `SendPetNamingPromptCore`; Chinese methods remain compatibility wrappers and opcode 22288/packet bytes are unchanged. Paired builds passed with zero errors.
- GS qi-gong implementation bridge migration I: moved counter-storage and new-qi-gong bodies to `StoreCounterQigongCore` and `LearnNewQigongCore`; retained Chinese wrappers and preserved skill state/contracts. Paired builds passed with zero errors.
- GS task dispatcher English caller migration I: changed 18 `HandleTaskSystem` branches to English handlers while retaining Chinese task wrappers; task IDs, packet parsing and protocol behavior remain unchanged. Paired builds passed with zero errors.
- GS mission dispatcher English caller migration I: changed 20 `MissionClass.HandleMissionPacket` branches to English promotion/pet/orb handlers; retained Chinese wrappers and preserved IDs, packet parsing and payload behavior. Paired builds passed with zero errors.
- GS mission-hint caller migration I: migrated 147 `MissionClass` callers from `任务提示` to `BuildMissionHint`; retained the Chinese wrapper and preserved prompt packet behavior. Paired builds passed with zero errors.
- GS pet equipment and profession migration I: introduced `UpdateSummonedPetEquipmentDisplay` and `ChangePetProfession`, migrating 27 callers; retained Chinese wrappers and preserved opcodes 40960/32256 and payloads. Paired builds passed with zero errors.
- GS mission packet dispatch cleanup I: migrated four remaining callers to `ModifyPacket` and `HandleMissionPacket`; retained Chinese packet wrappers and preserved parsing/protocol behavior. Paired builds passed with zero errors.
- GS skill-training caller migration I: migrated 20 qualified callers to `LearnSkillFromBook` and `CheckSkillTrainingRequirements`; retained Chinese wrappers, preserved skill state and protocol contracts, and paired builds pass with zero errors.
- GS skill-training caller migration II: migrated 10 additional qualified call pairs (30 English call pairs total); retained Chinese wrappers and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration III: migrated 10 additional qualified call pairs (40 English call pairs total); retained Chinese wrappers and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration IV: migrated 10 additional qualified call pairs (50 English call pairs total); retained Chinese wrappers, preserved script-facing compatibility and paired builds pass with zero errors.
- GS skill-training caller migration V: migrated 10 additional qualified call pairs (60 English call pairs total); legacy qualified inventory is 241 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration VI: migrated 20 additional qualified call-sites (80 English call-sites total); legacy qualified inventory is 221 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration VII: migrated 20 additional qualified call-sites (100 English call-sites total); legacy qualified inventory is 199 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration VIII: migrated 21 additional qualified call-sites (121 English call-sites total); legacy qualified inventory is 178 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration IX: migrated 24 additional qualified call-sites (145 English call-sites total); legacy qualified inventory is 154 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration X: migrated 20 additional qualified call-sites (165 English call-sites total); legacy qualified inventory is 134 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XI: migrated 20 additional qualified call-sites (185 English call-sites total); legacy qualified inventory is 114 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XII: migrated 43 additional qualified call-sites (228 English call-sites total); legacy qualified inventory is 91 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XIII: migrated 42 additional qualified call-sites (270 English call-sites total); legacy qualified inventory is 72 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XIV: migrated 38 additional qualified call-sites (308 English call-sites total); legacy qualified inventory is 53 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XV: migrated 20 additional qualified call-sites (328 English call-sites total); legacy qualified inventory is 33 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XVI: migrated 42 additional qualified call-sites (370 English call-sites total); legacy qualified inventory is 12 and paired GS/LoginServer builds pass with zero errors.
- GS skill-training caller migration XVII: migrated the final 12 non-script qualified call-sites (382 English call-sites in `Players.cs`); only the protected `ScriptClass` call remains and paired builds pass with zero errors.
- GS packet mutation caller migration I: migrated 20 internal `Players.cs` calls to `ModifyPacket`; retained `封包修改` as `wrapper tương thích`, preserved packet bytes/lengths and paired builds pass with zero errors.
- GS packet mutation caller migration II: migrated 20 additional internal calls to `ModifyPacket`; legacy inventory is 4 and paired GS/LoginServer builds pass with zero errors.
- GS packet mutation caller cleanup II: migrated the final 3 internal packet calls; only the Chinese wrapper remains and paired builds pass with zero errors.
- LoginServer connection lifecycle comment synchronization I: added Vietnamese business-purpose comments to 5 English port/session/disconnect methods and explicit `wrapper tương thích` comments to their Chinese wrappers; no socket payload, command string, SQL/schema or Lua/reflection change.
- GitHub authentication hardening I: identified multiple Windows GitHub credentials as the cause of repeated `Select an account`; standardized account `vipthisaocpqn`, required a canonical token-free `origin`, and added a non-interactive remote verification gate.
- GS guild-alliance caller migration I: migrated 10 traced `天魔神宫.cs` callers to `GetGuildAllianceLeader`, `GetGuildAllianceList`, `UpdateGuildAllianceLeader`, `GetGuildsAppliedForSiege`, and `UpdateGuildAllianceSiegeDeclaration`; Chinese wrappers and SQL/protocol contracts remain unchanged.
- GS faction-war caller migration I: migrated 12 `EventClass.cs`, `Players.cs`, and `势力战系统.cs` callers to English faction-war APIs; combined with the preceding related batch, 22 callers were migrated while preserving wrappers, packet layout/opcodes and protocol contracts.
- GS faction-war caller migration II: migrated 6 remaining `Players.cs` faction-war packet/close callers to `AnalyzeFactionWarBattlePacket`, `SendFactionWarSystemPacket`, and `SendFactionWarCloseMessage`; wrappers and packet contracts remain unchanged.
- GS gold-operation caller migration I: canonicalized `PlayersBes.AuditGoldData(...)`, retained `检察元宝数据(...)` as a one-way `wrapper tương thích`, and migrated 20 gameplay callers while protecting `ScriptClass` and database/stored-procedure contracts.
- GS gold-operation caller migration II: migrated 20 additional gameplay callers to `AuditGoldData`; `Players.cs` legacy caller inventory is now 31, with paired builds passing and script/database/protocol surfaces preserved.
- GS gold-operation caller migration III: migrated 20 additional gameplay/GM callers to `AuditGoldData`; protected `ScriptClass` and Chinese wrapper remain, and total legacy inventory is now 49 including protected occurrences.
- GS gold-operation caller migration IV: migrated the final 18 runtime callers across betting, recharge, guild war, Lucky, guessing, and equipment workflows; only the Chinese wrapper, protected ScriptClass call, and documentation references remain, with paired builds passing.
- GS diamond-operation caller migration I: canonicalized `AuditDiamondData`, retained `检察钻石数据` as a one-way `wrapper tương thích`, migrated 20 callers across gameplay and PvP, and checkpointed the previously uncommitted PvP caller changes; paired builds passed.
- GS diamond-operation caller migration II: migrated the final 15 runtime diamond callers in `Players.cs`, `SendItem.cs`, and `RWSXB.cs`; only the Chinese compatibility wrapper remains and paired builds passed.
- GS martial-merit caller migration I: canonicalized `AdjustMartialMerit` with Vietnamese business comment and migrated 20 gameplay/GM callers; retained `武勋加减` as a one-way `wrapper tương thích`, preserving merit logging, packets and script/database contracts.
- GS martial-merit caller migration II: migrated 20 additional activity, AFK, boss, PvP, item and merit-pill callers to `AdjustMartialMerit`; paired builds passed and legacy inventory is 25 including protected references.
- GS martial-merit caller migration III: migrated 20 additional runtime callers across merit pills, activity rewards, guild war, item exchange and likes; legacy inventory is now 5 including wrapper/protected references, with paired builds passing.
- GS account-ban caller migration I: canonicalized `BanAccount` with Vietnamese business comment, retained `封号` as a one-way `wrapper tương thích`, and migrated 20 runtime validation callers; SQL lock/disconnect behavior unchanged and paired builds passed.
- GS account-ban caller migration II: canonicalized `BanAccountByCommand`, retained `口令封号` as a one-way `wrapper tương thích`, and migrated the final 4 runtime validation callers; preserved the unrelated `UserList.封号` overload and paired builds passed.
- GS activity-countdown caller migration I: canonicalized `SendOtherActivityCountdown` with Vietnamese business comment and migrated all 26 event/dungeon/boss/PvP callers; Chinese wrapper remains sole legacy occurrence and packet offset/layout are unchanged.
\n+- GS money/pickup prompt caller migration I: canonicalized SendMoneyPrompt and SendPickupItemPrompt, migrated 30 runtime callers, retained Chinese wrappers, protected 扔捡物品提示, and passed paired Debug|x86 builds.
\n+- GS qi-gong lookup caller migration I: canonicalized `GetQiGongId`, migrated 25 gameplay callers, retained the Chinese wrapper, protected the private World overload, and passed paired Debug|x86 builds.
\n+- GS PVP equipment and martial-pill limit caller migration I: canonicalized `IsPvpEquipment` and `CalculateDailyMartialPillLimit`, migrated 24 runtime callers, retained Chinese wrappers, audited collisions and passed paired Debug|x86 builds.
\n+- GS effect-status caller migration I: canonicalized `HasViperOutStatus`, `HasBlazingSunStatus`, and `HasChordStatus`, migrated 20 combat callers, retained Chinese wrappers, and passed paired Debug|x86 builds.
\n+- GS effect-status caller migration II: migrated 26 additional combat callers to the English status APIs, retained Chinese wrappers for remaining legacy branches, and passed paired Debug|x86 builds.
\n+- GS effect-status caller migration III: canonicalized three additional status APIs, migrated 17 callers, completed the prior legacy status callers, retained one-way Chinese wrappers, and passed paired Debug|x86 builds.
\n+- GS effect-status caller migration IV: canonicalized three additional status APIs, migrated 11 combat callers, retained one-way Chinese wrappers, and passed paired Debug|x86 builds.
\n+- GS qi-gong bonus caller migration I: canonicalized four bonus APIs, migrated 20 calculation/combat callers, fixed two renamed parameter references found by compiler, retained Chinese wrappers, and passed paired Debug|x86 builds.
\n+- GS qi-gong bonus caller migration II: migrated 20 additional combat callers to `GetQiGongBonus`, retained the Chinese wrapper, preserved formulas and passed paired Debug|x86 builds.
\n+- GS qi-gong bonus caller migration III: migrated 20 additional combat callers to `GetQiGongBonus`, retained the Chinese wrapper, preserved formulas and passed paired Debug|x86 builds.
\n+- GS qi-gong bonus caller migration IV: migrated the final 12 traced runtime bonus callers, verified packet formula parity after correcting an intermediate operand omission, retained wrappers, and passed paired Debug|x86 builds.
\n+- GS/LoginServer connection command caller migration II: audited 20 cross-server login/hand-off/kick/broadcast methods, routed the GS packet dispatcher to `ApplyCharacterConfigurationCore`, normalized kick locals, and preserved all legacy command wrappers; paired builds pending verification.
\n+- LoginServer hand-off state caller migration I: routed three timeout/hand-off state methods through English aliases, preserved Chinese properties/wrappers and protocol contracts; paired builds pending verification.
\n+- LoginServer server-list wrapper parameter migration I: normalized four wrapper parameters to English `serverId`/`worldId`, preserved wrapper names and server-list/command contracts; paired builds passed.
\n+- LoginServer connection-state identifier migration I: renamed backing identifiers and world-routing parameters in three connection classes, preserved public compatibility APIs and wire behavior; paired builds pending verification.
\n+- GS client version-state caller migration I: routed the internal disconnect check through `IsVersionVerified`, retained the Chinese backing field and preserved version packet/timing behavior; paired builds pending verification.
\n+- GS client disconnect callback migration I: renamed the private version-timeout callback to `HandleAutomaticDisconnect`, preserved timer behavior and all wire/persistence contracts; paired builds pending verification.
\n+- GS packet sender canonicalization I: moved multi/single packet preparation to English core methods, redirected English callers directly, retained Chinese wrappers and preserved framing/length/offset behavior; paired builds pending verification.
\n+- LoginServer framed sender parameter migration I: renamed `SendFramedPacket` parameters to `packetData`/`packetLength`, preserved `发送` wrapper and CC99 framing; paired builds pending verification.
\n+- GS/LoginServer receive-dispatch transport audit I: audited 20 related receive/dispatch methods and normalized GS `SendText`/`发送` parameters to `message`, preserving all command/frame contracts; initial compiler reference was corrected and paired builds passed.
\n+- GS raw packet sender parameter migration I: normalized GS `NetState.Send` to `packetData`/`packetLength`, preserved framing and all callers; paired builds passed after correcting the diagnostic reference.
\n+- GS receive/disconnect callback canonicalization I: renamed two private callbacks and routed world cleanup through `RemoveWorldRegistration`, retaining `delWorldIdd` wrapper; paired builds passed.
\n+- GS logout notification canonicalization I: introduced English `NotifyLoginServerLogout`, redirected two internal callers, retained `IDout` wrapper and preserved `用户登出` protocol behavior; paired builds passed.
\n+- GS offline session canonicalization I: renamed training and cleanup implementations to `EnableOfflineTrainingMode` and `DisposeOfflineSession`, migrated two training callers, retained legacy wrappers and preserved cleanup behavior; paired builds passed.
\n+- GS offline cleanup caller migration I: migrated 15 Connect/Players/Form1/frmRobot callers to `DisposeOfflineSession`, retained the legacy wrapper and preserved cleanup contracts; paired builds passed.
\n+- GS offline cleanup caller migration II: migrated 20 `UserList` cleanup callers to `DisposeOfflineSession`, retained 7 legacy calls for the next bounded batch and preserved all contracts; paired builds passed.
\n+- GS offline cleanup caller migration III: migrated the final 7 `UserList` callers to `DisposeOfflineSession`; wrapper remains only for external compatibility and paired builds passed.
\n+- GS offline cleanup caller migration IV: migrated the final 2 `TMTool` cleanup callers to `DisposeOfflineSession`; all internal GS callers now use the English canonical method and paired builds passed.
\n+- GS session flag caller migration I: routed constructor/offline cleanup/logout flags through English aliases, preserved Chinese backing fields and all state contracts; paired builds passed.
\n+- GS disconnect timer identifier migration I: renamed the private timer field and 20 lifecycle references to `automaticDisconnectTimer`, preserved log text and timer behavior; paired builds passed.
\n+- GS connection running-state identifier migration I: renamed private `m_xunning` to `isRunning` across 8 references, preserved public properties and socket behavior; paired builds passed.
\n+- GS activity-time state alias migration I: added `LastActivityTime` and routed initialization through the English alias while preserving `Ljtime`; paired builds passed.
\n+- LoginServer AT transport canonicalization I: renamed `Decrypta` to `DecryptServerPacket` and normalized `Send` parameters, preserving encryption and packet behavior; paired builds passed.
\n+- LoginServer AT payload sender canonicalization I: migrated 10 `ATPlayerHandler` callers to `SendBinaryPayload`, retained `Sendbyte` wrapper and preserved AT framing; paired builds passed.
\n+- LoginServer AT connection identifier migration I: normalized `Atport`/`Port` to `atPort`/`port`, fixed one reconnect reference caught by compiler, preserved endpoint behavior and paired builds passed.
\n+- LoginServer AT socket state identifier migration I: renamed private receive/dispose fields across 16 references, preserved callback/frame behavior; paired builds passed.
\n+- GS cloud-offline mode canonicalization I: renamed the cloud-offline implementation to `EnableCloudOfflineMode`, migrated one caller, retained the legacy wrapper and preserved cloud/socket behavior; paired builds passed.
\n+- GS socket logout callback canonicalization I: renamed the canonical callback to `HandleSocketLogout`, migrated `Listener`, retained `logout` wrapper and preserved cleanup behavior; paired builds passed.
\n+- LoginServer AT send callback canonicalization I: GS and LoginServer Debug|x86 builds passed; callback implementations and registrations use English names, legacy wrappers remain one-way and frame behavior is unchanged.
\n+- LoginServer connection model state identifier migration I: completed; renamed three private Chinese backing fields, preserved Chinese properties and English aliases, and paired Debug|x86 builds passed.
\n+- GS siege timer callback canonicalization I: completed; all four timer registrations including restart path use English handlers, Chinese callbacks remain one-way `wrapper tương thích`, and paired Debug|x86 builds passed.
\n+- GS world-boss timer callback canonicalization I: completed; redirected four world-boss/invincibility timer paths to English handlers, retained the Chinese player wrapper, and paired Debug|x86 builds passed.
\n+- GS wedding preparation timer canonicalization I: completed; all three registrations use the English handler, the Chinese callback remains a one-way `wrapper tương thích`, and paired Debug|x86 builds passed.
\n+- GS NPC/form/party timer handler canonicalization I: completed; canonicalized seven private handlers and all active registrations, preserved diagnostic text and paired Debug|x86 builds passed.
\n+- GS lucky-player event callback canonicalization I: completed; three public callbacks and timer registrations now use English names, Chinese wrappers remain one-way, and paired Debug|x86 builds passed.
\n+- GS Players combat timer callback canonicalization I: completed; six handlers and eight registrations use English names, three Chinese public wrappers remain one-way, and paired Debug|x86 builds passed.
\n+- GS DB account/siege API canonicalization I: completed; five implementations and five internal callers use English names, Chinese wrappers remain one-way, and paired Debug|x86 builds passed.
\n+- GS DB drop/loot history API canonicalization I: completed; five implementations use English names with compatibility wrappers, safe callers were migrated, and paired Debug|x86 builds passed.
\n+- GS DB account data API canonicalization II: completed; five account-data implementations now have English canonical names with Chinese wrappers, and paired Debug|x86 builds passed.
\n+- GS DB shop/warehouse history API canonicalization I: completed; two transaction-history implementations use English names with Chinese wrappers, and paired Debug|x86 builds passed.
\n+- GS DB currency/honor/login history API canonicalization I: completed; three implementations use English names with one-way Chinese wrappers, and paired Debug|x86 builds passed.
\n+- GS DB account/history caller migration I: completed; internal callers now use English canonical APIs, only historical comments retain legacy names, and paired Debug|x86 builds passed.
\n+- GS DB shop/warehouse caller migration I: completed; six callers now use English canonical APIs, only wrappers retain Chinese names, and paired Debug|x86 builds passed.
\n+- GS DB recharge ranking API canonicalization I: completed; two DB implementations now use English names with wrappers, 20 Form2 callers are mapped for the next migration, and paired Debug|x86 builds passed.
\n+- GS DB recharge ranking caller migration I: completed; all 20 Form2 callers now use English canonical methods, no old caller references remain, and paired Debug|x86 builds passed.
\n+- GS DB item transaction/lock API canonicalization I: completed; two implementations now use English names with one-way Chinese wrappers, and paired Debug|x86 builds passed.
\n+- GS DB item transaction/lock caller migration I: completed; all 10 Players callers now use English canonical APIs, wrappers remain one-way, and paired Debug|x86 builds passed.
\n+- GS DB guild lifecycle API canonicalization I: completed; five implementations now use English names with one-way Chinese wrappers, all 15 GS callers use English APIs, and paired Debug|x86 builds passed.
GS DB guild query and daily-task API canonicalization I: renamed seven implementations to English canonical names, retained one-way `wrapper tương thích`, preserved SQL/schema/protocol/packet contracts, and paired GS/LoginServer Debug|x86 builds passed.
GS DB honor/mail English facade batch I: added 17 commented English entrypoints for honor, mail, marital and character-name operations; preserved Chinese implementations and all persistence/protocol surfaces; paired builds passed.
GS DB mail/relationship canonicalization II: inverted six APIs to English implementations, migrated all active GS callers, retained Chinese `wrapper tương thích`, and paired builds passed.
GS DB honor update canonicalization I: four APIs now use English implementations, five callers migrated, Chinese wrappers preserved, and paired Debug|x86 builds passed.
GS DB honor create/query caller migration I: migrated 10 GS callers across eight APIs, retained Chinese compatibility wrappers, and paired builds passed.
GS DB daily-task caller migration I: migrated seven caller sites to English APIs; remaining sites are queued, wrappers/contracts preserved, and paired builds passed.
GS DB daily-task and guild-query caller migration II: migrated remaining daily-task callers and 16 guild-query/custom-stage callers; audit and paired builds passed.
GS item-name caller migration I: moved the remaining DB item-name caller to English `GetItemName`; item payload and contracts preserved, paired builds passed.
GS DB history parameter canonicalization I: normalized 12 implementation parameters to English while preserving SQL literals and wrappers; paired builds passed.
GS DB ranking/login parameter canonicalization II: normalized English implementation parameters for three history APIs; wrappers and SQL/protocol contracts preserved, paired builds passed.
GS DB item transaction parameter canonicalization I: normalized 20 implementation parameters to English while preserving wrappers and SQL contracts; paired builds passed.
GS DB store/guild parameter canonicalization I: normalized 16 implementation parameters to English; wrappers and SQL/protocol contracts preserved, paired builds passed.
GS DB warehouse/guild-war parameter canonicalization II: normalized implementation parameters to English; wrappers and contracts preserved, paired builds passed.
GS guild emblem/master API canonicalization II: normalized emblem variables, migrated one guild-master caller to English, retained wrapper compatibility, and paired builds passed.
GS faction honor local-variable canonicalization I: normalized seven local variables to English; SQL and compatibility surfaces preserved, paired builds passed.
GS honor ranking API canonicalization I: two APIs now use English implementations with Chinese wrappers and English local variables; paired builds passed.
GS DB warehouse local-variable canonicalization I: normalized four local region variables to English; contracts preserved and paired builds passed.
GS drop-history local-variable canonicalization I: normalized 12 RecordDrop locals to English; drop log contract preserved and paired builds passed.
GS first-drop/box-opening local-variable canonicalization I: normalized 24 local variables to English; contracts preserved and paired builds passed.
GS honor creation API canonicalization I: four APIs now use English implementations with compatibility wrappers; caller audit and paired builds passed.
GS honor query API canonicalization I: four query APIs now use English implementations with Chinese compatibility wrappers; paired builds passed.
GS master-apprentice API canonicalization I: four APIs and six callers now use English names; Chinese wrappers/contracts preserved and paired builds passed.
GS item/pet-equipment API canonicalization I: two English implementations added, two pet-equipment callers migrated, trade-time wrapper retained for legacy callers; GS/LS Debug|x86 passed.
GS item-lock caller migration I: migrated seven remaining GS callers to `GetItemLastTradeTime`; Chinese wrapper remains only for compatibility; paired Debug|x86 builds passed.
GS equipment attribute workflow canonicalization I: inverted ten PlayersBes methods to English implementations, retained Chinese wrappers, migrated internal callers, preserved packet/SQL contracts; paired builds passed.
GS equipment workflow verification I: corrected legacy parameter-scope references after compiler audit; final GS/LS Debug|x86 builds passed and all targeted callers resolve to English APIs.
GS crafting packet handler canonicalization II: canonicalized `HandleCraftAction`, retained the Chinese compatibility wrapper, preserved packet bytes and paired builds passed; batch remains in progress for related handlers.
GS crafting packet handler canonicalization II completed: four additional disassembly/creation methods now use English implementations; Chinese wrappers and packet contracts preserved; paired builds passed.
GS pet combat API canonicalization I: three pet/combat methods now use English implementations and Chinese compatibility wrappers; callers resolve to English; paired builds passed.
GS inventory item-creation API canonicalization I: canonicalized the 13-argument AddItemWithAttributes implementation used by 142 English call occurrences; preserved Chinese wrappers and overload contracts; paired builds passed.
GS gameplay random helper canonicalization I: canonicalized GetRandomNumber and retained the Chinese compatibility wrapper; paired builds passed.
GS trade-lock helper canonicalization I: two English implementations and eight migrated callers; Chinese wrappers retained; SQL/item-lock/packet contracts unchanged; paired builds passed.
GS warehouse workflow canonicalization I: five warehouse APIs now use English implementations, 27 usages audited, Chinese wrappers preserved; packet/SQL contracts unchanged; paired builds passed.
GS inventory item-creation overload canonicalization II: canonicalized the 14-argument divine-power overload and preserved its Chinese compatibility wrapper; overload audit and paired builds passed.
GS bound-item API canonicalization I: three bound-item inventory/warehouse APIs now use English implementations; Chinese wrappers retain named parameters; paired builds passed.
GS pet inventory validation helper canonicalization I: five helper implementations and nine warehouse callers now use English names; Chinese wrappers preserved; paired builds passed.
GS warehouse equipment transfer canonicalization I: two transfer implementations now use English names with compatibility wrappers; paired GS/LS builds passed.
GS warehouse transfer caller migration II: migrated 14 internal callers to English transfer/money APIs; Chinese wrappers are declaration-only; paired builds passed.
LoginServer hand-off state caller migration I: migrated five internal `SockClient` callers to `PacketServerSwitchFlag`; retained the legacy property and preserved the `用户换线登陆` payload contract; paired GS/LS Debug|x86 builds passed.
GS item attribute state canonicalization I: canonicalized four `Itimesx` state properties and updated the constructor to call `ParseAttributeStage`; Chinese compatibility members and byte parsing contract preserved; paired builds passed.
GS configuration API canonicalization I: canonicalized 11 feature flags through English backing-field properties and added `PetExperienceRate`; Chinese fields and legacy typo alias preserved; paired builds passed.
GS lottery reward state canonicalization I: canonicalized four reward-state properties and retained Chinese wrappers; lottery selection and reward behavior unchanged; paired builds passed.
GS crafting item state API canonicalization I: added 16 documented English canonical properties in `HcItimesClass`; retained Chinese/FLD compatibility surfaces and preserved item-byte contracts; paired builds passed.
GS ranking and event model API canonicalization I: added 10 English event-record properties and canonicalized `Rebirth` with legacy typo alias; record layout and compatibility mappings preserved; paired builds passed.
GS guild model type canonicalization I: canonicalized `GuildRanking` and `GuildBattleRecord`; retained typo and Chinese compatibility types; inheritance and field layout preserved; paired builds passed.
GS mission promotion caller migration I: migrated 16 internal callers from `设置任务` to `SetMissionStage`; retained the legacy wrapper and preserved mission packet/stage behavior; paired builds passed.
GS abnormal status caller migration I: migrated 10 internal status/Combat callers to English APIs; Chinese overload wrappers remain and effect IDs/durations are unchanged; paired builds passed.
GS status lifecycle caller migration I: migrated six typed cleanup callers to English status lifecycle APIs; retained Chinese event wrappers and preserved disposal/order behavior; paired builds passed.
GS skill API caller migration I: migrated internal skill initialization and book-learning callers to English APIs; retained Chinese wrappers and preserved skill rules/data; paired builds passed.
GS bloodstone qigong bonus caller migration I: migrated 68 `PlayersBes` callers to `GetSingleQiGongBonusFromBloodstone`; Chinese residue is wrapper-only and paired builds passed.
GS item accessor caller migration I: migrated nine internal accessor calls to English APIs; retained Chinese wrappers and preserved item bytes/lookup behavior; paired builds passed.
GS player status packet API canonicalization I: canonicalized the high-fanout `Players.ApplyStatusEffect` implementation and retained `状态效果` wrapper; opcode/payload unchanged; paired builds passed.
GS player status caller migration II: migrated 330 internal `Players` callers to `ApplyStatusEffect`; Chinese residue is declaration-only and paired builds passed.
GS extended status packet API canonicalization I: canonicalized `ApplyNewStatusEffect` and migrated two callers; retained `状态效果New` wrapper and preserved opcode/payload; paired builds passed.
GS NPC reward calculation API canonicalization I: canonicalized four NPC reward methods and migrated `DistributeDeathRewards`; Chinese wrappers retained and reward formulas preserved; paired builds passed.
GS NPC damage dealer API canonicalization I: canonicalized `FindTopDamageDealer` and migrated two callers; retained Chinese wrapper and preserved damage/party behavior; paired builds passed.
GS NPC drop API canonicalization I: canonicalized the three-argument `DropItem` implementation; retained `掉出物品` wrapper and preserved drop/packet/DB behavior; paired builds passed.
GS NPC drop caller migration I: migrated six internal `NpcClass` callers to `DropItem`; Chinese residue is wrapper-only and paired builds passed.
GS boss drop API canonicalization I: canonicalized `ProcessBossMonsterDrop` and migrated its internal caller; retained Chinese wrapper and preserved drop behavior; paired builds passed.
GS party job restriction API canonicalization I: canonicalized `CalculatePartyJobRestriction` and migrated its caller; retained Chinese wrapper and preserved thresholds/ratios; paired builds passed.
GS NPC combat broadcast caller migration I: migrated four typed NPC callers to English APIs; retained Chinese wrappers and preserved combat/death/packet behavior; paired builds passed.
GS NPC area broadcast caller migration I: migrated eight internal raw broadcast callers to `BroadcastNpcData`; retained legacy path and preserved packet bytes/lengths; paired builds passed.
GS NPC death/drop workflow caller migration I: migrated internal death/drop/reward callers to English implementations; retained Chinese wrappers, preserved drop/reward/packet behavior, and paired GS/LoginServer Debug|x86 builds passed.
GS NPC state/combat caller migration II: migrated NPC death/removal, abnormal-status, Qin reflect and war-statue callers to English implementations; retained compatibility surfaces and paired builds passed.
LoginServer hand-off English property storage I: redirected 11 English `playerS` properties to English backing fields; preserved Chinese compatibility properties and hand-off payload behavior; paired builds passed.
LoginServer hand-off English property storage II: redirected seven additional English session aliases to English backing fields; preserved compatibility properties and paired builds passed.
LoginServer timer state storage I: moved two session/hand-off timer storages to English backing fields; retained Chinese compatibility properties and paired builds passed.
LoginServer session timer caller migration I: migrated 15 internal `npcyd` disposal callers to `SessionActivityTimer`; retained compatibility property and paired builds passed.
GS player combat/session state English aliases I: added 20 English state properties over unchanged Chinese storage; preserved packet/reflection surfaces and paired builds passed.
GS robot target caller migration I: migrated robot target initialization/distance/movement callers to `RobotTargetX` and `RobotTargetY`; preserved coordinates and packet behavior; paired builds passed.
GS player time/trade caller migration I: migrated cooldown, PK skill, box, shop and trade time callers to English properties; preserved state behavior and paired builds passed.
GS wedding state caller migration I: migrated wedding map/ticket/mode callers to English properties; preserved ceremony state and paired builds passed.
GS Wedding internal state canonicalization I: migrated wedding mode/stage workflow to English state; corrected cross-class type collision and final paired builds passed.
GS Wedding timer state aliases I: added 12 English timer aliases and migrated internal timer operations; corrected readonly initialization collision and paired builds passed.
GS Wedding event state canonicalization II: canonicalized four private event state references to English properties; preserved timing/log behavior and paired builds passed.
GS Wedding participant state canonicalization I: renamed private participant/constructor variables to English and migrated references; preserved event behavior and paired builds passed.
GS shop cooldown caller migration I: migrated nine shop/treasure cooldown callers to English properties; preserved thresholds and paired builds passed.
GS treasure-store cooldown caller migration II: migrated the remaining eight repeated treasure-store branches to the English cooldown property; preserved usage behavior and paired builds passed.
GS synthesis state caller migration I: migrated 131 synthesis/revival state references to `GoldIngotSynthesisEnabled`; preserved values, transactions, packet behavior and paired builds passed.
GS player combat state English aliases II: added 20 English properties for movement/attack/session state over unchanged Chinese storage; packet/reflection surfaces preserved and paired builds passed.
GS player combat caller migration I: migrated internal callers to English combat/session properties; corrected `怒气` substring collision with `清除怒气`; paired builds passed.
GS offline training caller migration I: migrated the `frmRobot` caller to `IsOfflineTrainingCharacter`; preserved state behavior and compatibility storage.
GS item and instance state caller migration I: migrated expedition party/revive, offline target, packet-limit and box-notification callers to English aliases; preserved packet layout and paired builds passed.
GS compatibility wrapper documentation batch I: added required Vietnamese business comments identifying 21 existing Chinese compatibility wrappers; logic and paired builds remained unchanged.
GS compatibility wrapper documentation batch II: documented 21 party, mentor, PVP and guild-war wrappers with required Vietnamese business comments; paired builds passed.
GS drop and event state English aliases I: added 22 Vietnamese-documented English properties for DropClass, EventClass and EvePVPClass over unchanged storage; paired builds passed.
GS drop and faction-war caller migration I: moved runtime drop and faction-war state callers to English properties; preserved SQL column names and paired builds passed.
GS PVP and event callback wrapper documentation I: documented 20 PVP/event/drop compatibility callbacks; preserved timer behavior and paired builds passed.
GS PVP timer state canonicalization I: renamed six private timer backing fields and participant constructor parameters to English; retained Chinese callbacks and paired builds passed.
GS faction-war event state canonicalization I: renamed EventClass deadlines, timers and NPC list to English backing state; preserved callback behavior and paired builds passed.
GS Boss event timer state canonicalization I: renamed three Nanlin Zhongli timers and countdown deadline to English; retained Chinese callbacks and paired builds passed.
GS Immortal-Demon event state canonicalization I: renamed five event timers and battle/countdown state plus ThreadWithState combat fields; preserved callbacks and paired builds passed.
GS world-boss and Fumo-instance timer state canonicalization I: renamed instance timers and countdown state to English backing fields; retained Chinese callbacks and paired builds passed.
GS Ice-Palace, Brawl and RPS timer state canonicalization I: renamed instance timers/deadlines/countdowns to English backing state; retained Chinese callbacks and paired builds passed.
GS red-packet, arena and guild-war timer state canonicalization I: renamed timer/deadline/countdown and guild-war score/time backing state; retained Chinese callbacks and paired builds passed.
GS blood guild-war and martial blood-war timer state canonicalization I: renamed preparation/battle and round/break/end timer state in `帮派战_血战` and `武林血战`; restored and audited Chinese callback wrappers and messages; paired GS/LS Debug|x86 builds passed.
GS Wedding timer state canonicalization I: renamed 12 internal ceremony timer fields to English, preserved Chinese callbacks/messages and existing English properties; paired GS/LS Debug|x86 builds passed.
GS siege-war and field-boss state canonicalization I: renamed siege deadlines/start state and field-boss times/timers/monster collection; preserved Chinese APIs and paired GS/LS Debug|x86 builds passed.
GS NetState connection-mode backing state canonicalization I: renamed four GS connection-mode/account backing fields to English; preserved Chinese properties, LoginServer commands and paired GS/LS Debug|x86 builds passed.
GS NetState authentication and hand-off state canonicalization I: moved five GS connection state values to private English storage; retained Chinese compatibility properties and paired GS/LS Debug|x86 builds passed.
LoginServer SockClient connection backing state canonicalization I: renamed server-ID, running and disposal backing fields to English; preserved packet methods and paired GS/LS Debug|x86 builds passed.
LoginServer World shout queue state canonicalization I: moved shout queue/ID/limit storage to English with Chinese compatibility properties; paired GS/LS Debug|x86 builds passed.
LoginServer connection configuration backing state canonicalization I: moved five port/retry/socket policy values to English storage; preserved Chinese INI keys and paired GS/LS Debug|x86 builds passed.
LoginServer connection policy backing state canonicalization I: moved six IP/region/filter/socket policy values to English storage; preserved Chinese INI keys/logs and paired GS/LS Debug|x86 builds passed.
LoginServer multi-login policy backing state canonicalization I: moved six multi-login/recheck policy values to English storage; preserved Chinese INI keys and paired GS/LS Debug|x86 builds passed.
LoginServer routing configuration backing state canonicalization I: moved six region/line/node/GS routing values to English storage; preserved Chinese INI keys and paired GS/LS Debug|x86 builds passed.
LoginServer infrastructure configuration backing state canonicalization I: moved seven gateway/validation/limit/buffer/encryption values to English storage; preserved INI keys and paired GS/LS Debug|x86 builds passed.
LoginServer ticket red-text state canonicalization I: migrated four runtime callers to `TicketRedTextEnabled`; retained Chinese compatibility property and paired GS/LS Debug|x86 builds passed.
LoginServer player hand-off packet state canonicalization I: renamed the hand-off packet backing field to English and retained Chinese compatibility access; paired GS/LS Debug|x86 builds passed.
GS Players potion cooldown state canonicalization I: migrated all potion cooldown callers to `_potionUseTime`; preserved gameplay timing and paired GS/LS Debug|x86 builds passed.
GS Players skill-list state canonicalization I: migrated two internal skill lists and linked callers to English; paired GS/LS Debug|x86 builds passed.
GS Players crafting cost state canonicalization I: migrated crafting fee and Wuhuang currency state plus all remaining callers to English; paired GS/LS Debug|x86 builds passed.
GS/LoginServer login-IP API alignment corrective fix: GS now calls English `UpdateLoginIp`; Chinese compatibility wrapper and stored procedure preserved; paired builds passed.
GS DB audit-log API caller canonicalization I: migrated 17 GS DB caller lines to English canonical APIs across 20 related APIs; Chinese wrappers and SQL surfaces preserved; paired builds passed.
GS Extreme Arena ranking model canonicalization I: migrated ranking initializers and packet readers to 10 English canonical properties; Chinese compatibility accessors and packet layout preserved; paired builds passed.
GS robot-market model canonicalization I: migrated six robot-sale price/quantity properties and runtime callers to English canonical accessors; DB columns and Chinese compatibility accessors preserved; paired builds passed.
GS event-ranking state canonicalization I: moved 10 `EventTopClass` fields to English backing state and retained Chinese compatibility accessors; paired builds passed.
GS siege and faction-war state canonicalization I: added English canonical state for siege and faction-war runtime state while preserving Chinese compatibility accessors; paired builds passed.
GS siege and faction-war state canonicalization I follow-up: migrated remaining faction-war result-state callers to `FactionWarResultState`; paired GS/LS Debug|x86 builds passed.
GS robot connection factory canonicalization I: migrated robot NetState creation caller to `CreateRobotConnection`; preserved Chinese compatibility wrapper and startup behavior; paired builds passed.
GS PlayersBes runtime-state caller canonicalization I: migrated 20 trade/store/combat/session state caller groups to English canonical accessors; fixed substring collisions; paired GS/LS builds passed.
GS PlayersBes movement/effect state caller canonicalization I: migrated 19 movement/combat-effect/soul/defense state caller groups to English canonical accessors; paired GS/LS builds passed.
GS PlayersBes inventory/QiGong/PVP method caller canonicalization I: migrated 15 related callers to English canonical methods; paired GS/LS builds passed.
GS PlayersBes effect/inventory caller canonicalization II: migrated 20 internal callers to English canonical methods; Chinese wrappers and protocol/data surfaces preserved; verification/build in progress.
GS startup/ranking loader caller canonicalization I: added English canonical loader/ranking methods and migrated 20 `Form1` startup/admin callers; paired GS/LS Debug|x86 builds passed.
GS event/PVP caller canonicalization I: migrated 23 event/PVP callers to English canonical methods; preserved Chinese wrappers and protocol/data surfaces; paired builds passed.
GS immortal-war/guild-war/boss caller canonicalization I: migrated 30 related event callers to English canonical methods; corrected alias placement and paired GS/LS builds passed.
GS connection/event/status caller canonicalization I: migrated 25+ Connect/event/status callers to English canonical methods; paired GS/LS builds passed.
GS combat respawn caller canonicalization I: migrated 20+ remaining PK-mode and death-movement callers to English methods; paired GS/LS builds passed.
GS runtime reward/loader/skill caller canonicalization I: migrated remaining runtime callers for event reward, loaders and promotion skills; paired GS/LS builds passed.
GS PlayersBes residual caller cleanup I: migrated 9 verified PVP/star-set/QiGong callers as a follow-up; paired GS/LS Debug|x86 builds passed.
GS competition/web-shop interface canonicalization I: aligned English contracts and migrated Extreme Arena/web-shop callers; paired GS/LS Debug|x86 builds passed.
GS configuration packet state canonicalization I: migrated 40+ configuration property/local accesses in both hand-off packet paths; paired GS/LS Debug|x86 builds passed.
LoginServer hand-off session worker state canonicalization I: added 28 documented English properties for routing, hand-off, account/profession and worker state; preserved Chinese compatibility and paired GS/LS Debug|x86 builds passed.
GS movement workflow caller canonicalization I: migrated 20 wedding, faction-war, guild-war, battle and instance movement callers to `MoveCharacter`; preserved `移动` compatibility and paired GS/LS Debug|x86 builds passed.
GS movement workflow caller canonicalization II: migrated 20 additional character, dungeon, battle and offline-training callers to `MoveCharacter`; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement and level-up caller canonicalization III: migrated 13 remaining movement callers and 7 level-up notification callers to documented English APIs; paired GS/LS Debug|x86 builds passed.
GS movement and level-up caller canonicalization IV: migrated 20 additional callers to `MoveCharacter` and `UpgradeLevelPrompt`; preserved Chinese implementations and paired GS/LS Debug|x86 builds passed.
GS large-text notification caller canonicalization I: added documented `DisplayLargeText` and migrated 20 callers while preserving opcode/payload; paired GS/LS Debug|x86 builds passed.
GS large-text notification caller canonicalization II: migrated 20 additional `显示大字` callers to `DisplayLargeText`; preserved message IDs/payload and paired GS/LS Debug|x86 builds passed.
GS large-text notification caller canonicalization III: migrated 22 additional `显示大字` callers to `DisplayLargeText`; preserved message IDs/payload and paired GS/LS Debug|x86 builds passed.
GS large-text notification caller canonicalization IV: migrated 21 additional `显示大字` callers to `DisplayLargeText`; preserved message IDs/payload and paired GS/LS Debug|x86 builds passed.
GS large-text notification caller canonicalization V: migrated the final 10 callers; all 93 direct callers now use `DisplayLargeText`, with paired GS/LS Debug|x86 builds passed.
GS health, mana and gold-talisman caller canonicalization I: migrated 23 callers to documented English APIs; preserved gameplay rules and paired GS/LS Debug|x86 builds passed.
GS item-with-attributes overload caller canonicalization I: migrated 21 callers to English `AddItemWithAttributes`; preserved both overload signatures and paired GS/LS Debug|x86 builds passed.
GS offline status and auto-play caller canonicalization I: migrated 21 callers to documented English APIs; preserved potion IDs, movement values and paired GS/LS Debug|x86 builds passed.
GS movement-state and arena-area caller canonicalization I: migrated 23 movement-state and arena-area callers; preserved Chinese implementations and paired GS/LS Debug|x86 builds passed.
GS auto-play combat and ground-item caller canonicalization I: migrated 24 callers to documented English APIs; preserved packet behavior and paired GS/LS Debug|x86 builds passed.
GS advanced auto-play workflow caller canonicalization I: migrated 20 map, skill-learning and chat callers to documented English APIs; paired GS/LS Debug|x86 builds passed.
GS party workflow caller canonicalization I: migrated 20 party/UI callers to documented English APIs; preserved party state and paired GS/LS Debug|x86 builds passed.
GS party and auto-play support caller canonicalization II: migrated 22 refresh, assist cleanup, mentor-request and auto-sell callers to documented English APIs; paired GS/LS Debug|x86 builds passed.
GS nearby-player refresh caller canonicalization I: migrated 20 internal Players callers to RefreshNearbyPlayers; retained implementation/wrapper references and paired GS/LS Debug|x86 builds passed.
GS NPC and ground-item refresh caller canonicalization I: added documented English bridges and migrated 20 internal callers; preserved refresh ordering and paired GS/LS Debug|x86 builds passed.
GS map-leave and mentor-support caller canonicalization I: added LeaveCurrentMap and migrated 23 map, mentor and assist callers; preserved Chinese wrappers and paired GS/LS Debug|x86 builds passed.
GS player-attack packet caller canonicalization I: added SendPlayerAttackData and migrated 20 callers while preserving all packet arguments; paired GS/LS Debug|x86 builds passed.
GS skill-mana consumption caller canonicalization I: added ConsumeManaForSkill and migrated 20 callers of 魔法使用(double); paired GS/LS Debug|x86 builds passed.
GS player-attack packet caller canonicalization II: migrated 20 additional callers to SendPlayerAttackData; preserved packet arguments and paired GS/LS Debug|x86 builds passed.
GS player-attack packet caller canonicalization III: migrated the final 20 direct callers of SendPlayerAttackData; preserved packet arguments and paired GS/LS Debug|x86 builds passed.
GS equipment-set item selection caller canonicalization I: added GetSetItemIdForProfile and migrated 20 callers; preserved selection inputs and paired GS/LS Debug|x86 builds passed.
GS combat-state safety caller canonicalization I: added IsPoisonBlockedInSafeZone and UpdateStealthState, migrating 40 callers; paired GS/LS Debug|x86 builds passed.
GS party packet caller canonicalization I: migrated 20 callers to SendPartyData; preserved party packet values and paired GS/LS Debug|x86 builds passed.
GS movement-speed state caller canonicalization I: added UpdateMovementSpeed and migrated 20 callers; preserved state calculation and paired GS/LS Debug|x86 builds passed.
GS movement-speed and party-state caller canonicalization II: migrated 20 additional callers (15 speed, 5 party); paired GS/LS Debug|x86 builds passed.
GS party and skill-mana caller canonicalization II: migrated 20 residual callers (8 party, 12 skill-MP); paired GS/LS Debug|x86 builds passed.
GS spirit-orb packet caller canonicalization I: added SendSpiritOrbPacket and migrated 20 callers; preserved packet values and paired GS/LS Debug|x86 builds passed.
GS mentor-prompt caller canonicalization I: added SendMentorPrompt and migrated 20 callers; preserved prompt data and paired GS/LS Debug|x86 builds passed.
GS mentor-system state caller canonicalization I: added two documented English bridges and migrated 20 callers; paired GS/LS Debug|x86 builds passed.
GS gathered-item and mentor-prompt caller canonicalization I: migrated 20 callers (18 item, 2 mentor); preserved data values and paired GS/LS Debug|x86 builds passed.
GS character movement-state caller canonicalization I: migrated 20 callers to UpdateCharacterMovementState; preserved state IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization V: migrated 20 additional callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization VI: migrated 20 additional callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization VII: migrated 20 additional callers to MoveCharacter; preserved coordinate expressions/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization VIII: migrated 20 additional bot/map/wedding/packet movement callers; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization IX: migrated 20 additional teleport/map-return movement callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization X: migrated 20 additional dungeon/map-transition movement callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization XI: migrated 20 additional chained map-transition callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization XII: migrated 20 additional dungeon waypoint callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization XIII: migrated 20 additional map/residence/player-transfer callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization XIV: migrated 20 additional death-recovery/faction-transfer callers to MoveCharacter; preserved coordinates/map IDs and paired GS/LS Debug|x86 builds passed.
GS movement caller canonicalization XV: migrated 22 callers across death recovery, faction war, command movement and map configuration; preserved payloads and paired GS/LS Debug|x86 builds passed.
LoginServer English API documentation canonicalization I: documented 20 English attack/auth/session/announcement methods; preserved Chinese wrappers and paired GS/LS Debug|x86 builds passed.
GS movement-state and skill-resource caller canonicalization I: migrated 20 callers (18 movement-state, 2 skill-MP); preserved state/MP values and paired GS/LS Debug|x86 builds passed.
GS equipment-set selection caller canonicalization II: migrated 20 additional callers to GetSetItemIdForProfile; preserved five selection arguments and paired GS/LS Debug|x86 builds passed.
GS equipment-reward and skill-resource caller canonicalization I: migrated 20 callers (10 set-item, 4 spirit-orb, 6 skill-MP); preserved values and paired GS/LS Debug|x86 builds passed.
GS skill-resource and training-state caller canonicalization I: migrated 20 callers (14 skill-MP, 2 rewards, 3 double-exp, 1 PvP-area); preserved values and paired GS/LS Debug|x86 builds passed.
GS auto-play item and map caller canonicalization I: migrated 30 callers (19 potion, 11 map); preserved item/map values and paired GS/LS Debug|x86 builds passed.
GS support-state caller canonicalization I: migrated 21 callers across refresh, mentor, guild, auto-attack, PvP and faction-war hand-off paths; preserved state values and paired GS/LS Debug|x86 builds passed.
GS auto-play, reward and support caller canonicalization II: migrated 21 callers across movement speed, spirit-orb, rewards, offline movement, PvP and refresh; preserved values and paired GS/LS Debug|x86 builds passed.
GS pet-state, attack-speed and siege-time caller canonicalization I: added three documented bridges and migrated 20 callers; preserved values and paired GS/LS Debug|x86 builds passed.
GS auto-play and combat bridge expansion I: added 8 documented English bridges with one-way Chinese compatibility forwarding; GS/LS Debug|x86 builds passed, caller migration remains queued for controlled overload-aware batches.
GS auto-play medicine caller canonicalization I: migrated 20 direct callers to English bridges; 211 legacy calls remain for later overload-aware batches; paired GS/LS Debug|x86 builds passed.
GS item-attribute caller canonicalization I: migrated 20 callers to the 13-parameter `AddItemWithAttributes` overload; preserved all item values and paired builds passed.
GS auto-equip and emote caller canonicalization I: migrated 26 callers to English APIs, preserving equipment/emote values and packet behavior; paired builds passed.
GS range and mana prompt caller canonicalization I: migrated 21 callers to English APIs while preserving thresholds, mana values and paired build success.
GS item equipment and Four Gods prompt canonicalization I: migrated 20 callers through three English bridges; preserved item/equipment/prompt values and paired builds passed.
GS combat support packet canonicalization I: migrated 27 callers through three English bridges; preserved payload values and paired builds passed.
GS equipment-set and newbie-safe-zone canonicalization I: migrated 28 callers through three English bridges; preserved item/packet values and paired builds passed.
GS equipment-effects and siege-buff caller canonicalization I: migrated 21 callers through correct overload bridges; preserved packet values and paired builds passed.
GS wedding session-state caller canonicalization I: migrated 25 callers to `ClearWalkingState`/`IsOnline`; preserved wedding state behavior and paired builds passed.
LoginServer attack-thread compatibility comment audit I: normalized wrapper comments for 18 legacy attack-thread properties; no runtime symbols changed and paired builds passed.
LoginServer hand-off state wrapper comment audit I: documented three Chinese session-state wrappers with required compatibility wording; no runtime symbols changed and paired builds passed.
GS/LS auth-session dispatch mapping audit I: confirmed login/character/hand-off opcode routes already use English handlers and LS English aliases share legacy backing state; no protocol changes.
GS NPC range and world calendar caller canonicalization I: migrated 20 callers to English implementations; preserved thresholds/calendar behavior and paired builds passed.
GS packet item/shop handler canonicalization I: added English canonical handlers for assistant, drop, pickup, and shop overloads; migrated direct dispatch and hand-off callers while preserving packet behavior. Build and wrapper audit pending.
GS automatic medicine caller canonicalization I: migrated 37 callers to `UseAutomaticMedicine`, retained the Chinese compatibility wrapper, and preserved all item IDs and behavior; paired builds passed.
GS combat attack overload canonicalization I: added English canonical implementations for both player attack overloads and migrated internal combat callers; Chinese wrappers preserved and paired builds passed.
GS monster attack implementation canonicalization I: renamed physical and skill monster attack implementations to English and retained Chinese compatibility wrappers; paired builds passed.
GS warehouse state property caller canonicalization I: migrated 22 warehouse state callers to `IsWarehouseOpen`; preserved Chinese backing state and personal-shop references, with paired builds passed.
GS large text notification caller canonicalization I: migrated 20 message-display callers to `DisplayLargeText`; preserved receivers/message IDs and paired builds passed.
GS party member property caller canonicalization I: added `PartyMembers` and migrated 20 party collection callers; preserved the Chinese field and paired builds passed.
GS automatic medicine state property canonicalization I: added `AutoMedicineEnabled` and migrated 10 state callers; Chinese backing field and toggle semantics preserved, paired builds passed.
GS personal shop state property canonicalization I: added `IsPersonalShopEnabled` and migrated 20 personal-shop state callers; preserved Chinese compatibility property and paired builds passed.
GS personal shop usage and inventory aliases I: added English shop usage/name/item aliases and migrated confirmed usage callers; paired builds passed, one ambiguous receiver remains intentionally unchanged.
GS personal shop inventory caller canonicalization I: migrated 20 inventory collection callers to `ShopItems`; preserved keys, values and packet serialization, paired builds passed.
GS personal shop name and inventory state canonicalization II: migrated 23 `商店名` callers to `ShopNameBytes` while preserving byte lengths/offsets; paired builds passed.
GS personal shop inventory caller cleanup II: migrated 8 remaining runtime callers to English aliases and left only Chinese declarations/comments; paired builds passed.
GS personal shop type and entering-player aliases I: added English shop aliases and migrated 11 `商店类型` callers; preserved type values and paired builds passed.
GS personal shop entering-player caller canonicalization I: migrated 21 lifecycle callers to `EnteringPlayer`; preserved reference/reset behavior and paired builds passed.
GS entered shop ID caller canonicalization I: migrated 20 lifecycle callers to `EnteredShopId`; preserved IDs and paired builds passed.
GS entered shop ID caller cleanup II: migrated 13 remaining LeaveStore ID callers to `EnteredShopId`; paired builds passed.
GS entered-shop and inside-shop state cleanup III: migrated 8 remaining ID callers and added the documented `IsInsidePersonalShop` alias; paired builds passed.
GS inside personal shop state caller canonicalization I: migrated 20 state callers to `IsInsidePersonalShop`; preserved lifecycle semantics and paired builds passed.
GS trade partner alias canonicalization I: added `TradePartner` and migrated confirmed trade partner callers; preserved trade lifecycle and paired builds passed.

### Entry 0XN - Batch AS
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Kept the Chinese method as a `wrapper tương thích`; message IDs and protocol surfaces unchanged.
- Wrapper and collision audit completed; paired GS/LS Debug|x86 build follows.

### Entry 0XO - Batch AT
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; message IDs and packet/protocol surfaces unchanged.
- Audited wrapper direction, recursion, overload resolution and collisions; build follows.

### Entry 0XP - Batch AU
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XQ - Batch AV
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XR - Batch AW
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XS - Batch AX
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XT - Batch AY
- Migrated 20 additional GS `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XU - Batch AZ
- Migrated the final 9 GS runtime `显示大字` callers to `DisplayLargeText`.
- Retained the Chinese method as a `wrapper tương thích`; IDs and packet/protocol surfaces unchanged.
- Audited wrappers, overloads and collisions; build follows.

### Entry 0XV - Batch BA
- Normalized adjacent Vietnamese comments for 11 LoginServer Chinese compatibility wrappers.
- Runtime behavior and protocol/data surfaces unchanged; wrapper direction and recursion audited.

### Entry 0XW - Batch BB
- Migrated 20 Chinese local identifier usages in `MissionClass` pet-mission handlers to English identifiers.
- Preserved mission IDs, operation IDs, stage IDs and all packet/protocol behavior; local scope audit completed.

### Entry 0XX - Batch BC
- Migrated 20 additional Chinese local identifier usages in `MissionClass` pet-promotion handlers.
- Preserved mission values and packet/protocol behavior; scope, collision and residue audits completed.

### Entry 0XY - Batch BD
- Migrated 20+ Chinese local aliases in `MissionClass` packet/promotion handlers to English identifiers.
- Preserved packet offsets and mission values; local scope, collision and residue audits completed.

### Entry 0XZ - Batch BE
- Migrated 20 Chinese local alias usages in `HandlePromotionTwoEvil` to English identifiers.
- Preserved mission values and packet offsets; local scope and collision audits completed.

### Entry 0YA - Batch BF
- Migrated 20 Chinese local alias usages in `HandlePromotionThreeGood` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YB - Batch BG
- Migrated 20 Chinese local alias usages in `HandlePromotionThreeEvil` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YC - Batch BH
- Migrated 20 Chinese local alias usages in `HandlePromotionFourGood` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YD - Batch BI
- Migrated 20 Chinese local alias usages in `HandlePromotionFourEvil` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YE - Batch BJ
- Migrated 20 Chinese local alias usages in `HandlePromotionFive` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YF - Batch BK
- Migrated 20 Chinese local alias usages in `HandlePromotionSix` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YG - Batch BL
- Migrated 20 Chinese local alias usages in `HandlePromotionSeven` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YH - Batch BM
- Migrated 20 Chinese local alias usages in `HandlePromotionEight` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YI - Batch BN
- Migrated 20 Chinese local alias usages in `HandlePromotionNine` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YJ - Batch BO
- Migrated 20 Chinese local alias usages in `HandlePromotionTen` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YK - Batch BP
- Migrated 20 Chinese local alias usages in `HandlePromotionEleven` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YL - Batch BQ
- Migrated 20 Chinese local identifier usages in quest-state handlers.
- Preserved quest IDs/stages and packet offsets; scope and collision audits completed.

### Entry 0YM - Batch BR
- Migrated 20 Chinese local alias usages in `HandlePromotionTwelve` to English parameters.
- Preserved mission values and packet offsets; scope and collision audits completed.

### Entry 0YN - Batch BS
- Migrated 20+ Chinese local identifiers across GS combat/status helpers.
- Preserved packet offsets and values; local scope, overload and collision audits completed.

### Entry 0YO - Batch BT
- Migrated 20+ Chinese local identifiers across regular and Goddess status-effect overloads.
- Preserved packet offsets and status values; overload, scope and collision audits completed.

### Entry 0YP - Batch BU
- Migrated 20+ Chinese local identifiers across GS utility helpers.

### Entry 0YQ - Batch BV
- Aligned 20 LoginServer Chinese configuration properties to English canonical properties.
- Preserved Chinese compatibility wrappers, backing fields, config keys and network contracts; build audit pending.

### Entry 0YR - Batch BW
- Aligned 20 LoginServer playerS session and hand-off properties to English canonical properties.
- Preserved Chinese compatibility wrappers and all session state backing fields; build and protocol audit completed.

### Entry 0YS - Connection-state continuation
- Corrected 5 remaining LoginServer connection properties to use English canonical backing-field access.
- Audited recursion and hand-off callers; GS and LoginServer Debug|x86 builds passed.

### Entry 0YT - Batch BX
- Aligned 20 LoginServer configuration and connection-state properties to English canonical access.
- Chinese wrappers, config keys, protocol commands and packet payloads preserved; build audit completed.

### Entry 0YU - Batch BY
- Normalized English parameters in 20 GS database compatibility wrappers across transaction, guild, ranking, mail and relation workflows.
- Preserved method names, SQL/schema and argument order; paired build audit completed.

### Entry 0YV - Batch BZ
- Normalized English parameters in 21 GS Players quest, skill-book, activity and crafting wrappers.
- Preserved Chinese APIs, packet values/order and Lua surfaces; paired build audit completed.

### Entry 0YW - Batch CA
- Normalized English parameters in 20 GS Players party, mentor, pet, guild and packet wrappers.
- Preserved Chinese APIs, packet values/order, opcodes and Lua surfaces; paired build audit completed.

### Entry 0YX - Batch CB
- Normalized English parameters in 20 GS Players combat, quest, item, pet and crafting wrappers.
- Preserved Chinese APIs, packet values/order, opcodes and Lua surfaces; paired build audit completed.

### Entry 0YY - Batch CC
- Normalized English parameters in 20 GS PlayersBes inventory, Qi Gong, equipment, PVP, resource and notification wrappers.
- Preserved Chinese APIs, packet values/order, opcodes and Lua surfaces; paired build audit completed.

### Entry 0YZ - Batch CD
- Normalized English parameters in 27 GS Players client notification, guild-war, countdown, enhancement-news and emote APIs.
- Preserved Chinese APIs, packet values/order, opcodes and Lua surfaces; caller, collision and paired GS/LS build audits passed.

### Entry 0ZA - Batch CE
- Normalized English parameters in 20 GS gameplay, combat, pet, warehouse and item APIs.
- Preserved Chinese compatibility paths, packet values/order, opcodes and Lua surfaces; compiler and wrapper/caller audits passed.

### Entry 0ZB - Batch CF
- Normalized English parameter names across 20 GS skill, quest, combat, pet, warehouse and item APIs.
- Preserved Chinese entry points, packet values/order, opcodes and Lua surfaces; paired GS/LS builds passed with residue/collision audits.

### Entry 0ZC - Batch CG
- Added Vietnamese business comments identifying 20 LoginServer Chinese session, hand-off, authentication and timeout compatibility wrappers.
- Preserved English canonical access, backing state, packet/protocol, SQL/schema and Lua/API surfaces; paired builds passed.

### Entry 0ZD - Batch CH
- Normalized English parameter names across 20 LoginServer authentication, session, hand-off, kick, server lookup and message-routing methods.
- Preserved Chinese wrapper names, SQL/protocol strings, packet payloads/opcodes and Lua surfaces; paired builds passed after residue audit.

### Entry 0ZE - Batch CI
- Normalized packet parameter names across 5 LoginServer auth/list handlers and 15 GS session, party, guild, pet and crafting handlers.
- Preserved Chinese entry points, packet bytes/opcodes/lengths/offsets and protocol surfaces; paired builds and caller/wrapper audits passed.

### Entry 0ZF - Batch CJ
- Normalized packet parameter names across 20 GS guild, party, trade, crafting, emote, PvP and broadcast handlers.
- Preserved Chinese entry points, packet bytes/opcodes/lengths/offsets and protocol surfaces; paired builds and residue/collision audits passed.

### Entry 0ZG - Batch CK
- Normalized packet parameter names across 20 GS expedition and mercenary-hall Chinese compatibility wrappers.
- Preserved English canonical targets and all packet/protocol/data surfaces; one-way wrapper audit and paired builds passed.

### Entry 0ZH - Batch CL
- Normalized English quest parameter names across 20 GS promotion and pet-promotion compatibility wrappers.
- Preserved Chinese method names, canonical targets, argument order and packet/protocol/data surfaces; paired builds passed.

### Entry 0ZI - Batch CM
- Normalized English parameter names across 20 GS NpcClass combat, broadcast, range-check and drop compatibility wrappers.
- Preserved Chinese wrapper names, canonical targets and packet/protocol/data surfaces; named-argument residue was corrected and paired builds passed.

### Entry 0ZJ - Batch CN
- Normalized timer parameter names and Vietnamese business comments across 20 GS faction-war, PvP, status and wedding compatibility callbacks.
- Preserved Chinese callback names, English targets, delegate order and timer behavior; paired builds passed.

### Entry 0ZK - Batch CP
- Normalized timer parameter names and Vietnamese business comments across 20 GS Boss, lucky-player, immortal-demon and wedding compatibility callbacks.
- Preserved Chinese callback names, English targets, delegate order and timer behavior; paired GS/LS builds passed.

### Entry 0ZL - Batch CQ
- Normalized English parameter names across 20 GS Connect broadcast, server-login, hand-off and packet-receive APIs/wrappers.
- Preserved Chinese wrappers, message literals, protocol commands and packet/data surfaces; paired builds and residue audits passed.

### Entry 0ZM - Batch CR
- Normalized packet parameter names across 20 LoginServer TCP/WS receive-dispatch, player-handler and native callback bridge methods.
- Preserved override/callback contracts, packet bytes/lengths, protocol commands and data surfaces; paired builds passed.

### Entry 0ZN - Batch CT
- Normalized English attack-context parameters across 10 LoginServer attack handlers and 10 GS NPC/drop compatibility wrappers.
- Preserved Chinese entry points, English targets, packet/protocol values and data surfaces; paired builds passed.

### Entry 0ZO - Batch CU
- Normalized English parameter names across 20 GS PlayersBes inventory, skill lookup, item validation, prompt, currency and honor wrappers.
- Preserved Chinese method names, canonical targets, ref semantics and packet/protocol/data surfaces; paired builds passed.

### Entry 0ZP - Batch CV
- Added Vietnamese business comments immediately above 20 GS English canonical mission and promotion methods.
- Preserved signatures, Chinese wrappers, packet/protocol/data surfaces; comment placement audit and paired builds passed.

### Entry 0ZQ - Batch CW
- Normalized packet/item/crafting/revival/enhancement/party parameters across 21 GS Players compatibility entrypoints and added Vietnamese business comments.
- Preserved Chinese wrapper names, English targets, argument order, packet payload/opcodes/lengths, SQL/schema and Lua/API surfaces; recursion/collision audits and paired builds passed.

### Entry 0ZR - Batch CX
- Introduced English canonical `LionRoarEntry`, migrated LoginServer shout construction/dispatch to `LineId` and `Style`, and retained the Chinese type/property wrappers.
- Preserved shout command strings, field order and payload values; focused residual batch had 2 unmigrated properties, and paired GS/LS builds passed.

### Entry 0ZS - Batch CY
- Added English canonical message/timer properties and migrated internal `Form1` and `Player` callers to `MessageType`, `MessageText` and `ExpirationTime`.
- Preserved legacy aliases, timer lifecycle, message rendering behavior and all protocol/data surfaces; focused residual batch had 4 properties, and paired builds passed.

### Entry 0ZT - Batch CZ
- Normalized English parameter names and comments across 21 LoginServer Sdk network send/receive/fetch delegates and native declarations.
- Preserved native names, ABI/order, buffer lengths/offsets, packet/protocol/data surfaces; positional call-site and collision audits passed, with paired builds green.

### Entry 0ZU - Batch DA
- Normalized managed parameter names and documented 20 LoginServer Sdk native create/destroy/listener declarations.
- Preserved DllImport names, ABI, handle lifecycle and all packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 0ZV - Batch DB
- Normalized managed parameter names and comments across 20 LoginServer Sdk connection-state, address, period, policy and pending-data declarations.
- Preserved native entrypoints, ABI/types/order, ref semantics, handles and protocol/data surfaces; paired GS/LS builds passed.

### Entry 0ZW - Batch DC
- Normalized managed parameter names and comments across 20 LoginServer Sdk client start/stop, state, address, pending-buffer and small-file declarations.
- Preserved native entrypoints, ABI/order, buffer semantics and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 0ZX - Batch DD
- Normalized managed parameter names and comments across 20 LoginServer Sdk agent disconnect, policy, extra-data, state, period, address and pending-data declarations.
- Preserved native entrypoints, ABI/order, ref semantics, handles and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 0ZY - Batch DE
- Normalized managed parameter names and comments across 20 LoginServer Sdk TCP/UDP transport declarations.
- Preserved native names, ABI/order, datagram/buffer semantics, keep-alive/detect settings and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 0ZZ - Batch DF
- Normalized managed parameter names and comments across 20 LoginServer Sdk UDP client, agent lifecycle and listener destruction declarations.
- Preserved native names, ABI/order, handles, ports, datagram/detect settings and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 100 - Batch DG
- Normalized managed parameter names and refined comments across 20 LoginServer Sdk TCP server pool, worker, silence, keep-alive and transport declarations.
- Preserved native names, ABI/order, pool/worker values, socket behavior and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 101 - Batch DH
- Normalized managed parameter names and comments across 20 LoginServer Sdk agent resource, TCP pull and pack-server declarations.
- Preserved native names, ABI/order, buffer pointers/lengths, pool values and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 102 - Batch DI
- Normalized managed parameter names and comments across 20 LoginServer Sdk TCP agent socket/keep-alive and TCP packet-framing declarations.
- Preserved native names, ABI/order, packet max sizes/header flags, socket behavior and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 103 - Batch DJ
- Normalized managed parameter names and comments across 20 LoginServer Sdk server/client/agent callback registration declarations.
- Preserved native names, delegate types/order, callback routing and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 104 - Batch DK
- Normalized managed parameter names and comments across 20 LoginServer Sdk listener, agent callback and server lifecycle declarations.
- Preserved native names, ABI/handle semantics, callback routing, lifecycle order and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 105 - Batch DL
- Normalized managed parameter names and comments across 20 LoginServer Sdk callback, lifecycle and Windows socket/system helper declarations.
- Preserved native names, ABI/order, callback routing, socket options and packet/protocol/data surfaces; paired GS/LS builds passed.

### Entry 106 - Batch DM
- Refined Vietnamese business comments above 20 GS NpcClass NPC combat, range, lifecycle and broadcast compatibility wrappers.
- Preserved Chinese names, English targets, arguments and packet/protocol/data surfaces; wrapper/comment audit and paired GS/LS builds passed.

### Entry 0ZN - Batch CS
- Normalized English parameter names across 20 GS PlayersBes combat-bonus, inventory, equipment, resource-restore and rose-ranking wrappers.
- Preserved Chinese wrapper names, canonical targets, argument order and packet/protocol/data surfaces; paired builds passed.
- Preserved drop/event values and protocol/data surfaces; caller residue and collision audits completed.
### Entry 107 - Batch DN
- Removed 29 redundant generic workflow comments in GS NpcClass and World while retaining specific Vietnamese business comments and compatibility-wrapper markers.
- No implementation, symbol, packet/protocol, SQL/schema or Lua/API changes; paired GS/LS Debug|x86 verification follows.
### Entry 108 - Batch DO
- Documented 21 ConfigClass/EventTopClass compatibility properties with Vietnamese business comments and explicit `wrapper tương thích` markers.
- Preserved property names, backing fields, data shape and protocol/SQL/schema/Lua surfaces.
### Entry 109 - Batch DP
- Added 15 non-conflicting English canonical aliases in GS World for expedition, offline-play, bot and event configuration fields; 5 existing aliases were preserved.
- Kept Chinese fields and all existing data/protocol/SQL/schema/Lua surfaces unchanged; collision and mapping audit completed before build.
### Entry 110 - Batch DQ
- Added 21 non-conflicting English aliases in GS World for lucky-award, gameplay-toggle, active-event and channel-sync configuration fields; preserved one pre-existing alias.
- Preserved Chinese fields and configuration/protocol/data surfaces; collision and mapping audit completed before build.
### Entry 111 - Batch DR
- Added 20 English canonical aliases in GS World for runtime equipment, qigong, ranking, restriction, guild-war, wedding and promotion-map data.
- Preserved Chinese fields, collection types and protocol/SQL/schema/Lua surfaces; collision audit is being verified by paired build.
### Entry 112 - Batch DS
- Added 20 English aliases in GS World for promotion maps, event state, speed controls and server commands.
- Preserved Chinese fields and protocol/data surfaces; collision and mapping audit completed before build.
### Entry 113 - Batch DT
- Added 21 English canonical aliases in GS World for rebirth, PK-drop, weather, inventory and VIP notices.
- Preserved legacy fields, configuration keys and protocol/SQL/schema/Lua surfaces; collision audit completed before build.
### Entry 114 - Batch DU
- Added/refined Vietnamese business comments above 20 existing GS World English canonical aliases.
- Preserved implementations and all Chinese/configuration/protocol/data surfaces; comment placement audit completed before build.
### Entry 115 - Batch DV
- Documented 20 existing GS World English canonical aliases for gameplay restrictions, anti-cheat, event and administration settings.
- Preserved implementation and all compatibility/configuration/protocol/data surfaces; comment audit completed before build.
### Entry 116 - Batch DW
- Documented 20 GS World English canonical aliases for progression, quest, event and experience configuration.
- Preserved implementation and all Chinese/configuration/protocol/data surfaces; comment placement audit completed before build.
### Entry 117 - Batch DX
- Documented 22 GS World English canonical aliases for experience thresholds, timed-PK maps and offline hunting.
- Preserved implementation and all compatibility/configuration/protocol/data surfaces; comment audit completed before build.
### Entry 118 - Cross-server residue audit
- Audited remaining Chinese parameters in GS/LS connection, authentication, character and hand-off surfaces; no safe LoginServer batch of 20+ English public methods was found without touching protocol/data types.
- Preserved Chinese API, packet payload/opcode/length/read-write state, SQL/schema and Lua/reflection surfaces; avoided unrelated dirty files.
- Verification: GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 119 - Batch DZ
- Replaced 24 generic GS World comments with Vietnamese business comments for reward, event, configuration and legacy-wrapper methods.
- Preserved implementation, parameters, Chinese compatibility names, protocol/data, SQL/schema and Lua/reflection surfaces; audit found no generic comment remaining in the batch.
- Verification: `git diff --check` passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 120 - Batch EA
- Normalized business comments for 20+ GS faction-war methods and their Chinese compatibility wrappers.
- Preserved faction-war implementations, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces; no generic comment remains in the batch.
- Verification: wrapper/recursion/overload/collision audit passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 121 - Batch EB
- Added Vietnamese business comments for 20 LoginServer TCP transport methods covering startup, shutdown, send overloads, serialization, file transfer and disconnect cleanup.
- Preserved native socket ABI, overload behavior, packet bytes, protocol strings and all data/API surfaces.
- Verification: comment and overload audit passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 122 - Batch EC
- Added Vietnamese business comments for 20 LoginServer TCP query, serialization, listener and native callback methods.
- Preserved callback signatures, native ABI, socket framing, packet/protocol, SQL/schema and Lua/reflection surfaces.
- Verification: method adjacency/signature audit and `git diff --check` passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 123 - Batch ED
- Added/refined Vietnamese business comments for 20 GS mission and promotion handlers/wrappers.
- Preserved mission implementation, parameters, packet layout, Chinese compatibility entry points, SQL/schema and Lua/reflection surfaces.
- Verification: comment, wrapper-direction, overload/collision and recursion audit passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 124 - Batch EF
- Added Vietnamese business comments for 22 GS gameplay model constructors covering trade, skills, attacks, status effects and items.
- Preserved signatures, initialization behavior, packet/data layouts, SQL/schema and Lua/reflection surfaces.
- Verification: signature/comment audit and `git diff --check` passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
### Entry 125 - Batch EG
- Renamed 3 mixed GS `OpenClass` methods to English canonical names and migrated 4 internal callers.
- Kept all 3 Chinese compatibility wrappers; preserved random selection behavior, thresholds, item IDs and packet/data surfaces.
- Verification: old-name/caller, wrapper direction, collision and recursion audit passed; GS and LoginServer Debug|x86 builds passed with exit code 0.
- Process rule added: small batches are allowed only for complete, collision-free mappings; risky legacy batches require expanded mapping and audit.
### Entry 126 - CODEBASE_MAP foundation
- Created `CODEBASE_MAP.md` documenting GS/LS boundaries, project/build paths, CC99 transport ownership, session/hand-off mappings, canonical English members and protected protocol/data surfaces.
- Added the map as a hard pre-batch authority and documented the small-batch and legacy-risk audit rules.
### Entry 127 - Continuous objective audit
- Reviewed the handoff, rules, mapping, plan and tracking logs against the current GS/LS refactor objective.
- Corrected the stale handoff batch rule from 5-12 methods/50 callers to the current 20+ broad-batch target, while retaining the fully mapped smaller-batch exception.
- Confirmed mandatory Vietnamese comments, compatibility-wrapper direction, paired builds, four-document evidence, GitHub checkpoint verification and automatic next-batch continuation.
### Entry 128 - Mapping batch EH
- Mapped 20 LoginServer `World` English canonical members and corresponding Chinese compatibility surfaces covering registry, broadcasts, port notifications, kick/disconnect, multi-login and restrictions.
- No runtime rename was forced: protected Chinese config keys and protocol strings remain unchanged, and the mapped canonical APIs already serve internal English logic.
- Next batch remains focused on unmapped LoginServer/GS connection and hand-off residues with direct caller evidence.
### Entry 129 - Mapping batch EI
- Audited 20+ LoginServer `playerS` Chinese hand-off/session/attack-thread properties against their English canonical properties; no direct Chinese caller remains outside declarations/wrappers.
- Preserved command strings, configuration keys, packet state and native coupling; no runtime rename was forced without callers.
- Next focus: `SevConnClass` and `SockClient` legacy state properties cross-checked with GS `Connect` consumers.
### Entry 130 - Batch FI
- Added Vietnamese business comments to 20 LoginServer connection/session canonical members in `SevConnClass` and `SockClient`.
- Preserved wrappers, native ABI, frame length/payload handling, protocol strings and configuration keys.
- Verification follows with comment/protected-surface audit and paired GS/LoginServer Debug|x86 builds.
### Entry 131 - Batch FJ
- Added 20+ English canonical bridges in GS `Players.cs` for client login, hand-off, character lifecycle, position, timed-item and automatic-combat flows; Chinese wrappers now delegate one-way to English.
- Preserved `Core` bodies, overloads, packet payload/opcode/length/offset behavior, protocol strings, SQL/schema and Lua/reflection surfaces.
- Verification: mapping coverage, wrapper direction, recursion/collision audit and paired GS/LoginServer Debug|x86 builds passed.
### Entry 132 - Batch FK
- Renamed 20 Chinese parameter identifiers to English in GS couple, companion-item, robot movement, spring-reward, martial-honor and system-message workflows.
- Preserved CLR signatures, callers, packet constants/offsets/lengths, protocol strings and protected database/Lua/reflection surfaces.
- Verification: `git diff --check`, parameter residue audit and paired GS/LoginServer Debug|x86 builds passed.
### Entry 133 - Batch GK
- Renamed 20 Chinese GS hand-off locals to English in `CompleteConnectionLogin` and `HandleServerSwitchAccountLogin`, aligned with LoginServer session properties.
- Preserved method signatures, field ordering, status/protocol strings, SQL parameter names and packet constants/offsets/lengths.
- Verification: old-local residue audit, protected diff audit and paired GS/LoginServer Debug|x86 builds passed.
### Entry 143 - Batch GU
- Renamed 8 private GS implementations in `NpcClass.cs` and `LoaiVatPham.cs` to English canonical names for NPC death broadcast and item calculations; updated all internal callers.
- Added Vietnamese business comments above each renamed English method and preserved public Chinese compatibility APIs and protected surfaces.
- Verification: old-name/caller/recursion audit, `git diff --check` and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 144 - Batch GV
- Added `GetMapDropRateBonus` and `FindVillaName` English canonical coordinate methods with Vietnamese business comments; redirected GS drop/name callers.
- Preserved Chinese `wrapper tương thích` methods and all map, packet, SQL/schema, protocol, Lua and reflection surfaces.
- Verification: wrapper/caller/collision audit, `git diff --check` and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 145 - Protocol mapping checkpoint
- Mapped LoginServer-to-GS field order and dispatch for `用户登陆` and `用户换线登陆`; confirmed `HandleUserLogin` and `HandleUserServerSwitchLogin` receive the existing positional contract.
- Confirmed LoginServer switch/session/query methods use English canonical implementations with Chinese compatibility wrappers.
- Protected command strings, separators, indexes, packet/state surfaces and database/script contracts; no runtime code changed in this mapping checkpoint.
### Entry 146 - Hand-off sender branch audit
- Confirmed LoginServer `SockClient.cs` is the actual sender for `用户换线登陆` and has normal plus fallback branches with the same 14 post-command fields.
- Recorded fallback literals and GS `array[1]..array[14]` mapping; no command, field order, packet or state contract changed.
### Entry 134 - Batch GL
- Renamed 20+ GS `Players` event, reward, job, shop, pet, crafting and CDK parameter identifiers to English, including fixing all internal references in `制造物品` and job equipment conversion.
- Preserved method signatures, caller contracts, SQL/schema literals, packet constants/offsets/lengths, protocol strings, Lua/reflection surfaces and Chinese compatibility APIs.
- Verification: `git diff --check`, residue/compiler audit and paired GS/LoginServer `Debug|x86` builds passed; no build errors.
### Entry 135 - Batch GM
- Renamed 20+ GS `PlayersBes` parameters to English across couple-state, currency, martial-merit, team broadcast, voice-message and security-code workflows.
- Preserved overloads, caller behavior, packet constants/offsets/lengths, SQL/schema literals, protocol strings, Lua/reflection surfaces and Chinese APIs.
- Verification: `git diff --check`, old-parameter residue audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 140 - Batch GR
- Added 21 English canonical parameter names in GS `PlayersBes` for gemstone insertion, consumable use, ranking packet creation, ascension skill power and character-data update workflows.
- Preserved Chinese public methods, overloads, callers, packet constants/offsets/lengths, SQL/schema, protocol strings, Lua/reflection and native surfaces; kept isolated legacy aliases in long bodies.
- Verification: `git diff --check`, residue/compiler/protected-surface audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 141 - Batch GS
- Normalized 30+ parameters across GS player lifecycle/inventory and LoaiVatPham, NpcClass, coordinate and faction helper workflows.
- Preserved public Chinese method names, overloads, callers, packet constants/offsets/lengths, SQL/schema, protocol strings, Lua/reflection and native surfaces.
- Verification: `git diff --check`, compiler/protected-surface audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 142 - Batch GT
- Normalized 30+ parameters across GS summon/inventory helpers, `LoaiVatPham` attribute helpers and `NpcClass` dungeon-tier helpers.
- Preserved public Chinese methods, overloads, callers, packet constants/offsets/lengths, SQL/schema, protocol strings, Lua/reflection and native surfaces.
- Verification: `git diff --check`, residue/compiler/protected-surface audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 138 - Batch GP
- Renamed 21+ GS parameters across `World` party bonuses/system notices and `PlayersBes` item duplication, reward records, orb/pet/equipment attributes and element calculations.
- Preserved public Chinese method names, overloads, caller behavior, packet constants/offsets/lengths, SQL/schema, protocol strings and Lua/reflection surfaces; documented isolated aliases in long methods.
- Verification: `git diff --check`, compiler residue audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 139 - Batch GQ
- Removed 20+ Chinese alias occurrences from `PlayersBes` star-set and four-deity equipment calculations, using English canonical parameters directly.
- Preserved public names, overloads, callers, types, packet constants/offsets/lengths, SQL/schema, protocol strings and Lua/reflection surfaces.
- Verification: `git diff --check`, residue/collision audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 136 - Batch GN
- Renamed 25+ GS `PlayersBes` parameters to English across guild emblem, party/guild teleport prompts, countdown, mail notification/creation and item-description formatting.
- Preserved method names, overloads, caller behavior, packet constants/offsets/lengths, SQL/schema literals, protocol strings, Lua/reflection surfaces and legacy APIs.
- Verification: `git diff --check`, changed-method residue audit and paired GS/LoginServer `Debug|x86` builds passed.
### Entry 137 - Batch GO
- Renamed 22+ GS `World` parameters to English across enhancement probability, abnormal-status packet handling and global/faction broadcast wrappers.
- Preserved Chinese wrapper names, overloads, callers, packet constants/offsets/lengths, SQL/schema, protocol strings and Lua/reflection surfaces; retained isolated `强化概率` aliases for staged safety.
- Verification: `git diff --check`, old-parameter residue audit and paired GS/LoginServer `Debug|x86` builds passed.
# 2026-08-31 - DB contract parity audit

- Đã đối chiếu lớp DB của GS và LoginServer trước batch mới.
- Đã xác nhận `Player.cs` của LoginServer gọi `UpdateLoginIp` English canonical.
- Các API DB chỉ tồn tại ở GS được phân loại là GS-only, không đồng bộ giả sang LS.
- Chưa đổi mã trong checkpoint này; mục tiêu là khóa contract và tránh refactor sai phạm vi.

# 2026-08-31 - LoginServer World session audit

- Đã audit các wrapper session/handoff/query/kick trong `World.cs` của LoginServer.
- Đã xác nhận hướng gọi là Chinese wrapper -> English canonical, không có recursion ngược.
- Các entry point timer/packet/protocol được giữ nguyên để bảo toàn dispatch runtime.

# 2026-08-31 - Next batch identified

- Đã xác định cụm GS `World.cs` hơn 20 method cấu hình, ranking và event có English entry point nhưng một số implementation còn tên Chinese.
- Chưa đổi mã trong lượt khoanh vùng này; cần tạo core English và wrapper Chinese tương thích theo từng cặp để tránh hỏng khởi tạo server.

# 2026-08-31 - World configuration batch

- Đã đổi 12 implementation cấu hình/ranking GS sang English `Core`.
- Đã thêm 12 Chinese compatibility wrapper, tổng 24 method surface.
- Audit hướng gọi: English public -> English core; Chinese wrapper -> English public; không recursion.
- GS và LoginServer `Debug|x86` build thành công.

2026-08-31: completed project-wide `x`-for-`R/r` corruption audit against clean GS/LS references; restored 154 unique token mappings (1,148 references) across 69 GS files, retained ambiguous compatibility bridges, fixed config-key corruption through marker 900, and passed GS plus LoginServer canonical Debug|AnyCPU builds and GS startup smoke test.
2026-08-31: replaced LoginServer's painted log pixels with a copyable read-only colored text view, added copy/select-all commands and synchronized log snapshots; LoginServer Debug|AnyCPU build and listener startup passed.

2026-08-31: renamed eight private GS World lifecycle/timer helpers with Vietnamese business comments; preserved timer intervals and callback wiring; GS and LoginServer Debug|x86 builds passed.

2026-08-31: renamed eight private identifiers across the Fumo Cave and Ice Palace instance workflows; preserved party membership and monster/map behavior; GS build passed and LoginServer verification follows.

2026-08-31: migrated the wedding movement helper to English implementation with a one-way Chinese compatibility wrapper; GS and LoginServer Debug|x86 builds passed.

2026-08-31: renamed three private Wedding ceremony state identifiers and updated all internal callers; preserved venue literals, timer behavior and public property compatibility; paired builds passed.

2026-08-31: added English semantic parameters to three GS party core operations with preserved legacy aliases; GS and LoginServer Debug|x86 builds passed.

2026-08-31: aligned add-member internal variable references to English naming; GS and LoginServer Debug|x86 builds passed.

2026-08-31: aligned the party-removal core parameter and internal references to English naming; fixed one compiler-detected residue; GS and LoginServer Debug|x86 builds passed.

2026-08-31: aligned party leadership and Fangtian bonus locals to English semantic names; Chinese wrappers and status keys preserved; GS and LoginServer Debug|x86 builds passed.

2026-08-31: normalized Taiji and special party-bonus locals to English semantic names; residue audit passed and GS/LoginServer Debug|x86 builds passed.

2026-08-31: audited LoginServer Player/playerS/NetState session surfaces; Chinese symbols in scope are compatibility or packet-bound, so no unsafe rename was made.

2026-08-31: added English canonical backing fields for GS party offline-member tracking and validation count; Chinese accessors preserved; paired builds passed.

2026-08-31: migrated party disposal and offline-member validation callers to English state/locals; packet constants and offsets preserved; GS and LoginServer Debug|x86 builds passed.

2026-08-31: normalized automatic party timer member and status locals; preserved status ID, packet bytes/offsets and Chinese API calls; paired builds passed.

2026-08-31: normalized secondary party timer stale/disconnected member locals; preserved IDs, removal flow and protocol surfaces; paired builds passed.

2026-08-31: audited LoginServer SockClient frame/session hand-off; English implementations and one-way wrapper direction verified; wire command strings and payload ordering unchanged.

2026-08-31: renamed seven GS PlayersBes private backing fields for pet/wedding/special-party state; public accessors and types preserved; paired builds passed.

2026-08-31: renamed ten GS PlayersBes equipment/necklace backing fields through getter/setter pairs; one unrelated Chinese hit-rate field remains for the next mapped batch; paired builds passed.

2026-08-31: renamed eleven GS PlayersBes equipment combat/stat backing fields; old-name audit and type/accessor checks passed; paired builds passed.

2026-08-31: renamed twelve indexed GS PlayersBes equipment Chi backing fields; index mapping, residue and accessor audits passed; paired builds passed.

2026-08-31: renamed fifteen additional GS HP/MP/experience/reduction backing declarations; reused existing compatibility accessors after duplicate audit; paired builds passed.

2026-08-31: added fifteen English canonical GS ascension skill backing fields with one-way Chinese compatibility accessors; skill values and types preserved; paired builds passed.

2026-08-31: added fifteen English canonical tiered ascension skill backing fields with Chinese compatibility accessors; duplicate/residue audit and paired builds passed.

2026-08-31: added fifteen English canonical ascension tier 3-5 backing fields with compatibility accessors; duplicate/residue audit and paired builds passed.

2026-08-31: added fifteen English canonical remaining ascension tier 1-5 backing fields with compatibility accessors; duplicate/residue audit and paired builds passed.

2026-08-31: added thirteen English canonical remaining tier-5/equipment-stat backing fields with compatibility accessors; build and collision audit passed.

2026-08-31: added thirteen English canonical remaining tier-5/stat backing fields with compatibility accessors; duplicate/residue audit and paired builds passed.

2026-08-31: added eleven English canonical character/equipment effect backing fields with compatibility accessors; numeric type/direction audit and paired builds passed.

2026-08-31: normalized five private `PlayersBes` equipment display helpers and parsing identifiers to English; display literals, packet data and behavior preserved; GS/LoginServer Debug|x86 passed.

2026-08-31: normalized six private GS dungeon and cumulative-recharge lookup helpers to English implementations with one-way Chinese compatibility wrappers; paired Debug|x86 builds passed.

2026-08-31: normalized five GS item/NPC utility helpers to English canonical implementations; retained required Chinese wrappers, preserved item codes and packet literals; paired Debug|x86 builds passed.

2026-08-31: normalized 20+ GS DB wrapper/notification parameter identifiers to English; protected SQL, table/column names, email literals and behavior; paired Debug|x86 builds passed.

2026-08-31: added fifteen English canonical HP/MP/experience backing fields with private Chinese compatibility accessors; GS and LoginServer Debug|x86 builds passed.

## Batch 2026-08-31: LoginServer socket/session state

- Chuẩn hóa identifier nội bộ của `NetState`, `WGSockClient`, `SockClient`.
- Giữ nguyên Send/framing API, wrapper `发送`, callback và wire protocol.
- Audit residue/protected surface và build hai server thành công.

## Batch 2026-08-31: GS item-sale and item-attribute model state

- Chuẩn hóa 22 private backing fields trong `ItemSellClass` và `Itimesx`.
- Giữ nguyên public item/DB properties và semantics thuộc tính vật phẩm.
- Audit và build GS/LoginServer `Debug|x86` thành công.

## Batch 2026-08-31: GS item/status backing state

- Chuẩn hóa 20 private backing identifiers trong các model item/status.
- Giữ nguyên public API, Chinese wrapper, packet shape và timer contract.
- Audit và build GS/LoginServer thành công.

## Batch 2026-08-31: GS status-effect parameter normalization

- Chuẩn hóa tham số effect/player trong ba status class.
- Audit sửa các substring residue nhưng giữ nguyên public/wrapper/protocol surface.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS PVP and boss-siege lifecycle state

- Chuẩn hóa 20 private timer/player/event state trong `EvePVPClass` và `boss攻城`.
- Audit substring collision đã sửa một residue; giữ nguyên handler/wrapper và gameplay protocol.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS instance map/NPC helper methods

- Đổi sáu helper private Chinese lấy map/NPC phó bản sang English.
- Thêm comment nghiệp vụ tiếng Việt ngay trên từng method; caller audit và hai build thành công.

## Batch 2026-08-31: LoginServer session model state

- Chuẩn hóa private session/account/connection state trong `KillClass` và `playerS`.
- Giữ nguyên public property, Chinese compatibility wrapper và hand-off identifiers.
- Audit và build GS/LoginServer thành công.

## Batch 2026-08-31: LoginServer World configuration/session backing state

- Chuẩn hóa 25 private backing identifiers trong `World.cs`.
- Giữ nguyên config keys, public properties, defaults, routing session và protocol values.
- Audit residue/caller/type và build GS/LoginServer `Debug|x86` thành công.

## Batch 2026-08-31: paired configuration backing state

- Chuẩn hóa 20 private config backing fields ở LoginServer `World` và GS `ConfigClass`.
- Giữ nguyên config keys, public properties, default values và cross-server behavior.
- Audit và build hai server thành công.

## Batch 2026-08-31: GS NPC death-reward locals

- Chuẩn hóa tên tham số/biến trung gian trong luồng quest drop, death và reward.
- Giữ nguyên public methods, wrapper Chinese, overload, packet path và tính toán nghiệp vụ.

## Batch 2026-08-31: GS NPC attribute backing state

- Chuẩn hóa 20 private backing fields trong `NpcClass`.
- Giữ nguyên public `Max_xxjh_HP`, `FLD_SFYJ`, tọa độ và property DB-facing sau compiler audit.
- GS và LoginServer `Debug|x86` build thành công.
- Audit và build GS/LoginServer thành công.

## Batch 2026-08-31: GS drop model and LoginServer BBD listener state

- Chuẩn hóa 25 private identifiers ở `DropClass` và `BbdServer`.
- Giữ nguyên FLD/public DB mapping, socket lifecycle, command và protocol surface.
- Audit residue/caller/type hoàn tất; hai build `Debug|x86` thành công.

## Batch 2026-08-31: LoginServer connection worker state

- Chuẩn hóa hơn 20 identifier nội bộ trong `AtServerConnect`, `ATSockClient`, `BbcServer`.
- Giữ nguyên callback public/wrapper, socket lifecycle, command và wire protocol.
- Audit và build GS/LoginServer `Debug|x86` thành công.

## Batch 2026-08-31: GS NPC state backing fields

- Chuẩn hóa 19 private state trong `NpcClass`.
- Compiler audit buộc giữ nguyên public field `templayer`; các state private còn lại đã đổi an toàn.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS drop API parameter normalization

- Chuẩn hóa tham số viết tắt trong các method drop sang tên English rõ nghiệp vụ.
- Giữ nguyên overload, wrapper Chinese, FLD mapping và logic drop; hai build thành công.

## Batch 2026-08-31: GS faction-event lifecycle state

- Chuẩn hóa private state và locals tính thời gian/kết quả trong `EventClass`.
- Giữ nguyên method public, Chinese wrapper, timer subscription và dữ liệu nghiệp vụ.
- Audit residue/collision/event mapping hoàn tất; GS và LoginServer build thành công.

## Batch 2026-08-31: GS lottery and boss event state

- Chuẩn hóa 20 private identifiers trong `ChouJiangClass` và `BossClass` sang English.
- Giữ nguyên `FLD_*`, timer/event handler, dữ liệu phần thưởng và Chinese compatibility wrapper.
- Audit residue/collision/event reference hoàn tất; build đôi đang xác minh.

## Batch 2026-08-31: LoginServer server models and GS reroll rule state

- Chuẩn hóa 22 private backing identifiers ở LoginServer và GS.
- Giữ nguyên server-list/hand-off properties, DB mapping, lock semantics và protected surfaces.
- Audit residue/caller/type hoàn tất; GS và LoginServer `Debug|x86` build thành công.

## Next batch: LoginServer gateway/session and GS event state

- Đã chọn phạm vi tiếp theo để tiếp tục tự động: `WGHandler`, `ThreadParameter`, `EventClass`.

## Batch 2026-08-31: LoginServer gateway frame/session locals

- Chuẩn hóa state, locals phân tích frame và parameters của `WGHandler`/`ThreadParameter`.
- Giữ nguyên AA66, command, payload, public API và hand-off; audit đã sửa 2 residue.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS ranking model state

- Đổi 19 private backing identifiers trong `GuildRanking` và `EventTopClass` sang English rõ nghĩa.
- Giữ nguyên property public, Chinese compatibility wrapper, dữ liệu xếp hạng và protocol surface.
- Audit residue/collision/wrapper direction hoàn tất; build cặp sẽ được ghi nhận sau bước xác minh.
2026-08-31: renamed GS arena/battle-royale reward backing fields; public properties, legacy wrappers and reward mapping unchanged; paired build pending.
2026-08-31: renamed GS cumulative-recharge reward backing fields; thresholds, properties, wrappers and database mapping unchanged; paired build pending.
2026-08-31: renamed GS bot-level/level reward backing fields; properties, legacy type wrapper and reward mapping unchanged; paired build pending.
2026-08-31: renamed GS first-drop/stage reward backing fields; properties, reward slots and item mapping unchanged; paired build pending.
2026-08-31: renamed LoginServer SevConnClass session backing fields; public properties, wrappers and hand-off values unchanged; paired build pending.
2026-08-31: renamed LoginServer AT attack worker locals across physical/magic handlers; delegate/protocol offsets and payload length unchanged; paired build pending.
2026-08-31: renamed LoginServer AT frame parser locals; markers, lengths, offsets and payload bytes unchanged; paired build pending.
2026-08-31: renamed LoginServer AT dispatch ThreadParameter locals across physical/magic variants; worker mapping and payload unchanged; paired build pending.
2026-08-31: renamed LoginServer AT player lookup locals; ID offset/length, lookup key and wrapper delegation unchanged; paired build pending.
2026-08-31: renamed LoginServer AT attack selector local; selector offset, cases and worker mapping unchanged; paired build pending.
2026-08-31: renamed LoginServer AT sender private state; handshake command parsing and setup lifecycle unchanged; paired build pending.
2026-08-31: renamed private LoginServer `playerS` magic-monster worker fields for variants 1-2; public/session/protocol surface unchanged; paired build pending.
2026-08-31: renamed private LoginServer `playerS` magic variants 3-4 and physical variant 1 worker fields; public/session/protocol surface unchanged; paired build pending.
2026-08-31: renamed private LoginServer base magic worker fields; public/session/protocol surface unchanged; paired build pending.
2026-08-31: renamed LoginServer Player packet-dispatcher locals; opcode, offsets, dispatch order and payload unchanged; paired build pending.
2026-08-31: renamed LoginServer account-auth packet locals; response header, offsets, messages and session behavior unchanged; LoginServer build pass, GS build pending.
2026-08-31: renamed LoginServer server-selection packet locals; indexes, response layout and hand-off fields unchanged; paired build pending.
2026-08-31: clarified LoginServer server-list packet locals and line builder parameters; packet layout/status/lengths unchanged; paired build pending.
2026-08-31: clarified LoginServer region packet builder locals; line cap, ordering, headers and payload unchanged; paired build pending.
2026-08-31: renamed LoginServer `playerS` physical attack thread/starter backing fields; public properties and lifecycle preserved; paired builds passed.
2026-08-31: renamed GS async callback parameters `ar` to `asyncResult`; socket receive/send completion behavior preserved; paired builds passed.
2026-08-31: normalized GS user-kick session local `players` to `targetPlayer`; cleanup counters, logout and LS sync preserved; paired builds passed.
2026-08-31: renamed LoginServer `World` config/data loop indices to `regionIndex` and `rowIndex`; SQL/config surfaces unchanged; paired builds passed.
2026-08-31: renamed LoginServer node-address locals in `World.SetConfig4` and `IpToInt`; config/byte layout and session setup preserved; paired builds passed.
2026-08-31: renamed LoginServer framed-send parameters to `payloadBytes`/`payloadLength` in English method and Chinese wrapper; transport behavior preserved; paired builds passed.
2026-08-31: renamed GS private hex conversion loop index `i` to `hexByteIndex`; byte conversion and transport behavior preserved; paired builds passed.
2026-08-31: renamed GS parser/kick locals to descriptive player identifiers; lookup, cleanup and LoginServer synchronization preserved; paired builds passed.
2026-08-31: renamed GS duplicate-login parse result `result` to `duplicateServerId`; routing and LS command mapping preserved; paired builds passed.
2026-08-31: renamed LoginServer `NetState` packet locals to `receivedPacket`/`opcodeBytes`; opcode read and payload dispatch preserved; paired builds passed.
2026-08-31: renamed LoginServer `NetState.IpToInt` locals to descriptive English names; IPv4 parsing and network conversion preserved; paired builds passed.
2026-08-31: renamed GS frame transport parameters to `packetData`/`packetLength`; CC99 parsing and command dispatch preserved; paired builds passed.
2026-08-31: renamed private LoginServer message-model backing fields in `狮子吼Class.cs`/`TxtClass.cs`; public properties and Chinese compatibility wrappers preserved; paired builds passed.
2026-08-31: normalized GS Connect broadcast locals for shout/drop/line/couple/PK/box/lottery/announcement; packet strings and wrappers preserved; paired builds passed.
2026-08-31: renamed LoginServer `playerS` hand-off backing fields for timers, account, source server, switch state and packet flag; public wrappers/payload preserved; paired builds passed.
2026-08-31: normalized LoginServer `SockClient` frame/command parser locals; CC99 framing, offsets, command literals and payload order preserved; paired builds passed.
2026-08-31: migrated a large dispatcher subset from generic `array` reads to canonical `commandFields`; auth/broadcast/kick payload indexes and command literals preserved; paired builds passed.
2026-08-31: renamed LoginServer dispatcher loop indices `l`/`k` to `fieldIndex`/`serverIndex`; iteration and payload behavior preserved; paired builds passed.
2026-08-31: migrated hand-off notification/login dispatcher reads to `commandFields`; command literals, fallback endpoints and field order preserved; paired builds passed.
2026-08-31: migrated LoginServer kick/disconnect dispatcher reads to `commandFields`; player ID positions, literals and disconnect behavior preserved; paired builds passed.
2026-08-31: migrated additional LoginServer hand-off session/account registry reads to `commandFields`; locks, fallback routing and payload indexes preserved; paired builds passed.
2026-08-31: migrated remaining LoginServer switch/login session reads to `commandFields`; account/world/server/IP mapping and queue behavior preserved; paired builds passed.
2026-08-31: migrated LoginServer logout/configuration/message/offline/character-lookup field reads to `commandFields`; literals and routing behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer StartTV and framed-send locals; operation code, CC99 framing, lengths and offsets preserved; paired builds passed.
2026-08-31: renamed LoginServer `SockClient` close-session parameter `connId` to `connectionId`; registry and wrapper behavior preserved; paired builds passed.
2026-08-31: introduced GS `Connect.commandFields` and migrated auth/config/kick/shout dispatcher reads; protocol mapping preserved; paired builds passed.
2026-08-31: migrated additional GS broadcast/chat/faction/session dispatcher reads to `commandFields`; event literals and payload positions preserved; paired builds passed.
2026-08-31: removed remaining GS `Connect` dispatcher `array` alias; all reads use `commandFields`; paired builds passed after fixing one missed remove-event reference.
2026-08-31: removed the final LoginServer `SockClient` dispatcher `array` alias; all command branches use `commandFields`; paired builds passed.
2026-08-31: renamed LoginServer private listener lifecycle field `m_Disposed` to `isDisposed`; constructor/Stop/Dispose references audited and paired builds passed.
2026-08-31: renamed GS private receive alias `mBuffer` to `receiveQueue`; public buffer compatibility, lock scope, queue operations and packet processing preserved; paired builds passed.
2026-08-31: normalized LoginServer `AtServerConnect` decryption/callback locals; key indexing, packet contents, callback flow, socket operations and offsets preserved; paired builds passed.
2026-08-31: renamed LoginServer AT setup endpoint local `remoteEP` to `gameServerEndpoint`; address/port, callback and AT protocol behavior preserved; paired builds passed.
2026-08-31: renamed private LoginServer AT socket `listenSocket` to `connectionSocket`; socket options, callbacks, endpoint, reconnect and transport behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer listener helper parameters and IPv4 locals to English names; disconnect logging, callback registration and conversion behavior preserved; paired builds passed.
2026-08-31: renamed LoginServer `AtServerConnect.Send` buffer parameter to `payloadBytes`; native byte count, callback dispatch and AT transport preserved; paired builds passed.
2026-08-31: renamed LoginServer listener native callback parameters to `clientHandle` and `nativeBufferPointer`; delegate types, native copy, IDs and packet lengths preserved; paired builds passed.
2026-08-31: renamed LoginServer AT decrypt/timer callback parameters to `encryptedPacket`, `timerSource` and `elapsedEventArgs`; XOR, key indexing, timer registration and transport preserved; paired builds passed.
2026-08-31: renamed LoginServer `AtServerConnect.Send` length parameter to `payloadLength`; native send length, packet bytes, callback and AT transport preserved; paired builds passed.
2026-08-31: renamed LoginServer AT `Setup`/`Sestup` port parameters to `serverPort`; endpoint construction, retry forwarding, handshake payloads and transport preserved; paired builds passed.
2026-08-31: normalized LoginServer `Listener.OnAccept` connection locals; IP-ban limits, native extra registration, disconnect ordering and client protocol behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer listener receive/send locals to `sentBytes`, `payloadLength` and `packetBuffer`; native copy length, dispatch, return codes and GS receive behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer `Listener.OnClose` locals to `closeStep`, `userId`, `registeredPlayer` and `socketOperation`; logout matching, extra removal, diagnostics and disconnect behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer listener constructor/start and client initialization parameters to English names; port, native ID, registration and lifecycle behavior preserved; paired builds passed.
2026-08-31: normalized LoginServer `Listener.WorldIdd` allocation locals; scan ranges, routing lookup conditions and allocated world ID behavior preserved; paired builds passed.
2026-08-31: renamed private LoginServer `WorldIdd` to `AllocateWorldId`, added Vietnamese business comment, and normalized IPv4 locals; allocation/routing behavior preserved; paired builds passed.
2026-08-31: renamed LoginServer private AT fields to `authenticationPort` and `connectionRetryTimer`; fixed remaining port log reference after compiler audit; paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed GS `NetState` encryption-loop and `SendPacket` framing locals; XOR order, key indexing, markers, offsets, lengths and send behavior preserved; paired builds passed.
2026-08-31: renamed private GS `SendFullPakct` to `SendFullPacketFramedCore`, added Vietnamese business comment, and audited all three callers; wrappers, native send and framing preserved; paired builds passed.
2026-08-31: aligned GS packet API parameters across multi/single send paths; method names, wrappers, markers, offsets, lengths and protocol payloads preserved; paired builds passed.
2026-08-31: renamed GS receive/logout callback parameters to `networkState` and `socketOperation`; Listener caller, wrapper forwarding, signatures and disconnect behavior preserved; paired builds passed.
2026-08-31: normalized GS `NetState` constructor, timer callback and V22 packet parameters; callback registration, native send, signatures and protocol payloads preserved; paired builds passed.
2026-08-31: renamed GS `NetState.Send` input/copy locals to `inputPacket`, `copyIndex` and `fallbackIndex`; normal/fallback framing, offsets, markers and native send preserved; paired builds passed.
2026-08-31: normalized GS disconnect collection locals to `connectedCharacter` and `registeredState` in offline/socket logout flows; keys, removals, cleanup ordering and LS interoperability preserved; paired builds passed.
2026-08-31: renamed GS `NetState` private player/account backing fields to `playerInstance` and `boundAccountValue`; public accessors, offline/logout flows and session behavior preserved; paired builds passed.
2026-08-31: renamed all LoginServer `DispatchReceivedCommand` status-code locals from `num` to `commandCode`; numeric mapping 1-46, command strings, packet fields and GS compatibility preserved; paired GS/LS Debug|x86 builds pending verification.
2026-08-31: renamed private LoginServer `WGSockClient` state `dataReceive`/`disposed` to `receiveBuffer`/`isDisposed`; callbacks, public APIs, framing markers, lengths and gateway behavior preserved; paired GS/LS Debug|x86 passed.
2026-08-31: normalized LoginServer `WGSockClient` receive/send locals to `receivedLength`, `responsePacket`, `messageBytes`, `framedPacket` and `payloadCopy`; framing, lengths, callbacks, overloads and payload behavior preserved; paired GS/LS Debug|x86 passed.
2026-08-31: renamed LoginServer `WGSockClient` callback parameters `ar` to `asyncResult` and text parameter `str` to `messageText`; delegate flow, overloads, encoding and packet behavior preserved; paired GS/LS Debug|x86 passed.
2026-08-31: renamed LoginServer `WGSockClient` payload parameters to `payloadBytes`, `payloadChars`, `payloadLength` and `payloadOffset`; overloads, copy offsets, framing, callbacks and protocol preserved; paired GS/LS Debug|x86 passed.
2026-08-31: renamed LoginServer `WGSockClient` private removal callback and constructor parameters to `removeGatewayClient`, `acceptedSocket` and `removeClientCallback`; public socket surface, delegate, disposal timing and behavior preserved; paired GS/LS Debug|x86 passed.
2026-08-31: normalized LoginServer `NetState.cs` IP/world/send/packet locals to English business names; world routing, native send pointer/length, packet dispatch and compatibility members preserved; paired GS/LS Debug|x86 passed.
2026-08-31: renamed LoginServer `NetState` internal fields to English canonical names and retained `Ljtime` as a documented compatibility bridge for `Listener.cs`; paired GS/LS Debug|x86 passed.
2026-08-31: cross-checked GS `NetState` before finalizing LoginServer canonical field batch; protocol-facing GS fields were protected from mechanical renaming, and paired Debug|x86 builds passed.
2026-08-31: renamed GS `NetState.InList` private lookup locals to `worldId` and `registeredState`; dictionary keying and protocol-facing members preserved; paired GS/LS Debug|x86 builds passed with existing warnings.
2026-08-31: normalized GS `NetState` receive-frame parser locals to English names; marker bytes, offsets, lengths, encryption, logging and dispatch preserved; paired GS/LS Debug|x86 builds passed with existing warnings.
2026-08-31: normalized GS `NetState` multi/single packet send locals to `payloadLength`, `payloadPacket` and `framedPacket`; markers, offsets, lengths, encryption mode and send order preserved; paired builds passed.
2026-08-31: normalized GS `NetState.Send`/`SendFullPakct` full-framing locals and parameters; special offsets, marker values, fallback lengths, native send and packet order preserved; paired builds passed.
2026-08-31: renamed GS offline-session disposal diagnostics to `connectionNumber`, `disposeStep` and `connectionText`; cleanup order, logout flow, world registration and diagnostic values preserved; paired builds passed.
2026-08-31: renamed GS `HandleSocketLogout` diagnostics to `disconnectStep`, `connectionNumber` and `connectionText`; guards, cleanup order, logout flow, world registration and step values preserved; paired builds passed.

### 2026-08-31 - GS RecheckUserLogins normalization

- Chuẩn hóa 18 local/state reference trong `RecheckUserLogins`.
- Đối chiếu đủ 15 vị trí field, delimiter, command `复查用户登陆`, GC và wrapper; payload không đổi.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS global-event recipient normalization

- Chuẩn hóa các `value3` còn lại thành `connectedPlayer` trong nhánh `全线公告`.
- Giữ nguyên event conditions, player updates, command fields và activity state.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer encrypted command-context normalization

- Đổi raw decoded command text `@string` thành `encryptedText`.
- Giữ nguyên decrypt input, split fields, command mapping và error behavior.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS async callback normalization

- Đổi tham số callback `ar` thành `asyncResult` trong connect/send completion.
- Giữ nguyên delegate type, socket completion và native transport contract.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer framed-send pointer normalization

- Đổi native pointer fixed-buffer thành `packetPointer`.
- Giữ nguyên buffer, length, offset, native send ABI và wrapper.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS connect callback normalization

- Đặt tên context socket callback là `connectedSocket`.
- Giữ nguyên async connect completion, command endpoint/session và receive startup.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer character-query normalization

- Đổi local `item2` thành `registeredPlayer` trong nhánh `查人物`.
- Giữ nguyên name matching, delimiter `;`, command và response payload.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer PVP callback normalization

- Chuẩn hóa `pvpFields`, `existingScore`, `rankingEntry` trong dispatch PVP.
- Giữ nguyên ordering, giới hạn 20 entry, parsing score và command `PVP` gửi ra.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer command-context normalization

- Đổi command context giải mã `text` thành `commandText` trong dispatch logs/callbacks.
- Giữ nguyên field array, command literals, status codes, callback mapping và compatibility.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer connection backing-field normalization

- Chuẩn hóa `isDisposed`, `serverId`, `maxOnlinePlayers`, `isRunning`.
- Giữ nguyên public property, wrapper, server identity và lifecycle.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer registry helper normalization

- Chuẩn hóa `InList` thành `nativeConnectionId` và `registeredClient`.
- Giữ nguyên registry identity, caller và socket compatibility contract.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer private session-field normalization

- Đổi private `SevConn`/`ServerInfo` thành `connectionSession`/`serverInfo`.
- Giữ nguyên public compatibility properties, native identity, queueing và disposal.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS reconnect state normalization

- Đổi timer retry thành `connectionRetryTimer`, endpoint thành `loginServerEndpoint`.
- Giữ nguyên interval 5 giây, IP/port config, callback, lifecycle và shutdown.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS connection socket normalization

- Đổi private field `listenSocket` thành `connectionSocket` trong toàn bộ lifecycle socket GS.
- Kiểm tra đủ tham chiếu; giữ nguyên setup/connect/receive/send/shutdown/close/callback.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS receive buffer normalization

- Đổi field private `dataxeceive` thành `receiveBuffer`.
- Giữ nguyên size 102400, async socket, parser input và connection state.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer hand-off registry lock normalization

- Đổi lock reference generated thành `playerRegistryLock` trong fallback hand-off.
- Giữ nguyên identity `Players`/`PlayersTemp`, Monitor enter/exit và protocol behavior.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer invalid-frame log normalization

- Đổi biến text chẩn đoán frame lỗi thành `invalidFrameText`.
- Giữ nguyên raw bytes, log path, parser behavior và protected protocol surface.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer connection-source normalization

- Chuẩn hóa `addressParts` và `lineServer` trong `IsFromGameServer`.
- Giữ nguyên loopback/private-IP checks, matching server-list và validation connection.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS socket receive/send normalization

- Đồng bộ local socket GS: `receivedLength`, `messageBytes`, `framedPacket`.
- Giữ nguyên CC99, length, offset +6, async socket và callback routing.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS hex helper normalization

- Đổi output buffer của `StringToHexBytes` thành `hexBytes`.
- Giữ nguyên substring boundary, byte values, packet length và callers.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS hand-off configuration and restriction normalization

- Chuẩn hóa `targetPlayer`, `restrictedPlayer`, `configurationPacket` trong callback GS.
- Giữ nguyên item checks, config/command, packet offset, công thức hạn chế và routing.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS voice/faction callback normalization

- Chuẩn hóa local target session của hàng đợi voice và faction payload.
- Giữ nguyên command, field, byte payload, length và routing.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer frame parser alignment

- Đồng bộ `ProcessReceivedFrames` với GS bằng `frameOffset` và `lengthBytes`.
- Giữ nguyên marker CC99, length, offset +6, multi-frame và dispatch.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS frame parser normalization

- Đồng bộ tên local parser GS với LoginServer: `frameOffset`, `lengthBytes`, `frameLength`, `framePayload`.
- Giữ nguyên marker CC99, length, offset +6, multi-frame và dispatch.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS dispatch player-reference normalization

- Chuẩn hóa biến player trong ba nhánh `查人物`, `PVP`, `获取服务器列表`.
- Giữ nguyên field index, command string, update semantics và English/wrapper mapping.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer server-list callback normalization

- Chuẩn hóa IP yêu cầu, cờ match, line server và message builder trong `获取服务器列表`.
- Giữ nguyên command, thứ tự server/line, field values, trim và caller.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer configuration and duplicate-session normalization

- Chuẩn hóa biến vùng/line, seed, IPv4, node buffer và duplicate-session.
- Đối chiếu giữ nguyên key cấu hình Chinese, SQL, offset node packet, hành vi recheck và kick.
- GS và LoginServer `Debug|x86` đều build pass; chỉ còn các cảnh báo CS0219 đã biết ở `Player.cs`.

### 2026-08-31 - GS dispatch context normalization

- Đổi biến ngữ cảnh log của `DispatchReceivedData` sang `commandText`.
- Không đổi mảng field payload, command string, opcode/length hoặc handler mapping.
- Build GS và LoginServer `Debug|x86` pass.

### 2026-08-31 - GS/LoginServer disconnect normalization

- Chuẩn hóa biến kết nối server, player đích và registration trong luồng kick/disconnect hai phía.
- Giữ nguyên command Chinese, wrapper, dispose session và định tuyến server/world.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer connection lookup normalization

- Đổi biến lookup native connection thành `serverClient`.
- Giữ nguyên identity kết nối, routing server-list, command fields và wrapper.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS broadcast template normalization

- Chuẩn hóa local template/style trong sáu method broadcast GS.
- Giữ nguyên index cấu hình, payload thông báo, routing và wrapper Chinese.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - GS broadcast recipient normalization

- Chuẩn hóa biến người nhận trong luồng broadcast và global announcement của GS.
- Giữ nguyên nội dung thông báo, type ID, wrapper Chinese và routing caller.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - Login callback and duplicate-session normalization

- Đổi biến session đăng nhập trùng ở GS thành `duplicateSession`.
- Giữ nguyên chữ ký callback LoginServer, server ID, command, kick flow và wrapper.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - Login/logout routing normalization

- Chuẩn hóa lookup active session ở LoginServer và target world ở GS cho callback login/hand-off.
- Đối chiếu caller/overload, giữ nguyên field index, server ID, command và wrapper.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer logout transport normalization

- Chuẩn hóa biến text bytes và framed packet trong `SendText`/`SendFramedPacket`.
- Giữ nguyên CC99 framing, độ dài, offset payload, native send và Chinese wrappers.
- GS và LoginServer `Debug|x86` build pass.

### 2026-08-31 - LoginServer session-switch local normalization

- Chuẩn hóa biến nội bộ trong `NotifyPlayerServerSwitch`, `CompletePlayerServerSwitch`, `ProcessDisposedQueue` và `RegisterLoggedInPlayer`.
- Kiểm tra wrapper Chinese vẫn một chiều gọi English canonical; không sửa return code, giới hạn queue, bảng session/account hoặc hand-off.
- GS build pass; LoginServer build pass với 2 cảnh báo CS0219 cũ trong `Player.cs`.
2026-08-31: renamed 20+ LoginServer broadcast-loop locals in `SockClient.cs`; command strings and forwarded fields unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer frame-parser/PVP locals to English role names; CC99 framing, length calculation and PVP fields unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed complete LoginServer `复查用户登陆` local arrays to `recheckEntries`/`entryFields`; positional mapping and session fields unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer recheck collection/index/existing-player locals to English role names; field indexes, session assignments and GS mapping unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer character-query local arrays and accumulator to English role names; `查人物` command and response payload unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer offline-training/server-port locals to English role names; commands, config values and line behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `World.RecheckUserLogins` registry locals to English role names; SQL, duplicate-session handling and server IDs unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer config registry locals to English role names; INI keys, indexes, server IDs and registry behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer network/multi-login queue locals to English role names; limits, SQL/account state, kick behavior and routing unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer multi-login matching and broadcast server-client locals; counting, queues, command strings and payloads unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `BuildLinePacket` locals to English role names; packet offsets, lengths, status values and wrapper behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `BuildRegionPacket` locals to English role names; packet order, offsets, lengths, server indexes and wrapper behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `HandleServerListRequest` locals to English role names; opcode 23, offsets, lengths, ordering and wrapper behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `HandleServerSelection` local buffers/state to English role names; selection packet offsets, lengths, messages and hand-off fields unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `HandleVersionVerification` locals to English role names; fixed response hex payload and send behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer `SetMsg` packet locals to English role names; header, offsets, lengths and callers unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer registry lookup/kick/online-count/disconnect locals to English business names; public APIs and session/server identity behavior unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed LoginServer queued-login whitelist/duplicate-account locals; multi-login rules, kick behavior, SQL/account state and `用户登陆` command unchanged, paired GS/LS Debug|x86 builds passed.

# 2026-08-31 - GS counter-skill callers

- Chuyển caller state/tính toán `CounterSkillRecipe` sang property English canonical.
- Giữ nguyên packet writer và type legacy khác; GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS event ranking callers

- Chuyển 13 caller tính điểm trong `EventClass` và `NpcClass` sang property English canonical.
- Giữ nguyên giá trị xếp hạng, packet/SQL surface và wrapper tương thích.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS qigong state callers

- Chuyển hơn 20 occurrence caller state `KhiCong` sang property English canonical.
- Giữ nguyên packet serialization, offset byte và wrapper tương thích.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS martial-skill state

- Thêm `SkillLevel` và `SkillIdBytes` làm API English canonical trong `LoaiVoCong`.
- Giữ property Chinese là `wrapper tương thích`, chuyển 2 caller khởi tạo võ công sang English.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS local inventory identifier batch

- Đổi hơn 20 occurrence biến cục bộ Chinese sang English trong `Players.cs` và `PlayersBes.cs`.
- Phạm vi: thêm/kiểm tra vật phẩm, sách kỹ năng, recipe và Tianji-stone; public API, wrapper, packet, SQL/schema giữ nguyên.
- Audit scope/caller/recursion/collision và build GS/LoginServer `Debug|x86` đều đạt.

# 2026-08-31 - GS drop caller migration

- Chuyển các caller `DropClass` đã truy vết trong `World`, `NpcClass`, `SendItem` sang property English canonical.
- Giữ nguyên tên cột SQL Chinese, state drop, packet và wrapper tương thích.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS OpenClass caller migration

- Chuyển caller OpenClass đã truy vết sang property English canonical.
- Giữ nguyên SQL literal, packet behavior và wrapper tương thích.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS OpenClass properties

- Thêm 3 property English canonical cho thông báo mở vật phẩm, cấp trang bị và thuộc tính ngẫu nhiên.
- Property Chinese giữ làm `wrapper tương thích`; backing field và DB/protocol giữ nguyên.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS drop property wrappers

- Chuyển 7 property Chinese của `DropClass` thành `wrapper tương thích` một chiều trên property English đã có.
- Giữ nguyên bộ đếm drop, cờ thành viên/thông báo/bắt buộc rơi và contract DB/protocol.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS GM identifier batch

- Đổi các biến cục bộ Chinese trong handler tạo vật phẩm, cộng/trừ ngân và võ huân sang English.
- Không đổi giá trị UI, lời gọi nghiệp vụ, SQL/protocol string hoặc public/protected surface.
- GS/LoginServer `Debug|x86` build thành công.

# 2026-08-31 - GS item-use identifier batch

- Đổi biến cục bộ Chinese sang English trong luồng `SuDungVatPham`.
- Giữ nguyên thứ tự ghi packet, trạng thái inventory, wrapper và field protected.
- GS/LoginServer `Debug|x86` build thành công sau compiler audit.

# 2026-08-31 - GS local identifier batch

- Đổi hơn 20 biến cục bộ Chinese sang English trong luồng thêm/kiểm tra vật phẩm, cấp sách kỹ năng và recipe.
- Không đổi public API, wrapper, packet layout, command string, SQL/schema hoặc field protected.
- Build GS/LoginServer `Debug|x86` thành công; đã sửa hai reference recipe bị sót sau compiler audit.

# 2026-08-31 - PlayersBes inventory and character helper batch

- Đã chuyển alias inventory sang English canonical trực tiếp.
- Đã đổi implementation danh hiệu, võ huân ngày, top nạp tiền và kim phù sang English core.
- Đã giữ Chinese compatibility wrappers và kiểm tra delegation một chiều.
- Batch đạt 20 method/identifier surface; GS/LS Debug|x86 build thành công.

# 2026-08-31 - PlayersBes equipment helper extension

- Đã chuyển 6 implementation equipment-stat sang English core.
- Đã thêm wrapper tương thích cho các tên Chinese cũ.
- Audit hướng gọi một chiều và build GS/LS Debug|x86 đều thành công.

# 2026-08-31 - World Set configuration batch

- Đã chuẩn hóa 12 implementation `Set...` thành English `Core`.
- Đã giữ 12 wrapper tương thích cho caller legacy.
- Audit 24 method: không recursion, không collision overload, không đổi SQL hoặc protocol.
- GS và LoginServer `Debug|x86` build thành công.
- 2026-08-31: six inventory aliases were connected directly to English canonical methods; paired builds passed.
2026-08-31: Batch `Players.cs` auto-play/movement gồm 20 implementation English core và 20 Chinese compatibility wrapper; GS/LS Debug|x86 build pass.
- 2026-08-31: completed the Players movement/mentor extension with 10 implementations and 10 wrappers; GS/LS Debug|x86 passed.
- 2026-08-31: auto-play packet/event extension completed; seven core methods and seven compatibility wrappers build successfully in GS/LS Debug|x86.
- 2026-08-31: cleaned 10 Players facade calls to bypass Chinese wrappers; paired GS/LS build passed.
- 2026-08-31: party helper core/wrapper conversion completed; GS/LS Debug|x86 build passed.
- 2026-08-31: completed ground-item follow-up by converting 13 Chinese properties to one-way compatibility wrappers over English canonical properties; paired GS/LS Debug|x86 passed.
- 2026-08-31: documented all six `LoaiThuCaNhan` Chinese properties as one-way `wrapper tương thích`; mail data contract preserved and paired builds passed.
- 2026-08-31: migrated 24 traced GS personal-mail callers to English canonical properties; DB fields and packet offsets/payloads preserved. GS/LS Debug|x86 passed.
- 2026-08-31: routed ground-item add packet reads through English canonical bytes/coordinates; opcode 29184, offsets and ordering preserved. GS/LS Debug|x86 passed.
- 2026-08-31: documented 14 English guild/event model members and 14 Chinese `wrapper tương thích` accessors; model behavior unchanged. GS/LS Debug|x86 passed.
- 2026-08-31: canonicalized reward/ranking/crafting identifiers and migrated traced GS callers; DB columns, formulas and packet layout preserved. GS/LS Debug|x86 passed.
- 2026-08-31: canonicalized crafting/alchemy required-item types and migrated traced recipe, gameplay and JSON callers; legacy type aliases retained. GS/LS Debug|x86 passed.
- 2026-08-31: canonicalized five typoed GS reward/recipe types across declarations, dictionaries and loaders; legacy aliases retained. GS/LS Debug|x86 passed.
- 2026-08-31: migrated remaining traced reward/recipe callers to English canonical types/properties; legacy aliases are compatibility-only. GS/LS Debug|x86 passed.
- 2026-08-31: migrated traced GS server-switch and personal-mail callers to English canonical properties; command strings, packet offsets and DB fields preserved. GS/LS Debug|x86 passed.
- 2026-08-31: routing/mail/ground-item batch added 21 English canonical model properties; legacy properties and packet/DB contracts preserved. GS/LS Debug|x86 passed.
- 2026-08-31: `HcItimesClass` composition-item batch canonicalized 18 properties to English and retained marked Chinese compatibility wrappers; byte serialization and protected contracts unchanged. GS/LS `Debug|x86` passed.
- 2026-08-31: item-state batch promoted seven `LoaiVatPham` properties to English canonical accessors; legacy properties remain `wrapper tương thích`, offsets and serialization unchanged. GS/LS Debug|x86 passed.

# 2026-08-31 - LoginServer session/protocol audit

2026-08-31: audited 20 qigong/attack Chinese compatibility properties and added Vietnamese business comments directly above each wrapper; no runtime/protocol behavior changed.
2026-08-31: added four commented `LoaiVatPham.Attribute1`-`Attribute4` aliases after type audit; no `HPHCreateItem` reader migration committed, and GS/LS Debug|x86 passed.
2026-08-31: migrated 20+ internal `HcItimesClass` nested attribute calculation accesses to English canonical properties; paired GS/LS Debug|x86 builds passed.
2026-08-31: migrated `Itimesx.ParseAttributeStage` internal parser state to English canonical names; substring branches and encoded output preserved, paired builds passed.
2026-08-31: added 20 commented English accessors over GS abnormal-status state fields in four models; timer/status behavior preserved, paired builds passed.
2026-08-31: migrated 20+ guild-war applicant collection callers to `ApplicantCharacters` across GS guild-war processors; GS/LS Debug|x86 passed.
2026-08-31: migrated mapped guild-war identity and score callers to `AppliedGuildName`, `AppliedGuildId` and `CurrentScore`; paired builds passed.
2026-08-31: migrated remaining guild-war result-processing state reads to English canonical members; GS/LS Debug|x86 passed and protected SQL/log text was preserved.
2026-08-31: completed remaining mapped applicant collection reads/locks in `帮派战_血战.cs`; paired GS/LS Debug|x86 builds passed.
2026-08-31: completed remaining guild-war result identity reads using English canonical members; paired GS/LS Debug|x86 builds passed.
2026-08-31: completed the final mapped `ApplicantCharacters` caller in `帮派战_门战.cs`; wrapper direction and collection semantics preserved, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed 20+ local player-state references in LoginServer `SockClient.cs` hand-off/server-list/recheck branches to English business names; protocol indexes/commands and GS mapping unchanged, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed 20+ local player references in LoginServer switch/reconnect and hand-off fallback branches; compiler, scope and protected protocol audits passed, paired GS/LS Debug|x86 builds passed.
2026-08-31: renamed 20+ LoginServer local references in login, line-switch and StartTV branches; command/index/payload and GS mapping preserved, paired GS/LS Debug|x86 builds passed.
2026-08-31: translated the LoginServer UI and the main GS/tool UI batch to Vietnamese; preserved Chinese identifiers, logs, SQL/schema, protocol and Lua surfaces. Both canonical Debug builds passed; the replacement audit was corrected to operate only on quoted `.Text` values after detecting and reverting an unsafe first script attempt.
2026-08-31: completed a second literal-only UI sweep across remaining GS tools and dialogs; translated additional GM, item, NPC, network, movement and event UI text while excluding SQL/data/protocol expressions. Canonical builds remained green.

- Đối chiếu 22 entry point Chinese trong `Player`, `playerS` và `ATPlayerHandler`.
- Xác nhận toàn bộ là wrapper/delegate tương thích gọi vào implementation English; không còn implementation Chinese độc lập trong phạm vi này.
- Giữ nguyên callback packet, opcode, offset, command string và tên nhạy reflection.
- GS và LoginServer `Debug|x86` build thành công.
