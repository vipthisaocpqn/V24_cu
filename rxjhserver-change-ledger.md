# RxjhServer Change Ledger

Purpose: line-level audit trail for every meaningful planning, environment, and refactor action.

## Ledger Format

- Batch ID
- Date
- File
- Line range
- Change type
- Description
- Verification

## Entries

### Batch AE

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/LoaiGiaoDich.cs`
- Change type: additive API plus internal caller migration
- Description: added English trade-state aliases with Vietnamese business comments and retained Chinese compatibility members.
- Verification: wrapper direction is English -> existing Chinese storage; build pending.
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: targeted caller migration
- Description: migrated more than 20 executable trade-state callers for guards, partner access, item transfer, money transfer, and acceptance.
- Verification: protocol/log/SQL strings intentionally preserved; build pending.

### Batch AF

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: targeted caller migration
- Description: expanded English trade completion callers for partner access, offered item collection, cleanup, and completion/state synchronization.
- Verification: GS and LoginServer `Debug|x86` builds passed; protocol/log/SQL surfaces unchanged.

### Batch AG

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: targeted state caller migration
- Description: migrated more than 20 executable callers to English state aliases for warehouse access, portable warehouse, equipment repair, meditation, and related trade guards.
- Verification: Chinese compatibility fields retained; protocol/config/SQL text preserved; build pending.

### Batch AH

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: additive English overloads
- Description: added documented `FindPlayer(int)` and `FindPlayer(string)` lookup APIs while retaining Chinese compatibility wrappers.
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: caller migration
- Description: migrated 20 executable player lookup callers with type-preserving overload resolution.
- Verification: `git diff --check` passed; GS and LoginServer `Debug|x86` builds passed; protocol/SQL/Lua surfaces unchanged.

### Batch AI

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: method core promotion and compatibility wrappers
- Description: promoted five client notification packet methods to English implementations with Vietnamese business comments; Chinese names now delegate one-way to English cores.
- Verification: more than 50 direct callers; wrapper recursion audit passed; packet bytes/opcodes/offsets and SQL/protocol/Lua surfaces unchanged; GS and LoginServer builds passed.

### Batch AJ

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: method core promotion
- Description: promoted character HP/MP recovery logic to `RestoreCharacterHealth` and `RestoreCharacterMana`; retained Chinese wrappers.
- Verification: more than 50 combined callers; wrapper direction and overload audit passed; formulas/limits and all protected protocol/data surfaces unchanged; GS and LoginServer builds passed.

### Batch AK

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: combat method core promotion
- Description: promoted four attack/defense percentage bonus implementations to English names with Vietnamese business comments; Chinese methods now delegate one-way.
- Verification: more than 200 combined callers; lock strings/formulas preserved; no packet/protocol/SQL/schema/Lua changes; GS and LoginServer builds passed.

### Batch AL

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: caller migration
- Description: migrated 20 character HP/MP recovery call sites to `RestoreCharacterHealth` and `RestoreCharacterMana`.
- Verification: pet recovery calls remain separate; Chinese wrappers retained; remaining residue audited; GS and LoginServer builds passed; protected data/protocol surfaces unchanged.

### Batch AM

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: equipment method core promotion
- Description: promoted five equipment position/enhancement methods to documented English implementations and retained Chinese compatibility wrappers.
- Verification: more than 80 combined callers; wrapper recursion/overload audit passed; packet bytes/offsets, lock keys, formulas, SQL/schema, protocol, and Lua surfaces unchanged; GS and LoginServer builds passed.

### Batch AN

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`
- Change type: gameplay packet method core promotion
- Description: promoted three high-use inventory/gameplay packet methods to English implementations with Vietnamese business comments and retained Chinese compatibility wrappers.
- Verification: more than 100 combined callers; wrapper recursion audit passed; packet bytes/opcodes/offsets and item/skill semantics unchanged; virtual broadcast overrides explicitly deferred; GS and LoginServer builds passed.

### Batch AO

- Date: 2026-08-30
- Files: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`, `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: virtual API synchronization
- Description: synchronized two broadcast overloads and `Players` overrides under documented English `BroadcastCurrentRange`; Chinese virtual entry points delegate to English.
- Verification: more than 80 direct callers; inheritance/recursion audit passed; NPC overload and packet/protocol/data surfaces unchanged; GS and LoginServer builds passed.

### Batch AP

- Date: 2026-08-30
- Files: `RxjhServer/RxjhServer/RxjhServer/PlayersBes.cs`, `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: caller and dispatch audit
- Description: verified English broadcast callers use the synchronized virtual path; Chinese broadcast surfaces remain compatibility/diagnostic entries.
- Verification: separate NPC overload preserved; packet/protocol/data surfaces unchanged; GS and LoginServer builds passed.

### Batch AQ

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: caller migration
- Description: migrated 20 gameplay call sites from `显示大字` to English `DisplayLargeText`.
- Verification: Chinese compatibility wrapper retained; opcode/payload/nearby broadcast unchanged; residue audit completed; GS and LoginServer builds passed.

### Batch AR

- Date: 2026-08-30
- File: `RxjhServer/RxjhServer/RxjhServer/Players.cs`
- Change type: caller migration
- Description: migrated 20 skill-flow call sites from `发送激活技能数据` to English `SendActivatedSkillData`.
- Verification: two Chinese occurrences remain as definition/wrapper only; skill fields and packet payload unchanged; GS and LoginServer builds passed.

### Batch DOC-001

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 1-272
- Change type: documentation
- Description: created the master migration plan covering environment setup, DB restore requirement, rename boundaries, and phased testing.
- Verification: file created successfully

### Batch DOC-002

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 274-326
- Change type: documentation update
- Description: recorded SQL connectivity success, backup presence, and baseline build failures for LS and GS.
- Verification: file updated successfully

### Batch DOC-003

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-refactor-rules.md`
- Line range: 1-172
- Change type: documentation
- Description: created the project-specific governance rules for English refactor work centered on the GS server.
- Verification: file created successfully

### Batch DOC-004

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 1-56
- Change type: documentation
- Description: created the chronological progress log with the current reconnaissance and environment milestones.
- Verification: file created successfully

### Batch DOC-005

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-change-ledger.md`
- Line range: 1-60
- Change type: documentation
- Description: created the line-level change ledger template and seeded it with the current documentation batches.
- Verification: file created successfully

### Batch DOC-006

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 18-21, 100-107
- Change type: documentation update
- Description: narrowed the primary implementation scope to `RxjhServer\RxjhServer\RxjhServer` and linked the governance files that every future batch must update.
- Verification: file updated successfully

### Batch INFRA-001

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`
- Line range: 2-37
- Change type: build infrastructure
- Description: enabled preserialized resource generation, added `System.Resources.Extensions`, and corrected GS DLL hint paths to the local workspace copies.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-007

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 287-335
- Change type: documentation update
- Description: recorded MSBuild availability, the GS project-file fixes, and the new passing GS baseline build status.
- Verification: file updated successfully

### Batch DOC-008

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 58-79
- Change type: documentation update
- Description: logged the GS baseline build recovery and the exact project-file adjustments that enabled it.
- Verification: file updated successfully

### Batch DB-001

- Date: 2026-08-28
- File: `D:\V24 cu\restore-rxjhserver-databases.sql`
- Line range: 1-56
- Change type: database restore script
- Description: created the SQL Server restore script that maps the backup logical files to the runtime database names expected by GS.
- Verification: `sqlcmd -S . -b -i D:\V24 cu\restore-rxjhserver-databases.sql` completed successfully

### Batch DB-002

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-db-dependency-map.md`
- Line range: 1-168
- Change type: documentation
- Description: created the DB compatibility map covering restored database names, runtime config expectations, verified schema objects, and the rename boundary between C# identifiers and SQL object names.
- Verification: file created successfully

### Batch DOC-009

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 24-31, 103-108, 292-352
- Change type: documentation update
- Description: recorded successful database restore, linked the DB dependency map, and replaced the next-step section with the first verified GS refactor targets.
- Verification: file updated successfully

### Batch DOC-010

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 84-110
- Change type: documentation update
- Description: logged the SQL restore milestone and the new DB compatibility mapping milestone for future developers and AI agents.
- Verification: file updated successfully

### Batch REF-001

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\FirstDropRewardRecord.cs`
- Line range: 1-103
- Change type: code refactor
- Description: renamed the `装备首爆` DTO wrapper to `FirstDropRewardRecord` and translated its internal field and property names to English while preserving the DB-facing mapping intent in comments.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-002

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 1686, 2951, 6298-6306
- Change type: code refactor
- Description: updated the `装备首爆` dictionary and loader to use `FirstDropRewardRecord` with English DTO property names while keeping the SQL table and column names unchanged.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-003

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 55214-55253
- Change type: code refactor
- Description: updated the first-drop reward logic to consume `FirstDropRewardRecord` and its English property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-004

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\EquipmentAttributeRerollRule.cs`
- Line range: 1-159
- Change type: code refactor
- Description: renamed the `装备洗髓` DTO wrapper to `EquipmentAttributeRerollRule` and translated its property names to English while keeping the schema-binding comment explicit.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-005

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 1684, 2950, 6261-6273
- Change type: code refactor
- Description: updated the `TBL_装备洗髓` loader and dictionary typing to use `EquipmentAttributeRerollRule` with English DTO property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-006

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 61307-61349
- Change type: code refactor
- Description: updated the equipment reroll logic to use `EquipmentAttributeRerollRule` and the translated English property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-011

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 352-391
- Change type: documentation update
- Description: recorded the two verified GS pilot batches, their rename surfaces, and the preserved SQL compatibility rules.
- Verification: file updated successfully

### Batch DOC-012

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 112-138
- Change type: documentation update
- Description: logged the two completed GS pilot DTO refactor batches and their passing build verification.
- Verification: file updated successfully

### Batch REF-007

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\HeroClassWeaponRule.cs`
- Line range: 1-47
- Change type: code refactor
- Description: renamed the `英雄职业武器` DTO wrapper to `HeroClassWeaponRule` and translated its property names to English while preserving the schema-binding comment.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-008

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 1688, 2952, 6331-6335
- Change type: code refactor
- Description: updated the `TBL_英雄职业武器` loader and dictionary typing to use `HeroClassWeaponRule` with English DTO property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-009

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 15662-15664, 20996-20998, 28684-28686, 28831-28850, 28897-28899, 28999-29001, 29047-29049
- Change type: code refactor
- Description: updated hero-weapon reward, validation, and cleanup logic to consume `HeroClassWeaponRule` and its English property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-010

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CumulativeRechargeRewardTier.cs`
- Line range: 1-171
- Change type: code refactor
- Description: renamed the `累计充值礼包` DTO wrapper to `CumulativeRechargeRewardTier`, translated the property names to English, and renamed the helper to `GetTitleName`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-011

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 1690, 2953, 6400-6412
- Change type: code refactor
- Description: updated the `累计充值称号` loader and dictionary typing to use `CumulativeRechargeRewardTier` with English DTO property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-012

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 28137-28167, 28731, 37906-37924
- Change type: code refactor
- Description: updated cumulative recharge lookup, title claim, and announcement logic to use `CumulativeRechargeRewardTier` and its English property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-013

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 395-432
- Change type: documentation update
- Description: recorded the next two verified GS DTO batches and their preserved SQL compatibility rules.
- Verification: file updated successfully

### Batch DOC-014

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 143-169
- Change type: documentation update
- Description: logged the completed `英雄职业武器` and `累计充值礼包` DTO refactor batches with passing build verification.
- Verification: file updated successfully

### Batch REF-013

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\LevelRewardTier.cs`
- Line range: 1-104
- Change type: code refactor
- Description: renamed the `等级奖励类` DTO wrapper to `LevelRewardTier`, translated its property names to English, and added an explicit schema-binding comment.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-014

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\BotLevelRewardTier.cs`
- Line range: 1-104
- Change type: code refactor
- Description: renamed the `假人等级奖励` DTO wrapper to `BotLevelRewardTier`, translated its property names to English, and added an explicit schema-binding comment.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-015

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ArenaPointRewardTier.cs`
- Line range: 1-118
- Change type: code refactor
- Description: renamed the `比武泡点奖励` DTO wrapper to `ArenaPointRewardTier`, translated its property names to English, and kept the arena reward schema mapping explicit.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-016

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\BattleRoyaleRewardTier.cs`
- Line range: 1-118
- Change type: code refactor
- Description: renamed the `大乱斗奖励` DTO wrapper to `BattleRoyaleRewardTier`, translated its property names to English, and kept the battle-royale reward schema mapping explicit.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-017

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 1654-1660, 3852-3855, 6529-6635
- Change type: code refactor
- Description: updated the four reward loaders and dictionaries to consume `LevelRewardTier`, `BotLevelRewardTier`, `ArenaPointRewardTier`, and `BattleRoyaleRewardTier` with English property names while keeping SQL table and column names unchanged.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-018

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 1077-1363
- Change type: code refactor
- Description: updated the player reward grant paths for level-up, bot level-up, arena point, and battle-royale rewards to use the translated DTO names and English properties.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-019

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
- Line range: 15296-15326
- Change type: code refactor
- Description: updated the level-up trigger checks to use `BotLevelRewardTier` and `LevelRewardTier`, closing the 2 compile errors found by the first validation build of batch E.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-015

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 433-466
- Change type: documentation update
- Description: recorded the verified reward DTO batch, the preserved SQL compatibility rules, and the two-step validation result.
- Verification: file updated successfully

### Batch DOC-016

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 170-194
- Change type: documentation update
- Description: logged the completed reward DTO batch and the intermediate compile-fix cycle in `PlayersBes.cs`.
- Verification: file updated successfully

### Batch REF-020

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ItemCombinationRule.cs`
- Line range: 1-53
- Change type: code refactor
- Description: renamed the `道具组合类` helper wrapper to `ItemCombinationRule`, translated its fields and helper method to English, and added an explicit schema-binding comment.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-021

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 148, 1700, 2938, 3874, 6727-6728
- Change type: code refactor
- Description: updated the item-combination dictionary/list types and combo-loader construction to use `ItemCombinationRule`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-022

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 6709, 6716, 6730
- Change type: code refactor
- Description: updated the item-combination lookup and required-item iteration to use `ItemCombinationRule.GetByNpcId` and `RequiredItems`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-017

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 467-483
- Change type: documentation update
- Description: recorded the verified `道具组合` helper-wrapper batch and its preserved SQL compatibility rules.
- Verification: file updated successfully

### Batch DOC-018

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 195-207
- Change type: documentation update
- Description: logged the completed `道具组合` helper-wrapper batch with passing build verification.
- Verification: file updated successfully

### Batch REF-023

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CraftingRequiredItem.cs`
- Line range: 1-8
- Change type: code refactor
- Description: renamed the `制作需要物品类` helper to `CraftingRequiredItem` and translated its payload fields to `ItemId` and `Quantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-024

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\AlchemyRequiredItem.cs`
- Line range: 1-8
- Change type: code refactor
- Description: renamed the `制药需要物品类` helper to `AlchemyRequiredItem` and translated its payload fields to `ItemId` and `Quantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-025

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\CraftingItemRecipe.cs`
- Line range: 1-36
- Change type: code refactor
- Description: updated the crafting recipe wrapper to consume `CraftingRequiredItem` entries.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-026

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\AlchemyItemRecipe.cs`
- Line range: 1-14
- Change type: code refactor
- Description: updated the alchemy recipe wrapper to consume `AlchemyRequiredItem` entries.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-027

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7139, 7768-7772
- Change type: code refactor
- Description: updated the recipe loaders to materialize `AlchemyRequiredItem` and `CraftingRequiredItem` with English payload fields.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-028

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 9493-9496, 9576-9579, 9660-9676, 9912-9918
- Change type: code refactor
- Description: updated crafting and alchemy item-consumption logic to use `CraftingRequiredItem` and `AlchemyRequiredItem` with `ItemId` and `Quantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-019

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 484-500
- Change type: documentation update
- Description: recorded the verified required-item helper batch and its preserved payload-compatibility boundary.
- Verification: file updated successfully

### Batch DOC-020

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 208-223
- Change type: documentation update
- Description: logged the completed required-item helper batch with passing build verification.
- Verification: file updated successfully

### Batch REF-029

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestRewardItem.cs`
- Line range: 1-72
- Change type: code refactor
- Description: renamed the quest reward DTO to `QuestRewardItem` and translated its payload properties to `ItemId`, `ItemQuantity`, `IsBound`, `RewardType`, and `Duration`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-030

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestRequiredItem.cs`
- Line range: 1-58
- Change type: code refactor
- Description: renamed the quest requirement DTO to `QuestRequiredItem` and translated its payload properties to `ItemId`, `ItemQuantity`, `NpcPid`, and `Difficulty`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-031

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\StageRewardItem.cs`
- Line range: 1-30
- Change type: code refactor
- Description: renamed the stage reward DTO to `StageRewardItem` and translated its payload properties to `ItemId` and `ItemQuantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-032

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\StageRequiredItem.cs`
- Line range: 1-58
- Change type: code refactor
- Description: renamed the stage requirement DTO to `StageRequiredItem` and translated its payload properties to `MonsterId`, `ItemId`, `TotalItemCount`, and `RequiredQuantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-033

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\任务阶段类.cs`
- Line range: 7-9, 15-27, 65-66
- Change type: code refactor
- Description: updated the quest stage wrapper to store `QuestRequiredItem` and `QuestRewardItem` collections.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-034

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7072-7098
- Change type: code refactor
- Description: updated the quest-stage loader to materialize `QuestRequiredItem` and `QuestRewardItem` using the translated property names while preserving original DB payload order.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-035

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4440-4467, 4603-4605, 4645-5012
- Change type: code refactor
- Description: updated quest requirement validation, quest item consumption, and the quest reward grant path to use `QuestRequiredItem` and `QuestRewardItem` with English property names.
- Verification: first build caught 2 missed references at `Players.cs:4444`; second `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-036

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
- Line range: 2614-2621
- Change type: code refactor
- Description: updated the NPC quest reward/check path to use `QuestRequiredItem` with translated property names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch DOC-021

- Date: 2026-08-28
- File: `D:\V24 cu\refactor-english-migration-plan.md`
- Line range: 510-547
- Change type: documentation update
- Description: recorded the verified quest item DTO batch and its DB compatibility boundary.
- Verification: file updated successfully

### Batch DOC-022

- Date: 2026-08-28
- File: `D:\V24 cu\rxjhserver-progress-log.md`
- Line range: 229-250
- Change type: documentation update
- Description: logged the completed quest item DTO batch with the intermediate failed build and final passing rebuild.
- Verification: file updated successfully

### Batch REF-037

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 1-326
- Change type: code refactor
- Description: renamed the core quest wrapper from `LoaiNhiemVu` to `QuestDefinition` while preserving the existing quest packet layout and current property surface.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-038

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 388, 3220, 7033-7105
- Change type: code refactor
- Description: updated the global quest dictionary and quest loader construction to use `QuestDefinition`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-039

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4383-4427, 4610, 5723-5728, 6244-6245, 6339-6366, 6557-6577, 6693
- Change type: code refactor
- Description: updated player quest storage, lookup, and special-requirement signatures to use `QuestDefinition`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-040

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
- Line range: 320, 6510, 9906-9909, 19608
- Change type: code refactor
- Description: updated player quest collections and deserialization to use `QuestDefinition`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-041

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
- Line range: 2580-2586
- Change type: code refactor
- Description: updated NPC quest lookup paths to use `QuestDefinition`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-042

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`
- Line range: 1297-1302
- Change type: code refactor
- Description: updated mission-side quest creation to use `QuestDefinition`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-043

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 8-22, 108-152, 290-308
- Change type: code refactor
- Description: translated the core quest identity and gating properties to `QuestId`, `QuestName`, `RequiredLevel`, and `AlignmentRequirement`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-044

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7034-7038, 7105
- Change type: code refactor
- Description: updated the mission loader and global quest dictionary keying to the translated `QuestDefinition` core properties.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-045

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4390, 4530-4539
- Change type: code refactor
- Description: updated quest acceptance and alignment requirement checks to use `RequiredLevel`, `AlignmentRequirement`, and `QuestId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-046

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 12-42, 204-236, 276-320
- Change type: code refactor
- Description: translated the quest stage collection and daily/party flag properties to `StageCount`, `Stages`, `IsAccountDaily`, and `IsPartyRewardEnabled`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-047

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7048-7053, 7101, 7104
- Change type: code refactor
- Description: updated mission loader daily/party flags and stage population to the translated `QuestDefinition` properties.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-048

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4399, 4497, 4601, 6345, 6370, 6385, 6581
- Change type: code refactor
- Description: updated daily quest checks, stage traversal, and completion-stage bookkeeping to use `IsAccountDaily`, `Stages`, and `StageCount`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-049

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
- Line range: 2582
- Change type: code refactor
- Description: updated the party reward gating check to use `IsPartyRewardEnabled`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-050

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 10-40, 156-264, 291-299
- Change type: code refactor
- Description: translated the quest NPC metadata and required-item gate properties to `JobId`, `NpcCoordinates`, `NpcName`, `RequiredStatusItemId`, `RequiredItemId`, and `RequiredItemQuantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-051

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7039-7051
- Change type: code refactor
- Description: updated the mission loader to assign the translated `QuestDefinition` NPC metadata and required-item properties while keeping the original SQL column names unchanged.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-052

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4612-4639
- Change type: code refactor
- Description: updated quest special-requirement validation and item-gate prompts to use `RequiredStatusItemId`, `RequiredItemId`, and `RequiredItemQuantity`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-053

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 18-28, 84-104, 180-188
- Change type: code refactor
- Description: translated the remaining low-risk quest metadata properties to `NpcId`, `QuestSwitch`, and `QuestType`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-054

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7040, 7045-7046
- Change type: code refactor
- Description: updated the mission loader assignments to use `NpcId`, `QuestSwitch`, and `QuestType` while preserving the original mission table column names.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-055

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4397, 4495, 6347-6353, 6558-6564
- Change type: code refactor
- Description: updated quest acceptance and completion logic to use `QuestType` instead of the old Chinese property name.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-056

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 30-82, 288-301
- Change type: code refactor
- Description: translated the quest runtime-state packet surface to `QuestStateBytes`, `ActiveQuestId`, and `ActiveStageId` while preserving the original byte offsets and packet length.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-057

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\MissionClass.cs`
- Line range: 1294-1299
- Change type: code refactor
- Description: updated mission-side quest-state creation and stage mutation to use `ActiveQuestId` and `ActiveStageId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-058

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
- Line range: 2582-2599
- Change type: code refactor
- Description: updated active player-quest iteration to use `ActiveQuestId` and `ActiveStageId` while preserving quest reward/drop behavior.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-059

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
- Line range: 9906-9909, 19610-19611
- Change type: code refactor
- Description: updated quest-state deserialization and packet serialization to use `ActiveQuestId` and `ActiveStageId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-060

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4425-4427, 5720-5725, 6245, 6338-6368, 6384-6579, 6695-6696
- Change type: code refactor
- Description: updated active quest-state checks, stage writes, add/remove logic, and quest serialization to use `ActiveQuestId` and `ActiveStageId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-061

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestStage.cs`
- Line range: 13, 51-60
- Change type: code refactor
- Description: normalized the quest-stage NPC property name to `NpcId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-062

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7061
- Change type: code refactor
- Description: updated the quest-stage loader to assign `NpcId` while keeping the SQL column `NpcID` unchanged.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-063

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4433
- Change type: code refactor
- Description: updated the quest hand-in NPC validation to use `QuestStage.NpcId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-064

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestStage.cs`
- Line range: 7-67
- Change type: code refactor
- Description: translated the remaining quest-stage collection and identifier properties to `RequiredItems`, `RewardItems`, and `StageId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-065

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\QuestDefinition.cs`
- Line range: 304-333
- Change type: code refactor
- Description: renamed the quest lookup helpers to `GetByQuestId` and `GetStageById`, and aligned stage lookup to `StageId`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-066

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 7059-7101
- Change type: code refactor
- Description: updated quest-stage loader materialization to assign `StageId`, `RequiredItems`, and `RewardItems` while preserving the original SQL stage column names and payload order.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-067

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 4425-4487, 4601-4605
- Change type: code refactor
- Description: updated player quest-stage lookup, required-item validation, reward grant, and cleanup paths to use `GetByQuestId`, `GetStageById`, `RequiredItems`, and `RewardItems`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-068

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\NpcClass.cs`
- Line range: 2586-2616
- Change type: code refactor
- Description: updated the NPC quest-drop path to use `GetByQuestId`, `GetStageById`, and `RequiredItems`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-069

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 6242-6708
- Change type: code refactor
- Description: introduced the English quest helper entrypoints `GetQuestStage`, `SendQuestPrompt`, `SetQuestData`, and `SetQuestDataData`, updated the primary quest dialogue path to use them, and added compatibility wrappers for the legacy Chinese helper names.
- Verification: first build failed with unresolved legacy helper call sites; second `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-070

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
- Line range: 824-956
- Change type: code refactor
- Description: introduced English quest helper bridge methods in the scripting surface and retained the original Chinese method names as compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-071

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 5140-5407
- Change type: code refactor
- Description: migrated the next contiguous quest and event handler block from `任务提示数据发送(...)` call sites to `SendQuestPrompt(...)` while preserving the original packet behavior.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-072

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 5716-5734
- Change type: code refactor
- Description: introduced the English helper alias `SetCutePetQuestState(...)` for the pet-quest state update path and retained `呆萌设置任务(...)` as a compatibility wrapper.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-073

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 5421-5709
- Change type: code refactor
- Description: migrated the next contiguous spring-event and cute-pet handler block from legacy `任务提示数据发送(...)` calls to `SendQuestPrompt(...)`, and switched the local pet-state updates in that region to `SetCutePetQuestState(...)`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-074

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 5744-6012
- Change type: code refactor
- Description: migrated the next contiguous reward, exchange, daily, and martial-currency task handler block from `任务提示数据发送(...)` to `SendQuestPrompt(...)` without changing gameplay logic.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-075

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 6026-6233, 6521-6591
- Change type: code refactor
- Description: migrated the traced mentor-quest helper calls from `任务提示数据发送(...)` to `SendQuestPrompt(...)`, changed the linked `设置任务数据_DATA(...)` calls to `SetQuestDataData(...)`, and aligned the traced quest-completion prompt calls inside `SetQuestDataData(...)`.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-076

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
- Line range: 63, 77, 81, 223, 230, 232, 264, 269-270, 285, 828, 917, 948
- Change type: code refactor
- Description: aligned the script reflection backing names and bootstrap probes to the English helper names `_GetQuestStage`, `_SendQuestPrompt`, and `_SetQuestData`, while preserving the existing Lua-visible API names and Chinese compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch REF-077

- Date: 2026-08-28
- Files: `GMGJ.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`, `云挂机系统.cs`, `仙魔大战Class.cs`, `幸运玩家.cs`, `武林血战.cs`, `江湖小助手系统.cs`, `离线打架系统.cs`, `离线挂机系统.cs`, `讨伐战系统.cs`, `讨伐战队伍类.cs`
- Line range: inventory helper call sites listed by the pre-edit search: `40-906`, `201-2398`, and `640-939` across the files above
- Change type: code refactor
- Description: migrated external inventory helper call sites to `GetInventoryItem(...)`, `GetInventoryEmptySlot(...)`, and `GetInventoryEmptySlotPosition(...)`. Item identifiers, quantity values, and reward operations are unchanged; the Chinese wrapper methods remain for still-unmigrated code.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-078

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`
- Line range: 1091-81362
- Change type: bulk mechanical code refactor
- Description: migrated 473 standard inventory call sites to the English inventory APIs. The single open-box-specific method `开盒得到包裹空位(...)` at line 58296 was intentionally retained after compiler verification because it is not the normal inventory-slot helper.
- Verification: initial build exposed the separate open-box method name; after restoring that call, `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-079

- Date: 2026-08-28
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\ScriptClass.cs`
- Line range: 25-97, 204-236, 282-301, 517-917
- Change type: code refactor
- Description: renamed eight inventory and quest-item reflection backing fields to English, updated initialization probes to English bridge methods, and preserved all Lua-exported function names plus Chinese compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-080

- Date: 2026-08-28
- Files: `Players.cs`, `GMGJ.cs`, `ItemInfo.cs`, `MissionClass.cs`, `NpcClass.cs`, `PlayersBes.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`, `仙魔大战Class.cs`, `幸运玩家.cs`, `武林血战.cs`, `讨伐战系统.cs`, `讨伐战队伍类.cs`
- Line range: `Players.cs` API definitions at 55748, 55827, 56336, and 81182; direct call sites throughout the listed files
- Change type: bulk mechanical code refactor
- Description: introduced English item-operation APIs `RemoveItem(...)`, `AddItem(...)`, and overloaded `AddItemWithAttributes(...)`, then migrated 640 matching call sites. Original Chinese implementations remain as compatibility paths.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-081

- Date: 2026-08-28
- Files: `Players.cs`, `ScriptClass.cs`, `MissionClass.cs`
- Line range: `Players.cs` 6427-6580, 29257-29269, 50717-50728, 73439, 76139-76303, 81462-81617; `MissionClass.cs` 378-1250; `ScriptClass.cs` 220, 787-803
- Change type: code refactor
- Description: introduced `ChangeCharacterClass(...)` bridge methods and migrated 51 direct `人物转职业(...)` call sites, preserving the Chinese methods as compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-082

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `EvePVPClass.cs`, `Form1.cs`, `GMGJ.cs`, `ItemInfo.cs`, `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `LoaiTrangThaiThem.cs`, `LoaiTrangThaiThemMoi.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`, `伏魔洞副本.cs`, `冰宫内城副本.cs`, `天魔神宫.cs`, `帮派战_血战.cs`, `帮派战_门战.cs`, `武林血战.cs`, `灵兽类.cs`, `组队Class.cs`, `讨伐战系统.cs`
- Line range: direct call sites throughout the files above; bridge definitions in `PlayersBes.cs` 16850, 16975, 17778 and `ScriptClass.cs` 735-770
- Change type: bulk mechanical code refactor
- Description: introduced English update APIs for experience/training, money/weight, and skills/status, then migrated 1,273 matching call sites while retaining original implementations as compatibility paths.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-083

- Date: 2026-08-28
- Files: `Players.cs`, `PlayersBes.cs`, `ScriptClass.cs`, `MissionClass.cs`
- Line range: `Players.cs` 6588-6590, 71853, 71879-71885, 76169-76664; `PlayersBes.cs` direct call sites; `ScriptClass.cs` 233, 1015-1032; `MissionClass.cs` direct call sites
- Change type: code refactor
- Description: introduced `LearnSkill(...)` bridge methods and migrated 119 direct `学习技能(...)` call sites while preserving the Chinese methods as compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-084

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `GMGJ.cs`, `LoaiTrangThaiThem.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `World.cs`
- Line range: bridge definitions in `PlayersBes.cs` 14278, 15216, 15271 and `ScriptClass.cs` 206, 530-547; direct call sites throughout the listed files
- Change type: bulk mechanical code refactor
- Description: introduced English calculation APIs for character equipment and base data, then migrated 162 matching direct call sites while retaining Chinese implementations as compatibility paths.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-085

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`
- Line range: bridge definitions in `PlayersBes.cs` 18575 and `ScriptClass.cs` 215, 727-744; direct call sites throughout the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `InitializeEquippedItems(...)` bridges and migrated 59 direct initialization calls while retaining the Chinese methods as compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-086

- Date: 2026-08-28
- Files: `LoaiKhiCongPhanChe.cs`, `LoaiNangCapKhiCongThangThien.cs`
- Line range: compatibility type declarations appended after `CounterSkillRecipe` and `SkillUpgradeMaterial`
- Change type: compatibility repair
- Description: restored the legacy type names `LoaiKhiCongPhanChe` and `LoaiNangCapKhiCongThangThien` as thin subclasses after newer English class conversions caused unresolved references in `PlayersBes.cs`. Constructors forward the original byte-array payload unchanged.
- Verification: initial GS build failed with `CS0246` for the two legacy types; final GS `Debug|x86` build passed with 134 warnings and 0 errors. Login Server also builds with 2 warnings and 0 errors.

### Batch REF-087

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `boss攻城.cs`, `Connect.cs`, `EventClass.cs`, `EvePVPClass.cs`, `Form1.cs`, `GMGJ.cs`, `ItemInfo.cs`, `LoaiVoCong.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`, and 17 linked event modules
- Line range: `PlayersBes.cs` 22755-22815; `ScriptClass.cs` 994-1013; direct call sites throughout the listed modules
- Change type: bulk mechanical code refactor
- Description: introduced overloaded `SendSystemMessage(...)` APIs for the two legacy system-message packet paths and migrated 1,769 matching direct call sites. Existing Chinese methods, packet payload creation, and Lua-visible names remain intact.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-088

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `Connect.cs`, `ScriptClass.cs`, `Players.cs`, `Form1.cs`, `天魔神宫.cs`
- Line range: `PlayersBes.cs` 22817-22848; `Connect.cs` 720-737; `ScriptClass.cs` 235, 1100-1117; direct call sites in the listed files
- Change type: code refactor
- Description: introduced `SendPromptText(...)`, `SendSystemAnnouncement(...)`, `SendGlobalAnnouncement(...)`, and `SendAnnouncement(...)` bridges, then migrated 19 direct call sites while keeping the Chinese methods and packet construction intact.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-089

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `Connect.cs`, `RWSXB.cs`, `World.cs`
- Line range: `PlayersBes.cs` 22855-22901; `Connect.cs` 739; `RWSXB.cs` 1364; `World.cs` 2735
- Change type: code refactor
- Description: introduced the English specialized announcement APIs and migrated the traced call sites. The original Chinese methods remain the packet implementations and are retained as wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-090

- Date: 2026-08-28
- Files: `Players.cs`, `ScriptClass.cs`, `Connect.cs`, `EventClass.cs`, `GMGJ.cs`, `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `LoaiTrangThaiThem.cs`, `LoaiTrangThaiThemMoi.cs`, `NpcClass.cs`, `PlayersBes.cs`, `RWSXB.cs`, `Wedding.cs`, `World.cs`, `云挂机系统.cs`, `势力战系统.cs`, `帮派战_门战.cs`, `武林血战.cs`, `江湖小助手系统.cs`, `灵兽类.cs`, `离线打架系统.cs`, `离线挂机系统.cs`
- Line range: `Players.cs` 71092; `ScriptClass.cs` 203, 548-563; direct call sites throughout the listed main-source files
- Change type: bulk mechanical code refactor
- Description: introduced `UpdateHealthManaSp(...)` and migrated 181 direct calls in the main GS source tree. The Chinese helper remains the packet implementation and compatibility wrapper.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-091

- Date: 2026-08-28
- Files: `Players.cs`, `ScriptClass.cs`
- Line range: `Players.cs` 13180-13217 and direct calls near 32665-65180; `ScriptClass.cs` 234, 582-609
- Change type: code refactor
- Description: introduced overloaded `ApplyAdditionalItemStatus(...)` APIs plus an `AddItemStatus(...)` script bridge, then migrated 53 direct player call sites. The original Chinese methods retain the status-effect implementation.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-092

- Date: 2026-08-28
- Files: `Players.cs`, `ScriptClass.cs`
- Line range: `Players.cs` 3698, 55810 and direct call sites through 26754-67062; `ScriptClass.cs` 226, 604, 926-940
- Change type: code refactor
- Description: introduced `AddItemFromScript(...)` and `ReduceItemAttributeQuantity(...)` bridges, then migrated 64 direct calls while retaining the original Chinese implementations as compatibility wrappers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-093

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `Players.cs`
- Line range: `PlayersBes.cs` 16957, 22406-22447; direct call sites in `Players.cs` 10108-81263
- Change type: code refactor
- Description: introduced overloaded `GetCharacterItemType(...)` bridges and migrated 17 direct calls. Both Chinese overloads remain unchanged as the lookup implementation and compatibility APIs.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-094

- Date: 2026-08-28
- Files: `ItmeClass.cs`, `Players.cs`, `PlayersBes.cs`, `GMGJ.cs`, `SELL.cs`, `SendItem.cs`, `TMTool\\HPHCreateItem.cs`
- Line range: `ItmeClass.cs` 633-640; direct call sites throughout the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `ItmeClass.GetItemName(...)` and migrated all 77 direct static item-name lookups. The Chinese method remains the unchanged data lookup implementation and compatibility API.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-095

- Date: 2026-08-28
- Files: `LoaiVatPham.cs`, `Players.cs`, `PlayersBes.cs`, `RWSXB.cs`, `Form2.cs`, `SendItem.cs`, `全服叠加数.cs`, `灵兽类.cs`, `TMTool\\HPHCreateItem.cs`
- Line range: `LoaiVatPham.cs` 1496-1505; direct call sites throughout the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `LoaiVatPham.GetItemName()` and migrated all 73 direct item-instance name lookups. The Chinese method remains the unchanged data lookup implementation and compatibility API.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-096

- Date: 2026-08-28
- Files: `LoaiVatPham.cs`, `Players.cs`, `LoaiVatPhamTrenMatDat.cs`
- Line range: `LoaiVatPham.cs` 1450-1508; direct call sites in `Players.cs` 12777-12812 and `LoaiVatPhamTrenMatDat.cs` 242-261
- Change type: code refactor
- Description: introduced English serialized-item accessors and migrated 9 direct calls. Existing Chinese methods, properties, byte offsets, and field layout remain unchanged for compatibility.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-097

- Date: 2026-08-28
- Files: `HcItimesClass.cs`, `Players.cs`
- Line range: `HcItimesClass.cs` 337-495; direct call sites in `Players.cs` 15710-60241
- Change type: bulk mechanical code refactor
- Description: introduced `ConfigureAttributes()` and `ConfigureStageAttributes()` then migrated all 63 direct player calls. The Chinese methods remain unchanged as the original crafted-item setup implementations and compatibility APIs.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-098

- Date: 2026-08-28
- Files: `HcItimesClass.cs`, `Players.cs`
- Line range: `HcItimesClass.cs` 557-562; direct call sites in `Players.cs` 15230-60244
- Change type: bulk mechanical code refactor
- Description: introduced `ApplyEnhancementAttributeStage()` and migrated all 38 direct calls. The Chinese method remains the unchanged item-enhancement implementation and compatibility API.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-099

- Date: 2026-08-28
- Files: `NpcClass.cs`, `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `World.cs`
- Line range: `NpcClass.cs` 4559-4564; direct call sites in the listed files
- Change type: code refactor
- Description: introduced `BroadcastData(...)` and migrated 4 direct NPC broadcast callers. The original Chinese method retains the packet broadcast implementation.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-100

