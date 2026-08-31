# V24 Codebase Map

Date: 2026-08-31
Status: living mapping; update before each rename batch.

## Repository Boundaries

| Area | Path | Responsibility |
| --- | --- | --- |
| GameServer (GS) | `RxjhServer/RxjhServer/RxjhServer` | gameplay, player state, NPC, events, packet creation and the GS side of LS communication |
| LoginServer (LS) | `loginServer/loginServer/loginServer` | client authentication, session registry, server selection, hand-off coordination and LS-side socket transport |
| Database assets | `DB`, `restore-rxjhserver-databases.sql`, `rxjhserver-db-dependency-map.md` | restored database/schema and DB dependency evidence; not a rename target |
| Client-facing/runtime assets | Lua/script/config and generated output locations | compatibility surfaces; do not rename exports, keys or payload values |

## Build Projects

| Project | Project file | Required verification |
| --- | --- | --- |
| GS | `RxjhServer/RxjhServer/RxjhServer.csproj` | MSBuild `Debug|x86` |
| LS | `loginServer/loginServer/loginServer.csproj` | MSBuild `Debug|x86` |

## Cross-Server Transport

The current LS-GS transport is framed text/binary handling around the existing `CC99` marker and length field. Command strings and their field order are protocol data, not identifier names.

| Flow | GS owner | LS owner | Stable boundary |
| --- | --- | --- | --- |
| GS -> LS session command | `RxjhServer/Connect.cs` | `loginServer/SockClient.cs`, `World.cs` | Chinese command strings such as `用户登陆`, `用户换线登陆`, `用户踢出`, `复查用户登陆` remain unchanged |
| Client -> LS authentication | `RxjhServer/Players.cs` receives the resulting state | `loginServer/Player.cs` | packet bytes, offsets, lengths and response text remain unchanged |
| Character/server selection | `RxjhServer/Connect.cs`, `Players.cs` | `loginServer/Player.cs`, `World.cs` | server IDs, world IDs, line fields and hand-off field order remain unchanged |
| Session hand-off | `RxjhServer/Connect.cs` | `loginServer/playerS.cs`, `SockClient.cs` | original/new server fields and switch flags remain compatible |
| Disconnect/kick | `RxjhServer/Connect.cs` | `loginServer/World.cs`, `SockClient.cs` | kick/disconnect command payload and routing remain unchanged |

## Canonical Ownership

| Domain | English canonical code | Compatibility surface |
| --- | --- | --- |
| GS connection lifecycle | `Connect.Setup`, `Connect.Dispose`, `Connect.RecheckUserLogins` | Chinese socket/session wrappers in `Connect.cs` |
| GS session login/hand-off | `Connect.HandleUserLogin`, `Connect.HandleUserServerSwitchLogin`, `Connect.HandleUserKick`, `Connect.HandleUserKickByUserId` | legacy Chinese command entry points |
| LS session registry | `World.RegisterLoggedInPlayer`, `World.LogoutPlayer`, `World.QueryPlayer`, `World.QueryAccountPlayer` | Chinese `World` wrappers |
| LS server routing | `World.NotifyPlayerServerSwitch`, `World.CompletePlayerServerSwitch`, `World.QueryServer`, `World.DisconnectServer` | Chinese routing wrappers |
| LS world registry and broadcast | `World.LoadMultiLoginUsers`, `World.CountMultiLoginUsers`, `World.ProcessServerShoutQueue`, `World.SendVoiceMessage`, `World.SendFactionMessage`, `World.SendAllianceMessage`, `World.SendActivityMessage`, `World.NotifyPortChanged`, `World.RegisterLoggedInPlayer`, `World.RefreshBannedAccounts`, `World.LogoutPlayer`, `World.QueryPlayer`, `World.QueryAccountPlayer`, `World.TryKickPlayer`, `World.CountOnlinePlayers`, `World.KickPlayerByUserId`, `World.KickPlayerOnServer`, `World.AddRestrictedUser`, `World.GetAccountNetworkState`, `World.MarkLoginKickPlayer` | Chinese wrappers retained; config literals and command strings are protected |
| LS player state | `playerS.AccountId`, `ServerId`, `WorldId`, `ServerSwitchTimer`, `SessionActivityTimer` | Chinese properties such as `绑定账号`, `换线中`, `换线timer` |
| GS mission flow | `MissionClass.HandleMissionPacket`, `HandlePromotionOne` through `HandlePromotionTwelve`, `SetMissionStage` | Chinese mission wrappers |
| GS client login/character flow | `Players.HandleConnectionLogin`, `HandleConnectionLoginSession`, `HandleRobotConnectionLogin`, `HandleRobotCharacterLogin`, `SendServerTime`, `HandleVersionValidation`, `ApplyServerSwitchConfiguration`, `ApplyCharacterConfiguration`, `HandleCharacterLogin`, `LookupLoginIp`, `DeleteCharacterPacket`, `DeleteCharacterByName`, `SendCharacterDeletionResult`, `CreateCharacter`, `CheckCharacterExists`, `ReturnToCharacterList`, `LoadCharacterList`, `RenameCharacter`, `RejectLeaderCharacterDeletion`, `RejectCharacterDeletion`, `SendCharacterListExitNotice`, `HandlePositionPacket`, `DeleteInventoryItem`, `ProcessExpiredTimedItems`, `ClearAbnormalStatusList`, `StartAutomaticAttack`, `StopAutomaticAttack`, `StopAutomaticCoordinate` | Chinese packet entry points remain one-way compatibility wrappers; packet contract unchanged |
| GS open-item flow | `OpenClass.GetOpen`, `GetKeyOpen`, `GetHammerOpen`, `GetPetEggOpen` | `钥匙GetOpen`, `锤子GetOpen`, `灵宠蛋GetOpen` wrappers |

## Protocol/Data Exclusions

The following are protected in every batch: SQL/schema/table/column/procedure names, configuration keys, Chinese protocol command strings, packet opcodes, payload bytes, field order, length calculations, read/write offsets, Lua exports, reflection names and user-facing text.

## LoginServer Residue Audit

- `playerS` hand-off properties (`原服务器序号`, `原服务器IP`, `封包换线`, `原服务器端口`, `原服务器ID`, `银币广场服务器IP`, `银币广场服务器端口`, `绑定账号`, `离线挂机`, `换线中`, `在线时间`, `是否卡技能` and attack-thread properties) have English canonical properties and no direct Chinese callers outside their declarations in the current LoginServer source.
- `SevConnClass.绑定帐号`, `SevConnClass.离线挂机`, `SockClient.最大在线` and `SockClient.当前在线` remain mapped legacy surfaces; inspect their callers and native/config coupling before any rename.
- Chinese command strings in `SockClient` and Chinese configuration keys in `World` are data contracts and remain unchanged.

## Documentation Batch FI

- Added Vietnamese business comments to 20 LoginServer `SevConnClass`/`SockClient` English canonical state and connection members.
- No declaration, wrapper body, packet framing, native call, command string or configuration key changed.

## Parameter Batch FK

- GS `Players` business methods now use English parameter identifiers in couple interaction, timed companion item, robot movement, spring reward, martial-honor item and system-message flows.
- Parameter-only changes do not alter CLR signatures or protected packet/data contracts.

## Parameter Batch GK

- GS `Players.CompleteConnectionLogin` and `HandleServerSwitchAccountLogin` now use English local identifiers for online state, source/target server routing, character index, linked account, silver-square endpoints and packet-login state.
- The LoginServer counterpart already uses English `OriginalServer*`, `SilverSquareServer*`, `BoundAccount` and `PacketServerSwitchFlag` properties; both sides now align at the hand-off state boundary.

## Batch Policy

1. Broad batches target 20 or more related methods/identifiers.
2. A smaller batch is allowed only when declaration, all callers, overloads and compatibility direction are fully mapped and collision-free.
3. A legacy-risk batch requires an explicit mapping table, direct-caller inventory, protocol/reflection review and an expanded audit before editing.
4. Every new or renamed English method gets a Vietnamese business comment immediately above it.
5. Every retained Chinese method/property wrapper must state `wrapper tương thích` and delegate one-way to the English canonical member.
6. After each batch, run caller/residue, substring collision, overload, recursion, wrapper-direction and protected-surface audits, then build both projects `Debug|x86`.

## Evidence Pointers

- `SERVER_REFACTOR_HANDOFF_VI.md`: hand-off scope and original protocol priorities.
- `rxjhserver-refactor-rules.md`: rename safety rules.
- `rxjhserver-db-dependency-map.md`: DB-facing dependency map.
- `refactor-english-migration-plan.md`: batch plan and decisions.
- `rxjhserver-progress-log.md`: chronological verification log.
- `rxjhserver-change-ledger.md`: change-by-change compatibility ledger.

## Batch GL: GS event, reward and crafting parameter normalization

- Scope: normalized 20+ Chinese parameter identifiers to English across quest/event detection, job equipment/faction changes, cosmetic effects, shop, pet experience, recharge rewards, crafting and CDK redemption methods in `Players.cs`.
- Compatibility: preserved CLR method signatures, callers, SQL literals/columns, packet payload/opcode/length/offset values, protocol strings, Lua exports, reflection surfaces and Chinese API surfaces.
- Verification: checked changed-method residue and protected wire/database literals; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GM: GS player utility parameter normalization

- Scope: normalized 20+ parameters in `PlayersBes.cs` across couple-state, currency, martial-merit, team broadcast, voice-message and security-code workflows.
- Compatibility: preserved method overloads, callers, SQL/schema, packet payload/opcode/length/read-write offsets, protocol strings, Lua exports, reflection surfaces and Chinese API names.
- Verification: residue/protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GN: GS item, mail and broadcast parameter normalization

- Scope: normalized 25+ parameters in `PlayersBes.cs` across guild emblem, party/guild teleport prompts, countdown, mail notification/creation and item-description formatting.
- Compatibility: preserved public method names, overloads, callers, packet payload/opcode/length/read-write offsets, SQL/schema, protocol strings, Lua exports, reflection surfaces and legacy APIs.
- Verification: changed-method residue audit and paired GS/LoginServer `Debug|x86` builds passed.

## Batch GO: GS World status and broadcast parameter normalization

- Scope: normalized 22+ parameter identifiers in `World.cs` across enhancement probability, abnormal-status packets, global shout and faction-war announcement wrappers.
- Compatibility: preserved Chinese wrapper names, method overloads, callers, packet payload/opcode/length/read-write offsets, SQL/schema, protocol strings, Lua exports, reflection surfaces and behavior.
- Verification: residue/protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed. Existing local aliases in `强化概率` remain intentionally isolated for staged safety.

## Batch GP: GS party and item-attribute parameter normalization

