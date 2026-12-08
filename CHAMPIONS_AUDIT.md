# CHAMPIONS_AUDIT.md — Kiểm Tra Giao Diện Thiếu & Danh Sách Tướng / Kỹ Năng

## 1. Các tính năng đang thiếu có sẵn `.bundle` giao diện chưa?
**Câu trả lời: ĐÃ CÓ SẴN ĐẦY ĐỦ UI `.bundle` TRONG `apk_extracted/assets/res/android/ngui/` — KHÔNG CẦN VẼ THÊM.**
Chỉ thiếu phần code xử lý ở server (`OfflineServer.dll` / `game_server.py`):
- **Boss Thế Giới**: `BossFrame.bundle`, `BossBonusFrame.bundle`, `BossExplainFrame.bundle`, `BossHurtRankFrame.bundle`
- **Chat Thế Giới**: `ChatRoomFrame.bundle`, `ChatRoomAtlas.bundle`
- **Sự kiện / Hoạt động**: `OperatingActFrame.bundle`, `OperatingActAtlas.bundle`
- **Cửa hàng / Nạp**: `ShopFrame.bundle`, `ShopAtlas.bundle`, `ShopPreviewAtlas.bundle`
- **Hộp thư**: `EmailFrame.bundle`, `EmailAtlas.bundle`, `EmailPreviewAtlas.bundle`
- **Đấu trường**: `ArenaFrame.bundle`, `ArenaExplainFrame.bundle`, `ArenaRank.bundle`, `ArenaReport.bundle`, `ArenaPlayerInfoFrame.bundle`, `ArenaTopup.bundle`

---

## 2. Tổng quan đối chiếu Tướng với LMHT bản gốc (2026)
- **Tổng số nhân vật trong game (`HeroConfig.bundle`)**: **50** (gồm **49 tướng LMHT** + **1 nhân vật đặc biệt: Bạch Nương Tử**).
- **Tổng số tướng LMHT bản gốc (tính đến 2026)**: **173** tướng.
- **Số tướng LMHT còn thiếu**: **124** tướng.

---

## 3. Chi tiết 50 Nhân vật & Toàn bộ Kỹ năng hiện có trong game

### 1. Darius (ID: `1001`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname20`
- **Mô tả**: Hàng trước - tấn công vật lý, dùng búa chiến sắc bén tấn công kẻ địch ở hàng trước
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Máy Chém Noxus** (`ID: 10013`, Bị động / Tự động): Nếu máu địch ít hơn 30% sẽ tạo ra sát thương vật lý cực lớn. /nNếu không chỉ tạo ra một ít sát thương
  - **Đánh thường — Tấn công thường** (`ID: 10011`, CD: 0.1s): Darius-Tấn công thường
  - **Kỹ năng 2 — Xuất Huyết** (`ID: 10012`, Bị động / Tự động): Mỗi lần tấn công thì sẽ có 1 khoảng thời gian khiến đối phương mất máu. \nHiệu quả tối đa cộng dồn 5 lần
  - **Kỹ năng 3 — Đánh Thọt** (`ID: 10014`, CD: 8.0s): Đòn kế tiếp tấn công vào huyết mạch của địch khiến địch mất máu \ntrong 1 khoảng thời gian
  - **Kỹ năng 4 — Tàn Sát** (`ID: 10015`, CD: 12.0s): Gây ra sát thương vật lý cho tất cả quân địch xung quanh
  - **Kỹ năng 5 — Bắt Giữ** (`ID: 10016`, CD: 13.0s): Trong 1 khoảng thời gian sẽ triệt tiêu 1 ít hộ giáp của địch

### 2. Annie (ID: `1002`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 1★ | **Asset**: `heroname21`
- **Mô tả**: Hàng giữa - tấn công gây sát thương phép cho xung quanh, triệu hồi Tibers đến trợ chiến.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Triệu Hồi: Tibbers** (`ID: 10023`, Bị động / Tự động): Annie gọi chú gấu Tibber của mình ra gây sát thương phép trong phạm vi nhỏ
  - **Đánh thường — Tấn công thường** (`ID: 10021`, CD: 0.1s): Annie-Tấn công thường
  - **Kỹ năng 2 — Hỏa Cuồng** (`ID: 10022`, Bị động / Tự động): Tấn công kỹ năng có tỷ lệ khiến địch choáng
  - **Kỹ năng 3 — Thiêu Cháy** (`ID: 10024`, CD: 10.0s): Phóng lửa gây sát thương lên các mục tiêu trong phạm vi
  - **Kỹ năng 4 — Hỏa Cầu** (`ID: 10025`, CD: 7.0s): Annie phóng cầu lửa thiêu cháy mục tiêu
  - **Kỹ năng 5 — Khiên Lửa** (`ID: 10026`, Bị động / Tự động): Gia tăng Giáp và Kháng Phép của Annie

### 3. Syndra (ID: `1003`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 2★ | **Asset**: `heroname16`
- **Mô tả**: Hàng giữa - tấn công phép, có rất nhiều kỹ năng AOE, liên tục phóng ra quả cầu hư không sát thương kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bùng Nổ sức Mạnh** (`ID: 10033`, Bị động / Tự động): Syndra oanh tạc 1 tướng địch với tất cả những Quả Cầu Bóng Tối của cô.
  - **Đánh thường — Tấn công thường** (`ID: 10031`, CD: 0.1s): Syndra-Tấn công thường
  - **Kỹ năng 2 — Quét Tan Kẻ Yếu** (`ID: 10032`, Bị động / Tự động): Tấn công kỹ năng sẽ tạo thêm sát thương cho địch
  - **Kỹ năng 3 — Quả Cầu Bóng Tối** (`ID: 10034`, CD: 6.0s): Syndra tạo ra một Quả Cầu Bóng Tối gây sát thương phép lên 1 phạm vi nhỏ
  - **Kỹ năng 4 — Ý Lực** (`ID: 10035`, CD: 9.0s): Syndra ném ra 1 Quả cầu Bóng Tối gây sát thương phép lên 1 phạm vi nhỏ
  - **Kỹ năng 5 — Tối Thượng** (`ID: 10036`, CD: 11.0s): Syndra ném ra các Quả Cầu Bóng Tối và gây sát thương phép. \nNạn nhân bị Quả Cầu Bóng Tối va phải sẽ bị choáng.

### 4. Ahri (ID: `1004`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 1★ | **Asset**: `heroname02`
- **Mô tả**: Hàng giữa - tấn công phép, giỏi mê hoặc đối thủ, điều khiển ngọc gây sát thương nặng cho kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Phi Hồ** (`ID: 10043`, Bị động / Tự động): Ahri lao về phía trước 3 lần và bắn ra các luồng sét sát thương 3 tướng \ncạnh bên
  - **Đánh thường — Tấn công thường** (`ID: 10041`, CD: 0.1s): Ahri-Tấn công thường
  - **Kỹ năng 2 — Hút Hồn** (`ID: 10042`, Bị động / Tự động): Ahri sẽ được hồi máu nếu tấn công kỹ năng trúng địch
  - **Kỹ năng 3 — Quả Cầu Ma Thuật** (`ID: 10044`, CD: 9.0s): Ahri phóng ra viên ngọc của mình và gây ra sát thương phép
  - **Kỹ năng 4 — Lửa Hồ Li** (`ID: 10045`, CD: 8.0s): Ahri tung ra ba ngọn lửa hồ li gây ra sát thương phép lên mục tiêu phía trước
  - **Kỹ năng 5 — Hôn Gió** (`ID: 10046`, CD: 12.0s): Ahri hôn gió gây sát thương và mê hoặc kẻ địch trúng phải

### 5. Soraka (ID: `1005`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 1★ | **Asset**: `heroname28`
- **Mô tả**: Ở hàng sau hỗ trợ. Có thể hồi máu cho đồng đội và triệu hoán mưa sao băng sát thương kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Nguyện Ước** (`ID: 10053`, Bị động / Tự động): Soraka mang đến niềm hi vọng cho đồng đội \nNgay lập tức hồi một lượng máu lớn cho bản thân và đồng đội
  - **Đánh thường — Tấn công thường** (`ID: 10051`, CD: 0.1s): Soraka-Tấn công thường
  - **Kỹ năng 2 — Cứu Rỗi** (`ID: 10052`, Bị động / Tự động): Tăng hiệu quả hồi máu cho kỹ năng trị thương của Soraka
  - **Kỹ năng 3 — Tinh Tú Hộ Mệnh** (`ID: 10054`, CD: 10.0s): Soraka hồi máu và tăng giáp cho mục tiêu trong một thời gian ngắn.
  - **Kỹ năng 4 — Thẩm Thấu** (`ID: 10055`, CD: 7.0s): Sát thương và làm câm lặng kẻ địch trong thời gian ngắn.
  - **Kỹ năng 5 — Sao Rơi** (`ID: 10056`, CD: 12.0s): Một cơn mưa sao băng rơi từ bầu trời khiến tất cả kẻ địch xung quanh \nchịu sát thương phép và bị giảm kháng phép tạm thời.

