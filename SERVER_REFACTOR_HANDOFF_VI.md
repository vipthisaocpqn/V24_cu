# Bàn giao refactor Server Game

Ngày cập nhật: 2026-08-31

## Mục tiêu

Chuyển dần tên hàm C# tiếng Trung sang English trong game server, ưu tiên `Players.cs` của GS, nhưng không phá liên kết giữa GS, LoginServer, database, client packet và Lua/script.

## Workspace

- GS source: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer`
- GS project: `D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj`
- LoginServer: `D:\V24 cu\loginServer\loginServer`
- Database backup/artifacts: `D:\V24 cu\DB\DB`
- Kế hoạch: `D:\V24 cu\refactor-english-migration-plan.md`
- Nhật ký: `D:\V24 cu\rxjhserver-progress-log.md`
- Change ledger: `D:\V24 cu\rxjhserver-change-ledger.md`
- Quy tắc chi tiết: `D:\V24 cu\rxjhserver-refactor-rules.md`
- Bản đồ code và giao thức sống: `D:\V24 cu\CODEBASE_MAP.md`

## Trạng thái xác nhận

- Mốc hoàn tất gần nhất: `REF-149`.
- GS build `Debug|x86`: 0 errors, 134 warnings nền.
- LoginServer từng build pass với 0 errors, 2 warnings nền.
- Không có git repository ở các thư mục GS/LS trong lần rà soát trước; không dùng lệnh reset/checkout phá huỷ.
- DB đã được rà soát/khôi phục trước đó; không đổi schema hoặc runtime database names trong refactor tên C#.

## Build GS

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' `
  'D:\V24 cu\RxjhServer\RxjhServer\RxjhServer.csproj' `
  /restore /t:Build /p:Configuration=Debug /p:Platform=x86 /m
```

Kết quả đúng hiện tại là `0 Error(s)` và khoảng `134 Warning(s)`. Không sửa cảnh báo cũ trong các batch đổi tên.

## Các nguyên tắc bắt buộc

1. Giữ hàm tiếng Trung cũ là implementation hoặc compatibility wrapper. Hàm English là API mới cho caller đã migrate.
2. Không thay đổi SQL, bảng/cột DB, runtime DB names, packet strings/payload/opcode, Lua export names hoặc Script reflection names trừ khi có audit riêng.
3. Không thay thế chuỗi bằng `Replace` mù quáng: tên ngắn có thể nằm trong tên API dài, static API hoặc log string.
4. Với overload, tạo bridge theo đúng signature rồi đổi từng caller đúng kiểu tham số.
5. Sau mọi batch phải audit recursion. Lỗi thường gặp: bulk replacement biến wrapper thành `EnglishMethod() { EnglishMethod(); }`.
6. Sau mọi batch: audit đầy đủ, build cả GS và LoginServer `Debug|x86`; cập nhật plan, progress log và change ledger.
7. Batch nhỏ chỉ là sửa collision/build trong batch lớn; không chốt như một đợt độc lập nếu chưa có mapping đầy đủ và lý do an toàn.
8. Trước và sau batch runtime phải kiểm tra checkpoint Git; chỉ stage file thuộc batch, giữ nguyên thay đổi ngoài phạm vi, commit và push `origin/main` rồi xác minh remote.

## Quy tắc batch lớn hiện hành

- Mỗi batch nghiệp vụ rộng mục tiêu: ít nhất 20 methods/identifiers liên quan, ưu tiên một workflow GS/LS hoàn chỉnh.
- Batch nhỏ hơn chỉ được phép khi đã map đủ declaration, mọi caller, overload, collision, wrapper, protocol/reflection và protected surface; không dùng ngưỡng 50 callers như lý do duy nhất để đổi tên.
- Nếu một nhóm chưa đủ, gộp domain lân cận trong cùng workflow.
- Ưu tiên workflow hoàn chỉnh thay vì chỉ đổi vài handler packet.
- Khi build pass phải tiếp tục tự động sang batch lớn kế tiếp trong cùng phiên, không dừng chỉ vì một batch đã pass.
- Chỉ dừng khi compiler/audit phát hiện collision, reflection, static API, overload hoặc protocol risk cụ thể.

## Công việc đã làm đáng chú ý

- Quest/script: English bridges cho quest state/prompt/data, giữ Lua exports và reflection compatibility.
- Inventory/item/status: nhiều helper English cho item lookup, add/remove, slot, quest item, status.
- Pet: HP/MP/SP, action/summon, status, progression, level-up prompt.
- Guild/party/couple/wedding: prompt, state, request, honor, guild-war, guild administration.
- Crafting: core crafting workflow lớn đã migrate 617 direct callers; đã từng phát hiện collision `合成提示` nằm trong API chuyên biệt và khôi phục `灵宠合成提示`, `炼金合成提示`.
- Store/robot/character: store, security code, robot login/automation/movement, create/delete/rename/query character.
- REF-146: job-change và quest-item, 43 callers.
- REF-147: title medicine core, 66 callers.
- REF-148: workflow quan sát thành viên bang hội và honor control; giữ `TBL_XWWL_GuildMember`, `World.门派成员list`, online filtering, broadcast.
- REF-149: 10 hàm đồng bộ trạng thái: server time/scene, walk-run, pet count, timed/title items, martial merit item, Battle God title, server-switch configuration.