- Date: 2026-08-28
- Files: `NpcClass.cs`, `Players.cs`, `World.cs`
- Line range: `NpcClass.cs` 585-590 and 887-892; direct call sites in `Players.cs` and `World.cs`
- Change type: code refactor
- Description: introduced `SendCurrentHealth()` and `SendSpawnDataToNearbyPlayers()`, then migrated 10 direct callers. Legacy Chinese methods and network packet implementations remain unchanged.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-101

- Date: 2026-08-28
- Files: `HcItimesClass.cs`, `LoaiVatPham.cs`, `Players.cs`, `PlayersBes.cs`, `灵兽类.cs`
- Line range: `HcItimesClass.cs` 472-477; `LoaiVatPham.cs` 1761-1766; direct call sites in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `CalculateAttributes()` and `CalculateItemAttributes(...)`, then migrated all 34 direct callers. Chinese methods retain the original calculation implementations and compatibility surface.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-102

- Date: 2026-08-28
- Files: `Players.cs`, `NpcClass.cs`, `LoaiTrangThaiBatThuong.cs`, `frmRobot.cs`, `ThreadWithState.cs`
- Line range: `Players.cs` 1502, 37139-37149, 48299-48432, 73074-73084, 74215-74225, 75919; direct linked callers in the listed files
- Change type: code refactor and compatibility audit
- Description: introduced main-character lifecycle English bridges and migrated 16 direct callers. A post-replacement audit explicitly preserved `假人人物登陆(...)` and `换线人物登陆(...)`, and verified the three bridges delegate to legacy implementations without recursive calls.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-103

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1680-1767, 31926-31936, 34041-34077, 50100-50110, 50329-50339, 50566-50576, 52923-52933, 53507-53517, 55955-55965
- Change type: code refactor and compatibility audit
- Description: introduced eight English trade-workflow bridges and migrated 22 direct calls. The original Chinese methods retain all packet parsing, transaction state mutation, and compatibility behavior.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-104

- Date: 2026-08-28
- Files: `Players.cs`, `ItemInfo.cs`, `PlayersBes.cs`, `RWSXB.cs`, `全服叠加数.cs`
- Line range: `Players.cs` 1677-1701, 2677-2687, 54191-54201, 54520-54530, 55042-55169; direct callers in the listed files
- Change type: bulk mechanical code refactor and compatibility audit
- Description: introduced seven English warehouse-workflow bridges and migrated 60 direct callers. Existing Chinese methods retain packet parsing, item movement, and data initialization behavior.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-105

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1945-1957, 9362-9791
- Change type: code refactor and compatibility audit
- Description: introduced seven English crafting-workflow bridges and migrated 16 direct callers. Existing Chinese methods retain all packet parsing, crafting, disassembly, and item-consumption behavior.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-106

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 503-513, 12598-12906, 68195-68255
- Change type: code refactor and compatibility audit
- Description: introduced five English item-operation bridges and migrated 10 direct callers. Existing Chinese methods retain all packet parsing, item deletion, Talisman, and recycling behavior.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-107

- Date: 2026-08-28
- Files: `Players.cs`, `EvePVPClass.cs`, and linked movement callers
- Line range: `Players.cs` 458-617, 4209-4219, 39086-39106, 39898-39908, 72233-72287, 73697-73707; direct callers in the listed modules
- Change type: bulk mechanical code refactor and compatibility audit
- Description: introduced nine English movement, PvP, emote, and character-glow bridges and migrated 50 direct callers. Existing Chinese methods retain packet parsing and state updates.
- Verification: wrapper and overloaded-emote audits found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-108

- Date: 2026-08-28
- Files: `Players.cs`, `NpcClass.cs`, `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `World.cs`, `TMTool\\DAO\\BoiCanhDAO.cs`
- Line range: `Players.cs` 478-654 and direct callers through 66501-77055; linked call sites in the listed files
- Change type: bulk mechanical code refactor and compatibility audit
- Description: introduced five English auto-combat, item-prompt, and nearby-broadcast bridges and migrated 90 direct callers. Existing Chinese methods retain timer, packet, and broadcast behavior.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-109

- Date: 2026-08-28
- Files: `Players.cs`, `PlayersBes.cs`, `RWSXB.cs`
- Line range: `Players.cs` 982-1240 and linked direct callers
- Change type: code refactor and compatibility audit
- Description: introduced five English reward and additional-status bridges and migrated 12 direct callers. Chinese methods remain the original implementations.
- Verification: post-replacement wrapper audit found no recursive bridge calls; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-110

- Date: 2026-08-28
- Files: `Players.cs`, `MissionClass.cs`, `ScriptClass.cs`
- Line range: `Players.cs` 3850-4160; direct `Players` callers in `MissionClass.cs` and `ScriptClass.cs`
- Change type: code refactor
- Description: introduced seven English job skill-book bridges and migrated 11 callers targeting `Players`. Script/Lua legacy APIs with matching names remain unchanged for compatibility.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-111

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1438-1518 and packet-dispatch callers
- Change type: code refactor
- Description: introduced three English connection-handshake bridges and migrated direct callers. Chinese methods remain the packet implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-112

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1894-2495
- Change type: code refactor
- Description: introduced English party, marker-emote, and rose-gift bridges, then migrated 7 signature-specific callers. Legacy Chinese overloads remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-113

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1824-2034 and 2798-2933
- Change type: code refactor
- Description: introduced English bridges for three guild and training-ground packet handlers and migrated their dispatch callers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-114

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 2010-2011 and 3200-3600
- Change type: code refactor
- Description: introduced English bridges for auxiliary equipment and Honor Hall packet handlers, then migrated four direct callers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-115

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `Players.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `SendItem.cs`
- Line range: `PlayersBes.cs` 22917-22931 and compatible direct callers
- Change type: bulk mechanical code refactor and inheritance audit
- Description: introduced overloaded `BroadcastDataToNearbyPlayers(...)` bridges and migrated 57 player-side callers. Five `NpcClass` callers were intentionally restored to legacy APIs because `NpcClass` does not inherit `PlayersBes`.
- Verification: initial build identified the inheritance boundary; final `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-116

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 4382-4439 and 5144-5150
- Change type: code refactor
- Description: introduced `HandleQuestServerSwitch(...)` and migrated all 20 contiguous dispatcher branches. The Chinese method remains the implementation.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-117

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 4317-4778
- Change type: code refactor
- Description: introduced English quest-system bridges and migrated five direct handler/helper callers while preserving the Chinese implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-118

- Date: 2026-08-28
- Files: `Players.cs`, `MissionClass.cs`, `ScriptClass.cs`
- Line range: `Players.cs` 4288-4294 and direct callers in the listed files
- Change type: code refactor and declaration audit
- Description: introduced `LearnNewQigong(...)` and migrated 21 direct player-side callers. The Chinese implementation remains intact; a mechanical declaration collision was corrected before verification.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-119

- Date: 2026-08-28
- Files: `Players.cs`, `MissionClass.cs`
- Line range: `Players.cs` 4244-4282 and direct callers in `MissionClass.cs`
- Change type: code refactor
- Description: introduced fourth-job skill-book and counter-qigong English bridges, then migrated three direct Mission callers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-120

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 2443-2758, 8143-8965, and other direct caller regions
- Change type: bulk mechanical code refactor
- Description: introduced overloaded `SendCouplePrompt(...)` bridges and migrated 128 direct callers in `Players.cs`. Chinese overloads remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-121

- Date: 2026-08-28
- Files: `PlayersBes.cs`, `Players.cs`
- Line range: `PlayersBes.cs` 18875-18880 and direct callers in `Players.cs`
- Change type: code refactor
- Description: introduced `UpdateCoupleSystem(...)` and migrated 16 direct player-side callers. The Chinese method remains the implementation.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-122

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 8206-8230 and 8903-8960
- Change type: code refactor
- Description: introduced English bridges for couple flower and couple requests, then migrated two direct callers.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-123

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 8694-9088
- Change type: code refactor
- Description: introduced English wedding eligibility bridges and migrated four direct checks. Chinese methods remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-124

- Date: 2026-08-28
- Files: `Players.cs`
- Line range: `Players.cs` 1903-2031 and 9264-10010
- Change type: code refactor
- Description: introduced five English special-consumable and crafting-skill bridges and migrated six direct callers. Chinese methods remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-125

- Date: 2026-08-29
- Files: `Players.cs`, `MissionClass.cs`, `LoaiTrangThaiThem.cs`, `灵兽类.cs`
- Line range: `Players.cs` 11087-11092 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `UpdatePetHealthManaSp()` and migrated 44 direct callers. The Chinese method remains the synchronization implementation.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-126

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 10667-11125 and direct callers
- Change type: code refactor
- Description: introduced eight English pet action and summon bridges and migrated 21 direct callers. Chinese methods remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-127

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 391-10630 and direct callers
- Change type: code refactor
- Description: introduced `ClearPetStatusList()` and `ClearPetStatus()`, then migrated 12 direct callers. Chinese methods remain the implementations.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-128

- Date: 2026-08-29
- Files: `Players.cs`, `MissionClass.cs`, `NpcClass.cs`, `灵兽类.cs`
- Line range: `Players.cs` 11263-11346 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced `UpdatePetExperienceAndTraining()`, `UpdatePetSkillsAndStatus()`, and `UpdatePetWeight()`, then migrated 57 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-129

- Date: 2026-08-29
- Files: `Players.cs`, `NpcClass.cs`, `灵兽类.cs`
- Line range: `Players.cs` 11354-11466 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced English combat-metric, pet level-up prompt, and recharge-ranking bridges, then migrated 9 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-130

- Date: 2026-08-29
- Files: `Players.cs`, `帮派战_血战.cs`, `帮派战_门战.cs`
- Line range: `Players.cs` 11516-12226 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced nine English bridges for the guild-war workflow and migrated 35 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-131

- Date: 2026-08-29
- Files: `Players.cs`, `帮派战_门战.cs`
- Line range: `Players.cs` 11779-12228 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced five English artifact-equipment and system-countdown bridges, then migrated 20 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-132

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 12367-13098 and direct callers
- Change type: bulk mechanical code refactor
- Description: introduced eight English bridges for guild administration, appearance changes, and experience-penalty recovery, then migrated 16 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-133

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 12263-13084 and direct callers
- Change type: selective mechanical code refactor
- Description: introduced six English bridges for guild identity operations and Earth Talisman data synchronization, then migrated 8 direct callers. Static `RxjhClass` APIs remain unchanged.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-134

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 13360-14089 and direct callers
- Change type: bulk mechanical code refactor
- Description: introduced eight English bridges for consumable-state management and talisman opening, then migrated 26 direct callers. The pre-existing Earth Talisman use bridge remains compatible.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-135

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 15216-15278 and direct callers
- Change type: bulk mechanical code refactor
- Description: introduced English crafting-unlock, cash-crafting, and death-revival bridges, then migrated 81 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-136

- Date: 2026-08-29
- Files: `Players.cs`, `离线打架系统.cs`
- Line range: `Players.cs` 15359-15608 and direct callers in the listed files
- Change type: bulk mechanical code refactor with targeted collision repair
- Description: introduced eleven English core-crafting bridges and migrated 617 direct callers. Restored four specialized `灵宠合成提示` and `炼金合成提示` calls that must retain their distinct legacy APIs.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-137

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 26011-27023 and 75845-75872
- Change type: bulk mechanical code refactor
- Description: introduced English pet-crafting and alchemy-crafting prompt bridges, then migrated 4 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-138

- Date: 2026-08-29
- Files: `Players.cs`, `SendItem.cs`
- Line range: `Players.cs` 1778 and 32233-33015, plus direct callers in `SendItem.cs`
- Change type: selective mechanical code refactor
- Description: introduced seven English bridges for standard-store and security-code workflows, then migrated 46 direct callers. Yuan Bao personal-store APIs remain unchanged; the packet-entry overload dispatch was corrected after build feedback.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-139

- Date: 2026-08-29
- Files: `Players.cs`, `frmRobot.cs`
- Line range: `Players.cs` 1567 and 33043-33427; direct robot callers in `frmRobot.cs` 278-311
- Change type: targeted code refactor
- Description: introduced four English connection and robot-login bridges, then migrated 5 direct callers without modifying Chinese diagnostic strings.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-140

- Date: 2026-08-29
- Files: `Players.cs`, `frmRobot.cs`, `World.cs`
- Line range: `Players.cs` 33422-33665 and direct callers in the listed files
- Change type: bulk mechanical code refactor
- Description: introduced five English robot-automation bridges and migrated 8 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-141

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 33659-33843 and direct callers
- Change type: bulk mechanical code refactor
- Description: introduced three English robot-movement bridges and migrated 5 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-142

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 1586-1593 and 34680-34815
- Change type: targeted code refactor and duplicate bridge repair
- Description: introduced English bridges for remote skill transfer, version validation, and server-switch validation, then migrated 3 dispatch callers. Removed a duplicate `CloseTradeWindow()` bridge declaration; the retained bridge delegates to the Chinese implementation.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-143

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 1579 and 34866-35000
- Change type: targeted code refactor
- Description: introduced six English bridges for the character-deletion workflow and migrated 7 direct callers. SQL commands and packet payloads remain unchanged in legacy implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-144

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 1582 and 35019-35024
- Change type: targeted code refactor
- Description: introduced `HandleCharacterCreation()` and migrated the creation packet dispatcher. Chinese implementation, SQL, and packet payload remain unchanged.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-145

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 1564-1687, 1989-2094, and 35117-36490
- Change type: targeted code refactor
- Description: introduced four English bridges for character rename and query packet handlers, then migrated 6 dispatchers. Chinese implementations, SQL, and packet payloads remain unchanged.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-146

- Date: 2026-08-29
- Files: `Players.cs`, `MissionClass.cs`
- Line range: `Players.cs` 5520-5821 and 35254-36410, plus direct callers in `MissionClass.cs`
- Change type: bulk mechanical code refactor
- Description: introduced nine English job-change and quest-item bridges, then migrated 43 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-147

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 36936-36965 and 37420-37428, plus direct callers
- Change type: bulk mechanical code refactor
- Description: introduced three English title-medicine bridges and migrated 66 direct callers. Chinese methods remain the implementations.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-148

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 1846 and 37405-37492
- Change type: workflow entry-point refactor
- Description: introduced English guild-member observation and honor-control entry points. SQL access to `TBL_XWWL_GuildMember`, `World.门派成员list`, online-member iteration, and broadcasts remain unchanged.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-149

- Date: 2026-08-29
- Files: `Players.cs`
- Line range: `Players.cs` 36769-37324 and direct callers
- Change type: large state-synchronization refactor
- Description: introduced ten English bridges for player state synchronization. Chinese implementations and packet behavior remain unchanged.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-150

- Date: 2026-08-29
- Files: `Players.cs`, `Connect.cs`, `ThreadWithState.cs`
- Line range: `Players.cs` 33152-34291 and 34301, `Connect.cs` 168-185 and 381-627, `ThreadWithState.cs` 52
- Change type: protocol-safe workflow refactor
- Description: introduced English wrappers for GS account-login, server-switch account-login, user-login recheck, and server-switch character-login; migrated the traced `Connect` and `ThreadWithState` callers to the new entry points while preserving LS text commands and the original Chinese implementations.
- Verification: wrapper-recursion and protocol-boundary audits passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch REF-151

- Date: 2026-08-29
- Files: `Players.cs`, `Connect.cs`
- Line range: `Players.cs` 1570, 1624, 1720, 29822, 30352, 30405, 30475, 30730, 30802, 35265, 36734-36762, 53664-53665; `Connect.cs` 393, 399, 832-899
- Change type: session teardown and disconnect refactor
- Description: promoted `CharacterRelog(...)` and `HandleExitGame(...)` as English session-teardown entry points, added English LS kick wrappers in `Connect.cs`, and migrated traced packet-dispatch plus gameplay callers without changing opcodes, packet bytes, or LS command strings.
- Verification: wrapper-recursion audit passed; `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed again with 134 warnings and 0 errors

### Batch DOC-150

- Date: 2026-08-29
- Files: `refactor-english-migration-plan.md`, `rxjhserver-progress-log.md`, `rxjhserver-change-ledger.md`
- Line range: appended 2026-08-29 protocol and batch notes
- Change type: documentation update
- Description: recorded the inter-server/client protocol mapping, the completed `REF-150` and `REF-151` batches, and the next login/session refactor priority.
- Verification: documentation updated successfully

### Batch REF-152

- Date: 2026-08-29
- Files: `loginServer\\loginServer\\loginServer\\World.cs`, `WGHandler.cs`, `Form1.cs`, `Listener.cs`, `Player.cs`, `SockClient.cs`, `userlist.cs`
- Line range: `World.cs` login/session helper region, `WGHandler.cs` gateway handshake branch, plus traced callers in the listed LoginServer files
- Change type: mirrored cross-server API refactor
- Description: added English wrappers for LoginServer login/session workflow and migrated traced callers so the LS-side C# API surface matches the new GS-side English naming direction while preserving all text command literals and runtime behavior.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed for `loginServer.csproj` with 2 warnings and 0 errors; `RxjhServer.csproj` also passed afterward with 2 warnings and 0 errors in the incremental build path

### Batch DOC-151

- Date: 2026-08-29
- Files: `refactor-english-migration-plan.md`, `rxjhserver-progress-log.md`, `rxjhserver-change-ledger.md`
- Line range: appended LoginServer synchronization notes
- Change type: documentation update
- Description: recorded the new LoginServer wrapper-synchronization batch, its preserved protocol boundaries, and the post-change build results for both LS and GS.
- Verification: documentation updated successfully

### Batch REF-153

- Date: 2026-08-29
- Files: `loginServer\\loginServer\\loginServer\\World.cs`, `SockClient.cs`, `Form1.cs`, `Player.cs`, `userlist.cs`
- Line range: `World.cs` server/query helper region, `SockClient.cs` dispatcher/query branches and appended handlers, plus traced callers in `Form1.cs`, `Player.cs`, and `userlist.cs`
- Change type: mirrored dispatcher refactor
- Description: deepened the LoginServer-side English API migration by routing server lookup, player lookup, account lookup, disconnect, and selected logout/server-connect dispatch through English helpers and handlers while preserving all LS/GS command literals and DB behavior.
- Verification: `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed for `loginServer.csproj` with 2 warnings and 0 errors; `RxjhServer.csproj` also passed afterward with 2 warnings and 0 errors in the incremental build path

### Batch DOC-152

- Date: 2026-08-29
- Files: `refactor-english-migration-plan.md`, `rxjhserver-progress-log.md`, `rxjhserver-change-ledger.md`
- Line range: appended dispatcher-synchronization notes and next-priority updates
- Change type: documentation update
- Description: recorded the broader LoginServer dispatcher/query-path synchronization batch and the next mirrored LS/GS login-session refactor targets.
- Verification: documentation updated successfully

### REF-154

- Date: 2026-08-29
- Scope: LoginServer World and GS Connect session paths
- Change type: cross-server canonical API synchronization
- Description: English implementations now own registration, logout, queries, kick routing, disconnect, recheck, login, and hand-off; Chinese names remain wrappers.
- Compatibility: protocol strings, SQL/schema, packet framing/payloads/opcodes, and Lua exports unchanged.
- Verification: both Debug|x86 builds passed with 0 errors.

### REF-155

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: GS canonical login/handoff API
- Description: English now owns connection login and server-switch account-login implementations; Chinese names delegate to English wrappers.
- Compatibility: SQL, wire commands, packet data, opcodes, and Lua exports unchanged.
- Verification: GS and LoginServer Debug|x86 builds passed.

### REF-156

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: GS character hand-off compatibility migration
- Description: English implementations now own recheck, character server-switch login, and exit handling; Chinese names delegate to English.
- Compatibility: client packet bytes, opcodes, logout text, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-165

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: large guild/talisman/crafting migration
- Description: 20 public methods now use English canonical implementations with Chinese compatibility wrappers.
- Compatibility: SQL/schema, packet bytes, opcodes, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-166

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: large party/chat/task migration
- Description: 22 related party, mentor-task, shout, emote, and chat methods now use English canonical implementations with Chinese compatibility wrappers.
- Compatibility: packet bytes, opcodes, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-162

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: large gameplay helper migration
- Description: 21 public gameplay methods now use English canonical implementations with Chinese compatibility wrappers; two symbol collisions were resolved by packet-specific English names.
- Compatibility: packet bytes, opcodes, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-163

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: large task/reward API migration
- Description: 20 task, reward, claim, and progression methods now use English canonical implementations with Chinese wrappers.
- Compatibility: SQL/schema, packet bytes, opcodes, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-164

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: large crafting/gathering/pet API migration
- Description: 20 public gameplay handlers now use English canonical implementations with Chinese wrappers; three collisions were resolved with explicit legacy names.
- Compatibility: packet bytes, opcodes, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-157

- Date: 2026-08-29
- Scope: LoginServer World caller audit
- Change type: caller synchronization
- Description: removed the remaining direct internal call to the Chinese player-query API and verified GS/LS connection wrappers have no recursive call path.
- Compatibility: Chinese wrappers, protocol strings, packet data, SQL/schema, and Lua exports preserved.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-158

- Date: 2026-08-29
- Scope: `RxjhServer\\Connect.cs`
- Change type: notification dispatcher canonical API
- Description: introduced English canonical `BroadcastServerShout(...)` with Chinese compatibility wrapper.
- Compatibility: wire commands, message payloads, SQL/schema, packet data, and Lua exports unchanged.
- Verification: GS Debug|x86 passed with 0 errors.

### REF-159

- Date: 2026-08-29
- Scope: `RxjhServer\\Connect.cs`
- Change type: notification dispatcher migration
- Description: six notification implementations now use English canonical names with Chinese compatibility wrappers.
- Compatibility: LS/GS command strings, payloads, SQL/schema, packet data, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-160

- Date: 2026-08-29
- Scope: `loginServer\\Player.cs`
- Change type: client authentication and server-list handler migration
- Description: moved four packet handlers and their internal dispatch calls to English canonical names; Chinese wrappers remain available.
- Compatibility: packet bytes/offsets, SQL, protocol behavior, and external exports unchanged.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors.

### REF-161

- Date: 2026-08-29
- Scope: `loginServer\\Player.cs`
- Change type: client authentication and server-list batch
- Description: six login/server-list packet and packet-builder implementations are now English canonical; Chinese compatibility wrappers remain.
- Compatibility: packet layout, offsets, SQL, protocol strings, and external exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors.

### REF-167

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation backfill
- Description: added Vietnamese purpose comments immediately above 20 English character lifecycle, status, title, server-switch, guild, and honor methods.
- Compatibility: Chinese wrappers, packet layout/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 0 errors/0 warnings; GS Debug|x86 0 errors/134 existing warnings.

### REF-168

- Date: 2026-08-29
- Scope: `loginServer\Player.cs`, `loginServer\World.cs`
- Change type: mandatory Vietnamese documentation backfill
- Description: documented 22 English authentication, server-list, online-session, kick, disconnect, lookup, and server-switch methods.
- Compatibility: Chinese wrappers, packet layout/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 0 errors/0 warnings; GS Debug|x86 0 errors/2 existing warnings.

### REF-169

- Date: 2026-08-29
- Scope: `loginServer\World.cs`, `loginServer\SockClient.cs`
- Change type: session and hand-off canonicalization
- Description: English implementations now own player hand-off completion and server lookup; internal kick/disconnect callers use English names; Chinese entry points are compatibility wrappers.
- Compatibility: `用户踢出|...`, `用户踢出ID|...`, `复查用户登陆|...`, SQL/schema, and packet surfaces unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-191

- Date: 2026-08-29
- Scope: `loginServer\TcpServer.cs`, `loginServer\ThreadSafeDictionary.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English native TCP and thread-safe collection methods.
- Compatibility: callback/API signatures, framing, payloads, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-188

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English foundational player and packet methods.
- Compatibility: logic, wrappers, signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-189

- Date: 2026-08-29
- Scope: `loginServer\WGServer.cs`, `loginServer\WGSockClient.cs`, `loginServer\AtServerConnect.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English gateway and transport methods.
- Compatibility: gateway framing, commands, payloads, SQL/schema, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-190

- Date: 2026-08-29
- Scope: `loginServer\TcpServer.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English TCP listener, send-buffer, file-transfer, disconnect, and address methods.
- Compatibility: TCP signatures, framing, payloads, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-187

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English core lifecycle, packet, combat, and status methods.
- Compatibility: logic, signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-170

- Date: 2026-08-29
- Scope: `RxjhServer\Connect.cs`
- Change type: GS command dispatcher canonicalization
- Description: six notification dispatcher callers now invoke English canonical methods; English auth/hand-off/broadcast/kick methods received mandatory Vietnamese comments; touched Chinese methods are compatibility wrappers.
- Compatibility: protocol command strings, packet payload/opcodes, SQL/schema, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 0 errors/0 warnings; GS Debug|x86 0 errors/134 existing warnings.

### REF-171

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: trade, shop, warehouse, and item caller migration
- Description: 14 internal callers now use English canonical methods; related English methods have mandatory Vietnamese business comments.
- Compatibility: overloaded item signatures, Chinese wrappers, packet payload/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-172

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory documentation follow-up
- Description: documented English character packet handlers and labeled touched Chinese entry points as compatibility wrappers.
- Compatibility: character movement/login/teleport logic, packet payload/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-173

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English pet, guild-war, guild lifecycle, and hair customization methods.
- Compatibility: method signatures, overloads, packet surfaces, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-174

- Date: 2026-08-29
- Scope: `loginServer\SockClient.cs`
- Change type: framed transport English canonicalization
- Description: renamed the `CC99 + length` transport implementation to `SendFramedPacket`; `Sendd` now uses it and Chinese `发送` is a compatibility wrapper.
- Compatibility: framing bytes, length field, encoding, command strings, payload, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-175

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: timed-item effect canonicalization
- Description: moved `HieuQuaMoiCuaThuoc` implementation to `ApplyTimedItemEffect` with English parameters; retained a Chinese compatibility wrapper for existing callers.
- Compatibility: opcode `17153`, packet field order, payload behavior, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-176

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: title medicine canonicalization
- Description: moved the two title medicine implementations to `AddTitleMedicine` and `ExtendTitleMedicine`, including English local variables and parameters; Chinese compatibility wrappers retained.
- Compatibility: title item behavior, effect opcode/fields, packet payload, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-177

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English store, security, connection, and robot automation methods.
- Compatibility: logic, packet surfaces, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-178

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: character status helper canonicalization
- Description: `CheckWalkRunMode` and `SendPetCount` now own their English implementations; Chinese entry points are compatibility wrappers.
- Compatibility: opcode `1536`, packet payload/layout, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-180

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: title-type packet canonicalization
- Description: introduced English `GetTitleTypeCore` for title packet construction; public English flow is preserved and the Chinese method is a compatibility wrapper.
- Compatibility: item IDs, state values, opcode `17153`, packet field order, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-181

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: title lifecycle canonicalization
- Description: moved title restoration and martial-merit item application behind English core methods; Chinese entry points are compatibility wrappers.
- Compatibility: title state, effect calls, packet fields, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-182

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: honor packet canonicalization
- Description: moved honor update processing to English `HandleHonorUpdateCore`; Chinese `更新荣誉` remains a compatibility wrapper.
- Compatibility: packet offsets, honor state behavior, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-183

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: server-time and scene canonicalization
- Description: moved time/scene packet construction to English `UpdateServerTimeAndSceneCore`; Chinese entry point retained as compatibility wrapper.
- Compatibility: time values, scene flags, packet offsets/payload, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-179

- Date: 2026-08-29
- Scope: `loginServer\SockClient.cs`, `loginServer\WGHandler.cs`, `loginServer\World.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English LoginServer connection, transport, gateway, configuration, queue, and account-query methods.
- Compatibility: framing, commands, packet payload, SQL/schema, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-184

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English trade, validation, item, skill, combat, emote, PvP, class, and pet-crafting methods.
- Compatibility: method signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-185

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English character lifecycle, job-change, quest reward, trade closure, and validation methods.
- Compatibility: method logic/signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-186

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English item, talisman, timed-status, crafting, revival, and enhancement methods.
- Compatibility: overloads, packet payloads/opcodes/offsets, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.

### REF-187

- Date: 2026-08-29
- Scope: `RxjhServer\Players.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 21 English party, rose, faction, medicine, equipment, training, honor-ranking, scripted-item, and skill-book methods.
- Compatibility: comment-only; method logic/signatures, overloads, packet payloads/opcodes/offsets, SQL/schema, protocol strings, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### REF-200

- Date: 2026-08-29
- Scope: `RxjhServer\World.cs`
- Change type: English API migration
- Description: canonicalized 20 reward, ranking, event, and data-loader methods with Vietnamese business comments.
- Compatibility: retained Chinese `wrapper tương thích` methods; SQL, packet hex/payload/offsets, timers, event behavior, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### REF-192

- Date: 2026-08-29
- Scope: `RxjhServer\Connect.cs`, `loginServer\WGSockClient.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English connection/session methods with business-purpose comments.
- Compatibility: socket framing, packet payloads/opcodes, SQL/schema, Chinese wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 134 existing warnings.

### REF-193

- Date: 2026-08-29
- Scope: `loginServer\World.cs`, `loginServer\Player.cs`, `loginServer\SockClient.cs`, `RxjhServer\Connect.cs`, `RxjhServer\World.cs`
- Change type: synchronized English API migration
- Description: completed the 20-method kick/session/hand-off batch and removed duplicate Chinese implementations where English canonical methods already existed.
- Compatibility: Chinese entry points retained as one-way compatibility wrappers; command strings, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 134 existing warnings.

### REF-194

- Date: 2026-08-29
- Scope: LoginServer socket lifecycle files
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English socket lifecycle and callback methods.
- Compatibility: socket API/framing, packet payloads/opcodes, SQL/schema, wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### REF-195

- Date: 2026-08-29
- Scope: `loginServer\ATPlayerHandler.cs`
- Change type: English API migration
- Description: canonicalized 10 physical/magic AT attack handlers and migrated their parameter references to English.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; packet offsets/payloads, delegate signatures, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### REF-196

- Date: 2026-08-29
- Scope: `RxjhServer\World.cs`
- Change type: English API migration
- Description: canonicalized 10 player lookup and global broadcast implementations with English parameters.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; message text, packet behavior, overloads, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### REF-197

- Date: 2026-08-29
- Scope: `RxjhServer\World.cs`
- Change type: English API migration
- Description: canonicalized 10 GS event startup methods and migrated callers through English implementations.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; event logic, timers, protocol strings, packet payloads, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### REF-190

- Date: 2026-08-29
- Scope: `loginServer\World.cs`, `loginServer\SockClient.cs`, `loginServer\Player.cs`
- Change type: synchronized English API migration in progress
- Description: canonicalized six LoginServer kick/session helper methods and migrated verified internal callers.
- Compatibility: Chinese wrappers retained; SQL/schema, protocol strings, packet payloads/opcodes/offsets, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 warnings and GS 134 existing warnings.

### REF-191

- Date: 2026-08-29
- Scope: `RxjhServer\Connect.cs`
- Change type: synchronized English API migration in progress
- Description: moved user-id kick logic to `HandleUserKickByUserIdCore` and migrated the English public caller to the canonical core.
- Compatibility: `用户踢出ID` retained as a `wrapper tương thích`; command text and session behavior unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### REF-188

- Date: 2026-08-29
- Scope: `loginServer\TcpServer.cs`, `loginServer\ThreadSafeDictionary.cs`
- Change type: mandatory Vietnamese documentation alignment
- Description: documented 20 English native TCP and thread-safe collection methods.
- Compatibility: comment-only; signatures, overloads, locking, packet payloads/opcodes, SQL/schema, protocol strings, wrappers, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS 2 existing warnings.

### REF-189

- Date: 2026-08-29
- Scope: `loginServer\World.cs`, `loginServer\Form1.cs`, `loginServer\SockClient.cs`, `RxjhServer\World.cs`, `RxjhServer\Form1.cs`
- Change type: synchronized English API migration
- Description: canonicalized 20 related LoginServer/GS session, inter-server message, and party-registration methods and migrated internal callers.
- Compatibility: Chinese compatibility wrappers retained; protocol strings, payloads/opcodes/offsets, SQL/schema, overload behavior, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Batch DOC-VI-001

- Date: 2026-08-29
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\PlayersBes.cs`
- Line range: 6325-6331, 7002-7008, 7182-7231, 7242-7349, 7362-7475, 14378-14394, 15333-15349, 15405-15421, 17001-17017, 17143-17159, 17963-17978, 18414-18418, 18751-18756, 19637-19739, 20059-20333, 20428-20432, 22472-22543, 22565-22593, 22605-22633, 22679-22709, 22889-22894, 23177-23181, 24101-24105, 24924-24929
- Change type: Vietnamese documentation (XML doc comments)
- Description: added 56 Vietnamese summary doc comments covering class core lifecycle (Clear, constructor), state lookups (GetSTQG/GetAddState/GetAddStateNew/GetAbnormalState/GetFZQG/PrivateState), buff add/remove helpers, ban helpers, item-duplication checks, character/equipment/base-data calculators + English bridges, experience/money/skill updaters + bridges, DB persistence (LuuDuLieuCash/LuuDuLieuNhanVat), Get*Codesbyte serializers, inventory helpers (GetInventoryItem/EmptySlot/ItemPosition/Find_Package_Empty/Positions/Count, GetCharacterItemType x2), ThongBaoSuDungThuocMoi, SendFlowerAnnouncement, kickidlog, DUOC_KIEN_HANG_RONG_VI_TRI.
- Compatibility: comment-only; no signatures, logic, packet opcodes/payloads, offsets, SQL, protocol strings, wrappers, or Lua exports changed.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after batch.
- Note: PlayersBes.cs only; Players.cs intentionally untouched because another session was concurrently editing it (write-conflict avoidance).

### Batch DOC-VI-002

- Date: 2026-08-29
- File: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- Line range: 4292-4298, 4928-4933, 4983-4988, 4995-5001, 6070-6076, 6118-6123, 6202-6207, 6431-6436, 6544-6549, 6585-6590, 7452-7458, 7535-7540, 7574-7579, 7631-7636, 7689-7694, 7798-7803, 7994-8000, 8069-8074, 8137-8142, 8202-8207, 8858-8863, 8938-8943, 9109-9114, 9143-9148, 9177-9183, 9243-9248, 9326-9331, 9440-9445, 9557-9564, 9605-9610, 9637-9642, 10454-10460, 10501-10505, 10511-10516
- Change type: Vietnamese documentation (XML doc comments)
- Description: added 34 Vietnamese summary doc comments covering: world lifecycle (World constructor with timer registration), script engine (SetScript), configuration (ReadIntFromConfig, SetConfig, SetConfig2 database connections), data loaders (SetWxLever, SetJianc, SetLjcz, SetQG, SetKill, SetLever, SetMover, SetKONGFU, SetBbgItem, SetItme, SetShop, SetDrop, Set_GSDrop, SetBossDrop, SetOpen, SetMonSter, SetNpc), NPC/monster management (delNpc, delBoss, AddBossEveNpc, AddNpc, AddNpcboss, SerNpc), DB queue (ProcessSqlQueue), utilities (ZRape, GetRandomSeed, ChrW, CP1258ToUni), and the ADDCASH reconciliation timer (WorldEventTimer1minute).
- Compatibility: comment-only; no signatures, logic, packet opcodes/payloads, offsets, SQL, protocol strings, wrappers, or Lua exports changed.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after each of the 3 sub-batches.

### REF-198

- Date: 2026-08-29
- Scope: `RxjhServer\World.cs`
- Change type: English API migration
- Description: canonicalized 10 extended event startup methods with Vietnamese business comments.
- Compatibility: retained Chinese `wrapper tương thích` methods; event state, timers, protocol strings, packet payloads, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.
- Note: conflict-guard applied — checked World.cs LastWriteTime before each sub-batch; file was previously touched by another session at 10:38 (REF-189) but remained stable during this documentation work.

### REF-199

- Date: 2026-08-29
- Scope: `RxjhServer\World.cs`
- Change type: English API migration
- Description: canonicalized 10 reward, ranking, broadcast, and event helper methods.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; SQL, packet hex/payload/offsets, overloads, event behavior, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.
### REF-201

- Date: 2026-08-29
- Scope: `RxjhServer\LoaiVatPham.cs`, `RxjhServer\Players.cs`, `RxjhServer\PlayersBes.cs`
- Change type: English API migration
- Description: synchronized item getter, type/position/name, pet-item attribute, item-attribute, and base-attack APIs; English methods carry Vietnamese business comments.
- Compatibility: retained Chinese entry points as one-way `wrapper tương thích`; no changes to item bytes, packet offsets, SQL/schema, or Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 2 pre-existing framework warnings.
### REF-202