### 6. Karthus (ID: `1006`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname03`
- **Mô tả**: Hàng giữa - tấn công phép, gây ra sát thương phép cực lớn cho toàn quân địch
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Khúc Gọi Hồn** (`ID: 10063`, Bị động / Tự động): Karthus gây sát thương phép lên toàn quân địch
  - **Đánh thường — Tấn công thường** (`ID: 10061`, CD: 0.1s): Karthus-Tấn công thường
  - **Kỹ năng 2 — Vong Hồn** (`ID: 10062`, Bị động / Tự động): Khi chết đi Karthus tiến vào trạng thái vong hồn cho phép hắn tiếp tục \nchiến đấu
  - **Kỹ năng 3 — Ô Uế** (`ID: 10064`, CD: 13.0s): Karthus phóng chưởng sát thương phép lên tất cả kẻ địch trong phạm vi \n(hiệu quả 3 lần)
  - **Kỹ năng 4 — Tàn Phá** (`ID: 10065`, CD: 8.0s): Karthus phóng thích 1 phong ấn gây sát thương phép cực lớn lên mục tiêu
  - **Kỹ năng 5 — Bức Tường Đau Đớn** (`ID: 10066`, Bị động / Tự động): Karthus phóng chưởng làm giảm kháng phép mục tiêu

### 7. Ashe (ID: `1007`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 1★ | **Asset**: `heroname37`
- **Mô tả**: Hàng sau - tấn công vật lý, có nhiều loại kỹ năng giúp tăng tấn công và khống chế kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Đại Băng Tiễn** (`ID: 10073`, Bị động / Tự động): Ashe bắn ra một mũi tên băng giá. \nNếu bắn trúng tướng địch sẽ gây sát thương và làm choáng nạn nhân
  - **Đánh thường — Tấn công thường** (`ID: 10071`, CD: 0.1s): Ashe-Tấn công thường
  - **Kỹ năng 2 — Tập Trung** (`ID: 10072`, Bị động / Tự động): Tăng tỷ lệ bạo kích cho tấn công thường
  - **Kỹ năng 3 — Thất Tiễn Xạ** (`ID: 10074`, CD: 8.0s): Ashe bắn vài mũi tên thành hình nón gây tăng sát thương
  - **Kỹ năng 4 — Câm lặng** (`ID: 10075`, CD: 8.0s): Khiến một vài mục tiêu rơi vào trạng thái câm lặng \n(không thể thi triển kỹ năng có sát thương phép)
  - **Kỹ năng 5 — Băng Tiễn** (`ID: 10076`, Bị động / Tự động): Tăng lực tấn công cho toàn đội

### 8. Nidalee (ID: `1008`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 2★ | **Asset**: `heroname23`
- **Mô tả**: Ở hàng sau hỗ trợ. Triệu hồi báo vàng đến trợ chiến và hồi máu cho đồng đội.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Lốt Báo** (`ID: 10083`, Bị động / Tự động): Nidalee triệu hồi 1 con báo giúp cô tấn công địch
  - **Đánh thường — Tấn công thường** (`ID: 10081`, CD: 0.1s): Nidalee-Tấn công thường
  - **Kỹ năng 2 — Rình Rập** (`ID: 10082`, Bị động / Tự động): Tăng tốc độ tấn công thường của Nidalee
  - **Kỹ năng 3 — Sức Mạnh Hoang Dã / Vả** (`ID: 10084`, CD: 12.0s): Nidalee triệu tập tinh linh của loài báo để hồi máu cho đồng đội
  - **Kỹ năng 4 — Phóng Lao / Cắn Xé** (`ID: 10085`, CD: 8.0s): Nidalee phóng một mũi lao gai vào mục tiêu \ngây sát thương cho nạn nhân trúng phải
  - **Kỹ năng 5 — Đặt Bẫy / Vồ** (`ID: 10086`, Bị động / Tự động): Giảm kháng phép và phòng ngự của toàn quân địch

### 9. Brand (ID: `1009`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 2★ | **Asset**: `heroname17`
- **Mô tả**: Hàng giữa - tấn công phép, dùng lửa tấn công địch, giỏi về gây sát thương AOE.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bão Lửa** (`ID: 10093`, Bị động / Tự động): Brand phóng ra một chùm lửa xoắn ốc \ngây sát thương phép mỗi lần nảy lên các mục tiêu
  - **Đánh thường — Tấn công thường** (`ID: 10091`, CD: 0.1s): Brand-Tấn công thường
  - **Kỹ năng 2 — Bỏng** (`ID: 10092`, Bị động / Tự động): Các kỹ năng của Brand khiến mục tiêu bị bỏng \ngây sát thương phép trong 1 khoảng thời gian
  - **Kỹ năng 3 — Bùng Cháy** (`ID: 10094`, CD: 7.0s): Brand thiêu cháy mục tiêu và gây sát thương phép lên 1 phạm vi nhỏ
  - **Kỹ năng 4 — Vệt Lửa** (`ID: 10095`, CD: 10.0s): Brand phóng quả cầu lửa gây sát thương phép cho mục tiêu
  - **Kỹ năng 5 — Cột Lửa** (`ID: 10096`, CD: 12.0s): Brand tạo ra một cột lửa và gây sát thương phép lên kẻ địch \ntrong vùng ảnh hưởng

### 10. Aatrox (ID: `1010`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 1★ | **Asset**: `heroname22`
- **Mô tả**: Hàng trước - tấn công vật lý, giỏi đột nhập vào trận địch, có thể hồi sinh 1 lần sau khi chết
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Tuyệt Diệt** (`ID: 10103`, Bị động / Tự động): Aatrox hút máu và gây sát thương lên quân địch \nđồng thời Aatrox được tăng cao tốc độ đánh và lực tấn công
  - **Đánh thường — Tấn công thường** (`ID: 10101`, CD: 0.1s): Aatrox-Tấn công thường
  - **Kỹ năng 2 — Bể Máu** (`ID: 10102`, Bị động / Tự động): Aatrox sẽ có 1 lần hồi sinh sau khi chết
  - **Kỹ năng 3 — Khát Máu / Nợ Máu** (`ID: 10104`, CD: 8.0s): Aatrox sẽ gây thêm sát thương cho kẻ đánh trúng \nnhưng cái giá phải trả là sử dụng máu của chính hắn
  - **Kỹ năng 4 — Lưỡi Gươm Đọa Đày** (`ID: 10105`, CD: 10.0s): Aatrox phóng thích kiếm khí gây sát thương lên tất cả kẻ địch trúng phải
  - **Kỹ năng 5 — Không Kích Hắc Ám** (`ID: 10106`, CD: 12.0s): Aatrox bay lên rồi dậm xuống tại vị trí đã chọn \n gây sát thương và hất những kẻ địch cạnh bên

### 11. Lulu (ID: `1011`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname08`
- **Mô tả**: Ở hàng sau hỗ trợ. Tinh thông nhiều loại kỹ năng hỗ trợ giúp tăng thực lực của toàn đội.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Khổng Lồ Hóa** (`ID: 10113`, Bị động / Tự động): Lulu hóa lớn một đồng minh và tăng cho mục tiêu một lượng máu lớn
  - **Đánh thường — Tấn công thường** (`ID: 10111`, CD: 0.1s): Lulu-Tấn công thường
  - **Kỹ năng 2 — Bạn Đồng Hành Pix** (`ID: 10112`, Bị động / Tự động): Pix là một tinh linh đồng hành cùng Lulu \nPix sẽ bắn ra những tia lửa ma thuật vào các mục tiêu Lulu tấn công
  - **Kỹ năng 3 — Biến Hóa** (`ID: 10114`, CD: 8.0s): Biến 1 tướng địch thành động vật khiến hắn không thể tấn công \nhoặc thi triển kỹ năng
  - **Kỹ năng 4 — Ngọn Thương Ánh Sáng** (`ID: 10115`, CD: 10.0s): Pix và Lulu thay nhau bắn các tia chớp sát thương kẻ địch trúng phải
  - **Kỹ năng 5 — Giúp Nào Pix!** (`ID: 10116`, Bị động / Tự động): Tăng lực tấn công cho toàn quân ta

### 12. Lux (ID: `1012`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname10`
- **Mô tả**: Hàng giữa - sát thương phép, dùng ánh sáng ma tấn công địch, phù hợp đảm nhiệm tấn công phép.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Cầu Vồng Tối Thượng** (`ID: 10123`, Bị động / Tự động): Sau khi tích tụ năng lượng Lux bắn một dải sáng gây sát thương tất cả \nmục tiêu trong vùng ảnh hưởng
  - **Đánh thường — Tấn công thường** (`ID: 10121`, CD: 0.1s): Lux-Tấn công thường
  - **Kỹ năng 2 — Soi Rọi** (`ID: 10122`, Bị động / Tự động): Thêm sát thương phép cho mỗi lần thi triển kỹ năng
  - **Kỹ năng 3 — Khóa Ánh Sáng** (`ID: 10124`, CD: 10.0s): Lux phóng 1 quả cầu ánh sáng làm trói chân và gây sát thương mục tiêu
  - **Kỹ năng 4 — Quả Cầu Ánh Sáng** (`ID: 10125`, CD: 12.0s): Bắn 1 vòng xoáy năng lượng sát thương mục tiêu trong phạm vi
  - **Kỹ năng 5 — Lăng Kính Phòng Hộ** (`ID: 10126`, Bị động / Tự động): Tăng phòng phép và phòng vật lý cho toàn quân