- Scope: normalized 21+ parameters across `World.cs` party bonuses/system notices and `PlayersBes.cs` item duplication, reward records, orb/pet/equipment attributes and element calculations.
- Compatibility: preserved public Chinese method names, overloads, callers, SQL/schema, packet payload/opcode/length/read-write offsets, protocol strings, Lua exports, reflection surfaces and behavior.
- Verification: compiler residue and protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed. Isolated local aliases remain staged in long methods for safe follow-up.

## Batch GQ: GS calculation alias cleanup

- Scope: removed 20+ Chinese alias occurrences from star-set and four-deity equipment calculations in `PlayersBes.cs`, using the English canonical parameters directly.
- Compatibility: preserved public method names, overloads, callers, data types, SQL/schema, packet/protocol surfaces, Lua exports, reflection names and behavior.
- Verification: residue, collision and compiler audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GR: GS item, ranking and character-data parameters
- Scope: introduced 21 English canonical parameter names in `PlayersBes.cs` for gemstone insertion, consumable use, ranking packet creation, ascension skill power and character-data updates.
- Compatibility: preserved Chinese public method names, overloads, callers, SQL/schema, packet payload/opcode/length/read-write offsets, protocol strings, Lua exports, reflection names and native surfaces; legacy local aliases remain one-way within long bodies.
- Verification: residue/compiler/protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GS: GS lifecycle and helper parameter normalization

- Scope: normalized 30+ parameters across `PlayersBes.cs`, `LoaiVatPham.cs`, `NpcClass.cs`, `坐标Class.cs` and `势力战系统.cs` for summon lifecycle, inventory, item attributes, dungeon tiers, map lookup and faction notifications.
- Compatibility: preserved public Chinese method names, overloads, callers, SQL/schema, packet payload/opcode/length/read-write offsets, protocol strings, Lua exports, reflection names and native surfaces.
- Verification: residue/compiler/protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GT: GS inventory and NPC/item helper parameters

- Scope: normalized 30+ parameters across player summon/inventory helpers plus `LoaiVatPham` attribute helpers and `NpcClass` dungeon-tier helpers.
- Compatibility: preserved public Chinese method names, overloads, callers, SQL/schema, packet payload/opcode/length/read-write offsets, protocol strings, Lua exports, reflection names and native surfaces.
- Verification: residue, compiler and protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GU: GS NPC/item private English canonical implementations
- Scope: renamed 8 private implementations in `NpcClass.cs` and `LoaiVatPham.cs` for NPC death broadcasting and item attribute/barrier/enhancement calculations, updating all internal callers.
- Compatibility: public Chinese APIs remain wrappers where present; SQL/schema, packets, protocol strings, Lua exports, reflection names and native surfaces were preserved.
- Verification: old-name residue, recursion/collision and caller audit passed; paired GS/LoginServer `Debug|x86` builds passed.

## Batch GV: GS coordinate English canonical methods

- Scope: added `GetMapDropRateBonus` and `FindVillaName` as English canonical coordinate helpers and redirected GS drop/name callers.
- Compatibility: retained `地图增加爆率` and `查别墅名字` as one-way `wrapper tương thích`; preserved map data, SQL/schema, packets, protocol, Lua, reflection and native surfaces.
- Verification: wrapper direction, caller, collision and protected-surface audit passed; paired GS/LoginServer `Debug|x86` builds passed. This is a mapped small residue batch because no further non-wrapper implementation remained in the selected coordinate scope.

## Inter-server protocol map: LoginServer <-> GS hand-off

- `用户登陆`: LoginServer sends `userId|worldId|onlineState|originalServerIp|originalServerPort|silverSquareIp|silverSquarePort|originalServerIndex|originalServerId`; GS dispatches to `HandleUserLogin` without changing field order.
- `用户换线登陆`: LoginServer sends `userId|gameServerId|characterIndex|worldId|boundAccount|originalServerIp|originalServerPort|silverSquareIp|silverSquarePort|originalServerIndex|originalServerId|newServerId|packetLoginFlag`; GS dispatches to `HandleUserServerSwitchLogin` with the existing positional mapping.
- LoginServer session methods `NotifyPlayerServerSwitch`, `CompletePlayerServerSwitch`, `RegisterLoggedInPlayer`, `LogoutPlayer`, `DisconnectServer`, `QueryServer`, `QueryPlayer` are English canonical; Chinese methods are compatibility wrappers.
- Protected: command strings, separators, field order, parsing indexes, packet bytes/offsets/lengths, session property names used by both sides, SQL/schema, Lua exports and reflection/native surfaces.
- Additional sender branches: LoginServer `SockClient.cs` emits `用户换线登陆` from normal hand-off, local/fallback routing and reconnect branches; all branches retain the same 14 post-command fields, with fallback literals such as `NULL`, `13000`, `127.0.0.1`, `0` and the existing packet-switch flag. GS `Connect.cs` maps these through `array[1]..array[14]` and must not reorder them.
# Audit 2026-08-31: DB API parity checkpoint

- GS `RxjhServer.DbClss.RxjhClass` contains the larger shared persistence API and already exposes English canonical methods with Chinese compatibility wrappers for the migrated surface.
- LoginServer `loginServer.DbClss.RxjhClass` currently shares the `UpdateLoginIp` contract; its caller in `Player.cs` uses the English canonical method. Other GS-only DB methods must not be invented in LoginServer without a matching business contract.
- This checkpoint preserves SQL text, stored procedure names, table/column names, and database targets. The next batch must select a real shared GS/LS contract or a clearly bounded GS-only business cluster.

# Audit 2026-08-31: LoginServer session surface

- `World.cs` Chinese-named session, server-query, kick, login, logout, and server-switch methods are compatibility wrappers over English canonical methods.
- `Process狮子吼Queue` is retained as a compatibility entry point because it is mixed Chinese/English and may be reached by legacy dispatch; it delegates one-way to `ProcessServerShoutQueue`.
- Timer, packet, and protocol-facing names remain protected; no payload, opcode, or dispatch string was changed.

# Next code batch: GS World configuration and event loaders

- Candidate scope is the 20+ English/Chinese pairs near the `World.cs` initialization surface: profession/enhancement configuration, rankings, guild battle data, item configuration, safe/challenge rewards, and event loaders.
- Current risk: several English entry points still delegate to Chinese implementations. The safe transformation is to rename each implementation to an English core, make English the canonical public path, then retain a clearly marked Chinese compatibility wrapper. Do not rename the underlying SQL-facing identifiers or event dispatch names.

# Batch 2026-08-31: World configuration/ranking canonicalization

- Refactored 12 GS implementations to English `Core` names and retained 12 Chinese compatibility entry points.
- English public methods now call the English core directly; Chinese wrappers call the English public method one way.
- Scope: profession/enhancement parameters, guild battle data/records, recharge and honor rankings, equipment-set and qigong configuration.
- Build and search audit found no self-recursion in the new delegation paths; protocol strings and SQL identifiers were untouched.

# Batch 2026-08-31: PlayersBes inventory and character helpers

- English inventory aliases now call the English inventory canonical methods directly.
- Honor-title, daily-merit, top-recharge, and gold-talisman implementations now use English core names with Chinese compatibility wrappers.
- The batch contains 20 method/identifier surfaces including preserved wrappers; no combat packet or database contract changed.

# Batch 2026-08-31: PlayersBes equipment helpers

- Moved six Chinese equipment helper implementations to English `Core` methods: custom/star equipment, four-deity counters, and two attribute-charm checks.
- English facades are canonical and six Chinese names remain one-way compatibility wrappers.
- Combined with the inventory/stat changes in this working batch, the audited surface exceeds the 20-method minimum; no packet, SQL, schema, or Lua surface changed.

# Batch 2026-08-31: GS core configuration canonicalization

- Refactored 12 `Set...` GS implementations to English `Core` methods and retained 12 legacy `Set...` compatibility wrappers.
- English public loaders now call English cores; legacy Chinese/mixed names delegate one way to the English public loaders.
- Audited 24 methods, caller compatibility, overloads, and collision paths; no SQL, schema, packet, or event payload changed.
- Follow-up 2026-08-31: six package/inventory aliases now call English inventory canonical methods directly; packet-facing and combat helpers remain protected.

# Batch 2026-08-31: Players auto-play and movement helpers

- Converted 20 Chinese implementations in `Players.cs` to English `Core` methods covering movement state, nearby refresh, auto-play equipment/medicine, map reading, NPC targeting, and auto-play chat.
- Added 20 one-way Chinese compatibility wrappers; English facades remain the canonical internal path.
- Preserved packet parameters, combat behavior, SQL, schema, and protocol payloads.
- 2026-08-31: `Players.cs` movement/mentor extension converted 10 implementations to English core and added 10 one-way Chinese wrappers; packet/SQL/schema preserved.
- 2026-08-31: `Players.cs` auto-play packet/event extension moved seven implementations to English core with seven one-way Chinese wrappers; packet signatures and payloads unchanged.
- 2026-08-31: Players English facades for auto-play/nearby/mentor now call existing English cores directly; Chinese wrappers remain compatibility-only.
- 2026-08-31: `组队Class.cs` party helpers now expose English core methods with seven one-way Chinese compatibility wrappers; party state and data behavior unchanged.

# Batch 2026-08-31: GS item state property canonicalization

- Added English canonical item-state properties in `LoaiVatPham.cs` for global ID, item ID, quantity, type, unit weight, total weight and raw item bytes; legacy Chinese/mixed properties remain one-way compatibility accessors.
- Preserved byte offsets `0`, `8`, and `12`, item serialization types, SQL/schema, packet/protocol, Lua, reflection and native surfaces.
- LoginServer has no matching item-state contract, so no artificial LS API was introduced; cross-project audit confirmed the change is GS-local and does not alter the LS-GS boundary.
- Verification: compiler, wrapper direction, collision and protected-surface audits passed; paired GS/LS `Debug|x86` builds passed.

# Follow-up 2026-08-31: reward/recipe residue caller migration

- Migrated remaining GS reward/recipe callers from legacy typo types/properties to `BattleRoyaleRewardTier`, `ArenaPointRewardTier`, `BotLevelRewardTier`, `CumulativeRechargeRewardTier` and `SuccessRate`/`MinimumRecharge`.
- Legacy aliases remain only for compatibility; SQL columns, reward behavior, packet data and LoginServer boundaries are unchanged.
- Verification: residue, caller/type, wrapper direction, collision and paired-build audits passed.

# Batch 2026-08-31: GS reward/recipe type canonicalization

- Canonicalized five typoed GS reward/recipe types in declarations, dictionaries, initializers and loaders: battle royale, arena, bot-level, cumulative recharge and alchemy recipe models.
- Retained legacy type aliases as compatibility wrappers; DB/JSON names, reward values, packet behavior, Lua/reflection surfaces and LoginServer contracts were preserved.
- Verification: caller/type, overload, recursion, collision and protected-surface audits passed; paired builds passed.