- Date: 2026-08-29
- Scope: `RxjhServer\HcItimesClass.cs`
- Change type: English API migration
- Description: canonicalized composite-item attribute, quantity, ID, global-ID, and enhancement-stage APIs with Vietnamese business comments.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved item byte offsets, attribute encoding, SQL/schema, packet protocol, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-227

- Date: 2026-08-29
- Scope: GS `Players.cs` character deletion/list-exit handlers
- Change type: English API migration
- Description: canonicalized three rejection/notification implementations with Vietnamese business comments and English caller routing.
- Compatibility: retained three Chinese `wrapper tương thích` methods; preserved packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-229

- Date: 2026-08-29
- Scope: GS `Players.cs` player timer/status handlers
- Change type: English API migration
- Description: canonicalized five auto-attack, auto-coordinate, abnormal-status, and timed-item implementations with Vietnamese business comments.
- Compatibility: retained five Chinese `wrapper tương thích` methods; preserved timer behavior, packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-228

- Date: 2026-08-29
- Scope: GS `Players.cs` packet and player-status handlers
- Change type: English API migration
- Description: canonicalized position, inventory-delete, item-prompt, heartbeat, and status-cleanup implementations with Vietnamese business comments.
- Compatibility: retained 6 Chinese `wrapper tương thích` methods; preserved packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-220

- Date: 2026-08-29
- Scope: LoginServer `playerS.cs`; GS `Connect.cs` and `Players.cs`
- Change type: English API/state migration
- Description: added English session-state properties and canonicalized hand-off/connect methods with Vietnamese business comments.
- Compatibility: retained Chinese aliases and `wrapper tương thích`; preserved command strings, packet payloads/opcodes/offsets, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-226

- Date: 2026-08-29
- Scope: GS `Players.cs` character list and rename handlers
- Change type: English API migration
- Description: canonicalized list-loading and rename implementations and migrated English dispatch paths with Vietnamese business comments.
- Compatibility: retained Chinese `wrapper tương thích` methods; preserved packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-225

- Date: 2026-08-29
- Scope: GS `Players.cs` character lifecycle handlers
- Change type: English API migration
- Description: canonicalized six character deletion/creation/existence/list-return implementations with Vietnamese business comments and English dispatch paths.
- Compatibility: retained six Chinese `wrapper tương thích` methods and both delete overloads; preserved packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-224

- Date: 2026-08-29
- Scope: GS `Players.cs` login/configuration handlers
- Change type: English API migration
- Description: canonicalized 6 ID/version/configuration/character-login/IP handlers with Vietnamese business comments.
- Compatibility: retained 6 Chinese `wrapper tương thích` methods; preserved packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-223

- Date: 2026-08-29
- Scope: GS `Players.cs` login and hand-off handlers
- Change type: English API migration
- Description: canonicalized ID/version validation, configuration, character-login, and login-IP handlers with Vietnamese business comments.
- Compatibility: retained 6 Chinese `wrapper tương thích` methods; preserved packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-222

- Date: 2026-08-29
- Scope: GS `Players.cs` connection/login and world-time handlers
- Change type: English API migration
- Description: moved 5 Chinese implementations behind English canonical cores and routed existing dispatchers to them with Vietnamese business comments.
- Compatibility: retained 5 Chinese `wrapper tương thích` methods; preserved packet/login data, opcodes/offsets, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-221

- Date: 2026-08-29
- Scope: GS `Players.cs` connection/login and time-dispatch methods
- Change type: English API migration
- Description: canonicalized 5 connection, robot-login, and server-time implementations with Vietnamese business comments and updated English dispatch callers.
- Compatibility: retained 5 Chinese `wrapper tương thích` methods; preserved login data, packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 2 existing warnings and GS existing warnings.
### REF-219

- Date: 2026-08-29
- Scope: GS faction-war and blood-war classes
- Change type: English API migration
- Description: canonicalized 15 public messaging/timer methods, updated internal timer registrations and callers, and added Vietnamese business comments beside each English canonical method.
- Compatibility: retained 15 Chinese `wrapper tương thích` methods with original parameter names; preserved packet payloads/opcodes/offsets, timer behavior, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS existing warnings only.
### REF-203

- Date: 2026-08-29
- Scope: `RxjhServer\EventClass.cs`, `RxjhServer\BossClass.cs`
- Change type: English API migration
- Description: canonicalized faction-war timer callbacks and Nanlin Zhongli event lifecycle callbacks with Vietnamese business comments.
- Compatibility: retained Chinese `wrapper tương thích` callbacks; timer behavior and all protocol/data contracts unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-204

- Date: 2026-08-29
- Scope: `RxjhServer\EvePVPClass.cs`, `RxjhServer\LoaiTrangThaiBatThuong.cs`
- Change type: English API migration
- Description: canonicalized PvP timer callbacks and abnormal-status effect starters with Vietnamese business comments.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved event timing, effect behavior, payloads, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-205

- Date: 2026-08-29
- Scope: GS status and PvP lifecycle classes
- Change type: English API migration
- Description: canonicalized status expiration, status application, abnormal-effect, additional-status, goddess-status, and PvP timer APIs.
- Compatibility: retained 18 Chinese `wrapper tương thích` methods; preserved timers, payloads, protocol strings, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.

### Batch DOC-VI-003

- Date: 2026-08-29
- Scope: `RxjhServer\RWSXB.cs` + `RxjhServer\TMTool\HPHCreateItem.cs`
- Change type: Vietnamese documentation (XML doc comments)
- Description: added 124 Vietnamese summary doc comments to two GM-tool WinForms forms. RWSXB.cs (67): form class + ListBoxItem + constructor, GMGJ_Load, 查看玩家信息, 属性选择/附加属性选择 (attribute code builders), item list combobox handlers, buttonSendItem, buttonPlayerEdit/Add/Sub, view bag/warehouse buttons (button6-14), kick-by-ID (button8), banner/raw-packet senders (button1/2/SendPack), button15-20, Dispose, InitializeComponent (annotated as designer-generated). HPHCreateItem.cs (57): form HPHaddITEM + CreateList* option tables (Type/Op/SoulMedium/Jewelry/TT/TrangSuc/THPet/TTSoulTrung/EditClass/TheLuc/SEX), CbType/CbNameNpc handlers, ValidateText, GetMinMaxValueOfSould, ClearAttribute, SendItems (build magic1-4 from options), ChkSendAll, BtAdd_Click, LoadGrid, Reload_Tick_item, Reload_Gui, KhoaHet, HideInventor*/HamTao*/Get*Item (PictureBox grids for main/secondary/quest bag, personal/shared/heaven warehouse, pet bag, pill list), HienThiInfo* (ItemInfo dialogs), GetItem* getters (Heaven/Seri/Amount/Gender/Name/PhamChat/CuongHoa/Level/ID/TheLuc) with type table 0=worn,1-2=support,4=personal warehouse,5=shared,6=quest,7=pill,8=pet bag,9=pet warehouse,default=main bag.
- Compatibility: comment-only; no signatures, logic, packet opcodes/payloads, SQL, protocol strings, or designer control declarations changed; HPHCreateItem.cs uses 8-space indentation and comments matched that style.
- Verification: GS Debug|x86 build passed with 0 errors / 133 baseline warnings after RWSXB batches and again after HPHCreateItem batches.
- Note: conflict-guard applied (both files untouched since 28/8 by other sessions); no conflicts occurred.
### REF-206

- Date: 2026-08-29
- Scope: GS drop, skill, CDK, and attack-confirmation classes
- Change type: English API migration
- Description: canonicalized gameplay APIs for elite/BOSS drops, skill initialization/training, CDK lookup, and attack confirmation.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved data, packet, SQL/schema, protocol, and Lua contracts.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-207

- Date: 2026-08-29
- Scope: `RxjhServer\NpcClass.cs`
- Change type: English API migration
- Description: canonicalized NPC health/damage broadcasts, target search, cleanup, range checks, and spawn/despawn packet methods.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved NPC packet payloads, opcodes, offsets, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-208

- Date: 2026-08-29
- Scope: `RxjhServer\NpcClass.cs`
- Change type: English API migration
- Description: canonicalized NPC area targeting, lifecycle updates, movement/attack broadcasts, death state, and herb-gathering packet APIs.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved all packet payloads, opcodes, offsets, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-209

- Date: 2026-08-29
- Scope: `RxjhServer\NpcClass.cs`, `RxjhServer\LoaiVatPhamTrenMatDat.cs`
- Change type: English API migration
- Description: canonicalized NPC death/drop/reward/broadcast methods and ground-item spawn/despawn/range APIs.
- Compatibility: retained 13 Chinese `wrapper tương thích` methods; preserved drop logic, packet contracts, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-210

- Date: 2026-08-29
- Scope: `RxjhServer\NpcClass.cs`
- Change type: English API migration
- Description: canonicalized NPC normal/elite drop, inventory reward, range queries, status list, icon, nearby-player collection, and broadcast APIs.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved combat/drop behavior, packet contracts, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-211

- Date: 2026-08-29
- Scope: GS dungeon NPC, trade, goddess-status, and server-form lifecycle APIs
- Change type: English API migration
- Description: canonicalized dungeon NPC state/reward, trade closing, goddess status, and automatic ranking/announcement methods.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved gameplay, packet, SQL/schema, protocol, and Lua contracts.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-212

- Date: 2026-08-29
- Scope: `RxjhServer\MissionClass.cs`
- Change type: English API migration
- Description: canonicalized mission packet dispatch, pet promotion, character promotion, and mission hint APIs.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved mission payloads, opcodes, offsets, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-213

- Date: 2026-08-29
- Scope: `RxjhServer\MissionClass.cs`
- Change type: English API migration
- Description: canonicalized character promotion mission phases three through ten with Vietnamese business comments.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved mission state, payloads, offsets, SQL/schema, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-214

- Date: 2026-08-29
- Scope: GS mission, item, BOSS, and operations classes
- Change type: English API migration
- Description: synchronized promotion missions, BOSS siege lifecycle, item lookup/sales, attribute stage parsing, treasure shop loading, recharge rankings, and faction-war filtering.
- Compatibility: retained 12 Chinese `wrapper tương thích` methods; preserved gameplay data, packet contracts, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-215

- Date: 2026-08-29
- Scope: GS mission, BOSS, item, NPC, trade, status, and form APIs
- Change type: English API migration
- Description: synchronized remaining promotion missions, BOSS siege callbacks, item lookup/sales, NPC lifecycle, trade close, status, and operational methods.
- Compatibility: retained 12 Chinese `wrapper tương thích` methods; preserved payloads, opcodes, offsets, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-216

- Date: 2026-08-29
- Scope: `RxjhServer\讨伐战队伍类.cs`
- Change type: English API migration
- Description: canonicalized expedition-team packet handlers for team management, joining, entry, leadership, movement, and UI panels.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved packet payloads, opcodes, lengths, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-217

- Date: 2026-08-29
- Scope: `RxjhServer\讨伐战队伍类.cs`
- Change type: English API migration
- Description: canonicalized expedition-team packet handlers for leaving, listing, joining, management, mercenary hall, registration, and member refresh.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods; preserved packet payloads, opcodes, lengths, SQL/schema, protocol strings, and Lua exports.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.
### REF-218

### REF-230

- Scope: LoginServer `World.cs` auth/session and GS hand-off mapping audit.
- Result: English methods remain canonical; Chinese names are retained only as one-way compatibility/protected surfaces in the audited workflow.
- Safety: no SQL/schema, wire command, packet payload/opcode/length/offset, Lua export, reflection name or hand-off ordering changed.
- Verification: declaration/caller comparison completed; no safe 20-method rename batch identified in this public protocol-facing scope.

### REF-231

- Scope: GS personal-shop/item-combination protocol mapping.
- Result: dispatch, request offsets, response opcodes and packet write boundaries recorded for the next identifier batch.
- Safety: mapping-only change; no C# behavior, SQL, packet payload, opcode, length or offset changed.
- Verification: direct handler declarations and dispatch references cross-checked in `Players.cs`.

### REF-232

- Scope: GS startup resource packaging.
- Change: aligned `Form1.resx` logical resource name with `xxjhServer.Form1` and removed unsupported net461 preserialized-resource configuration.
- Safety: project/resource configuration only; no SQL, protocol, packet, Lua, reflection or gameplay logic changed.
- Verification: GS `Debug|x86` rebuild passed; x86 executable stayed running during a six-second smoke test.

### REF-233

- Scope: GS runtime SQL syntax restoration.
- Change: restored 367 malformed SQL keywords across 28 files (`FxOM` -> `FROM`, `WHExE` -> `WHERE`, `OxDEx` -> `ORDER`).
- Safety: preserved SQL identifiers, schema, parameters and query semantics; no protocol or API changes.
- Verification: canonical `Debug|AnyCPU` rebuild passed and `bin\Debug\net461\RxjhServer.exe` stayed alive during startup smoke test.

### REF-234

- Scope: GS corrupted SQL identifier restoration.
- Change: restored verified malformed identifier variants (`FLD_NUMBEx`, `FLD_PxICE`, `FLD_xETUxN`, `FLD_xESIDE`, `FLD_xXPIONT`, drop/insert/reload variants) against the clean reference source.
- Safety: database schema and query intent preserved; no packet or API contract changed.
- Verification: GS `Debug|AnyCPU` rebuilt with 0 errors and canonical executable stayed running for eight seconds.

### REF-235

- Scope: GS web-shop database object name restoration.
- Change: restored `xXJH_WEB_SHOP_ITEM`, `xXJH_WEB_SHOP_MAIN_MENU`, and `xXJH_WEB_SHOP_SUB_MENU` to the verified `RXJH_WEB_SHOP_*` names.
- Safety: existing database objects only; no schema, query behavior, packet, or API contract changed.
- Verification: canonical GS rebuild passed and executable remained running after startup.

- Date: 2026-08-29
- Scope: GS expedition-team and dungeon lifecycle classes
- Change type: English API migration
- Description: canonicalized remaining expedition team packet creation, expedition timers/notices, Ice Palace timers, and Jianghu assistant entry point.
- Compatibility: retained 10 Chinese `wrapper tương thích` methods and original named parameters; preserved packet/timer/data contracts.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 pre-existing warnings.

### Batch DOC-VI-004