### 13. Volibear (ID: `1013`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname35`
- **Mô tả**: Khả năng hồi phục và gây sát thương đều tốt. Phù hợp đứng ở hàng trước làm Giáp cho cả đội
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Vuốt Sấm Sét** (`ID: 10133`, Bị động / Tự động): Volibear tập trung sức mạnh của những cơn giông tố \nphóng sấm sét và gây sát thương lên cả những kẻ địch cạnh bên mục tiêu
  - **Đánh thường — Tấn công thường** (`ID: 10131`, CD: 0.1s): Volibear-Tấn công thường
  - **Kỹ năng 2 — Đứa Con Của Bão** (`ID: 10132`, Bị động / Tự động): Tăng cao thuộc tính hồi máu của Volibear
  - **Kỹ năng 3 — Nổi Điên** (`ID: 10134`, CD: 9.0s): Volibear gầm lên và gây sát thương vật lý lên kẻ địch xung quanh
  - **Kỹ năng 4 — Truy Kích** (`ID: 10135`, CD: 14.0s): Gia tăng tốc độ di chuyển khi truy kích đối phương \nvà kẻ địch bị tấn công sẽ bị hất văng lên
  - **Kỹ năng 5 — Sấm Gầm** (`ID: 10136`, Bị động / Tự động): Tấn công thường sẽ giúp tăng thêm tốc độ cho Volibear

### 14. Udyr (ID: `1014`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname27`
- **Mô tả**: Hàng trước - tấn công vật lý, giỏi toàn diện, thân hình linh hoạt có thể liên tục tấn công địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Võ Gấu** (`ID: 10143`, Bị động / Tự động): Udyr gây sát thương và làm choáng địch
  - **Đánh thường — Tấn công thường** (`ID: 10141`, CD: 0.1s): Udyr-Tấn công thường
  - **Kỹ năng 2 — Sự Linh Hoạt Của Khỉ** (`ID: 10142`, Bị động / Tự động): Mỗi lần sử dụng kỹ năng sẽ tăng tốc độ tấn công cho Udyr \n(có thể cộng dồn 3 lần)
  - **Kỹ năng 3 — Võ Phượng Hoàng** (`ID: 10144`, CD: 8.0s): Udyr phóng ra các luồng sóng lửa gây sát thương lên kẻ địch xung quanh
  - **Kỹ năng 4 — Võ Hổ** (`ID: 10145`, CD: 16.0s): Udyr tăng cao tốc độ tấn công và sức mạnh trong thời gian ngắn
  - **Kỹ năng 5 — Võ Rùa** (`ID: 10146`, CD: 22.0s): Udyr hồi máu trong thời gian ngắn

### 15. Teemo (ID: `1015`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname04`
- **Mô tả**: Hàng sau - tấn công phép, dùng thủ đoạn khiến kẻ địch trúng độc, né đòn giỏi.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bẫy Độc Noxus** (`ID: 10153`, Bị động / Tự động): Nấm độc bộc phát sát thương toàn quân địch
  - **Đánh thường — Tấn công thường** (`ID: 10151`, CD: 0.1s): Teemo-Tấn công thường
  - **Kỹ năng 2 — Ngụy Trang** (`ID: 10152`, Bị động / Tự động): Khả năng tàng hình trong trạng thái đứng yên giúp Teemo tăng né đòn
  - **Kỹ năng 3 — Bắn Độc** (`ID: 10154`, Bị động / Tự động): Mỗi đòn đánh của Teemo sẽ làm mục tiêu nhiễm độc \nvà chịu sát thương liên tiếp trong 4 giây
  - **Kỹ năng 4 — Phi Tiêu Mù** (`ID: 10155`, CD: 10.0s): Gây sát thương lên mục tiêu đồng thời khiến nạn nhân bị mù trong thời gian ngắn
  - **Kỹ năng 5 — Chạy Lẹ** (`ID: 10156`, Bị động / Tự động): Teemo tăng tốc độ né đòn của bản thân

### 16. Twitch (ID: `1016`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 2★ | **Asset**: `heroname18`
- **Mô tả**: Hàng sau - tấn công vật lý, tấn công kèm theo hiệu quả trúng độc, núp trong bóng tối đột kích địch
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Chuột Chít Chíu Chíu** (`ID: 10163`, Bị động / Tự động): Twitch nhắm mắt lại rồi bắn nỏ liên tục \n gây những cú bắn sát thương cực lớn lên mục tiêu
  - **Đánh thường — Tấn công thường** (`ID: 10161`, CD: 0.1s): Twitch-Tấn công thường
  - **Kỹ năng 2 — Độc Chết Người** (`ID: 10162`, Bị động / Tự động): Twitch tấn công thường khiến mục tiêu bị trúng độc \nvà phải chịu sát thương mỗi giây (tối đa cộng dồn 6 lần)
  - **Kỹ năng 3 — Bắn Độc** (`ID: 10164`, CD: 8.0s): Twitch khởi động chất độc trên người khiến độc gây sát thương lớn cho mục tiêu
  - **Kỹ năng 4 — Độc Suy Nhược** (`ID: 10165`, CD: 9.0s): Twitch quẳng độc gây nổ trong một khu vực khiến mục tiêu trong \nphạm vi chịu sát thương và thi triển độc tố 2 tầng tử vong
  - **Kỹ năng 5 — Mai Phục** (`ID: 10166`, Bị động / Tự động): Tăng tốc độ di chuyển

### 17. Garen (ID: `1017`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 1★ | **Asset**: `heroname29`
- **Mô tả**: Tướng phòng hàng trước, dùng thân hình cường tráng bảo vệ đồng đội, dùng thanh kiếm to trừng trị tà ác.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Công Lí Demacia** (`ID: 10173`, Bị động / Tự động): Garen kêu gọi sức mạnh của Demacia giúp tung ra đòn kết liễu tướng đối phương
  - **Đánh thường — Tấn công thường** (`ID: 10171`, CD: 0.1s): Garen-Tấn công thường
  - **Kỹ năng 2 — Bền Bỉ** (`ID: 10172`, Bị động / Tự động): Thuộc tính hồi máu của Garen tăng cao
  - **Kỹ năng 3 — Phán Quyết** (`ID: 10174`, CD: 12.0s): Garen thực hiện một vũ điệu tử thần bằng thanh kiếm của mình \nđồng thời gây sát thương lên mục tiêu xung quanh
  - **Kỹ năng 4 — Đòn Quyết Định** (`ID: 10175`, CD: 8.0s): Garen bộc phá gây thêm sát thương và làm câm lặng nạn nhân
  - **Kỹ năng 5 — Lòng Dũng Cảm** (`ID: 10176`, Bị động / Tự động): Garen được tự tăng Giáp và Kháng Phép

### 18. Malphite (ID: `1018`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname06`
- **Mô tả**: Tướng phòng hàng trước, có năng lực không chế lớn mạnh, sức mạnh to lớn có thể làm tan nát tảng đá to.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Không Thể Cản Phá** (`ID: 10183`, Bị động / Tự động): Malphite lao đến một vị trí gây ra sát thương phép \nvà làm choáng những kẻ địch trong vùng ảnh hưởng
  - **Đánh thường — Tấn công thường** (`ID: 10181`, CD: 0.1s): Malphite-Tấn công thường
  - **Kỹ năng 2 — Giáp Hoa Cương** (`ID: 10182`, Bị động / Tự động): Malphite được tăng giới hạn máu
  - **Kỹ năng 3 — Nắm Đấm Dung Nham** (`ID: 10184`, CD: 8.0s): Malphite kích hoạt Nắm Đấm Dung Nham tăng mạnh chỉ số giáp \nvà sát thương vật lí trong 1 khoảng thời gian ngắn
  - **Kỹ năng 4 — Dậm Đất** (`ID: 10185`, CD: 7.0s): Malphite đập mạnh xuống mặt đất tạo một vụ chấn động \ngây một lượng sát thương lên kẻ địch
  - **Kỹ năng 5 — Mảnh Vỡ Địa Chấn** (`ID: 10186`, CD: 9.0s): Malphite sử dụng phép thuật nguyên thủy bắn một mảnh vỡ mặt đất \nđể gây sát thương lên kẻ địch

### 19. Alistar (ID: `1019`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname19`
- **Mô tả**: Tướng phòng hàng trước, có nhiều loại kỹ năng không chế, đặc biệt là khả năng phòng ngự vô cùng cao
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Nghiền Nát** (`ID: 10193`, Bị động / Tự động): Alistar dậm xuống đất gây sát thương phép lên tất cả kẻ địch xung quanh \nvà hất chúng lên không trung khiến chúng bị choáng
  - **Đánh thường — Tấn công thường** (`ID: 10191`, CD: 0.1s): Alistar-Tấn công thường
  - **Kỹ năng 2 — Giày Xéo** (`ID: 10192`, Bị động / Tự động): Mỗi lần sử dụng kỹ năng sẽ sản sinh thêm sát thương
  - **Kỹ năng 3 — Bò Húc** (`ID: 10194`, CD: 16.0s): Alistar húc mục tiêu gây sát thương và hất văng nạn nhân đi
  - **Kỹ năng 4 — Tiếng Gầm Chiến Thắng** (`ID: 10195`, CD: 7.0s): Alistar gầm lên tiếng thét uy lực rồi hồi máu cho bản thân và đồng đội xung quanh
  - **Kỹ năng 5 — Bất Khuất** (`ID: 10196`, Bị động / Tự động): Tăng tấn công; hộ giáp và kháng phép