## Rủi ro đã biết

## Startup fix 2026-08-31: GS resource manifest

- GS `Debug|x86` previously exited during `Form1.InitializeComponent()` with `MissingManifestResourceException` because the SDK project emitted the form resource under a namespace/path that did not match `xxjhServer.Form1`.
- Fixed project resource packaging by aligning `RootNamespace` and assigning the `Form1.resx` logical name; removed the unsupported `System.Resources.Extensions` net461 preserialized-resource configuration.
- Verified rebuild and a six-second process smoke test: `RxjhServer.exe` remained running with exit code not observed; no packet, SQL, Lua, API or gameplay code changed.

## Runtime fix 2026-08-31: corrupted SQL keywords

- Diagnosed GS startup data-load failures caused by corrupted SQL keywords: `FxOM` was restored to `FROM`, `WHExE` to `WHERE`, and `OxDEx` to `ORDER` across 28 GS source files.
- Table names, column names, predicates, parameters and schema were preserved; this was restoration of syntax, not a schema change.
- GS `Debug|AnyCPU` output at `bin\Debug\net461` rebuilt successfully and stayed alive during startup smoke testing.

## Runtime fix 2026-08-31: corrupted SQL identifiers

- Restored identifiers verified against the clean `Truyen_ky\V24_China` GS reference: `FLD_NUMBEx`/`FLD_PxICE`/`FLD_xETUxN`/`FLD_xESIDE`/`FLD_xXPIONT` and related `DxOP`/`INSExT`/`xeload` variants.
- These were corruption artifacts, not intentional schema changes; table/column meanings were restored to their existing database names.
- Canonical `bin\Debug\net461` rebuild passed and GS stayed running for eight seconds after startup.

- Follow-up startup error exposed three more corrupted web-shop object names; restored them to `RXJH_WEB_SHOP_ITEM`, `RXJH_WEB_SHOP_MAIN_MENU` and `RXJH_WEB_SHOP_SUB_MENU` from the clean reference.

- Bulk replacement có thể sửa cả wrapper body, tên API dài chứa tên ngắn, static class call và log string.
- `Players.cs` rất lớn; line number thay đổi thường xuyên. Luôn dùng `rg -n` lại trước khi sửa.
- `NpcClass` không luôn kế thừa `PlayersBes`; không gọi bridge base một cách tổng quát nếu compiler chưa xác nhận.
- Các SQL trực tiếp tiếng Trung có thể là schema legacy; không đổi trong refactor C#.
- Cần phân biệt build pass với runtime protocol pass; packet opcode/payload phải giữ nguyên.

## Ưu tiên tiếp theo

### 1. LoginServer <-> GS

- Rà luồng socket/auth/session giữa `D:\V24 cu\loginServer\loginServer` và GS.
- Lập map: connection accepted, account auth, player selection, server switch, disconnect/reconnect, error path.
- Chỉ refactor public C# handler names sau khi xác định message format, delimiter, serialization và caller hai phía.
- Không đổi chuỗi command/message giữa LS-GS trong batch rename.

### 2. GS <-> Game Client

- Lập packet map cho các handler trong `Players.cs`: opcode, packet length, read offsets, payload writer, caller/client state.
- Ưu tiên login/create/delete/character-list, line switch, config update, honor/title, inventory, pet.
- Không đổi opcode, `Converter.hexStringToByte` strings, `SendPak` parameters, `Buffer.BlockCopy` offsets hoặc packet length.

### 3. Cụm lớn C# kế tiếp

- Chọn workflow sau đăng nhập/cập nhật nhân vật hoặc LoginServer protocol layer với ít nhất 20 methods/identifiers nếu mapping an toàn cho phép; luôn đối chiếu đồng thời GS và LoginServer.
- Tránh làm một wrapper đơn lẻ nếu không phải sửa lỗi của batch lớn.

## Quy trình batch

1. Chọn workflow và inventory methods/callers bằng `rg -n -F`.
2. Đọc signatures, overloads, static calls, reflection/Lua/script usage.
3. Thêm English bridges bằng `apply_patch`.
4. Đổi direct callers có kiểm soát; không sửa declarations, wrapper bodies, string literals, SQL hoặc packet construction.
5. Audit: English wrapper phải gọi Chinese implementation, không tự gọi chính nó.
6. Audit caller/residue, substring collision, overload, recursion, wrapper direction và protected protocol/data surfaces.
7. Build cả GS và LoginServer `Debug|x86`; build pass không thay thế runtime protocol smoke test.
8. Ghi đúng facts vào `refactor-english-migration-plan.md`, `rxjhserver-progress-log.md` và `rxjhserver-change-ledger.md`.
9. Commit/push checkpoint lên `origin/main`, xác minh commit remote, rồi chọn batch kế tiếp tự động.

## Lưu ý về lịch sử hội thoại

Toàn bộ hành vi có thể kiểm chứng đã được tóm tắt trong file này và 3 tài liệu ledger/plan/progress. Không thể xuất nguyên văn lịch sử UI chat thành file bằng công cụ workspace, vì vậy file này là hồ sơ bàn giao chuẩn để task mới tiếp tục mà không cần suy đoán.
