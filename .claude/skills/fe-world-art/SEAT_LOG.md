# Seats: nhật ký, mô tả sơ bộ REF1 và số đo thô

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Chỉ dùng làm điểm xuất phát cho kiểm kê (`SEAT_STYLE.md` §2.2 bước 0).
>
> **Mục đích:** lưu bằng chứng dùng để xây skill Seats (mô tả REF1, số đo, kết quả các lần thử), để quy tắc chung không bị nhiễm số liệu của một cảnh (bẫy BS8).
>
> **Độ tin cậy:** mô tả và số trong §1 lấy từ bản nháp `SEAT_SKILL_DRAFT.md`, là **INFERRED** (ước lượng bằng mắt). Chỗ ghi **MEASURED (thô)** ở §2 là đo bằng cách quét màu trên REF (nay ở `ArtSource/_Reference/REF.png`), sai số ~±5 px; phải đo lại trước khi dùng trong prompt hay khi chấm ảnh.
>
> **Cách dùng:** mở khi bắt đầu kiểm kê một mô-đun, hoặc khi hiệu chỉnh mốc/ngưỡng, hoặc khi thêm kết quả thử mới (ghi vào §5). Không chép số ở đây vào quy tắc chung.

## 1. Kiểm kê sơ bộ ghế trong REF1 (INFERRED)

Ghế trong REF1 là **băng ghế dài sát tường**, nhìn từ cạnh bên.

- **Màu chính:** đỏ burgundy (đỏ san hô ở chỗ có nắng). Lưng ghế là một mảng đỏ liền, mép trên bo nhẹ, ngay dưới đáy cửa sổ.
- **Gối tựa:** hai miếng be hình chữ nhật bo góc gắn trên phần cao của lưng ghế. Không nhất thiết ứng một chỗ ngồi.
- **Mặt ngồi:** một dải đỏ sáng hơn, nhô ra phía trước (mép ghế).
- **Chân và đáy ghế:** indigo đậm, dải tối từ dưới mép ghế xuống sàn. Có chân đứng thấy rõ ở các đầu băng ghế.
- **Vách chắn đầu ghế:** tấm bo tròn ở đầu băng ghế (ngay sau lưng người đang ngồi bên phải). Ghế bên phải có chân đứng riêng.
- **Băng bên phải** bị cắt mép khung hình, chưa biết dài bao nhiêu.
- **Ánh sáng:** phần ghế dưới nắng ngả san hô/cam, phần trong bóng đỏ đậm tím (ánh sáng cảnh, không phải màu sprite).
- **Người ngồi:** nhân vật ngồi quay nghiêng (profile) trên mép băng ghế, đùi ngang, bàn chân chạm sàn. Đùi và chân nằm trước thân ghế.

**REF1 không cho thấy:** ghế ở đầu toa, ghế trống so với ghế có người, hàng ghế đối diện, ghế nhìn từ phía sau, ghế khi người chơi vừa đứng dậy, bóng hành khách nền, ghế giữ chỗ.

## 2. Số đo thô (MEASURED, thô, ±5 px)

Đo bằng cách quét pixel đỏ/san hô trên `REF.png` (1672×941) ở nhiều hàng và cột. Chỉ để kiểm chứng bản nháp.

### 2.1 Chiều ngang

| Thứ | Kết quả đo thô (px REF1) | Quy đổi |
|---|---|---|
| Băng ghế bên trái (phần đỏ) | x ≈ 479 – 1109 | ≈ 630 px ≈ 3.9 unit |
| Gối tựa 1 | x ≈ 542 – 647 | ≈ 105 px rộng, tâm ≈ 594 |
| Gối tựa 2 | x ≈ 947 – 1051 | ≈ 105 px rộng, tâm ≈ 999 |
| Khoảng cách tâm hai gối tựa | ≈ 404 px | ≈ **2.5 unit** (không phải bước ghế 1.0) |
| Khe/vách giữa hai băng | x ≈ 1110 – 1145 | Không có đỏ ở y = 600 |
| Băng ghế bên phải bắt đầu | x ≈ 1146 | Chưa thấy điểm cuối (bị cắt khung) |

Ghi chú: các đoạn "không đỏ" khác trong băng trái (x ≈ 742–870) là nhân vật đứng che, không phải khe.

### 2.2 Chiều dọc và hai đường tham chiếu y = 0

Hai đường có thể được coi là "sàn" trong REF1: **chỗ tường gặp sàn / đáy ghế (y ≈ 748–750)** và **đế giày nhân vật đứng (y ≈ 765)**. Độ cao ghế đổi ~0.1 unit tuỳ chọn đường nào.