### 20. Sivir (ID: `1020`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname34`
- **Mô tả**: Hàng sau - tấn công vật lý, ném bánh răng tấn công kẻ địch, có kỹ năng giúp tăng thuộc tính
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bu-mê-răng** (`ID: 10203`, Bị động / Tự động): Sivir ném vũ khí của mình như boomerang do đó gây sát thương 2 lần cho kẻ địch
  - **Đánh thường — Tấn công thường** (`ID: 10201`, CD: 0.1s): Sivir-Tấn công thường
  - **Kỹ năng 2 — Bước Chân Uyển Chuyển** (`ID: 10202`, Bị động / Tự động): Sivir đươc tăng thêm lực tấn công
  - **Kỹ năng 3 — Khiên Chống Phép** (`ID: 10204`, CD: 12.0s): Tạo ra một lớp bảo vệ ma thuật có thể chặn tấn công của kẻ địch lên Sivir
  - **Kỹ năng 4 — Nảy Bật** (`ID: 10205`, CD: 9.0s): Mỗi cú đánh của Sivir sẽ nảy giữa các mục tiêu. Sát thương gây ra giảm dần đi \ntheo mỗi đơn vị trúng đòn
  - **Kỹ năng 5 — Săn Đuổi** (`ID: 10206`, Bị động / Tự động): Sivir dẫn đồng đội lao vào chiến trường và tăng cho họ lực tấn công

### 21. Ziggs (ID: `1021`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 1★ | **Asset**: `heroname09`
- **Mô tả**: Hàng giữa - tấn công phép, dùng bom tấn công địch, tung Siêu Bom Địa Ngục để hủy diệt chiến trường.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Siêu Bom Địa Ngục** (`ID: 10213`, Bị động / Tự động): Ziggs triển khai vũ khí tối thượng của mình - Siêu Bom Địa Ngục \nrồi ném đi một khoảng cách cực xa. Sát thương toàn quân địch
  - **Đánh thường — Tấn công thường** (`ID: 10211`, CD: 0.1s): Ziggs-Tấn công thường
  - **Kỹ năng 2 — Gây Cấn** (`ID: 10212`, Bị động / Tự động): Tấn công thường sẽ gây thêm sát thương phép thuật
  - **Kỹ năng 3 — Bom Nảy** (`ID: 10214`, CD: 7.0s): Ziggs quẳng ra một trái bom nảy gây sát thương phép
  - **Kỹ năng 4 — Gói Chất Nổ** (`ID: 10215`, CD: 9.0s): Ziggs quẳng ra quả mìn phát nổ gây sát thương phép
  - **Kỹ năng 5 — Bãi Mìn** (`ID: 10216`, Bị động / Tự động): Tăng sát thương kỹ năng

### 22. Thresh (ID: `1022`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname01`
- **Mô tả**: Ở hàng giữa hỗ trợ, có khả năng hồi máu, dùng linh hồn tăng hộ giáp và sát thương phép cho bản thân.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Án Tử** (`ID: 10223`, Bị động / Tự động): Trói chặt 1 mục tiêu rồi gây sát thương cực lớn lên mục tiêu
  - **Đánh thường — Tấn công thường** (`ID: 10221`, CD: 0.1s): Thresh-Tấn công thường
  - **Kỹ năng 2 — Đọa Đầy** (`ID: 10222`, Bị động / Tự động): Giáp và sát thương phép sẽ tăng dựa trên cấp
  - **Kỹ năng 3 — Con Đường Tăm Tối** (`ID: 10224`, CD: 9.0s): Thresh quẳng ra 1 cái lồng đèn giúp hồi máu cho đồng đội xung quanh
  - **Kỹ năng 4 — Lưỡi Hái Xoáy** (`ID: 10225`, CD: 11.0s): Xoáy xiềng xích sát thương kẻ địch trong phạm vi nhỏ
  - **Kỹ năng 5 — Đóng Hộp** (`ID: 10226`, Bị động / Tự động): Giảm kháng phép của mục tiêu

### 23. Nami (ID: `1023`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 1★ | **Asset**: `heroname31`
- **Mô tả**: Hàng sau - tấn công phép, triệu hồi thủy triều trợ chiến, dùng bong bóng và nước tấn công và đánh bay kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Sóng Thần** (`ID: 10233`, Bị động / Tự động): Tạo ra một cơn Sóng Thần khổng lồ hất văng kẻ địch; làm chậm \nvà sát thương các kẻ địch trúng phải
  - **Đánh thường — Tấn công thường** (`ID: 10231`, CD: 0.1s): Nami-Tấn công thường
  - **Kỹ năng 2 — Dậy Sóng** (`ID: 10232`, Bị động / Tự động): Tấn công kỹ năng đều tăng năng lượng cho bản thân
  - **Kỹ năng 3 — Thủy Triều** (`ID: 10234`, CD: 8.0s): Phóng ra một luồng nước nảy giữa kẻ địch \nvà gây ra sát thương phép lên kẻ địch
  - **Kỹ năng 4 — Thủy Ngục** (`ID: 10235`, CD: 10.0s): Bắn một cái bong bóng khổng lồ vào điểm đã chọn. \nGây sát thương và đánh bay nạn nhân
  - **Kỹ năng 5 — Ước Nguyện Tiên Cá** (`ID: 10236`, Bị động / Tự động): Tăng sát thương phép cho toàn quân

### 24. Varus (ID: `1024`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 2★ | **Asset**: `heroname36`
- **Mô tả**: Hàng sau - tấn công vật lý, xạ thủ đa tài, phù hợp vị trí tấn công chủ lực của cả đội
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Mũi Tên Xuyên Phá** (`ID: 10243`, Bị động / Tự động): Varus dồn sức bắn ra một mũi tên cực mạnh với sát thương cao
  - **Đánh thường — Tấn công thường** (`ID: 10241`, CD: 0.1s): Varus-Tấn công thường
  - **Kỹ năng 2 — Sức Mạnh Báo Thù** (`ID: 10242`, Bị động / Tự động): Tăng tốc độ tấn công
  - **Kỹ năng 3 — Sợi Xích Tội Lỗi** (`ID: 10244`, CD: 12.0s): Gây ra sát thương phép và làm đối phương choáng
  - **Kỹ năng 4 — Mưa Tên** (`ID: 10245`, CD: 8.0s): Varus bắn ra một làn mưa tên gây sát thương cho địch
  - **Kỹ năng 5 — Tên Độc** (`ID: 10246`, Bị động / Tự động): Tấn công thường sẽ gây thêm sát thương

### 25. Nocturne (ID: `1025`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname12`
- **Mô tả**: Hàng trước - tấn công vật lý, trong bóng tối áp sát và tấn công quân địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Hoang Tưởng** (`ID: 10253`, Bị động / Tự động): Noc làm choáng toàn quân địch và sát thương 1 tướng địch
  - **Đánh thường — Tấn công thường** (`ID: 10251`, CD: 0.1s): Nocturne-Tấn công thường
  - **Kỹ năng 2 — Lưỡi Dao Bóng Tối** (`ID: 10252`, Bị động / Tự động): Noc được trang bị thuộc tính hút máu
  - **Kỹ năng 3 — Hoàng Hôn Buông Xuống** (`ID: 10254`, CD: 12.0s): Nocturne phóng ra một thanh gươm bóng tối gây sát thương theo đường thẳng
  - **Kỹ năng 4 — Nỗi Kinh Hoàng Tột Độ** (`ID: 10255`, CD: 9.0s): Nocturne tạo ra 1 cơn ác mộng rồi tiếp tục sát thương mục tiêu
  - **Kỹ năng 5 — Bóng Đen Bao Phủ** (`ID: 10256`, Bị động / Tự động): Tăng kháng phép

### 26. Renekton (ID: `1026`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname13`
- **Mô tả**: Hàng trước - tấn công vật lý, có kỹ năng biến hình, có sức mạnh to lớn có thể tàn phá kẻ địch ở gần.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Thần Cá Sấu** (`ID: 10263`, Bị động / Tự động): Renekton hóa thành khổng lồ; tăng thêm máu \nvà gây sát thương lên các kẻ địch quanh
  - **Đánh thường — Tấn công thường** (`ID: 10261`, CD: 0.1s): Renekton-Tấn công thường
  - **Kỹ năng 2 — Đế Chế Cuồng Nộ** (`ID: 10262`, Bị động / Tự động): Renekton được tăng tỷ lệ bạo kích
  - **Kỹ năng 3 — Kẻ Săn Mồi Tàn Nhẫn** (`ID: 10264`, CD: 7.0s): Renekton chém vào mục tiêu 2 nhát \n gây sát thương vật lí mức độ vừa phải và làm choáng
  - **Kỹ năng 4 — Vũ Điệu Cá Sấu** (`ID: 10265`, CD: 10.0s): Renekton vung vũ khí của hắn gây sát thương vật lí \nmức độ vừa phải vào các mục tiêu xung quanh
  - **Kỹ năng 5 — Cắt và Xắt** (`ID: 10266`, CD: 12.0s): Renekton lao tới tấn công và làm giảm phòng ngự của mục tiêu

