# V24_cu — Custom YulGang PC Game Server

V24_cu is a custom server for **YulGang**, the classic PC MMORPG, maintained as a public C# (.NET Framework 4.6.1) codebase. The goal of this project is preservation through maintenance: keeping a legacy PC game server understandable, runnable, and safe to refactor instead of letting it disappear with its original undocumented code.

## What's inside

- **GameServer** (`RxjhServer/RxjhServer`) — gameplay, packet/socket handling, characters, items, skills, quests, guilds, trade, events, and administration.
- **LoginServer** (`loginServer/loginServer`) — authentication and login routing.
- **BridgeHTTP / BridgeHTTP2** — HTTP bridge components.
- **Database scripts** — including `restore-rxjhserver-databases.sql` for restoring the server databases.

## Current work: controlled refactor

The active maintenance effort is a careful refactor and translation of legacy Chinese identifiers into English, under strict compatibility rules:

- No changes to the wire protocol, database schema, stored procedures, Lua scripts, or configuration formats without verification.
- Compatibility wrappers are kept where packet, database, Lua, or config surfaces depend on old names.
- Every change is recorded in the change ledger and progress log.

## Documentation

- [`CODEBASE_MAP.md`](CODEBASE_MAP.md) — full architecture map of the codebase (modules, packet flow, database dependencies, refactor risk areas).
- [`SERVER_REFACTOR_HANDOFF_VI.md`](SERVER_REFACTOR_HANDOFF_VI.md) — refactor handoff notes (Vietnamese).
- [`rxjhserver-db-dependency-map.md`](rxjhserver-db-dependency-map.md) — database dependency map.
- [`rxjhserver-refactor-rules.md`](rxjhserver-refactor-rules.md) — refactor rules and compatibility constraints.
- [`rxjhserver-change-ledger.md`](rxjhserver-change-ledger.md) — record of refactor changes.
- [`rxjhserver-progress-log.md`](rxjhserver-progress-log.md) — maintenance progress log.

## Status

This is a solo-maintained preservation project. The public community is still early; documentation and openness are being built up now so other developers and YulGang players can understand, run, and build on the server.

## Contributing

Issues and pull requests are welcome, especially around documentation, identifier translation, and regression checklists for core gameplay systems (combat, items, guilds, trade, events). Please read the refactor rules before proposing renames — compatibility with packets, database, Lua, and config comes first.

## License

The code and documentation in this repository that are owned by the maintainer are licensed under the [MIT License](LICENSE).

Third-party code, libraries, game data, names, and other assets that may be referenced by or included in this project remain the property of their respective owners and are not covered by the MIT License above. YulGang and related names belong to their respective owners; this is an unofficial, community preservation project and is not affiliated with or endorsed by the original game publisher.
