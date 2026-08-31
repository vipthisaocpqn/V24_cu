# English Refactor Plan for LS + GS + DB

Date: 2026-08-28
Workspace root: `D:\V24 cu`

## Goal

Refactor the `loginServer` and `RxjhServer` source code to use English identifiers where safe, while preserving runtime compatibility with:

- SQL Server databases restored from `D:\V24 cu\DB\DB`
- LS/GS communication
- Existing packet formats
- Existing config keys
- Existing database schema names

## Batch 2026-08-31: GS item state property canonicalization

- Promoted seven GS item-state properties to English canonical names: `GlobalItemId`, `ItemId`, `ItemQuantity`, `ItemType`, `SingleItemWeight`, `ItemWeight`, and `ItemBytes`.
- Kept legacy Chinese/mixed properties as explicitly marked `wrapper tương thích`; no item byte offsets, types, serialization, SQL/schema, packet/protocol, Lua or reflection names changed.
- LoginServer was checked for a matching contract and intentionally unchanged because this item model is GS-only.
- Verification: collision/compiler/wrapper/protected-surface audit passed; both projects built `Debug|x86` successfully.

## Re-audit Baseline: 2026-08-28 18:41 +07:00

## Batch AE: trade-state English aliases and callers

- Added English trade-state surfaces in `LoaiGiaoDich.cs`: `OfferedItems`, `IsTrading`, `TradeMoney`, `IsTradeAccepted`, and `TradePartner`.
- Migrated more than 20 GS trade-state callers in `Players.cs` to the English surfaces, including trade guards, money transfer, inventory transfer, and acceptance flow.
- Chinese members remain as one-way compatibility wrappers/legacy storage and all new English members have Vietnamese business comments.
- Protocol strings, packet offsets, SQL/schema identifiers, and log text were intentionally unchanged.
- Remaining Chinese references are logged for later targeted batches; residue audit must distinguish executable callers from log text.

## Batch AF: trade completion caller expansion

- Continued migrating executable trade-completion callers in `Players.cs` to `TradePartner` and `OfferedItems`, including validation, cleanup, partner completion, and state synchronization.
- Build gate passed for GS and LoginServer after this incremental batch; protocol, packet, SQL/schema, and log text remain unchanged.

## Batch AG: GS character state caller migration

- Migrated more than 20 executable `Players.cs` callers from legacy Chinese warehouse, portable-warehouse, equipment-repair, and meditation state names to existing English aliases.
- Chinese members remain compatibility surfaces; visible meditation text and protocol/config/database identifiers were not changed.

## Batch AH: GS player lookup overload migration

- Added documented English `FindPlayer(int)` and `FindPlayer(string)` overloads that delegate to the existing ID/name lookup cores.
- Migrated 20 GS executable callers from the overloaded Chinese `得到人物数据` API with type-preserving dispatch.
- Retained both Chinese overloads as compatibility wrappers; no packet, protocol, SQL/schema, or Lua surface changed.

## Batch AI: client notification packet cores

- Promoted five notification methods to English implementations: `DisplayLargeText`, `SendLevelUpPrompt`, `SendItemDismantlePrompt`, `SendItemPurchasePrompt`, and `SendItemStoragePrompt`.
- Kept Chinese packet names as one-way compatibility wrappers; packet bytes, opcodes, offsets, and payload behavior were preserved.
- The group has more than 50 direct callers across the GS source and passed the dual-server build gate.

## Batch AJ: character recovery cores

- Promoted `加血` and `加魔` implementations to documented English cores `RestoreCharacterHealth` and `RestoreCharacterMana`.
- Retained Chinese recovery wrappers as one-way compatibility delegates; recovery formulas, event rules, and HP/MP limits were unchanged.
- The two methods have more than 50 direct callers combined and both server builds passed.

## Batch AK: combat percentage bonus cores

- Promoted four combat-stat methods to English cores: `AddAttackPercentBonus`, `RemoveAttackPercentBonus`, `AddDefensePercentBonus`, and `RemoveDefensePercentBonus`.
- Retained the four Chinese names as one-way compatibility wrappers; lock keys, formulas, clamping, and all callers remain behavior-compatible.
- The group has more than 200 combined direct callers and both server builds passed.

## Batch AL: character recovery caller migration

- Migrated 20 GS character HP/MP recovery callers from Chinese wrappers to `RestoreCharacterHealth` and `RestoreCharacterMana`.
- Remaining Chinese recovery wrappers are retained for compatibility, and pet recovery APIs were not conflated with character recovery.

## Batch AM: equipment/inventory core promotion

- Promoted five equipment-related methods to English cores: `ChangeEquipmentPosition`, `AddWeaponEnhancementBonus`, `RemoveWeaponEnhancementBonus`, `AddArmorEnhancementBonus`, and `RemoveArmorEnhancementBonus`.
- Retained Chinese names as one-way compatibility wrappers; equipment packet bytes, offsets, lock keys, formulas, and callers were preserved.
- The group has more than 80 combined direct callers and both server builds passed.

## Batch AN: inventory/gameplay packet cores

- Promoted `ChangeEquipmentPosition`, `DrawLotteryItem`, and `SendActivatedSkillData` to documented English implementations.
- Chinese names remain one-way compatibility wrappers; packet bytes, opcodes, offsets, and skill/item semantics were preserved.
- The three methods have more than 100 combined direct callers and both server builds passed. Virtual broadcast overrides are intentionally deferred to a coordinated batch.

## Batch AO: virtual area broadcast synchronization

- Synchronized the two byte/structured broadcast overloads and `Players` overrides under English `BroadcastCurrentRange` virtual methods.
- Chinese virtual entry points remain compatibility delegates; inheritance dispatch, packet payloads, opcodes, offsets, and NPC overloads were preserved.
- More than 80 direct callers were covered and both server builds passed.

## Batch AP: broadcast caller continuation

- Kept existing English `BroadcastDataToNearbyPlayers` callers on the English virtual path after base/override synchronization.
- Audited remaining Chinese broadcast names as compatibility/diagnostic surfaces, including the separate NPC overload; no packet or protocol identifiers were changed.

## Batch AQ: DisplayLargeText caller migration

- Migrated 20 GS gameplay call sites from the Chinese `显示大字` wrapper to English `DisplayLargeText`.
- Retained the Chinese wrapper for compatibility; packet operation `35072`, payload fields, and broadcast behavior were unchanged.

## Batch AR: activated-skill caller migration

- Migrated 20 GS skill-flow callers from `发送激活技能数据` to `SendActivatedSkillData`.
- Retained the Chinese packet wrapper; skill ID/state fields and packet payload construction were unchanged.

- The workspace contains later source changes outside the earlier rename batches; because neither source tree is a Git repository, those changes are treated as authoritative working state and are not reverted.
- All six runtime databases are online in the local SQL Server instance.
- Login Server `Debug|x86` builds with 2 existing warnings and 0 errors.
- GS initially exposed two missing legacy aliases after English type conversions. Compatibility aliases were restored and GS now builds with 134 warnings and 0 errors.
- Continue the refactor only through additive English APIs, compatibility wrappers, targeted call-site migration, and a fresh build after every batch.

## Batch AD: system-message migration

- Added overloaded `SendSystemMessage(...)` APIs for both legacy system-message packet helpers.
- Migrated 1,769 direct call sites across 34 GS files.
- Preserved original Chinese methods, Lua-visible export names, and packet payload construction.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AE: prompt and announcement migration

- Added `SendPromptText(...)`, `SendSystemAnnouncement(...)`, `SendGlobalAnnouncement(...)`, and `SendAnnouncement(...)` bridges.
- Migrated 19 direct call sites while preserving original Chinese APIs and packet payload construction.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AF: specialized announcement migration

- Added `SendScrollingSystemAnnouncement(...)`, `SendFlowerAnnouncement(...)`, and `SendBannerAnnouncement(...)` compatibility bridges.
- Migrated traced calls in the connection, GM tool, and World routes.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AG: HP/MP/SP synchronization migration

- Added `UpdateHealthManaSp(...)` bridges in the player and script surfaces.
- Migrated 181 direct call sites in the main GS source tree; nested tools are deferred to their own batch.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AH: additional item-status migration

- Added overloaded `ApplyAdditionalItemStatus(...)` and the `AddItemStatus(...)` script bridge.
- Migrated 53 direct player call sites while retaining the existing status-effect implementation.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AI: script item-operation migration

- Added `AddItemFromScript(...)` and `ReduceItemAttributeQuantity(...)` compatibility bridges.
- Migrated 64 direct calls while preserving legacy item-operation implementations and parameters.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AJ: character item-type lookup migration

- Added overloaded `GetCharacterItemType(...)` compatibility bridges in `PlayersBes.cs`.
- Migrated 17 direct calls in `Players.cs` and `PlayersBes.cs`; the two legacy Chinese overloads remain the lookup implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AK: static item-name lookup migration

- Added `ItmeClass.GetItemName(...)` as the English compatibility bridge.
- Migrated all 77 direct static calls in GS and `TMTool`; `得到物品名称(...)` remains unchanged as the lookup implementation.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AL: item-instance name lookup migration

- Added `LoaiVatPham.GetItemName()` as the English compatibility bridge.
- Migrated all 73 direct instance calls in GS and `TMTool`; `得到物品名称()` remains unchanged as the lookup implementation.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AM: item byte-array accessor migration

- Added `GetItemAttributes()`, `GetGlobalItemId()`, `GetItemId()`, `GetItemQuantity()`, and `SetItemQuantity(...)` in `LoaiVatPham`.
- Migrated 9 direct calls while preserving legacy properties, Chinese methods, and the original byte-array layout.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AN: crafted-item attribute setup migration

- Added `ConfigureAttributes()` and `ConfigureStageAttributes()` in `HcItimesClass`.
- Migrated all 63 direct calls in `Players.cs`; Chinese methods remain the original item-generation implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AO: crafted-item enhancement-stage migration

- Added `ApplyEnhancementAttributeStage()` in `HcItimesClass`.
- Migrated all 38 direct calls in `Players.cs`; the legacy enhancement implementation remains intact.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AP: NPC broadcast migration

- Added `BroadcastData(...)` in `NpcClass` and migrated 4 direct callers.
- Packet payload creation and the Chinese method implementation remain unchanged.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AQ: NPC health and spawn broadcast migration

- Added `SendCurrentHealth()` and `SendSpawnDataToNearbyPlayers()` in `NpcClass`.
- Migrated 10 direct callers in `Players.cs` and `World.cs`; packet formats remain unchanged.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AR: item attribute calculation migration

- Added `HcItimesClass.CalculateAttributes()` and `LoaiVatPham.CalculateItemAttributes(...)`.
- Migrated 34 direct callers across `Players.cs`, `PlayersBes.cs`, and `灵兽类.cs`; legacy calculation implementations remain intact.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch AS: character lifecycle migration

- Added `HandleCharacterLogin(...)`, `HandleCharacterDeath(...)`, and `InitializeClassSkills()` in `Players`.
- Migrated 16 direct lifecycle calls while preserving robot and line-switch login APIs under their original Chinese names.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AT: player trade workflow migration

- Added English bridges for trade packet handling, trade completion, trade item placement, trade lock packets, buy/sell operations, and trade-window closure.
- Migrated 22 direct calls in `Players.cs`; legacy Chinese methods remain the packet and state-mutation implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AU: player warehouse workflow migration

- Added English bridges for warehouse packets, warehouse item operations, pharmacy storage, and four warehouse initialization paths.
- Migrated 60 direct calls across GS source and linked tools; legacy Chinese methods remain the packet and data implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AV: player crafting workflow migration

- Added English bridges for crafting action, creation, validation, disassembly, created-item placement, and ingredient removal.
- Migrated 16 direct calls in `Players.cs`; Chinese methods remain the packet and crafting implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AW: player inventory deletion and Earth Talisman migration

- Added English bridges for inventory deletion, Earth Talisman use/save/delete, and one-click item recycling.
- Migrated 10 direct calls in `Players.cs`; Chinese methods remain the packet and item-operation implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AX: player movement, PvP, and emote migration

- Added English bridges for position, movement, quest movement, teleport, PvP mode/toggle, emotes, and character glow.
- Migrated 50 direct calls in `Players.cs` and linked GS modules; Chinese methods remain the packet and state implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after wrapper and overload audits.

## Batch AY: player auto-combat and nearby broadcast migration

- Added English bridges for auto-combat start/stop, auto-coordinate stop, item-use prompts, and multi-packet nearby broadcasts.
- Migrated 90 direct calls across GS source and linked tool code; Chinese methods remain the original implementations.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch AZ: player reward and additional-status migration

- Added English bridges for clearing additional status lists, level rewards, bot level rewards, and Cash Shop currency queries.
- Migrated 12 direct calls across `Players.cs` and linked modules.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after a wrapper-recursion audit.

## Batch BA: player job skill-book migration

- Added English bridges for job skill-book packets from the sixth through twelfth job tiers.
- Migrated 11 callers that target `Players`; Script/Lua surfaces with the same legacy names remain unchanged.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BB: player connection-handshake migration

- Added `HandleHeartbeat(...)`, `ApplyDynamicPacketEncryption(...)`, and `HandleIdLoginVerification(...)`.
- Migrated 3 direct packet-dispatch callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BC: player party and rose-gift migration

- Added English bridges for marker emotes, party search/member operations, and rose gifting.
- Migrated 7 signature-specific direct calls in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BD: player guild property and training-ground migration

- Added English bridges for guild property claims, guild contribution distribution, and training-ground movement.
- Migrated 3 packet-dispatch callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BE: player auxiliary-equipment and Honor Hall migration

- Added English bridges for auxiliary-equipment swaps, opening Honor Hall, and top Honor ranking packets.
- Migrated 4 direct callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BF: player nearby broadcast migration

- Added overloaded `BroadcastDataToNearbyPlayers(...)` bridges in `PlayersBes`.
- Migrated 57 compatible player-side callers; `NpcClass` callers remain legacy because it does not inherit `PlayersBes`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after inheritance-scope correction.

## Batch BG: player quest server-switch migration

- Added `HandleQuestServerSwitch(...)` in `Players`.
- Migrated all 20 contiguous quest server-switch dispatcher branches.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BH: player quest system helper migration

- Added English bridges for quest packet handling, abandoned-quest cleanup, requirement checks, and reward-item grants.
- Migrated 5 direct quest-system callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BI: player new-qigong migration

- Added `LearnNewQigong(...)` in `Players`.
- Migrated 21 direct player-side callers in `Players.cs`, `MissionClass.cs`, and `ScriptClass.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after declaration-collision audit.

## Batch BJ: player fourth-job skill-book and counter-qigong migration

- Added `SendFourthJobSkillBook(...)` and `StoreCounterQigong()` in `Players`.
- Migrated 3 direct Mission callers.

## Batch BO: login and server-switch handshake migration

- Mapped the active protocol boundary before edits:
  - `Connect.cs` confirms LS `<->` GS uses `CC 99 + Int32 length + Encoding.Default text commands`.
  - `WGHandler.cs` confirms the gateway server handshake uses `AA 66 + Int32 length + Encoding.Default text commands`.
  - `Players.cs` confirms the game client login/session path remains binary `AA55 ... 55AA` packets with fixed offsets and unchanged opcodes.
- Added English compatibility APIs for the GS-side account and server-switch handshake path:
  - `CompleteConnectionLogin(...)`
  - `HandleServerSwitchAccountLogin(...)`
  - `RecheckUserLoginState()`
  - `HandleServerSwitchCharacterLogin(...)`
  - `Connect.HandleUserLogin(...)`
  - `Connect.HandleUserServerSwitchLogin(...)`
  - `Connect.RecheckUserLogins()`
- Migrated the traced GS callers in `Connect.cs` and `ThreadWithState.cs` to the new English entry points.
- Preserved all LS command strings such as `用户登陆`, `用户换线登陆`, and `复查用户登陆`, plus packet read/write offsets and payload bytes.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors after wrapper-recursion and protocol-boundary audit.

## Batch BP: session teardown and relog hand-off migration

- Continued immediately into the next login/session workflow batch after the passing build.
- Promoted `CharacterRelog(...)` and added `HandleExitGame(...)` as English session-teardown entry points in `Players`.
- Added `Connect.HandleUserKick(...)` and `Connect.HandleUserKickByUserId(...)` for LS-issued disconnect control.
- Migrated traced packet-dispatch and gameplay callers from `退回到人物列表(...)`, `退出(...)`, `用户踢出(...)`, and `用户踢出ID(...)` to the English entry points while keeping the Chinese implementations intact.
- Preserved client packet opcodes, packet lengths, `Converter.hexStringToByte(...)` payload templates, and LS text commands.
- Verification: GS `Debug|x86` build passed again with 134 warnings and 0 errors.

## Next Priority

- Continue the same protocol-safe workflow with the remaining login/session surface:
  - normalize `Connect.cs` and `Players.cs` wrappers around version verification, character list/create/delete/rename, and LS-issued account state sync
  - normalize the mirrored `loginServer` C# APIs in `World.cs`, `SockClient.cs`, `WGHandler.cs`, `Player.cs`, `Listener.cs`, `Form1.cs`, and `userlist.cs` so LS/GS workflow code stays bilingual-compatible at the implementation layer but English-oriented at the migrated call sites
  - keep all packet opcodes, payload strings, SQL, Lua exports, and command literals unchanged

## Batch BQ: loginServer login/session wrapper synchronization

- Mirrored the current GS login/session English API direction into the `loginServer` source without changing protocol command strings.
- Added English wrappers in `loginServer\World.cs` for:
  - `NotifyPortChanged(...)`
  - `NotifyPlayerServerSwitch(...)`
  - `CompletePlayerServerSwitch(...)`
  - `RegisterLoggedInPlayer(...)`
  - `LogoutPlayer(...)`
  - `TryKickPlayer(...)`
  - `MarkLoginKickPlayer(...)`
  - `KickPlayerOnServer(...)`
  - `RecheckUserLogins(...)`
- Added `WGHandler.HandleServerConnectionLogin(...)` and migrated the gateway handshake caller to it.
- Migrated traced `loginServer` callers in `Form1.cs`, `Listener.cs`, `Player.cs`, `SockClient.cs`, and `userlist.cs` onto the new English entry points while preserving all runtime command strings such as `服务器连接登陆`, `用户踢出`, and `踢出玩家ID`.
- Verification:
  - LoginServer `Debug|x86` build passed with `0 Error(s)` and `2 Warning(s)` in `Player.cs`
  - GS `Debug|x86` build still passed with `0 Error(s)` and `2 Warning(s)` from `System.Resources.Extensions` in the incremental build path

## Batch BR: loginServer dispatcher and query-path synchronization

- Continued the same LS/GS workflow by moving more `loginServer` runtime code onto English APIs instead of only adding dormant wrappers.
- Added and used English `World` helpers for:
  - `DisconnectServer(...)`
  - `QueryServer(...)`
  - `QueryPlayer(...)`
  - `QueryAccountPlayer(...)`
  - `UpdateAccountOfflineFlag(...)`
- Added `SockClient.HandleUserLogout(...)` and `SockClient.HandleServerConnectionLogin(...)` so LS dispatcher branches for logout and GS server-connect handshakes now flow through English methods.
- Migrated additional high-traffic `loginServer` callers in `SockClient.cs`, `Form1.cs`, `Player.cs`, and `userlist.cs` to the English query/kick/server helpers while preserving all text commands, switch cases, packet framing, and DB access.
- Verification:
  - LoginServer `Debug|x86` build passed with `0 Error(s)` and `2 Warning(s)` in `Player.cs`
  - GS `Debug|x86` build passed afterward with `0 Error(s)` and `2 Warning(s)` from `System.Resources.Extensions`

## Next Priority

- Keep expanding the same mirrored protocol-safe refactor on both sides:
  - GS: deepen character login/list/create/delete/rename and verification helper naming around the remaining compatibility implementations
  - LS: continue converting remaining session/admin/query callers in `userlist.cs`, `Form1.cs`, `Player.cs`, and `SockClient.cs` to the English `World` API surface
  - keep SQL, schema names, Lua exports, packet opcodes, packet payload templates, and LS/GS command literals unchanged
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BK: player couple-prompt migration

- Added overloaded `SendCouplePrompt(...)` bridges in `Players`.
- Migrated 128 direct couple-prompt callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BL: player couple-system state migration

- Added `UpdateCoupleSystem(...)` in `PlayersBes`.
- Migrated 16 direct player-side couple-state callers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BM: player couple request migration

- Added `HandleCoupleFlowerRequest(...)` and `SendCoupleRequest(...)` in `Players`.
- Migrated 2 direct couple-flow callers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BN: player wedding eligibility migration

- Added `CanApplyForCeremony(...)` and `CanEnterWeddingHall(...)` in `Players`.
- Migrated 4 direct wedding eligibility checks.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BO: player special consumable and crafting-skill migration

- Added English bridges for Changbai Pill, Mengpo Soup, crafting-technique deletion, crafting-skill deletion prompts, and crafting-skill learning.
- Migrated 6 direct callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BP: player pet HP/MP/SP synchronization migration

- Added `UpdatePetHealthManaSp()` in `Players`.
- Migrated 44 direct pet synchronization callers across GS source.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BQ: player pet action and summon migration

- Added English bridges for pet transformation, actions, summon, naming, prompts, and companion bonus updates.
- Migrated 21 direct callers in `Players.cs`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BR: player pet status cleanup migration

- Added `ClearPetStatusList()` and `ClearPetStatus()` in `Players`.
- Migrated 12 direct pet status cleanup callers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BS: player pet progression synchronization migration

- Added `UpdatePetExperienceAndTraining()`, `UpdatePetSkillsAndStatus()`, and `UpdatePetWeight()` in `Players`.
- Migrated 57 direct callers across the GS source, retaining Chinese implementations as compatibility targets.
- Audited all three bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BT: player combat metrics, pet prompt, and recharge ranking migration

- Added `CalculatePartyTotalAttackHealth()`, `CalculatePersonalAttackHealth()`, `SendPetLevelUpPrompt()`, and `UpdateRechargeRanking()` in `Players`.
- Migrated 9 direct callers across `Players`, `NpcClass`, and `灵兽类`.
- Audited all four bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BU: player guild-war workflow migration

- Added nine English bridges covering guild-war registration, cancellation, prompts, announcements, participation checks, and score updates.
- Migrated 35 direct callers across `Players`, `帮派战_血战`, and `帮派战_门战`.
- Audited all nine bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BV: player artifact equipment and countdown migration

- Added `CheckArtifactBattleStatusBonus()`, `CheckEquipmentEnhancementCount()`, `CheckRandomCape()`, `EndArtifactBattleCape()`, and `SendSystemCountdown()` in `Players`.
- Migrated 20 direct callers across `Players` and `帮派战_门战`.
- Audited all five bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BW: player guild administration and appearance migration

- Added eight English bridges for guild membership, creation, announcements, lookup, and player appearance changes.
- Migrated 16 direct callers in `Players`.
- Audited all eight bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BX: player guild identity and Earth Talisman data migration

- Added six English bridges for guild uniforms, badge operations, role assignment, and Earth Talisman data synchronization.
- Migrated 8 direct callers in `Players`; static `RxjhClass` APIs remain unchanged.
- Audited all six bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BY: player consumable state and talisman workflow migration

- Added eight English bridges for public, timed, personal, and additional-status consumables plus talisman opening.
- Migrated 26 direct callers in `Players`; the pre-existing Earth Talisman use bridge remains compatible.
- Audited all new bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch BZ: player crafting unlock and revival migration

- Added `UnlockCraftingSystem()`, `HandleCashCrafting()`, and `HandleDeathRevival()` in `Players`.
- Migrated 81 direct callers in `Players`.
- Audited all three bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CA: player core crafting workflow migration

- Added eleven English bridges for crafting packets, prompts, fees, randomization, material bonuses, and enhancement news.
- Migrated 617 direct callers across `Players` and `离线打架系统`; specialized `灵宠合成提示` and `炼金合成提示` APIs remain unchanged.
- Audited all eleven bridges and restored four accidental partial name replacements before build verification.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CB: player pet and alchemy crafting prompt migration

- Added `SendPetCraftingPrompt()` and `SendAlchemyCraftingPrompt()` in `Players`.
- Migrated 4 direct crafting-result callers in `Players`.
- Audited both bridges after the mechanical call-site update to prevent recursive wrappers.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CC: player standard store and security-code migration

- Added seven English bridges for standard-store entry/exit/closure and security-code handling.
- Migrated 46 direct callers across `Players` and `SendItem`; Yuan Bao personal-store APIs remain unchanged.
- Audited bridges for recursion and corrected the packet-entry overload dispatch before verification.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CD: player connection and robot-login migration

- Added four English bridges for connection login and robot account/character/store workflows.
- Migrated 5 direct callers across `Players` and `frmRobot` without altering log strings.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CE: player robot automation migration

- Added five English bridges for robot AFK, combat, auto-shopping, and store positioning.
- Migrated 8 direct callers across `Players`, `frmRobot`, and `World`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CF: player robot movement migration

- Added English bridges for robot shopping targets, movement, and movement-speed calculation.
- Migrated 5 direct callers in `Players`.
- Verification: GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CG: player trade transfer and validation migration

- Added English bridges for remote skill transfer, version validation, and server-switch validation.
- Migrated 3 packet-dispatch callers in `Players`; retained the pre-existing `CloseTradeWindow()` bridge after removing a duplicate declaration.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CH: player character-deletion workflow migration

- Added six English bridges for character-deletion packet handling, validation prompts, success feedback, and legacy deletion execution.
- Migrated 7 direct callers in `Players` without changing SQL commands or packet payloads.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CI: player character-creation packet migration

- Added `HandleCharacterCreation()` and migrated the character-creation dispatcher.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CJ: player rename and character-query packet migration

- Added four English bridges for rename talisman, character rename, existence check, and character-list requests.
- Migrated 6 packet dispatchers in `Players` without modifying SQL or packet payloads.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CK: player job-change and quest-item workflow migration

- Added nine English bridges for job-change weapons, outfit/equipment/alignment updates, and Spring Flower/Cute Chick quest items.
- Migrated 43 direct callers across `Players` and `MissionClass`.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CL: player title-medicine core migration

- Added `AddTitleMedicine()`, `ExtendTitleMedicine()`, and `GetTitleType()`.
- Migrated 66 direct callers in `Players`.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CM: guild-member observation and honor-control workflow

- Added `LoadGuildMembers()` and `HandleHonorUpdate()` for the guild-member cache and honor-update workflow.
- Migrated both entry callers while preserving SQL, member cache, online-member filtering, and broadcasts.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Batch CN: player state synchronization workflow

- Added ten English bridges for server time/scene, walk-run, pet count, timed/title items, martial merit, Battle God title, and server-switch configuration.
- Migrated direct callers across the GS source without modifying packet strings or payloads.
- Verification: wrapper audit passed; GS `Debug|x86` build passed with 134 warnings and 0 errors.

## Current Findings

1. Source scope:
   - Primary GS implementation scope: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`
   - Related GS project root: `D:\V24 cu\RxjhServer\RxjhServer`
   - Secondary LS project: `D:\V24 cu\loginServer\loginServer`
   - DB backups: `D:\V24 cu\DB\DB`
2. Both C# projects target `.NET Framework 4.6.1` (`net461`).
3. SQL Server service `MSSQLSERVER` is installed and running on this machine.
4. `RxjhServer.csproj` originally referenced external DLLs from a missing folder, but the project file has now been corrected to local workspace DLLs.
5. The codebase contains many direct SQL strings that reference Chinese table and column names.
6. The database artifacts are `.BAK` backups, not plain `.sql` schema scripts.
7. The six core databases have now been restored successfully into the local SQL Server instance under the runtime names expected by GS.

## Decision

### What we will rename

- C# class names
- C# file names
- C# method names
- C# property names
- C# field names
- C# enum names and enum members
- Delegate or helper type names when safe

### What we will not rename in phase 1

- SQL Server database names
- SQL table names
- SQL column names
- stored procedure names
- view names
- trigger names
- packet constants and packet layouts
- config section names and config keys
- text protocol commands between LS and GS
- user-facing game text unless explicitly requested later

### Comment strategy

We will add short comments only where logic is not obvious. Each comment should explain one of these:

- what the method does
- when it is called
- what external dependency it must match, such as DB schema, packet structure, or LS/GS protocol

## Answer to the Immediate Questions

### 1. Do we need to restore the DB into SQL Server?

Yes, for safe refactoring this should be treated as required.

Reason:

- Build success alone does not validate runtime SQL compatibility.
- This code references DB tables and columns directly in string SQL.
- Without a restored DB, we cannot verify whether SQL names, stored procedures, and expected schemas still match after refactoring.
- We also need to inspect the actual schema to identify names that must remain unchanged.

Minimum acceptable setup:

- Restore the relevant `.BAK` files to SQL Server.
- Verify that the applications can connect.
- Inspect table, column, and stored procedure names used by both LS and GS.

### 2. What should be prepared before implementation?

Required:

- SQL Server instance available and running
- Restored databases from the backup set
- Build tool able to compile `net461` Windows Forms projects
- Missing GS dependency DLLs restored to the expected path or the project file updated to correct paths
- A clean backup copy or snapshot of the current workspace

Recommended:

- Visual Studio 2022 with `.NET desktop development`
- .NET Framework 4.6.1 targeting/developer pack if build complains
- SQL Server Management Studio for schema inspection

## Execution Phases

## Governance Files

- Rules: `D:\V24 cu\rxjhserver-refactor-rules.md`
- Progress log: `D:\V24 cu\rxjhserver-progress-log.md`
- Change ledger: `D:\V24 cu\rxjhserver-change-ledger.md`
- DB dependency map: `D:\V24 cu\rxjhserver-db-dependency-map.md`

Every implementation batch must update all three governance files with exact file and line references where practical.

## Phase 0: Environment and Recovery Baseline

Objective:
Make sure we can restore, build, and recover before any rename.

Tasks:

1. Inventory required tools and dependencies.
2. Confirm SQL Server instance and login mode.
3. Restore DB backups or identify missing backup dependencies.
4. Locate the missing GS DLL references.
5. Build LS and GS without code changes if possible.
6. Record all baseline failures.

Tests:

- `sqlcmd` can connect to the local SQL Server instance
- databases can be listed after restore
- LS project build result recorded
- GS project build result recorded

Exit criteria:

- DB restored or restore blocker clearly identified
- dependency blocker list captured
- baseline build status captured

## Phase 1: Database Dependency Mapping

Objective:
Map every database dependency before renaming code.

Tasks:

1. Extract SQL strings from LS and GS source.
2. Group by database and object name.
3. Compare code references with restored DB schema.
4. Tag each identifier as:
   - safe to rename in C#
   - must remain as DB-facing string
   - requires wrapper or comment

Tests:

- Generate a reviewed list of tables, columns, and procedures referenced by code
- Spot-check a sample of high-risk modules against real schema

Exit criteria:

- a DB compatibility map exists

## Phase 2: Naming Convention Definition

Objective:
Define one consistent English naming style before any mass rename.

Rules:

- Use PascalCase for classes, methods, properties, enums
- Use `_camelCase` or `camelCase` only where existing code style already requires it
- Translate by meaning, not word-by-word pinyin
- Keep gameplay/domain terms consistent across LS and GS

Deliverables:

- translation glossary
- rename map for first batch

Tests:

- review for collisions and ambiguous meanings

Exit criteria:

- approved rename glossary for the first implementation batch

## Phase 3: Pilot Refactor Batch

Objective:
Refactor one small, representative batch safely.

Suggested initial batch:

- isolated model/helper classes
- low-risk utility types
- types with little or no DB coupling

Tasks:

1. Rename selected files and types.
2. Rename all cross-file references.
3. Add targeted comments.
4. Build affected projects.

Tests:

- LS build
- GS build
- no unresolved symbol errors from renamed items

Exit criteria:

- one successful pilot batch with verified build

## Phase 4: Core Refactor in Controlled Batches

Objective:
Refactor the rest of the codebase in small, testable groups.

Batch order:

1. standalone data/model classes
2. utility and helper classes
3. feature modules with low DB coupling
4. LS communication modules
5. GS communication modules
6. high-risk gameplay systems
7. WinForms admin/editor code

Rules:

- only one batch at a time
- build after every batch
- stop and fix before moving on
- do not mix DB schema renaming into these batches

Tests after each batch:

- project build
- grep for old identifiers to detect missed references
- targeted smoke checks where possible

Exit criteria:

- all selected code identifiers migrated to English without breaking compilation

## Phase 5: Runtime Validation

Objective:
Confirm that compile success still matches runtime behavior.

Smoke test targets:

1. LS startup
2. GS startup
3. DB connection
4. login flow
5. LS to GS handoff
6. one or two DB-backed features such as account lookup, player lookup, or announcement loading

Exit criteria:

- runtime checks pass or remaining failures are isolated and documented

## Implementation Rules

1. Never rename DB schema objects in phase 1.
2. Never rename strings that appear to be protocol commands without tracing both ends.
3. Prefer small batches with build verification over mass search-and-replace.
4. Every rename must be traceable in a mapping list.
5. If a translated English name is unclear, add a comment instead of forcing a risky rename.

## Immediate Next Steps

1. Verify local SQL connectivity with explicit instance connection.
2. Determine whether the DB backups can be restored on this machine.
3. Find or replace the missing GS dependency DLL path.
4. Attempt baseline builds for LS and GS.
5. Create the first DB dependency map from SQL strings.

## Status Log

- 2026-08-28: Initial plan created after scanning LS, GS, and DB backup locations.
- 2026-08-28: Confirmed SQL Server service is running locally.
- 2026-08-28: Confirmed both projects target `net461`.
- 2026-08-28: Identified missing GS dependency folder `新建文件夹 (3)`.
- 2026-08-28: Verified local SQL connectivity with `sqlcmd -S .`.
- 2026-08-28: Confirmed backup files exist for account, game, public, log, bbg, and web databases.
- 2026-08-28: Baseline `dotnet build` for both LS and GS failed before code changes due to WinForms resource build requirements:
  - `MSB3823`: `GenerateResourceUsePreserializedResources` must be set to `true`
  - `MSB3822`: `System.Resources.Extensions` assembly missing at runtime reference stage
- 2026-08-28: Confirmed Visual Studio 2022 `MSBuild.exe` is available locally.
- 2026-08-28: Updated `RxjhServer.csproj` so GS can build from the current workspace DLL locations and WinForms resource pipeline.
- 2026-08-28: Baseline GS build now passes with `MSBuild.exe /restore /p:Platform=x86`, with warnings only.
- 2026-08-28: Restored `rxjhaccount`, `PublicDB`, `rxjhgame`, `bbg`, `GameLog`, and `web` into the local SQL Server instance using `restore-rxjhserver-databases.sql`.
- 2026-08-28: Verified representative tables and procedures exist in the restored databases and documented the first DB compatibility map.

## Baseline Test Results

### SQL connectivity

- Result: passed
- Command: `sqlcmd -S . -Q "SELECT @@SERVERNAME AS ServerName, @@VERSION AS Version"`
- Outcome: local SQL Server 2017 instance responded successfully

### DB backup presence

- Result: passed
- Outcome: found backup sets for:
  - `24acc.BAK`
  - `24bbg.BAK`
  - `24game.BAK`
  - `24log.BAK`
  - `24pub.BAK`
  - `24web.BAK`
  - plus matching files under `Update\`

### loginServer baseline build

- Result: failed
- Cause:
  - WinForms resource build issue under current `dotnet` toolchain
  - not yet a source-code rename issue

### RxjhServer baseline build

- Result: passed with warnings after project-file build fixes
- Cause:
  - original `dotnet build` failure came from WinForms resource build settings
  - original DLL hint paths pointed to a missing folder, but local DLL references were corrected
  - current baseline `MSBuild.exe` build completes successfully with warnings only

### Database restore

- Result: passed
- Script: `D:\V24 cu\restore-rxjhserver-databases.sql`
- Outcome:
  - restored `rxjhaccount`
  - restored `PublicDB`
  - restored `rxjhgame`
  - restored `bbg`
  - restored `GameLog`
  - restored `web`

### Database dependency mapping

- Result: passed
- Artifact: `D:\V24 cu\rxjhserver-db-dependency-map.md`
- Outcome:
  - confirmed current GS config names match the restored SQL database names
  - confirmed multiple Chinese table, column, and procedure names remain runtime-critical
  - defined the first safe pilot boundary: translate C# wrappers around DB data without renaming SQL object names

## Refined Immediate Next Steps

1. Continue with low-risk GS DTO batches that only wrap verified DB tables.
2. Build GS after each rename batch.
3. Search for leftover old identifiers after each batch and distinguish business strings from missed symbol references.
4. Update governance files with exact line references for every renamed file and cross-file usage point.
5. Delay LS refactor batches until more GS pilot patterns are proven and logged.

## Pilot Batch Results

### Batch A: `装备首爆` DTO wrapper

- File rename:
  - `首爆.cs` -> `FirstDropRewardRecord.cs`
- Verified C# rename surface:
  - class `首爆` -> `FirstDropRewardRecord`
  - property `物品ID` -> `ItemId`
  - property `物品属性` -> `ItemAttribute`
  - property `FLD_奖励一..五` -> `Reward1..5`
- Runtime compatibility rule preserved:
  - SQL table `装备首爆` unchanged
  - SQL columns `物品ID`, `物品属性`, `奖励一`, `奖励二`, `奖励三`, `奖励四`, `奖励五` unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

## Batch CB: GS guild, talisman, and crafting flow

- Canonicalized 20 related guild, talisman, inventory, revive, and crafting-enhancement methods.
- Retained Chinese wrappers and preserved all protocol/data surfaces.
- Paired Debug|x86 builds passed; continue with the next 20+ batch.

## Mandatory documentation rule

- Every new or renamed English method must have a concise Vietnamese comment immediately above it.
- Compatibility wrappers must be labeled rõ ràng as `wrapper tương thích`.
- Future batches must audit comment presence together with recursion, overload, collision, caller, and build checks.

## Batch CC: GS party, mentor-task, and chat flow

- Canonicalized 22 related party transport/management, mentor-task, shout, emote, and chat methods.
- Retained Chinese wrappers and preserved all packet/protocol behavior.
- Paired Debug|x86 verification passed; continue with the next 20+ batch.

## Batch BY: GS gameplay helper migration, 21 methods

- Canonicalized party, gift, faction, medicine, equipment, honor, item, and skill-book helpers under English names.
- Retained Chinese wrappers and resolved symbol collisions without changing behavior.
- Paired Debug|x86 builds passed; future batches remain at 20+ methods.

## Batch BZ: GS task and reward migration, 20 methods

- Canonicalized task, reward, claim, seasonal, faction, and progression methods under English names.
- Retained Chinese compatibility wrappers and preserved all data/protocol surfaces.
- Paired Debug|x86 verification passed; continue with the next 20+ method batch.

## Batch CA: GS crafting, gathering, pet, and spirit-beast flow

- Canonicalized 20 related crafting, gathering, stealth, title, packet, spirit-beast, and pet methods.
- Preserved Chinese wrappers and resolved existing English symbol collisions explicitly.
- Paired Debug|x86 builds passed; continue with the next 20+ batch.

## Batch BQ: Canonical LS/GS session entrypoints

- English implementations are canonical across LoginServer `World` and GS `Connect` for session registration, queries, logout, kick, recheck, login, and hand-off.
- Chinese APIs remain compatibility wrappers; wire protocol and external exports remain unchanged.
- Paired Debug|x86 verification completed before continuing to the next batch.

## Batch BR: GS Players login/handoff canonicalization

- `CompleteConnectionLogin(...)` and `HandleServerSwitchAccountLogin(...)` now contain the canonical implementations.
- Chinese entrypoints remain compatibility wrappers and all LoginServer command literals remain unchanged.
- Paired Debug|x86 builds passed before continuing to character selection/relog paths.

## Batch BS: GS character hand-off and exit

- Canonicalized recheck, character server-switch login, and exit implementations under English names.
- Preserved Chinese compatibility wrappers and all client wire bytes/commands.
- Paired Debug|x86 verification passed; caller audit continues next.

## Batch BT: Cross-project caller audit

- Audited the synchronized LS/GS session entrypoints and migrated the last internal LoginServer query caller to English.
- Confirmed compatibility wrappers remain non-recursive and wire-facing names remain unchanged.
- Paired Debug|x86 build passed before the next expanded protocol-path batch.

## Batch BU: GS notification dispatcher

- Canonicalized the server-wide shout handler as `BroadcastServerShout(...)`.
- Preserved the Chinese entrypoint and all wire-facing message behavior.
- GS Debug|x86 verification passed; continue with remaining notification handlers.

## Batch BV: Remaining GS notification handlers

- Canonicalized six cross-server notification handlers under English names while retaining Chinese wrappers.
- Preserved all LoginServer command routing and message payload behavior.
- Paired Debug|x86 build passed; caller and protocol audit continues.

## Batch BW: LoginServer client authentication and server list

- Canonicalized four LoginServer packet handlers for credentials, version verification, server selection, and server-list request.
- Migrated the internal packet dispatcher while retaining Chinese compatibility wrappers.
- Preserved packet layout, offsets, SQL, and protocol behavior; paired builds passed.

## Batch BX: LoginServer line and region packet flow

- Extended English canonicalization through authentication, server selection, line packet, and region packet construction.
- Migrated internal callers and retained Chinese wrappers for compatibility.
- Preserved all packet layout and protocol data; paired builds passed.

### Batch W: inventory helper external call-site migration

- Files updated:
  - `GMGJ.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`
  - event and automation modules: `云挂机系统.cs`, `仙魔大战Class.cs`, `幸运玩家.cs`, `武林血战.cs`, `江湖小助手系统.cs`, `离线打架系统.cs`, `离线挂机系统.cs`, `讨伐战系统.cs`, `讨伐战队伍类.cs`
  - `Players.cs`
- Verified C# rename surface:
  - migrated safe external calls to `GetInventoryItem(...)`, `GetInventoryEmptySlot(...)`, and `GetInventoryEmptySlotPosition(...)`
  - migrated 473 matching inventory call sites in `Players.cs` to `GetInventoryItem(...)`, `GetInventoryItemPosition(...)`, `GetInventoryEmptySlot(...)`, `GetInventoryEmptySlotPosition(...)`, and `GetInventoryEmptySlotCount(...)`
- Runtime compatibility rule preserved:
  - English APIs invoke the original inventory implementations; Chinese wrappers remain available for legacy branches inside `Players.cs`
  - no item IDs, packet content, reward quantity, or empty-slot selection algorithm was changed
  - `开盒得到包裹空位(...)` remains unchanged because it is a distinct open-box-only implementation
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 existing warnings and 0 errors

### Batch X: item operation API and call-site migration

- Files updated:
  - `Players.cs`, `GMGJ.cs`, `ItemInfo.cs`, `MissionClass.cs`, `NpcClass.cs`, `PlayersBes.cs`, `RWSXB.cs`, `SendItem.cs`, `Wedding.cs`, `World.cs`
  - event modules: `仙魔大战Class.cs`, `幸运玩家.cs`, `武林血战.cs`, `讨伐战系统.cs`, `讨伐战队伍类.cs`
- Verified C# rename surface:
  - added `RemoveItem(...)`, `AddItem(...)`, and two `AddItemWithAttributes(...)` overloads in `Players.cs`
  - migrated 640 direct call sites from the corresponding Chinese operations
- Runtime compatibility rule preserved:
  - original Chinese method implementations remain available as wrappers for legacy C# and Lua paths
  - item IDs, global item IDs, quantities, positions, and attribute payloads are forwarded unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch Y: character-class transition migration

- Files updated:
  - `Players.cs`, `ScriptClass.cs`, `MissionClass.cs`
- Verified C# rename surface:
  - added `ChangeCharacterClass(...)` bridge APIs and migrated 51 direct transition calls
- Runtime compatibility rule preserved:
  - original `人物转职业(...)` methods remain as wrappers
  - alignment and job-level inputs are forwarded unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch Z: central player update migration

- Files updated:
  - `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, and 23 linked gameplay, event, status, and team modules
- Verified C# rename surface:
  - added `UpdateExperienceAndTraining(...)`, `UpdateMoneyAndWeight(...)`, and `UpdateSkillsAndStatus(...)`
  - migrated 1,273 direct C# call sites
- Runtime compatibility rule preserved:
  - original Chinese implementations retain all player data mutation and packet-generation behavior
  - Lua-exported names remain unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch AA: skill-learning migration

- Files updated:
  - `Players.cs`, `PlayersBes.cs`, `ScriptClass.cs`, `MissionClass.cs`
- Verified C# rename surface:
  - added `LearnSkill(...)` bridge APIs and migrated 119 direct skill-learning calls
- Runtime compatibility rule preserved:
  - original `学习技能(...)` implementations remain as wrappers
  - skill type and skill index inputs are forwarded unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch AB: character calculation migration

- Files updated:
  - `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `GMGJ.cs`, `LoaiTrangThaiThem.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`, `World.cs`
- Verified C# rename surface:
  - added `CalculateCharacterEquipmentData(...)`, `CalculateCharacterBaseData(...)`, and `CalculateCharacterBaseData3(...)`
  - migrated 162 direct C# call sites
- Runtime compatibility rule preserved:
  - original calculation implementations keep all stat formula and packet behavior unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch AC: equipped-item initialization migration

- Files updated:
  - `PlayersBes.cs`, `ScriptClass.cs`, `Players.cs`, `MissionClass.cs`, `NpcClass.cs`, `RWSXB.cs`, `SendItem.cs`
- Verified C# rename surface:
  - added `InitializeEquippedItems(...)` bridge APIs and migrated 59 direct C# call sites
- Runtime compatibility rule preserved:
  - original Chinese initialization methods retain their inventory/equipment reconstruction behavior
  - Lua-visible function names remain unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with 134 warnings and 0 errors

### Batch B: `装备洗髓` DTO wrapper

- File rename:
  - `装备洗髓.cs` -> `EquipmentAttributeRerollRule.cs`
- Verified C# rename surface:
  - class `装备洗髓` -> `EquipmentAttributeRerollRule`
  - property `装备ID` -> `EquipmentId`
  - property `类型` -> `Type`
  - property `模式` -> `Mode`
  - property `属性一最小/最大` -> `Attribute1Min/Attribute1Max`
  - property `属性二最小/最大` -> `Attribute2Min/Attribute2Max`
  - property `属性三最小/最大` -> `Attribute3Min/Attribute3Max`
  - property `属性四最小/最大` -> `Attribute4Min/Attribute4Max`
- Runtime compatibility rule preserved:
  - SQL table `TBL_装备洗髓` unchanged
  - SQL columns `装备ID`, `类型`, `属性一最小`, `属性一最大`, `属性二最小`, `属性二最大`, `属性三最小`, `属性三最大`, `属性四最小`, `属性四最大`, `模式` unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch C: `英雄职业武器` DTO wrapper

- File rename:
  - `英雄职业武器.cs` -> `HeroClassWeaponRule.cs`
- Verified C# rename surface:
  - class `英雄职业武器` -> `HeroClassWeaponRule`
  - property `装备ID` -> `EquipmentId`
  - property `职业` -> `Job`
  - property `几转` -> `JobStage`
- Runtime compatibility rule preserved:
  - SQL table `TBL_英雄职业武器` unchanged
  - SQL columns `装备ID`, `职业`, `几转` unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch D: `累计充值礼包` DTO wrapper

- File rename:
  - `累计充值礼包.cs` -> `CumulativeRechargeRewardTier.cs`
- Verified C# rename surface:
  - class `累计充值礼包` -> `CumulativeRechargeRewardTier`
  - property `累计最小` -> `MinimumRecharge`
  - property `累计最大` -> `MaximumRecharge`
  - property `礼包编号` -> `RewardPackageId`
  - property `档次` -> `Tier`
  - property `攻击` -> `Attack`
  - property `防御` -> `Defense`
  - property `血量` -> `Health`
  - property `战斗力` -> `CombatPower`
  - property `颜色` -> `MessageColor`
  - property `自定开头内容` -> `CustomPrefix`
  - property `上线提示` -> `LoginMessage`
  - helper `查称号名字` -> `GetTitleName`
- Runtime compatibility rule preserved:
  - SQL table `累计充值称号` unchanged
  - SQL columns `累计最小`, `累计最大`, `礼包编号`, `档次`, `攻击`, `防御`, `血量`, `上线提示`, `上线提示颜色`, `自定开头内容`, `对人战斗力` unchanged
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch E: level and PVP reward DTO wrappers

- File renames:
  - `等级奖励类.cs` -> `LevelRewardTier.cs`
  - `假人等级奖励.cs` -> `BotLevelRewardTier.cs`
  - `比武泡点奖励.cs` -> `ArenaPointRewardTier.cs`
  - `大乱斗奖励.cs` -> `BattleRoyaleRewardTier.cs`
- Verified C# rename surface:
  - class `等级奖励类` -> `LevelRewardTier`
  - property `等级` -> `Level`
  - property `档次` -> `Tier`
  - property `武勋` -> `MartialHonor`
  - property `元宝` -> `Ingot`
  - property `金钱` -> `Money`
  - property `套装` -> `EquipmentSetId`
  - property `单件物品` -> `SingleItem`
  - class `假人等级奖励` -> `BotLevelRewardTier`
  - class `比武泡点奖励` -> `ArenaPointRewardTier`
  - property `排名` -> `Ranking`
  - property `名次` -> `Placement`
  - property `钻石` -> `Diamond`
  - class `大乱斗奖励` -> `BattleRoyaleRewardTier`
- Runtime compatibility rule preserved:
  - SQL tables `等级奖励`, `假人等级奖励`, `比武泡点奖励`, `大乱斗奖励` unchanged
  - SQL columns `级别`, `档次`, `武勋`, `元宝`, `钻石`, `套装ID`, `金钱`, `单件物品`, `排名`, `名次` unchanged
- Cross-file update coverage:
  - updated `World.cs` loaders and dictionaries
  - updated `Players.cs` reward grant paths
  - updated `PlayersBes.cs` level-up reward trigger checks
- Verification:
  - first build exposed 2 missed symbol references in `PlayersBes.cs`
  - second `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch F: `道具组合` helper wrapper

- File rename:
  - `道具组合类.cs` -> `ItemCombinationRule.cs`
- Verified C# rename surface:
  - class `道具组合类` -> `ItemCombinationRule`
  - field `物品ID` -> `ItemId`
  - field `FLD_NID` -> `NpcId`
  - field `物品名` -> `ItemName`
  - field `需要物品` -> `RequiredItems`
  - helper `Getwp` -> `GetByNpcId`
- Runtime compatibility rule preserved:
  - SQL table `道具组合` unchanged
  - SQL columns `物品ID`, `FLD_NID`, `物品名`, `需要物品` unchanged
- Cross-file update coverage:
  - updated `World.cs` dictionary/list types and loader wiring
  - updated `Players.cs` combination lookup and required-item iteration
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch G: crafting and alchemy required-item helpers

- File renames:
  - `制作需要物品类.cs` -> `CraftingRequiredItem.cs`
  - `制药需要物品类.cs` -> `AlchemyRequiredItem.cs`
- Verified C# rename surface:
  - class `制作需要物品类` -> `CraftingRequiredItem`
  - field `Id` -> `ItemId`
  - field `number` -> `Quantity`
  - class `制药需要物品类` -> `AlchemyRequiredItem`
  - field `Id` -> `ItemId`
  - field `number` -> `Quantity`
- Runtime compatibility rule preserved:
  - SQL recipe tables unchanged
  - serialized required-item payload semantics unchanged
- Cross-file update coverage:
  - updated `CraftingItemRecipe.cs` and `AlchemyItemRecipe.cs`
  - updated `World.cs` loaders for recipe payload materialization
  - updated `Players.cs` crafting and alchemy consumption logic
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch H: quest item DTO wrappers

- File renames:
  - `任务获得物品类.cs` -> `QuestRewardItem.cs`
  - `任务需要物品类.cs` -> `QuestRequiredItem.cs`
  - `阶段奖励物品类.cs` -> `StageRewardItem.cs`
  - `阶段需要物品类.cs` -> `StageRequiredItem.cs`
- Verified C# rename surface:
  - class `任务获得物品类` -> `QuestRewardItem`
  - property `物品ID` -> `ItemId`
  - property `物品数量` -> `ItemQuantity`
  - property `是否绑定` -> `IsBound`
  - property `奖励类型` -> `RewardType`
  - property `时间` -> `Duration`
  - class `任务需要物品类` -> `QuestRequiredItem`
  - property `物品ID` -> `ItemId`
  - property `物品数量` -> `ItemQuantity`
  - property `NPCPID` -> `NpcPid`
  - property `难度` -> `Difficulty`
  - class `阶段奖励物品类` -> `StageRewardItem`
  - property `物品ID` -> `ItemId`
  - property `物品数量` -> `ItemQuantity`
  - class `阶段需要物品类` -> `StageRequiredItem`
  - property `怪物ID` -> `MonsterId`
  - property `物品ID` -> `ItemId`
  - property `物品总数` -> `TotalItemCount`
  - property `实际需要数量` -> `RequiredQuantity`
- Runtime compatibility rule preserved:
  - SQL quest/stage tables and payload column names remain unchanged
  - runtime parsing still reads the original quest item payload order from DB strings
- Cross-file update coverage:
  - updated `任务阶段类.cs` collection typing
  - updated `World.cs` quest-stage loaders
  - updated `Players.cs` quest requirement checks and reward grant path
  - updated `NpcClass.cs` NPC quest drop/check path
- Verification:
  - first build exposed 2 missed symbol references in `Players.cs`
  - second `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch I: quest definition wrapper rename

- File rename:
  - `LoaiNhiemVu.cs` -> `QuestDefinition.cs`
- Verified C# rename surface:
  - class `LoaiNhiemVu` -> `QuestDefinition`
  - constructor `LoaiNhiemVu(...)` -> `QuestDefinition(...)`
  - static helper return type `LoaiNhiemVu GetRW(...)` -> `QuestDefinition GetRW(...)`
- Runtime compatibility rule preserved:
  - quest packet field layout in `任务_byte` unchanged
  - SQL mission table/column names and quest-stage payload parsing unchanged
- Cross-file update coverage:
  - updated `World.cs` global quest dictionary typing and quest loader construction
  - updated `Players.cs`, `PlayersBes.cs`, `NpcClass.cs`, and `MissionClass.cs` to the translated quest wrapper type
  - preserved all existing quest property names for this batch to keep the refactor surface small
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch J: quest definition core property rename

- File update:
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - property `RwID` -> `QuestId`
  - property `任务名` -> `QuestName`
  - property `任务等级` -> `RequiredLevel`
  - property `任务正邪` -> `AlignmentRequirement`
- Runtime compatibility rule preserved:
  - quest packet field layout in `任务_byte` unchanged
  - SQL mission table columns `FLD_PID`, `FLD_NAME`, `FLD_LEVEL`, `FLD_ZX` unchanged
- Cross-file update coverage:
  - updated `World.cs` mission loader assignments and quest dictionary keying
  - updated `Players.cs` mission acceptance checks to the translated property names
  - preserved the remaining quest properties for later small batches
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch K: quest definition stage and daily flags

- File update:
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - property `任务阶段数量` -> `StageCount`
  - property `任务阶段` -> `Stages`
  - property `是否账号每日` -> `IsAccountDaily`
  - property `是否组队获得` -> `IsPartyRewardEnabled`
- Runtime compatibility rule preserved:
  - quest packet field layout in `任务_byte` unchanged
  - SQL mission table columns `FLD_ZHMR` and `FLD_ZDHD` unchanged
  - quest-stage materialization order remains unchanged
- Cross-file update coverage:
  - updated `World.cs` mission loader flags and quest-stage list assignment
  - updated `Players.cs` daily-quest checks, stage traversal, and stage-count completion checks
  - updated `NpcClass.cs` party reward gate check
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch L: quest definition NPC and requirement properties

- File update:
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - property `职业` -> `JobId`
  - property `Npc坐标` -> `NpcCoordinates`
  - property `NPCNAME` -> `NpcName`
  - property `ZJPID` -> `RequiredStatusItemId`
  - property `WPPID` -> `RequiredItemId`
  - property `WPSL` -> `RequiredItemQuantity`
- Runtime compatibility rule preserved:
  - quest packet field layout in `任务_byte` unchanged
  - SQL mission table columns `FLD_JOB`, `FLD_NPCNAME`, `FLD_MAP`, `FLD_X`, `FLD_Y`, `FLD_ZJPID`, `FLD_WPPID`, and `FLD_WPSL` unchanged
- Cross-file update coverage:
  - updated `World.cs` mission loader assignments for NPC metadata and required-item gates
  - updated `Players.cs` special requirement checks and item-gate prompts to the translated property names
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch M: quest definition NPC id and quest mode flags

- File update:
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - property `NpcID` -> `NpcId`
  - property `任务开关` -> `QuestSwitch`
  - property `任务类型` -> `QuestType`
- Runtime compatibility rule preserved:
  - quest packet field layout in `任务_byte` unchanged
  - SQL mission table columns `FLD_NPCID`, `FLD_ON`, and `FLD_TYPE` unchanged
- Cross-file update coverage:
  - updated `World.cs` mission loader assignments for `NpcId`, `QuestSwitch`, and `QuestType`
  - updated `Players.cs` quest acceptance and completion logic to use `QuestType`
  - intentionally left packet-backed properties `任务ID` and `任务阶段ID` unchanged for a later isolated batch
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch N: quest runtime state packet properties

- File update:
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - property `任务_byte` -> `QuestStateBytes`
  - property `任务ID` -> `ActiveQuestId`
  - property `任务阶段ID` -> `ActiveStageId`
- Runtime compatibility rule preserved:
  - quest state still occupies the same first 4 bytes inside the 30-byte quest packet
  - packet offsets `0..1` for active quest id and `2..3` for active stage id remain unchanged
- Cross-file update coverage:
  - updated `MissionClass.cs` quest-state creation and stage updates
  - updated `Players.cs`, `PlayersBes.cs`, and `NpcClass.cs` active-quest lookup, persistence, and serialization paths
  - preserved `QuestId` as the separate quest-definition identity property
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch O: quest stage NPC property consistency

- File update:
  - `QuestStage.cs`
- Verified C# rename surface:
  - property `NpcID` -> `NpcId`
- Runtime compatibility rule preserved:
  - stage loader still reads SQL column `NpcID` unchanged
  - quest hand-in validation still compares the same runtime NPC id
- Cross-file update coverage:
  - updated `World.cs` stage loader assignment
  - updated `Players.cs` quest hand-in NPC validation
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch P: quest stage collection and lookup naming cleanup

- File updates:
  - `QuestStage.cs`
  - `QuestDefinition.cs`
- Verified C# rename surface:
  - `QuestStage.任务需要物品` -> `RequiredItems`
  - `QuestStage.任务获得物品` -> `RewardItems`
  - `QuestStage.阶段ID` -> `StageId`
  - `QuestDefinition.GetRW(...)` -> `GetByQuestId(...)`
  - `QuestDefinition.GetRWJD(...)` -> `GetStageById(...)`
- Runtime compatibility rule preserved:
  - SQL stage columns `任务阶段ID`, `NpcID`, `FLD_NEED_ITEM`, and `FLD_GET_ITEM` unchanged
  - quest stage payload parsing order remains unchanged
- Cross-file update coverage:
  - updated `World.cs` stage loader materialization
  - updated `Players.cs` quest hand-in validation, reward delivery, and cleanup paths
  - updated `NpcClass.cs` NPC quest drop path
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch Q: player and script quest helper English entrypoints

- File updates:
  - `Players.cs`
  - `ScriptClass.cs`
- Verified C# rename surface:
  - `Get任务阶段(...)` -> `GetQuestStage(...)`
  - `任务提示数据发送(...)` -> `SendQuestPrompt(...)`
  - `设置任务数据(...)` -> `SetQuestData(...)`
  - `设置任务数据_DATA(...)` -> `SetQuestDataData(...)`
- Runtime compatibility rule preserved:
  - quest packet ids and stage ids sent to opcode `33792` remain unchanged
  - existing script-facing Chinese method names are kept as compatibility wrappers for incremental migration
- Cross-file update coverage:
  - updated `Players.cs` core quest helper implementations to English parameter names and entrypoints
  - updated `ScriptClass.cs` to call the new English helpers
  - updated the primary quest dialogue branch in `Players.cs` to exercise the new helper names directly
- Verification:
  - first build failed with unresolved old helper calls across legacy branches
  - added compatibility wrappers and preserved the English implementations as the primary entrypoints
  - follow-up `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch R: incremental player quest call-site migration

- File update:
  - `Players.cs`
- Verified C# rename surface:
  - migrated the next contiguous quest/event call-site block from `任务提示数据发送(...)` to `SendQuestPrompt(...)`
  - introduced `SetCutePetQuestState(...)` as the English alias for `呆萌设置任务(...)`
- Runtime compatibility rule preserved:
  - opcode `33792` payload structure remains unchanged because all migrated call sites still route through the same helper implementation
  - the original `呆萌设置任务(...)` method name remains as a compatibility wrapper for any untouched legacy branches
- Cross-file update coverage:
  - updated the line-switch quest flow
  - updated the helper/reward event flows for assistant, exchange, and spring-pet quest handlers
  - left the remaining legacy call sites for later isolated batches so each build stays low-risk
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch S: contiguous spring-event and cute-pet call-site migration

- File update:
  - `Players.cs`
- Verified C# rename surface:
  - migrated the next contiguous quest/event call-site block from `任务提示数据发送(...)` to `SendQuestPrompt(...)`
  - replaced additional in-file `呆萌设置任务(...)` usages with `SetCutePetQuestState(...)`
- Runtime compatibility rule preserved:
  - all migrated branches still send the same quest prompt packet through the same shared helper
  - the Chinese compatibility wrapper remains available for untouched branches and external callers
- Cross-file update coverage:
  - updated the remaining spring-flower upgrade handlers in this region
  - updated the cute-chicken event handlers in the same contiguous block
  - kept scope limited to one file so validation stays deterministic
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch T: quest reward and exchange helper call-site migration

- File update:
  - `Players.cs`
- Verified C# rename surface:
  - migrated the next contiguous block of reward, exchange, daily, and currency task handlers from `任务提示数据发送(...)` to `SendQuestPrompt(...)`
- Runtime compatibility rule preserved:
  - all updated branches still route through the same quest prompt helper, so opcode and payload layout remain unchanged
  - untouched `设置任务数据_DATA(...)` call sites were intentionally deferred to the next isolated batch
- Cross-file update coverage:
  - updated hero-weapon reward flow
  - updated seal-box exchange and faction-reputation exchange flows
  - updated daily reward and martial-currency exchange handlers
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch U: mentor quest and quest-state helper call-site migration

- File update:
  - `Players.cs`
- Verified C# rename surface:
  - migrated the remaining traced mentor-quest handler block from `任务提示数据发送(...)` to `SendQuestPrompt(...)`
  - migrated the traced `设置任务数据_DATA(...)` call sites in that block to `SetQuestDataData(...)`
  - migrated the remaining traced quest-state prompt calls inside `SetQuestDataData(...)` to `SendQuestPrompt(...)`
- Runtime compatibility rule preserved:
  - compatibility wrappers were intentionally retained for any untouched legacy callers
  - quest state mutation and prompt packet layouts remain unchanged
- Cross-file update coverage:
  - updated `师徒任务2..5` in `Players.cs`
  - updated the traced pet-transfer and quest-completion prompt calls inside `SetQuestDataData(...)`
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch V: script reflection surface English alignment

- File update:
  - `ScriptClass.cs`
- Verified C# rename surface:
  - aligned the script reflection backing names to `_GetQuestStage`, `_SendQuestPrompt`, and `_SetQuestData`
  - updated script API bootstrap calls to `GetQuestStage(...)`, `SendQuestPrompt(...)`, and `SetQuestData(...)`
  - updated Lua API registration to resolve the English helper names while preserving the existing exported Lua function names
- Runtime compatibility rule preserved:
  - exported Lua function names such as `SendMissionMsg`, `AddQuest`, `AddMission`, and `GetQuestLevel` remain unchanged
  - Chinese wrapper methods remain available for backward compatibility
- Cross-file update coverage:
  - `ScriptClass.cs` only
- Verification:
  - `MSBuild.exe /restore /t:Build /p:Configuration=Debug /p:Platform=x86` passed with warnings only

### Batch W: GS character lifecycle and status documentation alignment

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business-purpose comments to 20 English methods covering character existence/list, relog/exit, server time and scene, movement mode, pet count, title medicines, timed items, title activation, server-switch configuration, guild members, title type, and honor update
- Safety:
  - no Chinese compatibility wrapper, SQL/schema, packet payload, opcode, offset, or Lua export was changed
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AS: connection/session English API documentation alignment

- File update:
  - `RxjhServer\Connect.cs`
  - `loginServer\WGSockClient.cs`
- Scope:
  - added Vietnamese business comments to 20 English connection and session methods.
- Safety:
  - documentation-only; socket framing, packet payloads/opcodes, SQL/schema, wrappers, and Lua exports unchanged.
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 2 existing warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AT: synchronized kick, session lookup, and hand-off canonicalization

- File update:
  - `loginServer\World.cs`, `loginServer\Player.cs`, `loginServer\SockClient.cs`
  - `RxjhServer\Connect.cs`, `RxjhServer\World.cs`
- Scope:
  - completed a 20-method related batch across kick, session lookup, restricted-user routing, server-switch hand-off, broadcast, and party registration APIs
- Safety:
  - English implementations are canonical; Chinese entry points are one-way compatibility wrappers where applicable; command strings, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged
- Verification:
  - paired LoginServer and GS Debug|x86 builds passed with 0 errors
  - LoginServer 2 existing warnings; GS 134 existing warnings

### Batch AU: socket teardown and connection callback documentation

- File update:
  - `loginServer\ATSockClient.cs`, `BbdServer.cs`, `BbcServer.cs`, `AtServerConnect.cs`, `Listener.cs`, `NetState.cs`
- Scope:
  - added Vietnamese business comments to 20 English socket lifecycle, callback, send, and connection-state methods
- Safety:
  - documentation-only; socket API, framing, payloads/opcodes, SQL/schema, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 2 existing warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings in incremental build

### Batch AV: LoginServer AT attack-handler English canonicalization

- File update:
  - `loginServer\ATPlayerHandler.cs`
- Scope:
  - canonicalized 10 AT physical/magic attack handlers and retained 10 Chinese delegate compatibility wrappers; packet dispatch callers remain compatible
- Safety:
  - packet offsets, payload bytes, timing behavior, delegate signatures, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 2 existing warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings

### Batch AW: GS player lookup and global broadcast canonicalization

- File update:
  - `RxjhServer\World.cs`
- Scope:
  - canonicalized 10 related lookup and global-notice implementations, including player lookup, system, rose, PK, drop, box, and map-PK broadcasts; retained Chinese compatibility wrappers
- Safety:
  - message text, packet behavior, overloads, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AX: GS event startup English canonicalization

- File update:
  - `RxjhServer\World.cs`
- Scope:
  - canonicalized 10 event startup methods for outdoor boss, Nan Lin Zhong Li, faction war, martial battle, random boss, extreme tournament, point tournament, battle royale, faction battle, and immortal-demon war; retained 10 Chinese compatibility wrappers
- Safety:
  - event logic, timer behavior, protocol strings, packet payloads, SQL/schema, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AQ: LoginServer TCP transport and thread-safe collection documentation

- File update:
  - `loginServer\TcpServer.cs`
  - `loginServer\ThreadSafeDictionary.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 existing English methods covering native connection lifecycle, address inspection, pending data, and synchronized dictionary operations
- Safety:
  - comment-only change; TCP framing, public signatures, locking behavior, protocol payloads, SQL/schema, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 2 existing warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings in this incremental build

### Batch AR: LoginServer/GS session and inter-server message canonicalization

- File update:
  - `loginServer\World.cs`, `loginServer\Form1.cs`, `loginServer\SockClient.cs`
  - `RxjhServer\World.cs`, `RxjhServer\Form1.cs`
- Scope:
  - canonicalized 20 related session/message/party methods across LoginServer and GS, including server shout, voice, faction, alliance, activity routing, and party registration; retained Chinese compatibility wrappers
- Safety:
  - caller routing moved to English names; protocol command strings, packet payloads, packet offsets, SQL/schema, overload behavior, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AT: LoginServer TCP native and thread-safe collection documentation

- File update:
  - `loginServer\TcpServer.cs`
  - `loginServer\ThreadSafeDictionary.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English native TCP callback/address/serialization and thread-safe collection methods
- Safety:
  - socket callbacks, API signatures, framing, payloads, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and existing warnings only

### Batch X: LoginServer authentication and session documentation alignment

- File update:
  - `loginServer\Player.cs`
  - `loginServer\World.cs`
- Scope:
  - added mandatory Vietnamese purpose comments to 22 English methods covering client authentication, server-list packet building, online-session registration, logout/query, kick, disconnect, server lookup, and hand-off state
- Safety:
  - Chinese compatibility wrappers remain; packet layout, opcodes, offsets, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings

### Batch Y: LoginServer session and hand-off canonical caller migration

- File update:
  - `loginServer\World.cs`
  - `loginServer\SockClient.cs`
- Scope:
  - moved `CompletePlayerServerSwitch` and `QueryServer` implementations to English canonical methods
  - migrated internal kick, disconnect, and hand-off callers to English names
  - labeled the affected Chinese methods as `wrapper tương thích`
- Safety:
  - wire command strings such as `用户踢出|...` and `复查用户登陆` were preserved; SQL/schema and packet surfaces unchanged
- Verification:
  - canonical recursion checks passed; protocol-string audit passed
  - LoginServer Debug|x86 passed with 0 errors and 2 existing warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings

### Batch Z: GS LoginServer command dispatcher canonical caller migration

- File update:
  - `RxjhServer\Connect.cs`
- Scope:
  - migrated six internal notification dispatch callers to English canonical methods
  - documented the auth, hand-off, broadcast, and kick English methods and labeled touched Chinese entry points as `wrapper tương thích`
- Safety:
  - command case strings and outgoing protocol strings remain unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AA: GS trade, shop, warehouse, and item caller migration

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - migrated 14 internal callers for trade packets, buy/sell packets, warehouse operations, warehouse initialization, and item quantity changes to English canonical methods
  - added Vietnamese business comments to the related English methods
- Safety:
  - overload signatures, packet payload/opcodes/offsets, SQL/schema, Chinese wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AB: GS pet and guild-war English documentation alignment

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods covering pet bonuses, guild-war state, guild lifecycle, and hair customization
- Safety:
  - no method signatures, overloads, packet payloads/opcodes/offsets, SQL/schema, protocol strings, wrappers, or Lua exports changed
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AC: LoginServer framed transport canonicalization

- File update:
  - `loginServer\SockClient.cs`
- Scope:
  - renamed the framed LS-GS transport implementation to `SendFramedPacket`
  - migrated `Sendd` to the English implementation and retained `发送` as a labeled compatibility wrapper
- Safety:
  - `CC 99` header, length field, encoding, command strings, packet payload, SQL/schema, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 2 existing warnings

### Follow-up AD: GS timed-item effect canonical implementation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved the shared timed-item effect implementation to `ApplyTimedItemEffect` and kept `HieuQuaMoiCuaThuoc` as a `wrapper tương thích`
- Note:
  - this is a focused follow-up for a high-fanout method, not counted as the next 20-method batch
- Verification:
  - paired Debug|x86 builds passed with 0 errors; existing warnings only

### Batch AE: GS title medicine canonical implementations

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved `新增称号药品` and `增称号药品` implementations to `AddTitleMedicine` and `ExtendTitleMedicine`
  - aligned local variables and parameters to English; retained labeled Chinese compatibility wrappers
- Safety:
  - title item IDs, duration semantics, effect opcode, packet fields, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AF: GS store, security, connection, and robot English documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods covering store access, security validation, client connection, and robot automation
- Safety:
  - method logic, packet surfaces, SQL/schema, protocol strings, compatibility wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Follow-up AG: GS status helper canonicalization

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved walk/run status and pet-count implementations behind `CheckWalkRunMode` and `SendPetCount`; retained Chinese compatibility wrappers
- Verification:
  - paired Debug|x86 builds passed with 0 errors; existing warnings only

### Follow-up AI: GS title-type packet canonicalization

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved title-type packet construction behind English `GetTitleTypeCore`; public `GetTitleType` uses the English core and `获取称号类型` remains a `wrapper tương thích`
- Safety:
  - item IDs, state values, opcode `17153`, field order, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - paired Debug|x86 builds passed with 0 errors; existing warnings only

### Follow-up AL: GS server-time and scene canonical implementation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved time/scene packet construction into English `UpdateServerTimeAndSceneCore`; `更新服务器时间和场景` remains a labeled compatibility wrapper
- Safety:
  - world-time values, scene flags, packet offsets, payload, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - paired Debug|x86 builds passed with 0 errors; existing warnings only

### Batch AK: GS honor-update canonical implementation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved honor packet processing into English `HandleHonorUpdateCore`; `HandleHonorUpdate` routes to it and `更新荣誉` remains a `wrapper tương thích`
- Safety:
  - packet offsets, honor state mutation, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - paired Debug|x86 builds passed with 0 errors; existing warnings only

### Batch AJ: GS title lifecycle canonical implementations

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - moved title-item restoration and martial-merit application behind English cores `SetTitleItemsCore` and `SetMartialMeritItemCore`
  - retained `set称号物品` and `Set武勋物品` as labeled compatibility wrappers
- Safety:
  - title item state, effect calls, packet fields, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors
  - GS Debug|x86 passed with 0 errors and existing warnings only

### Batch AH: LoginServer connection and queue documentation alignment

- File update:
  - `loginServer\SockClient.cs`
  - `loginServer\WGHandler.cs`
  - `loginServer\World.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English connection, framing, gateway, configuration, queue, and account-query methods
- Safety:
  - framing, command strings, packet payloads, SQL/schema, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors
  - GS Debug|x86 passed with 0 errors and existing warnings only

### Batch AM: GS skill, combat, emote, and pet-crafting documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods covering trade close, remote skill transfer, validation, character deletion, trade completion, medicine, recycling, stats, skills, emotes, PvP, death, class, glow, class skills, and pet/alchemy prompts
- Safety:
  - method logic, signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AN: GS character lifecycle and job-change documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods for character deletion, creation, rename, job change, quest rewards, trade closure, and validation
- Safety:
  - method logic, signatures, packet payloads/opcodes, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch BA: GS reward, ranking, event, and data-loader canonicalization

- File update: `RxjhServer\World.cs`
- Scope: canonicalized 20 related reward/ranking/event/data-loader methods and retained Chinese compatibility wrappers.
- Safety: SQL text, packet hex/payload/offsets, timers, event behavior, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Batch AZ: GS reward, ranking, and event helper canonicalization

- File update: `RxjhServer\World.cs`
- Scope: canonicalized 10 reward/ranking/event helper implementations and retained 10 Chinese compatibility wrappers.
- Safety: SQL text, packet hex/payload/offsets, event behavior, overloads, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Batch AY: GS extended event startup English canonicalization

- File update: `RxjhServer\World.cs`
- Scope: canonicalized 10 event startup methods and retained Chinese compatibility wrappers.
- Safety: event state, timers, protocol strings, packet payloads, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 134 existing warnings.

### Batch AP: GS party, rose, faction, medicine, equipment, and skill-item documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 21 English methods covering party search/join, rose gifts, faction actions, medicine checks, training movement, auxiliary equipment, honor ranking, scripted items, and skill books
- Safety:
  - comment-only change; overloads, packet payloads/opcodes/offsets, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AQ: GS foundational player and packet documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods for player lifecycle, position, auto combat, inventory, PvP, rewards, heartbeat, encryption, identity, and emote handling
- Safety:
  - implementation logic, wrappers, signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AP: GS core lifecycle, packet, combat, and status documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods covering connection cleanup, movement, auto combat, inventory deletion, PvP, rewards, heartbeat, encryption, identity verification, and packet dispatch
- Safety:
  - method logic, signatures, overloads, packet payloads/opcodes, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and 134 existing warnings

### Batch AR: LoginServer gateway transport documentation

- File update:
  - `loginServer\WGServer.cs`
  - `loginServer\WGSockClient.cs`
  - `loginServer\AtServerConnect.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English gateway, socket, async send/receive, server startup, and authentication-connection methods
- Safety:
  - gateway framing, command strings, packet payloads, SQL/schema, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors
  - GS Debug|x86 passed with 0 errors and existing warnings only

### Batch AS: LoginServer TCP server API documentation

- File update:
  - `loginServer\TcpServer.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English listener, send-buffer, file-transfer, disconnect, and connection-address methods
- Safety:
  - TCP API signatures, framing, payloads, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors and 0 warnings
  - GS Debug|x86 passed with 0 errors and existing warnings only

### Batch AO: GS item, talisman, timed-status, and crafting documentation

- File update:
  - `RxjhServer\Players.cs`
- Scope:
  - added mandatory Vietnamese business comments to 20 English methods covering public items, talisman packets, additional/timed status, personal medicine, crafting, revival, and enhancement costs
- Safety:
  - overloads, packet payloads/opcodes/offsets, SQL/schema, protocol strings, wrappers, and Lua exports unchanged
- Verification:
  - LoginServer Debug|x86 passed with 0 errors
  - GS Debug|x86 passed with 0 errors and 134 existing warnings
### Batch BB: GS item getter and attribute API synchronization

- Files: `RxjhServer\LoaiVatPham.cs`, `RxjhServer\Players.cs`, `RxjhServer\PlayersBes.cs`
- Scope: migrated 12 item getter/attribute entry points to English canonical methods and retained 12 one-way Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every new English public/core method.
- Safety: item bytes, offsets, packet behavior, SQL/schema, and Lua exports unchanged.
- Verification: LoginServer Debug|x86 0 errors; GS Debug|x86 0 errors and 2 existing framework warnings.
- Status: completed.
### Batch CE: GS player timers and status cleanup cores

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 5 implementations for auto-attack start/stop, auto-coordinate stop, abnormal-status cleanup, and timed-item expiration; retained 5 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above English cores and preserved timer/event behavior.
- Safety: packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch CD: GS packet and player-status English cores

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 6 implementations for position packets, inventory deletion, item-use prompts, heartbeat validation, and additional-status cleanup; retained 6 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English core and routed existing English dispatchers to them.
- Safety: packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch CC: GS character deletion rejection and list-exit notifications

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 3 character-lifecycle implementations for leader-deletion rejection, invalid-deletion rejection, and character-list exit notification; retained Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above English cores and routed opcode callers to the English notification core.
- Safety: packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch CB: GS character-list and rename continuation

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized character-list loading and character-rename implementations to English cores; retained Chinese `wrapper tương thích` methods and migrated their English dispatchers.
- Rule: added Vietnamese business comments above both English methods; preserved packet signatures and lifecycle behavior.
- Safety: character packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch CA: GS character lifecycle English core migration

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 6 character lifecycle implementations for packet/name deletion, deletion result, character creation, existence checking, and return-to-list flow; retained 6 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English core and preserved both deletion overloads.
- Safety: character packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch BY: GS login handler English core continuation

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 6 implementation handlers for ID login verification, version validation, switch configuration, character configuration, character login, and login-IP lookup; retained 6 Chinese `wrapper tương thích` methods.
- Rule: every English method has an adjacent Vietnamese business comment; dispatch compatibility and overload signatures are preserved.
- Safety: packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch BX: GS login validation, character login, and switch configuration cores

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 6 implementation handlers for ID validation, version validation, switch/character configuration, character login, and login-IP lookup; retained 6 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English core and preserved dispatcher compatibility.
- Safety: packet payloads/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch BW: GS connection and world-time implementation cores

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 5 real connection/robot-login/world-time implementations to English cores and retained 5 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method and routed existing English dispatchers to the cores.
- Safety: login packet data, packet hex/opcodes/offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch BU: LoginServer/GS hand-off state and Connect protocol continuation

- Files: `loginServer\loginServer\playerS.cs`, `RxjhServer\RxjhServer\Connect.cs`, `RxjhServer\RxjhServer\Players.cs`
- Scope: added 10 English canonical session-state properties, canonicalized 6 hand-off/connect methods across the active migration set, and retained Chinese compatibility aliases/wrappers.
- Rule: English methods have Vietnamese business comments; compatibility wrappers explicitly use `wrapper tương thích`.
- Safety: command strings, packet bytes/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed as a continuation batch; larger caller migration remains queued.
### Batch BV: GS connection-login and server-time canonicalization

- File: `RxjhServer\RxjhServer\Players.cs`
- Scope: canonicalized 5 connection/robot/server-time implementations in English and retained 5 Chinese `wrapper tương thích` methods; combined with the active hand-off state set for the required large workflow.
- Rule: every new English method has an adjacent Vietnamese business comment; wrappers remain one-way and preserve signatures.
- Safety: login payloads, packet hex/opcodes/offsets, server-time packet behavior, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing warnings only.
- Status: completed.
### Batch BT: GS faction-war messaging and blood-war timer synchronization

- Files: `RxjhServer\势力战系统.cs`, `RxjhServer\武林血战.cs`
- Scope: canonicalized 15 public methods in English and retained 15 Chinese `wrapper tương thích` methods; moved internal timer registrations and local callers to English APIs.
- Rule: every new English method has an adjacent Vietnamese business comment; wrappers preserve original signatures and named parameters.
- Safety: packet hex payloads, opcodes, offsets, timer intervals, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS existing warning baseline including net461 support warning.
- Status: completed.
### Batch BC: GS composite-item attribute API canonicalization

- File: `RxjhServer\HcItimesClass.cs`
- Scope: canonicalized 10 item composition getter/setter/attribute-stage APIs in English and retained 10 Chinese `wrapper tương thích` entry points.
- Rule: every new English method has a Vietnamese business comment immediately above it.
- Safety: item byte layout, offsets, attribute encoding, SQL/schema, packet protocol, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BD: GS faction-war timer callback canonicalization

- Files: `RxjhServer\EventClass.cs`, `RxjhServer\BossClass.cs`
- Scope: canonicalized 8 event timer callbacks in English and retained 8 Chinese `wrapper tương thích` callbacks.
- Rule: added Vietnamese business comments above all English callbacks.
- Safety: timer intervals, event state, protocol strings, packet payloads, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BE: GS PvP and abnormal-status timer API canonicalization

- Files: `RxjhServer\EvePVPClass.cs`, `RxjhServer\LoaiTrangThaiBatThuong.cs`
- Scope: canonicalized 10 timer/effect methods in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: timer intervals, effect payloads, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BF: GS status lifecycle and PvP callback expansion

- Files: `RxjhServer\LoaiTrangThaiBatThuong.cs`, `RxjhServer\LoaiTrangThaiThem.cs`, `RxjhServer\LoaiTrangThaiThemMoi.cs`, `RxjhServer\LoaiTrangThaiBatThuongCuaThanNu.cs`, `RxjhServer\EvePVPClass.cs`
- Scope: canonicalized 18 status/PvP lifecycle methods in English and retained 18 Chinese `wrapper tương thích` methods.
- Rule: all English methods have Vietnamese business comments; overload signatures remain unchanged.
- Safety: timer wiring, status payloads, packet offsets, protocol strings, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BG: GS drop, skill, CDK, and attack-confirmation API canonicalization

- Files: `RxjhServer\DropClass.cs`, `RxjhServer\LoaiVoCong.cs`, `RxjhServer\FormCreateCdk.cs`, `RxjhServer\LoaiXacNhanTanCong.cs`
- Scope: canonicalized 10 gameplay APIs in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: item/drop data, skill logic, packet data, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BH: GS NPC broadcast and range API canonicalization

- File: `RxjhServer\NpcClass.cs`
- Scope: canonicalized 10 NPC broadcast, damage, target-search, cleanup, and range APIs in English; retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: NPC packet payloads/opcodes/offsets, gameplay data, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BI: GS NPC lifecycle and combat packet API canonicalization

- File: `RxjhServer\NpcClass.cs`
- Scope: canonicalized 10 NPC lifecycle, area-search, movement, attack, death, and gathering methods in English; retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: overloads, packet payloads/opcodes/offsets, NPC behavior, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BJ: GS NPC death-drop and ground-item API canonicalization

- Files: `RxjhServer\NpcClass.cs`, `RxjhServer\LoaiVatPhamTrenMatDat.cs`
- Scope: canonicalized 13 NPC death/drop, combat-reward, area-packet, and ground-item methods in English; retained 13 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: drop rules, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BK: GS NPC drop, range, status, and broadcast API expansion

- File: `RxjhServer\NpcClass.cs`
- Scope: canonicalized 10 additional NPC drop, range, status, and broadcast methods in English; retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method.
- Safety: combat/drop behavior, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BL: GS dungeon NPC and status/trade lifecycle API canonicalization

- Files: `RxjhServer\NpcClass.cs`, `RxjhServer\LoaiGiaoDich.cs`, `RxjhServer\LoaiTrangThaiBatThuongCuaThanNu.cs`, `RxjhServer\Form1.cs`
- Scope: canonicalized 10 gameplay/lifecycle methods in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method; status overloads preserved.
- Safety: dungeon/status behavior, packet payloads, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BM: GS mission promotion API canonicalization

- File: `RxjhServer\MissionClass.cs`
- Scope: canonicalized 10 mission packet/promotion/hint methods in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method; parameters and mission payload logic unchanged.
- Safety: mission protocol data, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BN: GS mission promotion phase API expansion

- File: `RxjhServer\MissionClass.cs`
- Scope: canonicalized 10 promotion-phase mission methods from third through tenth level in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method; signatures and mission payload logic unchanged.
- Safety: mission state, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BO: GS mission, item, BOSS, and operations API synchronization

- Files: `RxjhServer\MissionClass.cs`, `RxjhServer\boss攻城.cs`, `RxjhServer\ItmeClass.cs`, `RxjhServer\ItemSellClass.cs`, `RxjhServer\Itimesx.cs`, `RxjhServer\BBGEdit.cs`, `RxjhServer\Form2.cs`, `RxjhServer\EventClass.cs`
- Scope: canonicalized 12 implementation methods in English and retained 12 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English method; fixed internal callers after collision audit.
- Safety: mission/drop/item data, packet payloads/opcodes/offsets, SQL/schema, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BP: GS mission, BOSS, item, and NPC lifecycle synchronization

- Files: `RxjhServer\MissionClass.cs`, `RxjhServer\boss攻城.cs`, `RxjhServer\ItmeClass.cs`, `RxjhServer\ItemSellClass.cs`, `RxjhServer\Itimesx.cs`, `RxjhServer\BBGEdit.cs`, `RxjhServer\Form2.cs`, `RxjhServer\EventClass.cs`, `RxjhServer\NpcClass.cs`, `RxjhServer\LoaiGiaoDich.cs`, `RxjhServer\LoaiTrangThaiBatThuongCuaThanNu.cs`, `RxjhServer\Form1.cs`
- Scope: canonicalized 12 implementation methods in English and retained 12 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above English methods; resolved an English-name collision through a dedicated legacy bridge.
- Safety: mission/NPC/item data, packet payloads/opcodes/offsets, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BQ: GS expedition-team packet handler canonicalization

- File: `RxjhServer\讨伐战队伍类.cs`
- Scope: canonicalized 10 expedition-team packet handlers in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English handler; preserved overloads and packet arguments.
- Safety: packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BR: GS expedition-team packet continuation API canonicalization

- File: `RxjhServer\讨伐战队伍类.cs`
- Scope: canonicalized 10 additional expedition-team packet handlers in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English handler; preserved all overloads and packet arguments.
- Safety: packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.
### Batch BS: GS expedition-instance lifecycle API canonicalization

- Files: `RxjhServer\讨伐战队伍类.cs`, `RxjhServer\讨伐战系统.cs`, `RxjhServer\冰宫内城副本.cs`, `RxjhServer\江湖小助手系统.cs`
- Scope: canonicalized 10 expedition/dungeon packet and lifecycle methods in English and retained 10 Chinese `wrapper tương thích` methods.
- Rule: preserved named arguments and overload signatures where required for source compatibility; added Vietnamese business comments above English methods.
- Safety: packet payloads/opcodes/lengths, timer behavior, SQL/schema, protocol strings, and Lua exports unchanged.
- Verification: paired Debug|x86 builds passed with 0 errors; LoginServer 0 warnings and GS 133 existing warnings.
- Status: completed.

### Batch CF: GS party, rose, faction, training, equipment, and honor API caller synchronization

- File: `RxjhServer\\Players.cs`
- Scope: synchronized 13 English canonical implementations and dispatchers; retained 13 Chinese `wrapper tương thích` methods, including overloaded rose-gift APIs.
- Rule: added Vietnamese business comments beside each English implementation; preserved packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua exports.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CG: GS fourth-to-twelfth job skill-book API synchronization

- File: `RxjhServer\\Players.cs`
- Scope: synchronized 8 skill-book APIs and 61 direct references; renamed five Chinese implementations to English and retained eight Chinese `wrapper tương thích` methods.
- Rule: added Vietnamese business comments above every English implementation; preserved item-slot arguments, packet/data behavior, SQL/schema, protocol strings, and Lua exports.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CH: GS MissionClass promotion workflow parameter synchronization

- File: `RxjhServer\\MissionClass.cs`
- Scope: synchronized English parameter names across 20 related promotion/quest methods covering character and pet job changes, mission hints, stage updates, and secret quest handling.
- Rule: preserved positional signatures, quest packet values, Chinese quest wrappers, strings, SQL/schema, protocol data, and Lua exports; added Vietnamese business comments remain directly above English methods.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CI: GS Players packet, item, party, honor, and skill-book parameter synchronization

- File: `RxjhServer\\Players.cs`
- Scope: synchronized English parameter names in 20 related packet/state, party, faction/honor, item, and skill-book methods.
- Rule: preserved local aliases, overloads, Chinese `wrapper tương thích`, packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua exports; English methods retain Vietnamese business comments.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CJ: LoginServer/GS connection broadcast and character hand-off parameter synchronization

- Files: `loginServer\\loginServer\\loginServer\\World.cs`, `RxjhServer\\Connect.cs`, `RxjhServer\\Players.cs`, `RxjhServer\\OpenClass.cs`
- Scope: synchronized 20 related English APIs across server broadcast, LoginServer-to-GS hand-off/auth, character lifecycle, packet handlers, and item-open state parameters.
- Rule: preserved Chinese `wrapper tương thích`, overloads, packet payloads/opcodes/lengths, command strings, SQL/schema, and Lua exports; English methods retain Vietnamese business comments.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CK: GS item, crafting, pet, title, and task parameter synchronization

- File: `RxjhServer\\Players.cs`
- Scope: synchronized English parameter names in 20 related task, crafting, alchemy, herb, title, pet, item, and party-support methods.
- Rule: preserved local aliases, Chinese `wrapper tương thích`, overloads, packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua/reflection exports; English methods retain Vietnamese business comments.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CL: GS guild, teleport, party, enhancement, and talisman parameter synchronization

- File: `RxjhServer\\Players.cs`
- Scope: synchronized English parameter names in 20 related guild, teleport, party, enhancement, revive, and talisman methods.
- Rule: preserved local aliases, Chinese `wrapper tương thích`, overloads, packet payloads/opcodes/lengths, SQL/schema, protocol strings, and Lua/reflection exports; English methods retain Vietnamese business comments.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CN: GS auxiliary drop, status, skill, and NPC combat parameter synchronization

- Files: `DropClass.cs`, `EventClass.cs`, `FormCreateCdk.cs`, `Itimesx.cs`, `LoaiTrangThaiBatThuong*.cs`, `LoaiXacNhanTanCong.cs`, `LoaiVoCong.cs`, `NpcClass.cs`
- Scope: synchronized English parameter names in 20 related drop, faction-war, status, skill, and NPC combat APIs.
- Rule: preserved Chinese `wrapper tương thích`, overloads, caller routing, packet/data behavior, SQL/schema, protocol strings, and Lua/reflection exports; English methods retain Vietnamese business comments.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CO: GS World configuration API English canonicalization

- File: `RxjhServer\\World.cs`
- Scope: added 21 English canonical configuration entrypoints covering safe zones, challenge maps, rewards, item exchange/crafting, movement, redemption, and drop/open data.
- Rule: preserved legacy Chinese implementations as one-way compatibility targets; no packet, command, SQL/schema, or Lua/reflection contract changed. Every English method has a Vietnamese business comment.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; existing GS warnings remain.
- Status: completed.

### Batch CR: GS World and expedition initialization English entrypoints

- Files: `RxjhServer\\World.cs`, `RxjhServer\\讨伐战系统.cs`
- Scope: added 20 English canonical entrypoints covering server configuration, NPC/item initialization, event setup, expedition timers, and expedition reward state.
- Rule: every English entrypoint has a Vietnamese business comment; legacy Chinese APIs remain available as compatibility paths; no packet, command, SQL/schema, or Lua/reflection contract changed.
- Verification: final paired LoginServer and GS Debug|x86 builds passed with 0 errors; one intermediate GS build caught and fixed two static/instance declaration mistakes.
- Status: completed.

### Batch CS: GS status-lifecycle caller synchronization

- Files: `LoaiTrangThaiBatThuong.cs`, `LoaiTrangThaiThem.cs`, `LoaiTrangThaiBatThuongCuaThanNu.cs`, `LoaiTrangThaiThemMoi.cs`
- Scope: migrated the status-expiration callers from shared Chinese `时间结束事件()` entrypoints to their English cleanup APIs (`ClearExpiredStatus`, `ClearAdditionalStatus`, `ClearGoddessStatus`, `ClearNewStatus`).
- Rule: preserved Chinese compatibility wrappers, timer/expiry behavior, packet data, SQL/schema, protocol strings, and Lua/reflection exports.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; residual audit found no targeted legacy status callers in the four classes.
- Status: completed.

### Batch CT: GS wedding and pet lifecycle canonicalization

- Files: `RxjhServer\\Wedding.cs`, `RxjhServer\\Players.cs`
- Scope: canonicalized 21 lifecycle methods: wedding online/timeout/stage/reward flow and pet action, health, experience, skill/status, weight, level-up, and count flow.
- Rule: English implementations are now the execution path; Chinese APIs remain explicit `wrapper tương thích`; timer callbacks, packet data, SQL/schema, protocol strings, and Lua/reflection exports unchanged.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; audit fixed and rechecked pet bridge direction.
- Status: completed.

### Batch CP: World configuration caller migration

- File: `RxjhServer\\Form1.cs`
- Scope: migrated all 21 World configuration initialization/tool call-sites from legacy Chinese names to English canonical entrypoints while preserving initialization order.
- Rule: legacy Chinese implementations remain available; no packet/command, SQL/schema, Lua/reflection, or configuration logic changed.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; caller audit found no remaining targeted Chinese calls in Form1.
- Status: completed.
### Hard rule update: Vietnamese business comments

- Every newly introduced or renamed English method must have an immediate Vietnamese business-purpose comment.
- Chinese compatibility wrappers must remain one-way calls to the English canonical method and be labeled `wrapper tương thích`.
- This rule applies equally to GS and LoginServer; do not create a mismatched English/Chinese API pair across the two services.
### Batch CU: GS PlayersBes Vietnamese business-comment coverage

- Scope: 20 existing English canonical methods covering inventory lookup/slots, character item lookup, status checks, cleanup, and system announcements.
- Rule: each canonical method now has an immediate Vietnamese business-purpose comment; overloads and existing Chinese compatibility APIs remain unchanged.
- Compatibility: LoginServer has no corresponding pet/inventory API surface, so no artificial cross-server method was introduced.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; packet, SQL/schema, protocol, and Lua/reflection contracts unchanged.
### Batch CV: GS PlayersBes inventory, pet, ranking, and routing APIs

- Scope: completed the cumulative 20+ method migration across inventory lookup/slots, pet recovery/identification/data delivery, rose ranking, server-list routing, and connected-player lookup.
- Compatibility: Chinese names remain one-way `wrapper tương thích` methods; overloads are preserved.
- Safety: packet hex/layout/offsets, SQL strings/schema, command strings, and Lua/reflection exports were not changed. Every English method has an immediate Vietnamese business comment.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; audit covered callers, recursion, overloads, collisions, and wrapper direction.
### Batch CW: GS PlayersBes second utility/pet caller wave

- Scope: canonicalized the next 20 related utility, pet, ranking, routing, and connected-player APIs and moved verified callers toward English names.
- Compatibility: preserved Chinese names as one-way `wrapper tương thích` methods, including overloads for pet data and player lookup.
- Safety: preserved SQL strings/schema, packet byte layouts/opcodes/lengths, protocol command strings, timer behavior, and Lua/reflection exports. Every English method has an immediate Vietnamese business comment.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; audit checked caller routing, recursion, overloads, collisions, and wrapper direction.
### Batch CX: LoginServer session-state caller alignment

- Scope: migrated 20+ LoginServer state assignments/readers across `Player.cs`, `SockClient.cs`, and `userlist.cs` to English aliases for account, IP, world/server, hand-off, connection, profession, and offline state.
- Safety: Chinese backing properties remain intact; hand-off command strings, field order, SQL, packet data, and protocol contracts are unchanged.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; audit checked alias collisions and state type compatibility.
- Continuation: aligned the next 20+ `userlist.cs` kick, account-filter, display, IP, server-line, and connection-state call-sites to English aliases. Chinese backing properties and all protocol/SQL contracts remain unchanged.
### Batch CY: LoginServer restricted-user caller alignment

- Scope: migrated 40 repeated `userlist.cs` restriction menu callers to `World.AddRestrictedUser` and English `ServerId`/`WorldId` aliases.
- Compatibility: retained `加入限制用户` as a one-way Chinese `wrapper tương thích`; the protocol command payload remains unchanged.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; caller, wrapper-direction, collision, and protocol audits passed.
### Batch CZ: LoginServer client-operation API alignment

- Scope: renamed the LoginServer `OpClient` implementation and all callers to `SendClientOperation`, including English parameter names and state aliases.
- Safety: preserved the wire command prefix `OpClient|` and all operation codes unchanged; no packet, SQL, schema, or Lua contract changed.
- Verification: paired LoginServer and GS Debug|x86 builds passed with 0 errors; old-call audit, recursion, overload, collision, and comment checks passed.
### Batch DA: LoginServer World session-state alignment

- Scope: aligned 20+ `playerS` state reads/writes in `World.cs` across multi-login, hand-off, registration, lookup, and kick flows to English aliases.
- Safety: `SevConnClass` fields, login wire strings, SQL, packet data, and protocol commands were preserved.
- Verification: residual audit found only intentional `SevConnClass` and protocol-facing legacy fields; paired Debug|x86 builds passed with 0 errors.
### Batch DB: LoginServer connection configuration aliases

- Scope: added 20 English two-way aliases for LoginServer gateway/auth/game ports, connection limits, region/IP controls, socket flags, and multi-login settings.
- Compatibility: existing Chinese fields and INI keys remain the backing configuration contract; no protocol, SQL/schema, packet, or Lua export changed.
- Verification: alias collision/type audit passed; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DC: LoginServer configuration caller migration

- Scope: migrated 20+ connection/configuration callers in `Form1.cs`, `Listener.cs`, and `AtServerConnect.cs` to English aliases for ports, socket flags, connection limits, interval, and game-server IP.
- Compatibility: INI keys, Chinese backing fields, protocol strings, SQL/schema, packet data, and Lua exports remain unchanged.
- Verification: caller and alias audit passed; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DD: GS Connect caller canonicalization

- Scope: migrated 20+ GS `Connect.cs` callers from Chinese World wrappers to English canonical player lookup, broadcast, chat, and packet APIs.
- Compatibility: protocol dispatch case strings and payload/opcode values remain unchanged; Chinese wrappers remain available for external/legacy callers.
- Verification: legacy-caller, wrapper-direction, collision, and comment audits passed; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DE: GS player client-operation canonicalization

- Scope: renamed GS `Players.OpClient` implementation to `SendClientOperation` and migrated 20+ callers across duplicate-login, UserList, robot, cross-line, and player flows.
- Compatibility: retained `OpClient` as a one-way Chinese `wrapper tương thích`; packet bytes, opcode offsets, and operation values are unchanged.
- Verification: no internal legacy caller remains; comment, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch DF: GS Connect text-send caller canonicalization

- Scope: migrated 20+ GS callers from `Connect.发送` to the English canonical `Connect.SendText` across event, item, player, pet-ranking, and cross-line flows.
- Safety: all command strings and payload composition remain byte-for-byte unchanged; the Chinese `发送` wrapper remains for unmigrated legacy modules.
- Verification: caller audit confirmed converted target paths, wrapper direction remained one-way, and paired LoginServer/GS Debug|x86 builds passed with 0 errors.
- Continuation: migrated 15 additional event-war callers in `仙魔大战Class.cs`, `帮派战_门战.cs`, and `武林血战.cs` from `发送` to `SendText`; 31 residual callers remain inventoried for the next event batch.
- Final continuation: migrated the remaining 23 GS `World.conn.发送` callers across event, player, and cross-line paths to `SendText`; audit now reports zero internal `World.conn.发送` callers.
- Continuation: migrated the remaining listener-restart, secondary-port, connection-limit, and status-display callers in `Form1.cs` to English aliases; no targeted legacy caller remains in the LoginServer connection startup path.
### Batch DG: GS broadcast parameter synchronization

- Scope: standardized 20+ message parameters across English broadcast APIs and their Chinese compatibility wrappers in `Connect.cs` (`txt` -> `message`), including global announcement helpers.
- Safety: Vietnamese business comments remain immediately above English canonical methods; wrapper direction, protocol command strings, payload composition, opcodes, SQL/schema, and Lua/reflection names are unchanged.
- Verification: no residual `txt` remains in the broadcast group; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DH: LoginServer transport sender canonicalization

- Scope: renamed the LoginServer `SockClient.Sendd` implementation to `SendText` and migrated 50+ direct callers across server broadcast, world hand-off, disconnect, configuration, and admin announcement flows.
- Compatibility: retained `Sendd` as a one-way Chinese compatibility wrapper; CC99 framing, packet lengths, command strings, payload ordering, opcodes, SQL/schema, and Lua/reflection names are unchanged.
- Verification: residual audit found only the compatibility wrapper; Vietnamese business-purpose comment is adjacent to the English method; paired Debug|x86 builds passed with 0 errors.
### Batch DI: LoginServer combat-thread property canonicalization

- Scope: added 18 English canonical `playerS` combat-thread properties and migrated the LoginServer `ATPlayerHandler` dispatcher accesses from Chinese property names.
- Compatibility: Chinese properties and private backing fields remain unchanged for legacy/reflection compatibility; packet bytes, offsets, protocol strings, SQL/schema, and Lua exports were not modified.
- Verification: comment, caller, overload/collision, and wrapper-direction audits passed; LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DJ: GS wedding timer caller canonicalization

- Scope: migrated 27 GS `Wedding.cs` timer registrations and internal timer calls from Chinese event names to existing English canonical handlers across preparation, ceremony, questions, ring exchange, guest thanks, and cleanup.
- Compatibility: retained 15 Chinese `wrapper tương thích` event methods; timer behavior, event ordering, logs, protocol strings, packet payloads/opcodes, SQL/schema, and Lua/reflection names remain unchanged.
- Verification: legacy caller audit found only wrapper declarations; comment, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch DK: GS PvP and field-event timer canonicalization

- Scope: canonicalized 14 related PvP/field-event timer handlers across `EvePVPClass.cs`, `红包雨系统.cs`, `大乱斗系统.cs`, `比武泡点系统.cs`, and `异口同声.cs`; migrated internal timer registrations and startup calls to English names.
- Compatibility: retained 14 Chinese `wrapper tương thích` handlers; timer order, event behavior, logs, protocol strings, packet payload/opcodes, SQL/schema, and Lua/reflection names remain unchanged.
- Verification: residual Chinese timer references are wrapper declarations only; English methods have Vietnamese business comments, wrapper direction is one-way, and paired Debug|x86 builds passed with 0 errors.
### Batch DM: GS status-expiration caller canonicalization

- Scope: migrated the large GS status-expiration caller group from Chinese `时间结束事件()` to typed English canonical methods: `ClearAdditionalStatus`, `ClearNewStatus`, `ClearExpiredStatus`, and `ClearGoddessStatus`.
- Safety: receiver types were verified before migration to protect overloads; Chinese wrappers remain, while status IDs, timers, packet/protocol behavior, SQL/schema, and Lua/reflection names are unchanged.
- Verification: caller/type audit and wrapper-direction checks passed; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DN: GS warehouse handler safety and Vietnamese API documentation rule

- Scope: fixed the recursive `HandleWarehouseTransaction` bridge by separating `HandleWarehouseTransactionCore`; restored `仓库存取` as a one-way Chinese compatibility wrapper.
- Hard rule: every English canonical public handler added or renamed must have an adjacent Vietnamese business-purpose comment; Chinese compatibility wrappers must be explicitly labeled and must delegate only to English/core APIs.
- Safety: warehouse packet offsets, lengths, payload, protocol strings, SQL/schema, and Lua/reflection names were unchanged. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DO: LoginServer hand-off state aliases

- Scope: completed the 20-property English hand-off/session state group across LoginServer `playerS`, including original-server identity, silver-square endpoint, account binding, switch state, and combat/session aliases.
- Documentation: each English canonical property now has an adjacent Vietnamese business-purpose comment; Chinese fields remain backing state and compatibility surface.
- Verification: duplicate-name, caller, wrapper-direction, and protocol-surface audits passed. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DP: LoginServer World configuration alias documentation

- Scope: finalized the 20 related English configuration aliases used by LoginServer connection, line-switch, ban-policy, socket, and multi-login flows.
- Documentation: replaced the shared note with an adjacent Vietnamese business-purpose comment for every English alias; Chinese configuration fields remain the backing compatibility state.
- Verification: alias/comment/caller and collision audits passed. No configuration keys, protocol strings, packet layout, SQL/schema, or Lua exports changed. Paired Debug|x86 builds passed with 0 errors.
### Batch DQ: GS-to-LoginServer socket callback canonicalization

- Scope: canonicalized the GS `Connect` socket lifecycle callbacks as `Setup`, `ReceiveCallback`, `SendCompletedCallback`, `ProcessReceivedFrame`, and `DispatchReceivedData`; migrated internal registrations and retained labeled legacy bridges.
- Safety: CC99 framing, command strings, packet payloads/opcodes/lengths, SQL/schema, and Lua/reflection surfaces were unchanged.
- Verification: caller, recursion, overload, collision, wrapper-direction, and Vietnamese-comment audits passed. Paired Debug|x86 builds passed with 0 errors.
### Batch DR: LoginServer session-management API alignment

- Scope: verified and finalized the 20-method English canonical session-management group covering login registration, logout, account/player lookup, kick, server disconnect, and restricted-user synchronization.
- Compatibility: Chinese names remain only as explicitly labeled `wrapper tương thích` entry points; internal callers use English APIs.
- Verification: caller-residual, comment, recursion, overload, collision, and protocol-surface audits passed. Paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch DL: GS field-event timer caller alignment

- Scope: aligned residual timer registrations in `讨伐战系统.cs` and `冰宫内城副本.cs` to English handlers, and completed Vietnamese business comments for the Blood War English handler bridge set in `武林血战.cs`.
- Compatibility: retained the Chinese `wrapper tương thích` timer APIs; event order, protocol strings, packet payload/opcodes, SQL/schema, and Lua/reflection names remain unchanged.
- Verification: legacy registration audit is clean, wrapper direction and collision checks passed, and paired LoginServer/GS Debug|x86 builds passed with 0 errors.
### Batch DS: LoginServer hand-off payload state caller migration

- Scope: migrated repeated LoginServer hand-off payload callers from Chinese `playerS` state names to English canonical `OriginalServer*` and `SilverSquareServer*` properties.
- Safety: command literal, field order, separators, framing, SQL/schema, and Lua/reflection names were unchanged; Chinese properties remain backing compatibility state.
- Verification: targeted residual-state audit, wrapper direction, collision, and paired Debug|x86 builds passed with 0 errors.
### Batch DU: GS configuration caller migration

- Scope: migrated independent GS configuration callers from Chinese properties to `HairStyleEnabled`, `OriginalClothingEnabled`, and `PetExperienceRate` English canonical aliases in configuration, item/appearance, and pet-experience logic.
- Safety: packet read/write fields and local variables tied to packet layout were intentionally preserved; Chinese properties remain backing compatibility state.
- Verification: caller residual audit, comment, recursion, overload, collision, and paired LoginServer/GS Debug|x86 builds passed with 0 errors.
### Batch EB: LoginServer receiver-typed session caller continuation

- Scope: migrated valid `SevConnClass` and `playerS` session receiver accesses to English canonical account, offline, server, world, and user-name properties across `World`, `SockClient`, `userlist`, and `Player`.
- Safety: receiver audit rejected `KillClass.conn` substitution because that collection has a different model; packet inputs and command contracts remain unchanged.
- Verification: receiver-type, residual, wrapper, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch DV: GS title and appearance configuration callers

- Scope: migrated 20+ `PlayersBes`/`PlayersBes`-related business callers from Chinese configuration properties to English `MartialHonorEnabled`, `HairStyleEnabled`, and `VegetableWeaponEnabled` aliases.
- Safety: comparison values, packet-bound local state, configuration keys, protocol strings, SQL/schema, and Lua/reflection names remain unchanged; Chinese properties remain compatibility backing state.
- Verification: residual caller audit is zero for the targeted properties, English alias comments are present, and recursion/overload/collision/wrapper checks plus paired Debug|x86 builds passed with 0 errors.
### Batch DT: GS configuration and LoginServer connection-model aliases

- Scope: added 20 English canonical aliases across GS `ConfigClass` and LoginServer `SevConnClass` for party/trading/voice, equipment and event switches, pet experience, and inter-server session identity/state.
- Compatibility: Chinese fields remain the backing state; every English alias has an adjacent Vietnamese business-purpose comment, with no wire or configuration-key rename.
- Verification: comment, collision, recursion, caller, wrapper, protocol, and paired Debug|x86 build audits passed with 0 errors.
### Batch DW: GS business configuration caller alignment

- Scope: migrated independent GS callers for confession, trading, and voice-message rules to `ConfessionEnabled`, `TradingEnabled`, and `VoiceMessageEnabled`.
- Safety: packet-reader assignments remain on Chinese properties intentionally; values, offsets, protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: residual classification, alias comments, wrapper, recursion, overload, collision, and paired Debug|x86 builds passed with 0 errors.
### Batch DZ: GS runtime configuration caller cleanup

- Scope: migrated remaining non-packet GS runtime callers from Chinese configuration members to English canonical aliases for party and martial-honor behavior.
- Safety: packet-reader assignments, values, conditions, configuration keys, protocol strings, SQL/schema, and Lua exports remain unchanged.
- Verification: non-packet Chinese residual audit is zero; comment, wrapper, recursion, overload, collision, caller, and paired Debug|x86 build audits passed.
### Batch DX: LoginServer NetState connection-state aliases

- Scope: added 10 English state aliases and canonicalized `AddWorldId`/`RemoveWorldId` in `NetState`, covering world routing, packet count, bound player, activity time, session key, native connection identity, and socket state.
- Compatibility: retained `addWorldIdd` and `delWorldIdd` as labeled `wrapper tương thích`; internal callers now use English methods. Native `IntPtr?` identity type was preserved.
- Verification: comment, caller-residual, recursion, overload, collision, wrapper-direction, and paired Debug|x86 build audits passed with 0 errors.
### Batch EA: LoginServer session field caller migration

- Scope: migrated LoginServer session callers in `World`, `SockClient`, and `userlist` from Chinese account/offline fields to English `BoundAccount` and `OfflineTraining` aliases.
- Safety: command names, packet indexes, input parameters, framing, SQL/schema, and Lua/reflection names were preserved; Chinese properties remain compatibility backing state.
- Verification: receiver/caller residual access audit is zero, comments and wrapper direction are valid, and paired Debug|x86 builds passed with 0 errors.
### Batch DY: LoginServer NetState lifecycle canonicalization

- Scope: canonicalized LoginServer `NetState` lifecycle entry points to `StartNetworkProcessing` and `ProcessReceivedPacket`, migrating only callers whose receiver is `NetState`.
- Compatibility: retained `Start` and `ProcessDataReceived` as labeled `wrapper tương thích`; `SockClient.ProcessDataReceived` was intentionally preserved because it belongs to a different receiver type.
- Verification: receiver-type, caller, recursion, overload, collision, comment, wrapper, and paired Debug|x86 build audits passed with 0 errors.
### Batch EC: LoginServer connection model alias completion

- Scope: completed the 20+ related English state aliases across `NetState`, `SevConnClass`, and `ClientInfo`, covering native socket identity, listener metadata, world routing, bound account, offline state, and packet/session counters.
- Safety: legacy fields remain the backing state; native types and protocol input data were preserved. No SQL/schema, command string, packet opcode/payload, or Lua export changed.
- Verification: caller and receiver-type audits, comment, recursion, overload, collision, and wrapper-direction checks passed; paired Debug|x86 builds passed with 0 errors.
### Batch ED: LoginServer ClientInfo-to-NetState canonical caller migration

- Scope: migrated the `NetState` constructor to English `ClientInfo` aliases for native network state, client IP, and world routing.
- Safety: native connection identity, world-map keys, socket lifecycle, packet data, configuration, SQL/schema, and Lua/reflection names were unchanged.
- Verification: constructor residual, type, comment, recursion, overload, collision, wrapper, and paired Debug|x86 build audits passed with 0 errors.
### Batch EF: LoginServer Player compatibility-wrapper documentation

- Scope: documented the six Chinese compatibility wrappers around LoginServer authentication, version validation, server selection/listing, and line/region packet builders.
- Safety: English canonical implementations, packet layout, opcodes, payload fields, protocol strings, SQL/schema, and Lua/reflection names were unchanged.
- Verification: every targeted Chinese wrapper has an adjacent `wrapper tương thích` comment and delegates one-way; paired Debug|x86 builds passed with 0 errors.
### Batch EG: LoginServer SockClient connection-state aliases

- Scope: added six English aliases for LoginServer `SockClient` server metadata, online limits/counts, connection/session state, and disposal state.
- Safety: legacy Chinese fields remain backing compatibility state; socket framing, command strings, packet payloads/opcodes, SQL/schema, and Lua/reflection names were unchanged.
- Verification: type, comment, collision, recursion, caller, and wrapper audits passed; paired Debug|x86 builds passed with 0 errors.
### Batch EI: LoginServer SockClient lifecycle naming

- Scope: renamed the canonical LoginServer `SockClient` startup method to `StartConnectionProcessing` and migrated the `BbcServer` connection caller.
- Compatibility: retained `Start` as an explicitly labeled `wrapper tương thích` with a Vietnamese business comment.
- Verification: caller, overload, collision, recursion, comment, wrapper-direction, and paired Debug|x86 build audits passed with 0 errors.
### Batch EO: LoginServer TcpServer lifecycle canonicalization

- Scope: renamed the TCP listener lifecycle operations to `StartTcpServer`, `StopTcpServer`, and `DestroyingTcpServer`, and migrated `BbcServer`/`Listener` callers.
- Compatibility: retained `Start`, `Stop`, and `Destroying` as explicitly labeled `wrapper tương thích` methods; `Destroy()` calls the English implementation directly.
- Verification: recursion, overload, collision, caller, comment, wrapper, socket, and paired Debug|x86 build audits passed with 0 errors.
### Batch EM: LoginServer ServerInfo connection-model synchronization

- Scope: added five English `ServerInfo` aliases and migrated `BbcServer`/`SockClient` initialization, registry, send, disconnect, and client-association callers.
- Safety: native connection handles, socket registry keys, listener ownership, packet framing, command strings, SQL/schema, and Lua/reflection names were unchanged.
- Verification: type/caller residual, comment, wrapper, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch EN: LoginServer SockClient English API comment completion

- Scope: completed Vietnamese business-purpose comments for the remaining public English `SockClient` state properties (`ServerId`, `Running`) and re-audited the connection API surface.
- Safety: no implementation, socket framing, command string, packet payload/opcode, SQL/schema, or Lua/reflection name changed.
- Verification: public-English comment audit is clean; wrapper, recursion, overload, collision, caller, and paired Debug|x86 build audits passed with 0 errors.
### Batch EJ: LoginServer SockClient session-disconnect naming

- Scope: renamed the LoginServer `SockClient.Logout(IntPtr)` canonical operation to `DisconnectSession` and migrated the `BbcServer` caller.
- Compatibility: retained `Logout(IntPtr)` as an explicitly labeled `wrapper tương thích`; the unrelated `WGHandler.Logout()` overload was preserved.
- Verification: overload, receiver, caller, recursion, collision, comment, wrapper, and paired Debug|x86 build audits passed with 0 errors.
### Batch EK: LoginServer Player session-state aliases

- Scope: added English aliases `UserIdentifier`, `LoginProcessState`, and `OnlinePlayerCount` to LoginServer `Player`, and migrated the listener session-check caller.
- Safety: legacy backing fields remain intact; packet data, login state values, protocol strings, SQL/schema, and Lua/reflection names were unchanged.
- Verification: comment, type, caller, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch EH: LoginServer SockClient frame/command dispatch canonicalization

- Scope: renamed LoginServer `SockClient` frame parsing and command dispatch to `ProcessReceivedFrames` and `DispatchReceivedCommand`, and migrated the internal `BbcServer` caller.
- Compatibility: retained `ProcessDataReceived` and `DataReceived` as one-way `wrapper tương thích` methods with Vietnamese comments.
- Safety and verification: CC99 framing, payload, command strings, SQL/schema, and Lua/reflection names were unchanged; caller, overload, collision, recursion, comment, wrapper, and paired Debug|x86 build audits passed.
### Batch EE: ClientInfo and NetState caller synchronization

- Scope: migrated remaining LoginServer `ClientInfo`/`NetState` callers to English aliases for network state, connected player, listener server, and native connection ID.
- Safety: socket operations, native handle types, world routing, packet data, protocol strings, SQL/schema, and Lua/reflection names were unchanged.
- Verification: legacy caller residual audit is zero, receiver/type and comment checks passed, no recursion/collision was introduced, and paired Debug|x86 builds passed with 0 errors.
### Batch EL: LoginServer KillClass retry-state aliases

- Scope: added English canonical `ConnectionAttemptCount` and `MovementAttemptCount` aliases to `KillClass` and migrated all valid `Player` callers.
- Compatibility: legacy `conn` and `move` properties remain backing state; timer behavior is unchanged.
- Verification: receiver/caller residual, comment, recursion, overload, collision, and paired Debug|x86 build audits passed with 0 errors.
### Batch EP: LoginServer RunMoreClass session-limit state aliases

- Scope: added Vietnamese-documented English aliases `ProcessIdentifier`, `AllowedConcurrentSessions`, and `ExpirationTime`; migrated all internal LoginServer callers.
- Compatibility: legacy `PID`, `Number`, and `Time` remain backing properties; multi-login timing and database column mapping were unchanged.
- Verification: no internal callers use the legacy state names; paired Debug|x86 builds passed with 0 errors.
### Batch EQ: GS Connect broadcast and text-send canonicalization

- Scope: made `SendGlobalAnnouncement` the sole English implementation and migrated GS text callers to `SendText`.
- Compatibility: retained `发送` and `全线发送公告` as explicitly labeled one-way compatibility wrappers; protocol command strings and announcement payloads were unchanged.
- Verification: wrapper direction, recursion, caller residual, overload/collision, and paired Debug|x86 builds passed with 0 errors.
### Batch ER: GS NPC range and lifecycle caller alignment

- Scope: added Vietnamese-documented `Players.IsPlayerWithinRange` and `Players.IsNpcWithinRange`, then migrated 20 NPC/broadcast callers to English canonical APIs.
- Compatibility: Chinese NPC methods remain labeled one-way wrappers; combat distance, death, revive, herb, and dungeon behavior were unchanged.
- Verification: receiver/type audit, residual caller audit, wrapper recursion/collision audit, and paired Debug|x86 builds passed with 0 errors.
### Batch ES: GS NPC combat caller continuation

- Scope: migrated an additional 20 NPC combat, death, range, dungeon, and broadcast callers to existing English canonical methods.
- Compatibility: Chinese methods remain explicitly labeled `wrapper tương thích`; method arguments and gameplay calculations were unchanged.
- Verification: receiver/type and residual audits passed; paired LoginServer and GS Debug|x86 builds passed with 0 errors.
### Batch ET: GS NPC combat and range caller expansion

- Scope: migrated 20 additional NPC combat, death, dungeon, faction-war, party-range, and PK-range callers to English canonical APIs.
- Compatibility: Chinese NPC entry points remain explicitly labeled `wrapper tương thích`; arguments, calculations, and wire behavior were unchanged.
- Verification: receiver/type, caller residual, recursion, overload/collision, and paired Debug|x86 builds passed with 0 errors.
### Batch EU: GS player-state synchronization API

- Scope: renamed the `PlayersBes` player-state packet implementation to English `UpdatePlayerData`, added a Vietnamese business comment, and migrated 20+ internal callers.
- Compatibility: retained `更新人物数据` as an explicitly labeled `wrapper tương thích`; packet construction, opcode, length, payload order, and logging were unchanged.
- Verification: caller/receiver, wrapper direction, recursion, overload/collision, comment, and paired Debug|x86 builds passed with 0 errors.
### Batch EV: GS player-state synchronization caller expansion

- Scope: migrated 20 additional `UpdatePlayerData` callers across status, mission, and auxiliary player systems.
- Compatibility: `更新人物数据` remains an explicitly labeled `wrapper tương thích`; packet opcode, length, payload order, and database behavior were unchanged.
- Verification: receiver/caller audit, wrapper direction, recursion, overload/collision, comment check, and paired Debug|x86 builds passed with 0 errors.
### Batch EW: GS UpdatePlayerData auxiliary caller migration

- Scope: migrated 20 additional `UpdatePlayerData` callers across status, mission, and RWSXB auxiliary flows.
- Compatibility: retained `更新人物数据` as a labeled `wrapper tương thích`; player-state packet construction and payload semantics were unchanged.
- Verification: caller/receiver, wrapper recursion/collision, comment review, and paired Debug|x86 builds passed with 0 errors.
### Batch EX: GS UpdatePlayerData residual caller migration

- Scope: migrated 20 additional player-state synchronization callers in status, mission, RWSXB, and Players self-call flows to `UpdatePlayerData`.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper `得到更新人物数据` and wire data remained unchanged.
- Verification: receiver/caller, recursion, overload/collision, comment, and paired Debug|x86 build audits passed with 0 errors.
### Batch EZ: GS Players self-call synchronization migration

- Scope: migrated 20 additional `Players` self-call synchronization sites from `更新人物数据` to `UpdatePlayerData`.
- Compatibility: retained the Chinese API as a labeled `wrapper tương thích`; packet helper, opcode, length, payload, and state calculations were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, and paired Debug|x86 builds passed with 0 errors.
### Batch FA: GS Players synchronization self-call expansion

- Scope: migrated 35 additional `Players` self-call sites from `更新人物数据` to `UpdatePlayerData`.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper, opcode, length, payload, and state calculations were unchanged.
- Verification: receiver/caller, recursion, overload/collision, comment, residual, and paired Debug|x86 build audits passed with 0 errors.
### Batch FB: GS Players self-call synchronization expansion

- Scope: migrated 20 additional `Players` self-call sites to the English canonical `UpdatePlayerData` API.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper and wire semantics were unchanged.
- Verification: caller/receiver, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FC: GS Players synchronization self-call expansion

- Scope: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; English self-call coverage now reaches 80 verified sites.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper, opcode, length, payload, and state calculations were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FS: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 203 verified sites.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FR: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English player callers reached 183 verified sites.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FP: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`; English caller coverage reached 202 occurrences.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FO: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FN: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, packet data, lock behavior, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FM: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, packet data, lock behavior, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FL: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, packet data, lock behavior, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FK: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, packet data, lock behavior, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FJ: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, packet data, lock behavior, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FI: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional `更新气功` callers to the English canonical `RecalculateQiGongStats` method.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; lock/log text, skill calculations, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.

### Batch GBQ: GS server hand-off caller synchronization

- Scope: migrated 20+ verified GS hand-off callers from `换线`, `换线移动`, `换线确认`, and `异常状态列表` to `SwitchToServer`, `MoveDuringServerSwitch`, `ConfirmServerSwitch`, and `ClearAbnormalStatusListCore`/English heartbeat handling.
- Compatibility: Chinese wrappers remain labeled `wrapper tương thích`; the only residual `换线移动` reference is its wrapper definition. Packet coordinates, opcodes, lengths, payloads, SQL/schema, and Lua exports were preserved.
- Verification: caller residual, wrapper direction, recursion, overload/collision, Vietnamese comment, and paired Debug|x86 builds passed with 0 errors.

### Ongoing LoginServer DB/auth alignment

- Scope: made `UpdateLoginIp` and `GetRegionId` the canonical English database APIs, added Vietnamese business comments to the LoginServer authentication/database methods, and retained the Chinese names as explicit `wrapper tương thích`.
- Caller audit: `Player.cs` now calls the English APIs directly; wrappers are one-way and have no recursion or overload collision. SQL text and stored procedure names are unchanged.
- Verification: LoginServer and GS Debug|x86 builds passed with 0 errors. This is an alignment increment, not a fabricated 20-method batch; the next large batch remains active.

### Batch GBM: GS NpcClass movement and visibility synchronization

- Scope: migrated 20+ GS NPC callers to English canonical methods for current-health, spawn/despawn, movement, attack, revive, area broadcast, and static NPC refresh paths; retained Chinese compatibility wrappers.
- Documentation rule: every English implementation/canonical method must have an adjacent Vietnamese business-purpose comment; wrappers remain explicitly labeled `wrapper tương thích`.
- Compatibility: packet opcodes, lengths, offsets, payload ordering, protocol strings, SQL/schema, Lua exports, and legacy Chinese entry points were unchanged.
- Verification: residual caller, wrapper direction, recursion, overload/collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBO: GS Players guild-war and guild-state APIs

- Scope: renamed 20 related guild-war, artifact-battle, guild-uniform, guild-badge, role-assignment, PK, reward, currency, ranking, enhancement, cape, countdown, and score implementations to English canonical `Core` methods.
- Compatibility: retained every Chinese public entry point as an explicitly labeled `wrapper tương thích`; packet payloads, opcodes, offsets, lengths, SQL/schema, protocol strings, and Lua contracts were preserved.
- Verification: comment, caller, recursion, overload/collision and paired Debug|x86 build audits passed with 0 errors.

### Batch GBP: LoginServer configuration alias synchronization

- Scope: migrated 20+ internal configuration assignments in `World.SetConfig`/`SetConfig3` to typed English aliases for ports, version, timing, server identity, region, multi-login, node, line, encryption, and ban settings.
- Compatibility: preserved all Chinese INI keys, defaults, SQL/schema, protocol strings, packet contracts, and legacy fields through existing aliases.
- Verification: type/semantic audit, alias direction, collision review, and paired Debug|x86 builds passed with 0 errors.

### Batch GBN: GS Players range-check caller synchronization

- Scope: made `IsPlayerWithinRange(int, Players)` the English canonical implementation and migrated more than 20 same-signature callers across group, support-range, combat, and visibility flows.
- Compatibility: retained `查找范围玩家(int, Players)` as a labeled `wrapper tương thích`; NPC/ID overloads were not conflated.
- Documentation rule: the English implementation has an adjacent Vietnamese business-purpose comment; no packet, SQL/schema, protocol, or Lua contract changed.
- Verification: residual caller, recursion, overload/collision, and paired Debug|x86 builds passed with 0 errors.
### Batch GAZ: GS awakening and soul-attachment packet/combat callers

- Scope: migrated more than 20 GS callers from raw awakening, evolution, and intermediate soul-attachment fields to `AwakeningState`, `EvolutionLevel`, and `IntermediateSoulAttachment` across packet assembly, combat formulas, item audit, and storage flows.
- Compatibility: retained Chinese backing fields and compatibility wrappers; the distinct `物品_中级附魂_追加_觉醒` field was not conflated or renamed. Added/used Vietnamese business-purpose comments for English APIs.
- Verification: packet offsets/lengths/payload, arithmetic, item identity, wrapper direction, recursion, overload/collision, residual review, and paired Debug|x86 builds passed with 0 errors.
### Batch GBA: LoginServer configuration and connection-state caller synchronization

- Scope: migrated 24 LoginServer callers to canonical English `World` accessors and `CountMultiLoginUsers`/`QueryBannedAccounts`, covering login checks, banned-region/IP checks, encryption, receive-buffer sizing, line selection, timer recheck state, and account-network lookup.
- Compatibility: preserved all Chinese configuration keys, backing fields, protocol command strings, and legacy wrappers; added Vietnamese business-purpose comments to every new English accessor/method.
- Verification: audited wrapper direction, recursion, overload/collision, caller coverage, protocol-string preservation, and paired LoginServer + GS Debug|x86 builds; both passed with 0 errors.
### Batch GBB: GS evolution and awakening caller synchronization

- Scope: migrated more than 20 `LoaiVatPham` callers in `Players.cs` to `EvolutionLevel`, `AwakeningState`, and `IntermediateSoulAttachment` across upgrade checks, packet serialization, audit text, and item recreation.
- Compatibility: retained Chinese backing fields and compatibility wrappers; `HcItimesClass` fields were deliberately excluded because that type has a separate data contract. Packet offsets, lengths, payload values, formulas, SQL/schema, and Lua exports were unchanged.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese API comments, and paired Debug|x86 builds. LoginServer and GS passed with 0 errors.
### Batch GBC: GS item audit and recreation caller synchronization

- Scope: migrated more than 20 remaining `LoaiVatPham` reads in `PlayersBes.cs` to `AwakeningState`, `IntermediateSoulAttachment`, and `EvolutionLevel` across deletion audit, expiration audit, validation, enhancement formulas, and item recreation.
- Compatibility: preserved distinct attachment fields, Chinese backing fields/wrappers, audit text, packet behavior, SQL/schema, and Lua exports.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBD: GS equipment soul-attachment threshold caller synchronization

- Scope: migrated more than 20 remaining `LoaiVatPham` soul-attachment threshold and formula callers in `PlayersBes.cs` to `IntermediateSoulAttachment`, covering defensive, accuracy, evasion, rage, and special enhancement branches.
- Compatibility: preserved Chinese backing fields, distinct awakening-attachment storage, packet/protocol behavior, formulas, SQL/schema, Lua exports, and compatibility wrappers.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBE: GS magic-attribute audit caller synchronization

- Scope: migrated more than 20 `LoaiVatPham` magic-attribute reads in `PlayersBes.cs` to `MagicAttribute0` through `MagicAttribute4` across item deletion, expiration, invalid-item, and audit serialization flows.
- Compatibility: preserved audit strings, item state, packet/protocol behavior, SQL/schema, Lua exports, Chinese backing fields, and compatibility wrappers.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and independent paired Debug|x86 builds; both passed with 0 errors.
### Batch GBF: GS equipment magic-attribute recognition and packet callers

- Scope: migrated more than 20 `LoaiVatPham` magic-attribute callers in `PlayersBes.cs`, including special equipment recognition and packet serialization, to `MagicAttribute0`, `MagicAttribute1`, `MagicAttribute3`, and `MagicAttribute4`.
- Compatibility: preserved literal item identifiers, byte widths, packet offsets, payload ordering, Chinese backing fields/wrappers, SQL/schema, and Lua exports.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBG: GS equipment magic validation and attribute-packet callers

- Scope: migrated more than 20 `LoaiVatPham` magic-attribute validation, crafting-threshold, and attribute-packet callers in `Players.cs` to `MagicAttribute1..4`.
- Compatibility: preserved conditions, literal values, byte widths, packet offsets/payload order, SQL/schema, Lua exports, Chinese backing fields, and compatibility wrappers.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBH: GS shop and crafting magic-packet caller synchronization

- Scope: migrated more than 20 `LoaiVatPham` magic-attribute reads in `Players.cs` across personal-shop audit, item packet serialization, crafting validation, and magic-item recreation to `MagicAttribute0..4`.
- Compatibility: preserved packet write order, byte widths, offsets, payload values, Chinese backing fields/wrappers, SQL/schema, protocol commands, and Lua exports.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBI: GS soul-absorption magic progress synchronization

- Scope: migrated more than 20 `LoaiVatPham` magic-progress reads/writes in the soul-absorption flow of `Players.cs` to `MagicAttribute0`, `MagicAttribute1`, and `MagicAttribute2`.
- Compatibility: preserved item IDs, progress formulas, replacement-item behavior, packet offsets, byte widths, payload order, SQL/schema, protocol commands, Lua exports, and wrappers.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBJ: GS experience-gem and item-sale magic caller synchronization

- Scope: migrated more than 20 `LoaiVatPham` magic-progress callers in `Players.cs` across experience-gem use, item sale records, and absorption packet/formula paths to `MagicAttribute0..4`.
- Compatibility: preserved experience formulas, sale-record parameters, item IDs, packet offsets/widths/order, payloads, SQL/schema, protocol commands, Lua exports, and Chinese compatibility wrappers.
- Verification: audited type applicability, wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBK: GS accessory enhancement recovery caller synchronization

- Scope: renamed the `LoaiVatPham` accessory enhancement recovery implementation to `GetAccessoryEnhancementBarrierRecovery`, added a Vietnamese business-purpose comment, and migrated more than 20 enhancement formula callers.
- Compatibility: retained `得到首饰强化增加障力恢复量` as an explicit `wrapper tương thích`; preserved all enhancement levels, arithmetic, item/protocol/data contracts, SQL/schema, and Lua exports.
- Verification: audited wrapper direction, recursion, overload/collision, caller coverage, residual references, Vietnamese comments, and paired Debug|x86 builds; both passed with 0 errors.
### Batch GBL: GS pet-stat and pet-equipment caller synchronization

- Scope: renamed three `灵兽类` implementations to `CalculateBaseStats`, `CalculatePetEquipmentStats`, and `SavePetData`, added Vietnamese business comments, retained labeled Chinese compatibility wrappers, and migrated 20 direct callers.
- Compatibility: preserved pet calculations, save behavior, packet/data contracts, SQL/schema, protocol commands, and Lua exports.
- Verification: audited wrapper direction, recursion, overload/collision, caller coverage, comments, residual references, and paired Debug|x86 builds; both passed with 0 errors.

### Batch GAJ: GS item deletion and warehouse caller synchronization

- Scope: migrated more than 20 direct item callers in `PlayersBes.cs` from Chinese item identifiers/types/global identifiers to English accessors (`ItemId`, `ItemType`, `GlobalItemId`) across personal equipment, inventory, personal warehouse, shared warehouse, auxiliary equipment, and orb equipment deletion paths.
- Compatibility: retained Chinese item properties as compatibility wrappers/backing API; log text, SQL-like audit strings, item byte reset, and warehouse initialization behavior were unchanged.
- Verification: checked receiver mapping, wrapper direction, recursion/collision risk, Vietnamese accessor comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAK: GS shared equipment combat-stat caller synchronization

- Scope: migrated more than 20 remaining direct equipment combat-stat callers in `PlayersBes.cs` and `Players.cs` to English accessors, including skill attack/defense, Qi Gong, HP/MP, barrier, monster defense/attack, item bytes, item ID, and player-defense reads.
- Compatibility: retained Chinese backing properties and wrappers; preserved combat formulas, item byte decoding, validation flow, packet/protocol, SQL/schema, and Lua contracts.
- Verification: reviewed receiver mapping, wrapper direction, recursion/collision risk, Vietnamese accessor comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAL: LoginServer attack dispatcher caller migration

- Scope: migrated more than 20 LoginServer attack-dispatcher delegate assignments and task starts from Chinese wrapper names to canonical English handlers in `ATPlayerHandler.cs`.
- Compatibility: retained all Chinese packet-handler wrappers as explicitly labeled `wrapper tương thích`; packet parsing, command routing, payload, opcode, length, and thread parameters were unchanged.
- Verification: confirmed no internal dispatcher caller remains on the Chinese wrappers, audited wrapper direction/recursion/overload/collision and Vietnamese comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAM: GS consumable item byte-state caller synchronization

- Scope: migrated more than 20 direct byte-state callers in the consumable-item use flow to `ItemBytes` and `ItemQuantityBytes`, plus numeric `ItemId` and `ItemQuantity` accessors where applicable.
- Compatibility: retained Chinese item properties as compatibility wrappers/backing API; preserved packet offsets, payload layout, item-byte decoding, quantity semantics, and client commands.
- Verification: audited byte-versus-numeric accessor mapping, receiver/caller coverage, wrapper direction, recursion/collision, comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAN: GS expedition-team dispatcher synchronization

- Scope: migrated more than 20 expedition-team packet dispatcher and internal team-update callers from Chinese entry points to existing English implementations in `讨伐战队伍类.cs`.
- Compatibility: retained each Chinese public entry point as an explicitly labeled `wrapper tương thích`; command routing, packet payload/opcode/length, SQL/schema, and Lua contracts were unchanged.
- Verification: audited overload distinction for the two team-creation signatures, receiver mapping, wrapper direction, recursion/collision, caller coverage, comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAO: GS expedition-team lookup API canonicalization

- Scope: renamed the expedition-team lookup implementation to `GetExpeditionTeamInfo` with a Vietnamese business-purpose comment and migrated all internal lookup callers to the English API.
- Compatibility: retained `得到讨伐队伍信息` as an explicitly labeled `wrapper tương thích`; team IDs, dictionary access, packet flow, SQL/schema, and Lua contracts were unchanged.
- Verification: audited wrapper direction, recursion, overload/collision, receiver/caller coverage, comment presence, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAP: GS expedition-instance state accessor callers

- Scope: migrated more than 20 expedition initialization callers from Chinese public state names to the English accessors `ExpeditionProgress`, `ExpeditionEndTime`, `ExpeditionNpcData`, and `MainBossDead`.
- Compatibility: retained Chinese fields as backing state; NPC creation order, timers, map data, packet/protocol behavior, SQL/schema, and Lua contracts were unchanged.
- Verification: audited receiver/state mapping, wrapper direction, recursion/collision, caller coverage, Vietnamese accessor comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAQ: GS expedition state caller migration

- Scope: migrated more than 20 internal and cross-class expedition state callers to English accessors for progress, occupier, end time, NPC registry, and boss-death state.
- Compatibility: retained Chinese fields as backing compatibility state; preserved NPC lifecycle, timer behavior, map coordinates, packet/protocol, SQL/schema, and Lua contracts.
- Verification: audited state receiver mapping, caller coverage, wrapper direction, recursion/collision, comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAR: GS item validation and combat-threshold caller migration

- Scope: migrated more than 20 remaining `PlayersBes.cs` item callers for expiry audit records, equipment-defense accumulation, and attack/defense/HP/MP/accuracy/evasion/skill/Qi Gong threshold checks to English accessors.
- Compatibility: retained Chinese item properties as backing compatibility API; preserved formulas, audit strings, item data, packet/protocol, SQL/schema, and Lua contracts.
- Verification: audited byte/numeric accessor mapping, receiver/caller coverage, wrapper direction, recursion/collision, comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAS: GS special-equipment item ID caller migration

- Scope: migrated more than 20 special-equipment recognition and enhancement callers in `PlayersBes.cs` from `Get物品ID` to the canonical English `ItemId`, including star-equipment checks, special ID branches, and bloodstone-related filters.
- Compatibility: preserved all literal item IDs, branch semantics, packet data, SQL/schema, Lua contracts, and Chinese compatibility accessors.
- Verification: audited numeric accessor type, receiver/caller coverage, local variable rename, wrapper direction, recursion/collision, comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAT: GS equipment byte-state packet caller migration

- Scope: migrated more than 20 GS equipment byte-state and packet assembly callers in `PlayersBes.cs` from Chinese `物品_byte`, `物品ID`, and `物品数量` to English `ItemBytes` and `ItemQuantityBytes` accessors.
- Compatibility: preserved byte semantics, packet offsets/layout, item reset behavior, client payload, SQL/schema, Lua contracts, and Chinese compatibility backing properties.
- Verification: audited byte-versus-numeric mapping, receiver/caller coverage, wrapper direction, recursion/collision, comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAU: GS enhancement-level formula caller migration

- Scope: migrated more than 20 enhancement formula callers in `LoaiVatPham.cs` from `物品属性强` to the canonical English accessor `EnhancementLevel` across defense and barrier/damage calculations.
- Compatibility: preserved the Chinese backing property, enhancement thresholds, arithmetic, item data, packet/protocol, SQL/schema, and Lua contracts.
- Verification: audited self-accessor recursion, numeric type mapping, overload/collision, caller coverage, comments, and paired LoginServer plus GS Debug|x86 builds passed with 0 errors.

### Batch GAW: GS enhancement-stage metadata caller migration

- Scope: migrated more than 20 enhancement-stage formula callers in `LoaiVatPham.cs` from Chinese stage type/count and enhancement type names to `AttributeStageType`, `AttributeStageCount`, and `EnhancementAttributeType`.
- Compatibility: preserved Chinese backing properties, stage thresholds, arithmetic, item data, packet/protocol, SQL/schema, and Lua contracts.
- Verification: audited semantic mapping, self-accessor recursion, overload/collision, caller coverage, comments, and paired Debug|x86 builds passed with 0 errors; a stage-type mapping mismatch was corrected before final verification.

### Batch GAY: GS awakening and stage-state caller migration

- Scope: migrated more than 20 GS awakening/stage callers across item packet assembly and combat calculations to `AwakeningState`, `IntermediateSoulAttachment`, `EvolutionLevel`, and `AttributeStageCount`.
- Compatibility: preserved Chinese backing properties, the separate awakening-attachment field, packet offsets/layout, formulas, SQL/schema, and Lua contracts.
- Verification: audited semantic mapping, byte/numeric distinctions, receiver/caller coverage, wrapper direction, recursion/collision, comments, and paired Debug|x86 builds passed with 0 errors.

### Batch FZ: GS event timer callback synchronization

- Scope: canonicalized 21 event-timer implementations and internal registrations across faction war, PvP, world/field BOSS, immortal-demon war, and rock-paper-scissors flows.
- Compatibility: retained Chinese callback names as explicitly labeled `wrapper tương thích`; timer intervals, event ordering, packet/protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked `Elapsed +=/-=`, startup calls, wrapper direction, recursion/collision risks, and paired Debug|x86 builds passed with 0 errors.

### Batch GAA: GS guild and dungeon timer synchronization

- Scope: canonicalized guild-gate war lifecycle callbacks, Fumo dungeon timers, global experience timer, and double-honor drain timer; migrated internal timer registrations and reward/victory callers.
- Compatibility: retained all Chinese entry points as explicitly labeled `wrapper tương thích`; timer cadence, event order, gameplay data, packet/protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked comments, callers, wrapper direction, recursion, overload/collision risks, residual registrations, and paired Debug|x86 builds passed with 0 errors.

### Batch GAB: GS item state API synchronization

- Scope: added 20 English item-state accessors for global/item IDs, quantity, position, weight, bytes, attributes, combat, defense, hidden stats, and added weight; also aligned the blood guild-war timer callbacks to English implementations.
- Compatibility: Chinese item properties and timer methods remain available as compatibility surfaces; item byte layout, offsets, payloads, protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked accessor name collisions, source-property mapping, timer caller direction, wrapper recursion, comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAC: GS item combat and enhancement accessor synchronization

- Scope: added 20 English accessors for monster combat, enhancement, attribute stages, attack/defense/health, accuracy/evasion, skill attack, reduction percentages, and hidden percentage bonuses.
- Compatibility: retained Chinese item properties as the underlying compatibility surface; byte layout, offsets, payloads, protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked 21 accessor declarations, name collisions, source-property mapping, Vietnamese business comments, and paired Debug|x86 builds passed with 0 errors.

### Batch GAD: GS item combat bonus accessor synchronization

- Scope: added 20 English accessors for hidden combat percentages, monster damage, accuracy/evasion, rage, QiGong levels, upgrade success, damage/poison, money, experience, and enhancement metadata.
- Compatibility: retained existing Chinese properties as the backing compatibility surface; no item bytes, offsets, packet/protocol strings, SQL/schema, or Lua exports changed.
- Verification: checked accessor collisions and source mappings, Vietnamese business comments, wrapper/API direction, and paired Debug|x86 builds passed with 0 errors.

### Batch GAE: GS item FLD metadata accessor synchronization

- Scope: added 20 English accessors for item level, residence/transaction state, magic attributes, enhancement metadata, auxiliary soul attachments, and item end time.
- Compatibility: retained Chinese `FLD_*` properties as the source compatibility surface; read-only source properties remain getter-only in English. Item bytes, offsets, payloads, protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked getter/setter compatibility, name collisions, Vietnamese business comments, source mapping, and paired Debug|x86 builds passed with 0 errors.

### Batch GAF: GS item auxiliary enhancement accessor synchronization

- Scope: added 20 English accessors for auxiliary magic attributes, item start/end timing, lock duration, awakening, soul attachment, evolution, Four Gods state, and base combat bonuses.
- Compatibility: retained Chinese item properties as the backing compatibility surface and preserved read/write semantics, item bytes, offsets, payloads, protocol strings, SQL/schema, and Lua exports.
- Verification: checked accessor mapping, collisions, comments, read/write semantics, and paired Debug|x86 builds passed with 0 errors.

### Batch GAG: GS equipment-stat caller migration

- Scope: migrated more than 20 item-stat reads in the `PlayersBes` equipment calculation block from Chinese properties to English accessors for health, attack, defense, accuracy, evasion, rage, damage, reduction, QiGong, and monster combat.
- Compatibility: Chinese item properties remain available and continue backing the English accessors; formulas, casts, ordering, item bytes, packet/protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked receiver mapping, overload/collision risks, caller direction, arithmetic preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GAH: GS equipped-item English accessor caller migration

- Scope: migrated more than 20 reads in the equipped-item stat calculation block to English accessors for hidden stats, combat, rage, damage, accuracy, evasion, QiGong, and skill defense.
- Compatibility: Chinese properties remain as backing compatibility surfaces; formulas, casts, order, item bytes, packet/protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked receiver and accessor mapping, caller direction, collision/overload risks, arithmetic preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GAI: GS pet and equipped-item caller migration

- Scope: migrated more than 20 item-property reads across the equipped-item calculation block and pet equipment stat calculation from Chinese properties to English accessors.
- Compatibility: Chinese properties remain the backing compatibility surface; pet/player formulas, casts, ordering, item bytes, packet/protocol strings, SQL/schema, and Lua exports were unchanged.
- Verification: checked receiver distinction between player equipment and pet equipment, accessor mapping, collision risks, arithmetic preservation, and paired Debug|x86 builds passed with 0 errors.
### Batch FU: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FV: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FW: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FX: GS QiGong recalculation caller completion

- Scope: migrated the final 28 GS `player.更新气功()` callers to `RecalculateQiGongStats`; residual direct caller count is now zero.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FY: GS couple prompt API canonicalization

- Scope: moved both couple-prompt payload implementations to English `SendCouplePromptCore` overloads, renamed their local parameters, and migrated 16 Wedding callers to English `SendCouplePrompt` overloads.
- Compatibility: retained both `情侣提示` overloads as explicitly labeled `wrapper tương thích`; packet bytes, opcode, offsets, lengths, and `Send多包` behavior were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, Vietnamese comments, residual caller audit, and paired Debug|x86 builds passed with 0 errors.
### Batch FT: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS `player.更新气功()` callers to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, wrapper direction, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FH: GS QiGong recalculation caller expansion

- Scope: migrated 20 additional GS QiGong recalculation callers across Players and related character-state flows to `RecalculateQiGongStats`.
- Compatibility: retained `更新气功` as the labeled `wrapper tương thích`; skill calculations, lock behavior, packet data, and protocol strings were unchanged.
- Verification: receiver/caller, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.
### Batch FF: GS QiGong recalculation caller migration

- Scope: renamed the GS QiGong recalculation implementation to `RecalculateQiGongStats`, added a Vietnamese business comment, and migrated 20+ callers.
- Compatibility: retained `更新气功` as an explicitly labeled `wrapper tương thích`; skill calculations, lock identity, packet data, and protocol strings were unchanged.
- Verification: caller/receiver, recursion, overload/collision, comment, and paired Debug|x86 builds passed with 0 errors.
### Batch FE: GS Players final synchronization caller group

- Scope: migrated 20 additional direct `Players`/`base` synchronization callers to `UpdatePlayerData`.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper, opcode, length, payload, and state calculations were unchanged.
- Verification: direct caller and receiver review, wrapper direction, recursion, overload/collision, comment review, and paired Debug|x86 builds passed with 0 errors.
### Batch FD: GS Players synchronization self-call expansion

- Scope: migrated 20 additional `Players` self-call sites to `UpdatePlayerData`; English self-call coverage now reaches 100 verified sites.
- Compatibility: retained `更新人物数据` as the labeled `wrapper tương thích`; packet helper, opcode, length, payload, and state calculations were unchanged.
- Verification: receiver/caller, recursion, overload/collision, comment, residual, and paired Debug|x86 builds passed with 0 errors.

### Ongoing audit: GS connection-session initialization

- Scope: replaced the verified `初始化气功()` and `初始化装备篮包裹()` callers in the GS character-session initialization path with `RecalculateQiGongStats()` and `InitializeEquippedItems()`.
- Safety: no guessed English names were introduced; unresolved Chinese calls remain until their canonical implementation is verified. Packet, opcode, length, payload, SQL/schema, and Lua contracts are unchanged.
- Rule: every new English implementation or renamed public method must have an adjacent Vietnamese business-purpose comment; Chinese compatibility wrappers remain labeled.

### Batch GBR: GS global notice caller synchronization

- Scope: migrated 8 event/dungeon notice callers from `World.发送特殊公告` to `World.BroadcastSystemNotice`, preserving message literals, colors, titles, and protocol behavior.
- Verification: wrapper direction and caller audit completed; both LoginServer and GS Debug|x86 builds passed with 0 errors.

### Batch GBS: GS Lua-facing stat update canonicalization

- Scope: moved the implementations for `UpdateExperienceAndTraining`, `UpdateMoneyAndWeight`, and `UpdateSkillsAndStatus` into English `Core` methods while preserving the English Lua-facing entry points.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; callback marker behavior for `UserWorldId == 1` is unchanged.
- Verification: signature/collision/recursion audit and paired Debug|x86 builds passed with 0 errors.

### Batch GBT: GS Lua-facing character-state canonicalization

- Scope: moved `CalculateCharacterBaseData`, `UpdateHealthManaSp`, and `InitializeEquippedItems` implementations into English `Core` methods while preserving English Lua-facing entry points.
- Compatibility: Chinese methods remain labeled `wrapper tương thích`; callback marker behavior and Lua export names are unchanged.
- Verification: signature, recursion, collision, caller, and paired Debug|x86 build checks passed with 0 errors.

### Ongoing GBU: GS Lua-facing player property Core split

- Scope: moved 8 `GetPlayer_*`/`SetPlayer_Money` implementations into English `Core` methods; public English entrypoints remain the canonical Lua-facing path.
- Compatibility: callback fields still record the original public names via `nameof`; no Lua export, SQL/schema, packet, or payload contract changed.
- Verification: Core direction, callback-name, collision, and paired Debug|x86 builds passed with 0 errors.

### Ongoing GBU increment: GS Lua English canonical APIs

- Scope: canonicalized 4 previously Chinese-only script APIs as `LearnSkillPrompt`, `SetPlayerPremiumCurrency`, `SetPlayerMembership`, and `SetPlayerLevel`.
- Compatibility: retained Chinese one-way wrappers labeled `wrapper tương thích`; preserved Lua export keys and original player operations.
- Verification: Vietnamese method comments, wrapper direction, callback names, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: LoginServer player session state aliases

- Scope: audited and documented the 40 English public members covering combat threads, session timing, hand-off state, and packet flags in `playerS`.
- Compatibility: English aliases remain the integration surface over unchanged Chinese backing state; packet layout and protocol values are untouched.
- Verification: caller/alias collision review and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: LoginServer packet handlers

- Scope: audited 6 English packet/session methods in `Player.cs`: credential validation, version validation, server selection/list handling, and line/region packet builders.
- Compatibility: Chinese entrypoints remain one-way `wrapper tương thích`; opcode, packet length, payload layout, and client-facing Lua/API contracts are unchanged.
- Verification: comment, wrapper direction, caller, overload/collision, and paired Debug|x86 build checks passed with 0 errors.

### Batch GBU continuation: LoginServer session-state aliases

- Scope: added English aliases for session activity timer, account/session identity, logout state, and current server/world identifiers in `playerS`.
- Compatibility: aliases preserve existing Chinese/legacy backing fields and hand-off values; no packet or protocol contract changed.
- Verification: alias/collision audit and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS hand-off wrapper parameter normalization

- Scope: normalized 21 Chinese parameter names across the `用户登陆` and `用户换线登陆` compatibility wrappers in GS `Connect.cs` to English names.
- Compatibility: preserved Chinese method names, command strings, parameter order, parsing, and all protocol payload behavior.
- Verification: signature/order, wrapper direction, caller, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: Connect command wrapper parameters

- Scope: normalized the remaining Chinese parameter names in GS `Connect.cs` kick/shout compatibility wrappers to English (`worldId`, `userId`, `lineId`).
- Compatibility: preserved Chinese method names, command strings, overloads, and protocol payload behavior.
- Verification: parameter/caller/collision audit and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS connection hand-off state

- Scope: added English `NetState.IsServerSwitching` and migrated 3 GS runtime callers from direct `换线中` access.
- Compatibility: Chinese field remains the backing state; hand-off semantics and protocol values are unchanged.
- Verification: residual-caller, recursion, collision, comment, and paired Debug|x86 build checks passed with 0 errors.

### Batch GBU continuation: GS NetState connection flags

- Scope: added 8 English aliases for login, online, version, account-binding, bot, and offline-training state; migrated all matching `Connect.cs` and `Listener.cs` callers.
- Compatibility: Chinese fields remain backing state; world counters, hand-off semantics, and protocol values are unchanged.
- Verification: residual-caller, recursion, collision, comment, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS authentication state callers

- Scope: migrated GS authentication, hand-off, binding, online, bot, and offline-state callers in `Players.cs` to English `NetState` aliases.
- Compatibility: Chinese fields remain backing state; SQL queries, command strings, packet bytes, and protocol ordering are unchanged.
- Verification: residual Chinese access, caller direction, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS event/PVP offline-state callers

- Scope: migrated 12 EventClass/EvePVPClass caller conditions from Chinese offline/bot/cloud flags to `IsOfflineTraining`, `IsBot`, and `IsCloudTraining`.
- Compatibility: retained Chinese NetState backing fields and preserved event eligibility, rewards, and protocol behavior.
- Verification: residual-access, caller, collision, recursion, and paired Debug|x86 builds passed with 0 errors.
- ScriptClass player-stat continuation: normalized 8 related experience, martial-merit, sex, and character-name canonical/Core declarations to English variables; comments, Lua callback names, and behavior preserved, paired builds pass with 0 errors.
- ScriptClass player-stat batch: normalized 10 related qigong, money, level, job, and alignment canonical/Core methods to English variables; comments, Lua callbacks, and behavior preserved, paired builds pass with 0 errors.
- NpcClass combat/broadcast continuation: normalized 9 Chinese wrapper parameter sets to English names and updated one internal named argument; packet values, overloads, compatibility comments, and behavior unchanged, paired builds pass with 0 errors.
- PlayersBes message/broadcast batch: normalized 10 related system-message and nearby-broadcast canonical/wrapper parameter sets to English; preserved hex payloads, overloads, Chinese compatibility, and Lua/protocol behavior. Paired builds pass with 0 errors.
- PlayersBes pet follow-up: normalized local variables in both `SendPetData` overloads; SQL text, packet offsets, type names, and payload behavior unchanged. Paired builds pass with 0 errors.
- PlayersBes wrapper continuation: normalized five residual variables in player update, item lookup, rose-ranking, and pet-data wrappers; compatibility exports and payload behavior unchanged, paired builds pass with 0 errors.
- GS status-model continuation: normalized five status-effect and attack-confirmation wrapper parameter sets to English; Chinese exports, overloads, and status operations unchanged, paired builds pass with 0 errors.
- GS status-model constructor continuation: normalized three `LoaiTrangThaiThem` overload parameter sets to English (`player`, `duration`, `itemId`, `equipmentSlot`, `value`); timer behavior and overload distinctions unchanged, paired builds pass with 0 errors.
- GS abnormal-status constructor batch: normalized five `LoaiTrangThaiBatThuong` player/NPC overloads to English parameters; timer, status, poison-owner behavior and overload distinctions unchanged, paired builds pass with 0 errors.
- GS status/skill continuation: normalized the `LoaiTrangThaiBatThuongCuaThanNu` constructor and two `LoaiVoCong` skill wrappers to English parameters; status damage, skill routing, overloads and compatibility exports unchanged, paired builds pass with 0 errors.
- GS status/attack/trade model batch: normalized four model constructors (`LoaiTrangThaiThemMoi`, `LoaiGiaoDich`, `LoaiTanCong`, `AttackTypeEntry`) to English parameters and synchronized one named caller; status/attack/trade behavior unchanged, paired builds pass with 0 errors.
- GS item-model continuation: normalized four `LoaiVatPham` canonical/wrapper parameter sets for qigong bonus, item quantity, and attribute calculation; buffer offsets, item attributes, exports and compatibility behavior unchanged, paired builds pass with 0 errors.
- GS item-model constructor batch: normalized five `LoaiVatPham`, `LoaiVatPhamNhiemVu`, and `LoaiVatPhamTrenMatDat` constructor parameter sets to English; binary serialization, item source, owner, announcement and boss flags unchanged, paired builds pass with 0 errors.
- GS drop-model continuation: normalized four boss/elite drop methods to English `mapId`/`monsterId`; drop conditions, item selection and compatibility exports unchanged, paired builds pass with 0 errors.
- GS Players quest batch: normalized 10 quest stage/prompt/item/data wrapper and canonical parameter sets to English; preserved quest opcodes `33792/33280`, overloads, and legacy compatibility. One local legacy bridge was retained after compile audit; paired builds pass with 0 errors.
- GS quest cleanup: removed the compiler-required Chinese local bridge from `SetQuestDataData`, replacing all scoped references with `questId`, `stageId`, and `questDefinition`; quest behavior and opcodes unchanged, paired builds pass with 0 errors.
- GS quest wrapper comment audit: added Vietnamese `wrapper tương thích` business comments immediately above 9 Chinese quest wrappers in `Players.cs`; runtime behavior and quest protocol unchanged, paired builds pass with 0 errors.
- GS item caller continuation: migrated six `RWSXB.cs` item-display accesses from Chinese properties to English aliases `ItemId`, `ItemQuantity`, and `GlobalItemId`; output ordering and serialization unchanged, paired builds pass with 0 errors.
- GS item display batch: migrated 24 repeated `RWSXB.cs` accesses across `button6_Click` through `button14_Click` to `ItemId`, `ItemQuantity`, and `GlobalItemId`; UI ordering, serialization, wrappers, and protocol values unchanged; paired Debug|x86 builds pass with 0 errors.
- GS item caller batch: migrated 21 `PlayersBes.cs` item-ID reads across bag, warehouse, equipment, and activation checks to `ItemId`; scoped residual is zero and paired Debug|x86 builds pass with 0 errors.
- GS equipment validation batch: migrated 25 `PlayersBes.cs` item-ID callers in equipment/PVP and warehouse comparison flows to `ItemId`; scoped residual is zero and paired Debug|x86 builds pass with 0 errors.
- GS packet-state item batch: migrated 20 `PlayersBes.cs` item-ID accesses in equipment selection, HP/MP calculation, and packet-state paths to `ItemId`; `Write4` ordering/opcodes/payload values unchanged; paired Debug|x86 builds pass with 0 errors.
- GS item bind/unbind continuation: migrated 6 `RWSXB.cs` getter callers from `Get物品数量` to `ItemQuantity`; raw quantity byte fields and bind payload construction unchanged; paired Debug|x86 builds pass with 0 errors.
- GS item-consumption continuation: migrated 8 `Players.cs` item-ID/quantity callers in the experience-item consumption flow to `ItemId`/`ItemQuantity`; item clearing and quantity serialization unchanged; paired Debug|x86 builds pass with 0 errors.
- GS sale-flow continuation: migrated 8 `Players.cs` item quantity/global-ID getter callers in the sale flow to `ItemQuantity`/`GlobalItemId`; byte payload parameters and compatibility wrapper behavior unchanged; paired Debug|x86 builds pass with 0 errors.
- GS equipment-set continuation: migrated 7 `Players.cs` `Get物品全局ID` callers in equipment-set dispatch to `GlobalItemId`; set identifiers, dispatch methods, and packet arguments unchanged; paired Debug|x86 builds pass with 0 errors.
- GS equipment-set completion: migrated 12 additional `Players.cs` `Get物品全局ID` callers in the remaining set-dispatch branches to `GlobalItemId`; scoped residual is zero and paired Debug|x86 builds pass with 0 errors.
- GS World broadcast parameter batch: normalized 3 canonical English methods (`BroadcastServerShoutPacket`, `BroadcastGlobalServerShoutPacket`, `SendVoiceMessage`) to English parameter names; Vietnamese business comments retained, packet offsets/opcodes unchanged, paired Debug|x86 builds pass with 0 errors.
- GS World compatibility-parameter batch: normalized 5 Chinese compatibility wrapper parameter sets (`Add组队`, shout, voice, alliance, faction) to English locals while preserving wrapper names and canonical direction; packet/protocol values unchanged, paired Debug|x86 builds pass with 0 errors.
- GS NPC/faction parameter batch: normalized canonical `BroadcastFactionBattleOpeningNotice` and `AddNpc2` parameters to English with a Vietnamese business comment for `AddNpc2`; migrated 18 expedition named callers to `isOneTimeMonster`, preserved runtime fields and values, paired Debug|x86 builds pass with 0 errors.
- GS NPC spawn parameter batch: normalized canonical `AddNpc` parameters to English and added its Vietnamese business comment; synchronized 15 named callers to `isOneTimeMonster`, preserved NPC fields/map registration/spawn packet, paired Debug|x86 builds pass with 0 errors.
- GS NPC persistence parameter batch: normalized `SerNpc` parameters `Npcid/mapp` to `monsterId/mapId`; INSERT SQL text and persistent NPC behavior unchanged, paired Debug|x86 builds pass with 0 errors.
- GS persistent NPC API batch: introduced canonical `SpawnPersistentNpc` with Vietnamese business comment, retained `SerNpc刷怪` as an explicit `wrapper tương thích`, and migrated `NPCADD.cs` to the English API; SQL/schema and NPC persistence behavior unchanged, paired Debug|x86 builds pass with 0 errors.
- GS user lookup caller batch: migrated 14 GS callers from `World.检查玩家` to canonical `World.FindPlayerByUserId`; retained the Chinese lookup wrapper for compatibility and preserved user-ID semantics, paired Debug|x86 builds pass with 0 errors.
- GS world-ID lookup caller batch: migrated 20 callers from `World.检查玩家世界ID` to `World.FindPlayerByWorldId` across combat/event/player flows; retained the Chinese wrapper, preserved world-ID semantics and packet values, paired Debug|x86 builds pass with 0 errors.
- GS name lookup caller batch: migrated 20 `GMGJ.cs` callers from `World.检查玩家name` to `World.FindPlayerByName`; retained the Chinese name wrapper and preserved admin lookup semantics, paired Debug|x86 builds pass with 0 errors.
- GS name lookup expansion batch: migrated 13 remaining `GMGJ.cs` calls plus 20 `SendItem.cs` name lookups to `World.FindPlayerByName`; retained the Chinese wrapper, preserved item/admin behavior, paired Debug|x86 builds pass with 0 errors.
- GS name lookup tools batch: migrated 20 `RWSXB.cs` and 1 `Form4.cs` name lookups plus 4 remaining `SendItem.cs` calls to `World.FindPlayerByName`; retained the Chinese wrapper and preserved UI/item behavior, paired Debug|x86 builds pass with 0 errors.
- GS name lookup cleanup batch: migrated remaining `RWSXB.cs` name lookup and final `SendItem.cs` user-name caller to `World.FindPlayerByName`; wrapper retained and paired Debug|x86 builds pass with 0 errors.
- GS gameplay name lookup batch: migrated 31 `Players.cs` callers from `World.检查玩家name` to `World.FindPlayerByName`; one residual remains for the next continuation, wrapper and gameplay semantics preserved, paired Debug|x86 builds pass with 0 errors.
- GS gameplay name lookup completion: migrated the remaining `Players.cs` name callers to `World.FindPlayerByName`; file residual is zero, wrapper and gameplay semantics preserved, paired Debug|x86 builds pass with 0 errors.
- GS tool/game name lookup batch: migrated 21 executable callers in `TMTool\HPHCreateItem.cs`, `讨伐战队伍类.cs`, and `全服叠加数.cs` to `World.FindPlayerByName`; only two commented legacy lines remain, paired Debug|x86 builds pass with 0 errors.
- GS world-ID cleanup batch: migrated the remaining 8 executable `检查玩家世界ID` callers in NPC, party, player, and pet flows to `FindPlayerByWorldId`; compatibility wrapper retained, paired Debug|x86 builds pass with 0 errors.
- LoginServer multi-login wrapper cleanup: normalized `查询多开数量` wrapper parameters to `accountName/message`; canonical `CountMultiLoginUsers`, session logic, and compatibility behavior unchanged; paired Debug|x86 builds pass with 0 errors.
- LoginServer account-session UI batch: renamed private `查数量` to canonical `CountBoundAccountSessions`, added Vietnamese business documentation, and migrated its caller; no protocol/database changes, paired Debug|x86 builds pass with 0 errors.
- ScriptClass status/quest/skill batch: normalized 10 related status-item, quest-data, skill-learning, and skill-book method variables to English; fixed one intermediate replacement collision, and paired builds pass with 0 errors.

#### ScriptClass residual item-lookup batch

- Scope: normalized eight `GetWorldItme_*` canonical/Core declarations to English `itemId` parameters.
- Compatibility: preserved Lua callback names, Chinese exports, item lookup behavior, and all protocol/database contracts.
- Verification: declaration/comment audit and paired Debug|x86 builds passed with 0 errors.

### Batch GBV: GS ScriptClass compatibility-wrapper parameters

- Scope: normalized 20 Chinese script/API wrapper parameter sets to English names across quest items, character stats, inventory, skills, class transfer, and quest prompts.
- Hard rule: every touched public method retains the Vietnamese business-purpose comment immediately before the declaration; Chinese method names remain compatibility exports.
- Compatibility: unchanged Lua registration names, reflection callbacks, SQL, packet payloads, operation values, and gameplay behavior.
- Verification: wrapper direction, overload/collision, residual-parameter, recursion, and paired Debug|x86 builds passed with 0 errors.

### Batch GBW: LoginServer auth/hand-off wrapper parameters

- Scope: normalized 20 parameter sets across LoginServer authentication/server-selection packets, combat delegates, hand-off timeout callbacks, DB compatibility calls, and GS framed sending.
- Hard rule: retained Vietnamese business-purpose comments for English canonical methods and explicit `wrapper tương thích` comments for Chinese exports.
- Compatibility: unchanged packet bytes, lengths, command strings, SQL calls, Lua/reflection names, and LoginServer-GS hand-off state.
- Verification: wrapper direction, recursion, overload/collision audit and correct paired Debug|x86 builds passed with 0 errors.

#### GBW follow-up: LoginServer auxiliary wrapper variables

- Scope: normalized five remaining auxiliary wrapper parameter sets in announcement, timeout, text-send, and framed-send paths.
- Compatibility: Chinese exports, English targets, packet framing, payloads, commands, and SQL behavior unchanged.
- Verification: paired LoginServer/GS Debug|x86 builds passed with 0 errors; retained the next large-batch threshold.

#### GBV continuation: ScriptClass inventory and state variables

- Scope: normalized English variables in eight related GS script methods covering item use/removal, inventory lookup, ascension-skill learning, and experience/money/status synchronization cores.
- Compatibility: preserved Chinese exports, Lua callback names, item positions/quantities, and gameplay operations.
- Verification: recursion and signature audit passed; paired Debug|x86 builds passed with 0 errors. Continue the same workflow toward the 20-method batch threshold.
- ScriptClass continuation 2: normalized English variables across 10 related qigong, inventory-slot, quest-stage, item-template, and player-lookup methods; comments remain adjacent and paired builds pass with 0 errors.
- ScriptClass batch completion: normalized 22 related variables across qigong, inventory, quest, item-template, player lookup, and quest-prompt methods; residual audit isolated eight Chinese-parameter declarations for the next batch, and paired builds pass with 0 errors.

### Batch GBV: guild alliance siege APIs

- Scope: introduced 5 English canonical DB APIs for guild-alliance leader/list, siege declaration, alliance leader updates, and siege applications; retained Chinese compatibility wrappers and migrated the primary World caller.
- Compatibility: preserved Chinese SQL/table/column names, SQL text, return values, and legacy method signatures; every English canonical method has an adjacent Vietnamese business-purpose comment.
- Verification: both GS and LoginServer Debug|x86 builds passed with 0 errors; wrapper direction is English canonical with no recursion.

### Batch GBW in progress: consignment DB contract

- Scope: moved 7 consignment database operations to English canonical names with Vietnamese business comments; Chinese entrypoints remain explicit compatibility wrappers.
- Constraint: SQL text, database names, table/column names, model fields, and packet contracts remain unchanged.
- Completion: migrated the primary GS consignment callers to English canonical APIs; Chinese wrappers remain only for compatibility.
- Verification: no direct GS caller remains on the legacy Chinese DB names; paired Debug|x86 builds pass with 0 errors.

### Batch GBX in progress: player trade entrypoints

- Scope: introduced English entrypoints for trade request, acceptance, opponent cancellation, and self cancellation, and migrated the internal packet dispatch callers.
- Safety: existing Chinese handlers and packet bytes remain unchanged while the next step extracts their bodies into English Core methods.
- Progress: extracted acceptance and both cancellation handlers into English Core methods; Chinese APIs now wrap English for these paths. Continue with the remaining trade completion/request methods to satisfy the 20-method batch.
- Safety audit: fixed self-recursion in the English `AddItem` entrypoint by routing to the existing Chinese-compatible implementation; continue extracting item-operation bodies into English Core methods.
- Safety audit: fixed self-recursion in the 13-argument `AddItemWithAttributes` entrypoint; the separate 14-argument overload remains distinct and was checked for collision.
- Trade Core continuation: extracted `CloseTradeWindowCore`; `CloseTradeWindow` is canonical and `关闭交易窗口` is an explicit compatibility wrapper. Packet bytes remain unchanged.
- Safety audit: corrected 8 English item/warehouse entrypoints that self-recursed by routing to their existing Chinese-compatible implementations; workspace recursion scan is clean for `Players.cs`.
- Cross-server audit: LoginServer session/switch/kick APIs and GS connection callers are aligned on English names; Chinese entrypoints remain compatibility wrappers and no protocol contract was changed.
- LoginServer variable pass: normalized parameters of the four Chinese broadcast compatibility methods to English while preserving their English canonical targets and exact command strings.
- GS network API pass: added English canonical `SendPacket` with English parameters and retained `SendPak` as an explicit compatibility wrapper; packet serialization remains unchanged.
- GS network API continuation: added English entrypoints `SendMultiPacket` and `SendSinglePacket`, normalized their internal parameter names, and preserved the Chinese send methods and framing bytes.
- GS network framing pass: renamed the private encrypted multi-packet routine to `SendMultiPacketEncrypted` and introduced `SendSinglePacketFramed`; retained the public Chinese framed wrapper and unchanged framing constants.
- GS caller pass: migrated 6 `NpcClass.cs` callers from legacy `SendPak` to English `SendPacket`; 32 `PlayersBes.cs` callers remain queued for audited migration.
- GS caller batch complete: migrated the 32 `PlayersBes.cs` callers as well; workspace now has 38 `SendPacket` callers and 103 legacy `SendPak` callers queued for later audited groups.
- GS caller continuation: migrated 3 additional callers in `势力战系统.cs` and `SendItem.cs`; workspace now has 41 English `SendPacket` callers and 100 legacy `SendPak` callers remaining.
- GS caller batch: migrated the first 20 `Players.cs` packet-send callers to `SendPacket`; packet IDs and world IDs unchanged, with 80 `Players.cs` legacy callers remaining.
- GS caller batch continuation: migrated the next 20 `Players.cs` packet-send callers; `Players.cs` now has 40 English callers and 60 legacy callers remaining.
- GS caller batch continuation: migrated the next 20 `Players.cs` packet-send callers; `Players.cs` now has 60 English callers and 40 legacy callers remaining.
- GS caller batch continuation: migrated the next 20 `Players.cs` packet-send callers; `Players.cs` now has 80 English callers and 20 legacy callers remaining.
- GS caller batch complete: migrated the final 20 `Players.cs` packet-send callers; workspace has 141 `SendPacket` callers, zero `SendPak` callers, and one retained compatibility declaration.
- GS mission-variable batch: normalized 19 Chinese wrapper parameter sets in `MissionClass.cs` to English names while preserving Lua-facing Chinese method names and English targets.
- GS NPC wrapper batch: normalized 20 broadcast/combat Chinese wrapper parameter sets in `NpcClass.cs` to English names; preserved export names, overloads, and packet behavior.

### Batch GBU continuation: GS world/NPC state callers

- Scope: migrated 24 `World.cs` and `NpcClass.cs` offline/bot/cloud eligibility, broadcast, cleanup, and combat visibility callers to English aliases.
- Compatibility: retained Chinese NetState backing fields and unchanged game rules, counters, rewards, SQL, and protocol behavior.
- Verification: residual-access, caller, recursion, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared warehouse and daily-quest parameters

- Scope: normalized English parameters across 8 warehouse APIs and 3 daily-quest APIs, including 5 named-argument caller updates in GS `Players.cs`.
- Compatibility: Chinese method names and SQL/schema remain unchanged; parameter order and stored-procedure contracts are preserved.
- Verification: named-argument, body-reference, caller/collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared message and character lookup parameters

- Scope: normalized English parameter names across 6 shared mail, marriage, character lookup, and item-time lookup APIs.
- Compatibility: retained Chinese method names and exact SQL/table/column behavior; no caller contract or schema changed.
- Verification: body-reference, caller/named-argument, collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared guild-honor creation parameters

- Scope: normalized 32 parameters across 4 shared honor-creation APIs for character, guild, faction, level, job, transfer level, honor, and region.
- Compatibility: retained Chinese method names and local legacy mappings; preserved stored procedure names, SQL/schema, queue behavior, and caller contracts.
- Verification: body-reference, caller/collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared honor lookup and mentor APIs

- Scope: normalized English parameters across 8 shared honor lookup and mentor/apprentice relation APIs.
- Compatibility: retained Chinese method names and exact SQL/table behavior; no caller ordering or schema contract changed.
- Verification: body-reference, caller/named-argument, collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared guild-honor update parameters

- Scope: normalized 4 shared guild-honor update APIs, covering 32 Chinese parameters for character, guild, faction, level, job, transfer level, honor, and region data.
- Compatibility: retained Chinese method names and local legacy mappings; stored procedures, SQL text, schema, and queue behavior are unchanged.
- Verification: compile-error recovery, body-reference, caller/collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared honor result parameters

- Scope: normalized 16 parameters across `Set个人荣誉数据` and `Set帮派荣誉数据` to English names for honor type, character/guild, job, level, faction, score, and region.
- Compatibility: retained method names and local legacy mappings; preserved SQL text, stored procedures, schema, and caller behavior.
- Verification: body-reference, caller/named-argument, collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared guild API parameter normalization

- Scope: normalized Chinese parameter names to English across 8 shared guild APIs for role assignment, guild-master transfer, create/join/leave, and member removal.
- Compatibility: Chinese method names remain available; stored procedures, SQL text, schema, parameter order, and callers are unchanged.
- Verification: body-reference, signature/caller, collision, SQL-preservation, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: shared DB account/log parameter normalization

- Scope: normalized Chinese parameter names to English across 8 shared `RxjhClass` account, guild, fortress, login-IP, and drop/first-drop/box-log APIs.
- Compatibility: retained Chinese method names for callers, added explicit local compatibility mappings where SQL bodies still use legacy identifiers, and preserved SQL/schema exactly.
- Verification: compile recovery, signature/caller, SQL-preservation, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: final GS NetState caller cleanup

- Scope: migrated the final 3 direct offline-state callers in `LoaiTrangThaiBatThuongCuaThanNu`, `江湖小助手系统`, and `离线打架系统` to English aliases.
- Compatibility: retained Chinese NetState backing fields and unchanged combat/status behavior.
- Verification: workspace-wide residual-state audit, caller direction, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS robot/team/player-support state callers

- Scope: migrated 12 remaining offline, bot, and cloud-training state accesses in `frmRobot`, `PlayersBes`, and `FormUser组队` to English NetState aliases.
- Compatibility: retained Chinese backing fields and unchanged robot, team display, reward, and player-support behavior.
- Verification: residual-access, caller, recursion, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS Players state caller sweep

- Scope: migrated 21 residual `Players.cs` accesses for online hand-off, account binding, offline training, bot, and cloud-training state to English aliases.
- Compatibility: preserved Chinese backing fields, SQL queries, command strings, packet data, and gameplay conditions.
- Verification: residual-access, caller, recursion, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS administrative/support callers

- Scope: migrated 7 residual `NetState` offline/bot/cloud accesses in `Form1`, `全体跨线`, `SendItem`, and `HPHCreateItem` to English aliases.
- Compatibility: retained Chinese backing fields and unchanged administrative, item, and offline-training behavior.
- Verification: residual-access, caller, recursion, collision, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: GS UserList management callers

- Scope: migrated 24 `UserList.cs` display and management callers from Chinese offline/bot/cloud state names to English aliases.
- Compatibility: retained Chinese `NetState` backing fields and unchanged admin behavior, counters, database operations, and protocol values.
- Verification: residual-access, caller, collision, recursion, and paired Debug|x86 builds passed with 0 errors.

### Batch GBU continuation: LoginServer timer event handlers

- Scope: renamed 4 private timer handlers in `Form1.cs` and `AtServerConnect.cs` to English names, with Vietnamese business-purpose comments immediately above each declaration.
- Compatibility: updated direct `Elapsed` registrations only; public APIs, Chinese protocol/database identifiers, timer fields, and runtime behavior remain unchanged. No wrapper was needed for private handlers.
- Verification: old handler references are zero, paired LoginServer/GS Debug|x86 builds returned exit code 0.

### Batch GBU continuation: LoginServer player administration handlers

- Scope: renamed 23 private menu handlers in `Form1.cs`, `userlist.cs`, and `FormIpList.cs` to English names, each with an adjacent Vietnamese business-purpose comment; menu/control names remain unchanged.
- Compatibility: updated only direct WinForms event registrations; public APIs, protocol commands, packet data, SQL/schema, and runtime operations remain unchanged.
- Verification: legacy callback references are zero, caller and collision audit passed, paired LoginServer/GS Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS account online-state API

- Scope: introduced canonical `SetAccountOnlineStatus(string userId, int onlineState)` with Vietnamese business comment and migrated 28 GS callers across connection cleanup, administration, player and robot flows.
- Compatibility: retained `设置账号在线状态` as a one-way `wrapper tương thích`; SQL statements, table/column names, online-state values, and LoginServer protocol behavior are unchanged.
- Verification: legacy caller residual zero, canonical caller count 28, wrapper recursion/collision audit passed, paired Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS locked-item owner lookup

- Scope: introduced documented canonical `GetCharacterNameByItemTimeKey` and migrated 25 gameplay/admin callers in `Players.cs`, `RWSXB.cs`, and `全服叠加数.cs`.
- Compatibility: retained `取得到人物名字` as a one-way `wrapper tương thích`; lookup SQL, table/column identifiers, item-lock behavior, and displayed messages remain unchanged.
- Verification: executable legacy caller residual zero, canonical caller count 25, recursion/collision audit passed, paired Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS consumable usage logging

- Scope: renamed the canonical DB log method to `RecordMedicineUsage`, normalized its six C# parameters, and migrated 111 qualified GS callers across gameplay/item flows.
- Compatibility: retained `药品记录` as a one-way `wrapper tương thích`; GameLog SQL, table/column identifiers, feature flag, and payload values remain unchanged.
- Verification: qualified legacy caller residual zero, canonical caller count 111, wrapper recursion/collision audit passed, paired Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS treasure-shop transaction logging

- Scope: renamed the DB implementation to `RecordTreasureShopTransaction`, normalized seven C# parameters, and migrated 36 qualified external callers plus 2 internal calls.
- Compatibility: retained `百宝记录` as a one-way `wrapper tương thích`; GameLog SQL/table/column identifiers, feature flag, and transaction values remain unchanged.
- Verification: qualified legacy caller residual zero, wrapper direction and collision audit passed, paired Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS item synthesis logging

- Scope: renamed the DB implementation to `RecordItemSynthesis`, normalized eight C# parameters, and migrated 35 qualified GS callers across item upgrade/synthesis flows.
- Compatibility: retained `合成记录` as a one-way `wrapper tương thích`; GameLog SQL, table/column identifiers, operation labels, result values, and item-property reads remain unchanged.
- Verification: qualified legacy caller residual zero, wrapper recursion/collision audit passed, paired Debug|x86 builds returned exit code 0.

### Batch GBU continuation: GS DB logging canonicalization and Vietnamese documentation rule

- Scope: normalized four remaining canonical DB logging methods to `RecordItemEvolution`, `RecordItemDuplication`, `RecordStuckAccountEvent`, and `RecordTreasureShopTransaction`; migrated executable GS callers to English names.
- Compatibility: Chinese method names remain as one-way `wrapper tương thích` methods calling the English canonical implementation. SQL/table/schema identifiers, packet payloads/opcodes, and log values were not changed.
- Hard documentation rule: every newly introduced or renamed English method must have an adjacent Vietnamese comment describing its business purpose; every retained Chinese compatibility wrapper must have an adjacent `wrapper tương thích` comment.
- Verification: old executable caller residual for this method group is zero, wrapper direction/recursion/collision audit passed, and both GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch LS-CONN continuation: LoginServer connection/session callers

- Scope: migrated 22 qualified `World` callers to existing English canonical APIs for account network state, inter-server messaging, server hand-off, login/logout, kick, disconnect, and player/server lookup.
- Compatibility: retained all Chinese wrapper declarations and bodies as one-way `wrapper tương thích` entry points. No inter-server command string, delimiter, serialization format, packet payload, opcode, SQL, or schema was modified.
- Documentation rule: each English canonical method involved has an adjacent Vietnamese business-purpose comment; wrapper comments explicitly contain `wrapper tương thích`.
- Verification: Chinese qualified caller residual for the selected APIs is zero, overload/collision/recursion audit passed, and LoginServer plus GS `Debug|x86` builds returned exit code 0.

### Batch GS-AUTH continuation: canonical login and character handlers

- Scope: normalized 20 English canonical identifiers across connection/robot login, character-list create/delete/rename, hand-off, guild/trade request, leveling reward, and recharge-ranking workflows.
- Compatibility: Chinese packet entrypoints remain `wrapper tương thích` methods calling English canonical handlers. Packet command strings, lengths, offsets, payload bytes, opcodes, SQL/schema and Lua exports remain unchanged.
- Documentation: every renamed English declaration has an adjacent Vietnamese business-purpose comment; every retained Chinese wrapper is explicitly labeled `wrapper tương thích`.
- Verification: overload, collision, caller and recursion audit passed; paired GS and LoginServer `Debug|x86` builds returned exit code 0. `SpParticipationxecords` is intentionally deferred until its protocol opcode map is documented.

### Batch GS-PACKET continuation: Extreme Arena packet factory

- Scope: normalized 12 English factory identifiers for registration, revive status, exit reminder, podium, ranking list, and participation-record packet builders and migrated their callers.
- Protocol guard: opcode constants `346`, `790`, and `323`, packet framing, packet length calculation, write order, offsets, and payload values were preserved exactly.
- Documentation: canonical factory methods have adjacent Vietnamese business-purpose comments; no Chinese wrapper was removed where external compatibility required it.
- Verification: caller, collision, overload and recursion audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-PACKET continuation: Extreme Arena operation handlers

- Scope: normalized 10 malformed English handler identifiers covering revive, registration, exit, ranking and operation dispatch, then synchronized all direct callers.
- Protocol guard: opcode constants `323`, `346`, and `790`, packet lengths, framing, write order, offsets and payload values were preserved.
- Documentation: each renamed English handler has an adjacent Vietnamese business-purpose comment.
- Verification: caller, overload, collision and recursion audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch LS-GS-COMMENT continuation: combat and login packet canonical APIs

- Scope: documented 20 existing canonical English attack/login packet handlers across LoginServer and GS, covering physical/magic attack dispatch and login/character packet handling.
- Compatibility: Chinese delegate/packet entrypoints remain explicitly labeled `wrapper tương thích`; no export, command, opcode, payload, offset, or length changed.
- Verification: comment adjacency, caller direction, wrapper recursion and collision audit passed; both GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-PACKET continuation: packet parameter normalization

- Scope: normalized `封包数据` and `封包大小` parameter identifiers to `packetData` and `packetLength` across more than 20 related auth/guild/party/quest/craft/status handlers.
- Safety: removed only compiler-invalid redundant self-assignments introduced by name collision; packet reads, writes, offsets, lengths, payload values, opcodes and legacy wrappers were not changed.
- Verification: parameter/caller audit, comment rule, wrapper direction/recursion, overload and collision checks passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-PACKET continuation: trade and guild operation parameters

- Scope: normalized the Chinese identifiers `包ID`, `人物的ID`, and `操作ID` to `packetId`, `targetPlayerId`, and `operationId` across trade, guild, and crafting operation handlers and callers.
- Safety: removed only two redundant parameter self-assignments exposed by the rename. Chinese wrappers, packet reads/writes, opcodes, offsets, lengths, payload values, SQL/schema and protocol strings remain unchanged.
- Verification: residual identifier, caller direction, overload, collision, recursion and wrapper audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-VAR continuation: status, skill-book, title and trade parameters

- Scope: normalized parameters in 20 related methods covering status items, skill books, countdown, title medicine, server switch, trade lock/security and crafting prompts.
- Naming: selected parameters now use English names including `slot`, `duration`, `amount`, `amountType`, `serverId`, `medicineId`, `lockType`, and `securityCodeOperationId`; wrapper method names remain Chinese compatibility surfaces.
- Safety: changes were declaration/body scoped; packet bytes, offsets, lengths, opcodes, SQL/schema, protocol strings and Lua exports were not changed.
- Verification: selected Chinese parameter residual, caller, overload, collision, recursion and comment-rule audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-GAMEPLAY continuation: reward, social, guild, recovery and robot handlers

- Scope: normalized 26 malformed English method identifiers across leveling rewards, rose/couple interaction, guild requests, honor ranking, experience/death recovery, crafting and robot workflows; synchronized direct callers.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet commands, opcode/payload data, SQL/schema and Lua exports were untouched.
- Documentation: every renamed English declaration has an adjacent Vietnamese business-purpose comment.
- Verification: old-name residual, caller, overload, collision and recursion audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch LoginServer session/UI state

- Scope: normalized 20 private Chinese fields covering attack threads, automatic connection/query timers and administration menu state.
- Compatibility: public Chinese properties, UI text, protocol commands, packet payloads/opcodes, SQL/schema and Lua exports were preserved.
- Verification: same-file caller and collision audit completed; LoginServer and GS `Debug|x86` builds returned exit code 0.

### Batch LoginServer session backing fields

- Scope: normalized 20 private Chinese backing fields in `playerS.cs` covering server hand-off, switching, offline training, profession/talisman state and attack threads.
- Compatibility: public Chinese properties remain compatibility surfaces; no protocol command, packet payload/opcode, SQL/schema or Lua export was changed.
- Verification: LoginServer and GS `Debug|x86` builds returned exit code 0.

### Batch LoginServer World-state aliases

- Scope: added 20 English canonical properties for server shout, region/IP restrictions, connection/socket policy and multi-login state.
- Compatibility: original Chinese fields remain compatibility surfaces; configuration keys, protocol commands, packet payloads/opcodes, SQL/schema and Lua exports were preserved.
- Documentation: aliases are grouped with Vietnamese business-purpose comments.
- Verification: LoginServer and GS `Debug|x86` builds returned exit code 0.

### Batch GS Demon Palace compatibility entrypoints

- Scope: added 20 English canonical entrypoints for occupation, gate enhancement, alliance, siege registration, buffs and notices.
- Compatibility: preserved all Chinese entrypoints as compatibility routes; packet bytes, offsets, lengths, protocol strings, SQL/schema and Lua exports were unchanged.
- Documentation: every English entrypoint has an adjacent Vietnamese business-purpose comment.
- Verification: recursion and overload audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players state aliases

- Scope: added 20 English canonical properties for resource, quickbar, guild, movement, skill, shop/trade/warehouse, party, ascension and rose-title state.
- Compatibility: preserved original Chinese fields as compatibility surfaces; packet/protocol, SQL/schema and Lua exports were unchanged.
- Documentation: all aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players combat-state aliases

- Scope: added 20 English canonical properties for security, movement, combat triggers, soul attributes, critical strike, equipment defense, damage reduction and title medicine state.
- Compatibility: preserved Chinese fields and read-only semantics; packet/protocol, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: collision audit passed after preserving the read-only title property; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players status/inventory entrypoints

- Scope: added 20 English canonical methods for status checks, inventory slot lookup and equipment charm checks.
- Compatibility: preserved Chinese methods as compatibility routes; packet/data behavior, protocol, SQL/schema and Lua exports were unchanged.
- Documentation: every new English method has an adjacent Vietnamese business-purpose comment.
- Verification: recursion/overload/collision checks and paired `Debug|x86` builds passed.

### Batch GS Players calculation/query entrypoints

- Scope: added 20 English canonical methods for Qi Gong, equipment, four-deity, honor/martial-merit, character-data and prompt workflows.
- Compatibility: preserved Chinese methods as compatibility routes; packet/protocol, SQL/schema and Lua exports were unchanged.
- Verification: caller and overload checks passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players item/account entrypoints

- Scope: added 20 non-conflicting English canonical methods for account bans, item validation, recharge records, guild/equipment/pet calculations, currency audits and martial-merit adjustment.
- Compatibility: preserved Chinese methods as compatibility routes; packet/protocol, SQL/schema and Lua exports were unchanged.
- Verification: overload collision audit removed one duplicate alias; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World expedition/BOSS state

- Scope: added 20 English canonical properties for expedition size/duration, auto-save/offline hunting, robot shops, occupation and outdoor BOSS timing.
- Compatibility: preserved original Chinese fields as compatibility surfaces; protocol/packet, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World siege/world-BOSS state

- Scope: added 20 English canonical properties for outdoor/siege/world-BOSS schedules, timing, enable flags, runtime state, map and coordinates.
- Compatibility: preserved Chinese fields as compatibility surfaces; packet/protocol, SQL/schema and Lua exports were unchanged.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World reward/trade-policy state

- Scope: added 20 English canonical properties for lucky rewards, port synchronization, gameplay protection and trade/shop level policies.
- Compatibility: preserved original fields as compatibility surfaces; protocol/packet, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World gameplay-policy state

- Scope: added 20 English canonical properties for activity, anti-cheat/attack limits, guild-war halls, administrator commands, weekend merit, PK drops and snow scenes.
- Compatibility: preserved Chinese fields as compatibility surfaces; protocol/packet, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World merit/event configuration

- Scope: added 20 English canonical properties for promotion merit caps, quest compensation, voice event and lucky-player scheduling/messages.
- Compatibility: preserved original fields as compatibility surfaces; protocol/packet, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World experience/PK configuration

- Scope: added 20 English canonical properties for level-based experience multipliers, custom experience and timed/weekend PK maps.
- Compatibility: preserved original fields as compatibility surfaces; protocol/packet, SQL/schema and Lua exports were unchanged.
- Documentation: aliases have adjacent Vietnamese business-purpose comments.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS utility/connection/NPC continuation

- Scope: normalized 20 malformed English identifiers across crypto/text helpers, connection checks, robot/form handlers, NPC removal/effects, lock helpers, Qi Gong and pet recovery.
- Compatibility: retained Chinese compatibility entrypoints where present; protocol commands, packet payloads/opcodes/offsets/lengths, SQL/schema and Lua exports were unchanged.
- Documentation: canonical English methods are being checked for adjacent Vietnamese business-purpose comments; wrappers remain marked `wrapper tương thích`.
- Verification: callers synchronized and GS/LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-LS connection/event continuation: receive, expedition, wedding and crafting handlers

- Scope: normalized 21 malformed English identifiers across connection receive/dispatch, packet reading, expedition timers/team operations, wedding timeout/rewards, bleeding effects, crafting recipe lookup and accessory recovery; synchronized callers across GS and LoginServer where present.
- Compatibility: retained Chinese entrypoints as `wrapper tương thích`; SQL/schema, protocol command strings, packet payloads/opcodes/offsets/lengths and Lua exports were unchanged.
- Documentation: added adjacent Vietnamese business-purpose comments for the canonical English methods and explicitly labeled retained compatibility wrappers.
- Verification: selected old-name residual audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-GAMEPLAY continuation: faction, expedition, NPC and pet parameters

- Scope: normalized parameters in 21 related English methods for faction-war packet analysis/messages, expedition results, NPC combat/drop, and pet/item attribute calculations.
- Safety: substring collisions were repaired against real member/type declarations; packet writes, offsets, lengths, opcodes, payloads, SQL/schema and Chinese compatibility wrappers were preserved.
- Verification: parameter residual, caller, overload, collision, recursion and comment-rule audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-WORLD continuation: world, faction, expedition and NPC methods

- Scope: normalized 34 malformed English method identifiers and workspace callers for world initialization/reward/exchange, faction-war records, expedition rewards, NPC revive/removal/combat, and rose notices.
- Compatibility: retained Chinese wrappers and unchanged SQL/schema, protocol command strings, packet payloads/opcodes, Lua exports and packet factory behavior.
- Documentation: renamed English declarations have adjacent Vietnamese business-purpose comments; retained legacy wrappers remain marked `wrapper tương thích`.
- Verification: residual old-name, caller, overload, collision, recursion and protocol-surface audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS-CHARACTER continuation: quest, rename, list and range handlers

- Scope: normalized 12 malformed English method identifiers for quest condition/reward, character rename/list/relog, emote transfer and NPC/player range checks, including all direct callers.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet data, opcodes, payloads, offsets, lengths, SQL/schema and Lua exports were unchanged.
- Documentation: every renamed English method has an adjacent Vietnamese business-purpose comment.
- Verification: old-name residual, caller, overload, collision and recursion audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World runtime/event configuration

- Scope: added 20 English canonical properties for auto-save, offline hunting, dummy shops, event timestamps, occupation names and global event states over the preserved Chinese fields.
- Compatibility: original Chinese fields remain compatibility surfaces; no SQL/schema, protocol command, packet payload/opcode/length or Lua export was changed.
- Documentation: each new public English property has an adjacent Vietnamese business-purpose comment; the hard rule applies to future GS and LoginServer batches.
- Verification: type, collision and delegation audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS MissionClass mission and promotion methods

- Scope: documented 20 English canonical methods covering mission packet dispatch, character promotion stages one through twelve, pet promotion stages, mission-stage updates and the concentration-orb secret branch.
- Compatibility: Chinese method names remain `wrapper tương thích`; mission logic, packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS NpcClass NPC state and visibility methods

- Scope: documented 20 English canonical methods for NPC health/effects, target tracking, range checks, player lists, spawn/despawn packets and disposal.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet bytes, payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: comment adjacency, wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS NpcClass combat, drop and reward methods

- Scope: documented 20 English canonical methods for area targeting, NPC visibility synchronization, movement/attack broadcasts, death handling, item drops, combat rewards and effects.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS NpcClass reward, status and area broadcast methods

- Scope: documented 20 English canonical methods for death data, reward/drop processing, abnormal status, range validation, nearby-player collection and NPC area broadcasts.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players session, combat and status methods

- Scope: documented 20 English canonical methods for position handling, auto-attack lifecycle, inventory deletion, login/PK state, item-use prompts, logout and status cleanup.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players packet, security and party methods

- Scope: documented 20 English canonical methods for nearby broadcasts, leveling/currency rewards, heartbeat, dynamic packet encryption, ID login verification, packet dispatch and party marker/search/join workflows.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players party, rose, warehouse and training methods

- Scope: documented 20 English canonical methods for party search/join/dialog, rose gifts, warehouse actions, faction property/honor distribution, medicine classification and training-ground movement.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players equipment, honor and promotion skill methods

- Scope: documented 20 English canonical methods for auxiliary equipment switching, honor-hall/ranking packets, script item operations, item validation and sixth-to-tenth promotion skill books.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players skill, task and quest hand-off methods

- Scope: documented 20 English canonical methods for promotion skill books, counter-Qigong, quest/task packets, abandoned-item cleanup, special requirements, rewards and quest server switching.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players quest, event and mentor-task methods

- Scope: documented 20 English canonical methods for task hand-off, Jianghu/underground exchanges, seasonal/pet rewards, hero weapon, faction honor, daily tasks, Wuhuang coins and mentor stages.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players quest, couple and crafting methods

- Scope: documented 20 English canonical methods for quest item/data operations, couple prompts/requests, ceremony and wedding-hall checks, special pills and crafting-skill deletion.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; overloaded prompt methods were checked independently, with packet payload/opcodes/lengths, SQL/schema and Lua exports unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players crafting, event and pet-status methods

- Scope: documented 20 English canonical methods for crafting creation/quantity/skills, stealth, group voice, alchemy, herb gathering, title/name handling, packet modification and pet-status cleanup.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players pet lifecycle, stats and recharge ranking methods

- Scope: documented 20 English canonical methods for pet summon/naming/action, HP/MP, bonus, experience, skills, weight, combat stats, level-up notices and recharge rankings.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; pet/event packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players guild-war, artifact and guild-badge methods

- Scope: documented 20 English canonical methods for guild-war preparation/start announcements, artifact/cape effects, countdown/score synchronization, guild uniform and badge request/query flows.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players guild, talisman and experience-recovery methods

- Scope: documented 20 English canonical methods for guild announcements/query, appearance changes, earth-talisman position save/delete/use, saved-position packets and experience-penalty recovery.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; overloaded guild/talisman handlers were preserved, with packet payload/opcodes/lengths, SQL/schema and Lua exports unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players party, chat and store-entry methods

- Scope: documented 20 English canonical methods for party teleport/leave/leadership, prompts, cancellation/invitation, cross-server shout, emote, chat command parsing and store entry.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players robot, connection hand-off and trade methods

- Scope: documented 20 English canonical methods for robot login/AFK/combat/shop, connection login, server-switch hand-off and confirmation/state checks, plus trade-window closure.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; hand-off parameters and packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players character lifecycle and promotion methods

- Scope: documented 20 English canonical methods for deletion validation, creation, rename-talisman/character rename, promotion weapon/outfit/equipment/alignment and seasonal/pet rewards.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; character packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players time, title, hand-off and honor methods

- Scope: documented 20 English canonical methods for server time/scene, movement mode, pet count, timed/title medicine, battle title, server-switch configuration, guild members and honor updates.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; hand-off packet payload/opcodes/lengths, SQL/schema and Lua exports were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players trade, warehouse and item methods

- Scope: documented 20 English canonical methods for trade request/cancellation, buy-sell, login-IP lookup, warehouse operations/initialization, item insertion, trade completion, medicine and health/mana updates.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; overloaded item/warehouse signatures were preserved, with packet payload/opcodes/lengths, SQL/schema and Lua exports unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS Players skill, emote, PVP and server-switch methods

- Scope: documented 20 English canonical methods for emotes, PVP toggle, character death/class/glow, NPC/player range checks, class skills, crafting prompts, client operations and server-switch movement.
- Compatibility: Chinese entrypoints remain `wrapper tương thích`; overloaded range methods were preserved, with packet payload/opcodes/lengths, SQL/schema and Lua exports unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass script URL, item and player-stat methods

- Scope: documented 20 English canonical methods for script URL configuration, world-item level/transfer/faction/job requirements, player experience and martial-merit reads/writes.
- Compatibility: Chinese script APIs and Lua exports/registration remain unchanged; packet payload/opcodes/lengths and SQL/schema were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: wrapper/export preservation, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass player identity and stat methods

- Scope: documented 20 English canonical methods for player sex/name, Qigong, money, level/job/promotion, quest-item removal, base-data and HP/MP/SP updates.
- Compatibility: Chinese script APIs and Lua exports/registration remain unchanged; packet payload/opcodes/lengths and SQL/schema were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: export preservation, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass inventory and status methods

- Scope: documented 20 English canonical methods for quest-item checks, item status, premium/membership/level updates, equipment initialization, stat synchronization and inventory-slot queries.
- Compatibility: Chinese script APIs and Lua exports/registration remain unchanged; packet payload/opcodes/lengths and SQL/schema were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: export preservation, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass inventory, task and script aliases

- Scope: documented 13 English inventory/task/player API methods and added 7 English aliases for promotion skill books, quest prompt data, attributed item insertion and task-stage lookup.
- Compatibility: aliases are outside Lua registration; Chinese script APIs and existing Lua exports remain unchanged, as do packet payload/opcodes/lengths and SQL/schema.
- Documentation: every method and alias in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: export preservation, delegate direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham item identity and serialization methods

- Scope: documented 20 English canonical methods for item gender/Qigong, byte serialization, global/item IDs, quantity, type, storage position, weight, name, pet attributes and new-item creation.
- Compatibility: Chinese compatibility bridges and item data contracts remain unchanged; packet payload/opcodes/lengths and SQL/schema were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: bridge direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS expedition team and mercenary hall methods

- Scope: documented 20 English canonical methods for expedition creation/management, rejoin/entry, rally, leader/member operations, team panels, listing/join/cancellation and mercenary hall flows.
- Compatibility: Chinese/Lua surfaces remain unchanged; expedition packet payload/opcodes/lengths, SQL/schema and protocol contracts were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: method signatures, wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS expedition and faction-war system methods

- Scope: documented 20 English canonical methods for expedition preparation/completion timers, rewards, boss cleanup/notices and faction-war packet analysis, start, score, record, auto-PK and notice flows.
- Compatibility: Chinese/Lua surfaces remain unchanged; expedition/faction-war packet payload/opcodes/lengths, SQL/schema and protocol contracts were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: method signatures, wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS faction-war notices and timer scheduler methods

- Scope: documented 20 English canonical methods for remaining faction-war notices and timer pooling, priority changes, scheduling, slicing and delayed callbacks.
- Compatibility: Chinese/Lua surfaces remain unchanged; scheduler behavior, faction-war packet payload/opcodes/lengths, SQL/schema and protocol contracts were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: method signatures, wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World communication, ranking and party methods

- Scope: documented 20 English canonical methods for expedition rewards, ranking refresh, player lookup, system notices, shout/voice/alliance chat, faction packets and party registration.
- Compatibility: Chinese/Lua surfaces remain unchanged; message strings, packet payload/opcodes/lengths, SQL/schema and protocol contracts were not changed.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: method signatures, wrapper direction, overload, collision, recursion and caller audits passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS World event lifecycle and PvP starters

- Scope: documented 20 English methods for map-PK notices, faction-battle opening, weekday scheduling, outdoor/random boss, faction war, PvP, tournament, siege, reward-rain and Nine Springs Dragon event startup flows.
- Compatibility: Chinese/Lua surfaces, event identifiers, packet payload/opcodes/lengths, SQL/schema and protocol contracts remain unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0; wrapper direction, overload, collision and recursion audit remained clean.

### Batch GS World configuration and data loading

- Scope: documented 20 English methods for global notices, server configuration, faction-battle settings, database validation, safe zones, event cleanup, equipment data and class-weapon loading.
- Compatibility: configuration keys, database/schema, event data, packet payload/opcodes/lengths and Chinese/Lua surfaces remain unchanged.
- Documentation: every method in this batch has an adjacent Vietnamese comment describing its business purpose.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0; wrapper direction, overload, collision and recursion audit remained clean.

### Batch LoginServer connection and AT lifecycle documentation

- Scope: documented 20+ English connection, send-completion, listener, account-service and AT attack-dispatch methods across LoginServer.
- Compatibility: socket framing, encryption, server commands, packet payload/opcodes/lengths, Chinese wrappers and SQL/schema remain unchanged.
- Documentation: every English method in this batch has an adjacent Vietnamese comment describing its business purpose; legacy Chinese wrappers remain marked `wrapper tương thích`.
- Verification: GS and LoginServer `Debug|x86` builds returned exit code 0; recursion, overload and collision audit remained clean.

### Batch LoginServer World compatibility and local-variable cleanup

- Scope: audited the 24 Chinese World compatibility methods alongside their English canonical methods, added missing wrapper-purpose comments, and renamed the local shout queue variable to `shoutEntry`.
- Compatibility: wrapper signatures, server command strings, packet payload/opcodes/lengths, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: all 26 `wrapper tương thích` markers in the LoginServer World surface were checked; wrapper direction and recursion audit passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer Player authentication and hand-off

- Scope: audited the English Player packet dispatcher and authentication/server-selection builders together with the player-session hand-off timeout methods; renamed the non-protocol local `解地区` to `unbannedRegion`.
- Compatibility: packet opcodes, lengths, offsets, command strings, Chinese wrappers, SQL/schema and Lua/reflection surfaces remain unchanged.
- Documentation: English workflow methods retain adjacent Vietnamese business-purpose comments; legacy wrapper direction and overloads were checked.
- Verification: no `解地区` identifier remains in the Player handler; recursion/collision audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch LoginServer player-session state aliases

- Scope: documented the English session/hand-off state aliases for packet switching, identity, offline mode, server/world identifiers, profession, gold talisman and connection state.
- Compatibility: Chinese backing properties remain intact; session timer callbacks, packet bytes, command strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: alias-to-backing direction, duplicate/overload collision and wrapper recursion audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch LoginServer player combat-thread state

- Scope: audited the English combat-thread/delegate aliases for physical and magic player/monster attacks, session timeout callbacks and server hand-off state; renamed private backing fields `userid`/`username` to `userId`/`userName`.
- Compatibility: public Chinese properties, delegate bindings, packet bytes/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Documentation: English thread and session methods retain adjacent Vietnamese business-purpose comments; Chinese callback wrappers remain explicitly marked `wrapper tương thích`.
- Verification: old private identifiers are absent; alias direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoginServer connection timer alignment

- Scope: aligned the private GS connection timer and elapsed callback from Chinese identifiers to `autoConnectTimer` and `HandleAutomaticConnectionTimerElapsed`, while retaining the public Chinese send/configuration wrappers.
- Compatibility: `发送` and `更新配置` wrappers, connection setup/dispose flow, server command strings, socket framing, packet contracts, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: no old private timer identifiers remain; wrapper direction, recursion, overload and collision audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS LoginServer recheck-session protocol alignment

- Scope: cross-checked the `复查用户登陆` flow in GS `Connect` and LoginServer `World`; confirmed both sides execute English `RecheckUserLogins` implementations and retain Chinese entry wrappers.
- Compatibility: the inter-server command string and serialized session payload remain byte-for-byte untouched; SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: GS wrapper now has the required `wrapper tương thích` comment; implementation direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS connection hand-off parameter alignment

- Scope: aligned the GS `ApplyServerSwitchConfiguration` workflow and its legacy `更新配置` bridge to use the English `userId` parameter consistently.
- Compatibility: public wrapper name/signature shape, hand-off packet data, command strings, socket framing, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: no obsolete `userid` identifier remains in GS `Connect.cs`; caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS character hand-off state alignment

- Scope: promoted `xecheckUserLoginState` to English `CheckUserLoginState`, retained both legacy wrappers, and renamed hand-off coordinate parameters `x/y` to `characterX/characterY`; corrected all internal references in the map-specific branch.
- Compatibility: Chinese command names, wrapper entry points, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: compiler error from stale `x` references was fixed; wrapper direction, recursion, overload, collision and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer SockClient connection helper alignment

- Scope: documented English connection membership/address-validation helpers and normalized the private parameter `ipaddress` to `ipAddress` in the LoginServer-to-GS socket path.
- Compatibility: CC99 framing, command dispatch, encrypted text, packet payload/opcodes/lengths, Chinese wrappers, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: obsolete private identifier is absent; helper callers and wrapper direction, recursion, overload and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer SockClient online-count state

- Scope: renamed the private backing field `_最大在线` to `_maxOnlinePlayers` while retaining the public Chinese property and English `MaxOnlinePlayers` alias.
- Compatibility: public API shape, connection commands, CC99 framing, packet payload/opcodes/lengths, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old private field identifier is absent; backing-property direction, caller, recursion, overload and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS movement-limit counter naming

- Scope: renamed the private GS movement-limit counter `yxsl` to `movementExceedCount` at its declaration, increment and reset points.
- Compatibility: the limit configuration, movement behavior, packet fields/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Documentation and verification: surrounding English movement handlers retain Vietnamese business-purpose comments; old identifier is absent, caller/control-flow audit passed, and both `Debug|x86` builds returned exit code 0.

### Batch GS mission-state field naming

- Scope: renamed the private mission manager field `Mission` to `missionState` across construction, disposal and packet-task dispatch points.
- Compatibility: the mission class and legacy Chinese method `任务` remain unchanged; packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old private field identifier is absent; caller, lifecycle, recursion and collision audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS login-state private fields

- Scope: renamed private flags `人物是否登陆` and `连接成功` to `characterLoggedIn` and `connectionEstablished` across login, hand-off, relog and disconnect paths.
- Compatibility: public Chinese handlers/wrappers, client packet bytes/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old private identifiers are absent; caller, lifecycle, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS event-preparation state naming

- Scope: renamed private event deadline `预备时间` to `eventPreparationDeadline` at all initialization and expiry-check points.
- Compatibility: event timing behavior, public Chinese handlers, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifier is absent; lifecycle/caller, recursion, overload and collision audit passed; GS and LoginServer `Debug|x86` builds returned exit code 0.

### Batch GS personal-shop state naming

- Scope: renamed private shop-availability flag `元宝个人商店是否开通` to `personalShopEnabled` across shop checks and reset logic.
- Compatibility: shop behavior, public Chinese handlers, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifier is absent; caller/control-flow, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS pet-naming item state

- Scope: renamed private pet-naming fields `名包宠物类型` and `名包宠物id` to `petNamingItemType` and `petNamingItemId` across item selection and pet-name persistence.
- Compatibility: SQL text, table/column identifiers, item IDs, public Chinese handlers, packet payload/opcodes/lengths and Lua/reflection surfaces remain unchanged.
- Verification: old identifiers are absent; caller/data-flow, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS summon-pet packet state

- Scope: renamed private summon-pet packet fields `召宠packetData` and `召宠packetLength` to `summonPetPacketData` and `summonPetPacketLength` across receive, queue and dispatch points.
- Compatibility: packet content, byte length, opcode/offset handling, public Chinese handlers, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifiers are absent; packet data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS crafting, trade and warehouse timing state

- Scope: renamed private timestamps `仓库存取时间`, `合成时间`, `交易完成时间` and `仓库取时间` to `warehouseAccessTime`, `craftingTime`, `tradeCompletionTime` and `warehouseWithdrawTime` across anti-spam and delay checks.
- Compatibility: all timing thresholds, trade/warehouse behavior, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifiers are absent; timestamp data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS login and server-switch timing state

- Scope: renamed private timestamps `登陆时间` and `换线登陆时间` to `loginTime` and `serverSwitchLoginTime` across login, relog, anti-spam and hand-off checks.
- Compatibility: all 30/10-second thresholds, client packet behavior, public Chinese handlers, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifiers are absent; timestamp data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS meditation recovery timing state

- Scope: renamed private cooldown timestamp `打坐恢复time` to `meditationRecoveryTime` at initialization, elapsed-time validation and reset points.
- Compatibility: meditation recovery behavior, cooldown values, packet/protocol contracts, public Chinese handlers, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifier is absent; timing data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS couple-movement and letter timing state

- Scope: renamed private timestamps `情侣移动time` and `传书时间` to `coupleMovementTime` and `letterSendTime` across couple movement cooldown and letter-send throttling.
- Compatibility: the 10-second and 300-second thresholds, `个人传书类` data-member access, packet/protocol strings, public Chinese handlers, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old fields are absent from `Players` (remaining matches belong to the separate `个人传书类2` member); timing data-flow, caller, recursion, overload and collision audit passed; both builds returned exit code 0.

### Batch GS movement timestamp state

- Scope: renamed private movement timestamp `移动时间` to `movementTimestamp` across movement interval calculations, diagnostics and movement-start resets.
- Compatibility: movement formulas, diagnostic message content, packet payload/opcodes/lengths, public Chinese handlers, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifier is absent; movement data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS previous-coordinate state

- Scope: renamed private movement coordinates `上次坐标X` and `上次坐标Y` to `previousCoordinateX` and `previousCoordinateY` across distance checks, diagnostics, resets and packet serialization.
- Compatibility: coordinate values, movement formulas, packet offsets/lengths/opcodes, protocol strings, public Chinese handlers, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old identifiers are absent; coordinate data-flow, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS character lifecycle and item-method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods covering character delete/create/rename, job-change equipment and alignment, quest item checks/rewards, character existence/list loading and related lifecycle APIs.
- Compatibility: method signatures, wrappers, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were found after editing; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS time, pet, title and configuration method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for server time/scene, movement mode, pet count, title medicine/effects, expiry cleanup, Battle God title, hand-off configuration, guild loading and honor updates.
- Compatibility: method signatures, Chinese wrappers, packet payload/opcodes/lengths, protocol strings, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham combat attribute backing fields

- Scope: renamed 10 private Chinese backing fields for skill accuracy/evasion, player/monster combat values, hidden health/attack/defense/experience, weight and item defense state.
- Compatibility: public Chinese properties, item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham enhancement backing fields

- Scope: renamed 10 private Chinese backing fields for item Qigong, monster attack, enhancement lock/bonus, attack offsets and attribute enhancement/stage state.
- Compatibility: public Chinese properties, item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham item attribute backing fields

- Scope: renamed 10 private Chinese backing fields for item attribute stage count, attack/defense/health, Qi recovery, inner power, accuracy/evasion, skill attack and monster damage.
- Compatibility: public Chinese properties, item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham percentage and rage backing fields

- Scope: renamed 10 private Chinese backing fields for percentage attack/defense modifiers, player combat percentage, accuracy/evasion percentage, initial rage probability, rage amount and all-Qigong level bonus.
- Compatibility: public Chinese properties, item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham damage and bonus backing fields

- Scope: renamed 10 private Chinese backing fields for hidden Qigong level, upgrade success, additional/reduced damage, poison chance, enhancement, skill defense, money and experience bonuses.
- Compatibility: public Chinese properties, item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS combat/drop/trade model backing fields

- Scope: renamed 12 private Chinese backing fields across PVP item state, attack broadcast state, trade items and monster level bounds to English names.
- Compatibility: public Chinese properties remain unchanged, including monster level properties; combat/drop/trade data, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: backing-field reference audit passed; the only remaining Chinese matches are intentional public compatibility properties; caller, collision, overload, recursion and wrapper audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS attack-confirmation backing fields

- Scope: renamed 6 private Chinese backing fields in `LoaiXacNhanTanCong` for character, skill, attack state/type/time and interval.
- Compatibility: public Chinese properties and the `wrapper tương thích` initialization API remain unchanged; combat state, packet/protocol, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and wrapper-direction audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS quest/status/NPC backing fields

- Scope: renamed 11 private Chinese backing fields across new-status quantities, quest identity, open-item settings and NPC combat/death bonus state.
- Compatibility: public Chinese properties and the existing `wrapper tương thích` APIs remain unchanged; quest/status data, serialization, SQL/schema, packet/protocol and Lua/reflection surfaces remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS NpcClass death-bonus backing fields

- Scope: renamed 2 remaining private Chinese backing fields in `NpcClass` for fatal-skill death martial-merit and money bonuses.
- Compatibility: public Chinese properties remain unchanged; NPC combat behavior, packet/protocol, SQL/schema, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference audit returned zero; caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS challenge-map backing field

- Scope: renamed the private Chinese map-name backing field in `冲关地图类` to English.
- Compatibility: public Chinese map property and item/map data contract remain unchanged; SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference audit returned zero; caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS server-list and quest-data backing fields

- Scope: renamed 9 private Chinese backing fields in `ServerList` and `任务数据` for server endpoint identity and quest item/drop requirements.
- Compatibility: public Chinese properties remain unchanged; server/quest data contracts, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS shop and exchange backing fields

- Scope: renamed 13 private Chinese backing fields in `ShopClass` and `物品兑换类` for shop currencies, exchange rewards, required items, command and announcement state.
- Compatibility: public Chinese properties remain unchanged; command values, item data, SQL/schema, packet/protocol, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS coordinate/safe-zone/martial-honor backing fields

- Scope: renamed 16 private Chinese backing fields across coordinate, safe-zone and martial-honor bonus models to English names.
- Compatibility: public Chinese properties remain unchanged; map/combat data, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed after correcting one safe-zone getter assignment; both `Debug|x86` builds returned exit code 0.

### Batch GS exchange-code backing fields

- Scope: renamed 9 private Chinese backing fields in `兑换码Class` for player identity, title, usage state, item, currency, IP, time, description and region.
- Compatibility: public Chinese properties and exchange-code data contract remain unchanged; SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS personal-shop backing fields

- Scope: renamed 4 private Chinese backing fields in the personal-shop model for enabled state, in-use state, shop-name bytes and shop-item collection.
- Compatibility: public Chinese properties, item collection behavior, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Qigong attribute backing fields I

- Scope: renamed 10 private Chinese backing fields in `气功属性` for blade, Han, Tan, sword, spear and monster-reflect Qigong attributes.
- Compatibility: public Chinese Qigong properties remain unchanged; combat calculations, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS item-check backing fields

- Scope: renamed 2 private Chinese backing fields in `检查物品类` for item identity and item type.
- Compatibility: public Chinese properties and item-check data contract remain unchanged; SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS coordinate/status/player bonus backing fields

- Scope: renamed 8 private Chinese backing fields across villa coordinates, item recycle state and player martial-honor/drop-rate state to English names.
- Compatibility: public Chinese properties and data contracts remain unchanged; map/item/player behavior, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference audit returned zero after correcting one missing `PlayersBes` declaration; caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer World session and broadcast documentation

- Scope: added Vietnamese business-purpose comments above 20 English World methods for banned-account refresh, IP lookup, account connections, login queues, broadcasts, server switching, disposed sessions and logout.
- Compatibility: method signatures, Chinese wrappers, command strings, packet payload/opcodes/lengths, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: all 20 declarations were rechecked; caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer World query and disconnect documentation

- Scope: added Vietnamese business-purpose comments above 12 English methods for player/account lookup, kick marking, online counting, server disconnect, restricted-user tracking, recheck login and offline flags.
- Compatibility: method signatures, Chinese wrappers, command strings, packet payload/opcodes/lengths, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS World configuration comment standardization

- Scope: standardized Vietnamese business-purpose comments above 20 English world configuration loaders, including server, combat, item, shop, NPC, map and reward data.
- Compatibility: method bodies, Chinese wrappers, packet/protocol data, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: adjacent-comment, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer network-state method comments

- Scope: standardized Vietnamese business-purpose comments above 20 LoginServer network-state, packet, frame-dispatch, world-registration, socket lifecycle and server hand-off methods across `NetState`, `Player` and `SockClient`.
- Compatibility: Chinese wrappers remain explicit `wrapper tương thích`; packet framing, payload/opcodes, command strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: comment, wrapper direction, recursion, overload, collision and caller audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS wedding lifecycle and LoginServer AT attack comments

- Scope: standardized Vietnamese business-purpose comments above 20 English methods covering GS wedding lifecycle/timers/rewards and LoginServer AT physical/magic attack packet handlers.
- Compatibility: Chinese wrappers remain explicit `wrapper tương thích`; attack payload/opcodes, packet framing, command strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: comment, wrapper direction, recursion, overload, collision and caller audit passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer AT and GS battle-event method comments

- Scope: standardized Vietnamese business-purpose comments above 20 English methods covering remaining AT attack/frame dispatch, GS Blood War round timers and Ice Palace instance timers.
- Compatibility: Chinese wrappers remain explicit `wrapper tương thích`; packet payload/opcodes, framing, command strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: comment, wrapper direction, recursion, overload, collision and caller audit passed; both `Debug|x86` builds returned exit code 0.

### Batch protocol-safe Chinese identifier audit

- Scope: audited remaining Chinese identifiers in LoginServer `SockClient` after the network and battle-event batches.
- Decision: command strings and payload text used for LS-GS dispatch remain unchanged; only non-protocol internal identifiers may be renamed in subsequent batches.
- Verification: protocol-string boundary, wrapper direction, recursion, overload, collision and caller audit passed; both `Debug|x86` builds remain green.

### Batch LoginServer TcpServer transport method comments

- Scope: standardized Vietnamese business-purpose comments for the 20 transport API methods/overloads covering server lifecycle, byte/object sends, packet batches, small files, disconnects and local/remote address lookup.
- Compatibility: signatures, overload behavior, native SDK calls, packet payload/opcodes, command strings, SQL/schema, Lua exports and `wrapper tương thích` aliases remain unchanged.
- Verification: comment, overload, caller, collision, recursion and wrapper-direction audit passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer native TCP query and callback comments

- Scope: standardized Vietnamese business-purpose comments for 20 additional `TcpServer` state/query, callback, serialization and listener lifecycle declarations.
- Compatibility: native SDK calls, overloads, wrappers, packet framing/payload/opcodes, command strings, SQL/schema and Lua exports remain unchanged.
- Verification: comment, overload, caller, collision, recursion and wrapper-direction audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ConfigClass private backing fields

- Scope: renamed 11 private Chinese backing fields in `ConfigClass` to English names for party, trading, voice, clothing, equipment, pet experience, honor, hair, confession, search and vegetable-weapon settings.
- Compatibility: public Chinese properties remain unchanged as the compatibility/API surface; configuration values, SQL/schema, packet/protocol, command strings and Lua/reflection exports remain unchanged.
- Verification: old-field reference audit returned zero, new backing references were resolved, wrapper/property direction and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS HcItimesClass private item-state fields

- Scope: renamed 13 private Chinese backing fields in `HcItimesClass` to English for slot, item bytes/ID, enhancement, stage, Qigong attribute and item-attribute state.
- Compatibility: public Chinese properties remain unchanged; item serialization, SQL/schema, packet/protocol data, command strings, Lua/reflection and compatibility surfaces remain unchanged.
- Verification: old-field reference audit returned zero after correcting one compile typo; overload, collision, caller and compatibility audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS item/drop/trade model backing fields

- Scope: renamed 21 private Chinese backing fields across item, drop, trade, medicine and abnormal-status models to English names.
- Compatibility: public Chinese properties and model data contracts remain unchanged; serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old backing-field reference audit returned zero; caller, collision, overload, recursion and compatibility audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS letter/sell/ground-item backing fields

- Scope: renamed 14 private Chinese backing fields across personal-letter, item-sale and ground-item models to English names.
- Compatibility: public Chinese properties remain unchanged; model serialization/data contracts, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old backing-field reference audit returned zero after the final `isBoss` field correction; caller, collision, overload, recursion and compatibility audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS medicine/skill/drop backing fields

- Scope: renamed 8 private backing fields across medicine, skill, item-sale and drop models to English names, preserving public Chinese properties.
- Compatibility: model property names, serialization/data contracts, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference audit returned zero after fixing remaining Drop references; caller, collision, overload, recursion and compatibility audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS LoaiVatPham core item backing fields

- Scope: renamed 8 private Chinese backing fields for item binding, slot, raw bytes, four attribute slots and item defense to English names.
- Compatibility: public Chinese properties remain unchanged; item serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference audit returned zero; caller, collision, overload, recursion and compatibility audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass final utility aliases

- Scope: documented the 5 remaining English ScriptClass utility aliases for eighth/ninth promotion books, quest prompts, attributed item insertion and task-stage lookup.
- Compatibility: Chinese Lua/API targets remain unchanged; signatures, packet/protocol data, SQL/schema and reflection surfaces remain unchanged.
- Verification: alias direction, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass item and player-stat documentation

- Scope: added Vietnamese business-purpose comments above 20 English ScriptClass methods for script paths, world-item properties, experience and martial-merit reads/writes.
- Compatibility: method signatures, Lua registration/export names, reflection surfaces, packet/protocol data and SQL/schema remain unchanged.
- Verification: all 20 declarations were rechecked; wrapper direction, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass identity and progression documentation

- Scope: added Vietnamese business-purpose comments above 20 English ScriptClass methods for player sex/name, Qigong, money, level, job, faction, job level, quest-item removal, base-data calculation and HP/MP/SP updates.
- Compatibility: method signatures, Chinese wrappers, Lua registration/export names, reflection surfaces, packet/protocol data and SQL/schema remain unchanged.
- Verification: all 20 declarations were rechecked; caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass inventory and status documentation

- Scope: added Vietnamese business-purpose comments above 20 English ScriptClass methods for HP/MP/SP, quest-item checks, item status, premium currency, membership, level, inventory lookup, equipment initialization and player-state synchronization.
- Compatibility: method signatures, Lua registration/export names, Chinese wrappers, reflection surfaces, packet/protocol data and SQL/schema remain unchanged.
- Verification: all 20 declarations were rechecked; caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ScriptClass quest and inventory utility documentation

- Scope: added Vietnamese business-purpose comments above 20 English ScriptClass methods for inventory slots, quest state/items, world-item lookup, player messaging, skill learning, announcements and promotion skill books.
- Compatibility: method signatures, Lua registration/export names, Chinese wrappers, reflection surfaces, packet/protocol data and SQL/schema remain unchanged.
- Verification: all 20 declarations were rechecked; caller, wrapper direction, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS trade, shop and warehouse method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for trade lifecycle, buy/sell, warehouse transactions, warehouse initialization and item inventory operations.
- Compatibility: method signatures, packet payload/opcodes/lengths, command strings, Chinese wrappers, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS inventory, medicine and skill method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for buy/sell, warehouse, inventory add/remove, medicine, item cycling, health/mana synchronization and skill learning.
- Compatibility: method signatures, packet payload/opcodes/lengths, command strings, Chinese wrappers, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS skill, emote, PvP and hand-off method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for skill learning, emotes, PvP toggle, death/class changes, range checks, crafting prompts, client operations and server switching.
- Compatibility: method signatures, packet payload/opcodes/lengths, command strings, Chinese wrappers, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS PvP, automation and client-operation documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for PvP, death/class changes, range checks, crafting prompts, client operations, server switching, automatic job/skill flows and item creation.
- Compatibility: method signatures, packet payload/opcodes/lengths, command strings, Chinese wrappers, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS hand-off, movement and trade method documentation

- Scope: added Vietnamese business-purpose comments above 20 English methods for server-switch configuration, character login/movement, honor/guild state, teleport and trade lifecycle.
- Compatibility: method signatures, packet payload/opcodes/lengths, command strings, Chinese wrappers, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 20 declarations were rechecked; comment, caller, recursion, overload and collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Qigong attribute backing fields II

- Scope: renamed 10 private Chinese backing fields in `气功属性` for armor break, critical strike, core stability, shadow strike, flowing light and sword Qigong attributes.
- Compatibility: public Chinese Qigong properties remain unchanged; combat calculations, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: old-field reference, caller, collision, overload, recursion and compatibility audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Qigong attribute backing fields III

- Scope: renamed 10 private Chinese backing fields in `气功属性` for sword, spear, fist, meteor, spirit armor and bow Qigong attributes.
- Compatibility: public Chinese Qigong properties remain unchanged; combat calculations, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: exact old-field reference and substring-collision audit passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Qigong attribute backing fields IV

- Scope: renamed 7 private Chinese backing fields in `气功属性` for bow and doctor Qigong attributes.
- Compatibility: public Chinese Qigong properties remain unchanged; combat calculations, serialization, SQL/schema, packet/protocol, command strings, Lua/reflection and wrappers remain unchanged.
- Verification: exact old-field, caller, overload, recursion and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer combat packet handler documentation

- Scope: documented 10 English LoginServer combat packet handlers covering physical and magic attacks against players and monsters, including variants.
- Compatibility: Chinese wrappers remain one-way `wrapper tương thích`; delegates, packet payload/opcodes/lengths, command strings, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: all 10 English declarations have adjacent Vietnamese business comments; wrapper direction, recursion, overload, collision and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer AT connection and authentication listener documentation

- Scope: added Vietnamese business-purpose comments to 20 LoginServer AT connection, authentication listener, socket lifecycle and packet lookup methods.
- Compatibility: method signatures, delegates, encryption/packet handling, protocol commands, SQL/schema, Lua/reflection exports and Chinese compatibility wrappers remain unchanged.
- Verification: 20 method declarations were checked for adjacent comments; caller, overload, collision and recursion audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer account database API documentation

- Scope: added Vietnamese business-purpose comments to 10 English account/IP/status/region database APIs in `RxjhClass`.
- Compatibility: Chinese compatibility wrappers, SQL statements/schema, signatures, protocol commands and Lua/reflection exports remain unchanged.
- Verification: English declarations and wrapper direction were checked; recursion, overload and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer World session and inter-server API documentation

- Scope: added Vietnamese business-purpose comments to 20 English World APIs for client operations, account/session state, messaging, server switching, login/logout, lookup and kick flows.
- Compatibility: Chinese wrappers remain `wrapper tương thích`; overloads, caller behavior, packet/protocol contracts, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: 20 declarations were checked for adjacent comments; caller, recursion, overload and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch LoginServer Player authentication API comment normalization

- Scope: normalized adjacent Vietnamese business-purpose comments for 6 English Player packet APIs covering dispatch, authentication, version, server selection and server-list responses.
- Compatibility: Chinese wrappers, packet layout/opcodes/lengths, SQL/schema, protocol commands and Lua/reflection exports remain unchanged.
- Verification: duplicate comments removed; wrapper direction, caller, overload, collision and recursion audits passed; paired `Debug|x86` builds remain successful.

### Batch GS World multi-packet caller migration

- Scope: migrated 2 GS `World` callers from the Chinese `SendMultiPacket` compatibility entry point to the English `SendMultiPacket` API.
- Compatibility: packet payload bytes, opcodes, lengths, protocol commands, SQL/schema and Lua/reflection exports remain unchanged; compatibility method remains available.
- Verification: exact caller audit found no remaining Chinese send call in `World.cs`; overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch LoginServer/GS network API documentation

- Scope: added adjacent Vietnamese business-purpose comments to 20 English network methods across LoginServer `WGSockClient` and GS `NetState` for receive, send, framing, lifecycle and packet dispatch.
- Compatibility: Chinese methods remain explicitly marked `wrapper tương thích`; packet bytes, lengths, encryption, protocol commands, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: comment, wrapper direction, overload, collision, recursion and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Players multi-packet caller migration I

- Scope: migrated 2 GS `Players` gameplay callers from Chinese `Send多包` to the English `SendMultiPacket` API.
- Compatibility: packet buffers, lengths, opcodes, protocol commands, SQL/schema, Lua/reflection exports and Chinese wrapper implementation remain unchanged.
- Verification: exact caller audit passed; overload, collision, recursion and paired `Debug|x86` builds returned exit code 0.

### Batch GS Players multi-packet caller migration II

- Scope: migrated 10 additional GS `Players` gameplay callers from `Send多包` to the English `SendMultiPacket` API.
- Compatibility: packet buffers, lengths, opcodes, protocol commands, SQL/schema, Lua/reflection exports and the Chinese `wrapper tương thích` remain unchanged.
- Verification: caller count and exact overload audit passed; collision/recursion checks passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Players multi-packet caller migration III

- Scope: migrated 10 additional GS `Players` gameplay callers from `Send多包` to English `SendMultiPacket`.
- Compatibility: packet buffers and lengths remain identical; protocol commands, opcodes, SQL/schema, Lua/reflection exports and Chinese `wrapper tương thích` remain unchanged.
- Verification: exact overload/caller audit passed; remaining legacy calls are isolated for the next batch; both `Debug|x86` builds returned exit code 0.

### Batch GS Players multi-packet caller migration IV

- Scope: migrated 10 additional GS `Players` gameplay callers, including trade and player-targeted sends, from `Send多包` to English `SendMultiPacket`.
- Compatibility: identical byte buffers and lengths retained; Chinese `wrapper tương thích`, opcodes, protocol commands, SQL/schema and Lua/reflection exports unchanged.
- Verification: English caller count increased by 10, remaining legacy calls isolated; overload/collision/recursion audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Players multi-packet caller migration V

- Scope: migrated the final 12 GS `Players` gameplay/trade callers from `Send多包` to English `SendMultiPacket`.
- Compatibility: all byte buffers and lengths remain identical; the Chinese `wrapper tương thích`, opcodes, protocol commands, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: exact file audit reports `Send多包=0` and `SendMultiPacket=44`; overload, collision and recursion checks passed; both `Debug|x86` builds returned exit code 0.

### Batch GS PlayersBes multi-packet caller migration I

- Scope: migrated 13 `PlayersBes` gameplay callers from Chinese `Send多包` to English `SendMultiPacket`, including direct and target-player sends.
- Compatibility: buffers and lengths are unchanged; Chinese `wrapper tương thích`, opcodes, protocol commands, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: exact file audit reports `Send多包=0` and `SendMultiPacket=13`; overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS remaining multi-packet caller migration

- Scope: migrated 4 final runtime callers in GS `Form1` and abnormal-status handlers from `Send多包` to English `SendMultiPacket`.
- Compatibility: the English API delegates to the unchanged Chinese `wrapper tương thích`; packet buffers, lengths, opcodes, protocol commands, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: workspace audit found only the compatibility definition and a commented DAO example; caller/overload/collision/recursion checks passed and both `Debug|x86` builds returned exit code 0.

### Batch GS single-packet caller migration

- Scope: migrated 2 GS callers from Chinese single-packet APIs to English `SendSinglePacket` and `SendSinglePacketFramed` according to their existing semantics.
- Compatibility: framing, packet bytes, lengths, opcodes, protocol commands, SQL/schema, Lua/reflection exports and Chinese `wrapper tương thích` remain unchanged.
- Verification: remaining Chinese references are limited to compatibility definitions/comments; overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS inter-server text caller migration

- Scope: migrated 5 GS connection/event callers from Chinese `发送` to English `SendText` across siege, listener and network logout flows.
- Compatibility: command string contents and separators remain byte-for-byte unchanged; Chinese `wrapper tương thích`, protocol commands, packet payloads, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: no runtime `World.conn.发送` caller remains; wrapper direction, caller, overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS Connect hand-off and broadcast API documentation

- Scope: added adjacent Vietnamese business-purpose comments to 20 English `Connect` APIs covering socket lifecycle, LoginServer hand-off, login state, broadcasts and kick flows.
- Compatibility: Chinese `wrapper tương thích`, command strings, packet payloads/opcodes/lengths, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: method-comment, caller, wrapper-direction, overload, collision and recursion audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS PlayersBes status and inventory API documentation

- Scope: added immediate Vietnamese business-purpose comments to 20 English `PlayersBes` status-effect, inventory-slot and equipment-charm APIs.
- Compatibility: Chinese wrappers remain unchanged, including one-way delegation; packet/protocol, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: each English declaration has an adjacent comment; wrapper direction, caller, overload, collision and recursion audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS packet writer and reader API documentation

- Scope: added immediate Vietnamese business-purpose comments to 20 English packet writer/reader methods and overloads in `发包类` and `PacketReader`.
- Compatibility: byte order, field sizes, framing, payload/opcodes, protocol commands, SQL/schema, Lua/reflection exports and Chinese wrappers remain unchanged.
- Verification: 20 target declarations were counted and checked for adjacent comments; overload, collision, recursion and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ExtremeArena packet factory documentation

- Scope: added immediate Vietnamese business-purpose comments to 20 English ExtremeArena packet factory methods for registration, countdown, match state, ranking and participation results.
- Compatibility: packet bytes, field layout, opcodes, protocol commands, SQL/schema, Lua/reflection exports and Chinese wrappers remain unchanged.
- Verification: all 20 target declarations were checked for adjacent comments; overload, collision, recursion and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS ExtremeArena and WebShop API documentation

- Scope: added immediate Vietnamese business-purpose comments to 20 English APIs across ExtremeArena lifecycle, WebShop lifecycle/service creation and the new packet writer.
- Compatibility: packet bytes, field layout, opcodes, protocol commands, SQL/schema, Lua/reflection exports and Chinese wrappers remain unchanged.
- Verification: all target declarations have adjacent comments; overload, collision, recursion and caller audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS PacketReader English API foundation

- Scope: introduced `ReadInt16`, `ReadInt8` and `ReadFixedString` as English packet-reader implementations.
- Compatibility: legacy `xeadInt16`, `xeadInt8` and `xeadString` remain explicitly marked `wrapper tương thích` and delegate one-way; packet offsets, bounds, byte order and protocol payload remain unchanged.
- Verification: adjacent Vietnamese business comments, wrapper recursion/direction, overload and collision audits passed; both `Debug|x86` builds returned exit code 0.

### Batch GS Players PacketReader caller migration I

- Scope: migrated 15 GS `Players` packet-reading callers to `ReadInt16`, `ReadInt8` and `ReadFixedString` English APIs.
- Compatibility: legacy `xead*` methods remain one-way `wrapper tương thích`; packet offsets, bounds, byte order, payload/opcodes, SQL/schema and Lua/reflection exports remain unchanged.
- Verification: caller audit reports 15 English calls and 20 legacy calls remaining for controlled follow-up; overload, collision, recursion and both `Debug|x86` builds passed.

### Protocol map and batch GS Players PacketReader caller migration II

- Protocol map: GS `Connect` sends/receives LoginServer text commands inside `CC 99` frames (`2-byte marker + 4-byte little-endian payload length + payload`); LoginServer `SockClient` uses the same framing in the opposite direction. Command strings such as `服务器连接登陆`, `用户登陆`, `用户换线登陆`, `更新配置`, `复查用户登陆`, `用户踢出` and `用户踢出ID` remain unchanged.
- Client packet boundary: GS `Players` continues reading the existing packet offsets and byte order through `ReadInt8`/`ReadInt16`; no opcode, packet length, payload field, SQL/schema, Lua export or reflection name was changed.
- Scope: migrated the remaining 20 direct `Players` callers from `xeadInt8`/`xeadInt16` to the English packet-reader APIs. LoginServer `World` protocol callers were audited and use the existing English implementations; Chinese methods remain wrappers where exposed.
- Verification: no legacy `packetxeader.xead*` callers remain in `Players.cs`; wrapper direction, overloads, substring collisions, protocol strings and adjacent Vietnamese comments audited; paired `Debug|x86` builds passed.

### Batch LoginServer Player English state access

- Scope: migrated 9 internal accesses of the LoginServer `Player` account identifier, login-progress state and online-count state to the documented English properties `UserIdentifier`, `LoginProcessState` and `OnlinePlayerCount`.
- Compatibility: legacy backing fields remain public and unchanged for reflection/legacy consumers; SQL text, client packet layout, opcodes, inter-server command strings and GS behavior remain unchanged.
- Verification: old-name audit is limited to declarations/property bridges plus the unrelated `World.在线人数` wrapper; adjacent English-property comments, collision and recursion checks passed; paired `Debug|x86` builds passed.

### Batch LoginServer attack and hand-off API documentation

- Scope: added immediate Vietnamese business-purpose comments to 10 English AT attack handlers and 4 English player session/server-switch handlers already used by delegates, timers and hand-off flow.
- Compatibility: Chinese callback names remain `wrapper tương thích`; attack packet dispatch, session state, hand-off timing, packet payload/opcodes, inter-server commands, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: English caller/delegate audit, wrapper direction, overload/collision/recursion checks and paired `Debug|x86` builds passed.

### Batch LoginServer World configuration state access

- Scope: migrated the 4 remaining logic accesses of `开启节点`, `多开查询操作` and `复查查询操作` to `NodeEnabled`, `MultiLoginAction` and `RecheckMultiLoginAction`.
- Compatibility: Chinese backing fields and English property bridges remain; INI key strings, SQL/schema, protocol commands, packet payload/opcodes and Lua/reflection names are unchanged.
- Verification: old-name audit is limited to declarations/property bridges and required INI key strings; collision, recursion and paired `Debug|x86` builds passed.

### Batch GS automatic combat/movement timer state access

- Scope: introduced documented English properties `AutoAttackTimer`, `AutoCoordinateTimer` and `AutoRecoveryTimer`, then migrated the GS player initialization, disposal and coordinate-movement accesses to those properties.
- Compatibility: Chinese timer fields and existing Chinese event names remain available; timer intervals, enabled state, callbacks, packet payload/opcodes, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: alias direction and recursion audit passed; remaining Chinese references are isolated to legacy field/event compatibility and non-member text; paired `Debug|x86` builds passed.

### Batch GS automatic timer self-state correction

- Scope: corrected the GS `Players` self-owned coordinate-timer stop/disposal accesses to `AutoCoordinateTimer` after type audit; combat targets typed as `NpcClass` intentionally remain on their original field because that class has no equivalent English property.
- Compatibility: no `NpcClass` API, timer event, packet/protocol, SQL/schema or Lua/reflection surface changed.
- Verification: type/caller audit caught and removed invalid cross-class aliases; wrapper direction and paired `Debug|x86` builds passed.

### Batch GS automatic attack timer core callers

- Scope: migrated the `Players` self-owned `StartAutoAttackCore`, `StopAutoAttackCore` and coordinate-stop timer accesses to `AutoAttackTimer`/`AutoCoordinateTimer` English properties.
- Compatibility: Chinese timer fields and event names remain available; combat target objects are not touched unless their declared type provides the English alias.
- Verification: owner-type caller audit, recursion/collision/overload checks and paired `Debug|x86` builds passed; timer interval, enabled state and callbacks are unchanged.

### Batch GS automatic attack timer lifecycle callers

- Scope: migrated 12 additional `Players` self-owned attack-timer disposal/state accesses in logout, disconnect and combat lifecycle paths to `AutoAttackTimer`.
- Compatibility: `NpcClass` target accesses, Chinese event names and legacy timer fields remain unchanged; timer disposal order, enabled state, packet/protocol, SQL/schema and Lua/reflection surfaces are preserved.
- Verification: member-owner audit leaves only compatibility/event references, with no wrapper recursion or collision; paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration I

- Scope: renamed the `PlayersBes` broadcast-state implementation to `BroadcastPlayerData` with an immediate Vietnamese business comment and migrated 20 direct `Players` callers.
- Compatibility: `更新广播人物数据` remains a one-way `wrapper tương thích`; broadcast opcode `25600`, payload construction, field layout, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: caller count, wrapper direction, overload/collision/recursion and packet-contract audits passed; paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration II

- Scope: migrated 20 additional direct callers in `GMGJ.cs` and `LoaiTrangThaiThem.cs` to `BroadcastPlayerData`.
- Compatibility: `PlayersBes.更新广播人物数据` remains the one-way `wrapper tương thích`; packet opcode, serialization layout, SQL/schema, protocol strings and Lua/reflection exports remain unchanged.
- Verification: workspace audit reports 20 English caller additions with remaining legacy calls isolated for follow-up; overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration III

- Scope: migrated 20 additional callers across `LoaiTrangThaiThem.cs`, `RWSXB.cs` and `Players.cs` to `BroadcastPlayerData`.
- Compatibility: the Chinese method remains a one-way `wrapper tương thích`; packet opcode 25600, payload layout, SQL/schema, protocol strings and Lua/reflection names remain unchanged.
- Verification: receiver/type, caller-count, overload, collision and recursion audits passed; paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration IV

- Scope: migrated 20 additional direct callers in `LoaiTrangThaiThem.cs`, `RWSXB.cs`, `PlayersBes.cs` and `Players.cs` to `BroadcastPlayerData`.
- Compatibility: `更新广播人物数据` remains a one-way `wrapper tương thích`; opcode 25600, packet serialization, SQL/schema, protocol strings and Lua/reflection exports remain unchanged.
- Verification: receiver/type and caller audits passed; remaining legacy calls are isolated for follow-up, with overload/collision/recursion checks and paired `Debug|x86` builds passing.

### Batch GS broadcast player-state API caller migration V

- Scope: migrated 20 additional broadcast-state callers in `Players.cs`, `Wedding.cs` and `讨伐战系统.cs` to `BroadcastPlayerData`.
- Compatibility: `更新广播人物数据` remains a one-way `wrapper tương thích`; opcode 25600, payload/layout, SQL/schema, protocol strings and Lua/reflection surfaces remain unchanged.
- Verification: remaining legacy calls are isolated for follow-up; caller/type, overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration VI

- Scope: migrated 20 additional self-state broadcast callers in `Players.cs` to `BroadcastPlayerData`.
- Compatibility: `更新广播人物数据` remains a one-way `wrapper tương thích`; opcode 25600, payload/layout, SQL/schema, protocol strings and Lua/reflection surfaces remain unchanged.
- Verification: remaining legacy caller inventory is isolated for follow-up (26 occurrences including the wrapper); caller, overload, collision, recursion and paired `Debug|x86` builds passed.

### Batch GS broadcast player-state API caller migration VII

- Scope: migrated 26 additional direct callers in `Players.cs` and `Wedding.cs` to `BroadcastPlayerData`; the only remaining Chinese occurrence is the compatibility wrapper declaration.
- Compatibility: `更新广播人物数据` remains a one-way `wrapper tương thích`; opcode 25600, packet serialization, SQL/schema, server protocol strings and Lua/reflection exports remain unchanged.
- Verification: legacy caller count is now wrapper-only; receiver/type, overload, substring-collision and recursion audits passed; GS and LoginServer `Debug|x86` builds passed with zero errors.

### Batch GS skill-model private field migration I

- Scope: renamed 9 private `LoaiVoCong` backing fields for skill damage, targets, type, level caps, mana, experience, skill points and training level; public data properties and their external names remain unchanged.
- Compatibility: no packet, protocol command, SQL/schema, Lua export or reflection-facing public name was changed.
- Verification: old private identifiers have zero references; class ownership and property accessors were checked; paired `Debug|x86` builds passed with zero errors. This is a focused variable batch, not a 20-method caller batch.

### Batch GS inventory empty-slot caller migration I

- Scope: migrated 25 direct callers in the character skill-book item-grant flow from `得到行囊空位` to `FindBagEmptySlot`; English legacy helpers now call English implementations directly.
- Compatibility: the Chinese inventory API remains a one-way `wrapper tương thích`; inventory ranges, item IDs, packet layout, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: 25 English callers confirmed, only the wrapper declaration remains in the runtime audit, recursion/overload/collision checks passed, and paired `Debug|x86` builds passed with zero errors.

### Batch GS inventory empty-count caller migration I

- Scope: migrated 28 direct item-grant callers from `得到行囊空位数` to `GetBagEmptySlotCount`; the English legacy helper now calls the English implementation directly.
- Compatibility: the Chinese API remains a one-way `wrapper tương thích`; item IDs, inventory capacity rules, packet layout, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: 28 English callers confirmed and only the wrapper declaration remains; recursion, overload, collision and paired `Debug|x86` build audits passed with zero errors.

### Batch GS character-save caller migration I

- Scope: renamed the `PlayersBes` implementation to `SaveCharacterDataStoredProcedure` and migrated 22 direct callers across logout, periodic save, trade and item-creation flows.
- Compatibility: `保存人物数据存储过程` remains a one-way `wrapper tương thích`; stored procedure name, SQL parameters, packet/protocol, schema and Lua/reflection surfaces remain unchanged.
- Verification: wrapper/caller, overload, substring-collision and recursion audits passed; GS and LoginServer `Debug|x86` builds passed with zero errors.

### Batch GS equipment-bag initialization caller migration I

- Scope: renamed the `PlayersBes` implementation to `InitializeEquipmentBag` and migrated 50 callers across login, item, trade and inventory refresh flows.
- Compatibility: `初始化装备篮包裹` remains a one-way `wrapper tương thích`; packet opcode 28928, 96-slot layout, item data, SQL/schema, protocol and Lua/reflection surfaces remain unchanged.
- Verification: 50 English callers confirmed, only the wrapper declaration remains; receiver, overload, collision and recursion audits passed, and paired `Debug|x86` builds passed with zero errors.

### Batch GS pet-and-secondary-bag initialization caller migration I

- Scope: renamed three implementations to `InitializeBagInventory`, `InitializeGoodsBag` and `UpdatePetEquipmentBag`, and migrated 20 direct callers across login, item, trade and inventory refresh flows.
- Compatibility: the three Chinese APIs remain one-way `wrapper tương thích`; packet opcodes 28928, 15621 and 40448, layouts, item data, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: Chinese occurrences are wrapper-only, caller/receiver, overload, collision and recursion audits passed, and paired `Debug|x86` builds passed with zero errors.

### Batch GS inventory-validation caller migration I

- Scope: renamed three implementations to `ValidateAndRemoveDuplicatedItem`, `ValidateInventoryItem` and `ValidateItemExpiration`, and migrated 22 callers across equipment, pet, bag and warehouse validation flows.
- Compatibility: the Chinese APIs remain one-way `wrapper tương thích`; validation behavior, item payloads, anti-duplication logging, SQL/schema, protocol and Lua/reflection surfaces remain unchanged.
- Verification: 22 English callers confirmed, wrappers are the only Chinese method occurrences, parameter/body behavior was preserved, and paired `Debug|x86` builds passed with zero errors.

### Batch GS qi-gong and martial-honor caller migration I

- Scope: renamed the implementations to `InitializeQiGong` and `UpdateMartialHonorEffects`, migrating 35 and 24 direct callers respectively across item, login, stat recalculation and honor flows.
- Compatibility: `初始化气功` and `更新武勋效果` remain one-way `wrapper tương thích`; packet opcodes 27648, item/stat formulas, SQL/schema, protocol and Lua/reflection surfaces remain unchanged.
- Verification: old caller audit is wrapper-only, comments describe both methods' business purpose, overload/collision/recursion checks passed, and paired `Debug|x86` builds passed with zero errors.

### Batch GS equipment-effect caller migration I

- Scope: renamed the `Players` implementation to `RecalculateEquipmentEffects` and migrated 100 direct callers across item, status, trade, inventory and character-state flows.
- Compatibility: `更新装备效果` remains a one-way `wrapper tương thích`; opcode 30208, equipment calculations, broadcast layout, SQL/schema, protocol and Lua/reflection surfaces remain unchanged.
- Verification: all runtime callers are English and the Chinese occurrence is wrapper-only; the similarly named `更新装备效果to` overload was left unchanged after collision audit, and paired `Debug|x86` builds passed with zero errors.

### Batch GS player-data update caller migration I

- Scope: migrated 56 direct callers from `更新人物数据(Players)` to the existing `UpdatePlayerData(Players)` implementation across status, mission, trade, wedding, item and character-state flows.
- Compatibility: `更新人物数据` remains a one-way `wrapper tương thích`; packet builder `得到更新人物数据(Players, 发包类)`, payload layout, protocol, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: old caller audit is wrapper/packet-only; substring collision with `得到更新人物数据` was explicitly checked and corrected, and paired `Debug|x86` builds passed with zero errors.

### Batch GS character-and-warehouse persistence migration I

- Scope: renamed 9 persistence implementations for mentor/student, pet warehouse, spirit-beast warehouse, personal/shared warehouse, membership, online timestamp/status and guild data; migrated 14 direct callers.
- Compatibility: all Chinese APIs remain one-way `wrapper tương thích`; stored procedure names/parameters, SQL strings, packet/protocol and Lua/reflection surfaces remain unchanged.
- Verification: implementation/caller ownership and wrapper direction were audited; SQL procedure names were unchanged; paired `Debug|x86` builds passed with zero errors.

### Batch GS health-mana-sp implementation bridge migration I

- Scope: separated the `Players` HP/MP/SP implementation into `UpdateHealthManaSpCore`; the English entrypoint now calls the core directly.
- Compatibility: `更新HP_MP_SP()` remains a one-way `wrapper tương thích`; packet payload, opcode, length, read/write order, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: wrapper placement, overload distinction and recursion audit passed; paired GS/LoginServer `Debug|x86` builds passed with zero errors.

### Batch GS health-mana-sp caller migration I

- Scope: migrated 187 direct `Players` callers from `更新HP_MP_SP()` to `UpdateHealthManaSp()` across equipment, combat, status, trade and character-state flows.
- Compatibility: the Chinese API remains a one-way `wrapper tương thích`; the parameterized `ScriptClass` overload, packet payload, opcode, length, read/write order, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: call-only audit found zero remaining legacy callers in `Players.cs`; overload and substring collision checks passed, and paired `Debug|x86` builds passed with zero errors.

### LoginServer World state usage continuation I

- Scope: migrated the remaining two runtime accesses to the server-shout queue from the Chinese backing identifier to the existing `LionRoarQueue` English property.
- Compatibility: INI keys, log text, protocol commands, packet payloads/opcodes and Chinese backing fields remain unchanged.
- Verification: diff audit caught and reverted an attempted string-literal collision; final diff contains identifiers only, and paired `Debug|x86` builds passed with zero errors.

### LoginServer session-state property usage continuation I

- Scope: migrated six `userlist.cs` display/report accesses from `在线时间` to the existing `OnlineTime` property.
- Compatibility: `在线时间` remains available as a wrapper property; formatting, session timing semantics, protocol fields and persistence contracts remain unchanged.
- Verification: property-only diff audit passed and paired LoginServer/GS `Debug|x86` builds passed with zero errors.

### LoginServer server-shout and capacity state usage migration I

- Scope: migrated 10 qualified runtime accesses in `SockClient`, `Form1` and `Player` from Chinese state properties to `LionRoarQueue`, `LionRoarId`, `LionRoarMaxCount`, `CurrentOnlinePlayers` and `MaxOnlinePlayers`.
- Compatibility: Chinese properties, the `狮子吼` protocol command, `狮子吼Class`, packet fields and configuration contracts remain unchanged.
- Verification: old qualified-access audit is clear; substring collision, wrapper, overload and protocol audits passed; paired builds passed with zero errors.

### GS character-mission notification migration I

- Scope: renamed the `Players` mission-list notification implementation to `SendCharacterMissionData` and migrated 14 callers across `MissionClass`, `RWSXB` and character mission flows.
- Compatibility: `更新人物任务()` remains a one-way `wrapper tương thích`; opcode 34048, payload layout, SQL/schema, protocol strings and Lua/reflection surfaces remain unchanged.
- Verification: Chinese method audit is wrapper-only, English method has a Vietnamese business comment, recursion/overload/collision checks passed, and paired `Debug|x86` builds passed with zero errors.

### LoginServer server-capacity assignment migration I

- Scope: migrated the two runtime assignments received from GS in `SockClient` from `最大在线` to `MaxOnlinePlayers`.
- Compatibility: `最大在线` remains the backing compatibility property; the `更新服务器配置` command, online-capacity semantics and all wire data remain unchanged.
- Verification: overload/wrapper/string collision audit passed; paired LoginServer/GS `Debug|x86` builds passed with zero errors.

### GS title-item expiration implementation migration I

- Scope: moved the title-item expiration implementation behind `ExpireTitleItemsCore`; the English entrypoint now calls core directly, while World already calls `ExpireTitleItems`.
- Compatibility: `称号物品结束()` remains a one-way `wrapper tương thích`; title effects, packet behavior, item formulas, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: call graph, wrapper direction, recursion and collision audits passed; paired `Debug|x86` builds passed with zero errors.

### GS English packet-handler direct dispatch migration I

- Scope: changed 9 English handlers to call their existing English task/crafting/pet targets directly, removing unnecessary runtime hops through Chinese wrappers.
- Compatibility: Chinese dispatcher wrappers, packet signatures, payloads, opcodes, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: target mapping, overload, recursion and substring collision audits passed; paired `Debug|x86` builds passed with zero errors.

### GS pet prompt implementation migration I

- Scope: moved the summon and pet-naming prompt bodies behind `SendSummonPromptCore` and `SendPetNamingPromptCore`; English entrypoints now call Core directly.
- Compatibility: `召唤提示` and `起名提示` remain one-way `wrapper tương thích`; packet bytes, opcode 22288, lengths, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: wrapper direction, recursion, overload and packet-literal audits passed; paired `Debug|x86` builds passed with zero errors.

### GS qi-gong implementation bridge migration I

- Scope: moved the qi-gong counter-storage and new-qi-gong bodies behind `StoreCounterQigongCore` and `LearnNewQigongCore`; English entrypoints now call Core directly.
- Compatibility: `储存反制气功()` and `新学气功(...)` remain one-way `wrapper tương thích`; skill state, packet behavior, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: caller, overload, recursion and collision audits passed; paired `Debug|x86` builds passed with zero errors.

### GS task dispatcher English caller migration I

- Scope: migrated 18 task-dispatch branches in `HandleTaskSystem` from Chinese wrapper calls to existing English handlers for sealed chests, faction honor, mentor tasks, seasonal rewards, hero weapons and server switching.
- Compatibility: Chinese task APIs remain one-way `wrapper tương thích`; task IDs, packet parsing, protocol strings, payload behavior, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: branch mapping and caller audit passed; wrapper/overload/recursion/collision checks passed, and paired `Debug|x86` builds passed with zero errors.

### GS mission dispatcher English caller migration I

- Scope: migrated 20 promotion, pet-promotion and concentration-orb branches in `MissionClass.HandleMissionPacket` from Chinese wrapper calls to existing English handlers.
- Compatibility: Chinese mission entrypoints remain `wrapper tương thích`; mission IDs, packet parsing, payload/opcodes, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: branch/caller and overload audits passed; Chinese declarations remain intact, and paired `Debug|x86` builds passed with zero errors.

### GS mission-hint caller migration I

- Scope: migrated 147 promotion and pet-mission callers in `MissionClass` from `任务提示(...)` to the existing `BuildMissionHint(...)` implementation.
- Compatibility: `任务提示(...)` remains a one-way `wrapper tương thích`; mission IDs, prompt payload, packet behavior, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: Chinese occurrence is wrapper-only, overload/recursion/substring collision audits passed, and paired `Debug|x86` builds passed with zero errors.

### GS pet equipment and profession migration I

- Scope: introduced `UpdateSummonedPetEquipmentDisplay` and `ChangePetProfession`, migrating 27 callers across mission promotion, pet state, warehouse and equipment flows.
- Compatibility: `召唤更新显示已装备物品(...)` and `灵兽转职业(...)` remain one-way `wrapper tương thích`; opcodes 40960/32256, packet payloads, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: caller, overload, recursion, collision and packet audits passed; paired `Debug|x86` builds passed with zero errors.

### GS mission packet dispatch cleanup I

- Scope: migrated four remaining GS callers from `封包修改`/`任务` to `ModifyPacket`/`HandleMissionPacket` across `Players`, `MissionClass` and faction-war dispatch.
- Compatibility: Chinese packet entrypoints remain `wrapper tương thích`; packet bytes, parsing, opcodes, protocol strings, SQL/schema and Lua/reflection surfaces remain unchanged.
- Verification: qualified-caller audit is clear, wrapper/overload/recursion/collision checks passed, and paired `Debug|x86` builds passed with zero errors.

### GS skill-training caller migration I

- Scope: migrated 20 qualified callers from `LoaiVoCong.学习武功书` and `LoaiVoCong.检查修炼条件` to `LearnSkillFromBook` and `CheckSkillTrainingRequirements`.
- Compatibility: both Chinese APIs remain one-way `wrapper tương thích`; skill indices, state updates, SQL/schema, packet/protocol and Lua/reflection surfaces are unchanged.
- Verification: signature/overload, recursion, collision and caller audits passed after fixing one compiler-detected missing parenthesis; paired builds pass with zero errors.

### GS skill-training caller migration II

- Scope: migrated 10 additional qualified skill-training call pairs, bringing the current English caller migration to 30 call pairs.
- Compatibility: `学习武功书` and `检查修炼条件` remain one-way `wrapper tương thích`; skill indices, state updates, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: remaining legacy-call inventory was re-counted, overload/recursion/collision checks passed, and paired builds returned zero errors.

### GS skill-training caller migration III

- Scope: migrated 10 additional qualified call pairs to the English skill-training APIs, bringing this workflow to 40 migrated call pairs.
- Compatibility: Chinese skill APIs remain one-way `wrapper tương thích`; skill indices, state behavior, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: compiler, overload, recursion and collision audits passed; paired builds returned zero errors.

### GS skill-training caller migration IV

- Scope: migrated 10 additional qualified call pairs to the English skill-training APIs, reaching 50 migrated call pairs in this workflow.
- Compatibility: Chinese skill APIs remain one-way `wrapper tương thích`; script-facing names, skill state, packet/protocol and SQL/schema contracts are unchanged.
- Verification: diff, compiler, overload, recursion and collision audits passed; paired builds returned zero errors.

### GS skill-training caller migration V

- Scope: migrated 10 additional qualified call pairs to the English skill-training APIs, reaching 60 migrated call pairs.
- Compatibility: Chinese skill APIs remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified calls reduced to 241, overload/recursion/collision audits passed, and paired builds returned zero errors.

### GS skill-training caller migration VI

- Scope: migrated 20 additional qualified skill-training call-sites to English APIs, reaching 80 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 221; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration VII

- Scope: migrated 20 additional qualified skill-training call-sites to English APIs, reaching 100 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 199; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration VIII

- Scope: migrated 21 additional qualified skill-training call-sites to English APIs, reaching 121 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 178; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration IX

- Scope: migrated 24 additional qualified skill-training call-sites to English APIs, reaching 145 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 154; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration X

- Scope: migrated 20 additional qualified skill-training call-sites to English APIs, reaching 165 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 134; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XI

- Scope: migrated 20 additional qualified skill-training call-sites to English APIs, reaching 185 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 114; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XII

- Scope: migrated 43 additional qualified skill-training call-sites to English APIs, reaching 228 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 91; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XIII

- Scope: migrated 42 additional qualified skill-training call-sites to English APIs, reaching 270 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 72; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XIV

- Scope: migrated 38 additional qualified skill-training call-sites to English APIs, reaching 308 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 53; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XV

- Scope: migrated 20 additional qualified skill-training call-sites to English APIs, reaching 328 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 33; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XVI

- Scope: migrated 42 additional qualified skill-training call-sites to English APIs, reaching 370 migrated call-sites in this workflow.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; skill state, packet/protocol, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: legacy qualified inventory reduced to 12; compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS skill-training caller migration XVII

- Scope: migrated the final 12 non-script qualified skill-training call-sites to English APIs, reaching 382 migrated call-sites in `Players.cs`.
- Compatibility: the single remaining `ScriptClass` call intentionally remains Chinese to preserve the Lua/reflection-facing surface; Chinese methods remain one-way `wrapper tương thích`.
- Verification: `Players.cs` legacy inventory is clear; only the protected `ScriptClass` call remains. Compiler, overload, recursion and collision audits passed with paired builds at zero errors.

### GS packet mutation caller migration I

- Scope: migrated 20 internal `Players.cs` callers from `封包修改(byte[], int)` to `ModifyPacket(byte[], int)`.
- Compatibility: the Chinese packet API remains a one-way `wrapper tương thích`; payload bytes, lengths, offsets, opcodes, protocol strings and script surfaces are unchanged.
- Verification: 43 legacy calls remain including the wrapper declaration and protected/qualified sites; packet signature, recursion, collision and paired build audits passed with zero errors.

### GS packet mutation caller migration II

- Scope: migrated 20 additional internal `Players.cs` calls from `封包修改(byte[], int)` to `ModifyPacket(byte[], int)`.
- Compatibility: the Chinese packet API remains a one-way `wrapper tương thích`; payload bytes, lengths, offsets, opcodes, protocol strings and script surfaces are unchanged.
- Verification: 4 legacy occurrences remain, including compatibility/protected sites; compiler, packet signature, recursion and collision audits passed with paired builds at zero errors.

### GS packet mutation caller cleanup II

- Scope: migrated the final 3 internal `Players.cs` packet calls to `ModifyPacket(byte[], int)`.
- Compatibility: only the Chinese `封包修改` wrapper declaration remains; packet bytes, lengths, offsets, opcodes and protocol strings are unchanged.
- Verification: legacy inventory is wrapper-only; compiler, recursion, collision and paired builds passed with zero errors.

### LoginServer connection lifecycle comment synchronization I

- Scope: synchronized Vietnamese business comments for 5 English connection/session methods in `loginServer.World`: port notification overloads, player server switch, logout and server disconnect.
- Compatibility: Chinese methods remain explicit one-way `wrapper tương thích`; overload signatures, socket command strings, payloads, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: wrapper direction, recursion, overload and protocol-surface audits are required before the paired builds.

### GitHub backup and authentication objective

- Maintain an automatic, restorable checkpoint for every refactor batch using the single GitHub account `vipthisaocpqn`.
- Hard rule: keep `origin` canonical and token-free, remove stale competing credentials, and verify the pushed commit before the next batch.
- A repeated `Select an account` prompt is an authentication failure to fix; a build pass without a verified remote checkpoint is not completion.

### GS guild-alliance caller migration I

- Scope: migrated 10 traced `天魔神宫.cs` callers to the existing English guild-alliance DB APIs.
- Compatibility: Chinese DB wrappers remain one-way `wrapper tương thích`; SQL strings, schema, protocol text, packet data and Lua/reflection surfaces are unchanged.
- Verification: legacy caller inventory is wrapper-only in the touched workflow; audit and paired builds are required before the next batch.

### GS faction-war caller migration I

- Scope: migrated 12 traced faction-war event and score/notification callers to existing English APIs, bringing the combined current caller batch above 20 related hand-off/game-event methods.
- Compatibility: Chinese faction-war methods remain one-way `wrapper tương thích`; packet bytes, opcodes, lengths, protocol strings, SQL/schema and Lua/reflection surfaces are unchanged.
- Verification: wrapper direction, recursion, overloads, symbol collisions and caller inventory must remain clean through the paired builds.

### GS faction-war caller migration II

- Scope: migrated 6 remaining `Players.cs` faction-war packet/close callers to English APIs.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; packet arguments, lengths, opcodes and protocol behavior are unchanged.
- Verification: wrapper-only legacy inventory and paired builds are required before the next batch.

### GS gold-operation caller migration I

- Scope: canonicalized `PlayersBes.AuditGoldData(...)` and migrated 20 gameplay callers from `检察元宝数据(...)`.
- Compatibility: `检察元宝数据(...)` remains a one-way `wrapper tương thích`; script/reflection caller `ScriptClass` and all stored-procedure/database contracts remain protected.
- Verification: parameter order, gold-operation branches, recursion, overloads, collisions, caller inventory and paired builds are mandatory gates.

### GS gold-operation caller migration II

- Scope: migrated 20 additional gameplay callers to `AuditGoldData`, reducing the remaining `Players.cs` legacy caller inventory to 31.
- Compatibility: the Chinese entry point remains a one-way `wrapper tương thích`; ScriptClass, database procedures, SQL/schema, protocol and packet surfaces are unchanged.
- Verification: paired `Debug|x86` builds passed; comments, recursion, overloads, collisions and caller counts were audited.

### GS gold-operation caller migration III

- Scope: migrated 20 additional gameplay and GM callers to `AuditGoldData`; the protected script/database entry points remain unchanged.
- Compatibility: `检察元宝数据` remains a one-way `wrapper tương thích`; gold values, operation types, source strings and persistence behavior are unchanged.
- Verification: legacy inventory is 49 total including protected/comment/wrapper occurrences; paired builds and symbol audits passed.

### GS gold-operation caller migration IV

- Scope: migrated the final 18 runtime gold-operation callers across betting, recharge, guild war, Lucky, guessing, and equipment workflows.
- Compatibility: only the Chinese compatibility wrapper, the protected ScriptClass call, and documentation references remain; no SQL/schema, stored procedure, protocol, packet or Lua export changed.
- Verification: paired `Debug|x86` builds passed and legacy inventory is 6 total, with runtime caller inventory clear.

### GS diamond-operation caller migration I

- Scope: canonicalized `PlayersBes.AuditDiamondData(...)` and migrated 20 diamond-operation callers, including the previously uncheckpointed PvP caller changes.
- Compatibility: `检察钻石数据(...)` remains a one-way `wrapper tương thích`; diamond persistence, operation values, SQL/stored procedure, protocol, packet and script surfaces are unchanged.
- Verification: paired builds passed; wrapper direction, parameter order, recursion, overloads, collisions and caller inventory were audited.

### GS diamond-operation caller migration II

- Scope: migrated the final 15 runtime diamond-operation callers in GS/GM tools to `AuditDiamondData`.
- Compatibility: `检察钻石数据` remains the sole one-way `wrapper tương thích`; all diamond values, operation types, persistence, SQL/schema, packet/protocol and script surfaces are unchanged.
- Verification: paired `Debug|x86` builds passed; runtime legacy inventory is wrapper-only.

### GS martial-merit caller migration I

- Scope: canonicalized `PlayersBes.AdjustMartialMerit(...)` and migrated 20 gameplay/GM callers.
- Compatibility: `武勋加减(...)` remains a one-way `wrapper tương thích`; merit values, operation types, history logging, packet data, SQL/schema and script surfaces are unchanged.
- Verification: paired builds passed; parameter order, wrapper direction, recursion, overloads, collisions and caller inventory were audited.

### GS martial-merit caller migration II

- Scope: migrated 20 additional gameplay callers to `AdjustMartialMerit` across activity rewards, AFK, boss, PvP, item and merit-pill flows.
- Compatibility: `武勋加减` remains a one-way `wrapper tương thích`; merit history, packet bytes, SQL/schema, protocol and script surfaces are unchanged.
- Verification: paired builds passed; legacy inventory is 25 including protected/comment/wrapper references.

### GS martial-merit caller migration III

- Scope: migrated 20 additional runtime callers to `AdjustMartialMerit`, covering merit pills, activity rewards, guild war, item exchange and likes.
- Compatibility: `武勋加减` remains a one-way `wrapper tương thích`; merit values, history logging, packet data, SQL/schema, protocol and script surfaces are unchanged.
- Verification: paired builds passed; only wrapper/protected/documentation references remain in the legacy inventory.

### GS account-ban caller migration I

- Scope: canonicalized `BanAccount(...)` and migrated 20 runtime ban callers across item validation, currency validation, login validation, packet integrity and character validation.
- Compatibility: `封号(...)` remains a one-way `wrapper tương thích`; the SQL update, lock duration, reason fields and client disconnect behavior are unchanged.
- Verification: paired builds passed; wrapper direction, recursion, overloads, collisions and caller inventory were audited.

### GS account-ban caller migration II

- Scope: canonicalized `BanAccountByCommand` and migrated the final 4 runtime `BanAccount` validation callers.
- Compatibility: `封号` and `口令封号` remain one-way `wrapper tương thích`; the unrelated `UserList.封号(string,int)` overload remains intentionally unchanged after collision audit.
- Verification: paired builds passed; SQL updates, lock values, reasons and client disconnect behavior are unchanged.

### GS activity-countdown caller migration I

- Scope: canonicalized `SendOtherActivityCountdown` and migrated all 26 traced event/dungeon/boss/PvP countdown callers.
- Compatibility: `发送其他活动开始倒计时` remains a one-way `wrapper tương thích`; packet bytes, opcode, length, countdown offset and client protocol are unchanged.
- Verification: paired builds passed; legacy caller inventory is wrapper-only.

### GS money/pickup prompt caller migration I

- Scope: canonicalized `SendMoneyPrompt(...)` and `SendPickupItemPrompt(...)`, migrated 30 runtime callers across rewards, NPC currency, item flows and ground-item pickup.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; unrelated `扔捡物品提示(...)` remains protected after collision audit.
- Verification: paired GS/LoginServer Debug|x86 builds passed; packet byte/offset/opcode contracts were audited unchanged.
\n+### GS qi-gong lookup caller migration I

- Scope: canonicalized `GetQiGongId(...)` and migrated 25 gameplay callers in `PlayersBes.cs` and `Players.cs`.
- Compatibility: `得到气功ID(...)` remains a one-way `wrapper tương thích`; the unrelated private `World.得到气功ID(...)` overload was preserved after collision audit.
- Verification: paired GS/LoginServer Debug|x86 builds passed; return values, caller arguments and packet write layout were unchanged.
\n+### GS PVP equipment and martial-pill limit caller migration I

- Scope: canonicalized `IsPvpEquipment(...)` and `CalculateDailyMartialPillLimit(...)`, migrating 24 runtime callers in `PlayersBes.cs`.
- Compatibility: `判断PVP装备(...)` and `计算武皇丹增加每日武勋上限(...)` remain one-way `wrapper tương thích`; packet, SQL/schema, protocol and Lua surfaces are unchanged.
- Verification: comments, wrapper direction, recursion, overload/collision and caller inventory audited; paired Debug|x86 builds passed.
\n+### GS effect-status caller migration I

- Scope: canonicalized `HasViperOutStatus`, `HasBlazingSunStatus`, and `HasChordStatus`; migrated 20 combat/status callers.
- Compatibility: Chinese status methods remain one-way `wrapper tương thích`; effect IDs, state collections, combat conditions, packet/protocol and persistence surfaces are unchanged.
- Verification: audited Vietnamese comments, wrapper direction, recursion, overload/collision and caller inventory; paired Debug|x86 builds passed.
\n+### GS effect-status caller migration II

- Scope: migrated 26 additional combat/status callers to `HasViperOutStatus`, `HasBlazingSunStatus`, and `HasChordStatus`.
- Compatibility: Chinese wrappers remain one-way and now protect only the remaining legacy branches; effect IDs, combat predicates, packet/protocol, SQL/schema and Lua surfaces are unchanged.
- Verification: caller inventory, recursion, overload/collision and Vietnamese method comments audited; paired Debug|x86 builds passed.
\n+### GS effect-status caller migration III

- Scope: canonicalized `HasSorrowStatus`, `HasFullMoonStormStatus`, and `HasRainbowPiercingSkyStatus`, then migrated 17 additional combat/status callers and completed the remaining legacy callers for the prior three status APIs.
- Compatibility: all six Chinese status APIs remain one-way `wrapper tương thích`; effect IDs, combat predicates, packet/protocol, SQL/schema and Lua surfaces are unchanged.
- Verification: caller inventory is wrapper-only for these APIs, comments and recursion/collision/overload audits passed, and paired Debug|x86 builds passed.
\n+### GS effect-status caller migration IV

- Scope: canonicalized `HasRedMoonStormStatus`, `HasCrippledStatus`, and `HasEclipseStormStatus`; migrated 11 additional combat/status callers.
- Compatibility: Chinese status APIs remain one-way `wrapper tương thích`; effect IDs, combat predicates, packet/protocol, SQL/schema and Lua surfaces are unchanged.
- Verification: caller inventory, comments, recursion, overload/collision audits passed; paired Debug|x86 builds passed.
\n+### GS qi-gong bonus caller migration I

- Scope: canonicalized `GetQiGongBonus`, `GetCounterQiGongBonus`, `GetAscensionQiGongBonus`, and `GetSingleQiGongBonus`; migrated 20 calculation/combat callers.
- Compatibility: four Chinese bonus APIs remain one-way `wrapper tương thích`; parameter values and bonus lookup tables are unchanged.
- Verification: fixed and audited two renamed local parameter references (`PID` to `pid`), then paired GS/LoginServer Debug|x86 builds passed; packet/protocol/SQL/schema/Lua surfaces unchanged.
\n+### GS qi-gong bonus caller migration II

- Scope: migrated 20 additional combat callers from `得到气功加成值(...)` to `GetQiGongBonus(...)`.
- Compatibility: Chinese bonus API remains a one-way `wrapper tương thích`; all formulas, coefficients, lookup tables, packet writes, SQL/schema, protocol and Lua surfaces are unchanged.
- Verification: comment, recursion, overload/collision and caller audits passed; paired Debug|x86 builds passed.
\n+### GS qi-gong bonus caller migration III

- Scope: migrated 20 additional combat callers from `得到气功加成值(...)` to `GetQiGongBonus(...)` across nghề and skill damage branches.
- Compatibility: Chinese bonus wrapper remains one-way `wrapper tương thích`; formulas, coefficients, lookup tables, packet writes, SQL/schema, protocol and Lua surfaces are unchanged.
- Verification: comment, recursion, overload/collision and caller audits passed; paired Debug|x86 builds passed.
\n+### GS qi-gong bonus caller migration IV

- Scope: migrated the final 12 traced runtime callers of the four qi-gong bonus APIs to English, including combat and packet-stat branches.
- Compatibility: Chinese bonus methods remain one-way `wrapper tương thích`; the packet formula retained every original operand and all lookup/protocol/persistence surfaces are unchanged.
- Verification: audited formula parity, wrapper recursion, overload/collision, caller inventory and comments; paired Debug|x86 builds passed.
\n+### GS inventory validation parameter migration I

- Scope: synchronized Chinese parameters/local variables in `ValidateInventoryItem`, `ValidateItemExpiration`, and `ValidateItemSystem` to English business names (`slot`, `item`, `inspection`, `itemAttributes`).
- Compatibility: `检查物品系统2` remains a one-way `wrapper tương thích`; item expiry, illegal-item checks, SQL strings, database fields and packet behavior are unchanged.
- Verification: compiler audit caught and fixed a duplicate English alias after implementation rename; paired Debug|x86 builds passed.

### GS connection/character flow parameter migration I

- Scope: renamed remaining non-English/inconsistent locals in `HandleRobotConnectionLoginCore`, `SendCharacterDeletionResultCore`, and `DeleteCharacterByNameCore` to English business names.
- Compatibility: Chinese packet entrypoints and wrappers remain unchanged; SQL text, database names/fields, packet bytes and inter-server command strings are unchanged.
- Verification: audited wrapper direction, protocol-string/packet invariance and paired GS/LoginServer Debug|x86 builds.

### GS/LoginServer connection command caller migration II

- Scope: audited 20 related connection, login, hand-off, kick and broadcast methods across GS `Connect` and LoginServer command surfaces; migrated the GS packet dispatcher to `ApplyCharacterConfigurationCore` and normalized kick-handler locals.
- Compatibility: Chinese command entrypoints remain one-way `wrapper tương thích`; LoginServer command strings, SQL/schema, packet payload/opcodes/lengths and Lua exports are unchanged.
- Verification: checked caller direction, wrapper recursion, overloads, substring collisions and cross-server name parity; paired Debug|x86 builds are required before commit.

### LoginServer hand-off state caller migration I

- Scope: routed state reads in `CompleteServerSwitch`, `HandleSessionTimeout`, and `HandleServerSwitchTimeout` through English aliases (`WorldId`, `AccountId`, `ConnectionState`).
- Compatibility: Chinese state properties and timeout wrappers remain unchanged; hand-off timing, account keys, SQL/schema, protocol strings and packet contracts are unchanged.
- Verification: audited alias direction and wrapper recursion; paired GS/LoginServer Debug|x86 builds passed.

### LoginServer server-list wrapper parameter migration I

- Scope: normalized four LoginServer Chinese compatibility-wrapper parameters (`serverId`, `worldId`) to English naming in online-count, server-query, port-notice and restricted-user entrypoints.
- Compatibility: method names remain unchanged as `wrapper tương thích`; English core calls, packet payloads, command strings, SQL/schema and Lua exports are unchanged.
- Verification: audited overload/collision/recursion and cross-server caller parity; paired Debug|x86 builds passed.

### LoginServer connection-state identifier migration I

- Scope: renamed non-English/inconsistent backing identifiers in `KillClass`, `SevConnClass` and `NetState` (`userId`, `worldId`) while preserving public Chinese APIs and legacy wrappers.
- Compatibility: socket routing keys, LoginServer-GS commands, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited comments, wrapper recursion, overload/collision and callers; paired Debug|x86 builds passed.

### GS client version-state caller migration I

- Scope: routed the GS network-state version gate through `IsVersionVerified` instead of the legacy Chinese field at the internal disconnect check.
- Compatibility: the Chinese backing field remains for compatibility; version timeout value, packet/opcode handling, protocol commands, SQL/schema and Lua exports are unchanged.
- Verification: audited alias direction and version-gate callers; paired Debug|x86 builds passed.

### GS client disconnect callback migration I

- Scope: renamed the private version-timeout callback `自动断开事件` to `HandleAutomaticDisconnect` and updated its timer delegate registration.
- Compatibility: no public Chinese API was removed; timer duration, authentication condition, logs, packet/protocol, SQL/schema and Lua surfaces are unchanged.
- Verification: confirmed the callback has a Vietnamese business comment and one-way registration; paired Debug|x86 builds passed.

### GS packet sender canonicalization I

- Scope: made `SendMultiPacketCore` and `SendSinglePacketCore` the English canonical implementations; public `SendMultiPacket`/`SendSinglePacket` now call them directly.
- Compatibility: `Send多包` and `Send单包` remain explicit one-way `wrapper tương thích`; packet framing, offsets, lengths, encryption and opcodes are unchanged.
- Verification: audited recursion, overloads, caller direction, comments and packet diff; paired Debug|x86 builds passed.

### LoginServer framed sender parameter migration I

- Scope: normalized `SendFramedPacket` parameters from `toSendBuff/len` to `packetData/packetLength` for parity with GS sender APIs.
- Compatibility: `发送` remains an explicit `wrapper tương thích`; CC99 header bytes, payload offsets, length encoding, socket call, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited caller direction, wrapper recursion, parameter collisions and frame-byte invariance; paired Debug|x86 builds passed.

### GS raw packet sender parameter migration I

- Scope: normalized `NetState.Send` parameters from `toSendBuff/len` to `packetData/packetLength` to match LoginServer transport naming.
- Compatibility: public method signature shape is unchanged for callers; packet header values, offsets, fallback framing, socket writes, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited all `Send` callers, corrected the renamed log reference, and checked frame-byte invariance; paired Debug|x86 builds passed.

### GS receive/disconnect callback canonicalization I

- Scope: renamed private callbacks to `DecryptPacketPayload` and `RefreshClientConnectionMetadata`, and made `RemoveWorldRegistration` the English canonical world-cleanup method.
- Compatibility: `delWorldIdd` remains a one-way `wrapper tương thích`; `IDout`, logout entrypoints, packet decode bytes, socket cleanup, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited caller direction, recursion, visibility, comments and legacy-name collisions; paired Debug|x86 builds passed.

### GS logout notification canonicalization I

- Scope: made `NotifyLoginServerLogout` the English canonical logout-notification method and redirected internal GS disconnect paths to it.
- Compatibility: `IDout` remains an explicit `wrapper tương thích`; Listener callback `logout`, command `用户登出`, packet framing, SQL/schema and Lua exports are unchanged.
- Verification: audited caller direction, wrapper recursion, callback overloads, comments and protocol-string invariance; paired Debug|x86 builds passed.

### GS socket logout callback canonicalization I

- Scope: made `HandleSocketLogout` the English canonical socket cleanup callback and migrated `Listener` to call it.
- Compatibility: `logout` remains a one-way `wrapper tương thích`; session flags, logout notification, cleanup order, commands, packet, SQL/schema and Lua exports are unchanged.
- Verification: audited callback caller direction, recursion, comments and overloads; paired Debug|x86 builds passed.

### GS bot-offline mode canonicalization I

- Scope: made `EnableBotOfflineMode` the English canonical implementation for the bot-offline transition and migrated two internal callers.
- Compatibility: `离线挂机` remains a one-way `wrapper tương thích`; the distinct `Offline` training path, bot flag, socket disconnect, logs, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited semantic distinction between offline training and bot mode, callers, recursion and comments; paired Debug|x86 builds passed.

### GS cloud-offline mode canonicalization I

- Scope: made `EnableCloudOfflineMode` the English canonical implementation and migrated the internal player caller.
- Compatibility: `TreoMatTrenDamMayKhiOffline` remains a one-way `wrapper tương thích`; cloud flag, socket disconnect, logs, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited caller direction, wrapper recursion and state semantics; paired Debug|x86 builds passed.

### GS offline session canonicalization I

- Scope: renamed `Offline` and `DisposedOffline` implementations to `EnableOfflineTrainingMode` and `DisposeOfflineSession`, migrating the two training-mode callers.
- Compatibility: old public names remain one-way `wrapper tương thích`; bot/cloud branches, cleanup order, commands, packet, SQL/schema and Lua exports are unchanged.
- Verification: audited semantic distinction between offline modes, callers, wrapper recursion and comments; paired Debug|x86 builds passed.

### GS offline cleanup caller migration I

- Scope: migrated 15 cleanup callers from `DisposedOffline` to English canonical `DisposeOfflineSession` across Connect, Players, Form1 and frmRobot.
- Compatibility: `DisposedOffline` remains a one-way `wrapper tương thích`; 29 remaining legacy references are intentionally preserved for the next bounded batch; cleanup order, flags, commands, packet, SQL/schema and Lua exports are unchanged.
- Verification: caller count, recursion, overload/collision and comment audits passed; paired Debug|x86 builds passed.

### GS offline cleanup caller migration II

- Scope: migrated 20 `UserList` administrative/session cleanup callers from `DisposedOffline` to `DisposeOfflineSession`.
- Compatibility: legacy `DisposedOffline` wrapper remains for 7 remaining `UserList` calls and other modules; cleanup order, flags, commands, packet, SQL/schema and Lua exports are unchanged.
- Verification: audited caller counts, wrapper direction, recursion, overload/collision and comments; paired Debug|x86 builds passed.

### GS offline cleanup caller migration III

- Scope: migrated the final 7 `UserList` cleanup callers to `DisposeOfflineSession`; no internal `UserList` caller remains on `DisposedOffline`.
- Compatibility: public `DisposedOffline` remains as a one-way `wrapper tương thích` for external/legacy callers; cleanup state and all protocol/persistence surfaces are unchanged.
- Verification: audited remaining caller inventory, wrapper recursion, overload/collision and comments; paired Debug|x86 builds passed.

### GS offline cleanup caller migration IV

- Scope: migrated the final 2 GS `TMTool/HPHCreateItem` callers to `DisposeOfflineSession`.
- Compatibility: `DisposedOffline` remains only as a public one-way `wrapper tương thích`; all internal GS cleanup callers now use English canonical APIs.
- Verification: audited repository caller inventory, recursion, overload/collision and comments; paired Debug|x86 builds passed.

### GS session flag caller migration I

- Scope: migrated internal constructor, offline cleanup and socket-logout flag reads/writes to English aliases (`IsOfflineTraining`, `IsBot`, `IsCloudTraining`, `IsOnline`).
- Compatibility: Chinese backing fields remain unchanged; state values, cleanup order, command strings, packet payloads, SQL/schema and Lua exports are unchanged.
- Verification: audited alias direction, callers, recursion, overload/collision and comments; paired Debug|x86 builds passed.

### GS connection running-state identifier migration I

- Scope: renamed private backing field `m_xunning` to `isRunning` across 8 lifecycle/send references in GS `NetState`.
- Compatibility: public legacy property `xunning` and English `IsRunning` alias remain unchanged; socket state behavior, packet/protocol, SQL/schema and Lua exports are unchanged.
- Verification: audited all references, property direction, recursion/collision and comments; paired Debug|x86 builds passed.

### LoginServer AT transport canonicalization I

- Scope: renamed private `Decrypta` to `DecryptServerPacket` and normalized `AtServerConnect.Send` parameters to `packetData/packetLength`.
- Compatibility: AT socket callback and public `Send` signature shape remain unchanged; encryption algorithm, packet bytes, length, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited decrypt callers, parameter references, recursion/collision and comments; paired Debug|x86 builds passed.

### LoginServer AT payload sender canonicalization I

- Scope: made `SendBinaryPayload` the English canonical implementation in `ATSockClient` and migrated 10 AT confirmation callers in `ATPlayerHandler`.
- Compatibility: `Sendbyte` remains a one-way `wrapper tương thích`; AT frame header, payload length/offset, callback, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited 10 caller references, wrapper recursion, overload/collision and frame invariance; paired Debug|x86 builds passed.

### LoginServer AT connection identifier migration I

- Scope: normalized private field `Atport` to `atPort` and setup parameter `Port` to `port` in `AtServerConnect`.
- Compatibility: endpoint selection, configured port value, timer/callback behavior, commands, packets, SQL/schema and Lua exports are unchanged.
- Verification: audited all identifier references and case-collision risks; paired Debug|x86 builds passed.

### LoginServer AT setup lifecycle canonicalization I

- Scope: made `Setup` the English canonical connection initializer and migrated the AT handler plus reconnect timer callers.
- Compatibility: `Sestup` remains a one-way `wrapper tương thích`; endpoint, reconnect timing, socket callback, packet, command, SQL/schema and Lua exports are unchanged.
- Verification: audited caller inventory, wrapper recursion, overload/collision and Vietnamese method comments; paired Debug|x86 builds passed.

### GS activity-time state alias migration I

- Scope: added the English `LastActivityTime` state alias and routed GS connection initialization through it.
- Compatibility: legacy field `Ljtime` remains the backing field; timeout timing, packet/protocol, SQL/schema and Lua exports are unchanged.
- Verification: audited alias direction, caller usage, recursion/collision and Vietnamese business comment; paired Debug|x86 builds passed.

### GS disconnect timer identifier migration I

- Scope: renamed the private `自动断开` timer field and all 20 lifecycle references to `automaticDisconnectTimer`.
- Compatibility: the Chinese log text remains unchanged; timer duration/event, disposal order, packet/protocol, SQL/schema and Lua exports are unchanged.
- Verification: audited all references, callback registration, recursion/collision and runtime-surface invariance; paired Debug|x86 builds passed.

### GS/LoginServer receive-dispatch transport audit I

- Scope: audited 20 receive/dispatch/login/logout/hand-off methods across `SockClient` and `Connect`; normalized GS `SendText`/`发送` transport parameters to `message`.
- Compatibility: Chinese wrapper remains explicit `wrapper tương thích`; command strings, frame headers, packet payloads/opcodes/lengths, SQL/schema and Lua exports are unchanged.
- Verification: checked comments, caller direction, recursion, overloads, substring collisions and cross-server method parity; paired Debug|x86 builds passed.

### LoginServer AT socket state identifier migration I

- Scope: renamed private `dataReceive`/`disposed` fields to `receiveBuffer`/`isDisposed` across the AT socket receive, send and dispose lifecycle.
- Compatibility: public callbacks and methods remain unchanged; buffer sizing, socket callbacks, frame payloads, commands, SQL/schema and Lua exports are unchanged.
- Verification: audited all 16 state references, callback flow, collision risks and comments; paired Debug|x86 builds passed.

### LoginServer AT send callback canonicalization I

- Scope: canonicalized `OnSended` and both `OnSended2` implementations to `OnSendCompleted` and `OnAuxiliarySendCompleted`; active `BeginSend` registrations now use English names.
- Compatibility: retained one-way legacy callbacks marked `wrapper tương thích`; frame bytes, payload lengths, socket completion behavior, commands, SQL/schema and Lua exports are unchanged.
- Verification: audit comments, wrapper direction/recursion, overloads, substring collisions and callback registrations; paired Debug|x86 builds required.

### LoginServer connection model state identifier migration I

- Scope: renamed private backing fields `_绑定帐号`, `_离线挂机` and `m_线Id` to `boundAccount`, `offlineTraining` and `lineId`.
- Compatibility: public Chinese properties remain unchanged and English aliases continue to map to the same state; protocol commands, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited all 9 field references and property mappings; paired Debug|x86 builds passed.

### GS siege timer callback canonicalization I

- Scope: canonicalized four siege timer callbacks to `HandleSiegeTimer1` through `HandleSiegeTimer4`, including restart-path registrations.
- Compatibility: retained Chinese timer callbacks as explicit `wrapper tương thích`; diagnostic text, timer intervals, event order, command strings, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited all timer registrations, wrapper direction, recursion, collisions and comments; paired Debug|x86 builds passed.

### GS world-boss timer callback canonicalization I

- Scope: redirected world-boss spawn/despawn unregister paths, player invincibility expiry registration, and global boss timer registration to English handlers.
- Compatibility: retained the Chinese player callback as an explicit `wrapper tương thích`; diagnostic strings, timer behavior, commands, packets, SQL/schema and Lua exports are unchanged.
- Verification: audited callback registration/unregistration, wrapper direction, recursion and collision; paired Debug|x86 builds passed.

### GS wedding preparation timer canonicalization I

- Scope: redirected all three wedding preparation timer registrations to `HandleWeddingPreparationTimerExpired`.
- Compatibility: retained `预备时间结束事件` as a one-way `wrapper tương thích`; wedding timing, movement, messages, commands, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited all registrations, wrapper direction, recursion, overload/collision risk and Vietnamese business comment; paired Debug|x86 builds passed.

### GS NPC/form/party timer handler canonicalization I

- Scope: canonicalized seven private timer handlers across `NpcClass`, `Form1` and `组队Class`, and redirected all active registrations to English names.
- Compatibility: private legacy names had no external API surface; diagnostic Chinese log text, timer behavior, commands, packets, SQL/schema and Lua exports are unchanged.
- Verification: audited every registration and handler reference, comments, recursion, overload/collision risk; paired Debug|x86 builds passed.

### GS lucky-player event callback canonicalization I

- Scope: canonicalized the three public lucky-player timer callbacks and all timer registrations to English names.
- Compatibility: retained Chinese callbacks as explicit `wrapper tương thích`; reward timing, selection, messages, commands, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited registrations, wrapper direction, recursion, overload/collision risk and Vietnamese business comments; paired Debug|x86 builds passed.

### GS Players combat timer callback canonicalization I

- Scope: canonicalized six `Players` timer handlers for internal-power recovery, barrier-power recovery, coordinates, attack delay, automatic attack and map-movement completion; redirected eight active registrations.
- Compatibility: retained the three public Chinese callback names as explicit `wrapper tương thích`; timer intervals, combat/resource behavior, commands, packet data, SQL/schema and Lua exports are unchanged.
- Verification: audited all registrations and wrappers, comments, recursion, overloads and substring collisions; paired Debug|x86 builds passed.

### GS DB account/siege API canonicalization I

- Scope: canonicalized five DB methods for first-character lookup, read-mail cleanup, guild emblem updates and siege-temple occupation; migrated five GS callers.
- Compatibility: retained Chinese DB wrappers as explicit `wrapper tương thích`; SQL text, table/column names, parameters, command strings, packet data, schema and Lua exports are unchanged.
- Verification: audited caller direction, overload/collision risk, wrapper recursion and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB drop/loot history API canonicalization I

- Scope: canonicalized five DB methods for normal drop rates, drop history, first-drop lookup/history and box-opening history; migrated safe internal callers.
- Compatibility: retained Chinese DB wrappers as explicit `wrapper tương thích`; SQL literals, table/column names, parameters, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited method signatures, wrappers, caller direction, recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB account data API canonicalization II

- Scope: canonicalized five DB methods for account security code, account currency, online/offline referral lists and character data loading.
- Compatibility: retained Chinese DB APIs as explicit `wrapper tương thích`; stored-procedure names, SQL text, parameters, schema, commands, packet data and Lua exports are unchanged.
- Verification: audited signatures, caller compatibility, wrapper direction/recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB shop/warehouse history API canonicalization I

- Scope: canonicalized the two DB transaction-history methods for shop and warehouse records.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; SQL/table/column names, parameters, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited signatures, wrapper direction/recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB currency/honor/login history API canonicalization I

- Scope: canonicalized three DB history methods for currency changes, honor changes and login records.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; SQL/table/column names, parameters, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited signatures, wrapper direction/recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB account/history caller migration I

- Scope: migrated internal GS callers for currency, honor, login, security-code, online/offline-account and character-data APIs to their English canonical methods.
- Compatibility: Chinese wrappers remain available for legacy/external callers; comments retain historical names where useful, with no SQL/schema, command, packet or Lua changes.
- Verification: audited remaining code callers versus comments, wrapper recursion and signature resolution; paired Debug|x86 builds passed.

### GS DB shop/warehouse caller migration I

- Scope: migrated six shop/warehouse history callers in `Players` to `RecordStoreTransaction` and `RecordWarehouseTransaction`.
- Compatibility: Chinese DB methods remain one-way `wrapper tương thích`; all transaction arguments and SQL/table/column literals are unchanged.
- Verification: audited all callers, signatures, wrapper direction/recursion and collision risk; paired Debug|x86 builds passed.

### GS DB recharge ranking API canonicalization I

- Scope: canonicalized the two DB recharge-ranking implementations to `WriteRechargeRanking` and `UpdateRechargeRanking`; 20 `Form2` callers remain temporarily routed through wrappers for the next caller migration step.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; ranking SQL/table/column names, values, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited signatures, overload/collision risk and wrapper direction/recursion; paired Debug|x86 builds passed.

### GS DB recharge ranking caller migration I

- Scope: migrated all 20 `Form2` recharge-ranking callers to `WriteRechargeRanking` and `UpdateRechargeRanking`.
- Compatibility: Chinese DB methods remain explicit one-way `wrapper tương thích`; ranking arguments, SQL/table/column names, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited 20/20 caller references, signatures, wrapper direction/recursion and collision risk; paired Debug|x86 builds passed.

### GS DB item transaction/lock API canonicalization I

- Scope: canonicalized two DB methods for item transaction history and item-lock history.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; SQL/table/column names, parameters, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited signatures, wrapper direction/recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.

### GS DB item transaction/lock caller migration I

- Scope: migrated all 10 `Players` callers for item transaction and item-lock history to the English canonical APIs.
- Compatibility: Chinese DB methods remain explicit one-way `wrapper tương thích`; arguments, transaction types, SQL/table/column names, schema and Lua exports are unchanged.
- Verification: audited 10/10 caller references, signatures, wrapper direction/recursion and collision risk; paired Debug|x86 builds passed.

### GS DB guild war/emblem API canonicalization I

- Scope: canonicalized five DB APIs for guild-war betting, guild emblem application/query and guild role assignment.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; SQL/table/column names, parameters, commands, packet data, schema and Lua exports are unchanged.
- Verification: audited signatures, wrapper direction/recursion, overload/collision risk and SQL-literal invariance; paired Debug|x86 builds passed.
### GS DB guild lifecycle API canonicalization I

- Scope: canonicalized five DB APIs for guild creation validation, creation, joining, leaving and member removal; migrated all 15 GS caller sites to English names.
- Compatibility: retained Chinese APIs as explicit `wrapper tương thích`; SQL/stored-procedure text, schema, protocol commands, packet payloads/opcodes/lengths and Lua exports are unchanged.
- Verification: audited 15/15 caller migrations, wrapper direction/recursion, overload/collision risk and Chinese-name residue; paired Debug|x86 builds passed.
### GS DB guild query and daily-task API canonicalization I

- Scope: renamed guild member/data and daily-task query/update APIs to English canonical names with Vietnamese business comments.
- Compatibility: retained Chinese methods as one-way `wrapper tương thích`; SQL/schema, protocol commands, packet payloads/opcodes/lengths and Lua exports are unchanged.
- Verification: paired GS/LoginServer Debug|x86 builds passed; caller migration remains the next sub-step for this API group.

### GS DB honor/mail English facade batch I

- Scope: added 17 English-named entrypoints for honor, mail, marital and character-name operations with Vietnamese business comments.
- Compatibility: existing Chinese implementations and all SQL/stored-procedure, schema, protocol, packet and Lua surfaces remain unchanged; next step is to invert implementation direction and migrate callers.
- Verification: audited English names for Chinese-character residue and collisions; paired GS/LoginServer Debug|x86 builds passed.

### GS DB mail/relationship canonicalization II

- Scope: inverted six mail/relationship/character-name APIs so English contains the implementation and GS callers use English names.
- Compatibility: Chinese entrypoints are explicit one-way `wrapper tương thích`; SQL, schema, protocol commands, packet payloads/opcodes/lengths and Lua exports are unchanged.
- Verification: audited caller residue, wrapper direction/recursion, overload/collision risk and Vietnamese comments; paired Debug|x86 builds passed.

### GS DB honor update canonicalization I

- Scope: inverted four honor-update APIs to English implementations and migrated five GS callers.
- Compatibility: Chinese methods are one-way `wrapper tương thích`; SQL/stored procedures, schema, protocol, packet layout and Lua exports are unchanged.
- Verification: no Chinese caller residue for the group; comments, recursion, overload/collision and paired Debug|x86 builds passed.

### GS DB honor create/query caller migration I

- Scope: migrated 10 GS callers for eight honor creation/query APIs to English entrypoints.
- Compatibility: Chinese wrappers remain available; SQL/schema, protocol commands, packet payloads/opcodes/lengths and Lua exports are unchanged.
- Verification: no active Chinese caller residue in the group; diff check and paired Debug|x86 builds passed.

### GS DB daily-task caller migration I

- Scope: migrated seven daily-task caller sites to `GetPlayerDailyTask`, `AddPlayerDailyTaskCompletion` and `UpdatePlayerDailyTaskCompletion`; remaining caller sites are queued for the next micro-step.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; SQL/schema, protocol and packet contracts are unchanged.
- Verification: paired GS/LoginServer Debug|x86 builds passed and diff check is clean.

### GS DB daily-task and guild-query caller migration II

- Scope: migrated remaining daily-task callers plus 16 guild-query/custom-stage callers to English APIs.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; SQL/schema, protocol, packet and Lua contracts are unchanged.
- Verification: no targeted Chinese caller residue, diff check clean, and paired Debug|x86 builds passed.

### GS item-name caller migration I

- Scope: migrated the remaining DB item-name caller from the Chinese compatibility method to `GetItemName`.
- Compatibility: item byte layout, packet data, SQL parameters and Chinese wrapper remain unchanged.
- Verification: diff check and paired Debug|x86 builds passed.
### GS DB history parameter canonicalization I

- Scope: normalized Chinese parameter names in the English `RecordCurrencyChange` and `RecordHonorChange` implementations.
- Compatibility: SQL column names, SQL literals, wrappers, schema, protocol, packet and Lua exports are unchanged.
- Verification: parameter/caller audit, diff check and paired Debug|x86 builds passed.
### GS DB ranking/login parameter canonicalization II

- Scope: normalized English parameters in `WriteRechargeRanking`, `UpdateRechargeRanking` and `RecordLoginHistory`.
- Compatibility: Chinese wrapper signatures, SQL literals/placeholders, schema, protocol, packet and Lua exports are unchanged.
- Verification: diff check and paired GS/LoginServer Debug|x86 builds passed.
### GS DB item transaction parameter canonicalization I

- Scope: normalized Chinese implementation parameters in `RecordItemTransaction` and `RecordItemLock` to English names.
- Compatibility: Chinese wrapper signatures and SQL placeholders/literals, schema, protocol, packet and Lua exports remain unchanged.
- Verification: parameter audit, diff check and paired Debug|x86 builds passed.
### GS DB store/guild parameter canonicalization I

- Scope: normalized English parameters in `RecordStoreTransaction` and `RecordGuildWarBet`.
- Compatibility: Chinese wrappers, SQL literals/columns, schema, protocol, packet and Lua exports remain unchanged.
- Verification: parameter audit, diff check and paired Debug|x86 builds passed.
### GS DB warehouse/guild-war parameter canonicalization II

- Scope: normalized implementation parameters in `RecordWarehouseTransaction` and `UpdateGuildWarBet`.
- Compatibility: Chinese wrappers, SQL literals/columns, schema, protocol, packet and Lua exports remain unchanged.
- Verification: parameter audit, diff check and paired Debug|x86 builds passed.
### GS guild emblem/master API canonicalization II

- Scope: normalized emblem parameters and canonicalized guild-master transfer as `AssignGuildMasterRole`; migrated the active GS caller.
- Compatibility: retained Chinese `wrapper tương thích`; SQL, schema, protocol, packet and Lua surfaces are unchanged.
- Verification: wrapper/collision audit, diff check and paired Debug|x86 builds passed.
### GS faction honor local-variable canonicalization I

- Scope: normalized seven Chinese local variables in the English faction-honor implementation.
- Compatibility: SQL placeholders/literals, schema, protocol, packet, Lua exports and Chinese wrappers are unchanged.
- Verification: variable audit, diff check and paired Debug|x86 builds passed.
### GS honor ranking API canonicalization I

- Scope: canonicalized `Set个人荣誉数据` and `Set帮派荣誉数据` as `SetPlayerHonorData` and `SetGuildHonorData`; normalized their local variables to English.
- Compatibility: Chinese methods are one-way `wrapper tương thích`; SQL/stored procedures, schema, protocol, packet and Lua exports remain unchanged.
- Verification: wrapper/recursion/overload/collision audit and paired Debug|x86 builds passed.
### GS DB warehouse local-variable canonicalization I

- Scope: normalized four warehouse-loader local region variables to English `regionCode`.
- Compatibility: SQL keys/literals, schema, protocol, packet and Lua exports remain unchanged.
- Verification: local-variable audit, diff check and paired Debug|x86 builds passed.
### GS drop-history local-variable canonicalization I

- Scope: normalized 12 local variables in the English `RecordDrop` implementation.
- Compatibility: preserved drop log text, SQL table/columns/placeholders, schema, protocol, packet and Lua exports.
- Verification: variable audit, diff check and paired Debug|x86 builds passed.
### GS first-drop/box-opening local-variable canonicalization I

- Scope: normalized 24 local variables across `RecordFirstDrop` and `RecordBoxOpening` to English names.
- Compatibility: preserved drop/box log strings, SQL tables/columns/placeholders, schema, protocol, packet and Lua exports.
- Verification: diff check and paired Debug|x86 builds passed.
### GS honor creation API canonicalization I

- Scope: inverted four honor-creation APIs so English implementations are canonical and GS callers remain English.
- Compatibility: Chinese methods are one-way `wrapper tương thích`; SQL/stored procedures, schema, protocol, packet and Lua exports remain unchanged.
- Verification: wrapper direction/recursion and collision audit passed; paired Debug|x86 builds passed.
### GS honor query API canonicalization I

- Scope: inverted four honor-query APIs so English implementations are canonical; existing GS callers already use English names.
- Compatibility: Chinese methods are one-way `wrapper tương thích`; SQL/schema, protocol, packet and Lua surfaces remain unchanged.
- Verification: caller, wrapper/recursion and collision audit passed; paired Debug|x86 builds passed.
### GS master-apprentice API canonicalization I

- Scope: canonicalized four master-apprentice DB APIs and migrated six active GS callers to English names.
- Compatibility: Chinese methods are one-way `wrapper tương thích`; SQL/schema, protocol, packet and Lua exports remain unchanged.
- Verification: caller residue, wrapper direction/recursion, overload/collision, diff check and paired Debug|x86 builds passed.
### GS item and pet-equipment API canonicalization I

- Scope: canonicalized `IsPetEquipmentJobCompatible` and `GetItemLastTradeTime`; migrated two active pet-equipment callers.
- Compatibility: Chinese methods remain one-way `wrapper tương thích`; SQL/table identifiers and packet/Lua surfaces remain unchanged.
- Verification: wrapper direction/recursion, substring collision and paired Debug|x86 builds passed; seven legacy trade-time callers still intentionally use the wrapper pending the next caller-migration slice.
- Follow-up: all seven GS item-lock callers now use `GetItemLastTradeTime`; only the Chinese compatibility wrapper remains.
### GS equipment attribute workflow canonicalization I

- Scope: canonicalized ten `PlayersBes` equipment/stat methods, including guild level, orb, pet, flower-orb, blood-stone QiGong, collection, PVP and display workflows; migrated internal callers to English.
- Compatibility: Chinese entrypoints remain one-way `wrapper tương thích`; SQL identifiers, packet hex/payload and runtime protocol strings remain unchanged.
- Verification: English method comments, wrapper direction/recursion, overload/collision and caller residue audited; paired Debug|x86 builds passed.
- Note: parameter names remain unchanged where the implementation body is legacy-heavy; variable-only normalization is tracked separately to avoid unsafe blind replacement.
### GS crafting packet handler canonicalization II (in progress)

- Scope: moved the craft-action packet implementation to `HandleCraftAction` and retained `制作系统动作` as a one-way `wrapper tương thích`.
- Contract: packet offsets, hex payload, opcode, lengths and user-facing protocol strings are unchanged.
- Verification: GS and LoginServer Debug|x86 builds pass; remaining disassembly/creation handlers stay pending for the same batch.
- Completed: canonicalized the related disassembly validation/processing and crafted-item validation/creation methods; Chinese entrypoints are compatibility wrappers only.
### GS pet combat API canonicalization I

- Scope: canonicalized companion bonus and party/personal attack-health calculations into three English implementations; retained Chinese wrappers.
- Compatibility: no combat packet, SQL, schema or inter-server protocol surface changed.
- Verification: comments, wrapper direction/recursion, overload/collision and caller audit passed; paired Debug|x86 builds passed.
### GS inventory item-creation API canonicalization I

- Scope: canonicalized the 13-argument `AddItemWithAttributes` implementation used by inventory, pet, reward and shop flows; existing English callers remain canonical.
- Compatibility: retained the Chinese overload/wrapper surface and separately verified the 14-argument divine-power overload; packet bytes, item layout, SQL and protocol strings remain unchanged.
- Verification: 142 English call occurrences, wrapper direction/recursion, overload/collision and comment audit passed; paired Debug|x86 builds passed.
### GS gameplay random helper canonicalization I

- Scope: made `GetRandomNumber` the canonical implementation and retained `获取随机数1` as a `wrapper tương thích`.
- Compatibility: random range semantics and all gameplay callers remain unchanged; no packet/SQL/protocol surface changed.
- Verification: comment, recursion, collision and paired Debug|x86 build audit passed.
### GS trade-lock helper canonicalization I

- Scope: canonicalized `IsTradeItemLocked` and `IsItemJobLocked`, migrating eight GS callers in trade, warehouse and item-use paths.
- Compatibility: retained both Chinese entrypoints as one-way `wrapper tương thích`; trade-lock timing, item fields, SQL and packet surfaces remain unchanged.
- Verification: caller residue, wrapper direction/recursion, overload/collision, comments and paired Debug|x86 builds passed.
### GS warehouse workflow canonicalization I

- Scope: canonicalized five warehouse APIs: item operation plus personal, shared, companion and pet warehouse initialization.
- Compatibility: Chinese entrypoints remain one-way `wrapper tương thích`; warehouse packet construction, item layout, SQL and database loading behavior remain unchanged.
- Verification: 27 call/usage points, wrapper direction/recursion, overload/collision, comments and paired Debug|x86 builds passed.
### GS inventory item-creation overload canonicalization II

- Scope: canonicalized the 14-argument `AddItemWithAttributes` overload carrying divine-power data.
- Compatibility: retained the Chinese overload as a one-way `wrapper tương thích`; overload separation from the 13-argument API, item mapping, packet bytes and SQL remain unchanged.
- Verification: declaration/caller, overload collision, wrapper recursion and comment audit passed; paired Debug|x86 builds passed.
### GS bound-item API canonicalization I

- Scope: canonicalized three bound-item APIs for character inventory, personal warehouse and shared warehouse.
- Compatibility: preserved Chinese entrypoints and named parameters as `wrapper tương thích`; item binding flags, packet layouts and storage behavior remain unchanged.
- Verification: overload/named-argument compatibility, wrapper direction/recursion, comments and paired Debug|x86 builds passed.
### GS pet inventory validation helper canonicalization I

- Scope: canonicalized five helpers for companion empty-slot lookup, stack-limit validation, pet/spirit item classification and pet-item classification; migrated nine warehouse callers.
- Compatibility: Chinese entrypoints remain one-way `wrapper tương thích`; item IDs, quantity limits, warehouse state and packet behavior remain unchanged.
- Verification: caller residue, wrapper recursion, overload/collision, comments and paired Debug|x86 builds passed.
### GS warehouse equipment transfer canonicalization I

- Scope: canonicalized `AddItemFromWarehouse` and `RemoveItemFromWarehouse` implementations for warehouse-to-inventory and inventory-to-warehouse transfers.
- Compatibility: Chinese entrypoints remain `wrapper tương thích` with legacy parameter names; item quantities, money checks, warehouse state, packet layout and SQL behavior remain unchanged.
- Verification: declaration/overload and wrapper audit passed; paired Debug|x86 builds passed. Remaining legacy callers are tracked for controlled migration.
### GS warehouse transfer caller migration II

- Scope: migrated 14 warehouse callers to `AddItemFromWarehouse`, `RemoveItemFromWarehouse` and `UpdateWarehouseMoney`.
- Compatibility: Chinese declarations remain one-way `wrapper tương thích`; named parameters and warehouse packet/SQL contracts remain unchanged.
- Verification: Chinese residue is limited to three wrappers; caller, recursion, overload/collision, comments and paired Debug|x86 builds passed.
### LoginServer hand-off state caller migration I

- Scope: migrated five internal `SockClient` callers from `PacketServerSwitch` to canonical `PacketServerSwitchFlag` during LoginServer-to-GS hand-off.
- Compatibility: retained `PacketServerSwitch` and Chinese backing field as compatibility surfaces; command text, field ordering and packet payload remain unchanged.
- Verification: caller/residue, wrapper direction, protocol string and paired Debug|x86 builds passed.
### GS item attribute state canonicalization I

- Scope: canonicalized four `Itimesx` state properties as `Quantity`, `AttributeType`, `QigongAttributeType` and `AttributeQuantity`; constructor now calls the English parser directly.
- Compatibility: Chinese properties and `属性阶段` remain one-way `wrapper tương thích`; encoded attribute bytes and parse offsets are unchanged.
- Verification: comment, wrapper direction, collision and paired Debug|x86 builds passed.
### GS configuration API canonicalization I

- Scope: made 11 feature-configuration properties use English canonical backing-field access and added the corrected `PetExperienceRate` name.
- Compatibility: retained all Chinese configuration properties and the misspelled `PetExperiencexate` alias; configuration values and bitmask behavior remain unchanged.
- Verification: comment, alias direction, collision and paired Debug|x86 builds passed.
### GS lottery reward state canonicalization I

- Scope: canonicalized four reward-state properties as `NoticeEnabled`, `BindingEnabled`, `DisplayEnabled` and `UsageDays`.
- Compatibility: retained Chinese properties as one-way `wrapper tương thích`; lottery selection and reward values are unchanged.
- Verification: comment, wrapper direction, collision and paired Debug|x86 builds passed.
### GS crafting item state API canonicalization I

- Scope: added 16 English canonical properties to `HcItimesClass` for slot, raw item data, IDs, quantities, attributes, enhancement, stage, qigong and four attribute records.
- Compatibility: preserved existing Chinese properties and `FLD_*` data members; no encoded item bytes, offsets, schema or packet behavior changed.
- Verification: comments, name-collision and paired Debug|x86 builds passed.
### GS ranking and event model API canonicalization I

- Scope: added 10 documented English properties to `EventTopClass` and canonicalized `Guildxanking.Rebirth` while correcting the legacy `xebirth` typo.
- Compatibility: Chinese data fields and the `xebirth`/Chinese ranking aliases remain available; record layout and persistence mapping are unchanged.
- Verification: comment, collision, alias direction and paired Debug|x86 builds passed.
### GS guild model type canonicalization I

- Scope: canonicalized the English type names `GuildRanking` and `GuildBattleRecord`.
- Compatibility: retained `Guildxanking`, `GuildBattlexecord` and Chinese subclasses as compatibility types; field layout and persistence mapping are unchanged.
- Verification: type collision, inheritance compatibility and paired Debug|x86 builds passed.
### GS mission promotion caller migration I

- Scope: migrated 16 internal mission-stage callers to `SetMissionStage` across the promotion flow; related English promotion handlers remain the canonical implementations.
- Compatibility: retained Chinese `设置任务` as the legacy wrapper/declaration; mission IDs, stages, opcodes, packet bytes and persistence behavior remain unchanged.
- Verification: caller residue, wrapper direction, recursion and paired Debug|x86 builds passed.
### GS abnormal status caller migration I

- Scope: migrated 10 internal abnormal-status callers to `ApplyStatusEffect`, `StartBleedingPlayerEffect`, `StartBleedingMonsterEffect` and `StartManaDrainEffect` across status and player combat flows.
- Compatibility: retained the two Chinese `状态效果` overloads and bleeding/mana wrappers; status durations, effect IDs and combat behavior remain unchanged.
- Verification: overload, caller residue, wrapper direction and paired Debug|x86 builds passed.
### GS status lifecycle caller migration I

- Scope: migrated six typed status cleanup callers in `Players.cs` and `RWSXB.cs` to `ClearExpiredStatus`, `ClearNewStatus` and `ClearAdditionalStatus`.
- Compatibility: retained timer/event Chinese methods for framework and legacy dispatch; status IDs, disposal order and gameplay behavior remain unchanged.
- Verification: typed caller audit, overload/collision review and paired Debug|x86 builds passed.
### GS skill API caller migration I

- Scope: migrated internal `InitializeSkill` and `LearnSkillFromBook` callers to English canonical APIs.
- Compatibility: retained Chinese skill entrypoints for legacy/reflection use; skill IDs, learning rules and persistence behavior remain unchanged.
- Verification: caller residue, wrapper direction and paired Debug|x86 builds passed.
### GS bloodstone qigong bonus caller migration I

- Scope: migrated 68 `PlayersBes` callers to `GetSingleQiGongBonusFromBloodstone`.
- Compatibility: retained the Chinese bonus method as the single legacy wrapper; qigong IDs, equipment formulas and persistence/protocol behavior remain unchanged.
- Verification: caller residue is wrapper-only, substring collision/recursion audit passed, and paired Debug|x86 builds passed.
### GS item accessor caller migration I

- Scope: migrated nine internal item accessor calls to English canonical APIs for global ID, quantity, attributes, weight and item-name lookup.
- Compatibility: retained Chinese accessor wrappers and legacy property names; item bytes, IDs, weights and lookup behavior remain unchanged.
- Verification: caller, wrapper direction, collision and paired Debug|x86 builds passed.
### GS player status packet API canonicalization I

- Scope: canonicalized the high-fanout `Players` status API as `ApplyStatusEffect(byte[], int, int)` and renamed its implementation parameters to English.
- Compatibility: retained `状态效果` with legacy parameter names as a one-way `wrapper tương thích`; opcode `34560`, payload order, offsets and nearby broadcast behavior are unchanged.
- Verification: overload/recursion/parameter mapping audit and paired Debug|x86 builds passed; legacy caller migration remains queued.
### GS player status caller migration II

- Scope: migrated 330 internal `Players` status-effect callers to `ApplyStatusEffect`; the Chinese API is now declaration-only compatibility surface.
- Compatibility: preserved `状态效果(byte[], int, int)` and legacy parameter names; opcode `34560`, payload order, offsets and broadcast behavior remain unchanged.
- Verification: caller residue, receiver/overload, recursion, collision and paired Debug|x86 builds passed.
### GS extended status packet API canonicalization I

- Scope: canonicalized `Players.ApplyNewStatusEffect` and migrated its two internal callers.
- Compatibility: retained `状态效果New` with legacy parameter names as a one-way `wrapper tương thích`; opcode `35328`, field order, payload values and offsets remain unchanged.
- Verification: parameter mapping, recursion, collision and paired Debug|x86 builds passed.
### GS NPC reward calculation API canonicalization I

- Scope: canonicalized four NPC reward methods as `CalculateExperienceReward`, `CalculateMoneyReward`, `CalculateTrainingReward` and `CalculateAscensionTrainingReward`; migrated `DistributeDeathRewards` callers.
- Compatibility: retained Chinese reward methods as one-way `wrapper tương thích`; reward formulas, random ranges, item/gameplay data and persistence behavior remain unchanged.
- Verification: method placement, recursion, caller and paired Debug|x86 builds passed.
### GS NPC damage dealer API canonicalization I

- Scope: canonicalized `FindTopDamageDealer` and migrated two internal callers in NPC death/combat flows.
- Compatibility: retained `取最大攻击伤害者` as a one-way `wrapper tương thích`; damage aggregation, party calculation and combat effects remain unchanged.
- Verification: caller, recursion, collision and paired Debug|x86 builds passed.
### GS NPC drop API canonicalization I

- Scope: canonicalized the three-argument NPC `DropItem` implementation and preserved its legacy entrypoint.
- Compatibility: retained `掉出物品` as a one-way `wrapper tương thích`; drop data, item IDs, packet generation and persistence behavior remain unchanged.
- Verification: signature, wrapper direction and paired Debug|x86 builds passed; internal caller migration remains queued for a line-safe patch.
### GS NPC drop caller migration I

- Scope: migrated six internal `NpcClass` drop callers to the canonical `DropItem` method.
- Compatibility: retained `掉出物品` as the declaration-only `wrapper tương thích`; item drop data, packet generation and persistence behavior remain unchanged.
- Verification: caller residue, overload/collision, recursion and paired Debug|x86 builds passed.
### GS boss drop API canonicalization I

- Scope: canonicalized the boss-drop implementation as `ProcessBossMonsterDrop` and migrated its internal caller.
- Compatibility: retained `BOSS怪掉落` as a one-way `wrapper tương thích`; boss drop selection, item data, packet generation and persistence behavior remain unchanged.
- Verification: method placement, caller residue, recursion and paired Debug|x86 builds passed.
### GS party job restriction API canonicalization I

- Scope: canonicalized `CalculatePartyJobRestriction` and migrated its internal reward/damage caller.
- Compatibility: retained `队伍限制职业` as a one-way `wrapper tương thích`; restriction thresholds and reduction ratios remain unchanged.
- Verification: caller, mapping, recursion, collision and paired Debug|x86 builds passed.
### GS NPC combat broadcast caller migration I

- Scope: migrated four internal NPC combat/status callers to `BroadcastYanwangBurstAttack`, `ClearMonsterAbsorption`, `CollectNearbyPlayers` and `UpdateNpcDeathData`.
- Compatibility: retained Chinese broadcast/status wrappers for legacy dispatch; damage, range checks, death state and packet behavior remain unchanged.
- Verification: receiver/overload, caller, recursion and paired Debug|x86 builds passed.
### GS NPC area broadcast caller migration I

- Scope: migrated eight internal raw NPC broadcast callers to `BroadcastNpcData`.
- Compatibility: retained `广播数据` as the legacy wrapper path; packet bytes, lengths, recipients and operation codes remain unchanged.
- Verification: caller residue, receiver mapping, recursion and paired Debug|x86 builds passed.
### GS NPC death/drop workflow caller migration I

- Scope: migrated internal NPC death/drop/reward callers to `DropQuestItemOnDeath`, `DistributeDeathDrop`, `DistributeDeathRewards`, `SpawnDroppedItems`, `ProcessNormalMonsterDrop`, `ProcessEliteMonsterDrop`, `ProcessElitePlayerDrop`, `GrantCombatRewards` and `SendDeathData`.
- Compatibility: retained Chinese wrappers only for legacy callers; reward formulas, drop selection, packet state, SQL/schema and Lua surfaces remain unchanged.
- Verification: Chinese residue is wrapper-only for this group and GS/LoginServer Debug|x86 builds passed.
### GS NPC state/combat caller migration II

- Scope: migrated internal callers for NPC death/removal, abnormal-status refresh, Qin reflect damage and war-statue status icon to English implementations.
- Compatibility: retained Chinese wrapper and virtual overload surfaces; no packet layout, opcode, protocol command, SQL/schema or Lua export changes.
- Verification: wrapper/overload/collision audit passed and paired Debug|x86 builds passed.
### LoginServer hand-off English property storage I

- Scope: redirected 11 English `playerS` hand-off/session properties to their existing English backing fields instead of routing through Chinese properties.
- Compatibility: Chinese properties remain available as wrappers over the same storage; protocol command strings, hand-off field ordering, payload values, SQL/schema and Lua exports are unchanged.
- Verification: property mapping, alias recursion, collision and paired Debug|x86 builds passed.
### LoginServer hand-off English property storage II

- Scope: redirected seven additional English session aliases for account, character, logout, offline, switching and packet-switch state to English backing fields.
- Compatibility: Chinese properties remain available over the same state; protocol command strings and hand-off payload ordering/values are unchanged.
- Verification: alias recursion, overload/collision and paired Debug|x86 builds passed.
### LoginServer timer state storage I

- Scope: moved the two LoginServer session/hand-off timer storages to private English backing fields.
- Compatibility: retained `npcyd` and `换线timer` as explicit `wrapper tương thích` properties; timer intervals, event handlers and lifecycle are unchanged.
- Verification: timer mapping, recursion, collision and paired Debug|x86 builds passed.
### LoginServer session timer caller migration I

- Scope: migrated 15 internal timer disposal callers from `npcyd` to `SessionActivityTimer` across `Form1`, `World` and `userlist`.
- Compatibility: retained `npcyd` as a `wrapper tương thích` property over the same English timer storage; timer lifecycle and session behavior are unchanged.
- Verification: caller residue, property mapping, recursion/collision and paired Debug|x86 builds passed.
### GS player combat/session state English aliases I

- Scope: added 20 English properties for player shop, notification, combat-skill, event, trade and robot-target state.
- Compatibility: preserved the original Chinese public fields and their storage; no packet/reflection fields, protocol commands, SQL/schema or Lua exports were changed.
- Verification: property collision/recursion audit and paired Debug|x86 builds passed.
### GS robot target caller migration I

- Scope: migrated the robot shopping target workflow to `RobotTargetX` and `RobotTargetY` for target initialization, distance calculation and movement dispatch.
- Compatibility: retained the original Chinese fields and English alias mapping; robot coordinates, movement timing and packet behavior are unchanged.
- Verification: caller residue, type mapping, alias recursion/collision and paired Debug|x86 builds passed.
### GS player time/trade caller migration I

- Scope: migrated internal callers for message/lion cooldowns, PK skill, box timing, personal shop timing and trade placement/completion to English properties.
- Compatibility: Chinese fields remain the same storage and initialization path; gameplay timing, trade behavior, packet state, SQL/schema and Lua exports are unchanged.
- Verification: caller residue, type/overload, alias recursion/collision and paired Debug|x86 builds passed.
### GS wedding state caller migration I

- Scope: migrated wedding map, ticket and mode callers to `WeddingMapId`, `WeddingEntryTicket` and `WeddingMode` across ceremony entry, application and preparation timeout flows.
- Compatibility: Chinese fields remain unchanged storage; map IDs, ticket IDs, mode values, movement and packet behavior are preserved.
- Verification: caller residue, type/overload, alias recursion/collision and paired Debug|x86 builds passed.
### GS Wedding internal state canonicalization I

- Scope: canonicalized `Wedding` mode/stage state to `CeremonyMode` and `CeremonyStage` and migrated internal workflow references.
- Compatibility: preserved `婚礼模式` and `婚礼进程` storage and player-side `WeddingMode`; map, timer and event behavior remain unchanged.
- Verification: type collision across `Wedding` and `Players` was corrected; final audit and paired Debug|x86 builds passed.
### GS Wedding timer state aliases I

- Scope: added 12 English aliases for wedding preparation, ceremony phases, guest thanks and end timers, and migrated internal timer operations to them.
- Compatibility: preserved Chinese timer fields and event callbacks; intervals, lifecycle, map state, packet behavior, SQL/schema and Lua exports are unchanged.
- Verification: readonly assignment collision was corrected to retain the original field initialization; final type/recursion/collision audit and paired builds passed.
### GS Wedding event state canonicalization II

- Scope: canonicalized private venue, preparation deadline, preparation stage value and ceremony start-time references to English state properties.
- Compatibility: preserved original private storage and all event timing, log text, map state, packet behavior, SQL/schema and Lua surfaces.
- Verification: readonly initialization boundaries and property recursion/type checks passed with paired Debug|x86 builds.
### GS Wedding participant state canonicalization I

- Scope: renamed private wedding participant fields and constructor parameters to `_groom`, `_bride`, `groom`, `bride`, `mapId` and `mode`; migrated participant/map references.
- Compatibility: constructor behavior, participant objects, map IDs, event messages, timers, packet state, SQL/schema and Lua exports are unchanged.
- Verification: constructor/type/caller audit and paired Debug|x86 builds passed.
### GS shop cooldown caller migration I

- Scope: migrated nine internal shop and treasure-store cooldown callers to `LastShopUseTime` and `LastTreasureItemUseTime`.
- Compatibility: retained Chinese timestamps as unchanged storage; cooldown thresholds, item behavior, config keys, packet state, SQL/schema and Lua exports are unchanged.
- Verification: caller/type audit and paired Debug|x86 builds passed.
### GS treasure-store cooldown caller migration II

- Scope: migrated the remaining eight repeated treasure-store branches to `LastTreasureItemUseTime`.
- Compatibility: retained the Chinese timestamp field and English alias mapping; item IDs, cooldown config, usage logging, packet state, SQL/schema and Lua exports are unchanged.
- Verification: caller residue is limited to declaration/alias/initialization; recursion, collision and paired Debug|x86 builds passed.
### GS synthesis state caller migration I

- Scope: migrated 131 internal synthesis/revival state references from `元宝合成开关` to `GoldIngotSynthesisEnabled`.
- Compatibility: retained the Chinese field and English alias over the same storage; values `0/1`, item IDs, transaction logging, packet state, SQL/schema and Lua exports are unchanged.
- Verification: Chinese residue is declaration/alias-only; caller, branch, recursion/collision and paired Debug|x86 builds passed.
### GS player combat state English aliases II

- Scope: added 20 English properties for movement targets, attack targets, rage, offline training, PK, overload, status seal and attack-control state.
- Compatibility: preserved original Chinese public fields and storage; no packet/reflection fields, protocol commands, SQL/schema or Lua exports were changed.
- Verification: property type, collision/recursion audit and paired Debug|x86 builds passed.
### GS player combat caller migration I

- Scope: migrated internal callers for the 19 newly added movement/attack/session properties to English names.
- Compatibility: retained Chinese fields and aliases; packet/reflection behavior and state values are unchanged.
- Verification: audit caught and corrected the `怒气` substring collision inside method name `清除怒气`; final caller/residue audit and paired Debug|x86 builds passed.
### GS offline training caller migration I

- Scope: migrated the external robot control caller in `frmRobot` from `是否人物离线挂机` to `IsOfflineTrainingCharacter`.
- Compatibility: retained the Chinese field and English alias over identical storage; offline-training state and protocol behavior are unchanged.
- Verification: external caller residue audit passed; no additional safe callers exist in the selected combat-state group.
### GS item and instance state caller migration I

- Scope: migrated expedition party/revive state, offline training/combat targets, packet-limit lookup and box-notification callers to English properties.
- Compatibility: retained Chinese public storage and English aliases; packet offsets, lengths, values, protocol commands, SQL/schema and Lua exports are unchanged.
- Verification: audited Chinese residue, alias direction, substring collisions and overload boundaries; paired Debug|x86 builds passed.
### GS compatibility wrapper documentation batch I

- Scope: documented 21 existing Chinese compatibility wrappers for party, quest, training, auxiliary equipment and honor workflows.
- Compatibility: wrappers remain one-way delegates to existing English implementations; packet payload/opcodes, SQL/schema, protocol commands and Lua exports are unchanged.
- Verification: audited wrapper direction, overloads, comments and collision risk; paired Debug|x86 builds passed.
### GS compatibility wrapper documentation batch II

- Scope: documented 21 party, mentor, PVP and guild-war Chinese compatibility wrappers with Vietnamese business comments.
- Compatibility: retained one-way delegation to existing English implementations; packet payload/opcodes, SQL/schema, protocol commands and Lua exports are unchanged.
- Verification: audited comment placement, wrapper direction, overloads and collision risk; paired Debug|x86 builds passed.
### GS drop and event state English aliases I

- Scope: added 14 English drop-configuration properties plus 8 faction-war/PVP event state properties over unchanged Chinese storage.
- Compatibility: preserved drop values, timers, event state, packet/protocol behavior, SQL/schema and Lua exports.
- Verification: audited property backing direction, recursion/collision, initialization and paired Debug|x86 builds.
### GS drop and faction-war caller migration I

- Scope: migrated runtime callers for drop quantity/member/guaranteed-drop state and faction-war end/victory state to English properties.
- Compatibility: retained Chinese declarations and SQL column names; drop selection, counters, event timing, packet/protocol, SQL/schema and Lua exports are unchanged.
- Verification: audited declaration/alias residue, SQL-string boundaries, state direction and paired Debug|x86 builds.
### GS PVP and event callback wrapper documentation I

- Scope: documented 20 PVP/event/drop callback compatibility APIs with Vietnamese business comments.
- Compatibility: retained callback names, timer registration order, event state, packet/protocol, SQL/schema and Lua exports.
- Verification: audited wrapper direction, timer overloads, collision risk and paired Debug|x86 builds.
### GS PVP timer state canonicalization I

- Scope: renamed six private PVP timer backing fields to `_pvpTimer1.._pvpTimer6` and English participant constructor parameters; migrated all internal timer lifecycle references.
- Compatibility: retained Chinese timer callback wrappers, callback registration order, packet/log output, SQL schema and gameplay behavior.
- Verification: audited timer residue, alias direction, disposal lifecycle, overloads and paired Debug|x86 builds.

### GS faction-war event state canonicalization I

- Scope: renamed EventClass preparation/battle deadlines, five timer backing fields and event NPC list to English; migrated all lifecycle callers.
- Compatibility: retained Chinese event callback wrappers and public state fields, preserving intervals, callback order, event messages, SQL/log strings, packet/protocol and Lua exports.
- Verification: audited English backing state, Chinese residue, disposal lifecycle, callback overloads and paired Debug|x86 builds.
### GS Boss event timer state canonicalization I

- Scope: renamed three Nanlin Zhongli event timer backing fields and the countdown deadline to English; migrated all lifecycle callers.
- Compatibility: retained Chinese callback wrappers, timer intervals/order, event messages, packet/protocol, SQL/schema and Lua exports.
- Verification: audited old-name residue, timer disposal lifecycle, callback overloads and paired Debug|x86 builds.
### GS Immortal-Demon event state canonicalization I

- Scope: renamed five event timer backing fields plus battle deadline/countdown/event-time state in `仙魔大战Class`; renamed combat thread state in `ThreadWithState` and migrated callers.
- Compatibility: preserved Chinese public class/callback APIs, event command strings, timer intervals/order, packet/protocol, SQL/schema and Lua exports.
- Verification: audited old-name residue, timer disposal lifecycle, overloads, thread argument mapping and paired Debug|x86 builds.
### GS world-boss and Fumo-instance timer state canonicalization I

- Scope: renamed world-boss spawn/despawn timers and countdown state, plus Fumo-instance preparation/completion timers and countdown state, to English backing fields.
- Compatibility: retained Chinese class/callback APIs, public Fumo deadline field, timer intervals/order, event messages, packet/protocol, SQL/schema and Lua exports.
- Verification: audited old-name residue, public compatibility boundary, timer disposal lifecycle and paired Debug|x86 builds.
### GS Ice-Palace, Brawl and RPS timer state canonicalization I

- Scope: renamed timer, deadline and countdown backing state in `冰宫内城副本`, `大乱斗系统` and `猜拳系统` to English and migrated lifecycle callers.
- Compatibility: retained Chinese class/callback APIs, public Fumo-style deadline boundaries, intervals/order, event messages, packet/protocol, SQL/schema and Lua exports.
- Verification: audited old-name residue, timer disposal lifecycle, callback overloads and paired Debug|x86 builds.
### GS red-packet, arena and guild-war timer state canonicalization I

- Scope: renamed timer/deadline/countdown state in `红包雨系统` and `比武泡点系统`; renamed score map, four timers and three time fields in `帮派战_门战`.
- Compatibility: retained Chinese class/callback APIs, timer intervals/order, event messages, packet/protocol, SQL/schema and Lua exports.
- Verification: audited old-name residue, score-map mapping, timer disposal lifecycle, callback overloads and paired Debug|x86 builds.
### GS Wedding timer state canonicalization I

- Scope: renamed 12 internal ceremony timer fields in `Wedding` to English and migrated all lifecycle callers; retained existing English timer properties as the stable internal access surface.
- Compatibility: retained Chinese callback wrappers, ceremony messages, timer intervals/order, packet/protocol, SQL/schema and Lua exports.
- Verification: audited property-to-field mapping, wrapper direction, overloads, substring collisions, timer disposal lifecycle and paired Debug|x86 builds.
### GS siege-war and field-boss state canonicalization I

- Scope: renamed siege preparation/staging/battle deadlines and event start state in `攻城战`; renamed field-boss spawn/despawn times, timers and monster collection in `野外BOSS`.
- Compatibility: retained Chinese public APIs, callback wrappers, event/log messages, timer intervals/order, packet/protocol, SQL/schema and Lua exports.
- Verification: audited caller residue, timer disposal lifecycle, wrapper direction, substring collisions and paired Debug|x86 builds.
### GS NetState connection-mode backing state canonicalization I

- Scope: renamed four internal `NetState` backing fields for offline training, bot, cloud training and bound account to English; migrated their property accessors without changing connection behavior.
- Compatibility: retained Chinese properties and LoginServer command strings, packet/protocol layout, SQL/schema and Lua exports.
- Verification: audited property-to-field mapping, wrapper direction, recursion, caller residue and paired Debug|x86 builds.
### GS NetState authentication and hand-off state canonicalization I

- Scope: moved five connection state values (login start time, online, authenticated, server switching and version verified) to private English storage and migrated English canonical properties to use it.
- Compatibility: retained Chinese public property names as explicit `wrapper tương thích`; preserved LoginServer commands, packet/protocol layout, SQL/schema and Lua exports.
- Verification: audited wrapper direction, recursion, property callers, reflection-sensitive protocol surfaces and paired Debug|x86 builds.
### LoginServer SockClient connection backing state canonicalization I

- Scope: renamed three internal `SockClient` backing fields for server ID, running state and disposal state to English; preserved the existing English connection properties and packet methods.
- Compatibility: preserved Chinese legacy methods/properties, inter-server command strings, frame/payload layout, SQL/schema and Lua exports.
- Verification: audited property-to-field mapping, lifecycle callers, wrapper direction, overloads and paired Debug|x86 builds.
### LoginServer player hand-off packet state canonicalization I

- Scope: renamed the LoginServer `playerS` hand-off packet backing field to English and kept both legacy Chinese access paths over the same storage.
- Compatibility: preserved `封包换线` as explicit `wrapper tương thích`, hand-off command text, packet payload order, SQL/schema and Lua exports.
- Verification: audited zero old backing-field residue, property mapping, caller usage, wrapper direction and paired Debug|x86 builds.
### GS Players potion cooldown state canonicalization I

- Scope: renamed the `Players` potion-use cooldown field to `_potionUseTime` and migrated all recovery/auto-use callers.
- Compatibility: preserved packet handlers, item IDs, gameplay timing values, SQL/schema and Lua exports.
- Verification: audited old-name residue, cooldown caller coverage, collision risk and paired Debug|x86 builds.
### GS Players skill-list state canonicalization I

- Scope: renamed two internal skill lists in `Players` to `_skills` and `_skillList`, migrating their linked combat and random-skill callers.
- Compatibility: preserved public skill APIs, combat behavior, packet/protocol, SQL/schema and Lua exports.
- Verification: audited exact-symbol residue, caller mapping, collision risk and paired Debug|x86 builds.
### LoginServer World shout queue state canonicalization I

- Scope: moved shout queue, shout sequence ID and shout queue limit storage to private English fields; retained English canonical properties for runtime callers.
- Compatibility: retained Chinese names as explicit `wrapper tương thích`; preserved announcement commands, packet/protocol, SQL/schema and Lua exports.
- Verification: audited property mapping, caller residue, wrapper direction, recursion and paired Debug|x86 builds.
### LoginServer connection configuration backing state canonicalization I

- Scope: moved five connection configuration values (main/secondary login ports, retry interval, primary socket state and invalid-session disconnect policy) to private English storage.
- Compatibility: retained Chinese configuration properties as explicit `wrapper tương thích`; preserved Chinese INI keys, inter-server commands, packet/protocol, SQL/schema and Lua exports.
- Verification: audited literal preservation, property mapping, substring collisions, callers and paired Debug|x86 builds.
### LoginServer connection policy backing state canonicalization I

- Scope: moved six IP/region filtering and socket policy values to private English storage; English canonical properties now access the new storage.
- Compatibility: retained Chinese configuration properties as explicit `wrapper tương thích`; preserved INI keys, log text, inter-server commands, packet/protocol, SQL/schema and Lua exports.
- Verification: audited literal preservation, overlap collisions, property mapping, wrapper direction and paired Debug|x86 builds.
### LoginServer multi-login policy backing state canonicalization I

- Scope: moved six multi-login and recheck policy values to private English storage; English canonical properties now drive LoginServer session policy.
- Compatibility: retained Chinese configuration properties as explicit `wrapper tương thích`; preserved INI keys, session commands, packet/protocol, SQL/schema and Lua exports.
- Verification: audited literal preservation, property mapping, wrapper direction, recursion and paired Debug|x86 builds.
### LoginServer routing configuration backing state canonicalization I

- Scope: moved six routing values (region ID, line states, real-line switch, node state, GS IP and server name) to private English storage.
- Compatibility: retained Chinese configuration properties as explicit `wrapper tương thích`; preserved INI keys, command strings, packet/protocol, SQL/schema and Lua exports.
- Verification: audited literal preservation, property mapping, overlap collisions, callers and paired Debug|x86 builds.
### LoginServer infrastructure configuration backing state canonicalization I

- Scope: moved seven infrastructure values (gateway/account ports, login connection limits, registration URL, buffer multiplier and encryption flag) to private English storage.
- Compatibility: retained Chinese configuration properties as explicit `wrapper tương thích`; preserved INI keys, command strings, packet/frame layout, SQL/schema and Lua exports.
- Verification: audited literal preservation, overlap collisions, property mapping, caller residue and paired Debug|x86 builds.
### GS blood guild-war and martial blood-war timer state canonicalization I

- Scope: renamed preparation/battle timers and deadlines in `帮派战_血战`; renamed preparation, round, break and end timers/deadlines in `武林血战`, with Vietnamese comments beside every new English field.
- Compatibility: retained Chinese public callback wrappers, callback names, timer intervals/order, event messages, packet/protocol, SQL/schema and Lua exports.
- Verification: audited wrapper direction, string preservation, substring collisions, timer disposal lifecycle and paired Debug|x86 builds.
### GS Players crafting cost state canonicalization I

- Scope: renamed internal crafting fee and Wuhuang currency state to `_craftFee` and `_craftCurrency`, migrating all crafting and upgrade callers.
- Compatibility: preserved crafting packet methods, item IDs, currency semantics, SQL/schema and Lua exports.
- Verification: audited exact-symbol residue, caller mapping, substring collisions, money/currency deduction paths and paired Debug|x86 builds.
### GS/LoginServer login-IP API alignment corrective fix

- Scope: moved the GS login-IP stored-procedure call to English `UpdateLoginIp` and retained the Chinese `wrapper tương thích`.
- Compatibility: preserved stored procedure name, SQL behavior and login-IP arguments.
- Verification: audited caller direction and paired GS/LS Debug|x86 builds.
### GS DB audit-log API caller canonicalization I

- Scope: migrated GS callers to English canonical DB APIs across guild emblem, drop, first-drop, box-opening, guild-war bet and role/mail paths; batch audit covered 20 related DB APIs.
- Compatibility: retained Chinese DB methods as `wrapper tương thích`; preserved SQL/table/column names, stored procedures, parameters and Lua surfaces.
- Verification: audited caller residue, wrapper direction, overloads, substring collisions and paired Debug|x86 builds.
### GS Extreme Arena ranking model canonicalization I

- Scope: added English canonical ranking properties and migrated arena ranking initializers and packet readers across 10 fields.
- Compatibility: retained Chinese ranking properties as `wrapper tương thích`; preserved property types, packet order, widths, opcodes and Lua surfaces.
- Verification: audited interface implementation, initializer mapping, substring collision (`GuildNameID`), property residue and paired Debug|x86 builds.
### GS robot-market model canonicalization I

- Scope: added English canonical price and quantity properties and migrated robot-sale item creation/loading callers.
- Compatibility: retained Chinese properties as `wrapper tương thích`; preserved DB column names, item attributes, price semantics and Lua surfaces.
- Verification: audited initializer mapping, property residue, collision risk and paired Debug|x86 builds.
### GS event-ranking state canonicalization I

- Scope: moved 10 `EventTopClass` ranking fields to English backing state and preserved English accessors for event consumers.
- Compatibility: retained Chinese field names as `wrapper tương thích`; preserved event values, object shape and protocol consumers.
- Verification: audited accessor direction, recursion, collision risk and paired Debug|x86 builds.
### GS siege and faction-war state canonicalization I

- Scope: added English canonical state for siege power/phase/occupier/statue and faction-war end/result state; migrated 25 internal/external state reads and writes where applicable.
- Compatibility: retained Chinese accessors as `wrapper tương thích`; preserved event timing, NPC identity, command strings, packet layout, SQL/schema and Lua surfaces.
- Verification: audited accessor direction, recursion, substring collisions, timer callbacks and paired Debug|x86 builds.
### GS robot connection factory canonicalization I

- Scope: moved robot NetState creation to English `CreateRobotConnection` and migrated the robot-management caller.
- Compatibility: retained the Chinese method as `wrapper tương thích`; preserved loopback endpoint, generated port range, version state and connection startup order.
- Verification: audited wrapper direction, caller residue, callback behavior and paired Debug|x86 builds.
### GS PlayersBes runtime-state caller canonicalization I

- Scope: migrated callers for 20 trade/store/combat/session state properties to the existing English canonical accessors.
- Compatibility: preserved Chinese backing fields and accessors; preserved group, inventory, timer, item, packet and Lua behavior.
- Verification: audited caller residue, substring collisions (`组队id`, `玫瑰称号积分`, `是否开启打坐打怪`), overloads and paired Debug|x86 builds.
### GS PlayersBes movement/effect state caller canonicalization I

- Scope: migrated callers for 19 movement, combat-effect, soul-enhancement and defense state properties to existing English canonical accessors.
- Compatibility: preserved Chinese backing fields/accessors and gameplay values; preserved packet, SQL/schema and Lua surfaces.
- Verification: audited caller residue, substring collisions, overloads and paired Debug|x86 builds.
### GS PlayersBes inventory/QiGong/PVP method caller canonicalization I

- Scope: migrated callers for 15 related inventory, QiGong, equipment and PVP methods to English canonical methods.
- Compatibility: preserved Chinese forwarding methods; preserved inventory slot semantics, effect calculations, PVP values and packet/SQL/Lua surfaces.
- Verification: audited overloads, substring collisions, caller residue and paired Debug|x86 builds.

### GS PlayersBes effect/inventory caller canonicalization II

- Scope: migrated 20 internal callers for effect checks, inventory positions, special equipment checks, honor lookup and character-data refresh to English canonical methods.
- Compatibility: retained all Chinese compatibility wrappers; preserved packet payload/opcodes, SQL/schema, DB column names and Lua exports.
- Verification: audit wrapper direction, overloads, substring collisions and paired GS/LoginServer Debug|x86 builds.

### GS startup/ranking loader caller canonicalization I

- Scope: added English canonical methods for profession coefficients, enhancement probabilities, recharge/honor rankings and guild battle data; migrated 20 startup/admin callers in `Form1`.
- Compatibility: retained Chinese loader implementations and wrappers; preserved initialization order, ranking semantics, SQL/schema, protocol command strings and Lua exports.
- Verification: audited Chinese caller residue, wrapper direction, recursion, overloads and substring collisions; paired Debug|x86 builds passed.

### GS event/PVP caller canonicalization I

- Scope: migrated 23 event/PVP callers for training-area checks, movement, PK mode, bet calculation, faction-war rewards/removal, event respawn and monster cleanup to English methods.
- Compatibility: retained Chinese implementations and compatibility wrappers; preserved event parameters, command strings, packet payloads, SQL/schema and Lua exports.
- Verification: audited comments, wrapper direction, recursion, overloads, substring collisions and Chinese caller residue; paired Debug|x86 builds passed.

### GS immortal-war/guild-war/boss caller canonicalization I

- Scope: migrated 30 related event callers across immortal war, guild war and outdoor boss flows to English methods for countdown, movement, PK mode, rewards, QiGong refresh, guild data and monster cleanup.
- Compatibility: preserved Chinese event commands, implementations and wrappers; preserved event codes, map coordinates, packet payloads, SQL/schema and Lua exports.
- Verification: audited comments, wrapper direction, recursion, overloads, caller residue and collision; corrected one class-placement issue caught by GS build; paired builds passed.

### GS connection/event/status caller canonicalization I

- Scope: migrated 25+ callers in `Connect`, immortal-war, guild-war, PVP, party, hunt and status-effect flows to English methods; preserved status overload selection and event values.
- Compatibility: retained Chinese protocol command strings and compatibility wrappers; preserved packet payload/opcodes, SQL/schema, DB columns and Lua exports.
- Verification: audited comments, recursion, overloads, collisions and caller residue; GS/LoginServer Debug|x86 builds passed.

### GS combat respawn caller canonicalization I

- Scope: migrated more than 20 remaining combat/event callers from Chinese PK-mode and death-movement methods to English canonical methods across faction war, arena, battle royale, martial-blood and player respawn flows.
- Compatibility: retained Chinese implementations/wrappers and all PK values, map coordinates, status IDs, packet payloads, SQL/schema and Lua exports.
- Verification: audited method definition residue, wrapper direction, overloads, collisions and paired Debug|x86 builds.

### GS runtime reward/loader/skill caller canonicalization I

- Scope: migrated remaining runtime callers for PK/event reward, startup loaders and promotion skill-book delivery to English canonical methods across event, UI and script flows.
- Compatibility: preserved Chinese implementations/wrappers, reward IDs, skill-book arguments, protocol commands, packet payloads, SQL/schema and Lua exports.
- Verification: audited caller residue, wrapper direction, overloads, collisions and paired Debug|x86 builds.

### GS PlayersBes residual caller cleanup I

- Scope: migrated the remaining 9 verified callers for PVP power icons, star-set calculation and QiGong refresh in `Players`, `PlayersBes` and the item tool.
- Compatibility: preserved Chinese implementations/wrappers, numeric values, item behavior, packet payloads, SQL/schema and Lua exports.
- Verification: treated as a follow-up to the prior 20+ caller batch; audited residue, wrapper direction, overloads and paired Debug|x86 builds.

### GS competition/web-shop interface canonicalization I

- Scope: changed `ICompetitionPlayer` and `INewWebShopUser` contracts to English for system messages, movement, quest items and cash-shop currency; migrated Extreme Arena and web-shop callers.
- Compatibility: retained Chinese class methods as compatibility entry points where required; preserved competition text, item IDs, coordinates, packet payloads/opcodes, SQL/schema and Lua exports.
- Verification: audited interface implementation, overloads, wrapper direction, recursion, caller residue and paired Debug|x86 builds.

### GS configuration packet state canonicalization I

- Scope: migrated 40+ configuration property/local accesses in both LoginServer hand-off packet application paths from Chinese names to existing English `ConfigClass` properties.
- Compatibility: preserved every `ReadInt8` order, value comparison and state transition; did not alter packet payload/opcodes, SQL/schema, DB names or Lua exports.
- Verification: audited Chinese residue, local-variable collisions, read/write ordering and paired Debug|x86 builds.

### LoginServer hand-off session worker state canonicalization I

- Scope: added 28 documented English properties covering original-server routing, hand-off flags, account/profession/session state and combat worker state in `playerS`.
- Compatibility: preserved Chinese properties and backing fields; no packet payload/opcodes, SQL/schema, protocol command strings or Lua exports changed.
- Verification: audited duplicate names, backing-field mapping, wrapper direction and paired Debug|x86 builds.

### GS movement workflow caller canonicalization I

- Scope: migrated 20 direct movement callers across wedding, faction war, guild war, battle and instance workflows to `MoveCharacter`.
- Compatibility: retained `移动` as the implementation behind the English bridge; preserved coordinates, map IDs, packet behavior, SQL/schema, protocol commands and Lua exports.
- Verification: audited 33 remaining Chinese movement references, bridge direction, collisions and paired Debug|x86 builds.

### GS movement workflow caller canonicalization II

- Scope: migrated 20 additional movement callers in character wedding, map transfer, dungeon, battle and offline-training workflows to `MoveCharacter`.
- Compatibility: preserved the `移动` implementation bridge, all original coordinates/map IDs and packet behavior; no SQL/schema, protocol command or Lua export changes.
- Verification: audited the remaining 13 Chinese movement callers, checked variable names and bridge direction, and passed paired Debug|x86 builds.

### GS movement and level-up caller canonicalization III

- Scope: migrated the final 13 movement callers and 7 level-up notification callers to `MoveCharacter` and `UpgradeLevelPrompt`.
- Compatibility: preserved `移动` and `升级后的提示` implementations, coordinates, map IDs and level-up packet layout; no SQL/schema, protocol command or Lua export changes.
- Verification: audited English caller counts, bridge direction, recursion, overload/collision risks and paired Debug|x86 builds.

### GS movement and level-up caller canonicalization IV

- Scope: migrated 13 remaining movement callers and 7 level-up notification callers to `MoveCharacter` and `UpgradeLevelPrompt`.
- Compatibility: retained the Chinese implementations and preserved coordinates, map IDs, level-up packet layout, SQL/schema, protocol commands and Lua exports.
- Verification: audited caller counts, English bridge comment, recursion, overload/collision risks and paired Debug|x86 builds.

### GS large-text notification caller canonicalization I

- Scope: added the Vietnamese-documented `DisplayLargeText` English bridge and migrated 20 direct callers in `NpcClass` and `Players`.
- Compatibility: preserved `显示大字` implementation, opcode `35072`, `Write4` order and payload; no SQL/schema, protocol command or Lua export changes.
- Verification: confirmed 20 English callers, 73 remaining Chinese callers, one-way bridge direction and paired Debug|x86 builds.

### GS large-text notification caller canonicalization II

- Scope: migrated 20 additional `显示大字` callers in the player gameplay workflow to `DisplayLargeText`.
- Compatibility: preserved opcode `35072`, `Write4` order, message IDs and payload; no SQL/schema, protocol command or Lua export changes.
- Verification: confirmed 40 English callers, 53 remaining Chinese callers, documented bridge direction and paired Debug|x86 builds.

### GS large-text notification caller canonicalization III

- Scope: migrated 22 additional `显示大字` callers in the player combat/event workflow to `DisplayLargeText`.
- Compatibility: preserved opcode `35072`, message IDs, `Write4` order and payload; no SQL/schema, protocol command or Lua export changes.
- Verification: confirmed 62 English callers, 31 remaining Chinese callers, one-way bridge direction and paired Debug|x86 builds.

### GS large-text notification caller canonicalization IV

- Scope: migrated 21 additional player combat/event callers from `显示大字` to `DisplayLargeText`.
- Compatibility: preserved opcode `35072`, message IDs, `Write4` order and payload; no SQL/schema, protocol command or Lua export changes.
- Verification: confirmed 83 English callers, 10 remaining Chinese callers, bridge direction and paired Debug|x86 builds.

### GS large-text notification caller canonicalization V

- Scope: migrated the final 10 large-text notification callers to `DisplayLargeText`; the complete workflow now has 93 English callers.
- Compatibility: retained `显示大字` as the compatibility implementation and preserved opcode `35072`, message IDs, payload order, SQL/schema, protocol commands and Lua exports.
- Verification: confirmed zero Chinese direct callers, one-way bridge direction and paired Debug|x86 builds.

### GS health, mana and gold-talisman caller canonicalization I

- Scope: added documented English bridges `RestoreCharacterHealth`, `RestoreCharacterMana` and `HasGoldTalisman`, then migrated 23 gameplay callers.
- Compatibility: preserved Chinese implementations and all event restrictions, healing values, item IDs and state rules; no SQL/schema, protocol command, packet or Lua export changes.
- Verification: audited 16 HP, 4 MP and 3 gold-talisman callers, bridge direction and paired Debug|x86 builds.

### GS item-with-attributes overload caller canonicalization I

- Scope: migrated 21 direct callers from both `增加物品带属性` overloads to the existing English `AddItemWithAttributes` overloads.
- Compatibility: preserved both 13-parameter and 14-parameter signatures, attribute order, item payload construction, Chinese wrappers, SQL/schema and Lua exports.
- Verification: confirmed zero Chinese direct callers, overload resolution and paired Debug|x86 builds.

### GS offline status and auto-play caller canonicalization I

- Scope: added documented English bridges `IsInOfflineDoubleExperienceArea`, `ApplyCharacterPotionEffect` and `SendAutoPlayMovementPacket`, then migrated 21 callers.
- Compatibility: preserved offline double-experience rules, potion item IDs, movement coordinates/distance and legacy implementations; no SQL/schema, protocol command, packet or Lua export changes.
- Verification: audited 21 English callers, 3 remaining area-check callers reserved for the adjacent arena workflow, bridge direction and paired Debug|x86 builds.

### GS movement-state and arena-area caller canonicalization I

- Scope: added documented `UpdateCharacterMovementState` and `UpdatePetMovementState` bridges and migrated 23 callers, including the remaining arena area checks.
- Compatibility: preserved movement-state payload bytes, state IDs, area rules, Chinese implementations and all packet/protocol/data surfaces.
- Verification: confirmed zero direct callers for `行走状态` and `行走状态人物灵兽`, checked bridge direction and passed paired Debug|x86 builds.

### GS auto-play combat and ground-item caller canonicalization I

- Scope: added documented English bridges for auto-pickup, auto-medicine, auto-attack and ground-item spawn, then migrated 24 callers.
- Compatibility: preserved all auto-play item IDs, target/coordinate values, ground-item packet behavior and Chinese compatibility wrappers; no SQL/schema, protocol command or Lua export changes.
- Verification: audited 24 English callers, remaining helper residue by exact name, bridge direction and paired Debug|x86 builds.

### GS advanced auto-play workflow caller canonicalization I

- Scope: added nine documented English bridges for map reading, advanced skill learning and auto-play chat, then migrated 20 callers.
- Compatibility: preserved all auto-play conditions, skill IDs, chat configuration values and legacy implementations; no SQL/schema, protocol command, packet or Lua export changes.
- Verification: confirmed 20 English callers and zero old direct callers for the four migrated helper names; audited bridge direction and paired Debug|x86 builds.

### GS party workflow caller canonicalization I

- Scope: added documented English bridges `AddPartyMemberPrompt`, `RemovePartyMember` and `TransferPartyLeader`, and migrated 20 party/UI callers including member display.
- Compatibility: preserved party membership, leave IDs, leader transitions and all existing Chinese implementations; no SQL/schema, protocol command, packet or Lua export changes.
- Verification: confirmed 20 English callers, zero direct callers for the migrated Chinese party methods, one residual unrelated auto-sell caller, and paired Debug|x86 builds.
### LoginServer ticket red-text state canonicalization I

- Scope: introduced English canonical storage/property `TicketRedTextEnabled` and migrated all four LoginServer runtime callers.
- Compatibility: retained the Chinese flag as explicit `wrapper tương thích`; preserved UI behavior, command strings, packet/protocol, SQL/schema and Lua exports.
- Verification: audited caller residue, property mapping, wrapper direction and paired Debug|x86 builds.

### GS party and auto-play support caller canonicalization II

- Scope: migrated 22 direct callers for nearby-player refresh, assist-state cleanup, mentor-request acceptance and auto-play selling to documented English APIs.
- Compatibility: preserved Chinese implementations and wrappers, request IDs, player names, auto-play behavior and all SQL/schema, protocol command, packet and Lua surfaces.
- Verification: audited exact caller residue, wrapper direction, recursion, overload/collision risk and paired GS/LS Debug|x86 builds.

### GS nearby-player refresh caller canonicalization I

- Scope: migrated 20 internal `Players.cs` callers to the documented `RefreshNearbyPlayers` English API.
- Compatibility: preserved the Chinese implementation and wrapper tương thích, nearby-player/NPC/item refresh ordering, and all SQL/schema, protocol command, packet and Lua surfaces.
- Verification: confirmed 22 English bridge calls in total, with only the implementation and wrapper retaining the Chinese symbol; paired GS/LS Debug|x86 builds passed.

### GS NPC and ground-item refresh caller canonicalization I

- Scope: added Vietnamese-documented `RefreshNearbyNpcs` and `RefreshNearbyGroundItems` bridges and migrated 20 internal callers.
- Compatibility: preserved refresh ordering, Chinese implementations, legacy wrapper direction and all SQL/schema, protocol command, packet and Lua surfaces.
- Verification: audited exact caller counts (12 NPC, 8 ground-item), implementation recursion, overload/collision risks and paired Debug|x86 builds.

### GS map-leave and mentor-support caller canonicalization I

- Scope: added the Vietnamese-documented `LeaveCurrentMap` bridge and migrated 23 callers across map leave, mentor-request acceptance and assist-state cleanup workflows.
- Compatibility: preserved Chinese implementations and `wrapper tương thích`, map IDs, mentor request IDs/names, state cleanup order and all SQL/schema, protocol command, packet and Lua surfaces.
- Verification: audited caller counts, overload/signature matching, wrapper direction, recursion, substring collisions and paired Debug|x86 builds.

### GS player-attack packet caller canonicalization I

- Scope: added the Vietnamese-documented `SendPlayerAttackData` bridge and migrated 20 callers of the single player-attack packet signature.
- Compatibility: preserved all eight packet arguments, attack values, target IDs, payload ordering, opcode behavior, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command or Lua changes.
- Verification: audited signature/overload matching, wrapper direction, recursion, substring collisions and paired Debug|x86 builds.

### GS skill-mana consumption caller canonicalization I

- Scope: added the Vietnamese-documented `ConsumeManaForSkill(double)` bridge and migrated 20 callers of the single `魔法使用(double)` signature.
- Compatibility: preserved MP values, skill execution order, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command, packet payload/opcode or Lua changes.
- Verification: audited the single overload, exact caller count, wrapper direction, recursion, substring collisions and paired Debug|x86 builds.

### GS player-attack packet caller canonicalization II

- Scope: migrated 20 additional callers to the existing `SendPlayerAttackData` English bridge.
- Compatibility: preserved the single eight-argument signature, combat values, payload ordering, opcode behavior, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command or Lua changes.
- Verification: audited caller count, overload resolution, recursion, substring collisions and paired Debug|x86 builds.

### GS player-attack packet caller canonicalization III

- Scope: migrated the final 20 remaining direct callers of the existing `SendPlayerAttackData` bridge for the single eight-argument signature.
- Compatibility: preserved target IDs, skill IDs, damage/type/health values, payload ordering, opcode behavior, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command or Lua changes.
- Verification: confirmed zero Chinese direct callers outside the implementation and wrapper, audited overload/recursion/collision risks and passed paired Debug|x86 builds.

### GS equipment-set item selection caller canonicalization I

- Scope: added the Vietnamese-documented `GetSetItemIdForProfile` bridge and migrated 20 callers of the single five-argument set-item selection signature.
- Compatibility: preserved job, level, branch, sex and faction values and selection behavior; kept the Chinese implementation/wrapper and changed no SQL/schema, protocol, packet or Lua surface.
- Verification: audited signature matching, overload/collision risk, recursion, exact caller count and paired Debug|x86 builds.

### GS combat-state safety caller canonicalization I

- Scope: added Vietnamese-documented `IsPoisonBlockedInSafeZone` and `UpdateStealthState` bridges and migrated 40 callers (21 safe-zone poison checks, 19 stealth updates).
- Compatibility: preserved safe-zone rules, state values, Chinese implementations and wrapper compatibility; no SQL/schema, protocol command, packet payload/opcode or Lua changes.
- Verification: audited signatures, caller residue, recursion, overload/collision risks and paired Debug|x86 builds.

### GS party packet caller canonicalization I

- Scope: migrated 20 party packet callers from the Chinese wrapper to the existing `SendPartyData` English implementation.
- Compatibility: preserved inviter, result, prompt, distribution rule, marker values and packet ordering; no SQL/schema, protocol command, opcode/payload or Lua changes.
- Verification: audited signature matching, wrapper direction, recursion, collision risk, exact 20-line diff and paired Debug|x86 builds.

### GS movement-speed state caller canonicalization I

- Scope: added the Vietnamese-documented `UpdateMovementSpeed` bridge and migrated 20 callers of the no-argument movement-speed state update.
- Compatibility: preserved movement-speed calculation, equipment/effect state and Chinese implementation/wrapper; no SQL/schema, protocol command, packet payload/opcode or Lua changes.
- Verification: audited no-argument signature, caller count, recursion, collision risks and paired Debug|x86 builds.

### GS movement-speed and party-state caller canonicalization II

- Scope: migrated 20 additional callers: 15 movement-speed updates to `UpdateMovementSpeed` and 5 party packets to `SendPartyData`.
- Compatibility: preserved movement/effect state, party packet arguments and ordering, Chinese implementations/wrappers, and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signatures, wrapper direction, recursion, overload/collision risks and paired Debug|x86 builds.

### GS party and skill-mana caller canonicalization II

- Scope: migrated 20 residual callers: 8 party packet calls to `SendPartyData` and 12 skill-MP calls to `ConsumeManaForSkill`.
- Compatibility: preserved party arguments, MP values, processing order, Chinese implementations/wrappers, and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signatures, overload/collision risks, wrapper direction, recursion and paired Debug|x86 builds.

### GS spirit-orb packet caller canonicalization I

- Scope: added the Vietnamese-documented `SendSpiritOrbPacket` bridge and migrated 20 callers of the two-argument spirit-orb packet API.
- Compatibility: preserved orb IDs, experience values, packet construction/order, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command, opcode or Lua changes.
- Verification: audited argument mapping, caller count, recursion, overload/collision risks and paired Debug|x86 builds.

### GS mentor-prompt caller canonicalization I

- Scope: added the Vietnamese-documented `SendMentorPrompt(int,string)` bridge and migrated 20 callers.
- Compatibility: preserved mentor prompt IDs, displayed names, message flow, Chinese implementation and wrapper compatibility; no SQL/schema, protocol command, packet payload/opcode or Lua changes.
- Verification: audited signature mapping, caller count, recursion, overload/collision risks and paired Debug|x86 builds.

### GS mentor-system state caller canonicalization I

- Scope: added Vietnamese-documented `UpdateDiscipleMentorState` and `UpdateMasterMentorState` bridges and migrated 20 callers.
- Compatibility: preserved mentor member indexes, update ordering, Chinese implementations and wrapper compatibility; no SQL/schema, protocol command, packet payload/opcode or Lua changes.
- Verification: audited no-argument and integer signatures, caller count, recursion, overload/collision risks and paired Debug|x86 builds.

### GS gathered-item and mentor-prompt caller canonicalization I

- Scope: migrated 20 callers: 18 item-gathering calls to `HandleGatheredItem` and 2 residual mentor prompts to `SendMentorPrompt`.
- Compatibility: preserved item IDs, quantities, global IDs, attribute byte arrays, mentor IDs/names and all existing packet/data behavior; no SQL/schema, protocol command, opcode or Lua changes.
- Verification: audited argument mapping, caller count, wrapper direction, recursion, overload/collision risks and paired Debug|x86 builds.

### GS character movement-state caller canonicalization I

- Scope: migrated 20 callers of the existing `UpdateCharacterMovementState(byte[],int)` bridge.
- Compatibility: preserved movement state IDs, byte-array payloads, the separate pet-state overload, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited overload separation, exact 20-line diff, caller residue, recursion/collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization V

- Scope: migrated 20 additional `移动` callers to the existing `MoveCharacter` English API.
- Compatibility: preserved all coordinates, map IDs, movement ordering, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited signature mapping, exact 20-line diff, overload/collision risks, recursion and paired Debug|x86 builds.

### GS movement caller canonicalization VI

- Scope: migrated 20 additional `移动` callers to the existing `MoveCharacter` English API.
- Compatibility: preserved all coordinates, map IDs, movement ordering, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization VII

- Scope: migrated 20 additional movement callers to the existing `MoveCharacter` English API.
- Compatibility: preserved all coordinate expressions, map IDs, movement ordering, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization VIII

- Scope: migrated 20 additional `移动` callers to `MoveCharacter` across bot, map, wedding, packet and training paths.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization IX

- Scope: migrated 20 additional `移动` callers to the existing `MoveCharacter` English API across teleport, map-return and movement paths.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization X

- Scope: migrated 20 additional `移动` callers to the existing `MoveCharacter` English API across dungeon return and map-transition paths.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization XI

- Scope: migrated 20 additional chained map-transition callers to the existing `MoveCharacter` English API.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization XII

- Scope: migrated 20 additional dungeon waypoint callers to the existing `MoveCharacter` English API.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization XIII

- Scope: migrated 20 additional map, residence and player-transfer callers to the existing `MoveCharacter` English API.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization XIV

- Scope: migrated 20 additional death-recovery and faction-transfer callers to the existing `MoveCharacter` English API.
- Compatibility: preserved every coordinate expression, map ID, movement order, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, signature mapping, recursion, collision risks and paired Debug|x86 builds.

### GS movement caller canonicalization XV

- Scope: migrated 22 movement callers across death recovery, faction war, command movement and map configuration to documented English APIs.
- Compatibility: preserved coordinate expressions, map IDs, command packet payloads, movement ordering, Chinese compatibility and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited caller count, bridge direction, comments, recursion, overload/collision risks and paired Debug|x86 builds.

### LoginServer English API documentation canonicalization I

- Scope: documented 20 English implementation methods across attack processing, authentication, server selection, session hand-off and announcements.
- Compatibility: retained all Chinese entrypoints as `wrapper tương thích`; changed no logic, SQL/schema, inter-server command, packet payload/opcode or Lua export.
- Verification: audited English-to-Chinese wrapper direction, method comments, overload/collision risks and paired Debug|x86 builds.

### GS movement-state and skill-resource caller canonicalization I

- Scope: migrated 20 callers: 18 `行走状态` callers to `UpdateCharacterMovementState` and 2 `魔法使用` callers to `ConsumeManaForSkill`.
- Compatibility: preserved state IDs, packet byte arrays, MP expressions, Chinese implementations/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-line diff, overload separation, wrapper direction, recursion/collision risks and paired Debug|x86 builds.

### GS equipment-set selection caller canonicalization II

- Scope: migrated 20 additional `取套装物品ID2` callers to the documented `GetSetItemIdForProfile` English API.
- Compatibility: preserved all five selection arguments, overload boundaries, Chinese implementation/wrapper and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-call diff, argument order, recursion, overload/collision risks and paired Debug|x86 builds.

### GS equipment-reward and skill-resource caller canonicalization I

- Scope: migrated 20 callers: 10 remaining set-item selections to `GetSetItemIdForProfile`, 4 spirit-orb packets to `SendSpiritOrbPacket`, and 6 skill-MP calls to `ConsumeManaForSkill`.
- Compatibility: preserved all argument values/order, item and orb semantics, MP expressions, Chinese implementation/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-call diff, overload boundaries, recursion, collision risks and paired Debug|x86 builds.

### GS skill-resource and training-state caller canonicalization I

- Scope: migrated 20 callers: 14 `魔法使用`, 2 `活动奖励系统`, 3 offline double-experience checks and 1 PvP training-area check to English APIs.
- Compatibility: preserved MP values, reward categories, area predicates, Chinese implementations/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 20-call diff, overload/predicate mapping, recursion, collision risks and paired Debug|x86 builds.

### GS auto-play item and map caller canonicalization I

- Scope: migrated 30 callers: 19 `吃药效果` callers to `ApplyCharacterPotionEffect` and 11 `内挂地图读取` callers to `ReadAutoPlayMap`.
- Compatibility: preserved item IDs, map/job-level values, auto-play ordering, Chinese implementations/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 30-call diff, argument mapping, recursion, overload/collision risks and paired Debug|x86 builds.

### GS support-state caller canonicalization I

- Scope: migrated 21 callers across nearby-player/NPC/ground-item refresh, mentor state, guild battle loading, auto-attack NPC, PvP-area checks and faction-war hand-off to English APIs.
- Compatibility: preserved state ordering, IDs, predicates, movement coordinates, Chinese implementations/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited 21-call mapping, overload/predicate boundaries, wrapper direction, recursion/collision risks and paired Debug|x86 builds.

### GS auto-play, reward and support caller canonicalization II

- Scope: migrated 21 callers across movement-speed updates, spirit-orb rewards, event rewards, offline movement, PvP mode and nearby entity refresh to English APIs.
- Compatibility: preserved coordinates, reward IDs, state values, packet ordering, Chinese implementations/wrappers and all SQL/schema, protocol, packet and Lua surfaces.
- Verification: audited exact 21-line diff, overload and argument mapping, recursion/collision risks and paired Debug|x86 builds.

### GS pet-state, attack-speed and siege-time caller canonicalization I

- Scope: added documented English bridges and migrated 20 callers: 12 pet-status, 3 attack-speed and 5 siege-time callers.
- Compatibility: preserved pet state IDs/durations, attack-speed semantics, siege-time values, packet layouts, Chinese compatibility and all SQL/schema, protocol and Lua surfaces.
- Verification: audited bridge comments, wrapper direction, overload/collision risks, recursion, exact caller mapping and paired Debug|x86 builds.
### GS auto-play and combat bridge expansion I

- Scope: added 8 documented English bridges for auto-play medicine/equipment, player and monster combat, movement-range lookup, and related client combat entry points.
- Compatibility: preserved Chinese implementations, overload signatures, packet handling, combat values, SQL/schema, inter-server protocol strings, and Lua exports.
- Verification: bridge direction and recursion audit passed; GS and LoginServer Debug|x86 builds passed. Legacy caller migration remains the next controlled sub-batch because the auto-play group contains dense overloads and more than 200 call sites.
### GS auto-play medicine caller canonicalization I

- Scope: migrated 20 direct auto-play medicine callers to `UseAutoPlayMedicine`/`RunAutoPlayMedicine` while preserving the legacy implementation and overload behavior.
- Compatibility: retained item IDs, status checks, inventory semantics, packet payloads/opcodes, SQL/schema, inter-server commands and Lua exports.
- Verification: audited exact call-site diff, wrapper direction, recursion and overload boundaries; GS and LoginServer Debug|x86 builds passed. Remaining auto-play callers are queued for subsequent controlled batches.
### GS item-attribute caller canonicalization I

- Scope: migrated 20 direct callers using the 13-parameter item-attribute signature to `AddItemWithAttributes`.
- Compatibility: preserved item IDs, quantities, five attribute values, soul/evolution/binding/day values, packet behavior, SQL/schema, inter-server commands and Lua exports; the 14-parameter overload remains separate.
- Verification: audited exact 13-parameter mapping, overload boundaries, wrapper direction and collision risk; paired GS/LS Debug|x86 builds passed.
### GS auto-equip and emote caller canonicalization I

- Scope: added the documented four-parameter `EquipAutoPlayEquipment` bridge and migrated 16 auto-equip callers plus 10 emote packet callers to English APIs.
- Compatibility: preserved equipment slots, item IDs, emote IDs, packet bytes/opcodes, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited overload resolution, wrapper direction, declaration residue and substring collisions; paired GS/LS Debug|x86 builds passed.
### GS range and mana prompt caller canonicalization I

- Scope: added the documented `ShowInsufficientManaPrompt` bridge and migrated 10 mana-prompt callers plus 11 range-check callers to English APIs.
- Compatibility: preserved range thresholds, mana values, packet behavior, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited exact caller signatures, wrapper direction, overload/collision residue and packet surface; paired GS/LS Debug|x86 builds passed.
### GS item equipment and Four Gods prompt canonicalization I

- Scope: added three documented English bridges and migrated 20 callers for job compatibility, equipment position validation and Four Gods change prompts.
- Compatibility: preserved item IDs, equipment positions, prompt IDs, packet payload/opcodes, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited signatures, overload/collision risk, wrapper direction, residue and recursion; paired GS/LS Debug|x86 builds passed.
### GS combat support packet canonicalization I

- Scope: added three documented English bridges and migrated 27 callers for doctor group support, poison packets and completed attack calculations.
- Compatibility: preserved healing/damage/HP/item-position values, packet payloads/opcodes, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited parameter order, wrapper direction, recursion and collision residue; paired GS/LS Debug|x86 builds passed.
### GS equipment-set and newbie-safe-zone canonicalization I

- Scope: added three documented English bridges and migrated 21 equipment-set callers plus 7 safe-zone callers.
- Compatibility: preserved set type, job/sex/advancement, global/item IDs, item names, packet IDs/positions, safe-zone behavior, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited overload mapping, parameter order, wrapper direction, remaining declaration residue and packet surface; paired GS/LS Debug|x86 builds passed.
### GS equipment-effects and siege-buff caller canonicalization I

- Scope: added the documented `UpdateEquipmentEffectsForPlayer` bridge and migrated 8 equipment-effect callers plus 13 siege-buff callers through existing English overload bridges.
- Compatibility: preserved buff IDs, expiration values, packet hex/offsets/opcodes, equipment payloads, Chinese wrappers, SQL/schema, inter-server commands and Lua exports.
- Verification: audited overload selection, wrapper direction, legacy declaration residue, recursion and protocol surface; paired GS/LS Debug|x86 builds passed.
### GS wedding session-state caller canonicalization I

- Scope: added the documented `ClearWalkingState` bridge and migrated 16 wedding timer state-reset callers plus 9 online-state checks to English APIs.
- Compatibility: preserved wedding timer signatures, online checks, movement-state behavior, Chinese wrappers, SQL/schema, inter-server commands, packet payloads/opcodes and Lua exports.
- Verification: audited private/public boundaries, wrapper direction, recursion, caller residue and collision risk; paired GS/LS Debug|x86 builds passed.
### LoginServer attack-thread compatibility comment audit I

- Scope: normalized required `wrapper tương thích` comments for 18 legacy Chinese attack-thread properties covering physical/magic player and monster workers and variants.
- Compatibility: changed comments only; preserved English aliases, backing fields, thread/delegate types, socket/session behavior, inter-server commands, packet payloads, SQL/schema and Lua exports.
- Verification: audited English-to-backing-field pairing and wrapper direction; paired GS/LS Debug|x86 builds passed.
### LoginServer hand-off state wrapper comment audit I

- Scope: documented three legacy Chinese session-state properties: bound account, offline training state and server-switching flag.
- Compatibility: comments only; preserved English aliases, backing fields, types, hand-off logic, socket/session behavior, inter-server commands, packet payloads, SQL/schema and Lua exports.
- Verification: checked GS/LS state-name mapping and paired Debug|x86 builds passed.
### GS/LS auth-session dispatch mapping audit I

- Mapping: GS `ManagePacket` routes login/character/session cases through English handlers for opcodes `1`, `3`, `5`, `16`, `20`, `30`, `56`, `211/218`, `5638/8212` and `836`; LoginServer `playerS` exposes English session/thread aliases over the same backing state.
- Compatibility: retained Chinese reflection/legacy wrappers and all command strings, packet opcodes, lengths, payload offsets, SQL/schema and Lua exports.
- Verification: cross-checked handler signatures and wrapper direction; no safe unambiguous Chinese direct caller remained in this dispatch slice.
### GS NPC range and world calendar caller canonicalization I

- Scope: migrated 12 NPC range callers to `IsPlayerWithinRange` and 8 world calendar callers to `GetDayOfWeekValue`.
- Compatibility: preserved distance thresholds, calendar values, Chinese wrappers, packet behavior, SQL/schema, inter-server commands and Lua exports.
- Verification: audited caller/declaration residue, wrapper direction, recursion and collision risk; paired GS/LS Debug|x86 builds passed.
### GS packet item/shop handler canonicalization I

- Scope: canonicalized Jianghu assistant, drop-item, pickup-item, and both shop packet/operation overloads to English implementations; migrated direct packet and hand-off callers without changing packet bytes or opcodes.
- Compatibility: retained Chinese wrappers as one-way `wrapper tương thích`; preserved overload routing, protocol strings, SQL/schema, and Lua/export surfaces.
- Verification: audit wrapper direction, recursion, overloads, collision and caller residue; paired GS/LS Debug|x86 builds required before commit.
### GS automatic medicine caller canonicalization I

- Scope: renamed the GS automatic medicine implementation to `UseAutomaticMedicine` and migrated 37 fixed-item callers, including the auto-play bridge.
- Compatibility: retained `自动吃药` as a one-way `wrapper tương thích`; preserved item IDs, inventory logic, packet/protocol strings, SQL/schema and Lua surfaces.
- Verification: audit caller residue, wrapper direction/recursion, overload and collision risks; paired GS/LS Debug|x86 builds passed.
### GS combat attack overload canonicalization I

- Scope: canonicalized player packet and skill attack overloads to `HandlePlayerAttackPacket` and `HandlePlayerSkillAttackCore`; migrated internal player/monster combat callers without changing arguments or packet bytes.
- Compatibility: retained both Chinese `攻击` overloads as one-way `wrapper tương thích`; preserved attack routing, opcodes, payload offsets, SQL/schema, protocol strings and Lua exports.
- Verification: audited overload resolution, wrapper direction/recursion, substring collisions and caller residue; paired GS/LS Debug|x86 builds passed.
### GS monster attack implementation canonicalization I

- Scope: renamed the monster physical and skill attack implementations to `ProcessMonsterPhysicalAttack` and `ProcessMonsterSkillAttack`, with English bridges used by all current callers.
- Compatibility: retained Chinese attack methods as one-way `wrapper tương thích`; preserved targets, skill IDs, combat calculations, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited overloads, wrapper recursion, collision and caller residue; paired GS/LS Debug|x86 builds passed.
### GS warehouse state property caller canonicalization I

- Scope: migrated 22 GS warehouse-state reads/writes from `打开仓库中` to the existing `IsWarehouseOpen` property.
- Compatibility: preserved the Chinese backing field and unrelated personal-shop state, with no change to warehouse transitions, packet/protocol, SQL/schema or Lua surfaces.
- Verification: audited property collision and receiver qualification, caller residue and state read/write symmetry; paired GS/LS Debug|x86 builds passed.
### GS large text notification caller canonicalization I

- Scope: migrated 20 GS callers from `显示大字` to the existing `DisplayLargeText` method while preserving every receiver and message ID.
- Compatibility: retained the Chinese API as a `wrapper tương thích`; preserved client notification payloads, protocol/opcodes, SQL/schema and Lua exports.
- Verification: audited caller residue, wrapper direction, collision and receiver/message-ID integrity; paired GS/LS Debug|x86 builds passed.
### GS party member property caller canonicalization I

- Scope: added the English `PartyMembers` property for the GS party member collection and migrated 20 callers from `组队列表`.
- Compatibility: retained the Chinese field as a `wrapper tương thích`; preserved collection type, party membership behavior, packet payloads, protocol/opcodes, SQL/schema and Lua surfaces.
- Verification: audited receiver qualification, collection read/write semantics, collision and caller residue; paired GS/LS Debug|x86 builds passed.
### GS automatic medicine state property canonicalization I

- Scope: added `AutoMedicineEnabled` and migrated 10 GS state reads/writes from `自动吃药开关`.
- Compatibility: retained the Chinese field as a `wrapper tương thích`; preserved toggle values, chat commands, item behavior, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited read/write symmetry, property collision and caller residue; paired GS/LS Debug|x86 builds passed.
### GS personal shop state property canonicalization I

- Scope: added `IsPersonalShopEnabled` and migrated 20 GS personal-shop state callers from `个人商店是否开启`.
- Compatibility: retained the Chinese property as a `wrapper tương thích`; preserved open/close state, shop behavior, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited nested shop receivers, read/write symmetry, property collision and caller residue; paired GS/LS Debug|x86 builds passed.
### GS personal shop usage and inventory aliases I

- Scope: added `IsPersonalShopInUse`, `ShopNameBytes`, and `ShopItems`; migrated the confirmed personal-shop usage callers without changing collection/state semantics.
- Compatibility: retained Chinese properties as `wrapper tương thích`; preserved shop item IDs, packet serialization, protocol strings, SQL/schema and Lua surfaces.
- Verification: audited receiver ambiguity, wrapper direction and build; paired GS/LS Debug|x86 builds passed.
### GS personal shop inventory caller canonicalization I

- Scope: migrated 20 personal-shop inventory callers from `商店物品列表` to `ShopItems`.
- Compatibility: retained the Chinese property as a `wrapper tương thích`; preserved collection type, item keys/values, serialization order, packet payloads, protocol, SQL/schema and Lua surfaces.
- Verification: audited receiver qualification, collection operations, collision and wrapper direction; paired GS/LS Debug|x86 builds passed.
### GS personal shop name and inventory state canonicalization II

- Scope: migrated 23 personal-shop name callers from `商店名` to `ShopNameBytes`, including length calculations, copies and packet-builder arguments.
- Compatibility: retained Chinese properties as `wrapper tương thích`; preserved byte arrays, lengths, offsets, collection keys, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited serialization expressions, receiver qualification and wrapper direction; paired GS/LS Debug|x86 builds passed.
### GS personal shop inventory caller cleanup II

- Scope: migrated 8 remaining runtime callers in `SendItem` and `Players` to `ShopItems`/`IsPersonalShopInUse`; updated one internal documentation reference.
- Compatibility: retained Chinese properties as `wrapper tương thích`; preserved inventory iteration, item keys, state transitions and packet serialization.
- Verification: runtime caller residue reduced to declarations/comments only; paired GS/LS Debug|x86 builds passed.
### GS personal shop type and entering-player aliases I

- Scope: added `ShopType` and `EnteringPlayer` aliases and migrated 11 GS shop-type callers to `ShopType`.
- Compatibility: retained Chinese fields as `wrapper tương thích`; preserved shop type values, lifecycle routing, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited type comparisons/assignments, receiver ambiguity and wrapper direction; paired GS/LS Debug|x86 builds passed.
### GS personal shop entering-player caller canonicalization I

- Scope: migrated 21 personal-shop lifecycle callers from `进入人` to `EnteringPlayer`, including null checks, state cleanup and exit notifications.
- Compatibility: retained the Chinese field as a `wrapper tương thích`; preserved the backing reference, packet bytes, shop lifecycle, protocol, SQL/schema and Lua surfaces.
- Verification: audited receiver qualification, null/reset symmetry and caller residue; paired GS/LS Debug|x86 builds passed.
### GS entered shop ID caller canonicalization I

- Scope: migrated 20 shop lifecycle callers from `进店中ID` to `EnteredShopId`, covering timeout, entry, exit, validation and reset paths.
- Compatibility: retained the Chinese field as a `wrapper tương thích`; preserved IDs, lifecycle ordering, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited ID read/write symmetry, receiver qualification and caller residue; paired GS/LS Debug|x86 builds passed.
### GS entered shop ID caller cleanup II

- Scope: migrated 13 remaining `LeaveStore` callers from `进店中ID` to `EnteredShopId`.
- Compatibility: preserved the Chinese backing field as a `wrapper tương thích`; kept shop IDs, exit flow, packet/protocol, SQL/schema and Lua surfaces unchanged.
- Verification: audited lifecycle receiver and ID argument integrity; paired GS/LS Debug|x86 builds passed.
### GS entered-shop and inside-shop state cleanup III

- Scope: migrated the remaining 8 entered-shop ID callers to `EnteredShopId` and added `IsInsidePersonalShop` for future state caller canonicalization.
- Compatibility: retained Chinese backing fields as `wrapper tương thích`; preserved shop IDs, state transitions, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited ID residue, alias comments, receiver qualification and paired GS/LS Debug|x86 builds.

## Batch AS: DisplayLargeText caller continuation
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs, receiver IDs, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited wrapper direction, message-ID preservation and substring collisions.

## Batch AT: DisplayLargeText caller continuation II
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited wrapper direction, recursion, overload resolution and substring collisions.
### GS inside personal shop state caller canonicalization I

- Scope: migrated 20 GS reads/writes from `DangVaoCuaHang` to `IsInsidePersonalShop`.
- Compatibility: retained the Chinese backing field as a `wrapper tương thích`; preserved boolean lifecycle, shop blocking rules, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited receiver qualification, state read/write symmetry and collision; paired GS/LS Debug|x86 builds passed.

## Batch AU: DisplayLargeText caller continuation III
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch AV: DisplayLargeText caller continuation IV
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch AW: DisplayLargeText caller continuation V
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch AX: DisplayLargeText caller continuation VI
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch AY: DisplayLargeText caller continuation VII
- Scope: migrated 20 additional GS callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch AZ: DisplayLargeText caller cleanup
- Scope: migrated the final 9 GS runtime callers from `显示大字` to `DisplayLargeText`.
- Compatibility: retained the Chinese method as a `wrapper tương thích`; preserved message IDs and protocol/data surfaces.
- Verification: audited wrapper direction, overloads and collisions.

## Batch BA: LoginServer wrapper comment normalization
- Scope: normalized 11 LoginServer legacy Chinese delegate/property wrappers with adjacent Vietnamese business/compatibility comments.
- Compatibility: no runtime symbol, packet, protocol, SQL/schema or Lua surface changed.
- Verification: audited wrapper direction, recursion, overloads and comment adjacency.

## Batch BB: MissionClass local identifier migration
- Scope: migrated the first 20 Chinese local identifier usages in English pet-mission handlers to `missionId`, `operationId` and `missionStageId`.
- Compatibility: preserved public wrappers, mission values, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BC: MissionClass local identifier migration II
- Scope: migrated 20 additional Chinese local identifier usages in the next pet-promotion handlers to English identifiers.
- Compatibility: preserved mission IDs, operation IDs, stage IDs, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited method scope, value flow, collision safety and remaining Chinese local residue.

## Batch BD: MissionClass local identifier migration III
- Scope: migrated 20+ additional Chinese local aliases in mission packet and character-promotion handlers to English identifiers.
- Compatibility: preserved mission packet offsets, values, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow, overload/collision safety and Chinese residue.

## Batch BE: MissionClass local identifier migration IV
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionTwoEvil` to English identifiers.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BF: MissionClass local identifier migration V
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionThreeGood` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BG: MissionClass local identifier migration VI
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionThreeEvil` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BH: MissionClass local identifier migration VII
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionFourGood` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BI: MissionClass local identifier migration VIII
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionFourEvil` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BJ: MissionClass local identifier migration IX
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionFive` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BK: MissionClass local identifier migration X
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionSix` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BL: MissionClass local identifier migration XI
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionSeven` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BM: MissionClass local identifier migration XII
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionEight` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BN: MissionClass local identifier migration XIII
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionNine` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BO: MissionClass local identifier migration XIV
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionTen` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BP: MissionClass local identifier migration XV
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionEleven` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BQ: MissionClass quest-state local identifier migration
- Scope: migrated 20 Chinese local identifier usages across `SetMissionStage` and the opening branch of `HandleConcentrationOrbSecret`.
- Compatibility: preserved quest IDs/stages, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BR: MissionClass local identifier migration XV
- Scope: migrated 20 Chinese local alias usages in `HandlePromotionTwelve` to English parameters.
- Compatibility: preserved mission values, packet offsets, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow and collision safety.

## Batch BS: GS combat and status local identifier migration
- Scope: migrated 20+ Chinese local identifiers across attack confirmation, kung-fu lookup and status-effect packet serialization.
- Compatibility: preserved packet offsets, status values, protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, overloads, value flow and collision safety.

## Batch BT: GS status overload local identifier migration
- Scope: migrated 20+ Chinese local identifiers across regular and Goddess status-effect overloads.
- Compatibility: preserved packet offsets, status values, protocol, SQL/schema and Lua surfaces.
- Verification: audited overload resolution, local scope, value flow and collision safety.

## Batch BU: GS utility local identifier migration
- Scope: migrated 20+ Chinese local identifiers across drop lookup, event filtering and CD-key region helpers.
- Compatibility: preserved drop/event values, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited local scope, value flow, caller residue and collision safety.

## Batch BV: LoginServer configuration property wrapper alignment
- Scope: aligned 20 Chinese LoginServer configuration properties to existing English canonical properties.
- Compatibility: Chinese properties remain compatibility wrappers; backing fields, config keys, protocol and packet contracts are unchanged.
- Verification: audited wrapper direction, duplicate property names, and cross-project build compatibility.

## Batch BW: LoginServer player session state wrapper alignment
- Scope: aligned 20 Chinese playerS session, hand-off, identity and worker properties to English canonical properties.
- Compatibility: Chinese properties remain compatibility wrappers; session backing fields and hand-off state flow are unchanged.
- Verification: audited wrapper direction, recursion, overload/collision safety, callers and both project builds.

### Connection-state continuation
- Corrected the remaining 5 SevConnClass/SockClient connection properties so English canonical properties own the backing-field access.
- Chinese properties remain compatibility wrappers; no packet, protocol command or payload changed.

## Batch BX: LoginServer configuration and connection-state canonical access
- Scope: aligned 20 remaining Chinese configuration/line/shout/online and connection properties to English canonical access.
- Compatibility: Chinese properties remain wrappers; config keys, backing state, protocol commands and packet payloads are unchanged.
- Verification: audited wrapper direction, recursion, collisions, callers and both Debug|x86 builds.

## Batch BY: GS database wrapper parameter normalization
- Scope: normalized English parameter names across 20 GS database compatibility wrappers for currency, item, guild, ranking, mail and master-apprentice workflows.
- Compatibility: Chinese method names, SQL/schema, values, call order and network/Lua surfaces are unchanged.
- Verification: audited parameter flow, overload/collision safety and paired builds.

## Batch BZ: GS quest and activity wrapper parameter normalization
- Scope: normalized English parameter names across 21 Players quest, skill-book, activity and crafting compatibility wrappers.
- Compatibility: Chinese method names, argument order, packet data and Lua/API surfaces are unchanged.
- Verification: audited wrapper call flow, parameter collisions and paired Debug|x86 builds.

## Batch CA: GS party, mentor and packet wrapper parameter normalization
- Scope: normalized English parameter names across 20 Players party, mentor, pet, guild and packet compatibility wrappers.
- Compatibility: Chinese method names, argument order, packet payloads/opcodes and Lua/API surfaces are unchanged.
- Verification: audited wrapper call flow, overload/collision safety and paired Debug|x86 builds.

## Batch CB: GS combat, quest and item wrapper parameter normalization
- Scope: normalized English parameter names across 20 Players combat, quest, item, pet and crafting wrappers.
- Compatibility: Chinese method names, argument order, packet payloads/opcodes and Lua/API surfaces are unchanged.
- Verification: audited wrapper call flow, parameter residue, overload/collision safety and paired builds.

## Batch CC: GS PlayersBes inventory and status wrapper parameter normalization
- Scope: normalized English parameter names across 20 PlayersBes inventory, Qi Gong, equipment, PVP, resource and notification wrappers.
- Compatibility: Chinese method names, argument order, packet payloads/opcodes and Lua/API surfaces are unchanged.
- Verification: audited parameter flow, wrapper direction, overload/collision safety and paired builds.

## Batch CD: GS Players client and guild prompt parameter normalization
- Scope: normalized English parameter names across 27 Players client notification, guild-war, countdown, enhancement-news and emote APIs.
- Compatibility: Chinese method names, argument order, packet payloads/opcodes and Lua/API surfaces are unchanged.
- Verification: audited caller residue, wrapper direction, overload/collision safety, packet offsets and paired builds.

## Batch CE: GS gameplay, combat and warehouse parameter normalization
- Scope: normalized English parameter names across 20 GS gameplay, combat, pet, warehouse and item APIs while preserving legacy internal flow.
- Compatibility: Chinese compatibility entry points, argument order, packet payloads/opcodes, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited wrapper direction, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CF: GS gameplay and warehouse API parameter normalization
- Scope: normalized English parameter names across 20 GS skill, quest, combat, pet, warehouse and item APIs; legacy internal aliases preserve existing logic flow.
- Compatibility: Chinese entry points, argument order, packet payloads/opcodes, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited comments, wrapper direction, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CG: LoginServer session compatibility-wrapper documentation
- Scope: documented 20 LoginServer Chinese session, hand-off, authentication and timeout compatibility wrappers with Vietnamese business comments.
- Compatibility: English canonical properties/methods, backing state, packet/protocol behavior, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited wrapper direction, direct self-call patterns, overload/collision surfaces and paired GS/LS Debug|x86 builds.

## Batch CH: LoginServer auth and hand-off wrapper parameter normalization
- Scope: normalized English parameter names across 20 LoginServer authentication, session, hand-off, kick, server lookup and message-routing methods.
- Compatibility: Chinese method names remain compatibility wrappers; SQL strings, protocol commands, packet payloads/opcodes and Lua/API surfaces are unchanged.
- Verification: audited wrapper direction, caller residue, overload/collision safety and paired GS/LS Debug|x86 builds.

## Batch CI: Cross-server auth and character packet parameter normalization
- Scope: normalized packet parameter names across 5 LoginServer auth/list handlers and 15 GS session, party, guild, pet and crafting handlers, including connection login and character hand-off paths.
- Compatibility: Chinese entry points remain one-way wrappers; packet bytes, opcodes, length fields, offsets, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited English caller mapping, wrapper direction, recursion, overload/collision residue and paired GS/LS Debug|x86 builds.

## Batch CJ: GS connection-adjacent packet handler parameter normalization
- Scope: normalized packet parameter names across 20 GS guild, party, trade, crafting, emote, PvP and broadcast handlers.
- Compatibility: Chinese entry points remain one-way wrappers; packet bytes, opcodes, length fields, offsets, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited caller mapping, wrapper direction, recursion, overload/collision residue and paired GS/LS Debug|x86 builds.

## Batch CK: GS expedition wrapper packet parameter normalization
- Scope: normalized packet parameter names across 20 expedition and mercenary-hall Chinese compatibility wrappers.
- Compatibility: wrapper method names, English canonical targets, packet bytes/opcodes/lengths, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CL: GS mission wrapper parameter normalization
- Scope: normalized English quest parameter names across 20 Chinese promotion and pet-promotion wrappers in `MissionClass.cs`.
- Compatibility: Chinese method names, English canonical targets, argument order, packet values, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CM: GS NpcClass combat/drop wrapper parameter normalization
- Scope: normalized English parameter names across 20 GS NPC broadcast, combat, range-check and drop compatibility wrappers.
- Compatibility: Chinese method names, English canonical targets, argument order, packet/protocol values, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, named-argument residue, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CN: GS timer callback wrapper parameter/comment normalization
- Scope: normalized timer parameter names and Vietnamese business comments across 20 faction-war, PvP, status and wedding Chinese compatibility callbacks.
- Compatibility: Chinese callback names, English targets, delegate order, timer behavior, protocol/data surfaces, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CP: GS event timer wrapper parameter normalization
- Scope: normalized timer parameter names and Vietnamese business comments across 20 Boss, lucky-player, immortal-demon and wedding compatibility callbacks.
- Compatibility: Chinese callback names, English targets, delegate order, timer behavior, protocol/data surfaces, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CQ: GS Connect broadcast and hand-off parameter normalization
- Scope: normalized English parameter names across 20 Connect broadcast, server-login, hand-off and packet-receive APIs/wrappers.
- Compatibility: Chinese wrapper names, English targets, message literals, protocol commands, packet payloads/opcodes, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited alias flow, wrapper direction, recursion, named-argument residue, overload/collision safety and paired GS/LS Debug|x86 builds.

## Batch CR: LoginServer transport packet parameter normalization
- Scope: normalized packet parameter names across 20 LoginServer TCP/WS receive-dispatch, player-handler and native callback bridge methods.
- Compatibility: override/callback contracts, packet bytes/lengths, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited override signatures, caller forwarding, recursion, overload/collision residue and paired GS/LS Debug|x86 builds.

## Batch CT: Cross-server attack/drop parameter normalization
- Scope: normalized English attack-context parameters across 10 LoginServer attack handlers and 10 GS NPC/drop compatibility wrappers.
- Compatibility: Chinese entry points, English targets, argument order, packet/protocol values, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CU: GS PlayersBes inventory and audit wrapper parameter normalization
- Scope: normalized English parameter names across 20 PlayersBes inventory, skill lookup, item validation, prompt, currency and honor wrappers.
- Compatibility: Chinese method names, English canonical targets, argument order, ref semantics, packet/protocol values, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, overload boundaries, ref arguments, collision/caller residue and paired GS/LS Debug|x86 builds.

## Batch CV: GS mission canonical comment normalization
- Scope: added Vietnamese business comments immediately above 20 English canonical mission and promotion methods.
- Compatibility: no method signatures, wrappers, packet/protocol values, SQL/schema or Lua/API surfaces changed.
- Verification: audited comment placement, wrapper direction, recursion/collision surfaces and paired GS/LS Debug|x86 builds.

## Batch CS: GS PlayersBes gameplay wrapper parameter normalization
- Scope: normalized English parameter names across 20 PlayersBes combat-bonus, inventory, equipment, resource-restore and rose-ranking wrappers.
- Compatibility: Chinese method names, English canonical targets, argument order, packet/protocol values, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited one-way forwarding, recursion, overload/collision safety, caller residue and paired GS/LS Debug|x86 builds.

## Batch CW: GS Players legacy wrapper parameter and comment normalization
- Scope: normalized packet, item, crafting, revival, enhancement and party wrapper parameters across 21 GS Players compatibility entrypoints and added Vietnamese business comments.
- Compatibility: Chinese method names, English targets, argument order, packet payload/opcodes/lengths, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited comment placement, one-way forwarding, recursion, overload/collision and caller/protocol residue; paired GS/LS Debug|x86 builds passed.

## Batch CX: LoginServer shout data model canonicalization
- Scope: introduced `LionRoarEntry` as the English canonical data type, migrated the two remaining shout field callers to `LineId` and `Style`, and retained the Chinese type/property compatibility wrappers.
- Compatibility: shout command strings, field order, payload values, SQL/schema and Lua/API surfaces are unchanged.
- Exception: this is a focused residual data-model batch with 2 previously unmigrated public properties; expanding it artificially would risk unrelated protocol/data changes.
- Verification: audited subtype construction, wrapper direction, field order and payload equality; paired GS/LS Debug|x86 builds passed.

## Batch CY: LoginServer message and kick-timer property canonicalization
- Scope: introduced English canonical properties for message type/text and kick-session expiration state, and migrated internal `Form1`/`Player` callers.
- Compatibility: legacy property names, timer behavior, message rendering categories, protocol strings, SQL/schema and Lua/API surfaces are unchanged.
- Exception: focused residual batch covers 4 unmigrated properties; no unrelated protocol/config properties were changed.
- Verification: audited alias direction, timer lifecycle, UI message routing and caller residue; paired GS/LS Debug|x86 builds passed.

## Batch CZ: LoginServer native transport parameter normalization
- Scope: normalized English parameter names and added Vietnamese business comments across 21 Sdk network send/receive/fetch delegates and P/Invoke declarations.
- Compatibility: native entrypoint names, ABI types/order, buffer lengths/offsets, packet payloads, protocol commands, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited positional call-sites, overload boundaries, native declaration collisions and packet parameter forwarding; paired GS/LS Debug|x86 builds passed.

## Batch DA: LoginServer native lifecycle parameter normalization
- Scope: normalized managed parameter names and documented 20 Sdk native create/destroy/listener declarations.
- Compatibility: DllImport entrypoint names, native ABI, handle ownership and lifecycle ordering are unchanged; packet, protocol, SQL/schema and Lua/API surfaces are untouched.
- Verification: audited declaration/call-site compatibility, overload/collision safety and lifecycle handle forwarding; paired GS/LS Debug|x86 builds passed.

## Batch DB: LoginServer native connection-state parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk server connection-state, address, period, policy and pending-data declarations.
- Compatibility: DllImport entrypoint names, native ABI/types/order, connection handles and protocol/data surfaces are unchanged.
- Verification: audited positional call-sites, ref/out semantics, overload/collision safety and handle forwarding; paired GS/LS Debug|x86 builds passed.

## Batch DC: LoginServer native client-state parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk client start/stop, state, address, pending-buffer and small-file declarations.
- Compatibility: DllImport entrypoint names, ABI/types/order, buffer semantics, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited positional call-sites, ref/out semantics, overload/collision safety and native handle forwarding; paired GS/LS Debug|x86 builds passed.

## Batch DD: LoginServer native agent connection-state normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk agent disconnect, policy, connection-extra, state, period, address and pending-data declarations.
- Compatibility: DllImport entrypoint names, ABI/types/order, `ref` semantics, connection handles, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited positional call-sites, overload/collision safety, handle forwarding and native declaration parity; paired GS/LS Debug|x86 builds passed.

## Batch DE: LoginServer TCP/UDP transport parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk TCP server and UDP server/client transport declarations.
- Compatibility: native entrypoint names, ABI/types/order, datagram sizes, keep-alive/detect settings, buffers, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited declaration parity, positional call-sites, overload/collision safety and transport parameter forwarding; paired GS/LS Debug|x86 builds passed.

## Batch DF: LoginServer UDP client and agent lifecycle parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk UDP client, TCP agent start/stop/connect and listener destruction declarations.
- Compatibility: native entrypoint names, ABI/types/order, handles, ports, datagram/detect settings, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited positional call-sites, native handle forwarding, overload/collision safety and declaration parity; paired GS/LS Debug|x86 builds passed.

## Batch DG: LoginServer TCP server pool and worker parameter normalization
- Scope: normalized managed parameter names and refined Vietnamese business comments across 20 Sdk TCP server pool, worker, silence, keep-alive and transport declarations.
- Compatibility: native entrypoint names, ABI/types/order, pool/worker values, socket behavior, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited declaration parity, positional call-sites, configuration forwarding and overload/collision safety; paired GS/LS Debug|x86 builds passed.

## Batch DH: LoginServer agent resource and TCP pull parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk agent resource/worker declarations plus TCP pull client/agent and pack-server declarations.
- Compatibility: native entrypoint names, ABI/types/order, buffer pointers/lengths, pool values, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited positional call-sites, fetch/peek semantics, declaration parity and overload/collision safety; paired GS/LS Debug|x86 builds passed.

## Batch DI: LoginServer TCP agent and packet framing parameter normalization
- Scope: normalized managed parameter names and added/refined Vietnamese business comments across 20 Sdk TCP agent socket/keep-alive and TCP pack server/agent/client declarations.
- Compatibility: native entrypoint names, ABI/types/order, packet max sizes/header flags, socket behavior, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited framing parameter forwarding, positional call-sites, overload/collision safety and declaration parity; paired GS/LS Debug|x86 builds passed.

## Batch DJ: LoginServer native callback registration parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk server/client/agent callback registration declarations.
- Compatibility: native entrypoint names, delegate types/order, callback routing, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited callback handle/delegate forwarding, declaration parity, overload/collision safety and paired GS/LS Debug|x86 builds.

## Batch DK: LoginServer native listener and server lifecycle normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk pull/pack listener, agent callback and server lifecycle declarations.
- Compatibility: native entrypoint names, ABI/handle semantics, callback routing, lifecycle order, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited listener handle forwarding, delegate compatibility, lifecycle ordering, declaration parity and paired GS/LS Debug|x86 builds.

## Batch DL: LoginServer socket callback and system helper parameter normalization
- Scope: normalized managed parameter names and added Vietnamese business comments across 20 Sdk callback delegates, lifecycle declarations and Windows socket/system helpers.
- Compatibility: native entrypoint names, ABI/types/order, callback routing, socket options, packet/protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited delegate signatures, socket handle forwarding, ref/out semantics, overload/collision safety and paired GS/LS Debug|x86 builds.

## Batch DM: GS NpcClass compatibility comment normalization
- Scope: refined Vietnamese business comments above 20 GS NpcClass NPC combat, range, lifecycle and broadcast compatibility wrappers.
- Compatibility: Chinese method names, English targets, arguments, packet payload/opcodes, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited comment placement, one-way wrapper direction, recursion, overload/collision and paired GS/LS Debug|x86 builds.

## Batch DO: GS configuration and event-ranking compatibility properties
- Scope: documented 21 English/Chinese compatibility properties across ConfigClass and EventTopClass with Vietnamese business comments.
- Compatibility: property names, backing fields, serialization/data shape and all protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited wrapper direction and property mapping; paired GS/LS Debug|x86 builds required.

## Batch DP: GS world configuration English aliases
- Scope: added 15 English canonical aliases for GS World expedition, offline-play, bot and event configuration fields; 5 pre-existing aliases were detected and not duplicated.
- Compatibility: Chinese public fields remain authoritative compatibility surfaces; aliases preserve references, values, protocol, SQL/schema and Lua/API behavior.
- Verification: audited alias collisions, field/property mapping and protocol-literal boundaries; paired GS/LS Debug|x86 builds required.

## Batch DQ: GS event and channel configuration aliases
- Scope: added 21 non-conflicting English aliases for GS World lucky-award, gameplay-toggle, active-event and channel-sync fields; preserved one pre-existing alias.
- Compatibility: Chinese fields remain unchanged; configuration values, protocol literals, SQL/schema and Lua/API surfaces are preserved.
- Verification: audited alias collision, direct field mapping and protocol boundaries; paired GS/LS Debug|x86 builds required.

## Batch DR: GS world runtime data aliases
- Scope: added 20 English canonical aliases for GS equipment validation, qigong, event ranking, chat restriction, guild-war, wedding and promotion-map runtime data.
- Compatibility: Chinese fields remain unchanged and authoritative; collection types, references, protocol, SQL/schema and Lua/API surfaces are preserved.
- Verification: audited alias mapping, collision and collection-type preservation; paired GS/LS Debug|x86 builds required.

## Batch DS: GS promotion and event-state aliases
- Scope: added 20 English aliases for promotion maps, guild-war progress, event halls, speed controls and server commands.
- Compatibility: Chinese fields remain unchanged; values, protocol strings, SQL/schema and Lua/API surfaces are preserved.
- Verification: audited collision, direct field mapping and protocol boundaries; paired GS/LS Debug|x86 builds required.

## Batch DT: GS rebirth and gameplay configuration aliases
- Scope: added 21 English canonical aliases for rebirth, PK-drop, weather, inventory and VIP-notice configuration fields.
- Compatibility: legacy field names, configuration keys, values, protocol, SQL/schema and Lua/API surfaces remain unchanged.
- Verification: audited alias collision and direct field mapping; paired GS/LS Debug|x86 builds required.

## Batch DU: GS World canonical alias comments
- Scope: completed Vietnamese business comments for 20 existing English canonical aliases covering expedition, bot/offline and BOSS event configuration.
- Compatibility: implementations, Chinese fields, configuration keys, protocol, SQL/schema and Lua/API surfaces are unchanged.
- Verification: audited comment placement and alias mapping; paired GS/LS Debug|x86 builds required.

## Batch DV: GS gameplay alias documentation
- Scope: documented 20 existing English canonical aliases for gameplay restrictions, anti-cheat controls, event state and administration settings.
- Compatibility: no implementation, field name, configuration key, protocol, SQL/schema or Lua/API surface changed.
- Verification: audited comment placement and direct alias mapping; paired GS/LS Debug|x86 builds required.

## Batch DW: GS progression and experience alias comments
- Scope: documented 20 existing English canonical aliases for promotion merit limits, quest compensation, lucky-player events and experience thresholds.
- Compatibility: no implementation, field, configuration key, protocol, SQL/schema or Lua/API surface changed.
- Verification: audited comment placement and direct field mapping; paired GS/LS Debug|x86 builds required.

## Batch DX: GS experience and timed-PK alias comments
- Scope: documented 22 existing English canonical aliases for experience thresholds, timed-PK maps and offline-hunt settings.
- Batch DY checkpoint: reviewed remaining Chinese parameters across GS and LoginServer connection/authentication/character/hand-off paths. Keep protocol/data types unchanged unless a complete cross-project mapping is available; paired Debug|x86 builds passed.
- Compatibility: no implementation, field, configuration key, protocol, SQL/schema or Lua/API surface changed.
- Verification: audited comment placement and direct field mapping; paired GS/LS Debug|x86 builds required.

## Batch DN: GS world/NPC business comment cleanup
- Scope: removed 29 generic workflow comments from GS NpcClass and World methods/wrappers where precise Vietnamese business comments already existed.
- Compatibility: no method bodies, Chinese compatibility names, English targets, arguments, packet/protocol, SQL/schema or Lua/API surfaces changed.
- Verification: reviewed diff as comment-only, checked whitespace and retained wrapper markers; paired GS/LS Debug|x86 builds required.
### GS trade partner alias canonicalization I

- Scope: added the `TradePartner` alias for `LoaiGiaoDich` and migrated confirmed trade lifecycle callers to it.
- Compatibility: retained `交易人` as a `wrapper tương thích`; preserved partner references, trade state, packet/protocol, SQL/schema and Lua surfaces.
- Verification: audited nested trade receiver resolution, null/lifecycle behavior and wrapper direction; paired GS/LS Debug|x86 builds passed.

## Batch EA: GS faction-war business comments
- Scope: normalized Vietnamese business comments for 20+ faction-war canonical methods and Chinese compatibility wrappers covering packet analysis, notices, scores, rankings and lifecycle state.
- Compatibility: preserved all implementations, packet payload/opcodes/lengths, Chinese protocol strings, SQL/schema and Lua/API surfaces; wrappers remain one-way to English methods.
- Verification: audited comment placement, wrapper direction, recursion, overload/collision residue and packet literals; paired GS/LS Debug|x86 builds passed.

## Batch EB: LoginServer TCP transport comments
- Scope: added Vietnamese business comments above 20 public TCP lifecycle, send, buffer, file-transfer and disconnect methods.
- Compatibility: preserved native handles, overloads, ABI/PInvoke behavior, socket framing, packet bytes, protocol strings, SQL/schema and Lua/API surfaces.
- Verification: audited comment placement and overload grouping, ran `git diff --check`, and passed paired GS/LS Debug|x86 builds.

## Batch EC: LoginServer TCP query and native callback comments
- Scope: documented 20 TCP methods/callbacks covering address and timing queries, native error retrieval, serialization, listener setup and socket lifecycle callbacks.
- Compatibility: preserved native ABI, callback signatures, socket framing, packet bytes, protocol strings, SQL/schema and Lua/API surfaces.
- Verification: audited method/comment adjacency and overload/callback signatures, ran `git diff --check`, and passed paired GS/LS Debug|x86 builds.

## Batch ED: GS mission-promotion handler comments
- Scope: documented 20 mission/promotion methods and legacy wrappers covering packet dispatch, mission hints, character promotions one through twelve and mission-stage updates.
- Compatibility: preserved mission parameters, quest state, packet payload/layout, Chinese wrapper entry points, SQL/schema and Lua/API surfaces.
- Verification: audited comment adjacency, wrapper direction, overload/collision and recursion residue; paired GS/LS Debug|x86 builds passed.

## Batch EF: GS gameplay model constructor comments
- Scope: documented 20+ public constructors for trade, skill, attack, status-effect and item gameplay models.
- Compatibility: preserved constructor signatures, initialization logic, packet/data layouts, SQL/schema and Lua/API surfaces.
- Verification: audited comment adjacency and signatures, ran `git diff --check`, and passed paired GS/LS Debug|x86 builds.

## Batch EG: OpenClass small safe mapping
- Scope: renamed 3 mixed `OpenClass` methods to `GetKeyOpen`, `GetHammerOpen` and `GetPetEggOpen`; migrated 4 confirmed GS callers.
- Compatibility: retained the 3 original names as `wrapper tương thích`; preserved random thresholds, item IDs, return behavior and all packet/data surfaces.
- New rule: allow a smaller batch when caller mapping is complete and collision-free; keep the 20-method target for broad batches.
- New rule: isolate higher-risk legacy batches behind an explicit mapping, call-site inventory and expanded protocol/reflection audit before edits.
- Verification: checked old-name residue, wrapper direction, substring collision and recursion; paired GS/LS Debug|x86 builds passed.

## Mapping foundation: CODEBASE_MAP
- Added `D:\V24 cu\CODEBASE_MAP.md` as the living authority for GS/LS ownership, cross-server protocol boundaries, canonical English members and protected surfaces.
- Added hard rules for smaller complete-mapping batches and separately audited legacy-risk batches; update the map before every future rename.

## Batch DZ: GS World business comment normalization
- Scope: replaced 24 generic comments around English canonical world/event/reward/configuration methods and their Chinese compatibility wrappers with Vietnamese business descriptions.
- Compatibility: no method body, parameter, configuration key, packet/protocol, SQL/schema or Lua/API surface changed; wrapper direction remains one-way to English canonical methods.
- Verification: checked comment placement, wrapper markers, recursion/collision residue and `git diff --check`; paired GS/LS Debug|x86 builds passed.

## Continuous objective audit: 2026-08-31
- Confirmed `CODEBASE_MAP.md` is the living GS/LS mapping authority for connection, authentication, character selection, hand-off, disconnect and protected packet/data surfaces.
- Corrected the handoff document's stale 5-12-method/50-caller wording to the current broad-batch target of 20+ related methods/identifiers, with a fully mapped smaller-batch exception.
- Made the hard gates explicit: Vietnamese comments, one-way Chinese compatibility wrappers, full audit, paired GS/LS Debug|x86 builds, updates to all four tracking artifacts, Git checkpoint/push verification, and automatic continuation.

## Mapping batch EH: LoginServer World registry and routing
- Scope: mapped 20 English canonical LoginServer `World` members against their Chinese compatibility surfaces for multi-login, broadcasts, port notifications, session registry, kick/disconnect and restriction flows.
- Compatibility: preserved Chinese configuration keys, LS-GS command strings, packet/data fields, and all wrapper entry points; no runtime symbol was changed because this surface is externally coupled and already has canonical English implementations.
- Next action: inspect the remaining unmapped LoginServer World wrappers and migrate only direct internal callers with complete reflection/config/protocol evidence.

## Mapping batch EI: LoginServer player-session residue audit
- Scope: audited 20+ Chinese `playerS` hand-off, session-state and attack-thread properties against English canonical properties and all LoginServer callers.
- Result: no direct Chinese caller remains beyond declarations/wrappers, so no unsafe duplicate rename was forced; protocol command strings, config keys and native surfaces remain protected.
- Next action: map `SevConnClass` and `SockClient` legacy state properties together with GS `Connect` consumers before selecting a runtime rename batch.

## Batch FI: LoginServer connection canonical documentation
- Scope: documented 20 `SevConnClass` and `SockClient` English canonical state/lifecycle members covering session identity, socket ownership, framing, dispatch and disconnect.
- Compatibility: preserved Chinese wrappers, native ABI, frame length handling, packet payload/opcode, command strings and configuration keys.
- Verification: comment adjacency and protected-surface audit required, followed by paired GS/LS Debug|x86 builds.

## Batch FJ: GS client login and character English bridges
- Scope: added 20+ English canonical bridges for GS connection login, robot login, version/configuration, character selection/deletion/creation/rename, position, timed items and automatic combat; redirected the corresponding Chinese compatibility wrappers to English.
- Compatibility: preserved all existing `Core` implementations, Chinese entry points, overload signatures, packet bytes/lengths/offsets, command strings, SQL/schema and Lua/reflection surfaces.
- Verification: audited one-way delegation, recursion, overload/collision residue and protected packet literals; paired GS/LoginServer Debug|x86 builds passed.

## Batch FK: GS business parameter normalization
- Scope: renamed 20 Chinese parameter identifiers to English in couple interaction, timed companion item, robot movement, spring reward, martial-honor item and system-message methods.
- Compatibility: preserved method signatures, callers, packet offsets/lengths/hex payloads, protocol strings, SQL/schema, Lua/reflection and wrapper surfaces.
- Verification: audited parameter residue and wire-sensitive diff; paired GS/LoginServer Debug|x86 builds passed.

## Batch GK: GS/LS hand-off state local normalization
- Scope: renamed 20 Chinese GS locals in `CompleteConnectionLogin` and `HandleServerSwitchAccountLogin` to English names aligned with LoginServer hand-off properties.
- Compatibility: preserved CLR method signatures, GS/LS field order, status strings, SQL parameter names, packet constants, offsets, lengths, protocol commands and wrappers.
- Verification: audited old-local residue and protected diff; paired GS/LoginServer Debug|x86 builds passed.

## Batch GL: GS event, reward and crafting parameter normalization
- Scope: rename 20+ Chinese parameter identifiers to English across quest/event, job equipment/faction, cosmetic, shop, pet experience, recharge reward, crafting and CDK workflows in `Players.cs`.
- Compatibility: preserve method signatures, callers, SQL/schema, packet payload/opcode/length/offset values, protocol strings, Lua exports and legacy Chinese APIs.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build GS and LoginServer `Debug|x86`; checkpoint GitHub before continuing.

## Batch GM: GS player utility parameter normalization
- Scope: rename 20+ Chinese parameter identifiers in couple, currency, merit, team broadcast, voice and security-code workflows in `PlayersBes.cs`.
- Compatibility: preserve overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports and legacy Chinese APIs.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GU: GS NPC/item private English canonical implementations
- Scope: rename 8 private NPC death and item attribute/barrier/enhancement implementations to English and update internal callers.
- Compatibility: preserve public Chinese wrappers and all SQL/schema, packet/protocol, Lua, reflection and native surfaces.
- Verification gate: audit comments, old-name residue, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GV: GS coordinate English canonical methods
- Scope: add English canonical methods for map drop-rate bonus and villa-name lookup; redirect GS callers.
- Compatibility: keep both existing Chinese entry points as one-way compatibility wrappers and preserve all protected surfaces.
- Verification gate: audit comments, wrapper direction, callers, collision and protected surfaces; build both projects and checkpoint GitHub. Small-batch exception is documented because the selected scope had only two non-wrapper implementations remaining.

## Protocol mapping checkpoint: LoginServer <-> GS hand-off
- Mapped the exact field order and dispatch mapping for `用户登陆` and `用户换线登陆` between LoginServer and GS.
- Confirmed English canonical session methods already back the Chinese wrappers on both sides; the next high-risk batch must preserve command strings, indexes, separators and state-field contracts.
- Added `SockClient.cs` as the authoritative LoginServer sender to the hand-off map, including normal and fallback branches; next code batch must refactor names only around this contract and leave literal fallback values untouched.

## Batch GN: GS item, mail and broadcast parameter normalization
- Scope: rename 25+ Chinese parameters in guild emblem, party/guild teleport, countdown, mail and item-description workflows in `PlayersBes.cs`.
- Compatibility: preserve public names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports and legacy APIs.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GO: GS World status and broadcast parameter normalization
- Scope: rename 22+ parameters in enhancement probability, abnormal-status, global-shout and faction-war announcement workflows in `World.cs`.
- Compatibility: preserve Chinese wrapper names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports and reflection surfaces.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub. Keep staged aliases only where needed for safe follow-up.

## Batch GP: GS party and item-attribute parameter normalization
- Scope: rename 21+ parameters in party bonus/system notice and item duplication/reward/orb/pet/equipment/element workflows across `World.cs` and `PlayersBes.cs`.
- Compatibility: preserve public names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports and reflection surfaces.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub. Track staged aliases for the next cleanup batch.

## Batch GQ: GS calculation alias cleanup
- Scope: remove 20+ Chinese alias occurrences from star-set and four-deity equipment calculations in `PlayersBes.cs`.
- Compatibility: preserve public method names, overloads, callers, types, SQL/schema, packet/protocol surfaces, Lua exports and reflection names.
- Verification gate: audit residue, collisions, wrappers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GR: GS item, ranking and character-data parameters
- Scope: rename 21 Chinese parameters to English canonical names in gemstone insertion, consumable use, ranking packet, ascension skill and character-data workflows.
- Compatibility: preserve public names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports, reflection and native surfaces; retain isolated legacy aliases in long bodies.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GS: GS lifecycle and helper parameter normalization
- Scope: rename 30+ parameters across player lifecycle/inventory and LoaiVatPham, NpcClass, coordinate and faction helper workflows.
- Compatibility: preserve public Chinese names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports, reflection and native surfaces.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.

## Batch GT: GS inventory and NPC/item helper parameters
- Scope: rename 30+ parameters in player summon/inventory, `LoaiVatPham` attribute and `NpcClass` dungeon-tier helper workflows.
- Compatibility: preserve public Chinese names, overloads, callers, SQL/schema, packet payload/opcode/length/offsets, protocol strings, Lua exports, reflection and native surfaces.
- Verification gate: audit residue, comments, recursion, overload/collision, callers and protected surfaces; build both projects and checkpoint GitHub.
# Batch checkpoint: DB parity before next refactor

Ngày 2026-08-31: đối chiếu `RxjhServer.DbClss.RxjhClass` với `loginServer.DbClss.RxjhClass`. GS có nhiều API lưu trữ dùng riêng cho game; LoginServer chỉ có contract chung tương ứng rõ ràng như `UpdateLoginIp`. Không tạo API giả ở LS để đạt số lượng batch. Tiếp tục chọn batch từ contract thật, giữ nguyên SQL/schema/procedure và wrapper Chinese một chiều.

Ngày 2026-08-31: audit thêm `loginServer/World.cs`. Bề mặt session, hand-off, kick, query và notification đã có canonical English; các tên Chinese còn lại là wrapper tương thích. Không đổi callback/protocol-facing name chỉ để tăng số lượng method.

Batch kế tiếp đã được khoanh vùng ở `RxjhServer/World.cs`, gồm hơn 20 method cấu hình/ranking/event. Phải xử lý theo cặp implementation + English canonical + Chinese wrapper, không dùng thay thế chuỗi trực tiếp vì file có nhiều điểm khởi tạo và phụ thuộc dữ liệu.

Batch đã triển khai: 12 implementation core English + 12 Chinese compatibility wrappers trong `World.cs` (24 method surface). Đã giữ nguyên body nghiệp vụ, SQL/table names và event/protocol strings; English path là canonical.

Batch tiếp theo đã triển khai: 12 implementation cấu hình `Set...` được đổi sang English `Core`, thêm 12 wrapper tương thích (24 method surface). Các loader English là đường gọi chính; tên legacy vẫn được giữ để không phá caller cũ.

Batch `PlayersBes.cs` đã triển khai: chuẩn hóa helper inventory sang English canonical và chuyển 4 implementation character-stat sang English `Core`, giữ wrapper Chinese. Tổng audit batch đạt 20 method/identifier surface.

Đã mở rộng cùng batch sang 6 equipment helper implementations (custom/star equipment, four-deity counters và attribute charms), mỗi method có English core/facade và Chinese wrapper tương thích. Tổng surface batch hiện vượt 20 method.
- Follow-up inventory: six package aliases now call English canonical methods directly; remaining helpers await independent contract verification.
Batch `Players.cs` auto-play/movement đã triển khai 20 implementation English core và 20 Chinese compatibility wrapper; English facades là đường gọi chính, tham số packet và logic giữ nguyên.
- `Players.cs` movement/mentor extension: 10 English core implementations plus 10 Chinese compatibility wrappers, paired build passed.
- Auto-play extension completed: pickup/attack packet, movement speed, command movement, death movement, siege timer, and event reward now use English core with Chinese compatibility wrappers.
- Cleanup tiếp theo: nối 10 English facade Players trực tiếp vào English core, không thay đổi contract.
- Party batch started: seven `组队Class` implementations moved to English core with preserved Chinese compatibility wrappers; expand with matching event helpers before batch close.

## Follow-up 2026-08-31: ground-item compatibility wrappers

- Completed the ground-item model follow-up by routing all 13 Chinese legacy properties one-way to their English canonical properties.
- Preserved coordinate, map, owner, source, Boss, announcement, naming and raw-byte behavior; no packet, SQL/schema, Lua, reflection or LS contract changed.
- Verification: wrapper/collision/compiler audit passed and both projects built `Debug|x86` successfully.

## Batch 2026-08-31: GS routing, mail and ground-item model properties

- Added 21 English canonical properties across the GS server-list, personal-mail and ground-item models.
- Kept existing Chinese properties as compatibility accessors and preserved packet/DB field usage, coordinates, IDs, types and LoginServer routing contracts.
- Verification: paired `Debug|x86` builds passed; caller/type/collision and protected-surface audits passed.

## Batch 2026-08-31: GS composition item model properties

- Canonicalized 18 `HcItimesClass` properties in English, covering item data and composition state.
- Retained all Chinese property names as explicitly marked `wrapper tương thích` with one-way delegation; no backing field, byte layout, packet, SQL/schema, Lua or reflection surface changed.
- LoginServer was checked and has no corresponding composition-item contract; no artificial LS change was made.
- Verification: full delegation/collision/protected-surface audit passed and both `Debug|x86` projects built successfully.

## Audit 2026-08-31: LoginServer session/protocol entry points

- Re-audited 22 Chinese public entry points in `Player`, `playerS` and `ATPlayerHandler`.
- Confirmed they are compatibility/delegate surfaces over English implementations; no independent Chinese implementation or internal caller remains to migrate safely in this scope.
- Kept packet callbacks, opcodes, offsets, command strings and reflection-sensitive names unchanged.
- Paired GS/LS `Debug|x86` builds passed; next selection moves to the next mapped GS business cluster.

## Batch 2026-08-31: GS drop caller migration

- Migrated mapped `DropClass` property callers across `World`, `NpcClass` and `SendItem` to English APIs.
- Retained SQL column literals, packet behavior and Chinese compatibility wrappers; paired builds passed.

## Batch 2026-08-31: GS OpenClass canonical properties

- Canonicalized three open-item model properties in English with Vietnamese business comments and compatibility wrappers.
- Backing fields and protected DB/protocol values unchanged; paired GS/LS builds passed.

## Batch 2026-08-31: GS OpenClass caller migration

- Migrated traced open-item callers to `EquipmentLevel`, `RandomAttributesEnabled` and `DropAnnouncementEnabled`.
- Preserved SQL/protocol values and compatibility wrappers; paired GS/LS `Debug|x86` builds passed.

## Batch 2026-08-31: GS local item/recipe identifier normalization

- Renamed more than 20 local Chinese identifiers to English in `Players.cs` and `SendItem.cs` for item insertion/checking, skill-book grants and recipe rewards.
- Kept public Chinese compatibility wrappers, packet layout, protocol strings, SQL/schema and reflection-sensitive members unchanged.
- Audit caught and fixed two stale recipe references; final paired `Debug|x86` builds passed.

## Batch 2026-08-31: GS personal-mail caller migration

- Migrated 24 GS personal-mail caller references to the English canonical model properties.
- Preserved DB columns, packet offsets/lengths/payloads and all Chinese compatibility properties.
- Verification: paired GS/LS `Debug|x86` builds passed with caller, overload and protected-surface audits.

## Follow-up 2026-08-31: reward/recipe residue caller migration

- Removed remaining internal GS references to the typoed reward/recipe names while preserving aliases for legacy callers.
- Preserved DB/JSON keys, formulas, packet behavior and LS contracts; paired builds passed.

## Batch 2026-08-31: GS reward/recipe type canonicalization

- Promoted five typoed reward/recipe model types to correct English canonical names and migrated declarations and loaders.
- Kept legacy aliases for compatibility and preserved DB/JSON names, values, packet behavior and protected runtime surfaces.
- Verification: paired builds and full type/caller/protected-surface audit passed.

## Batch 2026-08-31: crafting/alchemy required-item type canonicalization

- Canonicalized the two typoed recipe ingredient types to `CraftingRequiredItem` and `AlchemyRequiredItem` and migrated traced callers.
- Kept old type names as compatibility aliases; preserved JSON, SQL/schema, recipe values and packet behavior.
- Verification: paired builds and caller/type/protected-surface audits passed.

## Batch 2026-08-31: GS reward/ranking identifier canonicalization

- Promoted ranking, recharge-threshold, required-vital-energy and crafting-success identifiers to correct English canonical names across four GS models.
- Retained typo aliases as one-way compatibility wrappers and preserved SQL columns, reward behavior, packet layout and LS boundaries.
- Verification: paired builds and full caller/wrapper/protected-surface audit passed.

## Batch 2026-08-31: guild/event model business comments

- Documented 14 English canonical guild/event model members and their 14 Chinese compatibility accessors.
- Preserved all model types, event state and legacy property names; no packet, SQL, Lua or reflection surface changed.
- Verification: comment/wrapper audit and paired builds passed.

## Follow-up 2026-08-31: ground-item packet caller migration

- Routed the ground-item add packet's byte and coordinate reads through English canonical properties.
- Preserved opcode, offsets, lengths, ordering and the Chinese dispatch entry point pending reflection/callback mapping.
- Verification: paired builds and protected packet audit passed.

## Batch 2026-08-31: GS routing and personal-mail caller migration

- Migrated the mapped GS server-switch and personal-mail callers onto the English canonical model properties.
- Kept all legacy wrappers and preserved command literals, packet offsets/order, DB columns, types and LS routing behavior.
- Verification: paired GS/LS `Debug|x86` builds passed with caller, overload and protected-surface audits.

## Follow-up 2026-08-31: personal-mail wrapper documentation

- Documented all six Chinese personal-mail properties as one-way `wrapper tương thích` accessors over English canonical properties.
- Preserved existing mail data types and DB/packet behavior; paired GS/LS builds passed.

## Batch 2026-08-31: GS local inventory identifier normalization

- Renamed 20+ Chinese local identifier occurrences in `Players.cs` and `PlayersBes.cs` across item insertion/checking, skill-book, recipe and Tianji-stone flows.
- Kept public APIs, compatibility wrappers, packet layout, protocol strings, SQL/schema and protected fields unchanged.
- Compiler, scope and protected-surface audits passed; paired GS/LS `Debug|x86` builds passed.

## Batch 2026-08-31: GS drop property wrappers

- Converted seven direct Chinese `DropClass` properties into one-way compatibility wrappers over existing English properties.
- Preserved drop state, counters, flags and protected DB/protocol contracts; paired builds passed.

## Batch 2026-08-31: GS GM local identifiers

- Canonicalized Chinese local variables across the GM item, gold and martial-merit handlers.
- Kept all UI input behavior, business calls, SQL/protocol strings and protected members unchanged.
- Paired GS/LS `Debug|x86` builds passed.

## Batch 2026-08-31: GS item-use local identifiers

- Canonicalized local inventory variables in `SuDungVatPham` without changing packet writes, state transitions, public wrappers or protected fields.
- Paired GS/LS `Debug|x86` builds passed after compiler-guided reference audit.

## Batch 2026-08-31: GS martial-skill state properties

- Canonicalized two `LoaiVoCong` state properties and migrated their internal callers.
- Preserved skill values, byte serialization, wrappers and protected surfaces; paired GS/LS builds passed.

## Batch 2026-08-31: GS qigong state caller migration

- Migrated traced qigong initialization/state callers to English canonical `LoaiKhiCong` properties.
- Preserved packet serialization, byte offsets and legacy wrappers; paired GS/LS builds passed.

## Batch 2026-08-31: GS event ranking caller migration

- Migrated traced faction/PvP/event score calculations to `MonsterKillScore` and `PlayerKillScore`.
- Preserved ranking values, packet/SQL surfaces and Chinese wrappers; paired GS/LS builds passed.

## Batch 2026-08-31: GS counter-skill caller migration

- Migrated safe counter-skill calculation and state callers to English canonical properties.
- Kept packet serialization and unrelated legacy types unchanged; paired builds passed.

## Batch 2026-08-31: compatibility-wrapper comment audit

- Documented 20 Chinese compatibility properties with Vietnamese business comments directly above each wrapper.
- No runtime, protocol, SQL or Lua behavior changed; paired builds required before checkpoint.

## Batch 2026-08-31: item attribute caller migration

- Promote four `LoaiVatPham` attribute slots to English canonical aliases; defer `HPHCreateItem` readers until their legacy surface is explicitly mapped.
- Audit type binding before caller replacement; preserve all Chinese wrappers and protected serialization surfaces.

## Batch 2026-08-31: HcItimes attribute calculation callers

- Canonicalize the internal attribute-string calculation callers after confirming `HcItimesClass` and `Itimesx` types.
- Verify output-equivalent expressions and preserve all serialization offsets and legacy accessors.

## Batch 2026-08-31: Itimesx attribute parser locals

- Normalize the parser's internal locals and canonical state properties after confirming every substring offset.
- Keep the Chinese parsing wrapper and encoded attribute output unchanged.

## Batch 2026-08-31: abnormal-status state accessors

- Add English canonical accessors for the four abnormal/additional status models while retaining legacy state fields.
- Audit accessor direction and avoid timer, status-value, packet and persistence behavior changes.

## Batch 2026-08-31: guild-war state callers

- Migrate mapped `帮战Class` applicant collection callers to `ApplicantCharacters` in guild-war processing.
- Keep Chinese wrapper surfaces and all logging/SQL/packet contracts unchanged; audit type binding and collection semantics.

## Batch 2026-08-31: guild-war score and identity callers

- Continue the mapped `GuildWarEntry` caller migration for guild identity and score state.
- Keep SQL/log literals and packet-facing ranking code unchanged; verify overload and wrapper direction.

## Batch 2026-08-31: guild-war result processing callers

- Finish the mapped guild-war result state migration on `帮派战_门战.cs` using the `GuildWarEntry` English canonical members.
- Preserve SQL identifiers, logging text, packet surfaces and legacy Chinese compatibility accessors.

## Batch 2026-08-31: guild-war applicant collection completion

- Complete the remaining `ApplicantCharacters` caller migration in the blood-war processor.
- Audit collection ownership and lock targets; preserve all legacy strings and protected surfaces.

## Batch 2026-08-31: guild-war result identity completion

- Complete mapped result identity access migration in `帮派战_门战.cs`.
- Preserve SQL text and all compatibility/protocol contracts while verifying the inherited `GuildWarEntry` type.

## Batch 2026-08-31: guild-war applicant caller cleanup

- Completed the final mapped applicant collection read in `帮派战_门战.cs`.
- Treat this as cleanup for the preceding large guild-war batch; continue with the next synchronized GS/LS protocol mapping batch.

## Batch 2026-08-31: LoginServer hand-off local state

- Normalize 20+ local references in `SockClient.cs` hand-off, server-list and login-recheck processing to English business names.
- Preserve protocol command text, positional indexes, packet payloads, session properties and GS mapping; continue with the next large local-state cluster after checkpoint.

## Batch 2026-08-31: LoginServer switch/reconnect locals

- Normalize 20+ local references in switch notification, hand-off fallback, account lookup and reconnect branches.
- Keep wire commands, indexes, fallback literals and cross-server state behavior unchanged.

## Batch 2026-08-31: LoginServer login/switch local state

- Normalize 20+ local references in LoginServer login, line-switch and StartTV processing.
- Retain all wire contracts and continue to the next session-state cluster after checkpoint.

## Batch 2026-08-31: LoginServer broadcast receiver locals

- Normalize 20+ broadcast-loop locals in `SockClient.cs` to English role names.
- Preserve every command string and forwarded message field exactly.

## Batch 2026-08-31: LoginServer frame/PVP locals

- Normalize the frame parser and PVP aggregation locals to English role names.
- Keep CC99 framing, length math, command strings and forwarded fields byte-compatible.

## Batch 2026-08-31: LoginServer login-recheck field locals

- Rename the complete `复查用户登陆` local arrays to English names in one block.
- Preserve positional indexes, session state and GS hand-off mapping exactly.

## Batch 2026-08-31: LoginServer recheck collection locals

- Normalize the recheck collection/index/existing-player locals across the complete processing block.
- Keep every positional field and cross-server contract unchanged.

## Batch 2026-08-31: LoginServer character-query locals

- Normalize the complete character-query local array chain and accumulator to English names.
- Keep command text, delimiters, matching semantics and response payload unchanged.

## Batch 2026-08-31: LoginServer offline/port locals

- Normalize local state in offline-training and server-port update branches.
- Preserve command text, configured values and line routing behavior.

## Batch 2026-08-31: LoginServer recheck registry locals

- Normalize local collections and player references in `World.RecheckUserLogins`.
- Preserve SQL, duplicate-session handling and server identity semantics.

## Batch 2026-08-31: LoginServer config registry locals

- Normalize local node/server/line configuration variables in `World.cs`.
- Keep INI keys, indexes, IDs and server registry behavior unchanged.

## Batch 2026-08-31: LoginServer multi-login locals

- Normalize local state in account network lookup and multi-login queue processing.
- Preserve limits, SQL/account state, kick behavior and routing semantics.

## Batch 2026-08-31: LoginServer multi-login/broadcast locals

- Normalize local player matching and server-client iteration variables in multi-login and broadcast methods.
- Keep wrappers, queue behavior, command strings and payloads unchanged.

## Batch 2026-08-31: LoginServer line-packet locals

- Normalize local variables in `BuildLinePacket` without changing its wire layout.
- Preserve offsets, lengths, status values and legacy wrapper behavior.

## Batch 2026-08-31: LoginServer region-packet locals

- Normalize local buffers/counts/indexes in `BuildRegionPacket`.
- Preserve field order, offsets, lengths, server indexes and compatibility behavior.

## Batch 2026-08-31: LoginServer server-list packet locals

- Normalize local buffers/counts/indexes in `HandleServerListRequest`.
- Keep opcode, offsets, length bytes, ordering and wrapper behavior unchanged.

## Batch 2026-08-31: LoginServer server-selection packet locals

- Normalize local buffers and selected-player state in `HandleServerSelection`.
- Keep all wire fields, offsets, lengths, messages and compatibility entry points unchanged.

## Follow-up 2026-08-31: LoginServer version-entry locals

- Normalize local names in `HandleVersionVerification`.
- Preserve the fixed response payload and send behavior exactly.

## Batch 2026-08-31: LoginServer message-packet locals

- Normalize local buffers in `SetMsg`.
- Preserve header, offsets, lengths and caller behavior exactly.

## Batch 2026-08-31: LoginServer registry lookup/disconnect locals

- Normalize local state in player lookup, kick, online-count and server disconnect flows.
- Preserve public compatibility APIs and session/server identity behavior.

## Batch 2026-08-31: LoginServer queued-login locals

- Normalize whitelist and duplicate-account locals in `ProcessSerQueue`.
- Preserve multi-login rules, kick behavior, SQL/account state and wire command.

## Batch 2026-08-31: LoginServer configuration and duplicate-session locals

- Normalize configuration parsing and duplicate-session local names.
- Audit Chinese config keys, SQL/query surfaces, node buffer offsets and recheck/kick behavior.

## Batch 2026-08-31: GS LoginServer dispatch context

- Normalize only the non-payload dispatch text local.
- Keep payload field arrays and protocol command/framing surfaces unchanged.

## Batch 2026-08-31: GS/LoginServer disconnect locals

- Normalize kick/disconnect local roles across GS and LoginServer.
- Audit server/world routing, disposal, Chinese wrappers and kick command strings.

## Batch 2026-08-31: LoginServer logout transport locals

- Normalize logout/transport local names in text and framed packet sending.
- Audit framing bytes, length field, payload offset, native ABI and compatibility wrappers.

## Batch 2026-08-31: login/logout session routing locals

- Normalize active-session and target-world references across LoginServer and GS callbacks.
- Audit callers, overloads, server IDs, field indexes and hand-off behavior without changing protocol strings.

## Batch 2026-08-31: login callback and duplicate-session locals

- Normalize duplicate-login session naming in the GS callback path.
- Audit LoginServer callback signature, callers, kick behavior and protocol strings.

## Batch 2026-08-31: GS broadcast recipient locals

- Normalize recipient references in broadcast/announcement methods.
- Audit notice payload text, type IDs, wrappers and callers without changing protocol commands.

## Batch 2026-08-31: GS broadcast template locals

- Normalize template/style local names across drop, line, couple, PK, box and lottery broadcasts.
- Audit configuration indexes and outgoing notice payloads.

## Batch 2026-08-31: LoginServer connection callback lookup

- Normalize native connection lookup naming.
- Audit connection identity, server-list callers and wrapper direction without altering protocol fields.

## Batch 2026-08-31: LoginServer session-switch locals

- Normalize local session, world-id, disposal-queue and registration names.
- Audit wrapper direction and preserve hand-off return codes, queue limit, tables and protocol behavior.

## Batch 2026-08-31: GS RecheckUserLogins state locals

- Normalize recheck session-state locals and builder naming.
- Audit every payload append position, delimiter, command, caller and wrapper direction.

## Batch 2026-08-31: GS dispatch player references

- Normalize queried, PVP and server-list player references in dispatch.
- Audit field indexes, command literals, update calls and wrapper mapping.

## Batch 2026-08-31: GS frame parser locals

- Align GS frame parser local names with the LoginServer parser.
- Audit CC99 markers, length reads, payload offset, multi-frame handling and dispatch.

## Batch 2026-08-31: LoginServer frame parser alignment

- Align LoginServer frame parser offset and length-buffer terminology with GS.
- Audit framing markers, payload offset, multi-frame loop and command dispatch.

## Batch 2026-08-31: LoginServer server-list callback locals

- Normalize server-list lookup and response-builder local names.
- Audit command, line ordering, field values, trimming and GS counterpart behavior.

## Batch 2026-08-31: GS voice/faction callback locals

- Normalize voice queue target and faction payload local names.
- Audit command fields, payload byte length and callback routing.

## Batch 2026-08-31: GS hand-off configuration and restriction locals

- Normalize target-player and packet locals in hand-off configuration/restriction callbacks.
- Audit item checks, config values, packet offset, formulas and command routing.

## Batch 2026-08-31: GS hex protocol helper local

- Normalize the hex conversion output-buffer name.
- Audit substring boundaries, byte values, packet lengths and all callers.

## Batch 2026-08-31: GS socket receive/send locals

- Align receive length, message bytes and framed packet names with LoginServer.
- Audit CC99 framing, async socket calls, length and payload offset.

## Batch 2026-08-31: LoginServer connection-source locals

- Normalize address and line-server references in connection-source validation.
- Audit IP checks, server-list matching and connection identity behavior.

## Batch 2026-08-31: LoginServer hand-off registry lock local

- Normalize the hand-off fallback registry lock reference.
- Audit collection identity, Monitor semantics, caller scope and protocol behavior.

## Batch 2026-08-31: LoginServer invalid-frame log local

- Normalize invalid-frame diagnostic naming.
- Audit raw-byte logging and ensure parser/protocol behavior remains unchanged.

## Batch 2026-08-31: GS receive buffer component

- Rename the private receive-buffer component to English.
- Audit buffer size, callback references, parser input and connection state.

## Batch 2026-08-31: GS connection socket component

- Rename the private GS socket field to English terminology.
- Audit all lifecycle references and preserve async/native socket semantics.

## Batch 2026-08-31: GS reconnect state components

- Normalize retry timer and LoginServer endpoint terminology.
- Audit retry interval, config values, callbacks and socket shutdown behavior.

## Batch 2026-08-31: LoginServer private session fields

- Normalize private session and server-info storage names.
- Audit public property bridges, native identity, queueing and disposal behavior.

## Batch 2026-08-31: LoginServer connection registry helper

- Normalize private connection-registry lookup names.
- Audit registry identity, callers and socket compatibility behavior.

## Batch 2026-08-31: LoginServer connection backing fields

- Normalize private connection-state backing fields.
- Audit public property bridges, server identity and lifecycle semantics.

## Batch 2026-08-31: LoginServer PVP callback locals

- Normalize PVP fields, score lookup and ranking entry names.
- Audit ordering, 20-entry limit, parsing and outgoing command behavior.

## Batch 2026-08-31: LoginServer command context local

- Normalize decrypted command context naming in dispatch.
- Audit field array, command literals, status codes and callback mapping.

## Batch 2026-08-31: LoginServer character-query local

- Normalize the registered-player iteration reference.
- Audit name matching, delimiters, command and response payload.

## Batch 2026-08-31: GS connect callback socket local

- Name the connected socket context in the callback.
- Audit async completion, endpoint/session commands and receive startup.

## Batch 2026-08-31: LoginServer framed-send pointer local

- Normalize the native framed-send pointer name.
- Audit fixed buffer, payload length, offset, native ABI and wrapper behavior.

## Batch 2026-08-31: GS async callback parameters

- Normalize async callback parameter naming.
- Audit delegate types, socket completion and native transport behavior.

## Batch 2026-08-31: LoginServer encrypted command context

- Normalize raw decoded command-text naming before decrypt.
- Audit decrypt input, field splitting, command mapping and errors.

## Batch 2026-08-31: GS global-event recipient locals

- Normalize event-branch recipient naming.
- Audit event conditions, player updates, command fields and activity state.

## Batch 2026-08-31: LoginServer command status locals

- Normalize all `DispatchReceivedCommand` status-code locals to `commandCode`.
- Audit numeric mapping, command strings, packet fields, callbacks, wrappers and GS callers.

## Batch 2026-08-31: LoginServer gateway receive state

- Normalize private gateway receive buffer and disposal-state names.
- Audit callbacks, public APIs, framing markers, lengths, wrappers and lifecycle behavior.

## Batch 2026-08-31: LoginServer gateway packet locals

- Normalize gateway receive/send local names across overloads.
- Audit framing markers, packet lengths, callbacks, overloads, wrappers and payload behavior.

## Batch 2026-08-31: LoginServer gateway callback parameters

- Normalize asynchronous callback and message parameter names.
- Audit callback state flow, overloads, encoding, wrappers and protected packet behavior.

## Batch 2026-08-31: LoginServer gateway payload parameters

- Normalize payload buffer, offset and length parameter names across gateway send overloads.
- Audit overload resolution, copy offsets, frame lengths, callbacks, wrappers and protocol invariants.

## Batch 2026-08-31: LoginServer gateway construction state

- Normalize gateway constructor and private removal-callback names.
- Audit public socket surface, delegate type, callback timing, disposal and lifecycle behavior.

## Batch 2026-08-31: LoginServer client NetState locals

- Normalize client address, world lookup, send and packet-processing locals.
- Audit routing keys, native pointer/length, packet dispatch, callers and compatibility members.

## Batch 2026-08-31: LoginServer NetState private fields

- Normalize internal NetState connection fields to English names.
- Audit direct callers and retain a one-way `Ljtime` compatibility bridge without changing routing or packet behavior.

## Batch 2026-08-31: LoginServer NetState canonical fields

- Complete private connection-state normalization after cross-checking GS `NetState`.
- Leave GS public/protocol-facing fields protected; audit callers, compatibility bridge and build evidence.

## Batch 2026-08-31: GS NetState world lookup helper

- Normalize the private world-registration lookup helper parameters.
- Audit dictionary keying, callers, public compatibility members and cross-server surfaces.

## Batch 2026-08-31: GS NetState packet parser locals

- Normalize receive-frame parser locals to English business names.
- Audit marker bytes, offsets, lengths, encryption, logging, dispatch and LoginServer compatibility.

## Batch 2026-08-31: GS NetState packet send locals

- Normalize packet construction locals across multi/single send paths.
- Audit marker bytes, offsets, encoded lengths, encryption mode, overloads and send order.

## Batch 2026-08-31: GS full packet framing locals

- Normalize full-packet framing locals across normal and fallback send paths.
- Audit special offsets, marker values, lengths, native send, overloads and packet order.

## Batch 2026-08-31: GS offline-session disposal diagnostics

- Normalize offline-session disposal diagnostic locals.
- Audit cleanup order, world registration, logout flow and diagnostic step values.

## Batch 2026-08-31: GS socket logout diagnostics

- Normalize socket logout diagnostic locals to English business names.
- Audit offline guards, logout/dispose ordering, world cleanup and step values.

## Batch 2026-08-31: GS NetState encryption and SendPacket locals

- Normalize encryption-loop and SendPacket framing locals.
- Audit XOR order, key indexing, markers, offsets, lengths, wrappers and callers.

## Batch 2026-08-31: GS full-packet core method naming

- Correct the private full-packet framing method name and document its business behavior.
- Audit all callers, wrapper direction, overloads, native send and framing invariants.

## Batch 2026-08-31: GS NetState callback and V22 packet parameters

- Normalize constructor, timer callback and V22 packet parameter names.
- Audit callback registration, native send, callers, signatures and payload invariants.

## Batch 2026-08-31: GS Send input packet locals

- Normalize input packet and copy-index locals in the normal/fallback send paths.
- Audit framing formulas, offsets, markers, callers and native send behavior.

## Batch 2026-08-31: GS disconnect collection locals

- Normalize dictionary temporary names in offline and socket logout flows.
- Audit world keys, remove operations, cleanup ordering and LoginServer interoperability.

## Batch 2026-08-31: GS NetState private player/account state

- Normalize private player and bound-account backing fields.
- Audit public accessors, offline/logout flows, callers and account/session behavior.

## Batch 2026-08-31: GS packet API parameter alignment

- Normalize packet API parameter names across multi/single send paths.
- Audit overloads, wrapper forwarding, markers, offsets, lengths and payload invariants.

## Batch 2026-08-31: GS receive callback parameters

- Normalize receive and logout callback parameter names.
- Audit listener caller, wrapper forwarding, callback signatures and disconnect behavior.

## Batch 2026-08-31: GS NetState receive queue alias

- Normalize the private receive-queue alias.
- Audit public buffer compatibility, lock scope, queue operations and packet processing.

## Batch 2026-08-31: LoginServer AT connection locals

- Normalize AT decryption and asynchronous callback locals.
- Audit key/indexing, packet contents, callback flow, socket operations and offsets.

## Batch 2026-08-31: LoginServer AT endpoint local

- Normalize the AT setup endpoint local.
- Audit address/port, socket callback, callers and protocol behavior.

## Batch 2026-08-31: LoginServer AT socket state

- Normalize the private AT socket field across lifecycle paths.
- Audit socket options, callback state, endpoint, reconnect logic and transport behavior.

## Batch 2026-08-31: LoginServer AT decrypt callback parameters

- Normalize AT decrypt and timer callback parameter names.
- Audit XOR processing, key indexing, timer registration and transport behavior.

## Batch 2026-08-31: LoginServer AT send length parameter

- Normalize the AT send payload-length parameter.
- Audit native send length, packet bytes, callback and transport behavior.

## Batch 2026-08-31: LoginServer AT setup port parameters

- Normalize setup and compatibility-wrapper port parameter names.
- Audit endpoint construction, retry forwarding, handshake payloads and transport.

## Batch 2026-08-31: LoginServer listener accept locals

- Normalize listener accept locals across IP-limit and registration branches.
- Audit IP-ban limits, native extra registration, disconnect ordering and protocol behavior.

## Batch 2026-08-31: LoginServer listener receive locals

- Normalize listener send/receive buffer and length locals.
- Audit native copy length, packet dispatch, return codes and GS interoperability.

## Batch 2026-08-31: LoginServer listener close locals

- Normalize listener close locals and socket-operation naming.
- Audit player matching, logout ordering, extra-map removal, diagnostics and disconnect behavior.

## Batch 2026-08-31: LoginServer listener construction parameters

- Normalize listener and client-registration parameter names.
- Audit listener port, native ID, client registration and socket lifecycle behavior.

## Batch 2026-08-31: LoginServer listener network helper parameters

- Normalize private listener helper connection and IPv4 parameter names.
- Audit disconnect logging, callback registration and IPv4 conversion behavior.

## Batch 2026-08-31: LoginServer AT payload parameter

- Normalize the AT sender buffer parameter.
- Audit native byte count, callback dispatch and transport behavior.

## Batch 2026-08-31: LoginServer native listener callback parameters

- Normalize native listener callback handle and buffer parameter names.
- Audit delegate types, native copy, connection IDs and packet lengths.

## Batch 2026-08-31: LoginServer world ID allocation locals

- Normalize world-ID allocation helper locals.
- Audit scan ranges, routing lookup conditions and allocated ID behavior.

## Batch 2026-08-31: LoginServer world allocation helper naming

- Rename and document the private world-ID allocation helper.
- Audit caller, IPv4 parsing locals, scan ranges and routing behavior.

## Batch 2026-08-31: LoginServer AT retry state

- Normalize private AT port and retry-timer state.
- Audit all references, diagnostic logging, retry interval, callback and transport behavior.

## Batch 2026-08-31: LoginServer listener disposal state

- Chuẩn hóa private lifecycle field `m_Disposed` thành `isDisposed`.
- Audit constructor/Stop/Dispose, recursion, collision và protected surfaces; không đổi hành vi listener.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS reward tier backing fields

- Scope: private backing fields in `ArenaPointRewardTier` and `BattleRoyaleRewardTier`.
- Protected: public property names, legacy wrappers, reward field semantics and SQL/database mapping.

## Batch 2026-08-31: GS cumulative recharge reward state

- Scope: private backing fields in `CumulativeRechargeRewardTier`.
- Protected: reward thresholds, public property names, legacy wrappers and SQL/database mapping.

## Batch 2026-08-31: GS level reward backing fields

- Scope: private backing fields in `BotLevelRewardTier` and `LevelxewardTier`.
- Protected: public property names, legacy type wrapper and reward data mapping.

## Batch 2026-08-31: GS first-drop and stage reward state

- Scope: private backing fields in `FirstDropRewardRecord` and `StageRewardItem`.
- Protected: public property names, reward slots, item mapping and legacy type compatibility.

## Batch 2026-08-31: LoginServer inter-server session backing state

- Scope: private backing fields in `SevConnClass`.
- Protected: public English properties, Chinese wrappers, server/world identifiers and hand-off behavior.

## Batch 2026-08-31: LoginServer AT attack worker locals

- Scope: local identifiers in physical/magic attack worker implementations.
- Protected: Chinese delegate wrappers, signatures, combat offsets `18`, payload length `36` and dispatch mapping.

## Batch 2026-08-31: LoginServer AT frame parser locals

- Scope: local identifiers in `ATPlayerHandler.ProcessDataReceived`.
- Protected: frame markers, length parsing, read offsets, payload bytes and `DataReceived` dispatch.

## Batch 2026-08-31: LoginServer AT attack dispatch parameters

- Scope: `ThreadParameter` locals in `DataReceived` attack branches.
- Protected: selector mapping, worker lifecycle, delegate targets, packet bytes and protocol command surfaces.

## Batch 2026-08-31: LoginServer AT player lookup locals

- Scope: local identifiers for player ID extraction and legacy lookup delegation.
- Protected: packet offset `22`, maximum ID length `12`, dictionary key and Chinese wrapper API.

## Batch 2026-08-31: LoginServer AT attack selector local

- Scope: selector local naming in `DataReceived`.
- Protected: byte offset `20`, switch cases, worker properties and delegate mapping.

## Batch 2026-08-31: LoginServer AT sender state

- Scope: private sender field and its two setup references.
- Protected: handshake command text, parsed server ID and connection setup behavior.

## Batch 2026-08-31: LoginServer magic-monster worker state variants 1-2

- Scope: four private `Thread`/`ParameterizedThreadStart` backing fields in `playerS.cs`.
- English names remain behind existing public properties and Chinese compatibility wrappers.
- Required follow-up: paired GS/LoginServer `Debug|x86` build and next worker-state batch.

## Batch 2026-08-31: LoginServer magic/physical worker state variants 1-4

- Scope: six private `Thread`/`ParameterizedThreadStart` backing fields in `playerS.cs`.
- Audit must confirm all legacy references are wrapper/accessor-free and English state names do not collide.

## Batch 2026-08-31: LoginServer player worker-thread state

- Chuẩn hóa private physical attack thread/starter fields trong `playerS.cs`.
- Giữ nguyên public properties, thread lifecycle và session behavior; hai build pass.

## Batch 2026-08-31: GS async callback parameter naming

- Chuẩn hóa callback parameters `ar` thành `asyncResult` trong receive/send flow GS.
- Giữ nguyên callback dispatch và socket completion behavior; hai build pass.

## Batch 2026-08-31: LoginServer hand-off state fields

- Chuẩn hóa private timer/session/server-switch backing fields trong `playerS.cs`.
- Audit property, caller, wrapper một chiều và mapping hand-off; build GS + LoginServer `Debug|x86` pass.

## Batch 2026-08-31: LoginServer base magic worker state

- Scope: four private `Thread`/`ParameterizedThreadStart` backing fields in `playerS.cs`.
- Preserve public English API and Chinese compatibility wrappers; audit old-token residue before build.

## Batch 2026-08-31: LoginServer client packet dispatcher locals

- Scope: `Player.ManagePacket` local packet aliases and opcode buffer.
- Protected: opcode constants, read offsets, dispatch order, payload and Chinese API wrappers.

## Batch 2026-08-31: LoginServer account-auth packet locals

- Scope: local aliases in `Player.HandleLoginCredentials`.
- Protected: response header bytes, packet offsets/lengths, authentication messages, SQL and LoginServer-GS command mapping.

## Batch 2026-08-31: LoginServer server-selection packet locals

- Scope: local aliases in `Player.HandleServerSelection`.
- Protected: selection indexes, response construction, server hand-off fields and protocol literals.

## Batch 2026-08-31: LoginServer server-list packet locals

- Scope: `HandleServerListRequest` aliases and `BuildLinePacket` parameter names.
- Protected: packet byte layout, status calculation, lengths, offsets and protocol compatibility wrapper.

## Batch 2026-08-31: LoginServer region packet builder locals

- Scope: descriptive local names in `BuildRegionPacket`.
- Protected: region index, line cap, packet headers, lengths, offsets and payload ordering.

## Batch 2026-08-31: LoginServer GS command parser locals

- Chuẩn hóa locals parser frame và dispatcher command trong `SockClient.cs`.
- Audit length/header/offset/payload và wrapper; GS + LoginServer `Debug|x86` đều pass.

## Batch 2026-08-31: LoginServer hand-off dispatcher field naming

- Chuẩn hóa nhóm lớn các lần đọc field dispatcher sang `commandFields` trong luồng auth/broadcast/kick.
- Giữ alias nội bộ tạm thời cho nhánh chưa chuyển hết, không đổi literal command hoặc payload index; build hai phía pass.

## Batch 2026-08-31: LoginServer dispatcher loop indices

- Chuẩn hóa loop indices của nhánh PVP và server-list sang `fieldIndex`/`serverIndex`.
- Audit bounds, collision và thứ tự payload; GS + LoginServer `Debug|x86` pass.

## Batch 2026-08-31: LoginServer hand-off command fields

- Chuyển nhóm đọc field của nhánh thông báo/chuyển line sang `commandFields`.
- Audit payload index, fallback endpoint, account/session routing và wrapper; hai build `Debug|x86` pass.

## Batch 2026-08-31: LoginServer kick/disconnect command fields

- Chuẩn hóa đọc payload của các nhánh kick/disconnect sang `commandFields`.
- Audit ID positions, switch-state check, literal command và hành vi ngắt phiên; hai build pass.

## Batch 2026-08-31: LoginServer hand-off session branch fields

- Chuyển thêm field reads của nhánh `用户换线登陆` sang `commandFields`.
- Audit registry lock, fallback route, payload index và command literal; hai build `Debug|x86` pass.

## Batch 2026-08-31: LoginServer login/switch session fields

- Chuẩn hóa các field còn lại của `换线登陆` và `用户登陆` sang `commandFields`.
- Audit account/world/server/IP/username mapping, queue và payload order; hai build pass.

## Batch 2026-08-31: LoginServer session/logout message fields

- Chuẩn hóa field reads của logout, cấu hình server, message routing, offline và tra cứu nhân vật.
- Audit command literal, index cấu hình, session state và caller; GS + LoginServer `Debug|x86` pass.

## Batch 2026-08-31: LoginServer port/StartTV transport locals

- Chuẩn hóa locals tra cứu StartTV và đóng khung/gửi command.
- Audit operation code, port, header CC99, length và offset copy; hai build `Debug|x86` pass.

## Batch 2026-08-31: LoginServer close-session parameter naming

- Chuẩn hóa tham số close-session `connId` thành `connectionId`.
- Giữ nguyên native connection key, registry removal và wrapper Chinese; hai build pass.

## Batch 2026-08-31: GS auth dispatcher canonical fields

- Chuẩn hóa field reads dispatcher GS cho login/cấu hình/kick/shout sang `commandFields`.
- Audit mapping LS-GS, literal command và payload position; hai build `Debug|x86` pass.

## Batch 2026-08-31: GS broadcast/session dispatcher fields

- Chuẩn hóa thêm field reads dispatcher GS cho broadcast/chat/faction/session.
- Audit event literal, notice index, payload position và interoperability; hai build pass.

## Batch 2026-08-31: GS event/session dispatcher canonical fields

- Loại bỏ alias `array` khỏi dispatcher GS, chuẩn hóa reads sang `commandFields`.
- Audit event literal, payload index, session state và interoperability; hai build pass.

## Batch 2026-08-31: GS logout/kick session locals

- Chuẩn hóa local phiên bị kick từ `players` thành `targetPlayer`.
- Audit cleanup offline/cloud/bot, logout command và đồng bộ LoginServer; hai build pass.

## Batch 2026-08-31: GS player cleanup local naming

- Chuẩn hóa locals parser/kick thành `worldPlayer`, `namedPlayer`, `targetUserId`, `targetUserName`.
- Giữ nguyên lookup, VIP update, cleanup và logout sync; hai build pass.

## Batch 2026-08-31: GS duplicate-login dispatcher local

- Chuẩn hóa parse result server ID thành `duplicateServerId`.
- Giữ nguyên duplicate-session routing và mapping command LoginServer; hai build pass.

## Batch 2026-08-31: LoginServer packet opcode locals

- Chuẩn hóa locals `ProcessReceivedPacket` thành `receivedPacket`, `payloadLength`, `opcodeBytes`.
- Giữ nguyên opcode read, packet length, dispatch payload và protocol client; hai build pass.

## Batch 2026-08-31: LoginServer network address helper naming

- Chuẩn hóa tham số/local của `NetState.IpToInt` thành `remoteIp`/`addressSeparator`.
- Giữ nguyên IPv4 parsing, network byte order và connection registration; hai build pass.

## Batch 2026-08-31: GS frame transport parameter naming

- Chuẩn hóa tham số packet của `ProcessReceivedFrame`/`DispatchReceivedData` thành `packetData`/`packetLength`.
- Giữ nguyên CC99 header, offsets, length validation và command dispatch; hai build pass.

## Batch 2026-08-31: LoginServer session/config loop indices

- Chuẩn hóa loop indices cấu hình và database row thành `regionIndex`/`rowIndex`.
- Giữ nguyên config keys, SQL query/columns, thứ tự row và session initialization; hai build pass.

## Batch 2026-08-31: LoginServer node-address session setup

- Chuẩn hóa locals địa chỉ node và tham số `IpToInt` sang English.
- Giữ nguyên config keys, IPv4 conversion, byte layout và session initialization; hai build pass.

## Batch 2026-08-31: LoginServer framed-send parameter naming

- Chuẩn hóa tham số `SendFramedPacket` và wrapper gửi packet thành `payloadBytes`/`payloadLength`.
- Giữ nguyên header CC99, length, offset copy và native send; hai build pass.

## Batch 2026-08-31: GS hex transport loop naming

- Chuẩn hóa loop index chuyển hex thành byte sang `hexByteIndex`.
- Giữ nguyên padding, conversion và transport; hai build `Debug|x86` pass.

## Batch 2026-08-31: LoginServer dispatcher canonical payload fields

- Loại bỏ hoàn toàn alias `array` khỏi dispatcher; dùng thống nhất `commandFields`.
- Audit command literal, payload index, session route và message behavior; hai build pass.

## Batch 2026-08-31: LoginServer message model backing fields

- Chuẩn hóa các private backing fields của `LionRoarEntry` và `TxtClass` sang English.
- Giữ nguyên property public, Chinese compatibility wrapper, dữ liệu message và serialization shape.
- Audit collision/reference và build GS + LoginServer `Debug|x86` đều thành công.

## Batch 2026-08-31: GS ranking model state

- Scope: `GuildRanking` and `EventTopClass` private backing state.
- Renamed 19 backing identifiers to English without changing public property names or legacy Chinese wrappers.
- Required audit: residue, collision, wrapper direction, caller surface and paired GS/LoginServer build.

## Batch 2026-08-31: GS lottery and boss event state

- Renamed 20 private identifiers in lottery backing state and Nanlin Zhongli boss-event state.
- Preserved public/database-facing properties, event subscriptions, timer behavior and protected surfaces.

## Batch 2026-08-31: LoginServer server models and GS reroll rule state

- Renamed 22 private backing identifiers while preserving callers, public properties, types and DB mapping.
- Paired audit and builds completed; protocol/config/schema surfaces were excluded.

## Next batch: LoginServer gateway/session and GS event state

- Continue with private state only after caller and event-subscription mapping; retain Chinese wrappers and protected protocol surfaces.

## Batch 2026-08-31: LoginServer gateway frame/session locals

- Refactored 20+ internal identifiers in `WGHandler` and `ThreadParameter`.
- Audit caught and fixed two stale local references; paired builds then passed.

## Batch 2026-08-31: GS drop model and LoginServer BBD listener state

- Refactored 25 private identifiers across drop mapping and BBD listener state.
- Residue/collision/caller/type audit passed; paired builds passed with only legacy warnings.

## Batch 2026-08-31: LoginServer connection worker state

- Refactored 20+ internal connection/reconnect/send/broadcast identifiers.
- Verified callback direction, overloads, socket lifecycle and protected wire surfaces; paired builds passed.

## Batch 2026-08-31: GS NPC state backing fields

- Renamed 19 private `NpcClass` identifiers; retained public `templayer` after compiler protected-surface audit.
- GS/LoginServer paired builds passed; packet, DB and wrapper surfaces unchanged.

## Batch 2026-08-31: GS NPC death-reward locals

- Refactored internal names in quest drop, death notification and reward calculation methods.
- Caller/overload audit and paired builds passed; protected surfaces unchanged.

## Batch 2026-08-31: GS NPC attribute backing state

- Refactored 20 private backing identifiers for NPC attributes and lifecycle state.
- Compiler audit restored public `Max_xxjh_HP`/`FLD_SFYJ`; no external caller or protected surface was changed.

## Batch 2026-08-31: GS item-sale and item-attribute model state

- Refactored 22 private backing identifiers in item sale and attribute models.
- Residue/caller/type audit and paired GS/LoginServer builds passed; DB/protocol surfaces unchanged.

## Batch 2026-08-31: GS item/status backing state

- Refactored 20 private backing identifiers across item attribute and status models.
- Verified property callers, wrapper direction, packet shape and paired builds.

## Batch 2026-08-31: GS status-effect parameter normalization

- Normalized effect amount/player parameters in status implementations and wrappers.
- Substring audit restored protected identifiers; paired builds passed.

## Batch 2026-08-31: LoginServer socket/session state

- Refactored internal socket/session identifiers across three LoginServer transport classes.
- Residue, caller, overload and protected protocol audit passed; paired builds passed.

## Batch 2026-08-31: GS PVP and boss-siege lifecycle state

- Refactored 20 private timer/player/event-state identifiers.
- Substring audit caught and fixed one `PlayerB`/`CalculatePlayerBetResult` collision; paired builds passed.

## Batch 2026-08-31: GS instance map/NPC helper methods

- Renamed six private instance map/NPC lookup methods with Vietnamese comments immediately above each method.
- Caller mapping and paired builds passed; no public wrapper or protected surface changed.

## Batch 2026-08-31: LoginServer session model state

- Refactored private session/account/connection state in `KillClass` and `playerS`.
- Wrapper direction, property callers and paired builds verified; hand-off/protocol surfaces unchanged.

## Batch 2026-08-31: LoginServer World configuration/session backing state

- Refactored 25 private backing identifiers in `World.cs`.
- Verified config-key preservation, callers, types and paired builds; no protocol value changed.

## Batch 2026-08-31: paired configuration backing state

- Refactored 20 private configuration backing identifiers across LoginServer and GS.
- Residue/collision/caller/type audit and paired builds passed; keys and protocol values unchanged.

## Batch 2026-08-31: GS drop API parameter normalization

- Normalized `leve`, `play`, `MID`, `NID` internal parameters across drop methods.
- Caller/overload audit and paired builds passed; protocol and DB surfaces unchanged.

## Batch 2026-08-31: GS faction-event lifecycle state

- Refactored 20+ internal identifiers in `EventClass`.
- Verified wrapper direction, timer/event references, local collisions and paired builds; protected surfaces unchanged.

## Batch 2026-08-31: GS inter-server broadcast locals

- Chuẩn hóa locals English trong 8 luồng broadcast liên server/client.
- Audit wrapper direction, substring collision, notice index/style và protected protocol strings.
- GS và LoginServer `Debug|x86` build thành công.

## Batch 2026-08-31: GS world lifecycle helpers

- Rename eight private world timer and offline-play helpers with Vietnamese business comments.
- Preserve timer intervals and callback wiring; paired build passed.

## Batch 2026-08-31: GS dungeon instance state

- Rename the private party and instance-monster state in both dungeon implementations.
- Preserve party APIs, monster/map data and protocol surfaces; paired build required.

## Batch 2026-08-31: GS wedding movement helper

- Keep the English implementation as the execution path and retain the Chinese compatibility wrapper.
- Audit wrapper direction and paired builds before continuing.

## Batch 2026-08-31: GS wedding ceremony state

- Rename private ceremony state and timer backing fields with exact caller mapping.
- Preserve venue literals, public accessors and event timing; paired build passed.

## Batch 2026-08-31: GS party core parameter bridge

- Introduce English parameter names for core party operations while preserving legacy aliases and wrappers.
- Audit parameter types/callers and paired builds before the next party batch.

## Batch 2026-08-31: GS party member variable alignment

- Align add-member internal variables with the English core method contract.
- Verify callers and paired builds; leave Chinese API names unchanged.

## Batch 2026-08-31: GS party removal variable alignment

- Align the party-removal core variables with the English method contract.
- Audit residue and caller mapping; paired builds passed after one missed caller was corrected.

## Batch 2026-08-31: GS party leadership and bonus variables

- Migrate leadership-transfer and Fangtian bonus locals while retaining Chinese wrapper entry points.
- Audit residue, wrapper direction, status keys and paired builds.

## Batch 2026-08-31: GS party bonus local normalization

- Normalize Taiji and special party-bonus locals using exact method scope.
- Audit status-key literals, thresholds, wrappers and paired builds.

## LoginServer session audit 2026-08-31

- Compared English login/session implementations with Chinese public compatibility surfaces.
- Defer packet-handler renames until full payload/caller mapping is complete; preserve protocol contract.

## Batch 2026-08-31: GS party canonical backing state

- Make offline-member and validation-counter English fields canonical while retaining Chinese compatibility accessors.
- Verify accessor direction and paired builds before migrating remaining party callers.

## Batch 2026-08-31: GS party lifecycle caller migration

- Migrate disposal and automatic offline-member validation callers to canonical English state.
- Audit packet constants/offsets, Chinese notification calls and paired builds.

## Batch 2026-08-31: GS party timer local normalization

- Normalize member and gift-status locals in the automatic party timer.
- Audit status ID, packet payload/offsets and paired builds.

## Batch 2026-08-31: GS secondary party timer locals

- Normalize stale-member locals in secondary timer cleanup and disconnect cleanup.
- Audit member ID removal and paired builds.

## Audit 2026-08-31: LoginServer SockClient hand-off

- Keep existing English frame/session handlers as canonical implementation.
- Do not rename Chinese wire commands; continue with private non-protocol state only.

## Batch 2026-08-31: GS pet/wedding backing state

- Rename seven private PlayersBes backing fields while preserving public accessors and types.
- Audit getter/setter pairs, caller residue and paired builds.

## Batch 2026-08-31: GS equipment backing state

- Rename ten equipment and necklace backing fields through their accessor pairs.
- Audit residue and preserve public property contracts; paired builds passed.

## Batch 2026-08-31: GS equipment combat backing state

- Rename eleven equipment combat/stat backing fields through getter/setter pairs.
- Audit old-name residue, types and public property compatibility; paired builds passed.

## Batch 2026-08-31: GS equipment Chi backing state

- Rename the twelve indexed equipment Chi backing fields through their getter/setter pairs.
- Audit index mapping, types and public property compatibility; paired builds passed.

## Batch 2026-08-31: GS HP/MP experience backing fields

- Rename the next HP/MP/experience/reduction declarations while retaining existing legacy accessors.
- Audit duplicate aliases, getter/setter types and paired builds.

## Batch 2026-08-31: GS ascension skill backing bridge

- Introduce English canonical fields for fifteen ascension skill effects with legacy accessors preserved.
- Audit skill index/value mapping, duplicate names and paired builds.

## Batch 2026-08-31: GS ascension skill backing bridge II

- Continue canonicalizing fifteen tiered ascension skill backing fields.
- Preserve legacy accessors and audit duplicate names, value mapping and paired builds.

## Batch 2026-08-31: GS ascension skill backing bridge III

- Continue canonicalizing fifteen tiered ascension skill backing fields.
- Preserve legacy accessors and verify value mapping, duplicate names and paired builds.

## Batch 2026-08-31: GS ascension skill backing bridge IV

- Continue canonicalizing fifteen remaining ascension skill backing fields.
- Preserve legacy accessors and audit value mapping, duplicate names and paired builds.

## Batch 2026-08-31: GS ascension tier 5/stat backing bridge

- Canonicalize thirteen remaining tier-5 effect and equipment-stat backing fields.
- Preserve legacy accessors and audit value/type mapping and paired builds.

## Batch 2026-08-31: GS remaining ascension/stat bridge

- Canonicalize thirteen remaining tier-5 effect and equipment-stat backing fields.
- Preserve legacy accessors and verify value/type mapping and paired builds.

## Batch 2026-08-31: GS character/equipment effect bridge

- Canonicalize eleven character/equipment effect backing fields through English fields.
- Preserve legacy accessors and audit numeric types, getter/setter direction and paired builds.

## Batch 2026-08-31: GS HP/MP experience backing bridge

- Introduce English canonical backing fields for HP/MP/experience and reduction values.
- Retain private Chinese accessors as compatibility bridges and verify paired builds.

## Batch 2026-08-31: GS equipment display helper normalization

## Batch 2026-08-31: GS dungeon and recharge helper bridge

## Batch 2026-08-31: GS item utility helper bridge

## Batch 2026-08-31: GS DB wrapper parameter normalization

- Normalize 20+ Chinese parameter identifiers in DB transaction wrappers and notification delivery.
- Keep method names as compatibility surfaces and preserve SQL, email literals and database mappings.

- Normalize five private item attribute and NPC lookup helpers to English canonical names.
- Audit caller direction and retain one-way Chinese compatibility wrappers without altering generated codes or payload data.

- Normalize six private map/monster and cumulative-recharge lookup helpers to English implementations.
- Keep one-way Chinese compatibility wrappers and preserve all reward/map behavior.

- Normalize five private equipment enhancement, soul, evolution and attribute text helpers in `PlayersBes`.
- Keep client-facing Chinese text and packet data unchanged; audit callers and parsing offsets.

## Audit 2026-08-31: LoginServer World auth/session hand-off alignment

- Cross-checked `World.cs` English implementations and Chinese compatibility surfaces for login, logout, player/server lookup, kick, disconnect and server-switch flows.
- No unsafe public rename was applied: remaining Chinese symbols are wrappers or protected protocol/reflection surfaces. The English implementations remain canonical for internal logic.

## Mapping 2026-08-31: GS personal-shop packet boundary

- Mapped dispatch opcodes `6402`, `7179`, `7181`, `7194` and `7195` and their handler offsets before any rename.
- Protected request offsets `10`, `11`, `13`, `14`, `22`, `29`, `31`, response opcodes `793`, `2588`, `3100`, `3868`, `12316`, `50200`, `6428`, `5660`, and all packet write ordering.
- Next code batch may rename only private methods/semantic locals after direct-caller and overload audit; it must not alter packet values or protected fields.

## Runtime fix 2026-08-31: GS startup resource manifest

- Corrected SDK resource naming for `Form1.resx` in the GS project so the WinForms startup path resolves `xxjhServer.Form1.resources`.
- Removed the unsupported net461 preserialized-resource configuration; no gameplay or protocol code changed.
- Rebuilt x86 Debug and confirmed the GS process stayed alive during a six-second startup smoke test.

## Runtime fix 2026-08-31: corrupted SQL keyword restoration

- Restored malformed SQL keywords across the GS source (`FxOM`, `WHExE`, `OxDEx`) to `FROM`, `WHERE`, `ORDER` respectively.
- This is a syntax restoration required for runtime startup; SQL/schema identifiers and query semantics were not redesigned.
- Rebuilt the canonical `Debug|AnyCPU` output and confirmed the GS process remained alive for eight seconds.

## Runtime fix 2026-08-31: corrupted SQL identifier restoration

- Restored malformed legacy SQL identifiers by comparison with the clean GS reference source; no new names were invented and no schema was changed.
- Verified the canonical GS executable rebuilt and stayed alive after startup.

- Restored the three verified web-shop object names to the existing `RXJH_WEB_SHOP_*` database objects.

## Project-wide corruption audit 2026-08-31

- Compared all C# identifiers in GS and LoginServer with the clean V24 China reference, targeting tokens where `x` replaced `R/r`.
- Restored 154 uniquely matched GS tokens across DB helpers, packet readers, tools, missions, rewards, web shop, player state and configuration keys; compatibility aliases with collisions remain wrappers.
- LoginServer had no matching corruption candidates. GS and LoginServer canonical `Debug|AnyCPU` builds passed; GS startup passed the previous config markers `560`, `750`, `800` and `900` without a new error entry.
- Packet opcodes, payload offsets, Lua exports and intentional legacy resource alias `xWSXB` were preserved.

- LoginServer log surface now uses a read-only selectable `RichTextBox` with colored messages, `Ctrl+C`, `Ctrl+A`, and Vietnamese copy/select-all context actions; socket/protocol behavior is unchanged.

## UI translation batch 2026-08-31

- Translated visible Vietnamese UI labels in LoginServer and GS administration/tool forms, including account administration, IP lists, announcements, item tools, CDK, parties, rename and merge tools.
- Changed only quoted UI text assignments; Chinese identifiers, compatibility APIs, logs, SQL/schema names, protocol commands, packet payload/opcodes and Lua exports were not changed.
- Build verification: LoginServer and GS `Debug|AnyCPU` succeeded at the canonical `bin\Debug\net461` outputs. The translation pass uses value-only replacements and an explicit `R/r -> x` audit.
- Follow-up UI sweep: translated additional literal UI and dialog strings across GM, item, NPC, network, movement, event, CDK and LoginServer tool forms; data and protocol expressions were excluded.