**Đã chốt (Q11, 2026-11-30):** `y = 0` của game là một đường duy nhất = đường chân người = đáy ghế = chân tường. Đo ghế **từ đáy ghế** (cột phải nhất bên dưới). Khoảng lệch ~15 px (~0.1 unit) là phối cảnh của tranh, không mang vào game. Người ngồi trong REF1 đặt chân ở khoảng y ≈ 745–750, cùng đường với đáy ghế (INFERRED, nhìn bằng mắt; đo thô không rõ vì cột tiền cảnh và nắng trên sàn che).

| Thứ | y đo thô (px) | Cao so với y = 765 (đế giày đứng) | Cao so với y = 750 (tường–sàn) | **Cao so với đáy ghế (y ≈ 748), dùng để vẽ** |
|---|---|---|---|---|
| Đỉnh lưng ghế | ≈ 527 | ≈ 1.48 unit | ≈ 1.39 unit | **≈ 1.37 unit** |
| Mép trên mặt ngồi (vệt sáng ở mép đệm) | ≈ 652 | ≈ 0.70 unit | ≈ 0.61 unit | **≈ 0.60 unit** |
| Đáy phần đỏ (đáy mép đệm) | ≈ 680 | ≈ 0.53 unit | ≈ 0.44 unit | ≈ 0.42 unit |
| Đáy ghế tối (indigo) bắt đầu | ≈ 684 | | | |
| Đáy ghế chạm sàn | ≈ 748 | ≈ 0.11 unit | ≈ 0.01 unit | 0 |
| Đáy gối tựa | ≈ 586 | ≈ 1.11 unit | ≈ 1.02 unit | ≈ 1.01 unit |

Ghi chú:
- Phần đỏ liền từ đỉnh lưng (y ≈ 527) xuống tới y ≈ 680, trong đó dải ≈ 652–680 là mép đệm (dày ≈ 28 px ≈ 0.17 unit).
- Dải indigo từ y ≈ 684 tới ≈ 745, rồi tới sàn.
- Đỉnh gối tựa chưa đo được: màu nền cửa sổ phía trên lẫn vào.
- Bản nháp ghi mặt ngồi ≈ 0.6 unit, đỉnh lưng ≈ 1.4 unit: khớp khi đo từ đáy ghế (cách đo đã chốt).

## 3. Lệch và đối chiếu giữa bản nháp, ảnh và prefab

| Điều | Kết quả | Hệ quả |
|---|---|---|
| Bản nháp: băng trái dài ~630 px ≈ 3.9 unit | Đo ≈ 630 px: **khớp** | |
| Bản nháp: gối tựa rộng ~110 px, cách nhau ~410 px | Đo ≈ 105 px và ≈ 404 px: **khớp** | |
| Bản nháp: mặt ngồi y ≈ 655–685, đáy tối từ ≈ 690 | Đo ≈ 652–680 và ≈ 684: **khớp gần** | |
| Bản nháp: gối tựa "không nhất thiết ứng một chỗ ngồi" | Gối tựa cách nhau ≈ 2.5 unit, bước ghế 1.0 unit → **không ứng từng chỗ** | Gối tựa là mô-đun riêng (`SEAT_STYLE.md` §1.3, bẫy BS8) |
| Độ cao ghế trong bản nháp (0.6 / 1.4 unit) | Phụ thuộc đường y = 0: 0.70 / 1.48 nếu lấy đế giày đứng | **Đã chốt Q11:** đo từ đáy ghế nên dùng ≈ 0.6 / 1.4 unit; bẫy BS7 |
| REF1 vs prefab về cách xếp băng ghế (Q12, còn mở) | REF1: hai băng liền nhau, ngăn bằng khe ≈ 35 px (≈ 0.2 unit). Prefab (theo bản nháp): ghế 06 ở x = 12.75, ghế 07 ở x = 19.25, tức hai băng cách 6.5 unit | REF1 không phải bản đồ layout; layout lấy từ prefab (Q12). Chưa rõ vì sao lệch |
| Số px khác trong §1 | INFERRED | Đo lại trước khi vẽ |

## 4. Hiện trạng game (tham khảo, đọc lại từ prefab khi làm)

Ghi nhận lúc viết bản nháp (BASELINE FOR TESTING): 12 ghế mỗi toa, bước 1.0 unit, nhóm 2 + 4 + 4 + 2, `Body` và collider 0.9 × 1.95 unit, `HoverOutline` 1.06 × 2.09, `Passenger` 0.66 × 2.45, ghế trang trí 0.9 × 0.65 ở y = −0.675, màu hiện tại là màu debug theo trạng thái. Bảng đầy đủ: `SEAT_STYLE.md` §2.1.