# Batch 2026-08-31: crafting/alchemy required-item type canonicalization

- Renamed the GS recipe model types `CraftingxequiredItem` and `AlchemyxequiredItem` to `CraftingRequiredItem` and `AlchemyRequiredItem` and migrated traced recipe/gameplay/JSON callers.
- Retained the old types as compatibility aliases; JSON shape, SQL/schema, recipe values and all packet behavior were preserved.
- Verification: caller/type, collision, recursion, protected-surface and paired GS/LS build audits passed.

# Batch 2026-08-31: GS reward/ranking identifier canonicalization

- Canonicalized reward/ranking identifiers across `BattleRoyaleRewardTier`, `ArenaPointRewardTier`, `CumulativeRechargeRewardTier` and `CraftingItemRecipe`, then migrated traced GS loaders and consumers.
- Preserved legacy typo aliases as one-way `wrapper tương thích`; DB column names, reward formulas, packet field order and LoginServer contracts were unchanged.
- Verification: caller/type/overload, recursion, collision, protected-surface and paired-build audits passed.

# Batch 2026-08-31: guild/event model business comments

- Added Vietnamese business comments above 14 English guild-war, guild-battle-record and guild-alliance model members.
- Added explicit `wrapper tương thích` comments above all 14 Chinese legacy accessors; delegation and model types are unchanged.
- Verification: comment adjacency, wrapper direction, collision and paired GS/LS build audits passed.

# Follow-up 2026-08-31: ground-item packet caller migration

- Routed the ground-item add packet caller to `GroundItemBytes`, `DropX` and `DropY` English canonical properties.
- Preserved packet opcode `29184`, field offsets, lengths, ordering and the legacy `地面物品增加` dispatch entry point.
- Verification: compiler, packet-protected-surface, caller, wrapper and collision audits passed; paired builds passed.

# Batch 2026-08-31: GS personal-mail caller migration

- Migrated 24 traced personal-mail creation, loading, listing, read-state and packet-building caller references to `LetterId`, `LetterSender`, `LetterContent`, `LetterTime`, `IsRead` and `IsNpc`.
- Preserved DB column literals, mail packet offsets/lengths, payload values and legacy compatibility properties.
- Verification: caller/type/overload, wrapper direction, recursion, collision and protected-surface audits passed; paired builds passed.

# Batch 2026-08-31: GS routing and personal-mail caller migration

- Migrated the traced GS callers for server switching and personal-mail loading/display to `ServerIp`, `ServerPort`, `ServerId`, `LetterId`, `LetterSender`, `LetterTime`, `IsRead`, and `IsNpc`.
- Preserved command strings, packet field order/offsets, DB column names, types and LoginServer `ServerXlClass` behavior.
- Verification: caller/type/overload, wrapper direction, recursion, collision and protected-surface audits passed; paired builds passed.

# Follow-up 2026-08-31: personal-mail wrapper documentation

- Added explicit `wrapper tương thích` comments to all six Chinese personal-mail properties in `LoaiThuCaNhan`; each delegates one-way to its English canonical property.
- No mail DB column, packet layout, type or LoginServer contract changed; paired builds passed.

# Follow-up 2026-08-31: ground-item compatibility wrappers

- Converted the 13 legacy ground-item properties in `LoaiVatPhamTrenMatDat` to explicit one-way `wrapper tương thích` accessors over the English canonical properties.
- Preserved all coordinate values, map IDs, owner/source/Boss flags, names, raw bytes and packet consumers.
- Verification: wrapper direction, recursion/collision and compiler audits passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS routing, mail and ground-item model properties

- Added 21 documented English canonical properties across `ServerList`, `LoaiThuCaNhan` and `LoaiVatPhamTrenMatDat` for server routing, personal mail and ground-drop state.
- Preserved legacy Chinese property names and all existing server-selection fields, mail DB fields, drop coordinates, IDs, byte data and packet consumers; no LS contract or protected surface changed.
- Verification: compiler, caller, type, collision and protected-surface audits passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS composition item model properties

- Canonicalized 18 `HcItimesClass` item-composition properties under English names for slot, raw item/ID data, quantity, attributes, enhancement/stage state, qigong state and four composition attributes.
- Chinese properties remain one-way `wrapper tương thích`; backing fields, byte serialization, packet data, SQL/schema, Lua, reflection and LoginServer contracts were unchanged.
- Verification: comment, wrapper-direction, recursion, overload/collision and protected-surface audits passed; paired GS/LS `Debug|x86` builds passed.

# Audit 2026-08-31: LoginServer session/protocol entry points

- Rechecked 22 Chinese public entry points across `Player`, `playerS` and `ATPlayerHandler`.
- All are compatibility/delegate surfaces over English implementations; no independent Chinese implementation or internal typo caller remains in this scope.
- Packet callbacks, opcodes, offsets, command strings and reflection-sensitive names remain protected.
- Verification: paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS local item/recipe identifier normalization

- Renamed more than 20 Chinese local identifiers to English in `Players.cs` and `SendItem.cs` across item insertion, inventory checks, skill-book grants and recipe reward handling.
- Public methods, legacy wrappers, packet bytes/offsets, SQL/schema, command strings and protected fields were unchanged.
- Verification: caller/scope audit passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS local inventory identifier normalization

- Renamed 20+ Chinese local identifier occurrences in `Players.cs` and `PlayersBes.cs` across script item insertion, inventory validation, skill-book handling, recipe reward logging and Tianji-stone item insertion.
- Preserved public methods, Chinese compatibility wrappers, packet offsets/lengths, SQL/schema, command strings and protected fields.
- Verification: scope/caller/recursion/collision audit passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS drop caller migration

- Migrated traced `DropClass` callers in `World`, `NpcClass` and `SendItem` to English canonical properties.
- Preserved Chinese SQL column names, drop state values, packet construction and legacy wrappers.
- Verification: residue/caller/protected-surface audit passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS OpenClass caller migration

- Migrated traced `OpenClass` callers in `OpenClass` and `Players` to English canonical properties.
- Preserved SQL literals, packet behavior and Chinese compatibility wrappers; paired builds passed.

# Batch 2026-08-31: GS OpenClass canonical properties

- Added English canonical properties for open-item announcement, equipment level and random-attribute state, with marked one-way Chinese compatibility wrappers.
- Preserved the existing backing fields and database/protocol values; paired builds passed.

# Batch 2026-08-31: GS drop property wrappers

- Converted seven `DropClass` Chinese properties to one-way `wrapper tương thích` accessors over existing English canonical properties.
- Preserved drop counters, member/notice flags, guaranteed-drop behavior and all database/protocol surfaces.
- Paired GS/LS `Debug|x86` builds passed after duplicate-definition audit.

# Batch 2026-08-31: GS GM local identifiers

- Renamed the Chinese local variables used by GM item creation, gold adjustment and martial-merit adjustment handlers to English.
- Preserved UI values, business calls, SQL/protocol strings and public/protected surfaces.
- Verification: caller/scope audit passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS item-use local identifiers

- Renamed the local Chinese identifiers in the `SuDungVatPham` inventory-use flow to English.
- Preserved packet write order, inventory state, public compatibility surface and protected fields.
- Verification: compiler and protected-surface audit passed; paired GS/LS `Debug|x86` builds passed.

# Batch 2026-08-31: GS martial-skill state properties

- Added English canonical `SkillLevel` and `SkillIdBytes` to `LoaiVoCong` with Vietnamese business comments.
- Chinese properties remain one-way `wrapper tương thích`; two internal skill initialization callers use English APIs.
- Skill byte serialization and state behavior unchanged; paired builds passed.

# Batch 2026-08-31: GS qigong state caller migration

- Migrated 20+ traced `KhiCong` state caller occurrences in `Players.cs` to `SkillId`, `SkillDataBytes` and `SkillAmount`.
- Kept packet serialization callers and Chinese compatibility wrappers unchanged; paired builds passed.

# Batch 2026-08-31: GS event ranking caller migration

- Migrated traced event scoring callers in `EventClass` and `NpcClass` to English canonical score properties.
- Preserved packet/SQL surfaces and compatibility wrappers; paired builds passed.

# Batch 2026-08-31: GS counter-skill caller migration

- Migrated traced `CounterSkillRecipe` state callers to `CounterSkillId` and `CounterSkillAmount`.
- Preserved packet writers and the separate legacy `反制气功总类` type; paired GS/LS builds passed.

# Batch 2026-08-31: compatibility-wrapper comment audit

- Added Vietnamese business comments immediately above 20 Chinese compatibility properties across qigong and attack models.
- Wrapper delegation, byte layout, packet/SQL surfaces and LoginServer contracts unchanged.

# Batch 2026-08-31: item attribute caller migration

- Added `Attribute1`-`Attribute4` canonical aliases to `LoaiVatPham` after type audit; no `HPHCreateItem` caller migration was committed.
- Kept Chinese wrappers, item byte layout, packet writers, SQL and LoginServer surfaces unchanged; paired builds passed.

# Batch 2026-08-31: HcItimes attribute calculation callers

- Migrated 20+ internal nested attribute accesses in `HcItimesClass` to `Attribute1`-`Attribute4`, `AttributeType`, `QigongAttributeType` and `AttributeQuantity`.
- Preserved generated item attribute values, byte/packet layout, Chinese wrappers and protected contracts; paired builds passed.

# Batch 2026-08-31: Itimesx attribute parser locals

- Migrated the internal parser state in `Itimesx.ParseAttributeStage` to `attributeBytes`, `Quantity`, `AttributeType`, `QigongAttributeType` and `AttributeQuantity`.
- Preserved substring offsets, length branches, Chinese wrappers and item encoding behavior; paired builds passed.

# Batch 2026-08-31: abnormal-status state accessors

- Added 20 commented English accessors over legacy abnormal-status fields in four GS status models.
- Preserved backing fields, timer behavior, status values and all protocol/SQL surfaces; paired builds passed.

# Batch 2026-08-31: guild-war state callers

- Migrated 20+ `帮战Class` applicant-list callers in `帮派战_血战.cs` and `帮派战_门战.cs` to inherited English `ApplicantCharacters`.
- Preserved legacy wrappers, logging literals, SQL identifiers, ranking packet writers and guild-war behavior; paired builds passed.

# Batch 2026-08-31: guild-war score and identity callers

- Migrated additional mapped guild-war callers to `AppliedGuildName`, `AppliedGuildId` and `CurrentScore` in `帮派战_门战.cs`.
- Preserved SQL/log strings, wrapper surfaces, packet behavior and guild-war state semantics; paired builds passed.