### 27. Cassiopeia (ID: `1027`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 2★ | **Asset**: `heroname33`
- **Mô tả**: Hàng giữa - sát thương phép, tất cả kỹ năng đều gây ra sát thương phép, thi triển kỹ năng giúp hồi năng lượng.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Hóa Đá** (`ID: 10273`, Bị động / Tự động): Cassiopeia phóng thích 1 vòng xoáy ma thuật từ đôi mắt \nkhiến hóa đá kẻ địch trong phạm vi
  - **Đánh thường — Tấn công thường** (`ID: 10271`, CD: 0.1s): Cassiopeia-Tấn công thường
  - **Kỹ năng 2 — Nhịp Điệu Tử Thần** (`ID: 10272`, Bị động / Tự động): Mỗi lần thi triển kỹ năng đều giúp tăng thêm năng lượng
  - **Kỹ năng 3 — Nanh Độc** (`ID: 10274`, CD: 7.0s): Cassiopeia dùng răng độc tấn công và gây sát thương phép lên mục tiêu
  - **Kỹ năng 4 — Vụ Nổ Độc Hại** (`ID: 10275`, CD: 9.0s): Cassiopeia phóng độc gây sát thương lớn vào 1 khu vực
  - **Kỹ năng 5 — Chướng Khí** (`ID: 10276`, CD: 12.0s): Cassiopeia phóng 1 đám mây độc hại gây sát thương phép

### 28. Fiddlesticks (ID: `1028`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 1★ | **Asset**: `heroname32`
- **Mô tả**: Hàng giữa - tấn công phép, liên tục hút máu của mục tiêu, có thể khiến kẻ địch trong phạm vi hoảng sợ và câm lặng
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bão Quạ** (`ID: 10283`, Bị động / Tự động): 1 đám quạ bay quanh Fiddlesticks gây sát thương mỗi giây lên kẻ địch \ntrong vùng ảnh hưởng
  - **Đánh thường — Tấn công thường** (`ID: 10281`, CD: 0.1s): Fiddlesticks-Tấn công thường
  - **Kỹ năng 2 — Kinh Hoàng** (`ID: 10282`, Bị động / Tự động): Những kẻ địch cạnh bên bị giảm kháng phép
  - **Kỹ năng 3 — Hút Máu** (`ID: 10284`, CD: 9.0s): Gây sát thương phép lên mục tiêu \nvà hút máu mục tiêu chuyển thành máu bản thân
  - **Kỹ năng 4 — Khiếp Hãi** (`ID: 10285`, CD: 12.0s): Khiến cho một kẻ địch bị hoảng sợ. \nTăng phòng ngự và giảm kháng phép
  - **Kỹ năng 5 — Cơn Gió Đen** (`ID: 10286`, CD: 8.0s): Chưởng 1 luồng gió độc lên kẻ địch và nảy sang mục tiêu cạnh bên \ngây sát thương và làm câm lặng nạn nhân

### 29. Morgana (ID: `1029`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname14`
- **Mô tả**: Hàng giữa - tấn công phép, thiên về phép thuật, có thể dùng pháp thuật hút máu địch và hồi máu cho bản thân
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Trói Hồn** (`ID: 10293`, Bị động / Tự động): Sát thương và làm choáng toàn quân địch bằng những sợi xích bóng tối
  - **Đánh thường — Tấn công thường** (`ID: 10291`, CD: 0.1s): Morgana-Tấn công thường
  - **Kỹ năng 2 — Lực Hút Tâm Linh** (`ID: 10292`, Bị động / Tự động): Morgana sở hữu khả năng hút máu. \nHồi máu cho bản thân dựa trên tỷ lệ sát thương phép thuật gây ra cho đối phương
  - **Kỹ năng 3 — Khóa Bóng Tối** (`ID: 10294`, CD: 10.0s): Morgana phóng ra một quả cầu năng lượng đen gây sát thương phép \nvà trói buộc nạn nhân trúng phải
  - **Kỹ năng 4 — Vùng Đất Chết** (`ID: 10295`, CD: 12.0s): Khiến vùng đất bị ám, kẻ địch đứng trong đó nhận sát thương liên tục
  - **Kỹ năng 5 — Khiên Đen** (`ID: 10296`, Bị động / Tự động): Tăng kháng phép cho toàn bộ đồng đội

### 30. Rumble (ID: `1030`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname25`
- **Mô tả**: Hàng trước - sát thương phép, điều khiển máy móc để chiến đấu, có thể gây sát thương cho 1 khu vực
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Mưa Tên Lửa** (`ID: 10303`, Bị động / Tự động): Rumble khai hỏa một loạt tên lửa tạo ra một thảm lửa gây sát thương \nlên các kẻ địch trong phạm vi
  - **Đánh thường — Tấn công thường** (`ID: 10301`, CD: 0.1s): Rumble-Tấn công thường
  - **Kỹ năng 2 — Khổng Lồ Bãi Rác** (`ID: 10302`, Bị động / Tự động): Mỗi lần thi triển kỹ năng sẽ làm tăng sát thương
  - **Kỹ năng 3 — Lao Móc Điện** (`ID: 10304`, CD: 7.0s): Rumble bắn ra luồng điện gây sát thương phép lên mục tiêu
  - **Kỹ năng 4 — Súng Phun Lửa** (`ID: 10305`, CD: 9.0s): Rumble đốt cháy các kẻ địch trước mặt hắn\n gây sát thương hình nón theo mỗi giây
  - **Kỹ năng 5 — Khiên Phế Liệu** (`ID: 10306`, Bị động / Tự động): Rumble dựng lên một tấm khiên giúp tăng máu.

### 31. Taric (ID: `1031`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname15`
- **Mô tả**: Ở hàng trước hỗ trợ, giỏi trợ giúp cho đồng đội, và có năng lực phòng ngự rất tốt
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Tỏa Sáng Rực Rỡ** (`ID: 10313`, Bị động / Tự động): Taric nện búa lên mặt đất gây sát thương kẻ địch xung quanh
  - **Đánh thường — Tấn công thường** (`ID: 10311`, CD: 0.1s): Taric-Tấn công thường
  - **Kỹ năng 2 — Luyện Ngọc** (`ID: 10312`, Bị động / Tự động): Tấn công thường sẽ giúp tăng thêm năng lượng
  - **Kỹ năng 3 — Khích Lệ** (`ID: 10314`, CD: 8.0s): Taric vận dụng sức mạnh từ lòng đất hồi máu cho bản thân và 1 đồng minh
  - **Kỹ năng 4 — Ánh Sáng** (`ID: 10315`, CD: 11.0s): Taric phóng ra một quả cầu ánh sáng làm choáng và sát thương nạn nhân
  - **Kỹ năng 5 — Tan Vỡ** (`ID: 10316`, Bị động / Tự động): Tăng tấn công và sát thương phép thuật cho toàn quân

### 32. Trundle (ID: `1032`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 1★ | **Asset**: `heroname30`
- **Mô tả**: Hàng trước - tấn công vật lý, có năng lực hút máu khá tốt và có kỹ năng giúp tăng cao năng lực của bản thân.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Cột Băng** (`ID: 10323`, Bị động / Tự động): Trundle tạo ra một cột băng tại vị trí đã chọn \n làm choáng kẻ địch xung quanh cột băng
  - **Đánh thường — Tấn công thường** (`ID: 10321`, CD: 0.1s): Trundle-Tấn công thường
  - **Kỹ năng 2 — Cống Phẩm Đại Vương** (`ID: 10322`, Bị động / Tự động): Trundle nhận được thuộc tính hút máu
  - **Kỹ năng 3 — Chinh Phục** (`ID: 10324`, CD: 9.0s): Trundle lập tức đánh cắp một số phần trăm máu của mục tiêu
  - **Kỹ năng 4 — Vương Quốc Băng Hàn** (`ID: 10325`, CD: 20.0s): Trundle tạo ra 1 vùng trên mặt đất giúp gia tăng né đòn cho bản thân
  - **Kỹ năng 5 — Nhai Nuốt** (`ID: 10326`, Bị động / Tự động): Tăng bạo kích cho bản thân

### 33. Amumu (ID: `1033`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname26`
- **Mô tả**: Tướng phòng hàng trước, sát thương pháp thuật khá tốt, có thể làm Giáp chống đỡ cho toàn đội.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Giận Dữ** (`ID: 10333`, Bị động / Tự động): Amumu trói kẻ địch xung quanh bằng các dải băng \ngây sát thương và làm choáng kẻ địch
  - **Đánh thường — Tấn công thường** (`ID: 10331`, CD: 0.1s): Amumu-Tấn công thường
  - **Kỹ năng 2 — Cú Đập Nguyền Rủa** (`ID: 10332`, Bị động / Tự động): Các đòn đánh của Amumu làm giảm kháng phép của mục tiêu trong thời gian ngắn
  - **Kỹ năng 3 — Quăng Dải Băng** (`ID: 10334`, CD: 9.0s): Amumu quăng 1 dải băng gây sát thương và làm choáng mục tiêu
  - **Kỹ năng 4 — Lời Nguyền Xác Ướp** (`ID: 10335`, CD: 6.0s): Amumu có thể phóng cơn giận gây sát thương lên kẻ địch xung quanh
  - **Kỹ năng 5 — Tuyệt Vọng** (`ID: 10336`, CD: 12.0s): Kẻ địch xung quanh rơi vào trạng thái đau đớn tột cùng \nvà mất một số phần trăm máu tối đa của chúng mỗi giây

