# AI_CHANGELOG.md — Nhật Ký Các Thay Đổi Đã Thực Hiện

## Tổng quan cấu trúc workspace (`d:\code\game`)
- `mobi_lol_offline_android_cao.apk`: File APK gốc (Unity 4 Mono, 32-bit `armeabi-v7a`, package `com.ingamevn.lmhtmobile`).
- `apk_extracted/`: Toàn bộ 2.542 file giải nén từ APK gốc.
- `mobi_lol_offline_custom.apk`: File APK đã chỉnh sửa, `zipalign` và ký lại bằng `debug.keystore`.
- `repack_sign.py`: Script Python tự động đóng gói `apk_extracted/`, chạy `zipalign`, ký `apksigner`, và tự cài + mở game qua ADB/LDPlayer (`--run`, `--no-build`).
- `.env`: Chứa thông tin kết nối Supabase (chỉ dùng cho script local/server, không đóng gói vào APK).
- `supabase_setup.py`: Script khởi tạo schema DB trên Supabase PostgreSQL.
- `game_server.py`: Backend server Python (port `9001`) kết nối Supabase PostgreSQL.
- `tools/SupabaseSync.cs`: Mã nguồn C# của `SupabaseSync.dll` (đồng bộ save, log action, UI Đăng nhập/Đăng ký, Responsive màn hình).
- `tools/PatchOfflineServer.cs`: Tool dùng `Mono.Cecil.dll` chèn IL hook vào `OfflineServer.dll` (backup gốc tại `tools/OfflineServer.dll.bak`).

---

## Lịch sử thay đổi chi tiết

### 1. Giải nén & Tự động hóa Build/Test
- Giải nén `mobi_lol_offline_android_cao.apk` ra `apk_extracted/`.
- Tạo `repack_sign.py` dùng `zipalign.exe`, `keytool.exe`, `apksigner.bat` (Android SDK build-tools `36.0.0`).
- Bổ sung chế độ `--run` và `--no-build` tự động kết nối ADB (`127.0.0.1:5555`) tới **LDPlayer 14**, cài đè (`adb install -r`) và khởi chạy `com.ingamevn.lmhtmobile/com.unity3d.player.UnityPlayerNativeActivity`.

### 2. Kết nối Supabase PostgreSQL & Dựng Game Sync Server
- Kiểm tra và xác nhận kết nối tới Supabase Project `wppwsvfkdqwjlfjyqkxw` (`PostgreSQL 17.12`).
- Tạo bảng `public.players` (có `password_hash`, `save_json`, chỉ số người chơi) và `public.player_actions` (log opcode thao tác), bật RLS cho cả 2 bảng.
- Tạo `game_server.py` chạy nền tại `http://0.0.0.0:9001` với các API:
  - `GET /health`
  - `GET /save?account=...`
  - `POST /save?account=...`
  - `POST /action?account=...&opcode=...`
  - `POST /auth/register` & `POST /auth/login` (hash mật khẩu bằng PBKDF2-SHA256).

### 3. Giao diện Đăng nhập / Đăng ký & Hook vào Game
- Viết `SupabaseSync.SyncClient` và `SupabaseSync.AuthUI` trong `tools/SupabaseSync.cs`.
- Hook `OfflineServer.dll` tại 7 điểm:
  - `OfflineServer.LoadState()` → kéo save từ server về trước khi đọc.
  - `OfflineServer.SaveState()` → đẩy save lên server ở background thread.
  - `OfflineServer.Dispatch()` → ghi log hành động lên server.
  - `OfflineBridge.OnLoginPlat()` & `OnLoginServer()` → dùng tài khoản vừa đăng nhập thay cho `"offline_player"`, giữ luồng `LoginGame()` chờ xác thực xong.
  - `OfflineBridge.OnGUI()` & `ShouldBlockGameInput()` → vẽ `AuthUI` và khóa thao tác nền khi form đang mở.
- **Bug đã sửa**:
  - Client tự động dò danh sách URL (`10.0.2.2:9001`, `192.168.1.3:9001`, `127.0.0.1:9001`) qua `/health` thay vì cố định 1 IP.
  - Sửa lỗi kiểm tra JSON `"ok": true` (có khoảng trắng) khiến đăng ký thành công nhưng UI báo `Loi khong xac dinh`.

### 4. Sửa Responsive cho mọi màn hình điện thoại
- Thêm `SupabaseSync.ScreenResponsive` (gọi định kỳ từ `AuthUI.Draw()` / `OfflineBridge.OnGUI()`):
  - Reset `Camera.rect` về `(0, 0, 1, 1)` (bỏ qua camera có `UIViewport`) để loại bỏ khung đen letterbox.
  - Tự động điều chỉnh `UIRoot.manualHeight` theo tỷ lệ màn hình (`4:3`, `16:10`, `16:9`, `19.5:9`, `20:9`, `21:9`) để UI không bị cắt ngang hoặc hở sọc trên/dưới.
  - Tự động scale các widget nền (`bg` / `back`) theo kiểu cover để phủ kín toàn màn hình.
  - Đổi `AuthUI.Draw()` sang scale đồng nhất giữ đúng tỷ lệ trên mọi độ phân giải.

  - Mở khóa `Application.targetFrameRate = 60` và `QualitySettings.vSyncCount = 0`.

### 5. Triển khai các tính năng thiếu & Sửa lỗi sâu
- **Công cụ xuất/nhập ảnh AssetBundle (`bundle_tool.py`)**: Cài `UnityPy` + `Pillow`, hỗ trợ xuất `.bundle` ra `.png` và nhập lại `.png` vào `.bundle`.
- **Chat Thế Giới (`op=1400, 1401`)**: Thêm bảng `public.chat_messages` trên Supabase, API `/chat` trên `game_server.py`, và `FeatureHandlers` trong `SupabaseSync.cs`.
- **Boss Thế Giới Baron (`op=1600, 1601, 1602, 1603`)**:
  - Thêm bảng `public.world_boss` (10.000.000 HP/cấp) & `public.world_boss_damage`, API `/boss` & `/boss/attack` (trả về `prevHP` và tính `myRank` chuẩn kể cả ngoài Top 10).
  - Sinh đầy đủ `BattleReportSkill[]` (tra cứu `OtherSkill[0]` / `MainSkill` thật của từng tướng) và `BattleReportEffect[]` (6 hiệp, Baron đánh ~13% `HP_MAX` thật qua `UnitProp.GetProp(PropDef.HP_MAX, true)`).
  - Đồng bộ `Team 10` (`SyncBossTeam`) theo đúng `heroUIDs` người chơi chọn khi đổi tướng.
  - Thưởng kết liễu Boss (`+1000 KC`, `+100K Vàng`) và giới hạn Cổ vũ tối đa Lv.10.
- **Thanh tốc độ trận đấu (`BattleSpeedUI`)**: Hiện nút `1x`, `2x`, `3x` và `THOAT` ở cạnh trên khi vào mọi trận đấu (`StateID.BATTLE_STATE`).
- **Giftcode (`op=1200`) & Gói hỗ trợ (`op=1300`)**: Hỗ trợ mã `TANTHU`, `VIP999`, `LMHT2026`.
- **Ổn định đồng bộ & Build**:
  - Thêm `PushLock` tuần tự hóa `PushSave`, bỏ qua log heartbeat `opcode == 7`, đánh dấu `volatile` cho cờ đa luồng trong `AuthUI`.
  - Dùng `adb install -r --streaming` trong `repack_sign.py` để cài đặt sạch, không báo lỗi incremental.