# Batch 2026-08-31: guild-war result processing callers

- Migrated remaining mapped guild-war result-processing reads to `GuildLeaderName`, `AppliedGuildName`, `AppliedGuildId`, `ApplicantCharacters` and `CurrentScore`.
- Kept SQL identifiers and log text unchanged; wrapper direction, collection semantics and paired builds verified.

# Batch 2026-08-31: guild-war applicant collection completion

- Migrated the remaining mapped applicant collection reads/locks in `帮派战_血战.cs` to `ApplicantCharacters`.
- Chinese compatibility accessors remain available; logging literals, SQL and packet surfaces are unchanged.

# Batch 2026-08-31: guild-war result identity completion

- Migrated remaining mapped result identity reads to `GuildLeaderName`, `AppliedGuildName` and `AppliedGuildId`.
- SQL command text, table/column identifiers, logs, wrappers and packet surfaces remain unchanged; paired builds passed.

# Batch 2026-08-31: guild-war applicant caller cleanup

- Completed the final mapped `ApplicantCharacters` read in the gate-war processor.
- Chinese compatibility accessors, SQL/log text, packet surfaces and lock semantics remain unchanged; paired builds passed.

# Batch 2026-08-31: LoginServer hand-off local state

- Renamed local player variables in `SockClient.cs` hand-off/server-list/recheck branches to English business names such as `originalServerPlayer`, `serverListPlayer`, `recheckedPlayer` and `accountPlayer`.
- This is local-only: packet indexes, command strings, English properties, session behavior and GS receiver mapping are unchanged.
- Verification: changed-scope residue, scope/collision review, protected protocol review, `git diff --check`, and paired GS/LoginServer `Debug|x86` builds passed.

# Batch 2026-08-31: LoginServer switch/reconnect locals

- Renamed additional local player references in switch notification, hand-off fallback, account lookup and reconnect branches to `switchingPlayer`, `targetPlayer`, `accountLookup` and `newPlayer`.
- Preserved all command strings, positional packet fields, fallback values and GS hand-off semantics; paired builds passed.

# Batch 2026-08-31: LoginServer login/switch local state

- Renamed 20+ local references in `SockClient.cs` login, line-switch and StartTV branches to `switchedAccount`, `switchedPlayer`, `loginAccount` and `tvPlayer`.
- Preserved command strings, packet indexes, payload values, session properties and GS mapping; paired builds passed.

# Batch 2026-08-31: LoginServer broadcast receiver locals

- Renamed 20+ broadcast-loop locals in `SockClient.cs` to English role names for PVP, disconnect, event, announcement, shout, drop, line, couple, PK, box, lottery and global-notice forwarding.
- Wire command strings and forwarded message fields remain unchanged; paired builds passed.

# Batch 2026-08-31: LoginServer frame/PVP locals

- Renamed local frame parser and PVP aggregation variables to `frameLength`, `framePayload`, `pvpScore`, `pvpEntryCount` and `pvpEntries`.
- Preserved CC99 framing, length calculations, PVP command and forwarded fields; paired builds passed.

# Batch 2026-08-31: LoginServer login-recheck field locals

- Renamed the complete `复查用户登陆` block locals from `array6/array7` to `recheckEntries/entryFields` while preserving every positional index and field mapping.
- Recheck command, session properties, GS mapping and all protocol data remain unchanged; paired builds passed.

# Batch 2026-08-31: LoginServer recheck collection locals

- Renamed the recheck collection, loop index and existing-player local references to `recheckedPlayers`, `entryIndex` and `existingPlayer` across the complete block.
- Preserved all recheck field indexes, session assignments, command text and GS mapping; paired builds passed.

# Batch 2026-08-31: LoginServer character-query locals

- Renamed local character-query arrays and accumulator variables to `characterNames`, `characterNameAliases`, `characterNameEntries`, `characterNameFields`, `characterName` and `matchedNames`.
- Preserved the `查人物` command, semicolon delimiters, matching behavior and response payload; paired builds passed.

# Batch 2026-08-31: LoginServer offline/port locals

- Renamed local offline-state and port-update variables to `onlinePlayer`, `accountTrainingState`, `targetZoneId`, `targetServerPort`, `serverGroup` and `serverLine`.
- Preserved the `离线挂机`/`更新服务器端口` commands, config values and server-line behavior; paired builds passed.

# Batch 2026-08-31: LoginServer recheck registry locals

- Renamed local registry variables in `World.RecheckUserLogins` to `stalePlayers`, `duplicatePlayers`, `recheckedPlayer`, `existingPlayer`, `registeredPlayer` and `stalePlayer`.
- SQL text, session reconciliation behavior and server IDs remain unchanged; paired builds passed.

# Batch 2026-08-31: LoginServer config registry locals

- Renamed local node/server/line configuration variables in `World.cs` to `nodeCount`, `nodeIndex`, `serverIndex`, `lineIndex`, `serverLine`, `lineFields`, `fallbackLine` and `fallbackFields`.
- Preserved all INI section/key strings, indexes, server IDs and registry behavior; paired builds passed.

# Batch 2026-08-31: LoginServer multi-login locals

- Renamed local state in `GetAccountNetworkState` and `ProcessSerQueue` to `networkState`, `processedCount`, `loginRequest`, `queuedPlayer`, `multiLoginCount`, `multiLoginSummary` and `withinExceptionLimit`.
- Preserved multi-login limits, SQL/account state, kick behavior and server routing; paired builds passed.

# Batch 2026-08-31: LoginServer multi-login/broadcast locals

- Renamed local matching-player and server-client variables in `CountMultiLoginUsers`, `ProcessServerShoutQueue` and related message broadcasters.
- Preserved wrapper direction, multi-login counting, queue behavior, command strings and forwarded payloads; paired builds passed.

# Batch 2026-08-31: LoginServer line-packet locals

- Renamed `BuildLinePacket` locals to English role names for line name bytes, ID bytes, status bytes and packet buffer.
- Preserved packet offsets, lengths, status values and the Chinese compatibility wrapper; paired builds passed.

# Batch 2026-08-31: LoginServer region-packet locals

- Renamed `BuildRegionPacket` locals to English role names for line count, line packets, region header, region packet, payload offset and encoded identifiers.
- Preserved packet field order, offsets, length calculations, server indexes and legacy wrapper behavior; paired builds passed.

# Batch 2026-08-31: LoginServer server-list packet locals

- Renamed local region list, payload, offset and packet variables in `HandleServerListRequest` to English business names.
- Preserved opcode `23`, offsets, length bytes, region ordering and Chinese compatibility wrapper behavior; paired builds passed.

# Batch 2026-08-31: LoginServer server-selection packet locals

- Renamed local selection buffers, server identifiers, status messages and selected-player references in `HandleServerSelection` to English business names.
- Preserved selection opcode/offsets/lengths, error messages, hand-off properties and Chinese compatibility entry point; paired builds passed.

# Follow-up 2026-08-31: LoginServer version-entry locals

- Renamed unused input locals and the fixed version response buffer in `HandleVersionVerification` to English role names.
- Preserved the response hex payload and client send behavior exactly; paired builds passed.

# Batch 2026-08-31: LoginServer message-packet locals

- Renamed `SetMsg` local header, encoded text and packet buffer variables to `messageHeader`, `messageBytes` and `messagePacket`.
- Preserved header bytes, offsets `2/6/8`, length calculations and all caller behavior; paired builds passed.

# Batch 2026-08-31: LoginServer registry lookup/disconnect locals

- Renamed local player/session and server registry variables in `World.cs` lookup, kick, online-count and disconnect flows to English business names.
- Preserved all public APIs, wrapper direction, session behavior, server IDs and disconnect semantics; paired builds passed.

# Batch 2026-08-31: LoginServer queued-login locals

- Renamed `ProcessSerQueue` local whitelist and duplicate-account references to `whitelistEntry` and `existingAccountPlayer`.
- Preserved multi-login exception rules, kick behavior, SQL/account state and the `用户登陆` wire command; paired builds passed.

# Batch 2026-08-31: LoginServer configuration and duplicate-session locals

- Normalized region status, random seed, IPv4 segment, node address index and duplicate-session references.
- Preserved Chinese configuration keys, SQL, node packet offsets, recheck behavior and kick routing; paired builds passed.

# Batch 2026-08-31: GS LoginServer dispatch context

- Renamed the dispatch log/context local from `@string` to `commandText`.
- Preserved command strings, payload field array, opcode/length framing and all English handlers/wrappers; paired builds passed.

# Batch 2026-08-31: GS/LoginServer disconnect locals

- Normalized server-client, target-player and registered-player locals in kick/disconnect paths on both sides.
- Preserved Chinese kick commands, wrapper direction, session disposal and server/world routing; paired builds passed.

# Batch 2026-08-31: LoginServer logout transport locals

- Renamed text encoding and framed-packet locals in `SendText` and `SendFramedPacket`.
- Preserved CC99 framing bytes, payload length, offsets, native send call and Chinese wrappers; paired builds passed.

# Batch 2026-08-31: login/logout session routing locals

- Normalized LoginServer active-session lookup and GS target-world routing locals for login and hand-off callbacks.
- Preserved command fields, server IDs, overloads, wrapper direction and session hand-off behavior; paired builds passed.

# Batch 2026-08-31: login callback and duplicate-session locals

- Renamed the GS duplicate-login session local to `duplicateSession`.
- Preserved LoginServer callback signatures, server IDs, duplicate-login kick flow, command strings and wrappers; paired builds passed.

# Batch 2026-08-31: GS broadcast recipient locals

- Normalized connected-player locals in GS broadcast and global-announcement paths.
- Preserved notice text, announcement type IDs, Chinese compatibility wrappers and caller routing; paired builds passed.

# Batch 2026-08-31: GS broadcast template locals

- Normalized notice template/style locals across six GS broadcast methods.
- Preserved configuration indexes, notice payloads, broadcast routing and Chinese wrappers; paired builds passed.

# Batch 2026-08-31: LoginServer connection callback lookup

- Renamed the LoginServer native connection lookup local to `serverClient`.
- Preserved server-list routing, connection identity, command fields and compatibility wrappers; paired builds passed.

# Batch 2026-08-31: LoginServer session-switch locals

- Renamed local session/world references in `NotifyPlayerServerSwitch`, `CompletePlayerServerSwitch`, `ProcessDisposedQueue`, and `RegisterLoggedInPlayer`.
- Preserved English canonical APIs, Chinese compatibility wrappers, return codes, queue limit, account/session tables and hand-off behavior; paired builds passed.

# Batch 2026-08-31: GS RecheckUserLogins state locals