### 34. Caitlyn (ID: `1034`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname11`
- **Mô tả**: Hàng sau - tấn công vật lý, là xạ thủ giỏi, thi triển kỹ năng Bách Phát Bách Trúng gây sát thương chí mạng.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bách Phát Bách Trúng** (`ID: 10343`, Bị động / Tự động): Caitlyn ngắm cẩn thận cho một cú bắn chuẩn xác \ngây sát thương khủng khiếp lên 1 mục tiêu ở cự ly xa
  - **Đánh thường — Tấn công thường** (`ID: 10341`, CD: 0.1s): Caitlyn-Tấn công thường
  - **Kỹ năng 2 — Thiện Xạ** (`ID: 10342`, Bị động / Tự động): Tăng sát thương
  - **Kỹ năng 3 — Bắn Xuyên Táo** (`ID: 10344`, CD: 8.0s): Caitlyn tăng tốc độ bắn súng và gây sát thương vật lý theo đường thẳng
  - **Kỹ năng 4 — Lưới 90** (`ID: 10345`, CD: 10.0s): Caitlyn bắn ra một tấm lưới gây ra sát thương phép và làm mục tiêu lùi về sau
  - **Kỹ năng 5 — Bẫy Yordle** (`ID: 10346`, Bị động / Tự động): Tăng tốc độ nhanh nhẹn

### 35. Ezreal (ID: `1035`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 4★ | **Asset**: `heroname05`
- **Mô tả**: Hàng sau - tấn công vật lý, giỏi cả công kỹ năng và công thường, dùng mưa đạn tấn công toàn bộ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Cung Ánh Sáng** (`ID: 10353`, Bị động / Tự động): Ezreal niệm chú 1 giây rồi bắn ra một vòng cung ánh sáng cực mạnh \ngây sát thương phép lên mỗi kẻ địch bay xuyên qua
  - **Đánh thường — Tấn công thường** (`ID: 10351`, CD: 0.1s): Ezreal-Tấn công thường
  - **Kỹ năng 2 — Pháp Lực Gia Tăng** (`ID: 10352`, Bị động / Tự động): Tấn công trúng mục tiêu với bất cứ kỹ năng nào cũng sẽ giúp tăng tốc độ đánh
  - **Kỹ năng 3 — Phát Bắn Thần Bí** (`ID: 10354`, CD: 6.0s): Ezreal bắn một luồng sóng năng lượng gây sát thương vật lý \nlên tướng địch ở phía trước
  - **Kỹ năng 4 — Tinh Hoa Tuôn Chảy** (`ID: 10355`, CD: 13.0s): Ezreal bắn ra một dải năng lượng. \nNếu bắn trúng thì sẽ gây ra sát thương cho nạn nhân
  - **Kỹ năng 5 — Dịch Chuyển Cổ Học** (`ID: 10356`, Bị động / Tự động): Tăng né đòn

### 36. Riven (ID: `1036`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname07`
- **Mô tả**: Hàng trước - tấn công vật lý, nữ chiến sĩ toàn năng, làm tiên phong trong đội.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Lưỡi Kiếm Lưu Đày** (`ID: 10363`, Bị động / Tự động): Riven tăng cường sức mạnh vũ khí của mình bằng năng lượng. \nSau đó sử dụng kn Chém Gió công kích tầm xa cực mạnh.
  - **Đánh thường — Tấn công thường** (`ID: 10361`, CD: 0.1s): Riven-Tấn công thường
  - **Kỹ năng 2 — Kiếm Cổ Ngữ** (`ID: 10362`, Bị động / Tự động): Các kỹ năng của Riven tích tụ năng lượng cho thanh gươm của cô giúp \ntăng sát thương vật lí cho lần công thường sau.
  - **Kỹ năng 3 — Kình Lực** (`ID: 10364`, CD: 9.0s): Riven phóng chưởng sát thương và làm choáng kẻ địch xung quanh
  - **Kỹ năng 4 — Tam Bộ Kiếm** (`ID: 10365`, CD: 7.0s): Riven có thể tung ra một chuỗi những cú đánh cực mạnh thay thế \ncho tấn công thường
  - **Kỹ năng 5 — Xông Lên** (`ID: 10366`, Bị động / Tự động): Rumble dựng lên một tấm khiên giúp tăng máu.

### 37. Zyra (ID: `1037`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 2★ | **Asset**: `heroname24`
- **Mô tả**: Hàng giữa - tấn công phép, dùng gai nhọn trêu đùa kẻ địch, dùng phép thuật gây sát thương nhiều phạm vi.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Rễ Cây** (`ID: 10373`, Bị động / Tự động): Zyra gọi ra một bụi cây kì dị tại vị trí đã chọn \n gây sát thương phép lên những kẻ địch trong phạm vi
  - **Đánh thường — Tấn công thường** (`ID: 10371`, CD: 0.1s): Zyra-Tấn công thường
  - **Kỹ năng 2 — Gai Nổi Loạn** (`ID: 10372`, Bị động / Tự động): Khi Zyra bị tiêu diệt cô sẽ biến trở lại hình dạng loài cây. \nSau đó bắn gai về phía địch sát thương những nạn nhân trúng phải
  - **Kỹ năng 3 — Dây Gai** (`ID: 10374`, CD: 9.0s): Zyra gọi những sợi dây leo trồi lên từ mặt đất trói mục tiêu lại \ngây sát thương phép và bám vào chôn chân những kẻ bước ngang qua
  - **Kỹ năng 4 — Nở Rộ** (`ID: 10375`, CD: 12.0s): Zyra quẳng một bó gai vào vị trí đã chọn. Chỉ một lúc sau sẽ phát nổ \nvà bắn gai gây ra sát thương phép lên tất cả kẻ địch xung quanh
  - **Kỹ năng 5 — Xum Xuê** (`ID: 10376`, Bị động / Tự động): Tăng sát thương phép

### 38. Xerath (ID: `1038`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname38`
- **Mô tả**: Hàng sau - tấn công phép, có năng lượng to mạnh, dùng nhiều kiểu kỹ xảo sát thương hủy diệt kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Nghi Thức Ma Pháp** (`ID: 10383`, Bị động / Tự động): Khi thi triển tuyệt kỹ sẽ trở về hình dáng thật sau đó tấn công \ngây sát thương phép và làm choáng 3 mục tiêu
  - **Đánh thường — Tấn công thường** (`ID: 10381`, CD: 0.1s): Xerath-Tấn công thường
  - **Kỹ năng 2 — Áp Xung Năng Lượng** (`ID: 10382`, Bị động / Tự động): Xerath được tăng thêm phòng ngự
  - **Kỹ năng 3 — Xung Kích Năng Lượng** (`ID: 10384`, CD: 9.0s): Xerath phóng xung kích năng lượng gây sát thương phép cho mục tiêu \ntheo đường thẳng
  - **Kỹ năng 4 — Vụ Nổ Năng Lượng** (`ID: 10385`, CD: 7.0s): Bắn một dải năng lượng tầm xa \ngây sát thương phép lên tất cả mục tiêu trúng phải
  - **Kỹ năng 5 — Điện Tích Cầu** (`ID: 10386`, CD: 12.0s): Xerath phóng ra 1 quả cầu ma thuật gây sát thương phép \nvà làm choáng mục tiêu xa bản thân nhất

### 39. Vayne (ID: `1039`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 4★ | **Asset**: `heroname39`
- **Mô tả**: Hàng sau - tấn công vật lý, Mũi Tên Bạc có sức phá hoại khổng lồ, đến thời điểm cực đỉnh còn giúp tăng cao lực chiến.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Giờ Khắc Cuối Cùng** (`ID: 10393`, Bị động / Tự động): Trong thời khắc quyết định Vayne ở trạng thái tàng hình \nvà không bị ảnh hưởng của tấn công thường và kỹ năng. \nHết tàng hình thì tăng tốc độ đánh và lực tấn công
  - **Đánh thường — Tấn công thường** (`ID: 10391`, CD: 0.1s): Vayne-Tấn công thường
  - **Kỹ năng 2 — Thợ Săn Bóng Đêm** (`ID: 10392`, Bị động / Tự động): Khi bị tấn công thường sẽ có tỷ lệ phản kích bằng kỹ năng Kết Án
  - **Kỹ năng 3 — Nhào Lộn** (`ID: 10394`, CD: 8.0s): Vayne nhào lộn và bắn 1 mũi tên chí mạng gây sát thương cho mục tiêu
  - **Kỹ năng 4 — Kết Án** (`ID: 10395`, CD: 10.0s): Vayne bắn một mũi tên cực đại vào mục tiêu gần mình nhất. \nGây sát thương vật lý và đẩy lùi nạn nhân
  - **Kỹ năng 5 — Mũi Tên Bạc** (`ID: 10396`, Bị động / Tự động): Vayne gắn vào đầu mũi tên một thứ kim loại quý hiếm có đặc tính trừ tà \ngiúp tăng thêm sát thương khi tấn công thường

