# Train: nhật ký, mô tả sơ bộ REF1 và số đo thô

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Chỉ dùng làm điểm xuất phát cho kiểm kê (`TRAIN_STYLE.md` §2.2 bước 0).
>
> **Mục đích:** lưu bằng chứng dùng để xây skill Train (mô tả REF1, số đo, bảng màu quan sát, kết quả các lần thử), để quy tắc chung không bị nhiễm số liệu của một cảnh (bẫy BT9).
> REF1 = `ArtSource/_Reference/REF.png`.
>
> **Độ tin cậy:** mô tả và số px trong §1 lấy từ bản nháp `TRAIN_SKILL_DRAFT.md`, là **INFERRED** (ước lượng bằng mắt). Chỗ ghi **MEASURED (thô)** ở §2 là đo bằng quét pixel, sai số ~±5 px, chỉ tham khảo. Kích thước dùng trong game lấy từ prefab.
>
> **2026-12-03 (DL-522):** bỏ phần chi tiết công cụ của nhánh SVG cũ (§4 cũ); còn trong lịch sử Git.
>
> **Cách dùng:** mở khi bắt đầu kiểm kê một mô-đun, hoặc khi hiệu chỉnh mốc/ngưỡng, hoặc khi thêm kết quả thử mới (ghi vào §6). Không chép số ở đây vào quy tắc chung.

## 1. Kiểm kê sơ bộ REF1 (INFERRED)

REF1 là một màn hình game (1672×941), nhìn ngang, thấy một bên thành toa.

### 1.1 Vùng theo chiều dọc

| Vùng | Khoảng y (px REF1) | Nội dung |
|---|---|---|
| Trần | 0 – ~140 | Hai dải màu: trên indigo đậm, dưới sáng hơn. Thanh đèn/bảng hiển thị dài (chấm đỏ nhỏ ở đầu). Tay nắm treo (hình tam giác, dây nối lên thanh trần) rủ ở nhiều độ cao khác nhau |
| Tường trên cửa sổ | ~140 – 215 | Mảng tường tím xám, một dải ngang tối ngay trên khung cửa sổ |
| Dải cửa sổ | ~215 – 495 | Cửa sổ rất lớn, góc bo tròn. Khung dày indigo đậm, viền sáng kem ở mép trong. Các cửa sổ cách nhau bằng trụ tường hẹp. Xuyên kính thấy bầu trời, mây hồng, toà nhà, cầu, sông, thuyền buồm, cây |
| Tường dưới cửa sổ + ghế | ~495 – 690 | Ghế băng dài màu đỏ (burgundy; san hô nơi có nắng), tựa lưng cao ngang đáy cửa sổ, có hai gối tựa be hình chữ nhật bo góc. Đầu băng ghế có vách chắn bo tròn. Chân và đáy ghế indigo đậm |
| Chân tường | ~690 – 750 | Phần tường tối, gờ ngang nơi gặp sàn |
| Sàn | ~750 – 941 | Dải sàn tím xanh, gờ sáng mỏng ở mép (y ~750–770), tối dần xuống dưới. Chân nhân vật đứng ở y ≈ 760 |

### 1.2 Bố cục theo chiều ngang (chỉ lộ ~1/3 toa)

- **Trái, mô-đun cửa:** cửa trượt hai cánh xám be, mỗi cánh có ô kính nhỏ bo tròn. Sát cạnh là cột tường kem gắn nút đỏ (khẩn cấp), bản đồ tuyến (đường cong, chấm đỏ), một bảng xanh lá nhỏ, tấm ốp thấp phía dưới.
- **Giữa:** cửa sổ lớn phía trên băng ghế dài, có cột vịn đứng (xanh xám, mảnh).
- **Phải:** cột tường kem có áp phích phong cảnh gắn tường, rồi cửa sổ tiếp theo bị cắt mép. Toa lặp theo chiều ngang.
- **Cột vịn đứng có hai độ sâu:** một cột sau nhân vật (x ≈ 620), một cột dày cao hết màn hình ở tiền cảnh (x ≈ 1385, có đế ở sàn).
- **Tay nắm treo:** nhiều cái, ở nhiều độ cao và cỡ khác nhau (có vẻ hai hàng độ sâu: hàng gần lớn hơn, hàng xa nhỏ hơn).
- **Tiền cảnh cuối ảnh:** bóng lá cây xanh teal đậm ở mép phải, không phải một phần toa.
- **Phần tử không thuộc toa trong REF1:** UI (pause, đồng hồ, xu, ba lô, phím gợi ý), bong bóng "Nói chuyện", nhân vật.

### 1.3 Ánh sáng trong REF1 (quan sát)