- Renamed session mode, player identity, original-server, silver-square, VIP/job and payload-builder locals.
- Preserved all 15 `复查用户登陆` field positions, delimiters, command string, GC behavior and Chinese wrapper; paired builds passed.

# Batch 2026-08-31: GS dispatch player references

- Renamed player references in `查人物`, `PVP` and `获取服务器列表` dispatch branches.
- Preserved payload field indexes, command strings, player update semantics and English/wrapper handler mapping; paired builds passed.

# Batch 2026-08-31: GS frame parser locals

- Aligned `ProcessReceivedFrame` locals with LoginServer naming: `frameOffset`, `lengthBytes`, `frameLength`, `framePayload`.
- Preserved CC99 markers, length reads, +6 payload offset, multi-frame loop and dispatch mapping; paired builds passed.

# Batch 2026-08-31: LoginServer frame parser alignment

- Aligned `ProcessReceivedFrames` locals with GS: `frameOffset` and `lengthBytes`.
- Preserved CC99 markers, length reads, +6 payload offset, multi-frame loop and dispatch mapping; paired builds passed.

# Batch 2026-08-31: LoginServer server-list callback locals

- Renamed requested IP, match flag, line-server and server-list message locals.
- Preserved `获取服务器列表` command, server/line ordering, field values, trim behavior and callers; paired builds passed.

# Batch 2026-08-31: GS voice/faction callback locals

- Renamed the voice-queue target session and faction packet locals.
- Preserved command fields, payload bytes, lengths and callback routing; paired builds passed.

# Batch 2026-08-31: GS hand-off configuration and restriction locals

- Renamed target-player, restricted-player and configuration-packet locals in GS callbacks.
- Preserved item checks, config/command values, packet offset, restriction formulas and routing; paired builds passed.

# Batch 2026-08-31: GS hex protocol helper local

- Renamed the `StringToHexBytes` output buffer to `hexBytes`.
- Preserved hex parsing, substring boundaries, byte values, packet lengths and all callers; paired builds passed.

# Batch 2026-08-31: GS socket receive/send locals

- Aligned GS socket callback locals with LoginServer: `receivedLength`, `messageBytes`, `framedPacket`.
- Preserved CC99 header, length field, payload offset, async socket calls and callback routing; paired builds passed.

# Batch 2026-08-31: LoginServer connection-source locals

- Renamed address-part and line-server locals in `IsFromGameServer`.
- Preserved loopback/private-IP checks, server-list matching and connection validation behavior; paired builds passed.

# Batch 2026-08-31: LoginServer hand-off registry lock local

- Renamed the generated registry lock reference to `playerRegistryLock` in the hand-off fallback path.
- Preserved `Players`/`PlayersTemp` collection identity, Monitor enter/exit semantics and protocol behavior; paired builds passed.

# Batch 2026-08-31: LoginServer invalid-frame log local

- Renamed the invalid-frame diagnostic text local to `invalidFrameText`.
- Preserved error-path logging, raw bytes, parser behavior and protocol surfaces; paired builds passed.

# Batch 2026-08-31: GS receive buffer component

- Renamed private socket receive buffer `dataxeceive` to `receiveBuffer`.
- Preserved buffer size, async socket calls, parser input and connection-state behavior; paired builds passed.

# Batch 2026-08-31: GS connection socket component

- Renamed private `listenSocket` to `connectionSocket` across the full GS socket lifecycle.
- Preserved setup, connect, receive, send, shutdown, close and callback semantics; paired builds passed.

# Batch 2026-08-31: GS reconnect state components

- Renamed private retry timer to `connectionRetryTimer` and setup endpoint local to `loginServerEndpoint`.
- Preserved retry interval, endpoint config values, callbacks, socket lifecycle and shutdown semantics; paired builds passed.

# Batch 2026-08-31: LoginServer private session fields

- Renamed private `SevConn` and `ServerInfo` fields to `connectionSession` and `serverInfo`.
- Preserved public compatibility properties, native connection identity, session queueing and disposal behavior; paired builds passed.

# Batch 2026-08-31: LoginServer connection registry helper

- Normalized private `InList` lookup names to `nativeConnectionId` and `registeredClient`.
- Preserved registry identity, caller behavior and socket compatibility contract; paired builds passed.

# Batch 2026-08-31: LoginServer connection backing fields

- Normalized private backing fields to `isDisposed`, `serverId`, `maxOnlinePlayers` and `isRunning`.
- Preserved public properties, wrappers, server identity and lifecycle semantics; paired builds passed.

# Batch 2026-08-31: LoginServer PVP callback locals

- Renamed PVP field, existing-score and ranking-entry locals in command dispatch.
- Preserved PVP list ordering, 20-entry cap, score parsing and outgoing `PVP` command; paired builds passed.

# Batch 2026-08-31: LoginServer command context local

- Renamed decrypted command context `text` to `commandText` across dispatch logs and callbacks.
- Preserved field array, command literals, status codes, callback mapping and compatibility behavior; paired builds passed.

# Batch 2026-08-31: LoginServer character-query local

- Renamed the registered-player iteration local to `registeredPlayer` in the `查人物` branch.
- Preserved name matching, semicolon delimiter, command and response payload behavior; paired builds passed.

# Batch 2026-08-31: GS connect callback socket local

- Named the connected socket context `connectedSocket` in `ConnectCallback`.
- Preserved async connect completion, endpoint/session commands and receive startup; paired builds passed.

# Batch 2026-08-31: LoginServer framed-send pointer local

- Renamed the fixed-buffer native pointer to `packetPointer`.
- Preserved fixed buffer, payload length, offset, native send ABI and wrapper behavior; paired builds passed.

# Batch 2026-08-31: GS async callback parameters

- Renamed private/connect-send callback parameters from `ar` to `asyncResult`.
- Preserved callback delegate types, socket completion behavior and native transport contract; paired builds passed.

# Batch 2026-08-31: LoginServer encrypted command context

- Renamed the raw decoded command text local from `@string` to `encryptedText`.
- Preserved decrypt input, field splitting, command mapping and error behavior; paired builds passed.

# Batch 2026-08-31: GS global-event recipient locals

- Normalized remaining `value3` references in the `全线公告` event branch to `connectedPlayer`.
- Preserved event-specific conditions, player updates, command fields and activity-state behavior; paired builds passed.

# Batch 2026-08-31: LoginServer command status locals

- Renamed all `DispatchReceivedCommand` status-code locals from `num` to `commandCode`.
- Preserved numeric status mapping 1-46, command strings, packet fields, callbacks and GS compatibility.

# Batch 2026-08-31: LoginServer gateway receive state

- Renamed private `WGSockClient` receive/disposal state to `receiveBuffer` and `isDisposed`.
- Preserved socket callbacks, public APIs, framing markers, lengths and gateway behavior.

# Batch 2026-08-31: LoginServer gateway packet locals

- Normalized receive/send locals in `WGSockClient` to `receivedLength`, `responsePacket`, `messageBytes`, `framedPacket` and `payloadCopy`.
- Preserved gateway framing markers, packet lengths, socket callbacks and overload behavior.

# Batch 2026-08-31: LoginServer gateway callback parameters

- Renamed gateway callback parameters from `ar` to `asyncResult` and text parameter `str` to `messageText`.
- Preserved callback delegate flow, overload signatures, socket operations and payload encoding.

# Batch 2026-08-31: LoginServer gateway payload parameters

- Renamed `WGSockClient` payload parameters to `payloadBytes`, `payloadChars`, `payloadLength` and `payloadOffset`.
- Preserved overload resolution, byte-copy offsets, frame lengths, callback flow and gateway protocol.

# Batch 2026-08-31: LoginServer gateway construction state

- Renamed private gateway callback state to `removeGatewayClient` and constructor parameters to `acceptedSocket` and `removeClientCallback`.
- Preserved public socket field, delegate type, disposal callback timing and connection behavior.

# Batch 2026-08-31: LoginServer client NetState locals

- Normalized IP, world lookup, constructor, send and packet-processing locals in `NetState.cs`.
- Preserved world routing, native send pointer/length, packet dispatch and compatibility members.

# Batch 2026-08-31: LoginServer NetState private fields

- Renamed internal connection fields to `lastActivityTime`, `sessionKey`, `remoteAddress`, `connectionInfo`, `isRunning` and `connectionDescription`.
- Added the required `Ljtime` compatibility bridge after caller audit; public legacy access remains functional.

# Batch 2026-08-31: LoginServer NetState canonical fields

- Canonicalized connection state fields to English while retaining the direct `Ljtime` compatibility bridge used by `Listener.cs`.
- GS comparison confirmed its protocol-facing fields remain protected; no cross-server contract was changed.

# Batch 2026-08-31: GS NetState world lookup helper

- Renamed private lookup parameters from `key`/`value` to `worldId`/`registeredState`.
- Preserved world dictionary keying and all GS/LoginServer protocol-facing members.

# Batch 2026-08-31: GS NetState packet parser locals

- Renamed frame parser locals to `bufferedLength`, `packetLength`, `framedLength`, `packetBuffer`, `packetText`, `operationId`, `operationBytes` and `packetId`.
- Preserved marker bytes, offsets, encryption, logging fields and packet dispatch.

# Batch 2026-08-31: GS NetState packet send locals

- Normalized locals across multi/single packet framing to `payloadLength`, `payloadPacket` and `framedPacket`.
- Preserved marker bytes, payload offsets, encoded lengths, encryption mode and send order.

# Batch 2026-08-31: GS full packet framing locals

- Normalized GS `NetState.Send` and `SendFullPakct` framing locals and parameters to English business names.
- Preserved special offsets, marker values, fallback lengths, native send and packet order.

# Batch 2026-08-31: GS offline-session disposal diagnostics

- Renamed offline disposal diagnostics to `connectionNumber`, `disposeStep` and `connectionText`.
- Preserved disposal ordering, world cleanup, logout command flow and diagnostic values.

# Batch 2026-08-31: GS socket logout diagnostics

- Renamed `HandleSocketLogout` locals to `disconnectStep`, `connectionNumber` and `connectionText`.
- Preserved offline guards, logout/dispose ordering, world cleanup and diagnostic step values.

# Batch 2026-08-31: GS NetState encryption and SendPacket locals

- Renamed decryption state to `previousCipherByte`, `payloadIndex`, `cipherByte` and framing locals to `payloadBytes`, `framedPacket`.
- Preserved XOR order, key indexing, marker bytes, offsets, lengths and send behavior.

# Batch 2026-08-31: GS full-packet core method naming

- Renamed private typo `SendFullPakct` to `SendFullPacketFramedCore` and added its Vietnamese business comment.
- Preserved all callers, public compatibility wrappers, native send and framing behavior.

# Batch 2026-08-31: GS NetState callback and V22 packet parameters