## 5. Kết quả các lần thử

| Ngày | Mô-đun | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| 2026-12-07 | `SEAT_Bench_Four` / `SEAT_Bench_Two` | GPT_01 (vòng 1) | **Đạt**, đã gắn | ChatGPT vẽ 1 băng 4 chỗ (4 chỗ cách đều 276 px). Hậu kỳ `tools/cut_multi.py` + `tools/build_bench.py`: gối cam đào → be, băng 2 chỗ = bỏ đúng 2 chỗ giữa (nối ở tâm khe), kéo cao ×1.07. PPU 276 (1 chỗ = 1.0 u), pivot Bottom Center, đỉnh lưng 1.71 u. Prefab: `TrainArt/SeatBands/SeatBand_*` (Environment o=4, tint (0.92, 0.9, 0.94), 11_12 `flipX`); 12 `Body` tắt SpriteRenderer. Nhãn số (TMP o=5) rơi đúng lên gối be: đọc rõ. **Lỗi SE14:** `HoverOutline` là khối vàng đặc 1.06 × 2.09 → khi Body tắt, hover lộ thành mảng vàng trên lưng ghế + vạch dưới sàn, cần sửa (`fe-lighting-fx`, hỏi user). SK2 chưa làm (chưa có dáng ngồi) |
| 2026-12-07 | Hover ghế (SE14) | — | **Đã sửa** (user chọn viền mỏng) | `FX_SeatHoverOutline.png` (`LightingFX/InteractionFX`, tạo bằng `tools/make_outline.py`): khung bo tròn trắng nét 7 px + quầng mềm, 9-slice border 45, PPU 276. 12 `Seat_nn/HoverOutline`: Sliced 1.127 × 1.887, y 0.88, scale 1, màu (1, 0.88, 0.45), order 6 (trên băng ghế). Ôm đúng 1 chỗ ngồi; code không đổi |

Việc nên làm đầu tiên: cụm mẫu chung với toa (băng ghế 4 chỗ + vách chắn + một cửa sổ phía trên) do ChatGPT vẽ, gắn Unity, ghép nhân vật ngồi (SK2), rồi ghi kết quả vào bảng này.

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-12-07 | User duyệt INPUT đợt 1 (`fe-experiment/work/seat/INPUT.md`): ghế trống trước, tư thế ngồi làm sau; `DecorativeRow` để cho Foreground; băng ôm sát nhóm + tay vịn 2 đầu; băng 2 chỗ cắt từ băng 4 chỗ. **User thêm: mỗi chỗ phải nhận ra được** (đệm lưng + đệm ngồi riêng, khe giữa chỗ, 1 gối be / chỗ, theo ảnh ví dụ metro) → **thay SE2** ("không chia từng chỗ") cho mô-đun này; chưa sửa `SEAT_STYLE.md` (đợi thử xong). Prompt vòng 01: `work/seat/PROMPT_01.md` |
| 2026-12-03 | Theo user (DL-541): gỡ phần vẽ SVG dự phòng khỏi `SEAT_STYLE.md` (§2.2 bước 1–6, §2.3, cổng IoU/ΔE/onion/lượng bóng/điểm tổng ở §2.4, §1.10 `data-part`, `data-light`, comment SVG, mask REF). Giữ quy tắc thiết kế, SE1–SE20, SK1–SK3, Q đã chốt. Thêm cổng chấm ảnh ChatGPT (KT/PC, GB). LOG bỏ tên công cụ đo; số đo REF giữ nguyên. Bản cũ trong lịch sử Git |
| 2026-11-30 (lần 2) | Art Lead chốt Q1 (băng liền), Q2 (cách B: art ở object riêng, `Body` tắt hiển thị), Q10 (giữ khung hover), Q11 (`y = 0` là đường chân người, đo ghế từ đáy ghế). Cập nhật `SEAT_STYLE.md`, `SKILL.md`, `TRAIN_STYLE.md` |
| 2026-11-30 | Tạo `SEAT_STYLE.md` và `SEAT_LOG.md` từ bản nháp `SEAT_SKILL_DRAFT.md`, kế thừa cấu trúc Characters và nền từ `TRAIN_STYLE.md`. Đo thô lại các mốc trên REF1: xác nhận các số của bản nháp, phát hiện gối tựa cách nhau ≈ 2.5 unit, độ cao ghế phụ thuộc đường y = 0, và REF1 lệch prefab về cách xếp băng ghế |