- Nắng ấm cam-vàng chiếu chéo qua cửa sổ, tạo các mảng sáng trên sàn, cửa, ghế; vùng bóng tím xanh lạnh.
- Đây là hiệu ứng ánh sáng, không phải màu của sprite (`TRAIN_STYLE.md` §1.6, Phần 3).

### 1.4 Bảng màu quan sát (chưa đo)

| Thứ | Màu thấy |
|---|---|
| Tường | tím xám / lavender |
| Khung cửa, trần | indigo (`#2D346C`, `#343C74`) |
| Ghế | đỏ burgundy (`#9C3C5C`); san hô khi có nắng |
| Gối tựa, cột tường | kem (`#F8E2D2`) |
| Sàn | tím xanh |
| Bầu trời (ngoài kính, không thuộc toa) | `#548CDC` |

Bảng màu định hướng chung: `fe-common/SKILL.md`.

## 2. Số đo thô (MEASURED, thô, ±5 px)

Đo bằng quét pixel trời xanh trên `REF.png` (1672×941) ở các hàng y = 300, 350, 420. Chỉ để kiểm chứng bản nháp.

| Thứ | Kết quả đo thô (px REF1) | Ghi chú |
|---|---|---|
| Ô kính cửa (cánh cửa trái) | x ≈ 114 – 265 | ≈ 150 px rộng |
| Cửa sổ 1, phần trời thấy được | x ≈ 490 – 1019 | ≈ 530 px rộng |
| Cửa sổ 2, phần trời thấy được | x ≈ 1084 – ≥ 1376 | Cột vịn tiền cảnh (x ≈ 1385) che phần phải; nhìn bằng mắt cửa sổ tới ≈ 1413 → ≈ 330 px rộng |
| Đế giày nhân vật đứng | y ≈ 765 | Sàn ngay phía dưới (y ≳ 770); khớp với "chân ở y ≈ 760" trong bản nháp |

## 3. Lệch giữa bản nháp và ảnh

| Điều bản nháp ghi | Điều thấy/đo được | Hệ quả |
|---|---|---|
| "Hai cửa sổ rộng (~535 px mỗi cái)" | Cửa sổ 1 ≈ 530 px, cửa sổ 2 chỉ ≈ 330 px | Không nhân bản một cửa sổ; mỗi cửa sổ đo riêng (`TRAIN_STYLE.md` §1.4, bẫy BT9) |
| "Băng ghế dài (4 chỗ)" | Chưa xác minh số chỗ; ảnh có một băng ghế dài với hai gối tựa và một ghế riêng ở bên phải có vách chắn | Số ghế lấy từ prefab (12), không từ REF1 |
| Số px mọi nơi | INFERRED | Chỉ tham khảo; kích thước trong game theo prefab (bẫy BT11) |

## 5. Hiện trạng game (tham khảo, đọc lại từ prefab khi làm)

Ghi nhận lúc viết bản nháp (BASELINE FOR TESTING): 4 toa cùng prefab, lòng toa 32 unit, khớp nối 1.3 unit, 12 ghế, 3 cửa, 4 cửa sổ, hình hiện tại là greybox. Bảng đầy đủ: `TRAIN_STYLE.md` §2.1.
Ảnh chụp game hiện tại để so sánh: chưa có (ảnh cũ của lần thử SVG không còn); chụp mới khi làm toa.

## 6. Kết quả các lần thử

| Ngày | Mô-đun | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| (chưa có) | | | | Chưa vẽ mô-đun Train nào theo skill này |

Việc nên làm đầu tiên: một cụm mẫu (cửa sổ + đoạn băng ghế + đoạn tường/sàn/trần), rồi ghi kết quả vào bảng này.

## 7. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-12-03 | ChatGPT vẽ, Claude chấm (DL-520–DL-522): bỏ nhánh SVG dự phòng khỏi `TRAIN_STYLE.md` (§1.10, §2.2 bước 2–3, §2.3, cổng IoU/ΔE/onion ở §2.4; bước 4 thành "Prompt ChatGPT") và `ENVIRONMENT_COMMON.md` (§1.5, Phần 2); bỏ §4 "Giá trị đặc thù công cụ" ở file này. Số đo REF giữ nguyên |
| 2026-11-30 (lần 2) | Áp dụng quyết định chung `y = 0` là đường chân người (từ Seats Q11) vào `TRAIN_STYLE.md` §1.2 |
| 2026-11-30 | Tạo `TRAIN_STYLE.md` và `TRAIN_LOG.md` từ bản nháp `TRAIN_SKILL_DRAFT.md`, kế thừa cấu trúc Characters. Đo thô lại vài mốc trên REF1, phát hiện bản nháp ghi sai độ rộng cửa sổ thứ hai |