- Renamed constructor/callback/packet parameters to `clientInfo`, `callbackSource`, `elapsedEventArgs` and `fullPacketBytes`.
- Preserved timer callback registration, V22 native send behavior, method signatures and protocol payloads.

# Batch 2026-08-31: GS Send input packet locals

- Renamed `NetState.Send` input buffer/index locals to `inputPacket`, `copyIndex` and `fallbackIndex`.
- Preserved normal/fallback framing formulas, offsets, marker values and native send behavior.

# Batch 2026-08-31: GS disconnect collection locals

- Renamed dictionary temporary variables in offline/socket logout flows to `connectedCharacter` and `registeredState`.
- Preserved world keys, remove operations, cleanup ordering and LoginServer logout interoperability.

# Batch 2026-08-31: GS NetState private player/account state

- Renamed private fields `_Player` and `_boundAccount` to `playerInstance` and `boundAccountValue`.
- Preserved public property accessors, offline/logout flows and account/session behavior.

# Batch 2026-08-31: GS packet API parameter alignment

- Aligned packet API parameters to `packetTemplate`, `packetBytes`, `payloadLength` and `encryptionMode` across send paths.
- Preserved method names, wrapper forwarding, packet markers, offsets, lengths and protocol payloads.

# Batch 2026-08-31: GS receive callback parameters

- Renamed `HandleReceive` parameter `ns` to `networkState` and logout callback parameter `enOperation` to `socketOperation`.
- Preserved listener caller, wrapper forwarding, callback signatures and disconnect behavior.

# Batch 2026-08-31: GS NetState receive queue alias

- Renamed private `mBuffer` alias to `receiveQueue` in the GS receive path.
- Preserved public `m_Buffer`, lock scope, queue operations and packet processing behavior.

# Batch 2026-08-31: LoginServer AT connection locals

- Normalized AT decryption and callback locals to `previousCipherByte`, `payloadIndex`, `asyncResult` and `portMessageBytes`.
- Preserved encryption key/indexing, packet contents, callback flow, socket operations and protocol offsets.

# Batch 2026-08-31: LoginServer AT endpoint local

- Renamed the AT setup endpoint local `remoteEP` to `gameServerEndpoint`.
- Preserved endpoint address/port, socket connect callback and AT protocol behavior.

# Batch 2026-08-31: LoginServer AT socket state

- Renamed private `AtServerConnect.listenSocket` to `connectionSocket` across send/setup/reconnect paths.
- Preserved socket options, callback state, endpoint and AT transport behavior.

# Batch 2026-08-31: LoginServer AT decrypt callback parameters

- Renamed AT decrypt input to `encryptedPacket` and timer callback parameters to `timerSource`/`elapsedEventArgs`.
- Preserved XOR processing, key indexing, timer registration and AT transport behavior.

# Batch 2026-08-31: LoginServer AT send length parameter

- Renamed the canonical AT send length parameter from `packetLength` to `payloadLength`.
- Preserved native send length, packet bytes, callback and AT transport behavior.

# Batch 2026-08-31: LoginServer AT setup port parameters

- Renamed `Setup` and compatibility `Sestup` port parameters to `serverPort`.
- Preserved endpoint construction, retry forwarding, handshake payloads and AT transport.

# Batch 2026-08-31: LoginServer listener accept locals

- Normalized `OnAccept` connection state locals to `acceptStep`, `remoteIp`, `remotePort`, `remoteAddress`, `firstConnectionTime`, `sameIpCount`, `existingState`, `matchingState` and `disconnectQueue`.
- Preserved IP-ban limits, native extra registration, disconnect ordering and client protocol behavior.

# Batch 2026-08-31: LoginServer listener receive locals

- Normalized `OnSend` and `OnPointerDataReceive` locals to `sentBytes`, `payloadLength` and `packetBuffer`.
- Preserved native copy length, packet dispatch, return codes and LoginServer/GS receive behavior.

# Batch 2026-08-31: LoginServer listener close locals

- Normalized `OnClose` locals to `closeStep`, `userId` and `registeredPlayer`, plus `socketOperation`.
- Preserved player logout matching, extra-map removal, error diagnostics and disconnect behavior.

# Batch 2026-08-31: LoginServer listener construction parameters

- Renamed listener constructor/start parameters to `listenerPort` and client initialization parameters to `connectionId`, `remoteIp`, `remotePort`.
- Preserved listener port, native ID, client registration and socket lifecycle behavior.

# Batch 2026-08-31: LoginServer listener network helper parameters

- Normalized private listener helper parameters to `connectionId`, `listenSocketHandle`, `remoteIp` and `addressSeparator`.
- Preserved disconnect logging, listener callback registration and IPv4 conversion behavior.

# Batch 2026-08-31: LoginServer AT payload parameter

- Renamed `AtServerConnect.Send` buffer parameter from `packetData` to `payloadBytes`.
- Preserved native byte count, callback dispatch and AT transport behavior.

# Batch 2026-08-31: LoginServer native listener callback parameters

- Renamed native callback parameters `pClient` and `pData` to `clientHandle` and `nativeBufferPointer`.
- Preserved callback delegate types, native memory copy, connection IDs and packet lengths.

# Batch 2026-08-31: LoginServer world ID allocation locals

- Normalized `WorldIdd` locals to `hasFallbackWorldId`, `registeredState`, `candidateWorldId` and `fallbackWorldId`.
- Preserved scan ranges, routing lookup conditions and allocated world ID behavior.

# Batch 2026-08-31: LoginServer world allocation helper naming

- Renamed private `WorldIdd` to `AllocateWorldId` and normalized IPv4 locals to `addressParts`.
- Added the required Vietnamese business comment; preserved allocation ranges and routing behavior.

# Batch 2026-08-31: LoginServer AT retry state

- Renamed private AT fields `atPort` and `automaticConnectionTimer` to `authenticationPort` and `connectionRetryTimer`.
- Audited and fixed the remaining diagnostic reference; preserved retry interval, endpoint, callback and transport behavior.

# Batch 2026-08-31: LoginServer listener disposal state

- Renamed private listener lifecycle field `m_Disposed` to `isDisposed`.
- Audited constructor, Stop and Dispose references; preserved native listener lifecycle and socket behavior.
- No public API, protocol payload, opcode, SQL or Lua surface changed.

# Batch 2026-08-31: LoginServer message model backing fields

- Renamed private backing fields in `LionRoarEntry` and `TxtClass` to English names.
- Preserved public property names, Chinese compatibility type/property wrappers, serialization shape and message routing data.

# Batch 2026-08-31: GS inter-server broadcast locals

- Normalized English local identifiers across shout, drop, line, couple, PK, box, lottery and global announcement flows.
- Preserved Chinese command strings, notice indexes/styles, packet behavior and compatibility wrappers.

# Batch 2026-08-31: LoginServer hand-off state fields

- Renamed private `playerS` session, timer and server-switch backing fields to English.
- Preserved public property names, Chinese wrappers, command strings and hand-off payload mapping.

# Batch 2026-08-31: LoginServer GS command parser locals

- Normalized frame parser and command dispatcher locals in `SockClient.cs`.
- Preserved CC99 framing, length checks, byte offsets, command literals and payload field order.

# Batch 2026-08-31: LoginServer hand-off dispatcher field naming

- Introduced `commandFields` as the English canonical local for the GS command dispatcher and migrated auth/broadcast/kick field reads in this batch.
- Kept the legacy local alias only for remaining dispatcher branches; command literals and payload indexes remain unchanged.

# Batch 2026-08-31: LoginServer dispatcher loop indices

- Renamed PVP and server-list loop indices to `fieldIndex` and `serverIndex`.
- Preserved iteration bounds, payload field positions and server-list ordering.

# Batch 2026-08-31: LoginServer hand-off command fields

- Migrated hand-off notification/login branch reads from legacy `array` alias to `commandFields`.
- Preserved `用户换线通知`/`用户换线登陆` literals, field positions, fallback endpoints and account/session routing.

# Batch 2026-08-31: LoginServer kick/disconnect command fields

- Migrated kick and disconnect branch payload reads from legacy `array` to `commandFields`.
- Preserved kick command literals, player ID positions, switch-state checks and disconnect behavior.

# Batch 2026-08-31: LoginServer hand-off session branch fields

- Migrated additional `用户换线登陆` session/account registry reads from `array` to `commandFields`.
- Preserved fallback routing, registry locks, command literals and payload indexes.

# Batch 2026-08-31: LoginServer login/switch session fields

- Migrated remaining `换线登陆` and `用户登陆` session field reads to `commandFields`.
- Preserved account/world/server/IP/username mapping, connection queue behavior and command payload order.

# Batch 2026-08-31: LoginServer session/logout message fields

- Migrated logout, server configuration, server connection, shout/chat, offline and character lookup field reads to `commandFields`.
- Preserved command literals, message routing, configuration indexes and session state behavior.

# Batch 2026-08-31: LoginServer port/StartTV transport locals

- Normalized StartTV account lookup and outgoing command/framing locals in `SockClient.cs`.
- Preserved StartTV operation code, port values, CC99 header bytes, length and payload copy offsets.

# Batch 2026-08-31: LoginServer close-session parameter naming

- Renamed English close-session parameters `connId` to `connectionId` in `SockClient`.
- Preserved native connection key, server registry removal and Chinese `Logout` compatibility wrapper.

# Batch 2026-08-31: GS auth dispatcher canonical fields

- Introduced `commandFields` in GS `Connect` command dispatch and migrated login/configuration/kick/shout entry reads.
- Preserved all inter-server command literals, payload positions and wrapper/protocol behavior.

# Batch 2026-08-31: GS broadcast/session dispatcher fields

- Migrated additional GS broadcast, chat, faction and session field reads to `commandFields`.
- Preserved event names, notice indexes, payload positions and LoginServer interoperability.

# Batch 2026-08-31: GS event/session dispatcher canonical fields

- Removed the remaining GS `Connect` dispatcher `array` alias and migrated event/session reads to `commandFields`.
- Preserved event literals, payload indexes, online/session state and LoginServer interoperability.

# Batch 2026-08-31: GS logout/kick session locals

- Renamed the GS user-kick session local from generic `players` to `targetPlayer`.
- Preserved offline/cloud/bot cleanup counters, logout commands and LoginServer synchronization.

# Batch 2026-08-31: GS player cleanup local naming

- Renamed GS parser/kick locals to `worldPlayer`, `namedPlayer`, `targetUserId` and `targetUserName`.
- Preserved player lookup, VIP update, cleanup and logout synchronization behavior.

# Batch 2026-08-31: GS duplicate-login dispatcher local

- Renamed the duplicate-login server ID parse result to `duplicateServerId`.
- Preserved duplicate-session routing and LoginServer command mapping.

# Batch 2026-08-31: LoginServer packet opcode locals

