# AI_RULES.md — Quy Chuẩn Code & Vận Hành Dự Án

Tài liệu này quy định các luật bắt buộc khi AI hoặc lập trình viên chỉnh sửa, mở rộng và build dự án **LMHT Mobile (Unity Android + Supabase Backend)**.

---

## 1. Kiến trúc & Bảo mật
1. **Không nhúng secret vào APK**:
   - Tuyệt đối **không** đưa `SUPABASE_SERVICE_ROLE_KEY`, `DATABASE_URL`, `DIRECT_URL`, hoặc mật khẩu DB vào bất kỳ file nào trong `apk_extracted/` hay `tools/SupabaseSync.cs`.
   - Mọi kết nối tới Supabase PostgreSQL phải đi qua server trung gian (`game_server.py` hoặc backend VPS).
   - File `.env` chỉ dùng ở máy host / server, không đóng gói vào APK.
2. **Không phá dữ liệu có sẵn trên Supabase**:
   - Database Supabase dùng chung có các bảng của hệ thống khác; chỉ thao tác trên `public.players`, `public.player_actions` (hoặc bảng mới có tiền tố rõ ràng của game).
3. **Xác thực & Lưu trữ**:
   - Mật khẩu người chơi bắt buộc hash bằng `PBKDF2-HMAC-SHA256` + salt ngẫu nhiên (`hash_password` / `verify_password` trong `game_server.py`), không lưu plain-text.
   - Tài khoản mặc định `offline_player` chỉ dùng làm fallback khi người chơi bấm **CHOI OFFLINE** hoặc khi server không kết nối được.

---

## 2. Luật Sửa Code Client (Unity 4 / Mono C#)
1. **Phiên bản C# & Framework**:
   - Biên dịch `tools/SupabaseSync.cs` bằng `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` với `/nostdlib /noconfig` và tham chiếu trực tiếp các DLL trong `apk_extracted/assets/bin/Data/Managed/` (`mscorlib.dll`, `System.dll`, `UnityEngine.dll`).
   - **Chỉ dùng cú pháp C# 5** (không dùng pattern matching `is Type x`, string interpolation `$"..."`, expression-bodied members, `var` với tuple, v.v.).
2. **Không dùng TLS 1.2 trực tiếp trong Unity 4 Mono**:
   - Runtime Mono cũ của APK chỉ hỗ trợ TLS 1.0 cho `HttpWebRequest`, nên client gọi server trung gian qua HTTP (`http://10.0.2.2:9001`, `http://192.168.x.x:9001`) hoặc qua Android native `HttpURLConnection` nếu cần HTTPS.
3. **Font & UI (IMGUI / NGUI)**:
   - Không dùng tiếng Việt có dấu trong `UnityEngine.GUI` (vì font mặc định của Unity 4 Android có thể hiển thị ô vuông); dùng tiếng Việt không dấu rõ ràng như `OfflineAdminUI`.
   - **Phong cách game hoạt hình**: Mọi nút/icon UI tự vẽ thêm phải được chăm chút theo phong cách hoạt hình đồng bộ với nút `Auto` / `||` của game (bo góc `RoundedRect`, viền đậm + viền sáng bevel, gradient bóng 3D, chữ đậm có viền outline). Tuyệt đối không vẽ nút hình chữ nhật phẳng 1 màu sơ sài.
   - Mọi giao diện overlay (`AuthUI`) phải scale đồng nhất theo `Mathf.Min(Screen.width / 1280f, Screen.height / 720f)` và chặn input game qua `OfflineBridge.ShouldBlockGameInput()`.
4. **Responsive mọi màn hình điện thoại**:
   - `ScreenResponsive.Tick()` phải giữ `Camera.rect = (0, 0, 1, 1)` (trừ `UIViewport`), chỉnh `UIRoot` theo tỷ lệ màn hình (`4:3` tới `21:9`), và scale nền `bg`/`back` theo chế độ cover để không bị sọc đen trên/dưới hoặc hai bên.
5. **Không patch đè lên file đã patch**:
   - `tools/OfflineServer.dll.bak` là bản gốc sạch. Luôn giữ nguyên file `.bak` này; `tools/PatchOfflineServer.exe` luôn tự khôi phục từ `.bak` trước khi chèn IL hook.

---

## 3. Quy Trình Build, Ký & Test Tự Động
1. **Thứ tự chuẩn mỗi khi sửa C# (`tools/SupabaseSync.cs` hoặc `tools/PatchOfflineServer.cs`)**:
   - Biên dịch `SupabaseSync.dll` vào `apk_extracted/assets/bin/Data/Managed/SupabaseSync.dll`.
   - Chạy `tools\PatchOfflineServer.exe` để patch lại `OfflineServer.dll`.
   - Chạy `python repack_sign.py --run` để đóng gói, `zipalign`, ký bằng `debug.keystore`, cài qua ADB (`127.0.0.1:5555`) và mở game trên LDPlayer 14.
2. **Server đồng bộ**:
   - Đảm bảo `python -u game_server.py` đang chạy trên port `9001` khi test online/Supabase.

---

## 4. Quy Trình Tạo & Bóc Tách Nhân Vật Mới (`Unity 4.2.0f4` + `SmoothMoves`)
Khi tạo mới hoặc làm lại asset cho một nhân vật, bắt buộc thực hiện đủ 5 bước:
1. **Đọc kỹ năng & tính cách nhân vật**:
   - Kiểm tra `HeroConfig` và `SkillConfig` (`skillAniName`: `attack`, `special_a`, `special_b`, `special_c`, `special_d`) cùng tạo hình/tính cách gốc của tướng để suy ra hành động phù hợp.
2. **Chọn đúng Khung Xương Mẫu (`*Animation.bundle`)**:
   - Chọn mẫu tướng có cùng tầm đánh và đủ animation clip; nếu `SkillConfig` gọi clip không có trong mẫu, remap trong `SupabaseSync.SanitizeBrokenHeroes` (không gán clip Ulti chứa `skill_flash` cho chiêu thường).
3. **Bóc tách ảnh từ bản vẽ gốc & đọc UV tự động từ `TextureAtlas`**:
   - Đọc chính xác `uvs`, `textureNames`, `textureSizes` từ `MonoBehaviour` (`SmoothMoves.TextureAtlas`) — không ước lượng tọa độ bằng mắt.
   - Xóa sạch nền trắng ngoài biên (edge flood-fill để giữ nguyên màu trắng của mắt/răng/xương) và xóa toàn bộ phụ kiện thừa của tướng mẫu.
4. **Đóng gói đủ 5 nhóm `.bundle`**:
   - `icon_<tên>01.bundle`, `card_<tên>01.bundle`, `heroname<stt>.bundle`, `jineng_<skill_id>.bundle`, `<tên>01Animation.bundle`.
5. **Nghiệm thu bằng `adb logcat`**:
   - Chạy `python -u repack_sign.py --run` và kiểm tra `adb logcat -s Unity` xác nhận không có `Failed to load file`, `animation is invalid` hay `NullReferenceException`.
