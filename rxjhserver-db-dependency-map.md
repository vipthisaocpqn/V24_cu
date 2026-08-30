# RxjhServer DB Dependency Map

Date: 2026-08-28
Primary scope: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`

## Purpose

This file records which SQL Server names must remain unchanged during the English refactor, even when nearby C# identifiers are translated to English.

## Restored Databases

- `rxjhaccount`
- `PublicDB`
- `rxjhgame`
- `bbg`
- `GameLog`
- `web`

Restore script:

- `D:\V24 cu\restore-rxjhserver-databases.sql`

## Runtime Connection Expectations

Current GS runtime config expects these exact logical database names:

- `[WebDb] -> web`
- `[BBG] -> bbg`
- `[rxjhaccount] -> rxjhaccount`
- `[PublicDb] -> PublicDB`
- `[GameLog] -> GameLog`
- `[GameServer] -> rxjhgame`

Source:

- `D:\V24 cu\RxjhServer\RxjhServer\bin\Debug\net461\config\config.ini`

## Refactor Boundary

### Safe to rename in C#

- C# class names
- C# file names
- C# method names
- C# property names
- C# field names
- local variables
- comments

### Must remain unchanged for now

- SQL Server database names
- SQL table names
- SQL column names
- stored procedure names
- SQL text embedded in source code
- config section names
- config keys used by runtime files

## Verified Database Objects

### `rxjhaccount`

- Tables:
  - `TBL_ACCOUNT`
  - `封IP表`
  - `限制IP多开表`
- Stored procedures:
  - `XWWL_UPDATE_ACCOUNT_ZOGINIP`
  - `XWWL_UPDATE_RXPIONTX`
  - `XWWL_WEB_LOAD_ACCOUNT_SPREADERID`
  - `XWWL_WEB_LOAD_ACCOUNT_USERID`

### `PublicDB`

- Tables and content sources confirmed:
  - `TBL_XWWL_ITEM`
  - `TBL_XWWL_MAP`
  - `TBL_XWWL_STONE`
  - `TBL_装备洗髓`
  - `TBL_XWWL_SKILL`
  - `TBL_XWWL_Gg`
  - `TBL_XWWL_MISSION`
  - `TBL_XWWL_DROP`
  - `TBL_XWWL_DROP_GS`
  - `TBL_XWWL_BOSSDROP`
  - `TBL_XWWL_OPEN`
  - `TBL_XWWL_攻城BOSS`
  - `TBL_XWWL_伏魔洞`
  - `TBL_XWWL_冰宫内城`
  - `TBL_XWWL_活动副本`
  - `TBL_XWWL_FZQG`
  - `TBL_假人出售物品`
  - `TBL_XWWL_MONSTER`
  - `TBL_XWWL_NPC`
  - `TBL_XWWL_SELL`
  - `TBL_XWWL_EXP`
  - `TBL_XWWL_VOME`
  - `TBL_XWWL_KONGFU`
  - `TBL_XWWL_职业参数`
  - `TBL_英雄职业武器`
  - `TBL_XWWL_强化参数`
  - `装备检测`
  - `装备首爆`
  - `装备首爆` columns used by current GS batch:
    - `物品ID`
    - `物品属性`
    - `奖励一`
    - `奖励二`
    - `奖励三`
    - `奖励四`
    - `奖励五`
  - `物品回收`
  - `累计充值称号`
  - `等级奖励`
  - `假人等级奖励`
  - `比武泡点奖励`
  - `大乱斗奖励`
  - `道具组合`
  - `物品兑换`
  - `神器兑换`
  - `制药物品列表`
  - `制作物品列表`
  - `升天气功`

### `GameLog`

- Tables:
  - `百宝记录`
  - `帮战记录`
  - `传书记录`
  - `兑换记录`
  - `武勋记录`
  - `物品记录`
  - `仙魔记录`
  - `元宝记录`

### `web`

- Tables:
  - `ITMECLSS`

### `rxjhgame`

- Tables:
  - `TBL_XWWL_Char`
  - `TBL_XWWL_Cw`
  - `TBL_XWWL_Guild`
  - `TBL_XWWL_GuildMember`
  - `TBL_XWWL_PublicWarehouse`
  - `TBL_XWWL_Warehouse`
  - `TBL_师徒数据`
  - `每日任务`
  - `门战胜利门派`
  - `荣誉门派排行`
  - `荣誉势力排行`
  - `荣誉讨伐排行`
  - `荣誉武林排行`
  - `荣誉系统排行`
  - `天魔神宫信息`
  - `岳父玫瑰排行`

## High-Risk Code Hotspots

These files contain direct SQL strings or stored procedure usage and should be translated only around the C# surface, never inside SQL object names unless a dedicated DB migration is planned:

- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\DbClss\RxjhClass.cs`
- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\World.cs`
- `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer\Players.cs`

## First Safe Pilot

The first pilot rename batch may translate the C# data-transfer object that mirrors `装备首爆`, but must keep:

- table name `装备首爆`
- column names `物品ID`, `物品属性`, `奖励一`, `奖励二`, `奖励三`, `奖励四`, `奖励五`

That means the DTO can become English while the SQL row mapping still reads the original Chinese column names.