### 40. Swain (ID: `1040`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname40`
- **Mô tả**: Hàng giữa - sát thương phép, dùng ma lực giam cầm kẻ địch, triệu hoán quạ tà hút HP kẻ địch trị liệu cho bản thân.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Chim Quỷ Hung Tợn** (`ID: 10403`, Bị động / Tự động): Swain biến thành một con quạ lớn sau đó triệu hồi 3 con quạ bay ra \ntấn công những kẻ gần nhất và tạo ra sát thương phép lên nạn nhân. \nĐồng thời hồi máu cho Swain dựa trên sát thương tạo ra.
  - **Đánh thường — Tấn công thường** (`ID: 10401`, CD: 0.1s): Swain-Tấn công thường
  - **Kỹ năng 2 — Chim Ăn Xác** (`ID: 10402`, Bị động / Tự động): Swain được hồi lại năng lượng bất cứ khi nào hắn tiêu diệt 1 đơn vị
  - **Kỹ năng 3 — Phá Sức** (`ID: 10404`, CD: 8.0s): Swain Swain lệnh cho con quạ của mình bay ra tấn công \n(tạo ra sát thương phép 3 đoạn) và giữ chân kẻ địch
  - **Kỹ năng 4 — Trói Buộc** (`ID: 10405`, CD: 10.0s): Swain gây ra sát thương phép lên 1 khu vực và giữ chân kẻ địch trong phạm vi
  - **Kỹ năng 5 — Tra Tấn** (`ID: 10406`, CD: 6.0s): Swain thi triển ma pháp lên mục tiêu khiến mục tiêu mất máu liên tục

### 41. Janna (ID: `1041`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname41`
- **Mô tả**: Ở hàng sau hỗ trợ, hồi máu và chúc phúc đồng đội, điểu khiển bão táp hất tung kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Gió Lốc** (`ID: 10413`, Bị động / Tự động): Tạo ra một cơn bão cực mạnh gây ra sát thương phép \nvà hất văng những kẻ địch ở phía trước
  - **Đánh thường — Tấn công thường** (`ID: 10411`, CD: 0.1s): Janna-Tấn công thường
  - **Kỹ năng 2 — Thuận Gió** (`ID: 10412`, Bị động / Tự động): Tăng số năng lượng mà đồng đội nhân được
  - **Kỹ năng 3 — Mắt Bão** (`ID: 10414`, CD: 7.0s): Janna tạo ra một hộ giáp cho 1 đồng đội có máu thấp nhất. \nHộ giáp giúp hồi máu và tăng sát thương
  - **Kỹ năng 4 — Gió Tây** (`ID: 10415`, CD: 10.0s): Janna vận dụng sức mạnh của gió để giảm tốc độ tấn công \nvà gây ra sát thương phép lên 1 mục tiêu
  - **Kỹ năng 5 — Gió Mùa** (`ID: 10416`, CD: 12.0s): Janna tạo ra 1 luồng gió bảo vệ và giúp hồi máu cho các đồng đội \nxung quanh bản thân

### 42. Yorick (ID: `1042`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 2★ | **Asset**: `heroname42`
- **Mô tả**: Hàng trước - tấn công vật lý, triệu hoán quỷ ma nuốt chửng kẻ địch, và dùng Điềm Báo Chết Chóc bảo vệ đồng đội yếu.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Điềm Báo Chết Chóc** (`ID: 10423`, Bị động / Tự động): Yorick tạo ra 1 bản sao linh hồn từ 1 đồng đội có máu ít nhất. \nBản sao linh hồn có kỹ năng và năng lượng giống bản chính nhưng chỉ có 60% \nnăng lực bản chính. Nếu bản chính bị tiêu diệt thì bản sao sẽ thay bản chính
  - **Đánh thường — Tấn công thường** (`ID: 10421`, CD: 0.1s): Yorick-Tấn công thường
  - **Kỹ năng 2 — Giao Kèo Ma Quỉ** (`ID: 10422`, Bị động / Tự động): Mỗi lần phóng thích 1 điềm báo sẽ giảm trừ vĩnh viễn sát thương \nsau này chịu phải
  - **Kỹ năng 3 — Điềm Báo Nạn Đói** (`ID: 10424`, CD: 8.0s): Gây sát thương cho tướng yếu nhất bên địch \nđồng thời hồi máu cho bản thân và gọi ra Yorick đói khát
  - **Kỹ năng 4 — Điềm Báo Bệnh Dịch** (`ID: 10425`, CD: 11.0s): Yorick gây sát thương phép lên 1 khu vực đồng thời gọi ra Yorick thối rữa
  - **Kỹ năng 5 — Điềm Báo Chiến Tranh** (`ID: 10426`, CD: 15.0s): Yorick sát thương lên 1 mục tiêu gần nhất và triệu hồi 1 linh hồn

### 43. Katarina (ID: `1043`)
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 4★ | **Asset**: `heroname43`
- **Mô tả**: Hàng trước - sát thương phép, tấn công quân địch trong chớp nhoáng bằng nhiều lưỡi đao sắc bén
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bông Sen Tử Thần** (`ID: 10433`, Bị động / Tự động): Katarina phóng đao cực nhanh vào tối đa 3 tướng địch cạnh bên \ntạo ra sát thương phép cực lớn
  - **Đánh thường — Tấn công thường** (`ID: 10431`, CD: 999.0s): Katarina-Tấn công thường
  - **Kỹ năng 2 — Tham Lam** (`ID: 10432`, CD: 0.1s): Mỗi lần tấn công thường đều giúp tăng năng lượng cho bản thân
  - **Kỹ năng 3 — Phi Dao** (`ID: 10434`, CD: 3.0s): Katarina phóng phi đao nảy xung quanh địch 4 lần tạo ra sát thương phép. \nNếu mục tiêu không bị tiêu diệt thì sẽ chuyển qua kỹ năng thuấn bộ
  - **Kỹ năng 4 — Ác Kiếm** (`ID: 10435`, CD: 6.0s): Katarina điều khiển những chiếc đao bay quanh người \n chúng sẽ gây sát thương phép lên tất cả kẻ địch trong vùng ảnh hưởng
  - **Kỹ năng 5 — Ám Sát** (`ID: 10436`, CD: 5.0s): Gây sát thương phép lên xung quanh và tăng kháng phép \n. Nếu không diệt được mục \ntiêu thì chuyển qua Thép Độ

### 44. Jax (ID: `1044`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname44`
- **Mô tả**: Hàng trước - tấn công vật lý, tấn công nhanh liên tục, phòng ngự có bài bản.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Sức Mạnh Bậc Thầy** (`ID: 10443`, Bị động / Tự động): Tăng cao kháng phép và phòng ngự bản thân
  - **Đánh thường — Tấn công thường** (`ID: 10441`, CD: 0.1s): Jax-Tấn công thường
  - **Kỹ năng 2 — Không Khoan Nhượng** (`ID: 10442`, Bị động / Tự động): Mỗi lần tấn công thường sẽ giúp Jax gia tăng tốc độ đánh \nvà tăng sát thương phép
  - **Kỹ năng 3 — Nhảy Và Nện** (`ID: 10444`, CD: 9.0s): Jax nhảy về phía mục tiêu và gây ra sát thương vật lý rất lớn
  - **Kỹ năng 4 — Phản Công** (`ID: 10445`, CD: 6.0s): Ở thế thủ trong 2 giây giúp tránh được tất cả những đòn đánh thường. \nVà sau khi kết thúc trạng thái này thì sẽ gây ra sát thương vật lý \ncho các mục tiêu xung quanh bản thân đồng thời làm choáng mục tiêu bị đánh trúng
  - **Kỹ năng 5 — Vận Sức** (`ID: 10446`, CD: 13.0s): Jax xuất chiêu cực nhanh và gây ra sát thương vật lý rất lớn

### 45. Corki (ID: `1045`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname45`
- **Mô tả**: Hàng sau - tấn công vật lý, có thể phóng ra những đầu đạn xuyên giáp 
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Tên Lửa Định Hướng** (`ID: 10453`, Bị động / Tự động): Corki bắn 9 quả tên lửa vào mục tiêu. Tên lửa sẽ tấn công mục tiêu có \n máu thấp trước. Mỗi mục tiêu tối đa chịu 3 quả tên lửa.
  - **Đánh thường — Tấn công thường** (`ID: 10451`, CD: 0.1s): Corki-Tấn công thường
  - **Kỹ năng 2 — Mảnh Đạn Hextech** (`ID: 10452`, Bị động / Tự động): Corki tấn công thường sẽ gây thêm sát thương phép lên mục tiêu
  - **Kỹ năng 3 — Bom Phốt-pho** (`ID: 10454`, CD: 10.0s): Corki bắn 1 quả bom sáng gây sát thương vật lý lên 1 khu vực. \n Kẻ địch trong khu vực không thể thi triển né đòn.
  - **Kỹ năng 4 — Thảm Lửa** (`ID: 10455`, CD: 15.0s): Corki bay đến vị trí mục tiêu, thả bom tạo ra một vệt lửa thiêu đốt \nnhững kẻ địch đứng trên đó.
  - **Kỹ năng 5 — Súng Máy** (`ID: 10456`, Bị động / Tự động): Corki tấn công thường và kỹ năng sẽ tăng Xuyên Giáp