- Renamed `NetState.ProcessReceivedPacket` locals to `receivedPacket`, `payloadLength` and `opcodeBytes`.
- Preserved opcode reads, packet length, payload dispatch and client protocol behavior.

# Batch 2026-08-31: LoginServer network address helper naming

- Renamed private `NetState.IpToInt` parameters/locals to `remoteIp` and `addressSeparator`.
- Preserved IPv4 parsing order, network byte conversion and connection registration behavior.

# Batch 2026-08-31: GS frame transport parameter naming

- Renamed GS `ProcessReceivedFrame`/`DispatchReceivedData` packet parameters to `packetData`/`packetLength`.
- Preserved CC99 header checks, frame offsets, length validation and command dispatch.

# Batch 2026-08-31: LoginServer session/config loop indices

- Renamed configuration and database-row loop indices to `regionIndex` and `rowIndex` in `World.cs`.
- Preserved configuration keys, SQL query/column names, row ordering and session initialization behavior.

# Batch 2026-08-31: LoginServer node-address session setup

- Renamed `World.SetConfig4` node address locals and `IpToInt` parameter to descriptive English names.
- Preserved node config keys, IPv4 conversion, byte layout and connection/session initialization.

# Batch 2026-08-31: LoginServer framed-send parameter naming

- Renamed `SendFramedPacket` and Chinese wrapper parameter locals to `payloadBytes`/`payloadLength`.
- Preserved CC99 header, length field, copy offsets and native send behavior.

# Batch 2026-08-31: GS hex transport loop naming

- Renamed the private hex-to-byte conversion loop index to `hexByteIndex`.
- Preserved hex padding, byte conversion and inter-server transport behavior.

# Batch 2026-08-31: LoginServer dispatcher canonical payload fields

- Removed the remaining dispatcher alias `array`; all command branches now read payload fields through `commandFields`.
- Preserved every command literal, payload index, session route and message behavior.

# Batch 2026-08-31: GS async callback parameter naming

- Renamed GS receive/send callback parameters from `ar` to `asyncResult`.
- Preserved callback dispatch and socket completion behavior.

# Batch 2026-08-31: LoginServer player worker-thread state

- Renamed private physical attack thread/starter fields in `playerS.cs` to descriptive English names.
- Preserved public property names, thread assignment lifecycle and session behavior.

# Batch 2026-08-31: LoginServer magic-monster worker state variants 1-2

- Renamed four private thread/starter backing fields to descriptive English variant-specific names.
- Preserved public English properties, Chinese compatibility wrappers, thread lifecycle and protocol surfaces.

# Batch 2026-08-31: LoginServer magic/physical worker state variants 1-4

- Renamed six private thread/starter backing fields for magic variants 3-4 and physical variant 1.
- Preserved public properties, Chinese compatibility wrappers, thread lifecycle and protocol surfaces.

# Batch 2026-08-31: LoginServer base magic worker state

- Renamed four private magic-monster/player thread and starter backing fields.
- Preserved public properties, Chinese compatibility wrappers and session behavior.

# Batch 2026-08-31: LoginServer client packet dispatcher locals

- Renamed dispatcher packet bytes, length and opcode buffer locals to descriptive English names.
- Preserved opcode values, packet offsets, dispatch order and error behavior.

# Batch 2026-08-31: LoginServer account-auth packet locals

- Renamed authentication handler packet, region, IP-range and response locals to descriptive English names.
- Preserved authentication packet layout, response header bytes, error messages and session behavior.

# Batch 2026-08-31: LoginServer server-selection packet locals

- Renamed selection packet alias and security warning response local.
- Preserved selection indexes, packet layout, server hand-off state and protocol literals.

# Batch 2026-08-31: LoginServer server-list packet locals

- Clarified request aliases and line-packet builder identifiers.
- Preserved line/region packet layout, status bytes, lengths and server ordering.

# Batch 2026-08-31: LoginServer region packet builder locals

- Clarified region server and built-line packet locals in `BuildRegionPacket`.
- Preserved region/line ordering, packet headers, lengths, offsets and compatibility wrapper.

# Batch 2026-08-31: LoginServer AT attack worker locals

- Renamed attack context, packet and attack-count locals across physical/magic worker handlers.
- Preserved delegate signatures, combat offsets, payload length and worker dispatch behavior.

# Batch 2026-08-31: LoginServer AT frame parser locals

- Renamed frame buffer, offset, length and payload locals in `ProcessDataReceived`.
- Preserved frame markers, length reads, offsets, dispatch order and payload bytes.

# Batch 2026-08-31: LoginServer AT attack dispatch parameters

- Renamed `ThreadParameter` locals by physical/magic attack branch and variant.
- Preserved attack selector values, worker properties, delegate targets and packet payload construction.

# Batch 2026-08-31: LoginServer AT player lookup locals

- Renamed player-ID extraction and compatibility-wrapper locals in `FindPlayerFromPacket`.
- Preserved ID offset `22`, maximum length `12`, lookup key and wrapper delegation.

# Batch 2026-08-31: LoginServer AT attack selector local

- Renamed the AT attack selector local in `DataReceived`.
- Preserved selector byte offset `20`, switch cases and worker dispatch mapping.

# Batch 2026-08-31: LoginServer AT sender state

- Renamed private `AtSend` state to descriptive English `atServerSender`.
- Preserved AT handshake command parsing, server ID and setup lifecycle.

# Batch 2026-08-31: LoginServer inter-server session backing state

- Renamed four private `SevConnClass` connection/IP/server/world backing fields.
- Preserved public properties, Chinese compatibility wrappers and hand-off state values.

# Batch 2026-08-31: GS reward tier backing fields

- Renamed 16 private reward model backing fields across arena and battle-royale tiers.
- Preserved public properties, legacy typo wrappers, reward values and database mapping.

# Batch 2026-08-31: GS cumulative recharge reward state

- Renamed 11 private reward backing fields to descriptive English names.
- Preserved public properties, legacy typo compatibility wrappers and database field semantics.

# Batch 2026-08-31: GS level reward backing fields

- Renamed 14 private backing fields across bot-level and level reward models.
- Preserved public properties, legacy class wrappers and reward/database semantics.

# Batch 2026-08-31: GS ranking model state

- Renamed 19 private backing fields in `GuildRanking` and `EventTopClass` to explicit English `...Value` state.
- Preserved public English properties, Chinese compatibility wrappers, ranking fields and serialization semantics.
- No SQL/schema, packet/opcode, command or Lua export surface was changed.

# Batch 2026-08-31: GS first-drop and stage reward state

- Renamed nine private backing fields across first-drop and stage reward models.
- Preserved public property names, reward mapping and database-facing class compatibility.

# Batch 2026-08-31: GS lottery and boss event state

- Renamed 20 private state identifiers in `ChouJiangClass` and `BossClass` to English.
- Preserved `FLD_*` public data properties, event handlers, timer behavior and legacy Chinese surfaces.
- No SQL/schema, packet/opcode, command or Lua export surface changed.

# Batch 2026-08-31: LoginServer server models and GS reroll rule state

- Renamed 22 private backing identifiers across `ServerClass`, `ServerXlClass`, `RunMoreClass`, `Lock` and `EquipmentAttributexerollxule`.
- Preserved public server-list/hand-off properties, DB-mapped property names and lock behavior.

# Batch 2026-08-31: LoginServer gateway/session and GS event state

- Next scope: `WGHandler`, `ThreadParameter` and `EventClass` private state; preserve gateway frame and faction-event protocol behavior.

# Batch 2026-08-31: LoginServer gateway frame/session locals

- Renamed gateway state, frame parsing locals and `ThreadParameter` backing state/parameters to English.
- Preserved AA66 frame layout, command strings, public properties, wrapper direction and hand-off behavior.

# Batch 2026-08-31: GS faction-event lifecycle state

- Renamed private event timers/deadlines/NPC state and local event calculations in `EventClass`.
- Preserved public English methods, Chinese compatibility wrappers, event subscriptions and gameplay data flow.

# Batch 2026-08-31: GS drop model and LoginServer BBD listener state

- Renamed 25 private backing/listener identifiers in `DropClass` and `BbdServer`.
- Preserved FLD/public DB mapping, socket lifecycle, command strings and protected protocol surfaces.

# Batch 2026-08-31: LoginServer connection worker state

- Renamed 20+ internal state, callback and parsing identifiers across `AtServerConnect`, `ATSockClient` and `BbcServer`.
- Preserved public callback wrappers, socket behavior, command strings and wire protocol.

# Batch 2026-08-31: GS NPC state backing fields

- Renamed 19 private `NpcClass` state identifiers for companion, NPC and reward lifecycle state.
- Preserved public fields such as `templayer`, public properties, Chinese/reflection surfaces and gameplay behavior.

# Batch 2026-08-31: GS NPC death-reward locals

- Normalized internal parameter/local names in the `NpcClass` death-drop and reward flow.
- Preserved public methods, Chinese wrappers, overloads, packet paths and gameplay calculations.

# Batch 2026-08-31: GS NPC attribute backing state

- Renamed 20 private NPC attribute backing fields in `NpcClass`.
- Preserved public `Max_xxjh_HP`, `FLD_SFYJ`, coordinate and DB-facing property names after caller audit.

# Batch 2026-08-31: GS item-sale and item-attribute model state

- Renamed 22 private backing fields in `ItemSellClass` and `Itimesx`.
- Preserved public item/DB properties, SQL mapping and item attribute semantics.

# Batch 2026-08-31: GS item/status backing state

- Renamed 20 private backing identifiers in `HcItimesClass`, `LoaiTrangThaiThemMoi` and `LoaiTrangThaiBatThuong`.
- Preserved public item/status methods, Chinese wrappers, packet data shape and timer contracts.

# Batch 2026-08-31: LoginServer socket/session state

- Renamed internal connection, buffer, disposal and private helper identifiers in `NetState`, `WGSockClient` and `SockClient`.
- Preserved public send/framing APIs, Chinese wrapper `发送`, callbacks and wire protocol.

# Batch 2026-08-31: GS status-effect parameter normalization

- Normalized status-effect parameters across three status classes.
- Preserved Chinese wrappers, overloads, public properties, timer contracts and packet behavior.

# Batch 2026-08-31: GS PVP and boss-siege lifecycle state

- Renamed 20 private timer/player/event-state identifiers in `EvePVPClass` and `boss攻城`.
- Preserved public event handlers, Chinese wrappers, SQL log text and gameplay protocol behavior.

# Batch 2026-08-31: GS instance map/NPC helper methods

- Renamed six private Chinese helper methods in `NpcClass` to English and added Vietnamese business comments.
- Preserved all private callers, public APIs, wrappers, map/NPC IDs and protocol behavior.