- Date: 2026-08-29
- Scope: `RxjhServer\GMGJ.cs`, `RxjhServer\SendItem.cs`, `RxjhServer\ItemEdit.cs`, `RxjhServer\frmRobot.cs`, `RxjhServer\ScriptClass.cs`
- Change type: Vietnamese documentation (XML doc comments)
- Description: added 225 Vietnamese summary doc comments. GMGJ.cs (48): GM main form - item sender with attribute builder method_0, add/subtract buttons for yuanbao/gold/wuxun/reborn stats/hit/dodge, job/alignment/level changers, VIP grant, offline rename (TBL_XWWL_Char/Warehouse), GM permission FLD_J9, account status FLD_ZT. SendItem.cs (42): GM send-item form - item/warehouse/shop management (open/close personal store with fixed-hex broadcast packets), force-drop test (掉出物品 under AsyncLock with GetDBItmeId), stat/level senders, GetDrop. ItemEdit.cs (28): TBL_XWWL_ITEM editor - search by PID/name/RESIDE2/JOB_LEVEL, load all columns to textboxes, UPDATE with length validation, 刷新, empty designer handlers annotated. frmRobot.cs (23): robot manager - bulk register TBL_ACCOUNT (是否假人), async bulk login via Listener/NetState/CreatedUser (UserNameGene names, random level/alignment), guild auto-join/marriage toggles, fake guild creation (World.假人帮派数据一~五), kick groups by CheDoOfflineAutoDanhQuai 1/2/3/all, online-state reset SQL. ScriptClass.cs (84): Lua script bridge - documented the reflection mechanism (初始化函数名 fills _Xxx fields via marker calls UserWorldId==1/物品ID==0/txt==1; 注册脚本API RegisterFunction mapping ~45 Lua names to C#), all script APIs with their Lua names (SendMissionMsg/SendSysMsg/AddQuest/AddItme/GetPlayer/SetPlayerLevel/UpHpMpSp/AddSkillBook6-9/...), ZH wrappers, and flagged the 系统提示 hardcoded-message original bug (kept as-is).
- Compatibility: comment-only; Lua reflection contract (Lua function names, GetMethod strings, marker calls) documented as immutable; no signatures, logic, packet opcodes, SQL, or protocol strings changed.
- Verification: GS Debug|x86 build passed with 0 errors / 132 baseline warnings after the full batch. An intermediate 18-error build was caused by another session refactoring 势力战系统.cs/EventClass.cs concurrently (confirmed by LastWriteTime + those files untouched by this session; errors disappeared when that session finished its batch).
- Note: conflict-guard applied (ScriptClass.cs untouched since 28/8; GMGJ/SendItem/ItemEdit/frmRobot not doc-touched by other sessions).

### Batch CF

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: English canonical caller synchronization plus Vietnamese business comments
- Description: synchronized 13 party, rose gift, faction property/honor, training ground, auxiliary equipment, and honor-hall dispatch paths to English implementations; retained Chinese compatibility wrappers and overloads.
- Compatibility: packet payloads/opcodes/lengths, SQL/schema, protocol strings, Lua exports, and Chinese public entry points unchanged.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CG

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: English API implementation/caller synchronization
- Description: synchronized fourth through twelfth job skill-book methods, renamed five Chinese implementations, and retained eight labeled Chinese `wrapper tương thích` methods.
- Compatibility: preserved item-slot signatures, packet/data behavior, SQL/schema, protocol strings, and Lua exports.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CH

- Date: 2026-08-29
- Scope: `RxjhServer\\MissionClass.cs`
- Change type: English parameter-name synchronization
- Description: synchronized parameters across 20 character/pet promotion and quest workflow methods; preserved local compatibility aliases and all existing quest behavior.
- Compatibility: no packet, opcode, protocol string, SQL/schema, Lua export, wrapper, or positional caller contract changed.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CI

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: English parameter-name synchronization
- Description: synchronized 20 packet/state, party, faction/honor, item, and skill-book methods; preserved local aliases and Chinese `wrapper tương thích` entry points.
- Compatibility: unchanged packet payloads/opcodes/lengths, SQL/schema, protocol strings, Lua exports, overloads, and caller contracts.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CJ

- Date: 2026-08-29
- Scope: LoginServer `World.cs`; GS `Connect.cs`, `Players.cs`, `OpenClass.cs`
- Change type: cross-server broadcast/auth/character parameter synchronization
- Description: synchronized 20 related English APIs covering server broadcast, hand-off login, character lifecycle, packet handlers, and item-open state; retained Chinese `wrapper tương thích` paths.
- Compatibility: unchanged packet payloads/opcodes/lengths, command strings, SQL/schema, Lua exports, overloads, and caller contracts.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CK

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: English parameter-name synchronization
- Description: synchronized 20 task, crafting, alchemy, herb, title, pet, item, and party-support methods; retained local aliases and Chinese `wrapper tương thích` paths.
- Compatibility: unchanged packet payloads/opcodes/lengths, item behavior, SQL/schema, protocol strings, Lua/reflection exports, overloads, and caller contracts.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CL

- Date: 2026-08-29
- Scope: `RxjhServer\\Players.cs`
- Change type: English parameter-name synchronization
- Description: synchronized 20 guild, teleport, party, enhancement, revive, and talisman methods; retained local aliases and Chinese `wrapper tương thích` paths.
- Compatibility: unchanged packet payloads/opcodes/lengths, SQL/schema, protocol strings, Lua/reflection exports, overloads, and caller contracts.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CN

- Date: 2026-08-29
- Scope: GS auxiliary classes `DropClass.cs`, `EventClass.cs`, `FormCreateCdk.cs`, `Itimesx.cs`, status/skill classes, and `NpcClass.cs`
- Change type: English parameter-name synchronization
- Description: synchronized 20 drop, faction-war, status, skill, and NPC combat APIs while retaining Chinese `wrapper tương thích` paths.
- Compatibility: unchanged overloads, callers, packet/data behavior, SQL/schema, protocol strings, and Lua/reflection exports.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CO

- Date: 2026-08-29
- Scope: `RxjhServer\\World.cs`
- Change type: English canonical configuration API additions
- Description: added 21 Vietnamese-commented English entrypoints for safe-zone, reward, exchange, movement, redemption, crafting, drop, and open-item configuration; retained legacy Chinese implementations as targets.
- Compatibility: unchanged packet/command contracts, SQL/schema, Lua/reflection exports, and initialization logic.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.

### Batch CR

- Date: 2026-08-29
- Scope: GS `World.cs`, `讨伐战系统.cs`
- Change type: English initialization/lifecycle entrypoints
- Description: added 20 Vietnamese-commented English entrypoints for World configuration, NPC/item initialization, expedition timers, and reward state; legacy Chinese APIs remain available.
- Compatibility: unchanged packet/command contracts, SQL/schema, Lua/reflection exports, and existing data initialization behavior.
- Verification: final LoginServer and GS Debug|x86 builds passed with 0 errors; two static/instance issues were fixed during the batch.

### Batch CS

- Date: 2026-08-29
- Scope: four GS status classes
- Change type: English status-lifecycle caller migration
- Description: migrated expiration callers from `时间结束事件()` to matching English cleanup APIs while retaining Chinese compatibility entrypoints.
- Compatibility: unchanged timer/expiry behavior, packet/data, SQL/schema, protocol strings, and Lua/reflection exports.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; targeted residual audit is clean.

- Batch CS continuation: moved 14 Wedding lifecycle implementations to English canonical names with explicit Chinese `wrapper tương thích` methods; callback signatures and timer behavior remained unchanged; paired builds passed with 0 errors.

### Batch CT

- Date: 2026-08-29
- Scope: GS `Wedding.cs`, `Players.cs`
- Change type: English lifecycle implementation canonicalization
- Description: canonicalized 21 wedding and pet lifecycle methods; English implementations now execute directly while Chinese `wrapper tương thích` methods preserve legacy callers.
- Compatibility: unchanged timer callbacks, packet data, SQL/schema, protocol strings, Lua/reflection exports, overloads, and caller semantics.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; pet bridge direction was audited and corrected.

### Batch CP

- Date: 2026-08-29
- Scope: `RxjhServer\\Form1.cs`
- Change type: English caller migration
- Description: migrated all targeted World configuration calls to the 21 English canonical entrypoints, preserving initialization order and legacy Chinese implementations.
- Compatibility: unchanged packet/command contracts, SQL/schema, Lua/reflection exports, configuration logic, and caller semantics.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; targeted Chinese calls are absent from Form1.

- Continuation: migrated the final 7 helper/tool call-sites to English canonical World configuration APIs; paired builds remained 0 errors and no targeted legacy callers remain.

- Batch CO continuation: moved 5 World configuration implementations to English canonical names with explicit Chinese `wrapper tương thích` methods; paired builds passed with 0 errors.

- Batch CO continuation 2: moved 5 reward/exchange configuration implementations to English canonical names with explicit Chinese `wrapper tương thích` methods; paired builds passed with 0 errors.

- Batch CO continuation 3: moved 11 World mission, medicine, movement, redemption, crafting, drop, boss-drop, and open-item implementations to English canonical names with explicit Chinese `wrapper tương thích` methods; paired builds passed with 0 errors.
- Batch CT verification: Wedding lifecycle English implementations and explicit Chinese compatibility wrappers rechecked; paired LoginServer/GS Debug|x86 builds passed with 0 errors.
- Policy: Vietnamese business-purpose comments are mandatory immediately above every new or renamed English method in both services.
- Batch CU: added Vietnamese business-purpose comments to 20 GS PlayersBes English canonical methods; preserved overloads, Chinese compatibility APIs, packet contracts, SQL/schema, and Lua/reflection names. Paired builds passed with 0 errors.
- Batch CV: canonicalized the cumulative PlayersBes inventory/pet/ranking/routing group (20+ related methods) with Vietnamese business comments and explicit Chinese `wrapper tương thích` APIs; paired builds passed with 0 errors and protocol/SQL/Lua contracts were preserved.
- Batch CW: migrated 20 related PlayersBes utility/pet/ranking/routing APIs to English canonical implementations with explicit Vietnamese business comments and Chinese `wrapper tương thích` methods; paired builds passed with 0 errors and protected all protocol/SQL/Lua contracts.
- Batch CX: aligned 20+ LoginServer session-state assignments/readers to English aliases, preserving Chinese backing properties and all hand-off/protocol/SQL/Lua contracts; paired builds passed with 0 errors.
- Batch CX continuation: aligned 20+ additional LoginServer `userlist.cs` callers for kick, account filtering, profession/talisman display, IP, server line, and connection state. Paired LoginServer/GS Debug|x86 builds passed with 0 errors; no protocol, SQL/schema, packet, or Lua/reflection contract changed.
- Batch CY: migrated 40 LoginServer `userlist.cs` restriction callers to `World.AddRestrictedUser` and `ServerId`/`WorldId`; retained the Chinese wrapper, preserved the `限制用户` protocol payload, and passed paired Debug|x86 builds with 0 errors.
- Batch CZ: renamed LoginServer `OpClient` API/callers to `SendClientOperation` with Vietnamese business comments and English parameters/state aliases; preserved `OpClient|` and opcode values. Paired Debug|x86 builds passed with 0 errors.
- Batch DA: aligned 20+ LoginServer `World.cs` `playerS` state accesses to English aliases; preserved `SevConnClass` fields, login wire strings, SQL/schema, packet, and protocol contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DB: added 20 English aliases for LoginServer gateway/auth/game ports, connection limits, region/IP controls, socket flags, and multi-login settings; preserved Chinese INI keys/backing fields and all protocol/SQL/schema/packet/Lua contracts. Paired builds passed with 0 errors.
- Batch DC: migrated 20+ LoginServer callers in `Form1.cs`, `Listener.cs`, and `AtServerConnect.cs` to English configuration aliases; preserved INI keys, backing fields, protocol strings, SQL/schema, packet, and Lua contracts. Paired builds passed with 0 errors.
- Batch DC continuation: aligned remaining listener-restart, secondary-port, connection-limit, and status-display callers in `Form1.cs`; targeted residual audit clean, paired Debug|x86 builds passed with 0 errors.
- Batch DD: migrated 20+ GS `Connect.cs` callers to English canonical World lookup/broadcast/chat/packet APIs; preserved Chinese wrappers, protocol case strings, payload/opcodes, SQL/schema, and Lua exports. Paired Debug|x86 builds passed with 0 errors.
- Batch DE: renamed GS `Players.OpClient` to `SendClientOperation`, migrated 20+ callers, and retained the one-way compatibility wrapper; preserved packet bytes/offsets, opcodes, protocol, SQL/schema, and Lua exports. Paired Debug|x86 builds passed with 0 errors.
- Batch DF: migrated 20+ GS callers from `Connect.发送` to `Connect.SendText` across connection/event/item/player flows; preserved command strings, payloads, SQL/schema, packet, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DF continuation: migrated 15 callers in GS event-war modules from `World.conn.发送` to `SendText`; preserved all protocol strings/payloads and paired Debug|x86 builds passed with 0 errors. Remaining 31 legacy callers are queued for the next batch.
- Batch DF final continuation: migrated the remaining 23 `World.conn.发送` callers to `SendText`; audit found zero internal legacy callers, with the wrapper retained and all payload/protocol contracts preserved. Paired Debug|x86 builds passed with 0 errors.
- Batch DG: synchronized 20+ GS broadcast parameters from `txt` to `message` across English canonical APIs and Chinese compatibility wrappers; preserved protocol strings, payloads, SQL/schema, packet, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DH: renamed LoginServer `SockClient.Sendd` to `SendText` and migrated 50+ direct callers across LS-GS transport workflows; retained the one-way `Sendd` compatibility wrapper and preserved CC99 framing, command strings, payloads, SQL/schema, packet, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DI: added 18 English canonical combat-thread properties to LoginServer `playerS`, migrated `ATPlayerHandler` callers, and retained Chinese properties/backing fields for compatibility. No packet/protocol/SQL/schema/Lua contract changed; paired Debug|x86 builds passed with 0 errors.
- Batch DJ: migrated 27 GS `Wedding.cs` timer registrations and internal calls to English canonical handlers; retained 15 Chinese `wrapper tương thích` methods and preserved timer order, protocol strings, payloads, SQL/schema, packets, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DK: canonicalized 14 related GS PvP/field-event timer handlers across five classes and retained 14 Chinese `wrapper tương thích` methods; preserved timer behavior, protocol strings, payloads, SQL/schema, packets, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DL: aligned GS expedition, ice-palace, and Blood War timer registrations/bridges to English canonical handlers; retained Chinese `wrapper tương thích` APIs and preserved timer order, protocol strings, payloads, SQL/schema, packets, and Lua contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DM: migrated the GS status-expiration callers to receiver-typed English clear APIs, preserving `LoaiTrangThaiThem`, `LoaiTrangThaiThemMoi`, `LoaiTrangThaiBatThuong`, and `LoaiTrangThaiBatThuongCuaThanNu` distinctions; retained Chinese wrappers and passed paired Debug|x86 builds with 0 errors.
- Batch DN: corrected GS warehouse transaction handler recursion by routing `HandleWarehouseTransaction` to `HandleWarehouseTransactionCore`; retained `仓库存取` as an explicitly labeled one-way compatibility wrapper. Enforced adjacent Vietnamese comments for English canonical public handlers. No packet/protocol/SQL/schema/Lua contract changed; paired Debug|x86 builds passed with 0 errors.
- Batch DO: completed the 20-property LoginServer hand-off/session English alias set and added per-property Vietnamese business comments. Chinese fields remain compatibility backing state; no packet/protocol/SQL/schema/Lua contract changed. Paired Debug|x86 builds passed with 0 errors.
- Batch DP: added per-property Vietnamese business comments to the 20 LoginServer `World` English configuration aliases and verified their Chinese backing fields remain intact. No configuration key, packet/protocol, SQL/schema, or Lua export changed; paired Debug|x86 builds passed with 0 errors.
- Batch DQ: renamed the GS `Connect` socket lifecycle callback set to English canonical names and migrated internal registrations; retained `Sestup`, `OnReceiveData`, `OnSended2`, `ProcessDataReceived`, and `DataReceived` as one-way compatibility bridges. No CC99 framing or protocol payload changed; paired Debug|x86 builds passed with 0 errors.
- Batch DR: finalized the 20 related LoginServer `World` session APIs for registration, lookup, logout, kick, disconnect, and restriction synchronization; Chinese occurrences are wrapper-only and English callers are canonical. No protocol/payload/SQL/schema/Lua changes; paired Debug|x86 builds passed with 0 errors.
- Batch DS: replaced targeted LoginServer hand-off payload property accesses with English canonical state names while preserving command and field order. No protocol/payload/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch DT: added 20 English canonical aliases in GS `ConfigClass` and LoginServer `SevConnClass`, retaining Chinese backing fields and adding Vietnamese business comments. No protocol, packet, configuration key, SQL/schema, or Lua export changed; paired Debug|x86 builds passed with 0 errors.
- Batch DU: changed GS independent configuration logic to use English aliases for hairstyle, original clothing, and pet experience. Packet-bound Chinese locals/accesses were retained deliberately; no protocol/payload/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch DV: changed 20+ GS `PlayersBes` business callers to `MartialHonorEnabled`, `HairStyleEnabled`, and `VegetableWeaponEnabled`; retained Chinese backing properties and preserved all comparison semantics and contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DW: changed independent GS business callers to `ConfessionEnabled`, `TradingEnabled`, and `VoiceMessageEnabled`; retained packet-reader assignments and all contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch DX: added English `NetState` aliases for routing/session state and canonicalized `AddWorldId`/`RemoveWorldId`, retaining `addWorldIdd`/`delWorldIdd` compatibility wrappers. No socket framing, packet, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch DY: renamed LoginServer `NetState` lifecycle methods to `StartNetworkProcessing` and `ProcessReceivedPacket`, migrating only `NetState` callers and retaining old wrappers. `SockClient` processing was unchanged; paired Debug|x86 builds passed with 0 errors.
- Batch DZ: changed remaining GS runtime configuration accesses to `PartyEnabled` and `MartialHonorEnabled`, preserving packet-bound Chinese assignments and all contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch EA: replaced LoginServer receiver accesses for account binding and offline state with English canonical aliases, retaining Chinese backing properties and preserving command/packet inputs. Paired Debug|x86 builds passed with 0 errors.
- Batch EB: migrated valid LoginServer session receivers to English canonical properties and explicitly retained `KillClass.conn` due to its distinct receiver type. No command, packet, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EC: completed 20+ English aliases across `NetState`, `SevConnClass`, and `ClientInfo`, retaining legacy backing fields and native types. No command, packet, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch ED: changed `NetState` constructor callers to `ClientInfo` English aliases while preserving native connection identity and world routing keys. No packet/protocol/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EE: migrated LoginServer native socket send/disconnect and listener packet/player access to `ClientInfo`/`NetState` English aliases. No native type, packet, protocol, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EF: added explicit `wrapper tương thích` comments to six Chinese `Player` bridges while preserving English implementations and packet contracts. Paired Debug|x86 builds passed with 0 errors.
- Batch EG: added six `SockClient` English aliases for server metadata, online capacity, connection session, and disposal state. No socket/protocol/packet/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EH: renamed `SockClient` frame parsing/command dispatch to English canonical methods and retained old names as compatibility wrappers. No CC99, command, payload, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EI: renamed `SockClient.Start` to `StartConnectionProcessing` and migrated `BbcServer`; retained `Start` as a one-way compatibility wrapper. No socket/protocol/packet/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EJ: renamed `SockClient.Logout(IntPtr)` to `DisconnectSession`, retaining the old signature as a compatibility wrapper and preserving `WGHandler.Logout()`. No socket/protocol/packet/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EK: added `Player.UserIdentifier`, `LoginProcessState`, and `OnlinePlayerCount` aliases with Vietnamese comments and migrated the listener caller. No packet/protocol/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EL: added `ConnectionAttemptCount` and `MovementAttemptCount` to `KillClass`, migrated `Player` callers, and retained `conn/move` backing properties. No packet/protocol/SQL/schema/Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EM: added English `ServerInfo` aliases and migrated initialization/registry/send/disconnect callers while retaining legacy fields. No native handle, packet/protocol, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EN: added missing Vietnamese business comments to `SockClient.ServerId` and `SockClient.Running`; no implementation, packet, protocol, SQL/schema, or Lua change. Paired Debug|x86 builds passed with 0 errors.
- Batch EO: renamed `TcpServer` lifecycle methods to explicit English names and migrated `BbcServer`/`Listener`, retaining old wrappers. No socket, packet/protocol, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EP: added `RunMoreClass.ProcessIdentifier`, `AllowedConcurrentSessions`, and `ExpirationTime` with Vietnamese business comments, migrating all LoginServer callers while retaining `PID/Number/Time` backing properties. No database schema, packet/protocol, SQL, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch EQ: moved GS global-announcement implementation to English `SendGlobalAnnouncement` and migrated four text-send callers to `SendText`; retained `发送`/`全线发送公告` wrappers with Vietnamese compatibility comments. No packet/protocol, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch ER: added `Players.IsPlayerWithinRange` and `Players.IsNpcWithinRange` with Vietnamese comments, migrating 20 GS NPC/lifecycle callers to English APIs. Chinese wrappers remain compatibility-only; no packet/protocol, SQL/schema, or Lua change; paired Debug|x86 builds passed with 0 errors.
- Batch ES: migrated 20 additional `Players.cs` NPC combat/death/range/dungeon callers to English canonical methods. No new protocol, packet, SQL/schema, or Lua names were changed; Chinese wrappers remain compatibility-only and both builds passed.
- Batch ET: migrated 20 additional GS NPC combat, death, dungeon, faction-war, party-range, and PK-range callers to English canonical APIs. No packet/protocol, SQL/schema, or Lua change; Chinese wrappers remain compatibility-only and both builds passed.
- Batch EU: renamed the GS player-state synchronization implementation to `UpdatePlayerData`, added its Vietnamese business comment, and migrated 20+ callers. Retained `更新人物数据` as a compatibility wrapper; packet opcode, length, payload order, SQL/schema, and Lua exports were unchanged.
- Batch EV: migrated 20 additional status, mission, and auxiliary player callers to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch EW: migrated 20 additional GS status, mission, and RWSXB callers to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch EX: migrated 20 additional GS player-state callers to `UpdatePlayerData`, retaining `更新人物数据` as the labeled compatibility wrapper. `得到更新人物数据`, packet layout, SQL/schema, protocol, and Lua exports were unchanged; both builds passed.
- Batch EZ: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FA: migrated 35 additional `Players` self-call sites to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FB: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FC: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FD: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FE: migrated 20 additional direct `Players`/`base` synchronization callers to `UpdatePlayerData`; retained `更新人物数据` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both Debug|x86 builds passed.
- Batch FF: renamed the GS QiGong recalculation implementation to `RecalculateQiGongStats`, added a Vietnamese comment, and migrated 20+ callers; retained `更新气功` as a compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FH: migrated 20 additional GS QiGong recalculation callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FI: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FJ: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FK: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FL: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FM: migrated 20 additional GS QiGong callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FN: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FO: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FP: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FR: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FS: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FT: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FU: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FV: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FW: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FX: migrated the final 28 GS `player.更新气功()` callers to `RecalculateQiGongStats`; retained `更新气功` as the labeled compatibility wrapper. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FY: moved both couple-prompt payload implementations to English `SendCouplePromptCore` overloads, renamed local parameters, and migrated 16 Wedding callers. Retained `情侣提示` as labeled compatibility wrappers; no packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch FZ: renamed and synchronized 21 GS event-timer callbacks for faction war, PvP, world/field BOSS, immortal-demon war, and rock-paper-scissors. Retained Chinese callback wrappers with Vietnamese compatibility comments; no packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch GAA: canonicalized guild-gate war lifecycle, Fumo dungeon, global experience, and double-honor timer callbacks; migrated internal registrations/callers and retained explicit Chinese `wrapper tương thích` methods. No packet/protocol, SQL/schema, or Lua change; both builds passed.
- Batch GAB: added 20 English item-state accessors and synchronized blood guild-war timer callbacks; retained Chinese compatibility surfaces with Vietnamese business comments and preserved item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAC: added 20 English item combat/enhancement accessors mapped to existing Chinese properties; preserved byte layout, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAD: added 20 English item combat-bonus/enhancement accessors mapped to existing Chinese properties; preserved item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAE: added 20 English `FLD_*` item metadata accessors mapped to existing Chinese properties; preserved getter-only semantics where applicable and all item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAF: added 20 English item auxiliary-enhancement accessors mapped to existing Chinese properties; preserved item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAG: migrated more than 20 `PlayersBes` equipment-stat property callers to English item accessors; preserved formulas, item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAH: migrated more than 20 equipped-item stat reads in `PlayersBes.cs` to English item accessors; preserved formulas, item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAI: migrated more than 20 equipped-item and pet-equipment property reads to English item accessors; preserved receiver-specific formulas, item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAJ: migrated more than 20 direct `PlayersBes` item deletion and warehouse callers to English `ItemId`, `ItemType`, and `GlobalItemId`; preserved audit text, item bytes/offsets, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAK: migrated more than 20 remaining shared equipment combat-stat callers in `PlayersBes.cs` and `Players.cs` to English accessors; preserved formulas, item bytes/offsets, validation, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAL: migrated more than 20 LoginServer attack-dispatcher delegate/task callers to canonical English handlers; retained labeled Chinese compatibility wrappers and preserved packet payload/opcode/length, thread parameters, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAM: migrated more than 20 GS consumable-item byte-state callers to English `ItemBytes` and `ItemQuantityBytes` accessors; preserved byte/numeric semantics, packet offsets/payload, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAN: migrated more than 20 GS expedition-team packet dispatcher and internal team-update callers to English implementations; retained labeled Chinese compatibility wrappers and preserved overloads, packet payload/opcode/length, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAO: renamed the GS expedition-team lookup implementation to `GetExpeditionTeamInfo` and migrated internal callers; retained the labeled Chinese compatibility wrapper and preserved team dictionary, packet, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAP: migrated more than 20 GS expedition initialization/state callers to English accessors; preserved NPC order, timers, map data, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAQ: migrated more than 20 internal and cross-class GS expedition state callers to English accessors; preserved NPC lifecycle, timers, map data, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAR: migrated more than 20 GS `PlayersBes` item validation and combat-threshold callers to English accessors; preserved formulas, audit strings, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAS: migrated more than 20 GS special-equipment recognition and enhancement callers from `Get物品ID` to English `ItemId`; preserved literal item IDs, branch semantics, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAT: migrated more than 20 GS equipment byte-state and packet assembly callers to English `ItemBytes` and `ItemQuantityBytes`; preserved byte semantics, packet offsets/payload, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAU: migrated more than 20 `LoaiVatPham` enhancement formula callers from `物品属性强` to English `EnhancementLevel`; preserved arithmetic, thresholds, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAW: migrated more than 20 `LoaiVatPham` enhancement-stage callers to English `AttributeStageType`, `AttributeStageCount`, and `EnhancementAttributeType`; preserved arithmetic, thresholds, packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAY: migrated more than 20 GS awakening/stage callers to English item accessors; preserved the separate awakening-attachment field, packet offsets/layout, formulas, SQL/schema, and Lua contracts. Both builds passed.
- Batch GAZ: migrated more than 20 GS awakening/evolution/intermediate-soul callers to English accessors across packet, combat, audit, and storage flows; preserved the separate awakening-attachment field, packet offsets/layout, formulas, SQL/schema, and Lua contracts. Added the hard Vietnamese-comment rule for English APIs. Both builds passed.
- Batch GBA: migrated 24 LoginServer configuration and connection-state callers to English `World` accessors and canonical methods; preserved Chinese config keys, protocol commands, packet behavior, SQL/schema, Lua exports, and compatibility wrappers. Both builds passed.
- Batch GBB: migrated more than 20 GS `LoaiVatPham` evolution/awakening/soul-attachment callers in `Players.cs` to English accessors; excluded incompatible `HcItimesClass` fields and preserved packet offsets/payload, formulas, SQL/schema, Lua exports, and compatibility wrappers. Both builds passed.
- Batch GBC: migrated more than 20 remaining GS `LoaiVatPham` item-audit, expiration, validation, enhancement-formula, and recreation callers to English accessors; preserved distinct fields, packet/protocol, SQL/schema, Lua exports, and wrappers. Both builds passed.
- Batch GBD: migrated more than 20 remaining GS `LoaiVatPham` soul-attachment threshold/formula callers in `PlayersBes.cs` to `IntermediateSoulAttachment`; preserved distinct fields, packet/protocol, SQL/schema, Lua exports, formulas, and wrappers. Both builds passed.
- Batch GBE: migrated more than 20 GS `LoaiVatPham` magic-attribute audit/serialization reads to English `MagicAttribute0..4`; preserved item state, audit text, packet/protocol, SQL/schema, Lua exports, and wrappers. Both builds passed.
- Batch GBF: migrated more than 20 GS `LoaiVatPham` magic-attribute recognition and packet callers to English accessors; preserved literal IDs, byte widths, packet offsets/payload ordering, SQL/schema, Lua exports, and wrappers. Both builds passed.
- Batch GBG: migrated more than 20 GS `LoaiVatPham` magic validation, crafting-threshold, and attribute-packet callers to English `MagicAttribute1..4`; preserved conditions, offsets, payload order, SQL/schema, Lua exports, and wrappers. Both builds passed.
- Batch GBH: migrated more than 20 GS `LoaiVatPham` personal-shop, crafting, recreation, and packet magic-attribute callers to English `MagicAttribute0..4`; preserved byte order/widths, offsets, payload, SQL/schema, protocol commands, Lua exports, and wrappers. Both builds passed.
- Batch GBI: migrated more than 20 GS `LoaiVatPham` soul-absorption magic-progress reads/writes to English `MagicAttribute0..2`; preserved item IDs, formulas, replacement behavior, packet offsets/widths/order, SQL/schema, protocol commands, Lua exports, and wrappers. Both builds passed.
- Batch GBJ: migrated more than 20 GS `LoaiVatPham` experience-gem, item-sale, and absorption magic callers to English `MagicAttribute0..4`; preserved formulas, sale parameters, item IDs, packet layout, SQL/schema, protocol, Lua exports, and wrappers. Both builds passed.
- Batch GBK: renamed the `LoaiVatPham` accessory enhancement recovery implementation to English `GetAccessoryEnhancementBarrierRecovery` and migrated more than 20 callers; retained the labeled Chinese compatibility wrapper and preserved formulas, enhancement levels, SQL/schema, packet/protocol, and Lua contracts. Both builds passed.
- Batch GBL: renamed three `灵兽类` implementations to English `CalculateBaseStats`, `CalculatePetEquipmentStats`, and `SavePetData`; retained labeled Chinese compatibility wrappers and migrated 20 callers while preserving pet behavior, SQL/schema, packet/protocol, and Lua contracts. Both builds passed.
- Batch GBM: migrated 20+ `NpcClass` callers to English canonical NPC health, spawn/despawn, movement, attack, revive, area-broadcast, and refresh methods; retained labeled Chinese compatibility wrappers and adjacent Vietnamese business comments. Preserved opcodes, lengths, offsets, payload/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GBN: made `Players.IsPlayerWithinRange(int, Players)` the canonical implementation and migrated 20+ callers across group/support/combat/visibility flows; retained `查找范围玩家` as a labeled compatibility wrapper and preserved overloads, SQL/schema, packet/protocol, and Lua contracts. Both builds passed.
- Batch GBO: renamed 20 related `Players` guild-war, artifact-battle, guild-state, PK, reward, currency, ranking, enhancement, cape, countdown, and score implementations to English canonical `Core` methods; retained labeled Chinese compatibility wrappers and preserved all packet/protocol, SQL/schema, and Lua contracts. Both builds passed.
- Batch GBP: synchronized 20+ LoginServer configuration assignments through typed English aliases in `World`, retaining Chinese INI keys and legacy fields; preserved defaults, SQL/schema, protocol/packet and Lua contracts. Both builds passed.
- Ongoing GS connection-session audit: migrated two verified initialization callers to canonical English methods (`RecalculateQiGongStats`, `InitializeEquippedItems`); retained wrappers and did not alter packet/opcode/length/payload, SQL/schema, or Lua exports. Both builds passed with 0 errors.
- Ongoing LoginServer DB/auth alignment: added English canonical `UpdateLoginIp` and `GetRegionId`, migrated their two callers, and retained labeled Chinese wrappers. Added Vietnamese business comments; preserved SQL statements, schema, protocol/packet, and Lua contracts. Both builds passed with 0 errors.
- Batch GBQ: migrated 20+ GS hand-off movement, server-switch, confirmation, heartbeat, and abnormal-status callers to English canonical methods; retained labeled Chinese wrappers and preserved coordinates, packet/protocol, SQL/schema, and Lua contracts. Both builds passed with 0 errors.
- Batch GBR: migrated 8 GS event/dungeon system-notice callers to `BroadcastSystemNotice`; preserved literals, color/title arguments, packet/protocol, SQL/schema, and Lua contracts. Both builds passed with 0 errors.
- Batch GBS: canonicalized `UpdateExperienceAndTrainingCore`, `UpdateMoneyAndWeightCore`, and `UpdateSkillsAndStatusCore` behind unchanged English Lua-facing methods; retained labeled Chinese wrappers and preserved Lua callback behavior. Both builds passed with 0 errors.
- Batch GBT: canonicalized `CalculateCharacterBaseDataCore`, `UpdateHealthManaSpCore`, and `InitializeEquippedItemsCore` behind unchanged English Lua-facing methods; retained labeled Chinese wrappers and preserved callback markers, SQL/schema, protocol, and Lua exports. Both builds passed with 0 errors.
- Ongoing GBU increment: canonicalized 8 GS Lua-facing player property implementations behind English `Core` methods; preserved public callback names with `nameof`, Lua exports, SQL/schema, packets, and payloads. Both Debug|x86 builds passed with 0 errors.
- Ongoing GBU increment: canonicalized 4 Chinese-only GS Lua APIs (`LearnSkillPrompt`, `SetPlayerPremiumCurrency`, `SetPlayerMembership`, `SetPlayerLevel`) with Vietnamese business comments and one-way compatibility wrappers; preserved Lua exports and behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: audited 40 LoginServer `playerS` English aliases for session, hand-off, combat threads, and packet state; preserved Chinese backing compatibility and protocol layout, and added Vietnamese business comments. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: audited LoginServer packet handlers/builders (`HandleLoginCredentials`, `HandleVersionVerification`, `HandleServerSelection`, `HandleServerListRequest`, `BuildLinePacket`, `BuildRegionPacket`) with Chinese `wrapper tương thích`; no opcode, length, payload, or Lua export changes. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: added 6 English LoginServer `playerS` session aliases over legacy backing state; preserved hand-off values, packet/protocol behavior, and compatibility. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: renamed 21 hand-off wrapper parameters in GS `Connect.cs` from Chinese to English while retaining Chinese wrapper methods and exact command/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: renamed GS `Connect.cs` kick/shout wrapper parameters to English while retaining Chinese compatibility methods and exact command/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: added English `NetState.IsServerSwitching` and migrated 3 runtime callers, retaining `换线中` as compatibility backing state with no protocol changes. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: added English aliases for 8 GS connection flags and migrated all matching runtime callers; retained Chinese backing fields and preserved hand-off/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated GS `Players.cs` auth/handoff/gameplay state callers to English `NetState` aliases, retaining Chinese backing compatibility and preserving SQL/protocol/packet behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 12 Event/PVP caller conditions to English offline/bot/cloud aliases, retaining Chinese backing compatibility and unchanged gameplay/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 24 `UserList.cs` state callers to English offline/bot/cloud aliases, preserving Chinese backing fields and admin/database/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 24 `World.cs`/`NpcClass.cs` state callers to English offline/bot/cloud aliases, retaining Chinese backing compatibility and unchanged gameplay/protocol behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 7 GS administrative/support state callers to English `NetState` aliases, preserving Chinese backing compatibility and unchanged item/offline behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 21 GS `Players.cs` state accesses to English `NetState` aliases, preserving Chinese backing fields and SQL, command, packet, and gameplay behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated 12 GS robot/team/player-support state accesses to English `NetState` aliases, retaining Chinese backing compatibility and unchanged behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: migrated final 3 GS direct offline-state accesses, retaining Chinese NetState backing compatibility and unchanged combat/status behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 8 shared DB account/log method parameter sets to English with local legacy mappings where required; preserved SQL/schema, callers, and compatibility. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 8 shared DB guild method parameter sets to English; preserved Chinese method compatibility, stored procedures, SQL/schema, parameter order, and callers. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 11 shared warehouse/daily-quest parameter sets to English and synchronized 5 named callers; preserved Chinese compatibility methods, SQL/schema, stored procedures, and parameter order. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 6 shared mail/marriage/character lookup parameter sets to English; preserved Chinese compatibility methods and exact SQL/table behavior. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 32 parameters across 4 shared guild-honor APIs with local legacy mappings; preserved SQL/schema, stored procedures, queue behavior, and Chinese compatibility methods. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 16 parameters across 2 shared honor-result APIs; preserved Chinese method compatibility, SQL/schema, stored procedures, queue behavior, and callers. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 32 parameters across 4 shared honor-creation APIs, retaining Chinese compatibility methods and local mappings; stored procedures, SQL/schema, queues, and callers unchanged. Both Debug|x86 builds passed with 0 errors.
- Batch GBU continuation: normalized 8 shared honor lookup/mentor parameter sets to English; preserved Chinese compatibility methods, SQL/schema, table behavior, and callers. Both Debug|x86 builds passed with 0 errors.
- Batch GBV: `RxjhClass` guild-alliance siege APIs now use English canonical implementations with Vietnamese comments; Chinese names remain one-way compatibility wrappers. No SQL/schema/packet changes. Paired Debug|x86 builds passed with 0 errors.
- Batch GBW in progress: `ConsignDiamonds`, `ConsignItem`, `CancelConsignment`, `UpdateConsignmentType`, `UpdateConsignmentTime`, `GetConsignmentCount`, and `GetConsignedItem` are English canonical; Chinese APIs are `wrapper tương thích`. SQL/schema/packet unchanged; paired builds pass.
- Batch GBW completed: migrated GS consignment callers to the English canonical DB contract; no direct caller of the seven Chinese legacy names remains in GS. SQL/schema/packet unchanged; comment, wrapper, recursion, collision, and paired-build audits passed.
- Safety fix: removed three English trade-entry self-recursion paths in `Players.cs`; existing Chinese handlers remain the behavior source until Core extraction, with no protocol or payload changes. GS/LoginServer Debug|x86 builds pass.
- Trade Core continuation: `HandleTradeItemPlacementCore` and `HandleTradePacketCore` now own the existing bodies; English canonical methods call them and Chinese entrypoints wrap English. Packet bytes/opcodes unchanged; paired builds pass.
- Batch GBX in progress: `SendTradeRequest`, `AcceptTradeRequest`, `HandleOpponentTradeCancellation`, and `HandleSelfTradeCancellation` are now the English dispatch surface; internal callers migrated, Chinese handlers retained, and packet contract unchanged. Paired builds pass.
- Trade Core continuation: acceptance and both cancellation bodies moved behind English Core methods; Chinese entrypoints wrap English. Packet offsets, opcodes, and payload are unchanged; comment/wrapper/recursion/caller audits and paired builds pass.
- Safety fix: `AddItem` no longer recursively calls itself and now routes to the existing item-add implementation; no packet, schema, or protocol changes. Paired builds pass.
- Safety fix: corrected the 13-argument `AddItemWithAttributes` recursion and verified the 14-argument overload remains collision-free; no packet/schema/protocol changes, paired builds pass.
- Trade Core continuation: `CloseTradeWindowCore` owns the unchanged close-trade packet body; English canonical and Chinese compatibility wrapper direction audited, paired builds pass.
- Safety fix: eight English item/warehouse entrypoints no longer self-recurse; existing packet and storage behavior remains unchanged. Workspace `Players.cs` recursion scan and paired Debug|x86 builds pass.
- Cross-server audit: LoginServer and GS connection/session caller names are aligned for the inspected switch/logout/kick contract; SQL, protocol commands, and packet payloads unchanged.
- LoginServer broadcast pass: Chinese compatibility wrapper parameters now use English names for voice/faction/alliance/activity messages; no command payload or protocol changes, paired builds pass.
- GS network pass: `NetState.SendPacket` wraps unchanged packet framing/serialization logic; `SendPak` remains compatibility-only. No protocol or payload changes; paired builds pass.
- GS network continuation: English multi/single packet entrypoints added with unchanged framing and payload behavior; Chinese APIs retained for compatibility, paired builds pass.
- GS network framing pass: private encryption and public framed-send paths use English canonical names with Vietnamese comments; framing constants and payload behavior unchanged, paired builds pass.
- GS caller pass: `NpcClass.cs` now uses English `SendPacket` at 6 callsites; legacy `SendPak` remains compatibility-safe elsewhere pending grouped audit. No packet changes; paired builds pass.
- GS caller batch complete: `PlayersBes.cs` migrated at 32 callsites to `SendPacket`; packet IDs/world IDs unchanged, `SendPak` remains compatibility-safe in other files, paired builds pass.
- GS caller continuation: `势力战系统.cs` (2) and `SendItem.cs` (1) now use `SendPacket`; no packet contract changes, paired builds pass.
- GS caller batch: first 20 `Players.cs` packet sends now call English `SendPacket`; all packet arguments unchanged and paired Debug|x86 builds pass.
- GS caller batch continuation: second group of 20 `Players.cs` sends now calls `SendPacket`; no packet argument or protocol change, paired builds pass.
- GS caller batch continuation: third group of 20 `Players.cs` sends now calls `SendPacket`; packet arguments and protocol unchanged, paired builds pass.
- GS caller batch continuation: fourth group of 20 `Players.cs` sends now calls `SendPacket`; packet arguments and protocol unchanged, paired builds pass.
- GS caller batch complete: final 20 `Players.cs` sends now call `SendPacket`; `SendPak` remains only as compatibility API, with no packet/protocol changes and paired builds passing.
- Mission wrapper batch: English parameter names now cover 19 Chinese promotion wrappers; method exports, operation values, and packet contracts unchanged, paired builds pass.
- NPC wrapper batch: 20 Chinese NPC broadcast/combat wrappers now use English parameters while retaining exact English targets, overload distinctions, packet values, and compatibility exports; paired builds pass.
- ScriptClass wrapper batch: 20 Chinese script/API wrappers now use English parameter names; Vietnamese business comments remain adjacent, Lua/reflection names and behavior unchanged, paired builds pass.
- LoginServer wrapper batch: 20 auth, server-selection, combat, hand-off timeout, DB and framed-send wrapper parameter sets use English names; Chinese exports and protocol/SQL behavior unchanged, paired Debug|x86 builds pass.
- LoginServer follow-up: five auxiliary wrapper parameter sets now use English names; announcement, timeout, text and framed packet behavior unchanged, paired builds pass.
- ScriptClass continuation: eight inventory, skill and state-sync method variable sets now use English names; item quantities/positions, Lua exports and compatibility APIs unchanged, paired builds pass.
- ScriptClass continuation 2: 10 qigong, inventory-slot, quest-stage, item-template and player-lookup methods now use English variables; comments, exports and behavior preserved, paired builds pass.
- ScriptClass batch continuation complete: 22 related qigong/inventory/quest/item/player method variables now use English names; eight residual declarations remain queued, exports and behavior unchanged, paired builds pass.
- ScriptClass residual batch: eight item-attribute lookup declarations now use English `itemId`; callback names, exports and item behavior unchanged, paired builds pass.
- ScriptClass player-stat continuation: eight experience, martial-merit, sex, and character-name declarations now use English variables; callbacks and behavior unchanged, paired builds pass.
- ScriptClass player-stat batch: 10 qigong, money, level, job, and alignment canonical/Core methods now use English variables; callbacks and behavior unchanged, paired builds pass.
- NpcClass combat/broadcast continuation: nine Chinese wrappers now use English parameters and one named argument was synchronized; packet values and compatibility exports unchanged, paired builds pass.
- PlayersBes message/broadcast batch: 10 related system-message and nearby-broadcast methods now use English parameters; hex payloads, overloads, compatibility APIs and protocol behavior unchanged, paired builds pass.
- PlayersBes pet follow-up: both `SendPetData` overloads now use English local variables; SQL, offsets, payload and compatibility behavior unchanged, paired builds pass.
- PlayersBes wrapper continuation: five player/item/rose/pet wrapper variables now use English names; exports, payload and behavior unchanged, paired builds pass.
- GS status-model continuation: five status-effect and attack-confirmation wrapper parameter sets now use English names; exports, overloads and behavior unchanged, paired builds pass.
- GS status-model constructor continuation: three `LoaiTrangThaiThem` overload parameter sets now use English names; timer logic, overloads and behavior unchanged, paired builds pass.
- GS abnormal-status constructor batch: five player/NPC `LoaiTrangThaiBatThuong` overloads now use English parameters; status/timer logic and behavior unchanged, paired builds pass.
- GS status/skill continuation: one Goddess-status constructor and two skill wrappers now use English parameters; status/skill behavior and exports unchanged, paired builds pass.
- GS status/attack/trade model batch: four constructors now use English parameters and one named caller was synchronized; behavior, compatibility and exports unchanged, paired builds pass.
- GS item-model continuation: four `LoaiVatPham` qigong/quantity/attribute parameter sets now use English names; offsets, exports and behavior unchanged, paired builds pass.
- GS item-model constructor batch: five item/item-drop constructors now use English parameters; binary layout, source/owner flags and behavior unchanged, paired builds pass.
- GS drop-model continuation: four boss/elite drop methods now use English `mapId`/`monsterId`; drop conditions and compatibility exports unchanged, paired builds pass.
- GS Players quest batch: 10 quest stage/prompt/item/data methods and wrappers now use English parameters; quest opcodes/data and compatibility exports unchanged, one compiler-required legacy local bridge retained, paired builds pass.
- GS quest cleanup: `SetQuestDataData` now uses English scoped locals only; quest behavior/opcodes and compatibility exports unchanged, paired builds pass.
- GS quest wrapper comment audit: 9 Chinese quest wrappers now have adjacent Vietnamese `wrapper tương thích` business comments; exports and behavior unchanged, paired builds pass.
- GS item caller continuation: six `RWSXB.cs` display accesses now use English item aliases; output ordering, serialization and behavior unchanged, paired builds pass.
- GS item display batch: 24 `RWSXB.cs` accesses in `button6_Click` through `button14_Click` now use `ItemId`, `ItemQuantity`, and `GlobalItemId`; no payload/protocol/wrapper changes; scoped residual zero and paired builds pass.
- GS item caller batch: 21 `PlayersBes.cs` item-ID reads now use `ItemId` in bag, warehouse, equipment, and activation checks; no SQL/schema/protocol/Lua changes; scoped residual zero and paired builds pass.
- GS equipment validation batch: 25 `PlayersBes.cs` item-ID callers now use `ItemId` across equipment/PVP and warehouse comparisons; no data/protocol changes; scoped residual zero and paired builds pass.
- GS packet-state item batch: 20 `PlayersBes.cs` item-ID accesses now use `ItemId`; `Write4` ordering, opcodes and payload values are unchanged; scoped residual zero and paired builds pass.
- GS item bind/unbind continuation: 6 `RWSXB.cs` quantity reads now use `ItemQuantity`; raw quantity byte fields, bind payload and unbind payload unchanged; paired builds pass.
- GS item-consumption continuation: 8 `Players.cs` item-ID/quantity reads now use `ItemId`/`ItemQuantity` in experience-item consumption; item clearing and serialization unchanged; scoped residual zero and paired builds pass.
- GS sale-flow continuation: 8 `Players.cs` item quantity/global-ID getter reads now use `ItemQuantity`/`GlobalItemId`; byte payload parameters and compatibility wrapper behavior unchanged; scoped residual zero and paired builds pass.
- GS equipment-set continuation: 7 `Players.cs` equipment-set global-ID reads now use `GlobalItemId`; dispatch/payload values unchanged, 2 same-region getter residuals remain for the next continuation, paired builds pass.
- GS World broadcast parameter batch: 3 canonical broadcast/voice methods now use English parameters; business comments and legacy wrappers preserved, packet offsets/opcodes unchanged, paired builds pass.
- GS World compatibility-parameter batch: 5 legacy Chinese wrapper parameter sets now use English locals; wrapper exports, call direction and packet behavior unchanged; paired builds pass.
- GS NPC/faction parameter batch: canonical `BroadcastFactionBattleOpeningNotice`/`AddNpc2` parameters and 18 expedition named callers synchronized to English; legacy field `一次性怪` and runtime behavior preserved, residual zero, paired builds pass.
- GS NPC spawn parameter batch: canonical `AddNpc` parameters and 15 named callers synchronized to English; legacy runtime field, map registration and spawn packet behavior preserved, paired builds pass.
- GS NPC persistence parameter batch: `SerNpc` now uses English `monsterId/mapId`; only parameter/reference names changed, INSERT SQL/schema and NPC persistence behavior preserved, paired builds pass.
- GS persistent NPC API batch: `SpawnPersistentNpc` is now canonical with Vietnamese business documentation; `SerNpc刷怪` remains a one-way compatibility wrapper and `NPCADD.cs` uses the canonical method; SQL/schema unchanged, paired builds pass.
- GS user lookup caller batch: 14 user-ID lookup callers now use `FindPlayerByUserId`; `检查玩家` compatibility wrapper remains, no identifier/protocol behavior changed, paired builds pass.
- GS world-ID lookup caller batch: 20 world-ID lookup callers now use `FindPlayerByWorldId`; `检查玩家世界ID` compatibility wrapper remains, no packet/value behavior changed, paired builds pass.
- GS name lookup caller batch: 20 `GMGJ.cs` admin name lookups now use `FindPlayerByName`; 13 legacy form calls remain, `检查玩家name` wrapper retained, paired builds pass.
- GS name lookup expansion batch: 13 `GMGJ.cs` and 20 `SendItem.cs` name lookups now use `FindPlayerByName`; 4 legacy `SendItem` calls remain, wrapper and item behavior preserved, paired builds pass.
- GS name lookup tools batch: 20 `RWSXB.cs`, 1 `Form4.cs`, and 4 `SendItem.cs` callers now use `FindPlayerByName`; remaining workspace calls are intentionally deferred, wrapper and UI/item behavior preserved, paired builds pass.
- GS name lookup cleanup batch: remaining `RWSXB.cs` and final `SendItem.cs` callers now use `FindPlayerByName`; wrapper/export behavior preserved and paired builds pass.
- GS gameplay name lookup batch: 31 `Players.cs` callers now use `FindPlayerByName`; one residual queued for continuation, wrapper and gameplay behavior preserved, paired builds pass.
- GS gameplay name lookup completion: remaining `Players.cs` callers now use `FindPlayerByName`; file residual zero, wrapper and gameplay behavior preserved, paired builds pass.
- GS tool/game name lookup batch: 21 executable callers now use `FindPlayerByName`; two commented legacy references retained, wrapper and tool/gameplay behavior preserved, paired builds pass.
- GS world-ID cleanup batch: 8 remaining executable callers now use `FindPlayerByWorldId`; Chinese compatibility wrapper retained and world-ID behavior preserved, paired builds pass.
- LoginServer multi-login wrapper cleanup: `查询多开数量` now uses English `accountName/message` locals; canonical method, wrapper behavior and session logic preserved, paired builds pass.
- LoginServer account-session UI batch: `userlist.cs` now uses documented `CountBoundAccountSessions` instead of `查数量`; caller behavior and database/protocol state unchanged, paired builds pass.
- LoginServer timer handler batch: `Form1.cs` and `AtServerConnect.cs` now register four English private timer handlers with adjacent Vietnamese business comments; only direct event hookups changed, no public API/protocol/database identifier changed, paired builds pass.
- LoginServer player administration batch: 23 private menu callbacks in `Form1.cs`, `userlist.cs`, and `FormIpList.cs` now use English names and Vietnamese business comments; control labels and administrative behavior preserved, paired builds pass.
- GS account online-state batch: `RxjhClass.SetAccountOnlineStatus` is canonical for 28 callers; `设置账号在线状态` remains a documented one-way `wrapper tương thích`, and SQL/schema/runtime status semantics are preserved, paired builds pass.
- GS locked-item owner batch: `RxjhClass.GetCharacterNameByItemTimeKey` is canonical for 25 callers; `取得到人物名字` remains a documented one-way `wrapper tương thích`, with lookup SQL and item-lock behavior preserved, paired builds pass.
- GS consumable usage batch: `RxjhClass.RecordMedicineUsage` is canonical for 111 callers; `药品记录` remains a documented one-way `wrapper tương thích`, with GameLog SQL/schema and runtime behavior preserved, paired builds pass.
- GS treasure-shop logging batch: `RxjhClass.RecordTreasureShopTransaction` is canonical for 38 migrated calls; `百宝记录` remains a documented one-way `wrapper tương thích`, with GameLog SQL/schema and transaction behavior preserved, paired builds pass.
- GS item synthesis logging batch: `RxjhClass.RecordItemSynthesis` is canonical for 35 migrated callers; `合成记录` remains a documented one-way `wrapper tương thích`, with GameLog SQL/schema and synthesis semantics preserved, paired builds pass.
- GS equipment-set completion: 12 additional `Players.cs` global-ID reads now use `GlobalItemId`; set constants and packet arguments unchanged, region residual zero and paired builds pass.
- ScriptClass status/quest/skill batch: 10 related method variable sets now use English names; one intermediate replacement collision was corrected, compatibility and exports preserved, paired builds pass.
- GS DB logging synchronization batch: four canonical methods now use English names and all executable GS callers use those names; Chinese compatibility wrappers remain one-way to English. SQL/table/schema names, packet data, and log values were untouched. Every canonical method has adjacent Vietnamese business-purpose documentation and each legacy wrapper is explicitly marked `wrapper tương thích`; GS and LoginServer Debug|x86 builds pass.
- LoginServer connection/session batch: 22 qualified `World` callers now use English canonical methods for hand-off, auth/session lifecycle, messaging, kick/disconnect, and lookup. Existing Chinese wrappers remain compatibility entry points; inter-server command text and packet serialization were not changed. Canonical comments and wrapper labels were audited; both Debug|x86 builds pass.
- GS auth/character canonical batch: 20 handler identifiers were normalized to English across login, robot login, character selection CRUD, hand-off, guild/trade requests, rewards, and recharge ranking. Chinese entrypoints remain one-way compatibility wrappers; packet bytes, offsets, lengths, opcodes, SQL/schema and Lua exports were untouched. Vietnamese method-purpose comments and wrapper direction audits pass; GS/LS Debug|x86 builds pass. `SpParticipationxecords` remains deferred because it is protocol-factory surface.
- GS Extreme Arena packet factory: 12 factory identifiers and their callers now use readable English names; opcode constants 346/790/323, framing, byte writes, lengths and payload values are unchanged. Canonical methods have Vietnamese business comments; caller and collision audits pass; both GS and LoginServer Debug|x86 builds pass.
- GS Extreme Arena operations: 10 malformed English handler names were normalized and callers synchronized for revive/registration/exit/ranking dispatch. Vietnamese business comments were added; opcode constants, packet bytes, lengths and payloads were preserved. Both Debug|x86 builds pass.
- Cross-server combat dispatch documentation: 20 canonical English attack/login packet handlers across LS and GS now have adjacent Vietnamese business-purpose comments; Chinese wrappers remain intact and protocol data is unchanged. Both Debug|x86 builds pass.
- GS packet parameters: Chinese packet-data/length identifiers were normalized to `packetData`/`packetLength` across more than 20 handlers. Only redundant self-assignment collisions were removed; packet contract and legacy wrappers were preserved. Audits pass and both Debug|x86 builds pass.
- GS trade/guild parameters: `包ID`, `人物的ID`, and `操作ID` are now English identifiers across the selected operation workflow; two compiler self-assignment collisions were corrected. Packet contract, wrappers, SQL/schema and protocol values were preserved; audits and both builds pass.
- GS status/skill/title/trade parameter batch: 20 method declarations now use English parameter identifiers; Chinese wrapper names and behavior remain intact. Scope-specific audit found no residual selected Chinese parameters, recursion or overload collision; both builds pass.
- GS gameplay handler naming: 26 malformed English identifiers were normalized across reward, social, guild, ranking, recovery, crafting and robot workflows. Callers and adjacent Vietnamese comments were synchronized; wrappers, protocol payloads and database contracts were preserved. Audits and both builds pass.
- GS character/quest handlers: 12 malformed English identifiers were normalized across quest, character rename/list/relog, emote and range workflows. Callers/comments were synchronized; wrappers and protocol/database contracts were preserved. Audits and both builds pass.
- GS faction/expedition/NPC/pet parameters: 21 English-method parameter sets were normalized; substring collisions were corrected using declaration/type evidence. Packet, wrapper, SQL/schema and protocol behavior stayed unchanged; audits and both builds pass.
- GS World/NPC/faction method naming: 34 malformed English identifiers and all direct callers were normalized across world management, rewards, exchange, faction war, expedition and NPC workflows. Vietnamese comments, Chinese wrappers and protocol/database behavior were preserved; audits and both builds pass.
- GS-LS connection/event continuation: 21 malformed English identifiers were normalized across receive/dispatch, packet reading, expedition, wedding, status, crafting and accessory-recovery workflows. Canonical methods have adjacent Vietnamese business comments; Chinese wrappers and protocol/database/Lua contracts are unchanged. Residual audit and both Debug|x86 builds pass.
- GS residual utility/state normalization: 22 malformed English identifiers were normalized across ranking, faction filtering, CRC, robot/form, cryptographic, crafting, skill, range, lock, NPC, Qi Gong/pet and rose workflows. Wrappers and protocol/database/Lua contracts remain unchanged; both Debug|x86 builds pass.
- LoginServer session/UI state: 20 private backing fields were normalized for attack threads, connection timers and administration menus. Caller/collision repair completed; public Chinese compatibility surfaces and protocol/database/Lua contracts remain unchanged. Both builds pass.
- LoginServer session backing fields: 20 private Chinese fields in `playerS.cs` now use English names for hand-off, switching, offline training and attack state. Public Chinese properties remain compatibility surfaces; protocol, packet and database contracts are unchanged and both builds pass.
- LoginServer World state: 20 English canonical properties expose shout, region/IP, socket and multi-login state; original Chinese fields remain compatibility surfaces. Configuration, protocol/packet, SQL/schema and Lua exports are unchanged; both builds pass.
- GS Demon Palace: added 20 commented English canonical entrypoints delegating to preserved Chinese siege/alliance methods. No packet, protocol, SQL/schema or Lua surface changed; recursion/overload audit and both builds pass.
- GS Players state aliases: added 20 Vietnamese-documented English properties over preserved Chinese character-state fields. No packet, protocol, SQL/schema or Lua surface changed; both builds pass.
- GS Players combat-state aliases: added 20 Vietnamese-documented English properties over preserved Chinese security/combat/equipment fields. One read-only property was kept read-only after compiler audit; packet/protocol/SQL/Lua surfaces unchanged and both builds pass.
- GS Players status/inventory entrypoints: added 20 Vietnamese-documented English methods delegating to preserved Chinese status, inventory and equipment checks. No packet/protocol/SQL/Lua surface changed; both builds pass.
- GS Players calculation/query entrypoints: added 20 English methods delegating to preserved Qi Gong, equipment, honor, character-data and prompt methods. Packet/protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players item/account entrypoints: added 20 non-conflicting English methods for account/item, recharge, guild, equipment, pet, currency and martial-merit workflows. A duplicate alias was removed after overload audit; packet/protocol, SQL/schema and Lua surfaces remain unchanged and both builds pass.
- GS World expedition/BOSS state: added 20 English canonical properties over preserved Chinese state fields for expedition, offline/robot behavior, occupation and outdoor BOSS timing. Protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World siege/world-BOSS state: added 20 English canonical properties over preserved Chinese timing/runtime/map fields. Packet/protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World reward/trade policy: added 20 English canonical properties over preserved reward, port-sync, gameplay-protection and trade/shop fields. Protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World gameplay policy: added 20 English canonical properties over preserved activity, anti-cheat, hall, admin-command, merit, PK-drop and snow-scene fields. Protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World merit/event configuration: added 20 English canonical properties over preserved promotion caps, quest compensation, voice-event and lucky-player fields. Protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World experience/PK configuration: added 20 English canonical properties over preserved experience multiplier and timed/weekend PK fields. Protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World runtime/event configuration: added 20 English canonical properties over preserved auto-save, offline hunting, dummy-shop, event-time, occupation and global-event fields. Vietnamese business-purpose comments are adjacent; protocol, packet, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS MissionClass: documented 20 existing English canonical mission/promotion methods with adjacent Vietnamese business-purpose comments. Chinese compatibility wrappers and mission packet behavior remain unchanged; both builds pass.
- GS NpcClass: documented 20 existing English canonical NPC state, target, range, spawn/despawn and disposal methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS NpcClass combat/drop: documented 20 existing English canonical targeting, visibility, movement/attack, death-drop, reward and effect methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS NpcClass reward/status: documented 20 existing English canonical death, drop/reward, abnormal-status, range and broadcast methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players session/combat: documented 20 existing English canonical position, auto-attack, inventory, login, PK, item-prompt, logout and status-cleanup methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players packet/party: documented 20 existing English canonical nearby-broadcast, reward, cash-shop, heartbeat, encryption, login-verification, dispatch and party-flow methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players party/rose/warehouse: documented 20 existing English canonical party, rose-gift, warehouse, faction-honor, medicine and training-ground methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players equipment/honor/skill: documented 20 existing English canonical equipment, honor, script-item, item-check and promotion-skill-book methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players skill/task: documented 20 existing English canonical skill-book, Qigong, quest/task packet, abandoned-item, requirement, reward and server-switch methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players quest/event: documented 20 existing English canonical task hand-off, event exchange/reward, pet, hero weapon, faction-honor, daily and mentor-task methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players quest/couple/crafting: documented 20 existing English canonical quest item/data, couple interaction, ceremony validation, special-pill and crafting deletion methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players crafting/event/pet: documented 20 existing English canonical crafting, group-voice, alchemy, gathering, title, name-style, packet-modification and pet-status methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players pet/recharge: documented 20 existing English canonical pet lifecycle, stat, combat, level-up and recharge-ranking methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players guild-war: documented 20 existing English canonical guild-war announcement/countdown/score, artifact/cape, uniform and badge methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players guild/talisman: documented 20 existing English canonical guild announcement/query, appearance, earth-talisman and experience-recovery methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players party/chat/store: documented 20 existing English canonical party management, prompt/cancel/invite, chat, shout/emote and store-entry methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players robot/hand-off/trade: documented 20 existing English canonical robot lifecycle, connection login, server-switch hand-off/confirmation/state and trade-close methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players character lifecycle: documented 20 existing English canonical deletion, creation, rename, promotion equipment/alignment and seasonal-pet reward methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players time/title/hand-off: documented 20 existing English canonical server-time, movement mode, pet count, timed/title medicine, battle-title, hand-off configuration, guild-member and honor methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players trade/warehouse/item: documented 20 existing English canonical trade, buy-sell, warehouse, item insertion, medicine and health/mana methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Players skill/emote/PVP: documented 20 existing English canonical emote, PVP, death/class, range, skill, crafting-prompt, client-operation and server-switch methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS ScriptClass player/item query: documented 20 existing English canonical script URL, world-item requirement, player experience and martial-merit methods with adjacent Vietnamese business-purpose comments. Lua exports/registration, packet bytes, protocol and SQL/schema remain unchanged; both builds pass.
- GS ScriptClass player-stat: documented 20 existing English canonical player identity/stat, Qigong, money, level/job/promotion, quest-item, base-data and HP/MP/SP methods with adjacent Vietnamese business-purpose comments. Lua exports/registration, packet bytes, protocol and SQL/schema remain unchanged; both builds pass.
- GS ScriptClass inventory/status: documented 20 existing English canonical quest-item, item-status, premium/membership/level, equipment-init, stat-sync and inventory-slot methods with adjacent Vietnamese business-purpose comments. Lua exports/registration, packet bytes, protocol and SQL/schema remain unchanged; both builds pass.
- GS ScriptClass inventory/task API: documented 13 existing English API methods and added 7 English aliases outside Lua registration for promotion skill books, quest prompts, attributed items and task stages. Chinese/Lua exports, packet bytes, protocol and SQL/schema remain unchanged; both builds pass.
- GS LoaiVatPham item-core: documented 20 existing English canonical item serialization, identity, quantity, type, weight, name, pet-attribute and creation methods with adjacent Vietnamese business-purpose comments. Chinese bridges, packet bytes, protocol and SQL/schema remain unchanged; both builds pass.
- GS Expedition team: documented 20 existing English canonical expedition creation, management, entry/rejoin, leader/member, panel, list/join, cancellation and mercenary-hall methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Expedition/faction-war system: documented 20 existing English canonical expedition timer/reward/notice and faction-war packet/start/score/record/PK methods with adjacent Vietnamese business-purpose comments. Packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS Faction-war/timer: documented 20 existing English canonical faction-war notice and timer-pool/scheduler methods with adjacent Vietnamese business-purpose comments. Scheduler behavior, packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World communication/ranking: documented 20 existing English canonical reward, ranking, player lookup, notice, shout/chat, faction-packet and party-registration methods with adjacent Vietnamese business-purpose comments. Message strings, packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World event lifecycle/PvP: documented 20 existing English map-PK/faction notice, weekday, boss, faction-war, PvP, tournament, siege and seasonal event methods with adjacent Vietnamese business-purpose comments. Event identifiers, packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS World configuration/data: documented 20 existing English global-notice, configuration, faction-battle, database-validation, safe-zone, event-cleanup, equipment and class-weapon methods with adjacent Vietnamese business-purpose comments. Configuration/data contracts, packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- LoginServer connection/AT: documented 20+ existing English connection, listener, send-completion, account-service and AT attack-dispatch methods with adjacent Vietnamese business-purpose comments. Socket framing, encryption, packet bytes, protocol, SQL/schema and Chinese wrapper surfaces remain unchanged; both builds pass.
- LoginServer World compatibility: audited 24 Chinese World compatibility methods, added missing wrapper-purpose comments, and renamed one local shout variable to `shoutEntry`. Wrapper signatures, command strings, packet bytes, protocol, SQL/schema and Lua/reflection surfaces remain unchanged; both builds pass.
- LoginServer Player auth/hand-off: audited the English dispatcher/authentication/server-selection/session-switch workflow and renamed the local region-exception variable `解地区` to `unbannedRegion`. Packet bytes, opcodes, lengths, protocol, SQL/schema and Chinese/Lua surfaces remain unchanged; both builds pass.
- LoginServer player-session state: documented English aliases for packet switching, identity, offline mode, server/world identifiers, profession, gold talisman and connection state. Chinese backing properties and protocol/SQL/schema/Lua surfaces remain unchanged; both builds pass.
- LoginServer player combat-thread state: audited English physical/magic attack thread/delegate aliases and session hand-off callbacks; renamed private fields `userid`/`username` to `userId`/`userName`. Public Chinese compatibility, delegates, packet bytes, protocol, SQL/schema and Lua surfaces remain unchanged; both builds pass.
- GS connection timer alignment: renamed private timer/callback `自动连接`/`自动连接事件` to `autoConnectTimer`/`HandleAutomaticConnectionTimerElapsed`, preserving public Chinese wrappers `发送` and `更新配置`. Socket, packet, protocol, SQL/schema and Lua/reflection surfaces remain unchanged; both builds pass.
- GS/LoginServer recheck-session alignment: verified both endpoints run English `RecheckUserLogins` behind Chinese `复查用户登陆` wrappers and added the required GS wrapper comment. Command strings, session payload, packet/protocol, SQL/schema and Lua/reflection surfaces remain unchanged; both builds pass.
- GS hand-off parameter alignment: normalized `userid` to `userId` in the English configuration method and Chinese compatibility bridge without changing signatures, payload, command, SQL/schema or Lua/reflection behavior; both builds pass.
- GS character hand-off state: introduced English `CheckUserLoginState` as canonical implementation, kept `xecheckUserLoginState`/`复查用户登陆` wrappers, and renamed coordinate parameters to `characterX`/`characterY`; fixed stale references and verified both builds pass without protocol changes.
- LoginServer SockClient helpers: documented and normalized private connection/address-validation helper parameter `ipaddress` to `ipAddress`; CC99 framing, command dispatch, packet/protocol, SQL/schema and Chinese/Lua surfaces remain unchanged; both builds pass.
- LoginServer SockClient online-count state: renamed private `_最大在线` to `_maxOnlinePlayers`, preserving public Chinese and English property surfaces; CC99, packet, protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS movement-limit state: renamed private `yxsl` to `movementExceedCount` across all five internal uses, preserving limit behavior and public/protocol surfaces; packet, protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS mission-state field: renamed private `Mission` to `missionState` across all internal lifecycle/dispatch uses, preserving mission class and Chinese method `任务`; packet, protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS login-state fields: renamed private `人物是否登陆`/`连接成功` to `characterLoggedIn`/`connectionEstablished` across all internal login/hand-off/relog/disconnect uses; public Chinese, packet, protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS event-preparation state: renamed private `预备时间` to `eventPreparationDeadline` across all internal initialization/expiry uses; event timing, packet, protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS personal-shop state: renamed private `元宝个人商店是否开通` to `personalShopEnabled` across all internal shop checks/reset uses; shop behavior, packet, protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS pet-naming item state: renamed private `名包宠物类型`/`名包宠物id` to `petNamingItemType`/`petNamingItemId` across all internal item-selection/persistence uses, preserving SQL text, item IDs, packet, protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS summon-pet packet state: renamed private `召宠packetData`/`召宠packetLength` to `summonPetPacketData`/`summonPetPacketLength` across all internal receive/dispatch uses, preserving packet bytes, lengths, protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS crafting/trade/warehouse timing state: renamed private `仓库存取时间`/`合成时间`/`交易完成时间`/`仓库取时间` to English equivalents across all internal timing uses, preserving thresholds, packet/protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS login/switch timing state: renamed private `登陆时间`/`换线登陆时间` to `loginTime`/`serverSwitchLoginTime` across all internal login/hand-off timing uses, preserving thresholds, packet/protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS meditation timing state: renamed private `打坐恢复time` to `meditationRecoveryTime` across all internal cooldown uses, preserving recovery behavior, packet/protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS couple/letter timing state: renamed private `情侣移动time`/`传书时间` to `coupleMovementTime`/`letterSendTime` across internal cooldown/throttle uses, preserving thresholds and separate `个人传书类2` members; packet, protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS movement timestamp state: renamed private `移动时间` to `movementTimestamp` across all internal movement interval/diagnostic/reset uses, preserving formulas, packet, protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS previous-coordinate state: renamed private `上次坐标X`/`上次坐标Y` to `previousCoordinateX`/`previousCoordinateY` across all internal movement and serialization uses, preserving values, offsets, packet, protocol, SQL/schema and Lua/reflection behavior; both builds pass.
- GS character-lifecycle documentation: added Vietnamese business-purpose comments above 20 English character delete/create/rename, job-change, quest-item and character-list methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS time/pet/title/config documentation: added Vietnamese business-purpose comments above 20 English server-time, pet, timed-title, expiry, hand-off configuration, guild and honor methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS trade/shop/warehouse documentation: added Vietnamese business-purpose comments above 20 English trade, buy/sell, warehouse and inventory methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS inventory/medicine/skill documentation: added Vietnamese business-purpose comments above 20 English buy/sell, warehouse, inventory, medicine, cycling, HP/MP and skill methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS skill/emote/PvP/hand-off documentation: added Vietnamese business-purpose comments above 20 English skill, emote, PvP, death/class, range, crafting-prompt, client-operation and server-switch methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS PvP/automation/client-operation documentation: added Vietnamese business-purpose comments above 20 English PvP, death/class, range, crafting-prompt, client-operation, server-switch, automatic job/skill and item-creation methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS ScriptClass item/player-stat documentation: added Vietnamese business-purpose comments above 20 English script-path, world-item, experience and martial-merit methods; signatures, Lua/reflection, packet/protocol and SQL/schema behavior unchanged; both builds pass.
- GS ScriptClass identity/progression documentation: added Vietnamese business-purpose comments above 20 English player identity, Qigong, money, level/job/faction, quest-item, base-data and HP/MP/SP methods; signatures, Lua/reflection, packet/protocol and SQL/schema behavior unchanged; both builds pass.
- GS ScriptClass inventory/status documentation: added Vietnamese business-purpose comments above 20 English HP/MP/SP, quest-item, item-status, premium/membership/level, inventory, equipment and player-state methods; signatures, Lua/reflection, packet/protocol and SQL/schema behavior unchanged; both builds pass.
- GS ScriptClass quest/inventory utility documentation: added Vietnamese business-purpose comments above 20 English inventory-slot, quest, world-item, messaging, skill, announcement and promotion-book methods; signatures, wrappers, Lua/reflection, packet/protocol and SQL/schema behavior unchanged; both builds pass.
- LoginServer World session/broadcast documentation: added Vietnamese business-purpose comments above 20 English banned-account, connection, login-queue, broadcast, server-switch, disposed-session and logout methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- LoginServer World query/disconnect documentation: added Vietnamese business-purpose comments above 12 English lookup, kick, online-count, disconnect, restricted-user, recheck and offline-flag methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS ScriptClass final utility aliases: documented 5 remaining English promotion-book, quest-prompt, attributed-item and task-stage aliases; Chinese Lua/API targets, signatures, packet/protocol, SQL/schema and reflection behavior unchanged; both builds pass.
- GS World configuration comment standardization: normalized Vietnamese `Nghiệp vụ` comments above 20 English server, combat, item, shop, NPC, map and reward configuration loaders; implementation, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- LoginServer network-state comment standardization: normalized Vietnamese `Nghiệp vụ` comments above 20 `NetState`, `Player` and `SockClient` methods for packet/frame processing, world registration, socket lifecycle and GS hand-off; wrappers, payload/opcodes, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS wedding/LoginServer AT comment standardization: normalized Vietnamese `Nghiệp vụ` comments above 20 English wedding lifecycle/timer/reward and AT attack packet methods; wrappers, packet payload/opcodes, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- LoginServer AT/GS battle-event comment standardization: normalized Vietnamese `Nghiệp vụ` comments above 20 English AT frame/attack, Blood War timer and Ice Palace timer methods; wrappers, packet payload/opcodes, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- Protocol-safe identifier audit: confirmed Chinese command strings and payload text in LoginServer `SockClient` are preserved by design; no protocol surface was changed, and future work is restricted to internal non-protocol identifiers.
- LoginServer TcpServer transport comments: documented 20 lifecycle, send, packet, file, disconnect and address overloads in Vietnamese without changing native SDK behavior, signatures, wrappers or protocol/SQL/Lua surfaces; both builds pass.
- LoginServer TcpServer callback comments: documented 20 additional native state/query, callback, serialization and listener declarations in Vietnamese; native SDK behavior, signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS ConfigClass private state: renamed 11 private Chinese backing fields to English; public Chinese properties, configuration behavior, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS HcItimesClass private item state: renamed 13 private Chinese backing fields to English; public Chinese properties, item serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared after typo correction and both builds pass.
- GS item/drop/trade model state: renamed 21 private Chinese backing fields to English across item, drop, trade, medicine and abnormal-status models; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS letter/sell/ground-item state: renamed 14 private Chinese backing fields to English across personal-letter, item-sale and ground-item models; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS medicine/skill/drop state: renamed 8 private backing fields to English across medicine, skill, item-sale and drop models; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; remaining references were corrected and both builds pass.
- GS LoaiVatPham core item state: renamed 8 private backing fields to English for binding, slot, bytes, attributes and defense; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS LoaiVatPham combat item state: renamed 10 private Chinese backing fields to English for combat, hidden stats, weight and accuracy/evasion; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS LoaiVatPham enhancement item state: renamed 10 private Chinese backing fields to English for Qigong, attack offsets, enhancement lock/bonus and attribute stage; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS LoaiVatPham item attribute state: renamed 10 private Chinese backing fields to English for stage, combat attributes, recovery, accuracy/evasion and monster damage; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS LoaiVatPham percentage/rage state: renamed 10 private Chinese backing fields to English for percentage modifiers, accuracy/evasion, rage and Qigong bonuses; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS LoaiVatPham damage/bonus state: renamed 10 private Chinese backing fields to English for damage, poison, enhancement, skill defense, money, experience and Qigong bonuses; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS combat/drop/trade model state: renamed 12 private Chinese backing fields to English across PVP, attack broadcast, trade item and monster level models; public compatibility properties and all serialization/protocol/SQL/Lua surfaces unchanged; backing-field audit passed and both builds pass.
- GS attack-confirmation state: renamed 6 private Chinese backing fields to English for character/skill attack state, time, type and interval; public properties, compatibility wrapper, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS quest/status/NPC state: renamed 11 private Chinese backing fields to English for status quantities, quest identity, open-item settings and NPC death/combat bonuses; public properties, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS NpcClass death-bonus state: renamed 2 remaining private Chinese backing fields to English for martial-merit and money bonuses; public properties, NPC behavior, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS challenge-map state: renamed the private Chinese map-name backing field to English; public property, map/item data contract, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old reference cleared and both builds pass.
- GS server-list/quest-data state: renamed 9 private Chinese backing fields to English for server endpoint identity and quest requirements; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS shop/exchange state: renamed 13 private Chinese backing fields to English for currencies, exchange rewards/requirements, command and announcement state; public properties, command values, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS coordinate/safe-zone/martial-honor state: renamed 16 private Chinese backing fields to English across map coordinates, safe zones and martial-honor bonuses; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared after getter correction and both builds pass.
- GS exchange-code state: renamed 9 private Chinese backing fields to English for identity, title, usage, item, currency, IP, time, description and region; public properties, data contract, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS personal-shop state: renamed 4 private Chinese backing fields to English for lifecycle, name bytes and item collection; public properties, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS Qigong attribute state I: renamed 10 private Chinese backing fields to English for blade/Han/Tan/sword/spear and monster-reflect attributes; public properties, combat mapping, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS Qigong attribute state II: renamed 10 private Chinese backing fields to English for armor break, critical strike, core stability, shadow strike, flowing light and sword Qigong attributes; public properties, combat mapping, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS Qigong attribute state III: renamed 10 private Chinese backing fields to English for sword, spear, fist, meteor, spirit armor and bow Qigong attributes; public properties, combat mapping, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; exact old references cleared and both builds pass.
- GS Qigong attribute state IV: renamed 7 private Chinese backing fields to English for bow and doctor Qigong attributes; public properties, combat mapping, serialization, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- LoginServer combat handler documentation: added Vietnamese business-purpose comments to 10 English physical/magic packet handlers; Chinese compatibility wrappers, delegates, packet payload/opcodes/lengths, SQL/schema and Lua/reflection surfaces unchanged; wrapper direction and recursion audits passed and both builds pass.
- LoginServer AT connection documentation: added Vietnamese business-purpose comments to 20 AT connection, authentication listener, socket lifecycle and packet lookup methods; signatures, encryption/packet handling, protocol commands, SQL/schema, Lua/reflection and wrappers unchanged; both builds pass.
- LoginServer account database documentation: added Vietnamese business-purpose comments to 10 English account/IP/status/region APIs; Chinese wrappers, SQL statements/schema, signatures and Lua/reflection surfaces unchanged; audits passed and both builds pass.
- LoginServer World session documentation: added Vietnamese business-purpose comments to 20 English client-operation, session, messaging, server-switch, login/logout, lookup and kick APIs; wrappers, overloads, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits passed and both builds pass.
- LoginServer Player comment normalization: normalized Vietnamese business-purpose comments for 6 English authentication/server-list APIs; wrappers, packet layout/opcodes/lengths, SQL/schema, protocol and Lua/reflection surfaces unchanged; audits passed and builds remain green.
- GS World packet caller migration: changed 2 internal `World` callers from the Chinese compatibility entry point to English `SendMultiPacket`; payload/opcode/length, wrappers, SQL/schema, protocol and Lua/reflection surfaces unchanged; audits and both builds pass.
- LoginServer/GS network documentation: added Vietnamese business-purpose comments to 20 English WGSockClient/NetState network methods; Chinese wrappers, packet bytes/lengths, encryption, SQL/schema, protocol and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS Players packet caller migration I: changed 2 gameplay callers from Chinese `Send多包` to English `SendMultiPacket`; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS Players packet caller migration II: changed 10 additional gameplay callers from Chinese `Send多包` to English `SendMultiPacket`; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS Players packet caller migration III: changed 10 additional gameplay callers from Chinese `Send多包` to English `SendMultiPacket`; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS Players packet caller migration IV: changed 10 additional gameplay/trade callers from Chinese `Send多包` to English `SendMultiPacket`; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS Players packet caller migration V: changed the final 12 `Players` gameplay/trade callers to English `SendMultiPacket`; exact file audit reports zero Chinese callers and 44 English callers; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS PlayersBes packet caller migration I: changed 13 gameplay/target-player callers from Chinese `Send多包` to English `SendMultiPacket`; buffers, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; exact audit and both builds pass.
- GS remaining multi-packet callers: changed 4 final runtime callers in `Form1` and abnormal-status handlers to English `SendMultiPacket`; compatibility definition, buffers, lengths, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS single-packet caller migration: changed 2 callers from Chinese single-packet APIs to English `SendSinglePacket` and `SendSinglePacketFramed`; framing, bytes, lengths, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS inter-server text caller migration: changed 5 connection/event callers from Chinese `发送` to English `SendText`; command strings, wrappers, protocol, packet payloads, SQL/schema and Lua/reflection surfaces unchanged; no runtime callers remain and both builds pass.
- GS Connect documentation: added Vietnamese business-purpose comments to 20 English socket, hand-off, login, broadcast and kick APIs; Chinese wrappers, commands, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS PlayersBes status/inventory documentation: added immediate Vietnamese business-purpose comments to 20 English status, inventory-slot and equipment APIs; Chinese wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS packet writer/reader documentation: added immediate Vietnamese business-purpose comments to 20 English `发包类`/`PacketReader` methods; byte order, field sizes, payload/opcodes, wrappers, protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS ExtremeArena packet factory documentation: added immediate Vietnamese business-purpose comments to 20 English registration/countdown/match/ranking packet methods; packet bytes, field layout, opcodes, wrappers, protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS ExtremeArena/WebShop documentation: added immediate Vietnamese business-purpose comments to 20 English arena, WebShop and packet-writer APIs; packet bytes/layout, wrappers, protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS PacketReader API foundation: introduced `ReadInt16`, `ReadInt8` and `ReadFixedString`; retained `xead*` compatibility wrappers with unchanged offsets, bounds, byte order, protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS Players PacketReader caller migration I: changed 15 packet-reading callers to English reader APIs; 20 legacy callers remain intentionally isolated, while offsets, bounds, byte order, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces remain unchanged; audits and both builds pass.
- GS/LS protocol map and Players PacketReader caller migration II: changed the remaining 20 GS `Players` callers from `xeadInt8`/`xeadInt16` to `ReadInt8`/`ReadInt16`; documented unchanged CC99 framing and LoginServer command strings; LoginServer `World` English implementation paths and Chinese compatibility wrappers audited; packet offsets, lengths, payload/opcodes, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- LoginServer Player state access: changed 9 internal references to use English properties `UserIdentifier`, `LoginProcessState` and `OnlinePlayerCount`; retained legacy backing fields and preserved packet layout, opcodes, inter-server commands, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- LoginServer attack and hand-off API documentation: added immediate Vietnamese business-purpose comments to 10 English AT handlers and 4 English player hand-off/timeout handlers; Chinese wrappers, delegates, timers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- LoginServer World configuration state access: changed 4 logic references from Chinese fields to English properties `NodeEnabled`, `MultiLoginAction` and `RecheckMultiLoginAction`; retained legacy fields and INI keys, with protocol, packet, SQL/schema and Lua/reflection surfaces unchanged; audits and both builds pass.
- GS automatic combat/movement timer state access: added `AutoAttackTimer`, `AutoCoordinateTimer` and `AutoRecoveryTimer` English property aliases with Vietnamese business comments; changed initialization, disposal and movement accesses, retaining Chinese timer fields/events and preserving packet/protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS automatic timer self-state correction: changed only valid `Players` self-owned coordinate-timer stop/disposal accesses to `AutoCoordinateTimer`; restored `NpcClass` target accesses to original members after type audit; no protocol, packet, SQL/schema or Lua/reflection surface changed; both builds pass.
- GS automatic attack timer core callers: changed valid `Players` self-owned core timer accesses to `AutoAttackTimer`/`AutoCoordinateTimer`; left `NpcClass` target fields unchanged after owner-type audit; packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; both builds pass.
- GS automatic attack timer lifecycle callers: changed 12 valid `Players` self-owned logout/disconnect/combat timer accesses to `AutoAttackTimer`; retained `NpcClass` fields and Chinese events, preserving packet/protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration I: renamed the `PlayersBes` implementation to `BroadcastPlayerData` and changed 20 `Players` callers; retained `更新广播人物数据` as `wrapper tương thích`, preserving opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration II: changed 20 callers in `GMGJ.cs` and `LoaiTrangThaiThem.cs` to `BroadcastPlayerData`; retained the Chinese compatibility wrapper and preserved opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration III: changed 20 callers across `LoaiTrangThaiThem.cs`, `RWSXB.cs` and `Players.cs` to `BroadcastPlayerData`; retained the Chinese `wrapper tương thích` and preserved opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration IV: changed 20 callers across `LoaiTrangThaiThem.cs`, `RWSXB.cs`, `PlayersBes.cs` and `Players.cs` to `BroadcastPlayerData`; retained the Chinese `wrapper tương thích` and preserved opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration V: changed 20 callers in `Players.cs`, `Wedding.cs` and `讨伐战系统.cs` to `BroadcastPlayerData`; retained the Chinese `wrapper tương thích` and preserved opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration VI: changed 20 self-state callers in `Players.cs` to `BroadcastPlayerData`; retained the Chinese `wrapper tương thích` and preserved opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass.
- GS broadcast player-state API caller migration VII: changed 26 callers in `Players.cs` and `Wedding.cs` to `BroadcastPlayerData`; retained the Chinese `wrapper tương thích` as the only legacy occurrence, preserving opcode 25600, payload/layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS skill-model private field migration I: changed 9 private `LoaiVoCong` backing fields to English; public properties, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old identifiers cleared and both builds pass with zero errors.
- GS inventory empty-slot caller migration I: changed 25 item-grant callers to `FindBagEmptySlot`; retained `得到行囊空位` as a one-way `wrapper tương thích`, preserving inventory ranges, packet/protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS inventory empty-count caller migration I: changed 28 item-grant callers to `GetBagEmptySlotCount`; retained `得到行囊空位数` as a one-way `wrapper tương thích`, preserving item IDs, inventory rules, packet/protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS character-save caller migration I: changed 22 logout/save/trade/item-creation callers to `SaveCharacterDataStoredProcedure`; retained `保存人物数据存储过程` as a one-way `wrapper tương thích`, preserving stored procedure name/parameters, packet/protocol, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS equipment-bag initialization caller migration I: changed 50 login/item/trade/inventory-refresh callers to `InitializeEquipmentBag`; retained `初始化装备篮包裹` as a one-way `wrapper tương thích`, preserving opcode 28928, packet layout, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS pet-and-secondary-bag initialization caller migration I: changed 20 login/item/trade/inventory-refresh callers to `InitializeBagInventory`, `InitializeGoodsBag` and `UpdatePetEquipmentBag`; retained the three Chinese APIs as one-way `wrapper tương thích`, preserving opcodes 28928/15621/40448, packet layouts, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS inventory-validation caller migration I: changed 22 equipment/pet/bag/warehouse callers to `ValidateAndRemoveDuplicatedItem`, `ValidateInventoryItem` and `ValidateItemExpiration`; retained the Chinese APIs as one-way `wrapper tương thích`, preserving validation behavior, item data, SQL/schema and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS qi-gong and martial-honor caller migration I: changed 35 qi-gong and 24 martial-honor callers to `InitializeQiGong` and `UpdateMartialHonorEffects`; retained Chinese APIs as one-way `wrapper tương thích`, preserving opcode 27648, formulas, SQL/schema, packet/protocol and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS equipment-effect caller migration I: changed 100 item/status/trade/inventory/character callers to `RecalculateEquipmentEffects`; retained `更新装备效果` as a one-way `wrapper tương thích`, preserving opcode 30208, calculations, broadcast layout, SQL/schema and Lua/reflection surfaces; overload/collision audits and both builds pass with zero errors.
- GS player-data update caller migration I: changed 56 status/mission/trade/wedding/item/character callers to `UpdatePlayerData`; retained `更新人物数据` as a one-way `wrapper tương thích` and preserved packet builder `得到更新人物数据`, payload/protocol, SQL/schema and Lua/reflection surfaces; collision audit and both builds pass with zero errors.
- GS character-and-warehouse persistence migration I: changed 14 mentor/student, pet/warehouse, membership, online-status and guild callers to English persistence methods; retained Chinese APIs as one-way `wrapper tương thích`, preserving stored procedure names/parameters, SQL/schema, packet/protocol and Lua/reflection surfaces; audits and both builds pass with zero errors.
- GS item-check state: renamed 2 private Chinese backing fields to English for item identity/type; public properties, data contract, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared and both builds pass.
- GS coordinate/status/player state: renamed 8 private Chinese backing fields to English across villa coordinates, item recycle and player martial-honor/drop-rate state; public properties, data contracts, wrappers, packet/protocol, SQL/schema and Lua/reflection surfaces unchanged; old references cleared after declaration correction and both builds pass.
- GS hand-off/movement/trade documentation: added Vietnamese business-purpose comments above 20 English server-switch, character login/movement, honor/guild, teleport and trade methods; signatures, wrappers, packet/protocol, SQL/schema and Lua/reflection behavior unchanged; both builds pass.
- GS health-mana-sp implementation bridge migration I: introduced `UpdateHealthManaSpCore`; the English entrypoint calls the core and `更新HP_MP_SP` is wrapper-only, with packet/state layout unchanged; paired GS/LoginServer Debug x86 builds pass with zero errors.
- GS health-mana-sp caller migration I: changed 187 direct `Players` calls to `UpdateHealthManaSp`; retained the Chinese compatibility wrapper and parameterized `ScriptClass` overload, preserving packet/state, SQL/schema and Lua/reflection contracts; paired builds pass with zero errors.
- LoginServer World state usage continuation I: changed two remaining server-shout queue runtime reads to `LionRoarQueue`; preserved Chinese backing fields, INI keys, log text and protocol contracts after collision audit; paired builds pass with zero errors.
- LoginServer session-state property usage continuation I: changed six `userlist.cs` reads to `OnlineTime`; retained `在线时间` compatibility property and preserved session formatting, protocol, SQL/schema and Lua/reflection surfaces; paired builds pass with zero errors.
- LoginServer server-shout and capacity state usage migration I: changed 10 qualified accesses to English state properties; retained Chinese properties, `狮子吼` command/type, packet, SQL/schema and Lua/reflection contracts; collision audit and paired builds pass with zero errors.
- GS character-mission notification migration I: changed 14 mission-list notification callers to `SendCharacterMissionData`; retained `更新人物任务` as a one-way `wrapper tương thích`, preserving opcode 34048, payload, SQL/schema, protocol and Lua/reflection surfaces; audits and paired builds pass with zero errors.
- LoginServer server-capacity assignment migration I: changed two runtime assignments to `MaxOnlinePlayers`; retained `最大在线` compatibility property and the `更新服务器配置` command/data contract; audits and paired builds pass with zero errors.
- GS title-item expiration implementation migration I: moved the implementation to `ExpireTitleItemsCore`; retained `称号物品结束` as one-way `wrapper tương thích`, preserving item effects, packet, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS English packet-handler direct dispatch migration I: changed 9 English handlers to direct English target calls; retained Chinese wrappers and preserved signatures, packet/protocol, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS pet prompt implementation migration I: introduced `SendSummonPromptCore` and `SendPetNamingPromptCore`; retained Chinese wrappers and preserved packet bytes, opcode 22288, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS qi-gong implementation bridge migration I: introduced `StoreCounterQigongCore` and `LearnNewQigongCore`; retained Chinese APIs as one-way `wrapper tương thích`, preserving skill state, packet, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS task dispatcher English caller migration I: changed 18 task branches to English handlers; retained Chinese wrappers and preserved task IDs, packet/protocol, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS mission dispatcher English caller migration I: changed 20 promotion/pet/orb branches to English handlers; retained Chinese `wrapper tương thích` APIs and preserved mission IDs, packet/protocol, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS mission-hint caller migration I: changed 147 promotion/pet-mission callers to `BuildMissionHint`; retained `任务提示` as one-way `wrapper tương thích`, preserving prompt packet, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS pet equipment and profession migration I: changed 27 callers to `UpdateSummonedPetEquipmentDisplay` and `ChangePetProfession`; retained Chinese wrappers and preserved opcodes 40960/32256, packets, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS mission packet dispatch cleanup I: changed four callers from Chinese packet methods to `ModifyPacket`/`HandleMissionPacket`; retained compatibility wrappers and preserved packet/protocol, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS skill-training caller migration I: changed 20 qualified callers to English skill APIs; retained Chinese `wrapper tương thích` methods and preserved skill indices, packets, SQL/schema and Lua/reflection contracts; audits and paired builds pass with zero errors.
- GS skill-training caller migration II: changed 10 additional qualified call pairs to English APIs (30 pairs total); retained Chinese compatibility wrappers and preserved skill/protocol contracts; audits and paired builds pass with zero errors.
- GS skill-training caller migration III: changed 10 additional qualified call pairs to English APIs (40 pairs total); retained Chinese `wrapper tương thích` methods and preserved skill/protocol contracts; audits and paired builds pass with zero errors.
- GS skill-training caller migration IV: changed 10 additional qualified call pairs to English APIs (50 pairs total); retained Chinese `wrapper tương thích` methods and preserved script-facing, skill, packet and SQL/schema contracts; audits and paired builds pass with zero errors.
- GS skill-training caller migration V: changed 10 additional qualified call pairs to English APIs (60 pairs total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 241, and paired builds pass with zero errors.
- GS skill-training caller migration VI: changed 20 additional qualified call-sites to English APIs (80 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 221, and paired builds pass with zero errors.
- GS skill-training caller migration VII: changed 20 additional qualified call-sites to English APIs (100 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 199, and paired builds pass with zero errors.
- GS skill-training caller migration VIII: changed 21 additional qualified call-sites to English APIs (121 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 178, and paired builds pass with zero errors.
- GS skill-training caller migration IX: changed 24 additional qualified call-sites to English APIs (145 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 154, and paired builds pass with zero errors.
- GS skill-training caller migration X: changed 20 additional qualified call-sites to English APIs (165 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 134, and paired builds pass with zero errors.
- GS skill-training caller migration XI: changed 20 additional qualified call-sites to English APIs (185 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 114, and paired builds pass with zero errors.
- GS skill-training caller migration XII: changed 43 additional qualified call-sites to English APIs (228 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 91, and paired builds pass with zero errors.
- GS skill-training caller migration XIII: changed 42 additional qualified call-sites to English APIs (270 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 72, and paired builds pass with zero errors.
- GS skill-training caller migration XIV: changed 38 additional qualified call-sites to English APIs (308 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 53, and paired builds pass with zero errors.
- GS skill-training caller migration XV: changed 20 additional qualified call-sites to English APIs (328 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 33, and paired builds pass with zero errors.
- GS skill-training caller migration XVI: changed 42 additional qualified call-sites to English APIs (370 total); retained Chinese `wrapper tương thích` methods, legacy qualified inventory 12, and paired builds pass with zero errors.
- GS skill-training caller migration XVII: changed the final 12 non-script qualified call-sites to English APIs (382 in `Players.cs`); retained the protected `ScriptClass` call and Chinese `wrapper tương thích` methods, with paired builds passing zero errors.
- GS packet mutation caller migration I: changed 20 internal callers to `ModifyPacket(byte[], int)`; retained `封包修改` as `wrapper tương thích` and preserved payload, lengths, opcodes, SQL/schema and Lua/reflection surfaces; paired builds pass with zero errors.
- GS packet mutation caller migration II: changed 20 additional internal callers to `ModifyPacket`; retained the Chinese `wrapper tương thích`, preserved packet payload/length/opcode and paired builds pass with zero errors.
- GS packet mutation caller cleanup II: changed the final 3 internal packet callers to `ModifyPacket`; retained the wrapper-only Chinese API and preserved packet contracts; paired builds pass with zero errors.
- LoginServer connection lifecycle comment synchronization I: documented 5 English port/session/disconnect APIs and marked Chinese wrappers as `wrapper tương thích`; signatures and wire contracts unchanged.
- GitHub authentication hardening I: documented canonical account `vipthisaocpqn`, credential cleanup, secret protection, and mandatory push verification; runtime source behavior unchanged.
- GS guild-alliance caller migration I: changed 10 `天魔神宫.cs` DB API callers to English canonical methods; retained Chinese wrappers and preserved SQL/schema, protocol strings, packet data and Lua/reflection surfaces.
- GS faction-war caller migration I: changed 12 faction-war event/score/notification callers to English canonical APIs; retained Chinese wrappers and preserved packet bytes, opcodes, lengths, protocol strings, SQL/schema and Lua/reflection surfaces.
- GS faction-war caller migration II: changed 6 remaining `Players.cs` faction-war packet/close callers to English canonical APIs; retained Chinese wrappers and preserved packet arguments, lengths, opcodes and protocol strings.
- GS gold-operation caller migration I: moved the implementation to English `AuditGoldData(...)` with Vietnamese business comment and migrated 20 callers; Chinese wrapper, parameter order, stored procedure and database contracts unchanged.
- GS gold-operation caller migration II: changed 20 additional `Players.cs` gold-operation callers to `AuditGoldData`; preserved the Chinese wrapper, stored procedure, SQL/schema, packet and protocol contracts.
- GS gold-operation caller migration III: changed 20 additional gameplay/GM callers to `AuditGoldData`; preserved source strings, operation values, persistence behavior, wrapper and script/database contracts.
- GS gold-operation caller migration IV: changed the final 18 runtime gold-operation callers to `AuditGoldData`; preserved wrapper, ScriptClass, SQL/schema, stored procedure, packet and protocol contracts.
- GS diamond-operation caller migration I: moved the implementation to English `AuditDiamondData` with Vietnamese business comment and migrated 20 callers; preserved the Chinese wrapper, diamond persistence, SQL/schema, packet/protocol and script contracts.
- GS diamond-operation caller migration II: changed the final 15 runtime diamond callers to `AuditDiamondData`; preserved wrapper-only legacy API and all diamond persistence/protocol contracts.
- GS martial-merit caller migration I: moved the implementation to English `AdjustMartialMerit` and migrated 20 callers; preserved Chinese wrapper, merit history, packet data, SQL/schema and script contracts.
- GS martial-merit caller migration II: changed 20 additional gameplay callers to `AdjustMartialMerit`; preserved wrapper, merit logging, packets, SQL/schema, protocol and script contracts.
- GS martial-merit caller migration III: changed 20 additional runtime callers to `AdjustMartialMerit`; preserved merit values, history logging, packet data, SQL/schema, protocol and script contracts.
- GS account-ban caller migration I: moved the implementation to English `BanAccount` and migrated 20 runtime callers; preserved SQL update fields, lock duration/reason, client disconnect, packets and protocol contracts.
- GS account-ban caller migration II: moved command-based banning to English `BanAccountByCommand` and migrated 4 validation callers; preserved both Chinese wrappers, the UI overload, SQL lock behavior and disconnect contracts.
- GS activity-countdown caller migration I: moved countdown implementation to English `SendOtherActivityCountdown` and migrated 26 callers; preserved Chinese wrapper, packet bytes/offsets/opcode/length and client protocol.
\n+- GS money/pickup prompt caller migration I: moved implementations to English SendMoneyPrompt and SendPickupItemPrompt, migrated 30 runtime callers, preserved Chinese wrappers and packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS qi-gong lookup caller migration I: moved `PlayersBes` implementation to `GetQiGongId`, migrated 25 callers, preserved Chinese wrapper and private World overload, and left packet/SQL/schema/protocol/Lua surfaces unchanged; paired builds passed.
\n+- GS PVP equipment and martial-pill limit caller migration I: moved implementations to English, migrated 24 callers, preserved Chinese wrappers and all gameplay/protocol/persistence contracts; paired builds passed.
\n+- GS effect-status caller migration I: moved three status implementations to English, migrated 20 combat callers, preserved effect IDs/state checks and Chinese wrappers, with packet/protocol/SQL/schema/Lua surfaces unchanged; paired builds passed.
\n+- GS effect-status caller migration II: changed 26 additional combat/status callers to English APIs; preserved effect IDs, conditions, wrappers and packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS effect-status caller migration III: moved Sorrow/Full Moon/Rainbow status implementations to English, migrated 17 callers and cleared remaining prior status callers; preserved effect IDs, combat logic, wrappers and packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS effect-status caller migration IV: moved Red Moon/Crippled/Eclipse status implementations to English, migrated 11 callers, preserved effect IDs, wrappers and protocol/persistence contracts; paired builds passed.
\n+- GS qi-gong bonus caller migration I: moved four bonus implementations to English, migrated 20 callers, corrected `PID` to `pid` in two method bodies, preserved lookup tables and all packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS qi-gong bonus caller migration II: changed 20 additional combat callers to `GetQiGongBonus`; preserved coefficients, lookup behavior, wrapper and packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS qi-gong bonus caller migration III: changed 20 additional combat callers to `GetQiGongBonus`; preserved coefficients, lookup behavior, wrapper and packet/protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS qi-gong bonus caller migration IV: changed the final 12 runtime bonus callers to English APIs; preserved every packet formula operand, wrappers, lookup tables and protocol/SQL/schema/Lua contracts; paired builds passed.
\n+- GS/LoginServer connection command caller migration II: changed one GS packet-dispatch caller from Chinese `更新配置` to English `ApplyCharacterConfigurationCore` and renamed four non-protocol locals in the kick handler; preserved all command strings, packet contracts and Chinese wrappers.
\n+- LoginServer hand-off state caller migration I: changed `CompleteServerSwitch`, `HandleSessionTimeout`, and `HandleServerSwitchTimeout` to use English state aliases; Chinese properties and all timing/protocol/persistence behavior remain intact.
\n+- LoginServer server-list wrapper parameter migration I: renamed local wrapper parameters in four Chinese entrypoints to `serverId`/`worldId`; wrapper names, core calls, packet/protocol/SQL/schema/Lua surfaces unchanged.
\n+- LoginServer connection-state identifier migration I: renamed private `userid` fields and `worldid` parameters to `userId`/`worldId` in `KillClass`, `SevConnClass` and `NetState`; public APIs, wrappers and routing behavior unchanged.
\n+- GS client version-state caller migration I: changed one internal version-gate read from `版本验证` to `IsVersionVerified`; kept the legacy field and changed no timeout, packet, protocol, SQL/schema or Lua surface.
\n+- GS client disconnect callback migration I: renamed private callback `自动断开事件` to `HandleAutomaticDisconnect` and updated only the timer delegate; logs, timing, packet/protocol/SQL/schema/Lua surfaces unchanged.
\n+- GS packet sender canonicalization I: introduced private English cores for `Send多包`/`Send单包`, redirected English APIs to them, and retained Chinese wrappers; packet bytes, framing, offsets, lengths and encryption unchanged.
\n+- LoginServer framed sender parameter migration I: renamed only `SendFramedPacket` parameters to English names; retained Chinese wrapper `发送` and unchanged CC99 header/payload/length/socket behavior.
\n+- GS/LoginServer receive-dispatch transport audit I: renamed GS `SendText` and Chinese wrapper parameter `msg` to `message`; audited 20 receive/dispatch APIs and changed no command string, frame, packet, SQL/schema or Lua surface.
\n+- GS raw packet sender parameter migration I: renamed only `NetState.Send` parameters and its diagnostic reference; preserved packet headers, offsets, fallback path, socket behavior and cross-server contracts.
\n+- GS receive/disconnect callback canonicalization I: renamed private `Decrypta1`/`reflashClient`, added English `RemoveWorldRegistration`, and redirected internal callers; retained Chinese wrapper and unchanged packet/socket/protocol behavior.
\n+- GS logout notification canonicalization I: renamed the canonical implementation from `IDout` to `NotifyLoginServerLogout`, redirected internal callers and retained `IDout` wrapper; `用户登出` payload and logout callback unchanged.
\n+- GS bot-offline mode canonicalization I: renamed the `离线挂机` implementation to `EnableBotOfflineMode`, redirected two internal callers and retained the Chinese wrapper; preserved `假人` state, socket disconnect and all protocol/persistence surfaces.
\n+- GS offline session canonicalization I: renamed `Offline`/`DisposedOffline` to `EnableOfflineTrainingMode`/`DisposeOfflineSession`, redirected two training callers, retained legacy wrappers and preserved cleanup order and contracts.
\n+- GS offline cleanup caller migration I: migrated 15 cleanup callers to `DisposeOfflineSession`; retained `DisposedOffline` wrapper for 29 remaining legacy references and changed no state, command, packet, SQL/schema or Lua behavior.
\n+- GS offline cleanup caller migration II: migrated 20 `UserList` cleanup callers to `DisposeOfflineSession`; retained 7 differently-indented legacy calls for the next batch and changed no cleanup, protocol or persistence behavior.
\n+- GS offline cleanup caller migration III: migrated the final 7 `UserList` callers to `DisposeOfflineSession`; retained public `DisposedOffline` wrapper and changed no cleanup, packet, command, SQL/schema or Lua surface.
\n+- GS offline cleanup caller migration IV: migrated the final 2 `TMTool/HPHCreateItem` callers to `DisposeOfflineSession`; retained only the public compatibility wrapper and preserved all cleanup/protocol/persistence behavior.
\n+- GS session flag caller migration I: replaced internal Chinese flag accesses in constructor, offline cleanup and socket logout with English aliases; backing fields, values, command/packet/SQL/schema/Lua surfaces unchanged.
\n+- GS disconnect timer identifier migration I: renamed private field `自动断开` to `automaticDisconnectTimer` across 20 references; kept Chinese diagnostic text and changed no timer, packet, command or persistence behavior.
\n+- GS connection running-state identifier migration I: renamed private `m_xunning` to `isRunning` across 8 references; public `xunning`/`IsRunning` APIs and socket/packet behavior unchanged.
\n+- GS activity-time state alias migration I: added English `LastActivityTime` over legacy `Ljtime` and changed only constructor state initialization; timeout, packet/protocol/SQL/schema/Lua behavior unchanged.
\n+- LoginServer AT transport canonicalization I: renamed private decrypt callback and transport parameters in `AtServerConnect`; preserved encryption bytes, length, callback, commands, SQL/schema and Lua surfaces.
\n+- LoginServer AT payload sender canonicalization I: introduced `SendBinaryPayload`, migrated 10 callers, retained `Sendbyte` wrapper and changed no AT header/payload/length/callback behavior.
\n+- LoginServer AT connection identifier migration I: renamed only the private port field and setup parameter in `AtServerConnect`; endpoint, timer, packet, command, SQL/schema and Lua surfaces unchanged.
\n+- LoginServer AT socket state identifier migration I: renamed private `dataReceive`/`disposed` to `receiveBuffer`/`isDisposed` across 16 references; public APIs, callbacks and protocol/persistence surfaces unchanged.
\n+- GS cloud-offline mode canonicalization I: renamed `TreoMatTrenDamMayKhiOffline` to `EnableCloudOfflineMode`, redirected one caller and retained a one-way wrapper; preserved `云挂机` state, socket behavior and all contracts.
\n+- GS socket logout callback canonicalization I: renamed `logout` implementation to `HandleSocketLogout`, redirected the Listener caller and retained `logout` wrapper; cleanup order, flags, commands and packet/persistence contracts unchanged.
\n+- LoginServer AT send callback canonicalization I: renamed active callbacks to `OnSendCompleted`/`OnAuxiliarySendCompleted`, redirected all `BeginSend` registrations, retained legacy wrappers and changed no frame, command, SQL/schema or Lua surface.
\n+- LoginServer connection model state identifier migration I: renamed private backing fields to `boundAccount`, `offlineTraining` and `lineId`; public property/API and protocol/persistence surfaces unchanged.
\n+- GS siege timer callback canonicalization I: renamed four active callbacks to `HandleSiegeTimer1`-`HandleSiegeTimer4`, corrected the restart registration, retained Chinese wrappers and changed no timer/protocol/persistence behavior.
\n+- GS world-boss timer callback canonicalization I: redirected world-boss spawn/despawn cleanup, player invincibility expiry and global boss timer registrations to English handlers; protocol, packet and persistence surfaces unchanged.
\n+- GS wedding preparation timer canonicalization I: redirected three wedding timer registrations to `HandleWeddingPreparationTimerExpired`, retained the legacy wrapper and changed no wedding/protocol/persistence behavior.
\n+- GS NPC/form/party timer handler canonicalization I: renamed seven private timer handlers in `NpcClass`, `Form1` and `组队Class`; registrations and references aligned, no external/protocol/persistence surface changed.
\n+- GS lucky-player event callback canonicalization I: renamed three public timer callbacks, redirected all event registrations, retained compatibility wrappers and changed no reward/protocol/persistence behavior.
\n+- GS Players combat timer callback canonicalization I: renamed six timer handlers and redirected eight registrations, retained Chinese wrappers for three public callbacks, and changed no combat/resource/protocol/persistence behavior.
\n+- GS DB account/siege API canonicalization I: renamed five DB methods and migrated five GS callers; retained Chinese wrappers and changed no SQL text, schema, protocol or packet surface.
\n+- GS DB drop/loot history API canonicalization I: renamed five DB methods and migrated safe callers; retained Chinese wrappers and changed no SQL/schema, protocol or packet surface.
\n+- GS DB account data API canonicalization II: renamed five account-data DB methods and retained one-way Chinese wrappers; stored procedures, SQL/schema, protocol and packet surfaces unchanged.
\n+- GS DB shop/warehouse history API canonicalization I: renamed two DB transaction-history methods and retained one-way Chinese wrappers; SQL/schema, protocol and packet surfaces unchanged.
\n+- GS DB currency/honor/login history API canonicalization I: renamed three DB history methods, retained Chinese wrappers, and changed no SQL/schema, protocol or packet surface.
\n+- GS DB account/history caller migration I: migrated internal callers for seven account/history APIs to English canonical methods; wrappers and all SQL/protocol/persistence contracts preserved.
\n+- GS DB shop/warehouse caller migration I: migrated six transaction-history callers to English methods; preserved Chinese wrappers, transaction arguments, SQL/schema, protocol and packet contracts.
\n+- GS DB recharge ranking API canonicalization I: renamed two ranking DB methods, retained Chinese wrappers and preserved ranking SQL/schema, protocol and packet contracts.
\n+- GS DB recharge ranking caller migration I: migrated all 20 `Form2` callers to English methods; retained Chinese wrappers and preserved ranking SQL/schema, protocol and packet contracts.
\n+- GS DB item transaction/lock API canonicalization I: renamed two item-history DB methods, retained Chinese wrappers and changed no SQL/schema, protocol or packet surface.
\n+- GS DB item transaction/lock caller migration I: migrated all 10 Players callers to English methods; preserved wrappers, transaction arguments, SQL/schema, protocol and packet contracts.
\n+- GS DB guild lifecycle API canonicalization I: renamed five guild lifecycle DB methods and migrated 15 callers; retained explicit compatibility wrappers and preserved SQL/schema, protocol, packet and Lua surfaces.
GS DB guild query and daily-task API canonicalization I: renamed seven DB APIs, preserved SQL/schema/protocol/packet contracts, and retained Chinese `wrapper tương thích` entrypoints.
GS DB honor/mail English facade batch I: added 17 English facade methods with Vietnamese business comments; no SQL/schema/protocol/packet/Lua changes, and caller migration plus wrapper inversion remains queued.
GS DB mail/relationship canonicalization II: English implementations now own six mail/relationship/character-name APIs; callers migrated and SQL/schema/protocol/packet/Lua surfaces preserved.
GS DB honor update canonicalization I: migrated four honor-update APIs and five callers to English; preserved SQL/schema/protocol/packet/Lua surfaces and one-way Chinese wrappers.
GS DB honor create/query caller migration I: moved 10 callers to English APIs; preserved stored procedures, SQL/schema, protocol, packet and Lua contracts.
GS DB daily-task caller migration I: migrated seven Players caller sites to English daily-task methods; no SQL/schema/protocol/packet/Lua changes.
GS DB daily-task and guild-query caller migration II: moved remaining targeted callers to English APIs; preserved wrappers and all SQL/schema/protocol/packet/Lua contracts.
GS item-name caller migration I: replaced one Chinese getter caller with English `GetItemName`; no item layout, SQL/schema, protocol or packet changes.
GS DB history parameter canonicalization I: renamed implementation parameters for currency/honor history; no persistence, protocol, packet or Lua contract changes.
GS DB ranking/login parameter canonicalization II: renamed implementation parameters only; preserved Chinese wrappers, SQL/schema, protocol, packet and Lua surfaces.
GS DB item transaction parameter canonicalization I: renamed transaction/lock implementation parameters only; SQL/schema/protocol/packet/Lua surfaces unchanged.
GS DB store/guild parameter canonicalization I: renamed store and guild-war implementation parameters only; no persistence, protocol, packet or Lua contract changes.
GS DB warehouse/guild-war parameter canonicalization II: renamed implementation parameters only; no SQL/schema/protocol/packet/Lua changes.
GS guild emblem/master API canonicalization II: introduced English guild-master implementation and normalized emblem variables; preserved all SQL/schema/protocol/packet/Lua contracts.
GS faction honor local-variable canonicalization I: renamed local variables only; no SQL/schema/protocol/packet/Lua changes.
GS honor ranking API canonicalization I: canonicalized player/guild honor ranking methods and local variables; preserved SQL/schema/protocol/packet/Lua contracts.
GS DB warehouse local-variable canonicalization I: renamed warehouse-loader locals only; no SQL/schema/protocol/packet/Lua changes.
GS drop-history local-variable canonicalization I: renamed RecordDrop locals only; no SQL/schema/protocol/packet/Lua changes.
GS first-drop/box-opening local-variable canonicalization I: renamed local variables only; no SQL/schema/protocol/packet/Lua changes.
GS honor creation API canonicalization I: inverted four honor creation methods to English implementations; preserved Chinese wrappers and all persistence/protocol/packet/Lua contracts.
GS honor query API canonicalization I: inverted four honor query methods to English implementations; no SQL/schema/protocol/packet/Lua changes.
GS master-apprentice API canonicalization I: renamed four relationship APIs and migrated six callers; preserved SQL/schema/protocol/packet/Lua contracts.
GS item/pet-equipment API canonicalization I: canonicalized two APIs and migrated two callers; preserved Chinese wrappers and SQL/schema/protocol/packet/Lua contracts.
GS item-lock caller migration I: migrated seven direct callers from the Chinese API to the English canonical implementation; preserved SQL and compatibility wrapper.
GS equipment attribute workflow canonicalization I: canonicalized ten PlayersBes methods and migrated internal callers; preserved Chinese wrappers, SQL, packet payload/opcodes and Lua surfaces.
GS equipment workflow verification I: retained legacy parameter identifiers intentionally where body-wide variable migration was not yet audited; no protocol or persistence strings changed.
GS crafting packet handler canonicalization II: moved the craft-action implementation to English and kept the Chinese wrapper; no packet opcode, payload, offset or SQL changes.
GS crafting packet handler canonicalization II completed: canonicalized four related crafting handlers and preserved all packet offsets, lengths, opcodes, payload bytes and SQL behavior.
GS pet combat API canonicalization I: canonicalized three companion/attack-health methods; preserved Chinese wrappers and combat/SQL/protocol contracts.
GS inventory item-creation API canonicalization I: canonicalized the 13-argument AddItemWithAttributes implementation; audited 14-argument overload collision and preserved item packet/SQL/protocol contracts.
GS gameplay random helper canonicalization I: moved random-range implementation to GetRandomNumber and preserved the Chinese wrapper; no protocol/SQL changes.
GS trade-lock helper canonicalization I: canonicalized IsTradeItemLocked and IsItemJobLocked and migrated eight callers; preserved Chinese wrappers and trade/item packet contracts.
GS warehouse workflow canonicalization I: canonicalized five warehouse operation/initialization APIs and preserved Chinese wrappers, warehouse packet layout and SQL behavior.
GS inventory item-creation overload canonicalization II: canonicalized the 14-argument AddItemWithAttributes overload; preserved overload signature, item packet mapping, SQL and Chinese wrapper.
GS bound-item API canonicalization I: canonicalized three bound-item inventory/warehouse methods; preserved named arguments, binding flags, packet layouts and SQL/storage behavior.
GS pet inventory validation helper canonicalization I: canonicalized five pet/stack validation helpers and migrated nine callers; preserved item IDs, quantity rules, warehouse state and packet contracts.
GS warehouse equipment transfer canonicalization I: canonicalized two warehouse transfer methods; preserved legacy named parameters, money/item checks, packet layout and SQL behavior.
GS warehouse transfer caller migration II: migrated 14 transfer and warehouse-money callers; preserved Chinese wrapper signatures and all packet/SQL contracts.
LoginServer hand-off state caller migration I: changed five internal `SockClient` references to `PacketServerSwitchFlag`; preserved legacy property, command string, payload ordering, SQL/schema and Lua surfaces.
GS item attribute state canonicalization I: renamed four `Itimesx` state properties to English canonical APIs and kept Chinese wrappers; preserved attribute bytes, offsets, protocol, SQL/schema and Lua surfaces.
GS configuration API canonicalization I: canonicalized 11 configuration properties and added the corrected `PetExperienceRate` alias; preserved Chinese compatibility members, bitmask behavior, SQL/schema, protocol and Lua surfaces.
GS lottery reward state canonicalization I: canonicalized four reward-state properties and retained Chinese wrappers; preserved lottery values, SQL/schema, protocol and Lua surfaces.
GS crafting item state API canonicalization I: added 16 English item-state properties with Vietnamese business comments; preserved Chinese properties, FLD fields, item bytes, SQL/schema, protocol and Lua surfaces.
GS ranking and event model API canonicalization I: added 10 English `EventTopClass` properties and corrected `Guildxanking.Rebirth`; preserved Chinese fields, aliases, record layout, SQL/schema, protocol and Lua surfaces.
GS guild model type canonicalization I: canonicalized `GuildRanking` and `GuildBattleRecord`, retaining typo/Chinese compatibility types; preserved inheritance, field layout, SQL/schema, protocol and Lua surfaces.
GS mission promotion caller migration I: migrated 16 mission-stage callers to `SetMissionStage`; preserved `设置任务` wrapper, mission IDs/stages, packet opcodes/payloads, SQL/schema and Lua surfaces.
GS abnormal status caller migration I: migrated 10 callers to English abnormal-status APIs; preserved Chinese overload wrappers, effect IDs, durations, packet behavior, SQL/schema and Lua surfaces.
GS status lifecycle caller migration I: migrated six typed cleanup callers to English lifecycle APIs; preserved Chinese event compatibility, status IDs, disposal order, packet behavior, SQL/schema and Lua surfaces.
GS skill API caller migration I: migrated internal `InitializeSkill` and `LearnSkillFromBook` callers; preserved Chinese compatibility entrypoints, skill IDs/rules, packet behavior, SQL/schema and Lua surfaces.
GS bloodstone qigong bonus caller migration I: migrated 68 equipment callers to `GetSingleQiGongBonusFromBloodstone`; preserved Chinese wrapper, qigong IDs/formulas, packet behavior, SQL/schema and Lua surfaces.
GS item accessor caller migration I: migrated nine internal item accessor calls to English APIs; preserved Chinese wrappers, item bytes/IDs/weights, packet behavior, SQL/schema and Lua surfaces.
GS player status packet API canonicalization I: canonicalized `Players.ApplyStatusEffect(byte[],int,int)` and preserved Chinese wrapper/parameters; retained opcode 34560, payload order/offsets, SQL/schema, protocol and Lua surfaces.
GS player status caller migration II: migrated 330 callers to `ApplyStatusEffect`; preserved Chinese wrapper, opcode 34560, payload/order/offsets, SQL/schema and Lua surfaces.
GS extended status packet API canonicalization I: canonicalized `Players.ApplyNewStatusEffect` and migrated two callers; preserved `状态效果New`, opcode 35328, payload/order/offsets, SQL/schema and Lua surfaces.
GS NPC reward calculation API canonicalization I: canonicalized four NPC reward methods and migrated reward distribution callers; preserved Chinese wrappers, formulas, random ranges, SQL/schema, protocol and Lua surfaces.
GS NPC damage dealer API canonicalization I: canonicalized `FindTopDamageDealer` and migrated two callers; preserved Chinese wrapper, damage aggregation, packet behavior, SQL/schema and Lua surfaces.
GS NPC drop API canonicalization I: canonicalized three-argument `DropItem`; preserved `掉出物品`, drop data, item IDs, packet generation, SQL/schema and Lua surfaces.
GS NPC drop caller migration I: migrated six `NpcClass` drop callers to `DropItem`; preserved Chinese wrapper, item/drop payload behavior, SQL/schema and Lua surfaces.
GS boss drop API canonicalization I: canonicalized `ProcessBossMonsterDrop` and migrated its caller; preserved Chinese wrapper, drop/item payload behavior, SQL/schema and Lua surfaces.
GS party job restriction API canonicalization I: canonicalized `CalculatePartyJobRestriction` and migrated its caller; preserved Chinese wrapper, thresholds/ratios, packet behavior, SQL/schema and Lua surfaces.
GS NPC combat broadcast caller migration I: migrated four typed callers to English NPC APIs; preserved Chinese wrappers, combat/death state, packet behavior, SQL/schema and Lua surfaces.
GS NPC area broadcast caller migration I: migrated eight raw NPC broadcast callers to `BroadcastNpcData`; preserved `广播数据`, packet bytes/lengths, operation codes, SQL/schema and Lua surfaces.
GS NPC death/drop workflow caller migration I: migrated internal death/drop/reward callers to English APIs; preserved Chinese wrappers, formulas, drop selection, packet state, SQL/schema and Lua surfaces.
GS NPC state/combat caller migration II: migrated internal state/combat callers to English APIs; preserved wrappers, virtual overloads, packet behavior, SQL/schema and Lua surfaces.
LoginServer hand-off English property storage I: redirected 11 English session/hand-off properties to English backing fields; preserved Chinese properties, payload ordering/values, SQL/schema and Lua surfaces.
LoginServer hand-off English property storage II: redirected seven additional English session aliases to English backing fields; preserved Chinese properties, payload ordering/values, SQL/schema and Lua surfaces.
LoginServer timer state storage I: moved two timer storages to English backing fields; preserved `npcyd`/`换线timer` compatibility properties, timing behavior, SQL/schema and Lua surfaces.
LoginServer session timer caller migration I: migrated 15 internal timer disposal callers to `SessionActivityTimer`; preserved `npcyd` compatibility, lifecycle behavior, SQL/schema and Lua surfaces.
GS player combat/session state English aliases I: added 20 English properties over unchanged player state storage; preserved Chinese fields, packet/reflection behavior, SQL/schema and Lua surfaces.
GS robot target caller migration I: migrated robot target callers to English properties; preserved Chinese fields, movement behavior, packet state, SQL/schema and Lua surfaces.
GS player time/trade caller migration I: migrated internal time/trade callers to English properties; preserved Chinese storage, gameplay timing, packet state, SQL/schema and Lua surfaces.
GS wedding state caller migration I: migrated internal wedding state callers to English properties; preserved Chinese storage, map/ticket/mode values, packet state, SQL/schema and Lua surfaces.
GS Wedding internal state canonicalization I: canonicalized `Wedding` mode/stage state; preserved Chinese storage, player `WeddingMode`, map/timer behavior, SQL/schema and Lua surfaces.
GS Wedding timer state aliases I: added 12 English timer aliases and migrated internal timer operations; preserved Chinese timer storage, callbacks, intervals, packet behavior, SQL/schema and Lua surfaces.
GS Wedding event state canonicalization II: canonicalized four private event state references; preserved original storage, timing, log text, packet behavior, SQL/schema and Lua surfaces.
GS Wedding participant state canonicalization I: renamed private participant and constructor variables to English; preserved participant objects, map IDs, event messages, packet state, SQL/schema and Lua surfaces.
GS shop cooldown caller migration I: migrated nine internal cooldown callers to English properties; preserved Chinese storage, thresholds, config keys, packet state, SQL/schema and Lua surfaces.
GS treasure-store cooldown caller migration II: migrated eight repeated treasure-store cooldown branches; preserved Chinese storage, item IDs, config keys, usage logging, packet state, SQL/schema and Lua surfaces.
GS synthesis state caller migration I: migrated 131 internal synthesis/revival state references to `GoldIngotSynthesisEnabled`; preserved Chinese storage, values, item IDs, transaction logging, packet state, SQL/schema and Lua surfaces.
GS player combat state English aliases II: added 20 English properties over unchanged combat/session storage; preserved Chinese fields, packet/reflection behavior, SQL/schema and Lua surfaces.
GS player combat caller migration I: migrated internal combat/session callers to English properties; preserved Chinese fields, method `清除怒气`, packet/reflection behavior, SQL/schema and Lua surfaces.
GS offline training caller migration I: migrated the external robot control caller to `IsOfflineTrainingCharacter`; preserved Chinese storage, state behavior, protocol, SQL/schema and Lua surfaces.
GS item and instance state caller migration I: migrated expedition party/revive, offline training/combat targets, packet-limit and box-notification callers; preserved Chinese storage, packet offsets/lengths, protocol, SQL/schema and Lua surfaces.
GS compatibility wrapper documentation batch I: documented 21 Chinese wrappers for party/quest/training/equipment/honor APIs; preserved English delegate direction, packet/protocol, SQL/schema and Lua surfaces.
GS compatibility wrapper documentation batch II: documented 21 Chinese wrappers for party/mentor/PVP/guild-war APIs; preserved English delegate direction, packet/protocol, SQL/schema and Lua surfaces.
GS drop and event state English aliases I: added 22 English state aliases for drop configuration and faction-war/PVP timing; preserved Chinese storage, packet/protocol, SQL/schema and Lua surfaces.
GS drop and faction-war caller migration I: migrated drop counters/eligibility and faction-war timer/victory callers; preserved Chinese storage, SQL column strings, packet/protocol and Lua surfaces.
GS PVP and event callback wrapper documentation I: documented 20 PVP/event/drop callbacks as compatibility wrappers; preserved timer order, packet/protocol, SQL/schema and Lua surfaces.
GS PVP timer state canonicalization I: migrated six PVP timer backing fields and constructor parameters to English; preserved Chinese callback wrappers, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS faction-war event state canonicalization I: migrated EventClass deadline/timer/NPC-list backing state to English; preserved Chinese callbacks, event timing, SQL/log strings, packet/protocol and Lua surfaces.
GS Boss event timer state canonicalization I: migrated three Nanlin Zhongli timer fields and countdown deadline to English; preserved Chinese callbacks, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS Immortal-Demon event state canonicalization I: migrated five event timers, battle/countdown state and thread combat fields to English; preserved Chinese APIs, event commands, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS world-boss and Fumo-instance timer state canonicalization I: migrated world-boss/Fumo timer and countdown backing state to English; preserved Chinese callbacks, public compatibility field, event messages, packet/protocol, SQL/schema and Lua surfaces.
GS Ice-Palace, Brawl and RPS timer state canonicalization I: migrated three instance classes' timer/deadline/countdown state; preserved Chinese callbacks, intervals, event messages, packet/protocol, SQL/schema and Lua surfaces.
GS red-packet, arena and guild-war timer state canonicalization I: migrated event timers, deadlines, countdowns, guild-war score map and time fields; preserved Chinese callbacks, intervals, event messages, packet/protocol, SQL/schema and Lua surfaces.
GS blood guild-war and martial blood-war timer state canonicalization I: migrated internal timer/deadline identifiers in `帮派战_血战` and `武林血战`; preserved Chinese callback wrappers, event messages, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS Wedding timer state canonicalization I: migrated 12 ceremony timer backing fields to English; preserved Chinese callback wrappers, ceremony messages, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS siege-war and field-boss state canonicalization I: migrated siege deadline/start fields and field-boss lifecycle state to English; preserved Chinese APIs, event messages, timer order, packet/protocol, SQL/schema and Lua surfaces.
GS NetState connection-mode backing state canonicalization I: migrated offline-training, bot, cloud-training and bound-account backing fields to English; preserved Chinese properties, LoginServer command strings, packet/protocol, SQL/schema and Lua surfaces.
GS NetState authentication and hand-off state canonicalization I: migrated login/online/authentication/switch/version state storage to English; preserved Chinese compatibility properties, LoginServer commands, packet/protocol, SQL/schema and Lua surfaces.
LoginServer SockClient connection backing state canonicalization I: migrated three connection backing fields to English; preserved Chinese legacy APIs, command strings, frame/payload layout, SQL/schema and Lua surfaces.
LoginServer World shout queue state canonicalization I: migrated shout queue, sequence ID and limit storage to English; preserved Chinese compatibility properties, announcement commands, packet/protocol, SQL/schema and Lua surfaces.
LoginServer connection configuration backing state canonicalization I: migrated five connection configuration backing values to English; preserved Chinese INI keys, command strings, packet/protocol, SQL/schema and Lua surfaces.
LoginServer connection policy backing state canonicalization I: migrated six IP/region/filter/socket policy backing values to English; preserved Chinese INI keys, log text, command strings, packet/protocol, SQL/schema and Lua surfaces.
LoginServer multi-login policy backing state canonicalization I: migrated six multi-login/recheck policy backing values to English; preserved Chinese INI keys, session commands, packet/protocol, SQL/schema and Lua surfaces.
LoginServer routing configuration backing state canonicalization I: migrated six region/line/node/GS routing backing values to English; preserved Chinese INI keys, command strings, packet/protocol, SQL/schema and Lua surfaces.
LoginServer infrastructure configuration backing state canonicalization I: migrated seven gateway/validation/limit/buffer/encryption backing values to English; preserved Chinese INI keys, command strings, packet/protocol, SQL/schema and Lua surfaces.
LoginServer ticket red-text state canonicalization I: migrated ticket red-text runtime callers to English canonical state; preserved Chinese compatibility property, command strings, packet/protocol, SQL/schema and Lua surfaces.
LoginServer player hand-off packet state canonicalization I: migrated hand-off packet backing storage to English; preserved Chinese compatibility property, command text, payload order, SQL/schema and Lua surfaces.
GS Players potion cooldown state canonicalization I: migrated potion-use cooldown storage and callers to English; preserved item IDs, gameplay timing, packet/protocol, SQL/schema and Lua surfaces.
GS Players skill-list state canonicalization I: migrated two internal skill-list fields and callers to English; preserved combat behavior, packet/protocol, SQL/schema and Lua surfaces.
GS Players crafting cost state canonicalization I: migrated crafting fee and Wuhuang currency state and callers to English; preserved item IDs, currency deductions, packet/protocol, SQL/schema and Lua surfaces.
GS/LoginServer login-IP API alignment corrective fix: migrated the GS stored-procedure caller to English `UpdateLoginIp`; preserved Chinese wrapper, procedure name, SQL and arguments.
GS DB audit-log API caller canonicalization I: migrated guild emblem, drop, first-drop, box-opening, guild-war bet and role/mail callers to English canonical APIs; preserved Chinese wrappers and all SQL/protocol surfaces.
GS Extreme Arena ranking model canonicalization I: added English ranking properties and migrated model consumers; preserved Chinese compatibility accessors, property types and packet field order/widths.
GS robot-market model canonicalization I: added English canonical robot-sale price/quantity properties and migrated callers; preserved DB column names, item attributes, pricing semantics and Chinese wrappers.
GS event-ranking state canonicalization I: moved 10 event-ranking fields to English backing state; preserved Chinese compatibility accessors, event values and protocol consumers.
GS siege and faction-war state canonicalization I: added English canonical siege/faction-war state and preserved timing, NPC, packet, command, SQL and Lua behavior through Chinese compatibility accessors.
GS siege and faction-war state canonicalization I follow-up: migrated remaining faction-war result-state reads/writes to English canonical storage; preserved Chinese compatibility accessor and event behavior.
GS robot connection factory canonicalization I: moved robot connection creation to English canonical method and preserved Chinese wrapper, loopback endpoint, port range and startup sequence.
GS PlayersBes runtime-state caller canonicalization I: migrated 20 state caller groups to existing English accessors; preserved Chinese backing fields, group/inventory/timer behavior and all packet/SQL/Lua surfaces.
GS PlayersBes movement/effect state caller canonicalization I: migrated 19 state caller groups to English accessors; preserved Chinese backing fields, combat values and packet/SQL/Lua surfaces.
GS PlayersBes inventory/QiGong/PVP method caller canonicalization I: migrated 15 inventory/QiGong/equipment/PVP callers to English methods; preserved Chinese wrappers, calculations and packet/SQL/Lua surfaces.
GS PlayersBes effect/inventory caller canonicalization II: migrated 20 effect, inventory, equipment, honor and character-refresh callers to English methods; preserved Chinese wrappers and packet/SQL/Lua surfaces.
GS startup/ranking loader caller canonicalization I: migrated 20 startup/admin loader and ranking callers to English methods; preserved Chinese implementations, initialization order and packet/SQL/Lua surfaces.
GS event/PVP caller canonicalization I: migrated 23 training, movement, PK, betting, faction-war and event cleanup callers to English methods; preserved Chinese wrappers and packet/SQL/Lua surfaces.
GS immortal-war/guild-war/boss caller canonicalization I: migrated 30 event callers for countdown, movement, PK, rewards, QiGong, guild data and boss cleanup; preserved Chinese compatibility and packet/SQL/Lua surfaces.
GS connection/event/status caller canonicalization I: migrated 25+ connection, event and status-effect callers; preserved protocol commands, overload semantics and packet/SQL/Lua surfaces.
GS combat respawn caller canonicalization I: migrated 20+ combat/event PK-mode and death-respawn callers; preserved Chinese compatibility, values, coordinates and packet/SQL/Lua surfaces.
GS runtime reward/loader/skill caller canonicalization I: migrated runtime reward, loader and promotion-skill callers to English methods; preserved Chinese compatibility and protocol/data surfaces.
GS PlayersBes residual caller cleanup I: migrated 9 verified PVP power, star-set and QiGong callers; preserved Chinese compatibility and packet/SQL/Lua surfaces.
GS competition/web-shop interface canonicalization I: aligned `ICompetitionPlayer` and `INewWebShopUser` English methods and callers; preserved Chinese compatibility, item IDs, coordinates and packet/SQL/Lua surfaces.
GS configuration packet state canonicalization I: migrated 40+ configuration state accesses in both hand-off packet paths; preserved ReadInt8 order, packet layout, SQL/schema and Lua surfaces.
LoginServer hand-off session worker state canonicalization I: added 28 Vietnamese-documented English aliases in `playerS`; preserved Chinese properties/backing state and packet/SQL/Lua surfaces; paired builds passed.
GS movement workflow caller canonicalization I: migrated 20 direct callers to `MoveCharacter`; preserved the Chinese implementation/wrapper direction, coordinates/map IDs and packet/SQL/Lua surfaces; paired builds passed.
GS movement workflow caller canonicalization II: migrated 20 additional direct callers to `MoveCharacter`; preserved the Chinese implementation/wrapper direction, original variables, coordinates/map IDs and packet/SQL/Lua surfaces; paired builds passed.
GS movement and level-up caller canonicalization III: migrated 20 direct callers to `MoveCharacter`/`UpgradeLevelPrompt`; preserved Chinese implementations, packet layout, coordinates/map IDs and packet/SQL/Lua surfaces; paired builds passed.
GS movement and level-up caller canonicalization IV: migrated 20 additional direct callers and added the Vietnamese-documented `UpgradeLevelPrompt` bridge; preserved Chinese implementations and packet/SQL/Lua surfaces; paired builds passed.
GS large-text notification caller canonicalization I: added `DisplayLargeText` and migrated 20 direct callers; preserved `显示大字`, opcode `35072`, payload ordering and packet/SQL/Lua surfaces; paired builds passed.
GS large-text notification caller canonicalization II: migrated 20 additional direct callers to `DisplayLargeText`; preserved `显示大字`, opcode `35072`, message IDs, payload ordering and packet/SQL/Lua surfaces; paired builds passed.
GS large-text notification caller canonicalization III: migrated 22 additional direct callers to `DisplayLargeText`; preserved `显示大字`, opcode `35072`, message IDs, payload ordering and packet/SQL/Lua surfaces; paired builds passed.
GS large-text notification caller canonicalization IV: migrated 21 additional direct callers to `DisplayLargeText`; preserved `显示大字`, opcode `35072`, message IDs, payload ordering and packet/SQL/Lua surfaces; paired builds passed.
GS large-text notification caller canonicalization V: migrated the final 10 direct callers to `DisplayLargeText`; preserved `显示大字`, opcode `35072`, message IDs, payload ordering and packet/SQL/Lua surfaces; paired builds passed.
GS health, mana and gold-talisman caller canonicalization I: added `RestoreCharacterHealth`, `RestoreCharacterMana` and `HasGoldTalisman`, migrating 23 callers; preserved Chinese implementations, event rules, packet/SQL/Lua surfaces and paired builds.
GS item-with-attributes overload caller canonicalization I: migrated 21 direct callers to `AddItemWithAttributes`; preserved both overloads, attribute order, item payloads, Chinese wrappers and packet/SQL/Lua surfaces; paired builds passed.
GS offline status and auto-play caller canonicalization I: added three documented English bridges and migrated 21 callers; preserved legacy rules, item IDs, movement values and packet/SQL/Lua surfaces; paired builds passed.
GS movement-state and arena-area caller canonicalization I: added two documented bridges and migrated 23 callers; preserved state IDs, area rules, Chinese implementations and packet/SQL/Lua surfaces; paired builds passed.
GS auto-play combat and ground-item caller canonicalization I: added documented bridges and migrated 24 callers; preserved item IDs, targets, coordinates, packet behavior and packet/SQL/Lua surfaces; paired builds passed.
GS advanced auto-play workflow caller canonicalization I: added documented bridges and migrated 20 callers; preserved skill IDs, chat values, legacy implementations and packet/SQL/Lua surfaces; paired builds passed.
GS party workflow caller canonicalization I: added three documented party bridges and migrated 20 callers; preserved membership, leave IDs, leader transitions and packet/SQL/Lua surfaces; paired builds passed.
GS party and auto-play support caller canonicalization II: migrated 22 direct callers to existing documented English bridges; preserved request IDs, player names, auto-play behavior, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS nearby-player refresh caller canonicalization I: migrated 20 internal Players callers to RefreshNearbyPlayers; preserved refresh ordering, Chinese implementation/wrapper and packet/SQL/Lua surfaces; paired builds passed.
GS NPC and ground-item refresh caller canonicalization I: added documented `RefreshNearbyNpcs`/`RefreshNearbyGroundItems` bridges and migrated 20 callers; preserved implementation direction, refresh ordering and packet/SQL/Lua surfaces; paired builds passed.
GS map-leave and mentor-support caller canonicalization I: added documented `LeaveCurrentMap` and migrated 23 callers across map leave, mentor and assist workflows; preserved request/state values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS player-attack packet caller canonicalization I: added documented `SendPlayerAttackData` and migrated 20 callers; preserved all eight packet arguments, payload ordering, opcode behavior, Chinese compatibility and SQL/Lua surfaces; paired builds passed.
GS skill-mana consumption caller canonicalization I: added documented `ConsumeManaForSkill(double)` and migrated 20 callers; preserved MP values, skill order, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS player-attack packet caller canonicalization II: migrated 20 additional callers to `SendPlayerAttackData`; preserved all eight arguments, payload/opcode behavior, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS player-attack packet caller canonicalization III: migrated the final 20 direct callers to `SendPlayerAttackData`; preserved all eight arguments, payload/opcode behavior, Chinese implementation/wrapper and packet/SQL/Lua surfaces; paired builds passed.
GS equipment-set item selection caller canonicalization I: added documented `GetSetItemIdForProfile` and migrated 20 callers; preserved all five selection inputs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS combat-state safety caller canonicalization I: added documented `IsPoisonBlockedInSafeZone`/`UpdateStealthState` bridges and migrated 40 callers; preserved safety rules, state values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS party packet caller canonicalization I: migrated 20 callers to `SendPartyData`; preserved all five party packet arguments, ordering, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement-speed state caller canonicalization I: added documented `UpdateMovementSpeed` and migrated 20 callers; preserved movement-speed calculation, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement-speed and party-state caller canonicalization II: migrated 20 additional callers (15 speed, 5 party); preserved state values, packet arguments, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS party and skill-mana caller canonicalization II: migrated 20 residual callers (8 party, 12 skill-MP); preserved party arguments, MP values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS spirit-orb packet caller canonicalization I: added documented `SendSpiritOrbPacket` and migrated 20 callers; preserved orb IDs, experience values, packet ordering, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS mentor-prompt caller canonicalization I: added documented `SendMentorPrompt(int,string)` and migrated 20 callers; preserved prompt IDs, names, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS mentor-system state caller canonicalization I: added documented `UpdateDiscipleMentorState`/`UpdateMasterMentorState` bridges and migrated 20 callers; preserved indexes, ordering, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS gathered-item and mentor-prompt caller canonicalization I: migrated 20 callers to `HandleGatheredItem`/`SendMentorPrompt`; preserved item byte arrays, IDs, attributes, mentor values and packet/SQL/Lua surfaces; paired builds passed.
GS character movement-state caller canonicalization I: migrated 20 callers to `UpdateCharacterMovementState`; preserved state IDs, byte arrays, pet overload separation and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization V: migrated 20 additional callers to `MoveCharacter`; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization VI: migrated 20 additional callers to `MoveCharacter`; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization VII: migrated 20 additional callers to `MoveCharacter`; preserved coordinate expressions, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization VIII: migrated 20 additional callers across bot/map/wedding/packet paths; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization IX: migrated 20 additional callers across teleport/map-return paths to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization X: migrated 20 additional callers across dungeon/map-transition paths to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization XI: migrated 20 additional chained map-transition callers to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization XII: migrated 20 additional dungeon waypoint callers to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization XIII: migrated 20 additional map/residence/player-transfer callers to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization XIV: migrated 20 additional death-recovery/faction-transfer callers to MoveCharacter; preserved coordinates, map IDs, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS movement caller canonicalization XV: migrated 22 callers across death recovery, faction war, command movement and map configuration; preserved coordinates, map IDs, command payloads, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
LoginServer English API documentation canonicalization I: documented 20 English attack/auth/session/announcement methods; preserved Chinese wrappers, logic and packet/SQL/Lua surfaces; paired builds passed.
GS movement-state and skill-resource caller canonicalization I: migrated 20 callers (18 `行走状态`, 2 `魔法使用`) to English bridges; preserved state IDs, MP expressions, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS equipment-set selection caller canonicalization II: migrated 20 additional `取套装物品ID2` callers to GetSetItemIdForProfile; preserved argument order, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS equipment-reward and skill-resource caller canonicalization I: migrated 20 callers to `GetSetItemIdForProfile`/`SendSpiritOrbPacket`/`ConsumeManaForSkill`; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS skill-resource and training-state caller canonicalization I: migrated 20 callers to `ConsumeManaForSkill`/`GrantEventReward`/training predicates; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS auto-play item and map caller canonicalization I: migrated 30 callers to `ApplyCharacterPotionEffect`/`ReadAutoPlayMap`; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS support-state caller canonicalization I: migrated 21 callers to English refresh/mentor/guild/auto-attack/PvP/hand-off APIs; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS auto-play, reward and support caller canonicalization II: migrated 21 callers to English speed/reward/movement/PvP/refresh APIs; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS pet-state, attack-speed and siege-time caller canonicalization I: added `ApplyPetStatusEffect`/`UpdateAttackSpeed`/`SendSiegeRemainingTime` and migrated 20 callers; preserved values, Chinese compatibility and packet/SQL/Lua surfaces; paired builds passed.
GS auto-play and combat bridge expansion I: added `UseAutoPlayMedicine`, `EquipAutoPlayEquipment`, `RunAutoPlayMedicine`, player/monster combat bridges and `IsPlayerInRange`; preserved packet, protocol, SQL/schema and Lua surfaces; paired builds passed.
GS auto-play medicine caller canonicalization I: migrated 20 direct callers to `UseAutoPlayMedicine`/`RunAutoPlayMedicine`; preserved item/status values and all packet, protocol, SQL/schema and Lua surfaces; paired builds passed.
GS item-attribute caller canonicalization I: migrated 20 13-parameter item-attribute callers to `AddItemWithAttributes`; kept the 14-parameter overload and all packet/protocol/SQL/schema/Lua surfaces unchanged; paired builds passed.
GS auto-equip and emote caller canonicalization I: added the four-parameter `EquipAutoPlayEquipment` bridge and migrated 26 callers; preserved Chinese compatibility and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS range and mana prompt caller canonicalization I: added `ShowInsufficientManaPrompt` and migrated 21 callers for range/mana workflows; preserved wrappers and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS item equipment and Four Gods prompt canonicalization I: added `IsItemJobCompatible`, `IsEquipmentPositionValid` and `SendFourGodsChangePrompt`, migrating 20 callers; preserved compatibility and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS combat support packet canonicalization I: added `SendDoctorGroupSupportData`, `SendPoisonPacket` and `CompleteAttackCalculation`, migrating 27 callers; preserved packet/protocol/SQL/schema/Lua surfaces and Chinese compatibility; paired builds passed.
GS equipment-set and newbie-safe-zone canonicalization I: added `SendEquipmentSetPacket`, `SendEquipmentSetPacketVariant` and `IsInNewbieSafeZone`, migrating 28 callers; preserved Chinese compatibility and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS equipment-effects and siege-buff caller canonicalization I: added `UpdateEquipmentEffectsForPlayer` and migrated 21 callers through equipment/siege English APIs; preserved Chinese compatibility and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS wedding session-state caller canonicalization I: added `ClearWalkingState` and migrated 25 wedding/session callers; preserved Chinese compatibility, timer signatures and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
LoginServer attack-thread compatibility comment audit I: added required `wrapper tương thích` comments for 18 Chinese attack-thread properties; preserved fields, delegates, socket/session and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
LoginServer hand-off state wrapper comment audit I: added required `wrapper tương thích` comments for `绑定账号`, `离线挂机` and `换线中`; preserved aliases, fields, hand-off/socket behavior and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS/LS auth-session dispatch mapping audit I: recorded opcode-to-handler mapping for login/character/hand-off cases and verified LS session aliases; preserved legacy wrappers and packet/protocol/SQL/schema/Lua surfaces.
GS NPC range and world calendar caller canonicalization I: migrated 12 NPC range and 8 calendar callers to `IsPlayerWithinRange`/`GetDayOfWeekValue`; preserved Chinese compatibility and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS packet item/shop handler canonicalization I: English canonical handlers added for Jianghu assistant, drop/pickup items, and shop overloads; Chinese compatibility wrappers retained; packet/opcode/SQL/schema/Lua surfaces unchanged. Build pending.
GS automatic medicine caller canonicalization I: canonicalized 37 automatic medicine callers to `UseAutomaticMedicine`; retained `自动吃药` compatibility wrapper and preserved packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS combat attack overload canonicalization I: migrated player packet/skill attack implementations and internal monster/skill callers to English bridges; retained Chinese overload wrappers and preserved packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS monster attack implementation canonicalization I: canonicalized monster physical/skill attack implementations and preserved Chinese wrappers plus combat/protocol/SQL/schema/Lua behavior; paired builds passed.
GS warehouse state property caller canonicalization I: migrated 22 warehouse state reads/writes to `IsWarehouseOpen`; preserved Chinese backing field and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS large text notification caller canonicalization I: migrated 20 `显示大字` callers to `DisplayLargeText`; retained Chinese compatibility wrapper and preserved client/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS party member property caller canonicalization I: migrated 20 `组队列表` callers to `PartyMembers`; retained Chinese compatibility field and preserved party/protocol/SQL/schema/Lua behavior; paired builds passed.
GS automatic medicine state property canonicalization I: migrated 10 `自动吃药开关` state callers to `AutoMedicineEnabled`; retained Chinese compatibility field and preserved toggle/protocol/SQL/schema/Lua behavior; paired builds passed.
GS personal shop state property canonicalization I: migrated 20 `个人商店是否开启` callers to `IsPersonalShopEnabled`; retained Chinese compatibility property and preserved shop/protocol/SQL/schema/Lua behavior; paired builds passed.
GS personal shop usage and inventory aliases I: added `IsPersonalShopInUse`, `ShopNameBytes`, `ShopItems` and migrated confirmed usage callers; retained Chinese wrappers and preserved shop/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS personal shop inventory caller canonicalization I: migrated 20 `商店物品列表` callers to `ShopItems`; retained Chinese compatibility property and preserved item/packet/protocol/SQL/schema/Lua behavior; paired builds passed.
GS personal shop name and inventory state canonicalization II: migrated 23 `商店名` callers to `ShopNameBytes`; retained Chinese compatibility property and preserved byte serialization, packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS personal shop inventory caller cleanup II: migrated 8 remaining `ShopItems`/shop-usage callers and updated documentation; retained Chinese wrappers and preserved packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
GS personal shop type and entering-player aliases I: migrated 11 `商店类型` callers to `ShopType`; retained Chinese compatibility fields and preserved shop lifecycle/protocol/SQL/schema/Lua behavior; paired builds passed.
GS personal shop entering-player caller canonicalization I: migrated 21 `进入人` callers to `EnteringPlayer`; retained Chinese compatibility field and preserved shop lifecycle/packet/protocol/SQL/schema/Lua behavior; paired builds passed.
GS entered shop ID caller canonicalization I: migrated 20 `进店中ID` callers to `EnteredShopId`; retained Chinese compatibility field and preserved lifecycle/packet/protocol/SQL/schema/Lua behavior; paired builds passed.
GS entered shop ID caller cleanup II: migrated 13 remaining `LeaveStore(进店中ID)` callers to `LeaveStore(EnteredShopId)`; retained compatibility field and preserved lifecycle/protocol/SQL/schema/Lua behavior; paired builds passed.
GS entered-shop and inside-shop state cleanup III: migrated 8 remaining `进店中ID` callers to `EnteredShopId` and added `IsInsidePersonalShop`; retained compatibility fields and preserved lifecycle/protocol/SQL/schema/Lua behavior; paired builds passed.
GS inside personal shop state caller canonicalization I: migrated 20 `DangVaoCuaHang` callers to `IsInsidePersonalShop`; retained compatibility field and preserved shop/protocol/SQL/schema/Lua behavior; paired builds passed.
GS trade partner alias canonicalization I: added `TradePartner` and migrated confirmed `交易人` callers; retained Chinese compatibility property and preserved trade/protocol/SQL/schema/Lua behavior; paired builds passed.

GS DisplayLargeText caller continuation: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích`, preserved message IDs and packet/protocol/SQL/schema/Lua surfaces, and audited build scope.

GS DisplayLargeText caller continuation II: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích`, preserved message IDs and packet/protocol/SQL/schema/Lua surfaces, and audited recursion, overloads and collisions.

GS DisplayLargeText caller continuation III: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

GS DisplayLargeText caller continuation IV: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

GS DisplayLargeText caller continuation V: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

GS DisplayLargeText caller continuation VI: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

GS DisplayLargeText caller continuation VII: migrated 20 additional `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

GS DisplayLargeText caller cleanup: migrated the final 9 runtime `显示大字` call-sites to `DisplayLargeText`; retained the Chinese method as a `wrapper tương thích` and preserved message IDs and packet/protocol/SQL/schema/Lua surfaces.

LoginServer wrapper comment normalization: added adjacent Vietnamese business/compatibility comments for 11 Chinese legacy delegate/property wrappers; no runtime, packet, protocol, SQL/schema or Lua behavior changed.

GS MissionClass local identifier migration: migrated the first 20 Chinese local identifier usages in pet-mission handlers to `missionId`, `operationId` and `missionStageId`; preserved mission value flow and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration II: migrated 20 additional Chinese local identifier usages in pet-promotion handlers to English identifiers; preserved mission value flow and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration III: migrated 20+ additional Chinese local aliases in mission packet and character-promotion handlers; preserved packet offsets, mission values and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration IV: migrated 20 Chinese local alias usages in `HandlePromotionTwoEvil`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration V: migrated 20 Chinese local alias usages in `HandlePromotionThreeGood`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration VI: migrated 20 Chinese local alias usages in `HandlePromotionThreeEvil`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration VII: migrated 20 Chinese local alias usages in `HandlePromotionFourGood`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration VIII: migrated 20 Chinese local alias usages in `HandlePromotionFourEvil`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration IX: migrated 20 Chinese local alias usages in `HandlePromotionFive`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration X: migrated 20 Chinese local alias usages in `HandlePromotionSix`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XI: migrated 20 Chinese local alias usages in `HandlePromotionSeven`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XII: migrated 20 Chinese local alias usages in `HandlePromotionEight`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XIII: migrated 20 Chinese local alias usages in `HandlePromotionNine`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XIV: migrated 20 Chinese local alias usages in `HandlePromotionTen`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XV: migrated 20 Chinese local alias usages in `HandlePromotionEleven`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass quest-state local identifier migration: migrated 20 Chinese local identifier usages across `SetMissionStage` and `HandleConcentrationOrbSecret`; preserved quest IDs/stages and packet/protocol/SQL/schema/Lua surfaces.

GS MissionClass local identifier migration XV: migrated 20 Chinese local alias usages in `HandlePromotionTwelve`; preserved mission values, packet offsets and packet/protocol/SQL/schema/Lua surfaces.

GS combat and status local identifier migration: migrated 20+ Chinese local identifiers across attack confirmation, kung-fu lookup and status-effect packet serialization; preserved packet offsets, protocol/SQL/schema/Lua surfaces.

GS status overload local identifier migration: migrated 20+ Chinese local identifiers across regular and Goddess status-effect overloads; preserved packet offsets, status values and packet/protocol/SQL/schema/Lua surfaces.

GS utility local identifier migration: migrated 20+ Chinese local identifiers across drop lookup, event filtering and CD-key region helpers; preserved values and packet/protocol/SQL/schema/Lua surfaces.
LoginServer configuration wrapper alignment: redirected 20 Chinese properties to existing English canonical properties; preserved backing fields, config keys, protocol, packet and Lua surfaces.
LoginServer playerS state wrapper alignment: redirected 20 Chinese session, hand-off, identity and worker properties to English canonical properties; preserved backing fields and network state contracts.
Connection-state continuation: corrected 5 remaining SevConnClass/SockClient properties to English canonical access; preserved all packet/protocol payload behavior.
Batch BX: aligned 20 LoginServer configuration, line, shout, online and connection properties to English canonical access; preserved Chinese wrappers and all config/network contracts.
Batch BY: normalized English parameters in 20 GS database compatibility wrappers; preserved Chinese API names, SQL/schema, argument order and network/Lua contracts.
Batch BZ: normalized English parameters in 21 GS Players quest, skill-book, activity and crafting compatibility wrappers; preserved method names, packet values/order and Lua/API surfaces.
Batch CA: normalized English parameters in 20 GS Players party, mentor, pet, guild and packet compatibility wrappers; preserved method names, packet payload/opcodes and Lua/API surfaces.
Batch CB: normalized English parameters in 20 GS Players combat, quest, item, pet and crafting wrappers; preserved method names, packet payload/opcodes and Lua/API surfaces.
Batch CC: normalized English parameters in 20 GS PlayersBes inventory, Qi Gong, equipment, PVP, resource and notification wrappers; preserved method names, packet payload/opcodes and Lua/API surfaces.
Batch CD: normalized English parameters in 27 GS Players client notification, guild-war, countdown, enhancement-news and emote APIs; preserved method names, packet payload/opcodes and Lua/API surfaces.
Batch CE: normalized English parameters in 20 GS gameplay, combat, pet, warehouse and item APIs; preserved Chinese compatibility paths, packet payload/opcodes, SQL/schema and Lua/API surfaces.
Batch CF: normalized English parameter names across 20 GS skill, quest, combat, pet, warehouse and item APIs; preserved Chinese entry points, packet payload/opcodes, SQL/schema and Lua/API surfaces.
Batch CG: documented 20 LoginServer Chinese session, hand-off, authentication and timeout compatibility wrappers; preserved English canonical access, backing state, packet/protocol, SQL/schema and Lua/API surfaces.
Batch CH: normalized English parameter names across 20 LoginServer authentication, session, hand-off, kick, server lookup and message-routing methods; preserved Chinese wrappers, SQL/protocol strings, packet payloads/opcodes and Lua/API surfaces.
Batch CI: normalized packet parameter names across 5 LoginServer auth/list handlers and 15 GS session, party, guild, pet and crafting handlers; preserved Chinese entry points and all packet/protocol/data surfaces.
Batch CJ: normalized packet parameter names across 20 GS guild, party, trade, crafting, emote, PvP and broadcast handlers; preserved Chinese entry points and all packet/protocol/data surfaces.
Batch CK: normalized packet parameter names across 20 GS expedition and mercenary-hall Chinese compatibility wrappers; preserved English canonical targets and all packet/protocol/data surfaces.
Batch CL: normalized English quest parameter names across 20 GS promotion and pet-promotion compatibility wrappers; preserved Chinese method names, canonical targets, argument order and packet/protocol/data surfaces.
Batch CM: normalized English parameter names across 20 GS NpcClass combat, broadcast, range-check and drop compatibility wrappers; preserved Chinese wrapper names, canonical targets and packet/protocol/data surfaces.
Batch CN: normalized timer parameter names and comments across 20 GS faction-war, PvP, status and wedding compatibility callbacks; preserved Chinese callback names, English targets, delegate order and timer behavior.
Batch CP: normalized timer parameter names and comments across 20 GS Boss, lucky-player, immortal-demon and wedding compatibility callbacks; preserved Chinese callback names, English targets, delegate order and timer behavior.
Batch CQ: normalized English parameter names across 20 GS Connect broadcast, server-login, hand-off and packet-receive APIs/wrappers; preserved Chinese wrappers, message literals, protocol commands and packet/data surfaces.
Batch CR: normalized packet parameter names across 20 LoginServer TCP/WS receive-dispatch, player-handler and native callback bridge methods; preserved override/callback contracts, packet bytes/lengths and protocol/data surfaces.
Batch CT: normalized English attack-context parameters across 10 LoginServer attack handlers and 10 GS NPC/drop compatibility wrappers; preserved Chinese entry points, English targets, packet/protocol values and data surfaces.
Batch CU: normalized English parameter names across 20 GS PlayersBes inventory, skill lookup, item validation, prompt, currency and honor wrappers; preserved Chinese method names, canonical targets, ref semantics and packet/protocol/data surfaces.
Batch CV: added Vietnamese business comments immediately above 20 GS English canonical mission and promotion methods; preserved signatures, wrappers and packet/protocol/data surfaces.
Batch CS: normalized English parameter names across 20 GS PlayersBes combat-bonus, inventory, equipment, resource-restore and rose-ranking wrappers; preserved Chinese wrapper names, canonical targets, argument order and packet/protocol/data surfaces.
Batch CW: normalized packet/item/crafting/revival/enhancement/party parameters across 21 GS Players compatibility entrypoints and added Vietnamese business comments; preserved Chinese wrappers, English targets, packet payload/opcodes/lengths and SQL/schema/Lua surfaces; paired builds passed.
Batch CX: introduced English canonical `LionRoarEntry` and migrated two LoginServer shout properties/callers to `LineId` and `Style`; retained Chinese type/property wrappers and preserved command strings, field order, payload values and data surfaces; paired builds passed.
Batch CY: introduced English canonical message/timer properties and migrated internal `Form1`/`Player` callers to `MessageType`, `MessageText` and `ExpirationTime`; retained legacy aliases and preserved timer, protocol, SQL/schema and Lua surfaces; paired builds passed.
Batch CZ: normalized English parameter names and comments across 21 LoginServer Sdk network send/receive/fetch delegates and P/Invoke declarations; preserved native names, ABI/order, buffers, packet/protocol, SQL/schema and Lua surfaces; paired builds passed.
Batch DA: normalized managed parameter names and comments across 20 LoginServer Sdk native create/destroy/listener declarations; preserved DllImport names, ABI, handle lifecycle and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DB: normalized managed parameter names and comments across 20 LoginServer Sdk connection-state, address, period, policy and pending-data declarations; preserved native entrypoints, ABI/order, ref semantics, handles and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DC: normalized managed parameter names and comments across 20 LoginServer Sdk client start/stop, state, address, pending-buffer and small-file declarations; preserved native entrypoints, ABI/order, buffers, packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DD: normalized managed parameter names and comments across 20 LoginServer Sdk agent disconnect, policy, extra-data, state, period, address and pending-data declarations; preserved native entrypoints, ABI/order, ref semantics, handles and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DE: normalized managed parameter names and comments across 20 LoginServer Sdk TCP/UDP transport declarations; preserved native names, ABI/order, datagram/buffer semantics, keep-alive/detect settings and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DF: normalized managed parameter names and comments across 20 LoginServer Sdk UDP client, agent lifecycle and listener destruction declarations; preserved native names, ABI/order, handles, ports, datagram/detect settings and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DG: normalized managed parameter names and comments across 20 LoginServer Sdk TCP server pool, worker, silence, keep-alive and transport declarations; preserved native names, ABI/order, pool/worker values, socket behavior and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DH: normalized managed parameter names and comments across 20 LoginServer Sdk agent resource, TCP pull and pack-server declarations; preserved native names, ABI/order, buffer pointers/lengths, pool values and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DI: normalized managed parameter names and comments across 20 LoginServer Sdk TCP agent socket/keep-alive and TCP packet-framing declarations; preserved native names, ABI/order, packet max sizes/header flags, socket behavior and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DJ: normalized managed parameter names and comments across 20 LoginServer Sdk server/client/agent callback registration declarations; preserved native names, delegate types/order, callback routing and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DK: normalized managed parameter names and comments across 20 LoginServer Sdk listener, agent callback and server lifecycle declarations; preserved native names, ABI/handle semantics, callback routing, lifecycle order and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DL: normalized managed parameter names and comments across 20 LoginServer Sdk callback, lifecycle and Windows socket/system helper declarations; preserved native names, ABI/order, callback routing, socket options and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DM: refined Vietnamese business comments above 20 GS NpcClass NPC combat, range, lifecycle and broadcast compatibility wrappers; preserved Chinese names, English targets, arguments and packet/protocol/SQL/schema/Lua surfaces; paired builds passed.
Batch DN: removed 29 redundant generic workflow comments in GS NpcClass and World; preserved implementation, names, wrapper direction, packet/protocol, SQL/schema and Lua/API surfaces; paired builds required.
Batch DO: documented 21 GS ConfigClass/EventTopClass English/Chinese compatibility properties; preserved property names, backing fields, data shape and packet/protocol/SQL/schema/Lua surfaces.
Batch DP: added 15 non-conflicting English canonical GS World configuration aliases and preserved 5 pre-existing aliases; retained Chinese fields and values, protocol, SQL/schema and Lua/API behavior.
Batch DQ: added 21 non-conflicting English GS World event/gameplay/channel configuration aliases and preserved one existing alias; retained Chinese fields and protocol, SQL/schema and Lua/API surfaces.
Batch DR: added 20 English GS World runtime-data aliases while retaining Chinese fields and collection types; preserved protocol, SQL/schema and Lua/API surfaces.
Batch DS: added 20 English GS World promotion/event/speed/command aliases; retained Chinese fields and preserved protocol, SQL/schema and Lua/API surfaces.
Batch DT: added 21 English GS World rebirth/gameplay configuration aliases; retained legacy fields and preserved configuration keys, protocol, SQL/schema and Lua/API surfaces.
Batch DU: documented 20 existing GS World English canonical aliases for expedition, bot/offline and BOSS configuration; no implementation or compatibility surface changed.
Batch DV: documented 20 existing GS World English canonical aliases for gameplay restrictions, anti-cheat, event state and administration; no implementation or compatibility surface changed.
Batch DW: documented 20 existing GS World English canonical aliases for progression, quests, events and experience thresholds; no implementation or compatibility surface changed.
Batch DX: documented 22 existing GS World English canonical aliases for experience, timed-PK and offline-hunt configuration; no implementation or compatibility surface changed.
Batch DY: audited GS/LS connection/authentication/character/hand-off parameter residue; no safe 20+ method batch was changed, and no protocol/data type was renamed. GS and LoginServer Debug|x86 builds passed.
Batch DZ: normalized 24 GS World business comments around English canonical methods and Chinese compatibility wrappers; no implementation, packet/protocol, SQL/schema or Lua/API surface changed. Comment, wrapper-direction and paired-build audits passed.
Batch EA: normalized Vietnamese business comments for 20+ GS faction-war canonical methods/wrappers; preserved implementation, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/API surfaces. Full audit and paired Debug|x86 builds passed.
Batch EB: documented 20 LoginServer TCP lifecycle/send/serialization/file/disconnect methods; preserved native ABI, overloads, socket framing, packet/protocol, SQL/schema and Lua/API surfaces. Paired Debug|x86 builds passed.
Batch EC: documented 20 LoginServer TCP query/serialization/listener/native callback methods; preserved callback signatures, ABI, socket framing, packet/protocol, SQL/schema and Lua/API surfaces. Paired Debug|x86 builds passed.
Batch ED: documented 20 GS mission/promotion handlers and legacy wrappers; preserved quest parameters/state, packet layout, Chinese entry points, SQL/schema and Lua/API surfaces. Paired Debug|x86 builds passed.
Batch EF: documented 22 GS gameplay model constructors; preserved constructor signatures, initialization logic, packet/data, SQL/schema and Lua/API surfaces. Signature audit and paired Debug|x86 builds passed.
Batch EG: renamed 3 GS OpenClass mixed methods to English canonical names, migrated 4 callers, and retained Chinese `wrapper tương thích`; preserved random/item behavior and packet/data surfaces. Paired Debug|x86 builds passed.
Mapping foundation: added `CODEBASE_MAP.md` and linked it from refactor rules; documented GS/LS ownership, protocol boundaries, canonical members, protected surfaces and expanded audit requirements for small/legacy-risk batches. No runtime code changed.
Continuous objective audit: synchronized `SERVER_REFACTOR_HANDOFF_VI.md` with the current 20+ batch target and documented the complete hard-gate chain: living map, Vietnamese comments, one-way Chinese wrappers, protected protocol/data surfaces, paired builds, four-document evidence, GitHub checkpoint verification and automatic continuation. No runtime code changed.
Mapping batch EH: recorded 20 LoginServer `World` canonical English members and Chinese compatibility surfaces for registry/routing/broadcast/restriction workflows in `CODEBASE_MAP.md`; preserved configuration keys, protocol strings and all runtime symbols. No runtime code changed.
Mapping batch EI: audited 20+ LoginServer `playerS` Chinese hand-off/session/attack-thread properties and confirmed English canonical usage with no remaining direct Chinese callers; preserved protocol/config/native surfaces. No runtime code changed.
Batch FI: added Vietnamese business comments above 20 LoginServer `SevConnClass`/`SockClient` canonical connection and session members; preserved Chinese wrappers, native ABI, framing, packet/protocol, SQL/schema and config surfaces.
Batch FJ: added 20+ GS `Players` English canonical bridges for login, hand-off, character lifecycle, position, timed-item and automatic-combat flows; redirected Chinese wrappers one-way to English and preserved all packet/protocol/SQL/schema/Lua/reflection surfaces. Paired builds passed.
Batch FK: renamed 20 GS `Players` parameter identifiers to English across couple, companion-item, robot movement, spring-reward, martial-honor and system-message workflows; preserved signatures and all wire/database/script surfaces. Paired builds passed.
Batch GK: renamed 20 GS hand-off local identifiers to English in `CompleteConnectionLogin` and `HandleServerSwitchAccountLogin`, aligned with LoginServer state properties; preserved signatures, protocol, SQL and packet surfaces. Paired builds passed.
Batch GL: renamed 20+ GS `Players` event/reward/job/shop/pet/crafting/CDK parameter identifiers to English and fixed internal residue; preserved signatures, SQL/schema, packet/protocol/Lua/reflection surfaces. Paired GS/LoginServer builds passed.
Batch GM: renamed 20+ GS `PlayersBes` parameters across couple, currency, merit, team broadcast, voice and security-code workflows; preserved overloads and all protected packet/database/script surfaces. Paired builds passed.
Batch GN: renamed 25+ GS `PlayersBes` parameters across guild/party prompts, countdown, mail and item-description workflows; preserved method contracts and all protected packet/database/script surfaces. Paired builds passed.
Batch GO: renamed 22+ GS `World` parameters across enhancement probability, abnormal-status and broadcast workflows; preserved Chinese wrappers and protected packet/database/script surfaces, with isolated staged aliases in `强化概率`. Paired builds passed.
Batch GP: renamed 21+ GS party/item-attribute parameters across `World.cs` and `PlayersBes.cs`; preserved public contracts and protected packet/database/script surfaces, with isolated long-method aliases documented for follow-up. Paired builds passed.
Batch GQ: removed 20+ Chinese alias occurrences from GS star-set and four-deity calculations; preserved public contracts and protected packet/database/script surfaces. Paired builds passed.
Batch GR: added 21 English canonical parameter names in GS item, consumable, ranking and character-data workflows; preserved public contracts and all protected packet/database/script/native surfaces. Paired builds passed.
Batch GS: normalized 30+ parameters across GS lifecycle/inventory and helper classes; preserved public contracts and all protected packet/database/script/native surfaces. Paired builds passed.
Batch GT: normalized 30+ parameters across GS inventory/summon, `LoaiVatPham` and `NpcClass` helpers; preserved public contracts and all protected packet/database/script/native surfaces. Paired builds passed.
Batch GU: renamed 8 private GS NPC/item implementations to English and updated internal callers; preserved public wrappers and all protected packet/database/script/reflection/native surfaces. Paired builds passed.
Batch GV: added two English canonical coordinate helpers and redirected GS callers; retained Chinese one-way compatibility wrappers and protected all map/protocol/data surfaces. Paired builds passed.
Protocol mapping checkpoint: recorded exact `用户登陆`/`用户换线登陆` field order and GS dispatch mapping; confirmed English LoginServer session/query canonical methods and preserved all protected command/state surfaces. No runtime code changed.
Hand-off sender branch audit: mapped LoginServer `SockClient.cs` normal/fallback `用户换线登陆` senders to GS fixed indexes and preserved fallback literals; no runtime code changed.
# 2026-08-31 - Contract audit checkpoint

- Scope: GS/LoginServer DB API parity review.
- Result: no protocol, SQL, schema, packet, Lua, or reflection surface changed.
- Decision: retain existing English canonical and Chinese compatibility wrappers; do not manufacture LoginServer counterparts for GS-only persistence methods.

# 2026-08-31 - LoginServer session audit

- Audited `World.cs` session and hand-off compatibility surface.
- No code or protocol payload changed; retained legacy entry points and verified one-way wrapper intent.

# 2026-08-31 - Next batch scope

- Reserved scope: GS `World.cs` configuration/ranking/event loader pairs, 20+ methods.
- No code changed in scope discovery; protected SQL identifiers and event dispatch surfaces remain unchanged.

# 2026-08-31 - World configuration batch

- Changed: 12 GS implementation names to English `Core` methods and added 12 explicitly marked compatibility wrappers.
- Preserved: SQL/schema/table names, protocol strings, packet surfaces, Lua exports, and runtime behavior.
- Verification: paired GS/LS Debug|x86 builds passed; delegation and collision search completed.

# 2026-08-31 - GS Set configuration batch

- Changed: 12 GS configuration implementations from mixed/Chinese `Set...` names to English `Core` names.
- Added: 12 explicitly marked Chinese/mixed compatibility wrappers.
- Preserved: SQL/schema, table/column identifiers, packet/protocol data, and event behavior.
- Verification: GS/LS Debug|x86 builds passed and 24-method delegation audit passed.

# 2026-08-31 - PlayersBes helper batch

- Changed: inventory aliases and four character helper implementations to English canonical/core paths.
- Added/preserved: Chinese compatibility wrappers with Vietnamese wrapper comments.
- Verification: 20-method/identifier audit, recursion/caller checks, and paired GS/LS Debug|x86 builds passed.

# 2026-08-31 - PlayersBes equipment extension

- Changed: six equipment helper implementations to English core paths.
- Added: six Chinese compatibility wrappers with Vietnamese business comments.
- Preserved: item calculations, packet behavior, SQL/schema and protected runtime names.
- Verification: paired Debug|x86 builds passed; core/wrapper delegation audit passed.
- 2026-08-31: changed six package/inventory aliases to direct English canonical calls; protected combat and packet names unchanged.
2026-08-31: `Players.cs` auto-play/movement: đổi 20 implementation sang English core, giữ wrapper tương thích; packet/SQL/schema không đổi.
- 2026-08-31: changed ten Players movement/mentor/helper implementations to English core and added ten compatibility wrappers; protected surfaces unchanged.
- 2026-08-31: changed seven Players auto-play/movement implementations to English core and added seven compatibility wrappers; protocol, SQL, and schema preserved.
- 2026-08-31: routed ten English Players facades directly to English cores; protocol/SQL/schema unchanged.
- 2026-08-31: `组队Class` party helpers converted to English core with seven compatibility wrappers; party state and protected protocol surfaces unchanged.
- 2026-08-31: ground-item follow-up routed 13 legacy properties through English canonical accessors with explicit compatibility-wrapper comments; coordinates, bytes, packet and protected contracts unchanged. Builds passed.
- 2026-08-31: added explicit compatibility-wrapper comments for six personal-mail properties; mail DB/packet contracts unchanged. Paired builds passed.
- 2026-08-31: migrated 24 GS personal-mail caller references to English canonical properties; DB columns and packet layout unchanged. Paired builds passed.
- 2026-08-31: ground-item add packet caller now uses English canonical bytes/coordinates; opcode 29184 and packet layout unchanged. Paired builds passed.
- 2026-08-31: added Vietnamese business comments to 14 English guild/event members and explicit compatibility-wrapper comments to 14 legacy properties. Protected surfaces unchanged.
- 2026-08-31: reward/ranking/crafting batch corrected typo identifiers with one-way compatibility aliases and migrated callers; DB, packet and LS contracts unchanged. Paired builds passed.
- 2026-08-31: renamed two typoed crafting/alchemy ingredient types to English canonical names, retained compatibility aliases and migrated callers; JSON/DB/packet contracts unchanged. Paired builds passed.
- 2026-08-31: canonicalized five typoed reward/recipe types and migrated GS declarations/loaders; legacy aliases preserved and DB/JSON/packet contracts unchanged. Paired builds passed.
- 2026-08-31: removed remaining internal reward/recipe typo references and retained only compatibility aliases; protected DB/JSON/packet/LS contracts unchanged. Paired builds passed.
- 2026-08-31: migrated mapped GS routing/mail callers to English canonical properties; preserved wrappers, command strings, packet layout and DB fields. Paired builds passed.
- 2026-08-31: added 21 English canonical properties for GS server routing, personal mail and ground-item models; existing data fields and protected LS/GS contracts unchanged. Paired builds passed.
- 2026-08-31: `HcItimesClass` composition-item batch canonicalized 18 properties with one-way compatibility wrappers; backing fields, bytes, SQL/schema, protocol and Lua unchanged. Paired builds passed.
- 2026-08-31: `LoaiVatPham` item-state batch added seven English canonical properties with marked compatibility accessors; protected byte, SQL, protocol and Lua surfaces unchanged. Paired builds passed.

2026-08-31: audited 22 LoginServer session/protocol Chinese entry points; all are one-way compatibility delegates over English implementations. Packet/reflection protected names unchanged; paired GS/LS Debug|x86 passed.

2026-08-31: renamed 20+ GS local item/recipe identifiers to English in `Players.cs` and `SendItem.cs`; public wrappers, packet/SQL/protocol protected surfaces unchanged. Paired GS/LS Debug|x86 passed.

2026-08-31: renamed 20+ local Chinese identifier occurrences in GS inventory/item/recipe flows across `Players.cs` and `PlayersBes.cs`; public, packet, SQL and wrapper surfaces unchanged. Paired builds passed.

2026-08-31: canonicalized local identifiers in GS `SuDungVatPham`; packet write order and inventory state unchanged. Paired GS/LS Debug|x86 passed.

2026-08-31: canonicalized GS GM local item/gold/martial-merit identifiers; UI inputs, business calls and protected SQL/protocol surfaces unchanged. Paired builds passed.

2026-08-31: migrated traced GS `DropClass` callers to English canonical properties; SQL column literals, packet behavior and compatibility wrappers unchanged. Paired builds passed.

2026-08-31: added three English canonical `OpenClass` properties with one-way Chinese compatibility wrappers; backing fields and protected DB/protocol values unchanged. Paired builds passed.

2026-08-31: migrated traced OpenClass callers to English canonical properties; SQL literals, packet behavior and compatibility wrappers unchanged. Paired builds passed.

2026-08-31: converted seven `DropClass` Chinese properties to one-way compatibility wrappers over existing English properties; drop state and protected contracts unchanged. Paired builds passed.

2026-08-31: canonicalized `LoaiVoCong` skill level/ID-byte properties and migrated two callers; byte serialization, wrappers and protected surfaces unchanged. Paired builds passed.

2026-08-31: migrated 20+ GS qigong state caller occurrences to English canonical properties; packet serialization and compatibility wrappers unchanged. Paired builds passed.

2026-08-31: migrated 13 GS event score callers to English canonical properties; ranking values and packet/SQL protected surfaces unchanged. Paired builds passed.

2026-08-31: migrated safe `CounterSkillRecipe` callers to English canonical properties; packet writers and unrelated legacy type unchanged. Paired builds passed.
2026-08-31: documented 20 qigong/attack Chinese compatibility wrappers with Vietnamese business comments; delegation and protected contracts unchanged.
2026-08-31: added four English item-attribute aliases after type audit; no reader migration committed, packet/SQL/Lua contracts unchanged, paired builds passed.
2026-08-31: migrated 20+ `HcItimesClass` attribute calculation accesses to English canonical properties; output/serialization and protected contracts unchanged, paired builds passed.
2026-08-31: normalized `Itimesx` parser locals/state to English canonical names; substring offsets, wrappers and encoded item output unchanged, paired builds passed.
2026-08-31: added 20 English abnormal-status accessors over legacy fields; one-way state mapping and protected contracts unchanged, paired builds passed.
2026-08-31: migrated 20+ guild-war applicant collection callers to English `ApplicantCharacters`; wrappers, logs, SQL and packet contracts unchanged, paired builds passed.
2026-08-31: migrated additional guild-war identity/score callers to English canonical properties; SQL/log literals and packet behavior unchanged, paired builds passed.
2026-08-31: migrated remaining guild-war result-processing reads to English canonical members; wrappers and SQL/log/packet contracts unchanged, paired builds passed.
2026-08-31: completed remaining guild-war applicant collection caller migration to `ApplicantCharacters`; wrapper, SQL/log and packet contracts unchanged, paired builds passed.
2026-08-31: completed remaining guild-war result identity migration to English canonical members; SQL text, wrappers and packet contracts unchanged, paired builds passed.
2026-08-31: completed final guild-war applicant collection caller cleanup to `ApplicantCharacters`; Chinese wrapper, lock semantics, SQL/log and packet contracts unchanged, paired builds passed.
2026-08-31: migrated 20+ LoginServer `SockClient.cs` local hand-off/server-list/recheck references to English business names; no protocol, packet, SQL, wrapper or GS mapping changes, paired builds passed.
2026-08-31: migrated 20+ LoginServer switch/reconnect local references to English business names; command strings, packet positions, fallback values, SQL and GS mapping unchanged, paired builds passed.
2026-08-31: migrated 20+ LoginServer login/line-switch/StartTV local references to English business names; wire commands, packet values, SQL and GS mapping unchanged, paired builds passed.
2026-08-31: migrated 20+ LoginServer broadcast-loop locals to English role names; wire commands, forwarded fields and GS behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer frame-parser/PVP locals to English role names; CC99 framing, length math, command and forwarded fields unchanged, paired builds passed.
2026-08-31: migrated complete LoginServer login-recheck local arrays to `recheckEntries`/`entryFields`; packet indexes, session fields and GS mapping unchanged, paired builds passed.
2026-08-31: migrated LoginServer recheck collection/index/existing-player locals to English role names; packet indexes, session fields and GS mapping unchanged, paired builds passed.
2026-08-31: migrated LoginServer character-query local arrays/accumulator to English role names; command, delimiters, matching and response payload unchanged, paired builds passed.
2026-08-31: migrated LoginServer offline-training/server-port locals to English role names; commands, config values and line routing unchanged, paired builds passed.
2026-08-31: migrated LoginServer recheck registry locals to English role names; SQL, session reconciliation and server identity behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer config registry locals to English role names; INI keys, indexes, server IDs and registry behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer multi-login queue locals to English role names; limits, SQL/account state, kick behavior and routing unchanged, paired builds passed.
2026-08-31: migrated LoginServer multi-login/broadcast locals to English role names; counting, queues, commands and payloads unchanged, paired builds passed.
2026-08-31: migrated LoginServer `BuildLinePacket` locals to English role names; packet offsets, lengths, status values and wrapper behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer `BuildRegionPacket` locals to English role names; packet order, offsets, lengths, server indexes and wrapper behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer `HandleServerListRequest` locals to English role names; opcode 23, offsets, lengths, ordering and wrapper behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer `HandleServerSelection` local buffers/state to English role names; packet offsets, lengths, messages and hand-off fields unchanged, paired builds passed.
2026-08-31: migrated LoginServer `HandleVersionVerification` locals to English role names; response payload and send behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer `SetMsg` packet locals to English role names; header, offsets, lengths and callers unchanged, paired builds passed.
2026-08-31: migrated LoginServer registry lookup/kick/online-count/disconnect locals to English business names; APIs, wrappers and session/server identity behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer queued-login whitelist/duplicate-account locals; multi-login rules, kick behavior, SQL/account state and wire command unchanged, paired builds passed.
2026-08-31: migrated LoginServer configuration, IPv4, node-buffer and duplicate-session locals; Chinese config keys, SQL, packet offsets, recheck behavior and kick routing unchanged, paired builds passed.
2026-08-31: migrated GS `DispatchReceivedData` logging/context local to `commandText`; payload fields, protocol commands, framing, handler mapping and wrappers unchanged, paired builds passed.
2026-08-31: migrated GS/LoginServer disconnect and kick locals to English business roles; Chinese commands, wrappers, session disposal and server/world routing unchanged, paired builds passed.
2026-08-31: migrated LoginServer logout transport locals to English roles; CC99 framing, length, payload offset, native ABI and Chinese wrappers unchanged, paired builds passed.
2026-08-31: migrated LoginServer/GS login and hand-off routing locals to English roles; command fields, server IDs, overloads, wrappers and session behavior unchanged, paired builds passed.
2026-08-31: migrated GS voice queue target and faction packet locals to English business names; command fields, payload bytes/lengths and callback routing unchanged, paired builds passed.
2026-08-31: migrated GS hand-off configuration and restriction callback locals; item checks, config/command values, packet offset, formulas and routing unchanged, paired builds passed.
2026-08-31: migrated GS `StringToHexBytes` output local to `hexBytes`; parsing boundaries, byte values, packet lengths and callers unchanged, paired builds passed.
2026-08-31: aligned GS socket receive/send locals with LoginServer; CC99 header, length, payload offset, async socket calls and routing unchanged, paired builds passed.
2026-08-31: migrated LoginServer `IsFromGameServer` address/line locals to English roles; IP checks, server-list matching and connection validation unchanged, paired builds passed.
2026-08-31: migrated LoginServer hand-off fallback registry lock reference to `playerRegistryLock`; collection identity, Monitor semantics and protocol behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer invalid-frame diagnostic local to `invalidFrameText`; raw-byte logging, parser behavior and protocol surfaces unchanged, paired builds passed.
2026-08-31: migrated GS duplicate-login callback session local to `duplicateSession`; LoginServer callback signature, command strings, kick flow and wrappers unchanged, paired builds passed.
2026-08-31: migrated GS broadcast/global-announcement recipient locals to `connectedPlayer`; notice payload text, type IDs, wrappers and caller routing unchanged, paired builds passed.
2026-08-31: migrated six GS broadcast notice template/style locals to English business names; configuration indexes, notice payloads, routing and wrappers unchanged, paired builds passed.
2026-08-31: migrated LoginServer native connection lookup local to `serverClient`; connection identity, server-list routing, command fields and wrappers unchanged, paired builds passed.
2026-08-31: migrated LoginServer session-switch, disposal-queue and logged-in registration locals; canonical APIs, Chinese compatibility wrappers, return codes, queue limit, session/account tables and hand-off behavior unchanged, paired builds passed.
2026-08-31: migrated GS `RecheckUserLogins` session/state locals to English business names; all 15 payload positions, delimiters, command, GC behavior and wrapper unchanged, paired builds passed.
2026-08-31: migrated GS dispatch player references in `查人物`, `PVP` and `获取服务器列表`; payload indexes, commands, update semantics and wrapper mapping unchanged, paired builds passed.
2026-08-31: aligned GS `ProcessReceivedFrame` locals with LoginServer frame terminology; CC99 markers, length reads, payload offset, multi-frame loop and dispatch unchanged, paired builds passed.
2026-08-31: aligned LoginServer `ProcessReceivedFrames` locals with GS frame terminology; CC99 markers, length reads, payload offset, multi-frame loop and dispatch unchanged, paired builds passed.
2026-08-31: migrated LoginServer server-list callback locals to English business names; command, server/line ordering, field values, trim behavior and GS caller mapping unchanged, paired builds passed.
2026-08-31: renamed GS private receive buffer `dataxeceive` to `receiveBuffer`; buffer size, async callbacks, parser input and connection state unchanged, paired builds passed.
2026-08-31: renamed GS private socket field `listenSocket` to `connectionSocket`; socket lifecycle, async callbacks and native semantics unchanged, paired builds passed.
2026-08-31: renamed GS retry timer and setup endpoint locals to `connectionRetryTimer` and `loginServerEndpoint`; interval, config values, callbacks and socket lifecycle unchanged, paired builds passed.
2026-08-31: renamed LoginServer private `SevConn`/`ServerInfo` fields to `connectionSession`/`serverInfo`; public bridges, native identity, queueing and disposal behavior unchanged, paired builds passed.
2026-08-31: migrated LoginServer private `InList` lookup locals to `nativeConnectionId` and `registeredClient`; registry identity, callers and socket compatibility unchanged, paired builds passed.
2026-08-31: normalized LoginServer private connection backing fields to `isDisposed`, `serverId`, `maxOnlinePlayers`, `isRunning`; public properties, wrappers, identity and lifecycle unchanged, paired builds passed.
2026-08-31: migrated LoginServer PVP callback locals to `pvpFields`, `existingScore`, `rankingEntry`; ordering, 20-entry cap, score parsing and `PVP` command unchanged, paired builds passed.
2026-08-31: migrated LoginServer dispatch decrypted command context from `text` to `commandText`; field array, commands, status codes, callback mapping and compatibility unchanged, paired builds passed.
2026-08-31: migrated LoginServer `查人物` iteration local from `item2` to `registeredPlayer`; matching, delimiter, command and response payload unchanged, paired builds passed.
2026-08-31: named GS `ConnectCallback` socket context `connectedSocket`; async completion, endpoint/session commands and receive startup unchanged, paired builds passed.
2026-08-31: renamed LoginServer framed-send native pointer to `packetPointer`; fixed buffer, payload length, offset, native ABI and wrapper behavior unchanged, paired builds passed.
2026-08-31: renamed GS async callback parameters from `ar` to `asyncResult`; delegate types, socket completion and native transport contract unchanged, paired builds passed.
2026-08-31: migrated LoginServer raw decoded command local from `@string` to `encryptedText`; decrypt input, field splitting, command mapping and errors unchanged, paired builds passed.
2026-08-31: migrated remaining GS `全线公告` recipient locals from `value3` to `connectedPlayer`; event conditions, updates, command fields and activity state unchanged, paired builds passed.
2026-08-31: renamed all LoginServer `DispatchReceivedCommand` status-code locals from `num` to `commandCode`; numeric mapping 1-46, command strings, packet fields, callbacks and GS interoperability unchanged; paired builds pending verification.
2026-08-31: renamed private LoginServer `WGSockClient` fields `dataReceive`/`disposed` to `receiveBuffer`/`isDisposed`; socket callbacks, public APIs, framing markers, lengths and lifecycle unchanged; paired builds passed.
2026-08-31: normalized LoginServer `WGSockClient` packet locals to `receivedLength`, `responsePacket`, `messageBytes`, `framedPacket` and `payloadCopy`; framing markers, lengths, callbacks, overloads and payload unchanged; paired builds passed.
2026-08-31: renamed LoginServer `WGSockClient` callback parameters `ar` to `asyncResult` and `str` to `messageText`; callback state, overloads, encoding and protected packet behavior unchanged; paired builds passed.
2026-08-31: renamed LoginServer `WGSockClient` payload parameters to `payloadBytes`, `payloadChars`, `payloadLength` and `payloadOffset`; overloads, offsets, framing, callbacks and protocol unchanged; paired builds passed.
2026-08-31: renamed LoginServer `WGSockClient` private removal callback and constructor parameters to `removeGatewayClient`, `acceptedSocket` and `removeClientCallback`; public socket, delegate, disposal timing and lifecycle unchanged; paired builds passed.
2026-08-31: normalized LoginServer `NetState.cs` address, world lookup, send and packet locals; routing keys, native pointer/length, dispatch and compatibility surface unchanged; paired builds passed.
2026-08-31: renamed LoginServer `NetState` internal fields to English canonical names; direct `Ljtime` caller was audited and preserved through a one-way compatibility bridge; routing, packet behavior and public surface unchanged; paired builds passed.
2026-08-31: cross-checked GS `NetState` public/protocol-facing fields and intentionally preserved them; LoginServer private canonical fields plus `Ljtime` bridge remain build-verified with no contract changes.
2026-08-31: renamed GS `NetState.InList` private lookup parameters to `worldId`/`registeredState`; dictionary keying, callers and protected cross-server surfaces unchanged; paired builds passed.
2026-08-31: normalized GS `NetState` receive-frame parser locals; marker bytes, offsets, lengths, encryption, logging and dispatch unchanged; paired builds passed.
2026-08-31: normalized GS `NetState` packet-send locals across multi/single framing; marker bytes, offsets, lengths, encryption mode and send order unchanged; paired builds passed.
2026-08-31: normalized GS full-packet framing locals and `SendFullPakct` parameters; special offsets, marker values, fallback lengths, native send and packet order unchanged; paired builds passed.
2026-08-31: renamed GS offline disposal diagnostic locals to `connectionNumber`, `disposeStep` and `connectionText`; cleanup order, logout flow, world registration and diagnostics unchanged; paired builds passed.
2026-08-31: renamed GS socket logout diagnostic locals to `disconnectStep`, `connectionNumber` and `connectionText`; guards, cleanup order, logout flow, world registration and diagnostics unchanged; paired builds passed.
2026-08-31: renamed GS encryption-loop and `SendPacket` locals; XOR order, key indexing, marker bytes, offsets, lengths, wrappers and send behavior unchanged; paired builds passed.
2026-08-31: renamed private GS `SendFullPakct` to `SendFullPacketFramedCore` with required Vietnamese business comment; callers, wrappers, native send and framing unchanged; paired builds passed.
2026-08-31: aligned GS packet API parameter names across multi/single send paths; method names, wrappers, markers, offsets, lengths and payload invariants unchanged; paired builds passed.
2026-08-31: renamed GS `HandleReceive`/logout callback parameters to `networkState`/`socketOperation`; listener caller, wrapper forwarding, signatures and disconnect behavior unchanged; paired builds passed.
2026-08-31: normalized GS `NetState` constructor, timer callback and V22 packet parameters; callback registration, native send, signatures and payload invariants unchanged; paired builds passed.
2026-08-31: renamed GS `NetState.Send` input/copy locals to `inputPacket`, `copyIndex` and `fallbackIndex`; framing formulas, offsets, markers and native send unchanged; paired builds passed.
2026-08-31: normalized GS disconnect collection locals to `connectedCharacter` and `registeredState`; world keys, remove operations, cleanup ordering and LS interoperability unchanged; paired builds passed.
2026-08-31: renamed GS `NetState` private `_Player`/`_boundAccount` backing fields to `playerInstance`/`boundAccountValue`; accessors, offline/logout flows and session behavior unchanged; paired builds passed.
2026-08-31: renamed GS private receive alias `mBuffer` to `receiveQueue`; public buffer compatibility, lock scope, queue operations and packet processing unchanged; paired builds passed.
2026-08-31: normalized LoginServer `AtServerConnect` decryption/callback locals; key indexing, packet contents, callbacks, socket operations and offsets unchanged; paired builds passed.
2026-08-31: renamed LoginServer AT endpoint local `remoteEP` to `gameServerEndpoint`; address/port, callback and AT protocol behavior unchanged; paired builds passed.
2026-08-31: renamed private LoginServer AT socket `listenSocket` to `connectionSocket`; socket options, callbacks, endpoint, reconnect and transport behavior unchanged; paired builds passed.
2026-08-31: normalized LoginServer listener helper connection/IPv4 parameters; disconnect logging, callback registration and conversion behavior unchanged; paired builds passed.
2026-08-31: renamed LoginServer `AtServerConnect.Send` buffer parameter to `payloadBytes`; native byte count, callback dispatch and AT transport unchanged; paired builds passed.
2026-08-31: renamed LoginServer listener native callback parameters to `clientHandle` and `nativeBufferPointer`; delegate types, native copy, IDs and packet lengths unchanged; paired builds passed.
2026-08-31: renamed LoginServer AT decrypt/timer callback parameters to `encryptedPacket`, `timerSource` and `elapsedEventArgs`; XOR, key indexing, timer registration and transport unchanged; paired builds passed.
2026-08-31: renamed LoginServer `AtServerConnect.Send` length parameter to `payloadLength`; native send length, packet bytes, callback and AT transport unchanged; paired builds passed.
2026-08-31: renamed LoginServer AT `Setup`/`Sestup` port parameters to `serverPort`; endpoint construction, retry forwarding, handshake payloads and transport unchanged; paired builds passed.
2026-08-31: normalized LoginServer `Listener.OnAccept` connection locals; IP-ban limits, native registration, disconnect ordering and client protocol behavior unchanged; paired builds passed.
2026-08-31: normalized LoginServer listener receive/send locals to `sentBytes`, `payloadLength` and `packetBuffer`; native copy length, dispatch, return codes and GS interoperability unchanged; paired builds passed.
2026-08-31: normalized LoginServer `Listener.OnClose` locals to `closeStep`, `userId`, `registeredPlayer` and `socketOperation`; logout matching, extra removal, diagnostics and disconnect behavior unchanged; paired builds passed.
2026-08-31: normalized LoginServer listener constructor/start and client initialization parameters; port, native ID, registration and lifecycle behavior unchanged; paired builds passed.
2026-08-31: normalized LoginServer `Listener.WorldIdd` allocation locals; scan ranges, routing lookup conditions and allocated world ID behavior unchanged; paired builds passed.
2026-08-31: renamed private LoginServer `WorldIdd` to `AllocateWorldId` with required Vietnamese comment and normalized IPv4 locals; allocation/routing behavior unchanged; paired builds passed.
2026-08-31: renamed LoginServer private AT fields `atPort`/`automaticConnectionTimer` to `authenticationPort`/`connectionRetryTimer`; all references audited and paired builds passed.
2026-08-31: renamed LoginServer private listener lifecycle field `m_Disposed` to `isDisposed`; no public/protocol surface changed; paired builds passed.
2026-08-31: renamed private LoginServer message-model backing fields to `fieldIndex`, `userName`, `textId`, `messageText`, `userClientIp`, `mapId` and `messageType`; public/compatibility surfaces unchanged; paired builds passed.
2026-08-31: normalized GS Connect broadcast locals to `characterNameValue`, `noticeMessage`, `serverLineValue` and `announcementMessage`; no protocol or payload change; paired builds passed.
2026-08-31: renamed private LoginServer `playerS` hand-off backing fields to English; public property and Chinese compatibility surfaces unchanged; paired builds passed.
2026-08-31: normalized LoginServer `SockClient` parser locals to `frameData`, `receivedLength`, `decodedText` and `commandPacket`; protocol surface unchanged; paired builds passed.
2026-08-31: introduced `commandFields` in LoginServer `SockClient` dispatcher and migrated 20+ field reads; retained internal alias for untouched branches, with protocol mapping unchanged.
2026-08-31: renamed LoginServer dispatcher loop indices to descriptive English names; no protocol, payload or ordering change; paired builds passed.
2026-08-31: migrated LoginServer hand-off dispatcher reads from `array` to `commandFields`; `用户换线通知/用户换线登陆` protocol mapping unchanged; paired builds passed.
2026-08-31: migrated LoginServer kick/disconnect dispatcher field reads to `commandFields`; no command, payload or session behavior change; paired builds passed.
2026-08-31: migrated additional `用户换线登陆` session/account field reads to `commandFields`; registry and protocol behavior unchanged; paired builds passed.
2026-08-31: migrated `换线登陆` and `用户登陆` session field reads to `commandFields`; payload order and LoginServer/GS mapping unchanged; paired builds passed.
2026-08-31: migrated LoginServer logout/configuration/message/session field reads to `commandFields`; protocol literals and indexes unchanged; paired builds passed.
2026-08-31: normalized LoginServer StartTV lookup and `SendText`/`SendFramedPacket` locals; transport bytes and payload behavior unchanged; paired builds passed.
2026-08-31: renamed LoginServer close-session parameter `connId` to `connectionId`; no native, protocol or compatibility surface change; paired builds passed.
2026-08-31: introduced GS `Connect.commandFields` and migrated 20+ dispatcher field reads; command literals and payload positions unchanged; paired builds passed.
2026-08-31: migrated additional GS broadcast/chat/faction/session field reads to `commandFields`; LoginServer interoperability unchanged; paired builds passed.
2026-08-31: removed GS `Connect` dispatcher alias `array`; canonical payload field naming is complete in this dispatcher; protocol behavior unchanged.
2026-08-31: renamed GS kick-session local `players` to `targetPlayer`; no logout command, cleanup counter or LoginServer sync change; paired builds passed.
2026-08-31: renamed LoginServer `World` loop indices `i` to descriptive English names; SQL query, columns and config keys unchanged; paired builds passed.
2026-08-31: renamed LoginServer node address locals to `nodeAddress`, `nodeAddressValue` and `addressSeparator`; protected config and byte layout unchanged.
2026-08-31: renamed LoginServer framed-send parameters to descriptive English names; CC99/native transport surface unchanged; paired builds passed.
2026-08-31: renamed GS hex conversion loop index to `hexByteIndex`; no protocol or payload behavior change; paired builds passed.
2026-08-31: renamed GS player cleanup/parser locals to descriptive English names; no protocol, logout or synchronization change; paired builds passed.
2026-08-31: renamed GS duplicate-login local to `duplicateServerId`; no protocol or routing change; paired builds passed.
2026-08-31: renamed LoginServer `NetState` packet locals; opcode bytes, offsets, length and dispatch behavior unchanged; paired builds passed.
2026-08-31: renamed private LoginServer network address helper parameters/locals; no connection or protocol behavior change; paired builds passed.
2026-08-31: renamed GS frame transport parameters to descriptive English names; header, offsets and dispatch behavior unchanged; paired builds passed.
2026-08-31: removed LoginServer dispatcher alias `array`; canonical `commandFields` is now used across all branches without protocol or payload changes; paired builds passed.
2026-08-31: renamed GS receive/send async callback parameters to `asyncResult`; callback and native socket behavior unchanged; paired builds passed.
2026-08-31: renamed private LoginServer `playerS` physical attack worker fields; public/session surface unchanged; paired builds passed.
2026-08-31: renamed private LoginServer `playerS` magic-monster worker fields for variants 1-2; preserved public properties and Chinese compatibility wrappers; paired build pending.
2026-08-31: renamed private LoginServer `playerS` magic variants 3-4 and physical variant 1 worker fields; preserved public properties and Chinese compatibility wrappers; paired build pending.
2026-08-31: renamed private LoginServer base magic worker fields; preserved public properties and Chinese compatibility wrappers; paired build pending.
2026-08-31: renamed LoginServer Player packet-dispatcher locals; preserved opcode, offsets, dispatch order and payload; paired build pending.
2026-08-31: renamed LoginServer account-auth packet locals; preserved response header, offsets, messages and session behavior; paired build pending.
2026-08-31: renamed LoginServer server-selection packet locals; preserved indexes, response layout and hand-off fields; paired build pending.
2026-08-31: clarified LoginServer server-list packet locals and line builder parameters; preserved packet layout/status/lengths; paired build pending.
2026-08-31: clarified LoginServer region packet builder locals; preserved line cap, ordering, headers and payload; paired build pending.
2026-08-31: renamed LoginServer AT attack worker locals across physical/magic handlers; preserved delegate wrappers, offsets and payload length; paired build pending.
2026-08-31: renamed LoginServer AT frame parser locals; preserved markers, lengths, offsets and payload bytes; paired build pending.
2026-08-31: renamed LoginServer AT dispatch ThreadParameter locals across physical/magic variants; preserved worker mapping and payload; paired build pending.
2026-08-31: renamed LoginServer AT player lookup locals; preserved ID offset/length, lookup key and wrapper delegation; paired build pending.
2026-08-31: renamed LoginServer AT attack selector local; preserved selector offset, cases and worker mapping; paired build pending.
2026-08-31: renamed LoginServer AT sender private state; preserved handshake parsing and setup lifecycle; paired build pending.
2026-08-31: renamed LoginServer SevConnClass session backing fields; preserved properties, wrappers and hand-off values; paired build pending.
2026-08-31: renamed GS arena/battle-royale reward backing fields; preserved properties, legacy wrappers and reward mapping; paired build pending.
2026-08-31: renamed GS cumulative-recharge reward backing fields; preserved thresholds, properties, wrappers and database mapping; paired build pending.
2026-08-31: renamed GS bot-level/level reward backing fields; preserved properties, legacy type wrapper and reward mapping; paired build pending.
2026-08-31: renamed GS first-drop/stage reward backing fields; preserved properties, reward slots and item mapping; paired build pending.
2026-08-31: renamed 19 GS GuildRanking/EventTopClass backing fields; preserved public properties, Chinese compatibility wrappers and ranking data mapping; protocol/SQL/Lua unchanged; paired build pending.
2026-08-31: renamed 20 GS ChouJiangClass/BossClass private state identifiers; preserved FLD properties, timer/event behavior and protected surfaces; paired build pending.
2026-08-31: renamed 22 private backing identifiers across LoginServer server models/Lock and GS equipment reroll rule; preserved public hand-off properties, DB mapping and protocol/config surfaces; paired build passed.
2026-08-31: paired build verified for synchronized server-model batch; next scope recorded as LoginServer gateway/session and GS event state.
2026-08-31: refactored 20+ LoginServer WGHandler/ThreadParameter internal identifiers; preserved AA66 frame, command strings, public API and hand-off; paired build passed.
2026-08-31: refactored 20+ GS EventClass lifecycle identifiers; preserved faction-event methods, Chinese wrappers, timer subscriptions and gameplay data; paired build passed.
2026-08-31: refactored 25 private DropClass/BbdServer identifiers; preserved FLD DB mapping, socket lifecycle and protected protocol surfaces; paired build passed.
2026-08-31: refactored 20+ LoginServer connection worker identifiers; preserved callbacks, socket lifecycle and wire protocol; paired build passed.
2026-08-31: refactored 19 private NpcClass state identifiers; retained public templayer after protected-surface audit; paired build passed.
2026-08-31: normalized NpcClass death-reward internal parameters/locals; preserved wrappers, overloads, packet paths and gameplay calculations; paired build passed.
2026-08-31: renamed 20 NpcClass private attribute backing fields; restored public Max_xxjh_HP/FLD_SFYJ after caller audit; paired build passed.
2026-08-31: renamed 22 ItemSellClass/Itimesx private backing fields; preserved public item/DB properties and attribute semantics; paired build passed.
2026-08-31: renamed 20 private item/status backing identifiers; preserved public methods, wrappers, packet shape and timer contracts; paired build passed.
2026-08-31: normalized GS status-effect parameters; restored protected identifiers after substring audit; public/wrapper/protocol surfaces preserved; paired build passed.
2026-08-31: renamed LoginServer socket/session internal identifiers across NetState/WGSockClient/SockClient; preserved framing, callbacks and wire protocol; paired build passed.
2026-08-31: renamed 20 private EvePVPClass/boss siege lifecycle identifiers; fixed one substring collision; preserved handlers, wrappers and gameplay protocol; paired build passed.
2026-08-31: renamed six private NpcClass instance map/NPC helpers with Vietnamese business comments; preserved callers, IDs and public/protocol surfaces; paired build passed.
2026-08-31: renamed LoginServer KillClass/playerS private session backing state; preserved public properties, wrappers and hand-off identifiers; paired build passed.
2026-08-31: renamed 25 LoginServer World private backing identifiers; preserved config keys, public properties, defaults and routing/protocol values; paired build passed.
2026-08-31: renamed 20 paired World/ConfigClass private backing identifiers; preserved config keys, properties, defaults and cross-server behavior; paired build passed.

2026-08-31: renamed eight private GS World lifecycle/timer helpers; added Vietnamese business comments; preserved timer intervals and callback wiring; paired build passed.

2026-08-31: renamed eight private dungeon instance state identifiers in both GS workflows; preserved party, monster, map and protocol behavior.

2026-08-31: migrated Wedding movement cleanup to `ClearWalkingState`; retained `清空行走状态` as a one-way compatibility wrapper; paired builds passed.

2026-08-31: renamed Wedding private venue, ceremony-end and bride-entrance timer state; preserved literals, timing and public compatibility; paired builds passed.

2026-08-31: added English parameters to party leader/member core operations; preserved Chinese aliases, wrappers, types and behavior; paired builds passed.

2026-08-31: renamed add-member internal variable references; preserved Chinese API calls, party transitions and protocol behavior; paired builds passed.

2026-08-31: renamed party-removal core parameter and internal references; preserved Chinese notifications, IDs, offline-member state and protocol behavior; paired builds passed.

2026-08-31: aligned party leadership and Fangtian bonus locals; preserved wrappers, notifications, status keys and behavior; paired builds passed.

2026-08-31: normalized Taiji and special party-bonus locals; preserved status keys, thresholds, wrappers and calculation behavior; paired builds passed.

2026-08-31: LoginServer session audit classified remaining Chinese symbols as compatibility or packet-bound; no protocol surface changed.

2026-08-31: added English canonical GS party backing fields with Chinese compatibility accessors; party behavior and protocol surfaces unchanged; paired builds passed.

2026-08-31: migrated GS party lifecycle callers to English backing state and locals; preserved packet payloads, offsets, notification APIs and behavior; paired builds passed.

2026-08-31: normalized GS party timer locals; preserved status ID `1000000050`, packet bytes/offsets, Chinese calls and behavior; paired builds passed.

2026-08-31: normalized GS secondary party timer cleanup locals; preserved member IDs, removal flow and packet/API surfaces; paired builds passed.

2026-08-31: audited LoginServer SockClient hand-off mapping; no protocol-bound rename applied; command strings, delimiters, payload fields and ordering preserved.

2026-08-31: renamed seven GS PlayersBes pet/wedding backing fields; preserved public property names, types, callers and gameplay values; paired builds passed.

2026-08-31: renamed ten GS PlayersBes equipment/necklace backing fields; preserved public accessors, types and equipment behavior; paired builds passed.

2026-08-31: renamed eleven GS PlayersBes equipment combat/stat backing fields; preserved public properties, numeric types and behavior; paired builds passed.

2026-08-31: renamed twelve indexed equipment Chi backing fields in GS PlayersBes; preserved index mapping, public properties, types and behavior; paired builds passed.

2026-08-31: renamed fifteen additional HP/MP/experience/reduction backing declarations; preserved existing Chinese accessors, public contracts, types and behavior; paired builds passed.

2026-08-31: added fifteen English canonical ascension skill backing fields with legacy accessors; preserved skill values, types and behavior; paired builds passed.

2026-08-31: added fifteen English canonical tiered ascension skill backing fields with legacy accessors; values, types and behavior preserved; paired builds passed.

2026-08-31: added fifteen English canonical ascension tier 3-5 backing fields with legacy accessors; values, types and behavior preserved; paired builds passed.

2026-08-31: added fifteen English canonical remaining ascension tier 1-5 backing fields with legacy accessors; values, types and behavior preserved; paired builds passed.

2026-08-31: added thirteen English canonical tier-5/equipment-stat backing fields with legacy accessors; values, types and behavior preserved; paired builds passed.

2026-08-31: added thirteen English canonical remaining tier-5/stat backing fields with legacy accessors; values, types and behavior preserved; paired builds passed.

2026-08-31: added eleven English canonical character/equipment effect backing fields with legacy accessors; numeric types, direction and behavior preserved; paired builds passed.

2026-08-31: added fifteen English canonical HP/MP/experience backing fields and one-way private Chinese compatibility accessors; public contracts and behavior preserved; paired builds passed.
2026-08-31: normalized GS DropClass internal method parameters; preserved overloads, wrappers, FLD mapping and drop behavior; paired build passed.

2026-08-31: renamed five `PlayersBes` private equipment display helpers to English canonical names; audited callers, overloads, substring residue and protected literals; paired builds passed.

2026-08-31: added six English canonical private dungeon/recharge helpers and one-way Chinese compatibility wrappers; preserved map/reward identifiers and behavior; paired builds passed.

2026-08-31: added five English canonical GS item/NPC utility helpers and audited wrapper direction/callers; preserved generated codes, literals and protected payload surfaces; paired builds passed.

2026-08-31: normalized 20+ English parameter identifiers in GS DB transaction wrappers and `Connsend.Send`; no method, SQL, schema, command or payload surface changed; paired builds passed.

2026-08-31: restored project-wide identifiers where `x` had replaced `R/r`, using unique clean-reference matches only; excluded ambiguous/colliding compatibility aliases, preserved packet/Lua/resource contracts, fixed Vietnamese INI keys (`Rơi`, `Rương`, `Rộng`), and verified GS/LS canonical builds plus GS runtime startup.
2026-08-31: made the LoginServer log panel selectable and copyable via a read-only `RichTextBox`; preserved message colors and moved connection counters to the status bar, with synchronized access to the shared log list.
2026-08-31: translated visible UI strings across LoginServer and 16 GS/tool forms; replacements were restricted to quoted `.Text` values, with no SQL, schema, packet, opcode, Lua export or API identifier changes. LoginServer and GS canonical Debug builds passed. An unsafe broad replacement was detected, reverted before build, and replaced with a value-only implementation.
2026-08-31: translated the next GS/LoginServer UI sweep in 26 tool/form files using quoted-literal-only replacement; no identifier, SQL/data, packet or protocol surface was changed.