### 46. Irelia (ID: `1046`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname46`
- **Mô tả**: Hàng trước - tấn công vật lý, miễn dịch với gây choáng, cách tấn công thiên biến vạn hóa.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Lưỡi Kiếm Ưu Việt** (`ID: 10463`, Bị động / Tự động): Irelia ném 4 tinh linh kiếm gây ra sát thương vật lí lên 1 phạm vi nhỏ\n và hồi máu cho bản thân dựa trên sát thương gây ra
  - **Đánh thường — Tấn công thường** (`ID: 10461`, CD: 0.1s): Irelia-Tấn công thường
  - **Kỹ năng 2 — Tinh Thần Ionia** (`ID: 10462`, Bị động / Tự động): Irelia miễn dịch với Choáng
  - **Kỹ năng 3 — Đâm Kiếm** (`ID: 10464`, CD: 9.0s): Irelia lao đến tấn công và gây ra sát thương vật lý cực lớn cho mục tiêu
  - **Kỹ năng 4 — Nhát Chém Cân Bằng** (`ID: 10465`, CD: 12.0s): Irelia đánh một cú xuyên phá gây ra sát thương và làm choáng mục tiêu
  - **Kỹ năng 5 — Kiếm Thuật Hiten** (`ID: 10466`, Bị động / Tự động): Irelia tấn công được tăng thêm sát thương

### 47. Nasus (ID: `1047`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 3★ | **Asset**: `heroname47`
- **Mô tả**: Hàng trước - Tank. Ẩn chứa 1 sức mạnh to lớn có thể hạ gục bất kỳ kẻ địch nào.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Cơn Cuồng Nộ Sa Mạc** (`ID: 10473`, Bị động / Tự động): Nasus hóa thân thành thần chết hút máu mục tiêu đồng thời \ntăng lực tấn công cho bản thân
  - **Đánh thường — Tấn công thường** (`ID: 10471`, CD: 0.1s): Nasus-Tấn công thường
  - **Kỹ năng 2 — Kẻ Nuốt Chửng Linh Hồn** (`ID: 10472`, Bị động / Tự động): Mỗi lần tấn công đều hút máu của mục tiêu
  - **Kỹ năng 3 — Quyền Trượng Linh Hồn** (`ID: 10474`, CD: 8.0s): Gây sát thương vật lý lớn và hút lực tấn công của mục tiêu
  - **Kỹ năng 4 — Lão Hóa** (`ID: 10475`, CD: 15.0s): Nasus làm thoái hóa mục tiêu; giảm tốc độ đánh của mục tiêu
  - **Kỹ năng 5 — Lửa Tâm Linh** (`ID: 10476`, CD: 12.0s): Nasus tạo ra một vòng xoáy lửa linh hồn tại vị trí đã chọn, gây sát thương và giảm giáp của những kẻ địch trong vùng ảnh hưởng.

### 48. Miss Fortune (ID: `1048`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng sau | **Sao khởi đầu**: 3★ | **Asset**: `heroname48`
- **Mô tả**: Hàng sau - tấn công vật lý đánh tan kẻ địch
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Bão Đạn** (`ID: 10483`, Bị động / Tự động): Miss Fortune bắn liên tục hàng loạt đạn theo hình nón phía trước \ngây một lượng sát thương lớn lên kẻ địch
  - **Đánh thường — Tấn công thường** (`ID: 10481`, CD: 0.1s): Miss Fortune-Tấn công thường
  - **Kỹ năng 2 — Sải Bước** (`ID: 10482`, Bị động / Tự động): Miss Fortune được tăng né đòn
  - **Kỹ năng 3 — Mưa Đạn** (`ID: 10484`, CD: 12.0s): Miss Fortune bắn một cơn mưa đạn vào một địa điểm \ngây sát thương vật lý lên những kẻ địch và làm chậm chúng
  - **Kỹ năng 4 — Đạn Nhiễm Độc** (`ID: 10485`, CD: 8.0s): Miss Fortune bắn liên tục 2 phát đạn gây ra 2 lần sát thương vật lý \nlên mục tiêu và khiến cho mục tiêu không thể hồi máu và hút máu \ntrong 1 khoảng thời gian
  - **Kỹ năng 5 — Bắn Một Được Hai** (`ID: 10486`, CD: 0.1s): Miss Fortune tấn công thường cũng khiến kẻ địch ở sau mục tiêu \nchịu sát thương

### 49. Gnar (ID: `1049`)
- **Phân loại**: Sức mạnh (Đấu sĩ/Tank) | **Vị trí**: Hàng trước | **Sao khởi đầu**: 4★ | **Asset**: `heroname49`
- **Mô tả**: Hàng trước - tấn công vật lý, bắn ra những trái bóng sát thương kẻ địch.
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — GNAR!** (`ID: 10493`, Bị động / Tự động): Gnar biến thành khổng lồ và đánh bay kẻ địch gần đó \ngây ra sát thương vật lý và làm choáng chúng
  - **Đánh thường — Tấn công thường** (`ID: 10491`, CD: 0.1s): Gnar-Tấn công thường
  - **Kỹ năng 2 — Đột Biến Gien** (`ID: 10492`, Bị động / Tự động): Gnar sử dụng kỹ năng sẽ hồi máu cho bản thân
  - **Kỹ năng 3 — Ném Boomerang** (`ID: 10494`, CD: 12.0s): Gnar bắn nỏ khiến kẻ địch chịu phải sát thương vật lý. \nNỏ có thể sát thương 2 lần
  - **Kỹ năng 4 — Nhún Nhảy** (`ID: 10495`, CD: 7.0s): Gnar nhảy đến gần mục tiêu và khiến cho mục tiêu xung quanh \n chịu phải sát thương vật lý sau đó nhanh chóng nhảy về chỗ cũ.
  - **Kỹ năng 5 — Quá Khích** (`ID: 10496`, CD: 10.0s): Gnar biến thành khổng lồ và gây ra sát thương vật lý \nvà làm choáng mục tieu xung quanh đó

### 50. Bạch Nương Tử (ID: `2201`) *(Ẩn: `isHide=true`)*
- **Phân loại**: Nhanh nhẹn (Xạ thủ/Sát thủ) | **Vị trí**: Hàng giữa | **Sao khởi đầu**: 3★ | **Asset**: `heroname2201`
- **Mô tả**: Hàng giữa - sát thương phép. Anh hùng phép toàn diện, biết sử dụng phép thuật hút máu cho bản thân
- **Danh sách kỹ năng**:
  - **Tuyệt chiêu (Ulti) — Trói Hồn** (`ID: 22013`, Bị động / Tự động): Sát thương và làm choáng toàn quân địch bằng những sợi xích bóng tối
  - **Đánh thường — Tấn công thường** (`ID: 22011`, CD: 0.1s): Bạch Nhật Nương-Tấn công thường
  - **Kỹ năng 2 — Lực Hút Tâm Linh** (`ID: 22012`, Bị động / Tự động): Dựa trên sát thương tạo ra mà hồi máu cho bản thân
  - **Kỹ năng 3 — Khóa Bóng Tối** (`ID: 22014`, CD: 10.0s): Ném 1 quả cầu phép gây sát thương phép và giam cầm mục tiêu
  - **Kỹ năng 4 — Vùng Đất Chết** (`ID: 22015`, CD: 12.0s): Niệm chú lên 1 khu vực khiến cho mục tiêu trong khu vực chịu sát thương \nliên tục
  - **Kỹ năng 5 — Khiên Đen** (`ID: 22016`, Bị động / Tự động): Tăng kháng phép cho toàn bộ đồng đội

---

## 4. Danh sách 124 Tướng LMHT bản gốc còn thiếu

1. Akali
2. Akshan
3. Ambessa
4. Anivia
5. Aphelios
6. Aurelion Sol
7. Aurora
8. Azir
9. Bard
10. Bel'Veth
11. Blitzcrank
12. Braum
13. Briar
14. Camille
15. Cho'Gath
16. Diana
17. Dr. Mundo
18. Draven
19. Ekko
20. Elise
21. Evelynn
22. Fiora
23. Fizz
24. Galio
25. Gangplank
26. Gragas
27. Graves
28. Gwen
29. Hecarim
30. Heimerdinger
31. Hwei
32. Illaoi
33. Ivern
34. Jarvan IV
35. Jayce
36. Jhin
37. Jinx
38. K'Sante
39. Kai'Sa
40. Kalista
41. Karma
42. Kassadin
43. Kayle
44. Kayn
45. Kennen
46. Kha'Zix
47. Kindred
48. Kled
49. Kog'Maw
50. Leblanc
51. Lee Sin
52. Leona
53. Lillia
54. Lissandra
55. Locke
56. Lucian
57. Malzahar
58. Maokai
59. Master Yi
60. Mel
61. Milio
62. Mordekaiser
63. Naafiri
64. Nautilus
65. Neeko
66. Nilah
67. Nunu & Willump
68. Olaf
69. Orianna
70. Ornn
71. Pantheon
72. Poppy
73. Pyke
74. Qiyana
75. Quinn
76. Rakan
77. Rammus
78. Rek'Sai
79. Rell
80. Renata Glasc
81. Rengar
82. Ryze
83. Samira
84. Sejuani
85. Senna
86. Seraphine
87. Sett
88. Shaco
89. Shen
90. Shyvana
91. Singed
92. Sion
93. Skarner
94. Smolder
95. Sona
96. Sylas
97. Tahm Kench
98. Taliyah
99. Talon
100. Tristana
101. Tryndamere
102. Twisted Fate
103. Urgot
104. Veigar
105. Vel'Koz
106. Vex
107. Vi
108. Viego
109. Viktor
110. Vladimir
111. Warwick
112. Wukong
113. Xayah
114. Xin Zhao
115. Yasuo
116. Yone
117. Yuumi
118. Yunara
119. Zaahen
120. Zac
121. Zed
122. Zeri
123. Zilean
124. Zoe