# Batch 2026-08-31: LoginServer session model state

- Renamed private session/account/connection backing state in `KillClass` and `playerS`.
- Preserved public English properties, Chinese compatibility wrappers and hand-off identifiers.

# Batch 2026-08-31: LoginServer World configuration/session backing state

- Renamed 25 private backing identifiers in `World.cs`.
- Preserved config keys, public properties, defaults, session routing and protocol values.

# Batch 2026-08-31: paired configuration backing state

- Renamed 20 private backing fields across LoginServer `World` and GS `ConfigClass`.
- Preserved config keys, public properties, default values and cross-server behavior.

# Batch 2026-08-31: GS world lifecycle helpers

- Renamed eight private World timer/lifecycle helpers to English with Vietnamese business comments.
- Preserved timer intervals, callback wiring, world logic and all protocol/config surfaces.

# Batch 2026-08-31: GS dungeon instance state

- Renamed eight private state identifiers across Fumo Cave and Ice Palace instances.
- Preserved party membership, monster dictionaries, map IDs and gameplay behavior.

# Batch 2026-08-31: GS wedding movement helper

- English implementation `ClearWalkingState` now owns wedding movement cleanup.
- Chinese `清空行走状态` remains a one-way compatibility wrapper.

# Batch 2026-08-31: GS wedding ceremony state

- Renamed private wedding venue, ceremony-end and bride-entrance timer state to English.
- Preserved Chinese venue values, timer behavior and public property compatibility.

# Batch 2026-08-31: GS party core parameter bridge

- Added English semantic parameter names to party leader transfer and member add/remove core methods.
- Preserved Chinese local aliases and wrappers, party behavior and all protocol surfaces.

# Batch 2026-08-31: GS party member variable alignment

- Renamed internal add-member variable references to English semantic naming.
- Preserved Chinese API calls, party state transitions and protocol behavior.

# Batch 2026-08-31: GS party removal variable alignment

- Migrated the party-removal core parameter and internal references to `partyMember`/`leaveId`.
- Preserved Chinese notification calls, party IDs, offline-member state and protocol behavior.

# Batch 2026-08-31: GS party leadership and bonus variables

- Aligned leadership transfer and Fangtian party-bonus locals to English semantic names.
- Preserved Chinese wrappers, notification calls, IDs, status keys and behavior.

# Batch 2026-08-31: GS party bonus local normalization

- Renamed Taiji and special party-bonus locals to English semantic names.
- Preserved Chinese status keys, wrapper calls, thresholds and calculation behavior.

# Batch 2026-08-31: LoginServer session audit

- Audited `Player`, `playerS` and `NetState` Chinese symbols against English handlers.
- Remaining Chinese symbols in this scope are compatibility properties/wrappers or packet handlers; no unsafe rename applied.

# Batch 2026-08-31: GS party canonical backing state

- Added English canonical backing fields for offline-member tracking and validation count.
- Retained Chinese names as one-way compatibility accessors; behavior and party APIs unchanged.

# Batch 2026-08-31: GS party lifecycle caller migration

- Migrated party disposal and automatic offline-member validation callers to English backing state and locals.
- Preserved packet hex payloads, offsets, Chinese notification APIs and party transitions.

# Batch 2026-08-31: GS party timer local normalization

- Renamed timer-loop member/status locals to English semantic names.
- Preserved status ID `1000000050`, packet bytes/offsets and Chinese API calls.

# Batch 2026-08-31: GS secondary party timer locals

- Renamed stale/disconnected member locals in both party timer cleanup paths.
- Preserved member IDs, removal flow and all packet/API surfaces.

# Audit 2026-08-31: LoginServer SockClient hand-off

- Verified English frame/session implementations and one-way Chinese send wrapper.
- Preserved all wire command strings, delimiters, payload fields and hand-off ordering.

# Batch 2026-08-31: GS pet/wedding backing state

- Renamed seven private PlayersBes backing fields for special party bonus, wedding gift and pet attributes.
- Preserved public property names, types, callers and gameplay values.

# Batch 2026-08-31: GS equipment backing state

- Renamed ten private equipment/necklace attribute backing fields to English.
- Preserved public accessors, types and all equipment calculation behavior.

# Batch 2026-08-31: GS equipment combat backing state

- Renamed eleven private equipment combat/stat backing fields to English.
- Preserved public property names, numeric types, accessors and calculation behavior.

# Batch 2026-08-31: GS equipment Chi backing state

- Renamed twelve indexed equipment Chi backing fields and accessor references to English.
- Preserved public properties, numeric types and skill-stat behavior.

# Batch 2026-08-31: GS HP/MP experience backing fields

- Renamed fifteen additional HP/MP/experience/reduction backing declarations to English.
- Reused the existing private Chinese compatibility accessors without duplication.

# Batch 2026-08-31: GS ascension skill backing bridge

- Added fifteen English canonical backing fields for ascension skill effects.
- Retained Chinese backing accessors as one-way compatibility bridges; skill values unchanged.

# Batch 2026-08-31: GS ascension skill backing bridge II

- Added fifteen English canonical backing fields for ascension skill effects across tiers 1-3.
- Retained Chinese accessors as one-way compatibility bridges; values and types unchanged.

# Batch 2026-08-31: GS ascension skill backing bridge III

- Added fifteen English canonical backing fields for ascension tiers 3-5.
- Retained Chinese accessor names as one-way compatibility bridges; skill values and types unchanged.

# Batch 2026-08-31: GS ascension skill backing bridge IV

- Added fifteen English canonical backing fields for remaining ascension tier 1-5 effects.
- Retained Chinese accessors as one-way compatibility bridges; values, types and public contracts unchanged.

# Batch 2026-08-31: GS ascension tier 5/stat backing bridge

- Added thirteen English canonical backing fields for remaining tier-5 effects and equipment stats.
- Retained Chinese accessors as one-way compatibility bridges.

# Batch 2026-08-31: GS remaining ascension/stat bridge

- Added thirteen English canonical backing fields for remaining tier-5 effects and equipment stats.
- Retained Chinese accessors as one-way compatibility bridges.

# Batch 2026-08-31: GS character/equipment effect bridge

# Batch 2026-08-31: GS equipment display helper normalization

# Batch 2026-08-31: GS dungeon and recharge helper bridge

# Batch 2026-08-31: GS item utility helper bridge

# Batch 2026-08-31: GS DB wrapper parameter normalization

- Normalized English parameter identifiers in GS currency/store/warehouse wrappers and `Connsend.Send`.
- Preserved Chinese method names, SQL/table/column names, email text and all runtime behavior.

- Added English canonical implementations for five internal item/NPC code helpers in `RWSXB`, `LoaiVatPham` and `NpcList`.
- Preserved Chinese compatibility wrappers where callers remain legacy; item codes, display literals and packet behavior unchanged.

- Added English canonical implementations for six private dungeon/recharge lookup helpers in `Players`.
- Preserved Chinese caller wrappers, game data types, reward thresholds and map identifiers.

- Renamed five private `PlayersBes` equipment display helpers and parsing identifiers to English semantic names.
- Preserved Chinese display literals, packet construction, offsets, callers and gameplay behavior.

- Added eleven English canonical backing fields for character and equipment effects.
- Retained Chinese accessors as one-way compatibility bridges; numeric behavior unchanged.

# Batch 2026-08-31: GS HP/MP experience backing bridge

- Added English canonical backing fields for fifteen HP/MP/experience/reduction values.
- Kept private Chinese accessor names as one-way compatibility accessors; public contracts unchanged.

# Batch 2026-08-31: GS drop API parameter normalization

- Normalized abbreviated internal parameters in `DropClass` methods to English semantic names.
- Preserved method names, overloads, public FLD mapping, Chinese wrappers and drop behavior.

# Audit 2026-08-31: LoginServer World auth/session hand-off alignment

- Confirmed English canonical implementations for account registration, player query, login/logout, kick, online-count, server disconnect, server lookup and player server-switch notification in `loginServer/loginServer/loginServer/World.cs`.
- Chinese public names in this workflow are retained as one-way compatibility wrappers or protocol/reflection-facing surfaces; no Chinese-vs-English implementation mismatch was found.
- Preserved server IDs, hand-off routing, wire command strings, delimiters, payload fields, packet lengths and disconnect ordering. No rename applied where the symbol could be a wire/reflection contract.

# Protocol map 2026-08-31: GS personal-shop and item-combination handlers

- Dispatch `6402` -> item combination handler; request reads item ID at offset `14` and quantity at offset `22`; result packet uses opcode `793` with unchanged fields.
- Dispatch `7179` -> personal-shop owner operation handler; sub-operation is read from byte `10`, shop-name length from offset `11`, and shop-name bytes from offset `13`.
- Dispatch `7181` -> enter personal-shop handler; target player ID is read at offset `11` and sub-operation remains byte `10`.
- Dispatch `7194`/`7195` -> personal-shop query handlers; response opcodes `50200`, `6428`, `12316`, `5660` and existing `Write2`/`Write4` layouts are protected.
- Personal-shop response helpers use opcodes `2588`, `3100` and `3868`; all `Write2`/`Write4`/`Write8`, `SendPacket` arguments, offsets and client-facing literals are protected during identifier refactor.
- Safe refactor boundary: private handler/helper names and semantic locals may be renamed only after every direct caller is enumerated; dispatch opcode values and packet construction must remain byte-for-byte equivalent.

# Runtime audit 2026-08-31: GS startup resource manifest

- `Form1.InitializeComponent()` required `xxjhServer.Form1.resources`; the project previously emitted a mismatched logical resource name and GS exited before listener startup.
- Project-only fix aligned the root namespace and `Form1.resx` logical name, while removing the unsupported net461 preserialized resource package configuration.
- Verified x86 Debug rebuild and process smoke test; packet dispatch and protocol constants were unchanged.

# Runtime audit 2026-08-31: GS SQL keyword restoration

- Restored 367 corrupted SQL keyword tokens across 28 GS source files: `FxOM` -> `FROM`, `WHExE` -> `WHERE`, `OxDEx` -> `ORDER`.
- Preserved all SQL identifiers, table/column names, predicates, parameters and database behavior; no schema or C# API rename was introduced.
- The correction removed the `Form1_Load` data-layer syntax failure observed while loading drop, open-box, item-set and shop data.

# Runtime audit 2026-08-31: GS SQL identifier restoration

- Cross-checked malformed identifier variants against the clean GS reference and restored price, return, number, reside, point and drop table names.
- This correction addresses `Column 'FLD_NUMBEx' does not belong to table`; schema, database objects and query intent were preserved.

- Web-shop object names were also restored from `xXJH_WEB_SHOP_*` to the verified `RXJH_WEB_SHOP_*` names; no object definition was changed.
