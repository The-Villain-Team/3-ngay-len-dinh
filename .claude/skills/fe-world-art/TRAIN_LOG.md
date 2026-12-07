# Train: nhật ký, mô tả sơ bộ REF1 và số đo thô

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Chỉ dùng làm điểm xuất phát cho kiểm kê (`TRAIN_STYLE.md` §2.2 bước 0).
>
> **Mục đích:** lưu bằng chứng dùng để xây skill Train (mô tả REF1, số đo, bảng màu quan sát, kết quả các lần thử), để quy tắc chung không bị nhiễm số liệu của một cảnh (bẫy BT9).
> REF1 = `ArtSource/_Reference/REF.png`.
>
> **Độ tin cậy:** mô tả và số px trong §1 lấy từ bản nháp `TRAIN_SKILL_DRAFT.md`, là **INFERRED** (ước lượng bằng mắt). Chỗ ghi **MEASURED (thô)** ở §2 là đo bằng quét pixel, sai số ~±5 px, chỉ tham khảo. Kích thước dùng trong game lấy từ prefab.
>
> **2026-12-03 (DL-534):** bỏ phần chi tiết công cụ của nhánh SVG cũ (§4 cũ); còn trong lịch sử Git.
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
| 2026-12-06 | Bảng kit (6 mảnh) | `work\train_kit\GPT_01` | SỬA | Bố cục / tách mảnh / không ánh sáng đạt. Màu xám và nhạt hơn REF vùng bóng (tường #746B8F vs #554C88), phẳng kiểu vector. REF: tường trên cửa sổ là **dải chàm đậm** #2E346E (prompt 01 tả sai). Vòng 02 thêm màu HEX đo từ REF + độ mềm painterly |
| 2026-12-06 | Khung cửa sổ | `work\train_window\GPT_01` | ĐẠT (Claude) | Đúng HEX kit, dày đều ~1/10 cao, đối xứng, cao 692 px. Hậu kỳ: tô màu tường 4 góc ngoài |
| 2026-12-06 | Cửa nguyên bộ | `work\train_door\GPT_01` | ĐẠT (Claude) | 3:4 chính xác, 2 cánh bằng nhau, cao 1632 px (đủ @2x). Cắt 3 sprite: khung + 2 cánh |
| 2026-12-06 | Bảng kit | `work\train_kit\GPT_02` | LOẠI (user) | Màu HEX đo từ REF vùng bóng ra **còn đậm hơn**; user chọn lại GPT_01 → **duyệt GPT_01** làm chuẩn màu = `ArtSource/WorldArt/Train/TRN_Kit.png` (bảng màu đo ở `TRN_Kit.prompt.md`) |
| 2026-12-06 | Mảng tường cửa sổ lớn (cách A, DL-540) | `work\train_wall\GPT_01` | ĐẠT (Claude), chờ user xem trong game | Painterly, có gờ / lõm, đúng màu; cửa sổ quá dài (3.42:1) → hậu kỳ cắt dải giữa + nối mép (`fe-experiment\tools\build_wallbay.ps1`). Gắn `TrainArt/WallBays/WallBay_2` (x 8–14.5, PPU 226.4, order −14); GPT_02 phẳng hơn, loại |
| 2026-12-06 | Mảng tường cửa sổ lớn, vòng 02 | `work\train_wall\GPT_03` | **ĐẠT (user)**, đã thay vào game | GPT_01 có vệt sáng lệch (gờ trong lệch 48 %). Prompt 02 thêm "một quy tắc bóng" + % chính xác → lệch 8 %, tỉ lệ kính 2.96:1 đúng, không cần cắt. Đánh đổi: khung tô phẳng (không vân). PPU 236.1 |
| 2026-12-06 | Mảng cửa sổ ngắn | `train_wall_short` | ĐẠT (user) | GPT_01 làm bằng code (BT13), GPT_02 vẽ thật nhưng lệch màu + đốm → **cắt từ mảng dài GPT_03** (bỏ 2 dải 177 px chứa đường nối) → đồng bộ tuyệt đối. `WallBay_1/4` |
| 2026-12-06 | Cửa nguyên bộ v2 | `train_door_v2\GPT_02` | ĐẠT (user) | GPT_01 viền kính sáng ở góc cong (+8). Vòng 02: gioăng "cao su mờ", thêm gioăng giữa, vát mép, chân cửa → đều màu. Hậu kỳ: dải trên thay bằng pixel mảng tường; cắt khung (3 × 4.4, đáy ở y 0) + 2 cánh; PPU 341.3 |
| 2026-12-06 | Trần + sàn (1 ảnh chung) | `train_ceilfloor\GPT_01` | ĐẠT (Claude) | Vẽ thật, mỗi dải trái/giữa/phải lệch ≤ 1.5 %. Hậu kỳ `fe-experiment\tools\build_strip.ps1` (cắt dải, trộn 96 cột mép cho lặp liền); thay `TRN_Ceiling` (PPU 402.5) / `TRN_Floor` (PPU 380.8), cùng GUID. Sửa sót: thêm `WallBay_3` (cửa sổ 3 trước đó còn tường cũ) |
| 2026-12-07 | Tay nắm treo + bảng đèn (1 ảnh chung, nền xanh) | `train_ceiling_fix\GPT_01` | ĐẠT (Claude), chờ user xem trong game | Vẽ thật (vân nhẹ, mép mượt), lỗ tam giác xanh, đúng HEX ±5 (đèn đỏ #BB4652 hơi sáng). Hậu kỳ `fe-experiment\tools\cut_ceiling.py`: khoét xanh, mép lấy màu pixel đặc bên trong (cách "G ≤ max(R,B)" và "tách màu nền" đều để lại viền xanh ngọc / tím). `TRN_HandStrap` PPU 360, pivot trên, đỉnh y 6.43 → đáy 3.95; `TRN_LightBar` PPU 400 (2.2 u), y 4.8. `TrainArt/CeilingFixtures`: 8 gần (order −8), 8 xa (scale 0.8, alpha 0.7, order −9), 2 bảng đèn ở mảng 2, 3 (order −10). Tên NPC (≤ 3.56) không bị che |
| 2026-12-07 | Tay nắm: hạ + xếp lại (user) | cùng GPT_01 | Chờ user xem | User: hạ cho giống REF và để nhân vật với nắm được; REF xếp lộn xộn → xếp có quy củ. Dây kéo dài 180 px (lặp đoạn dây thẳng, `cut_ceiling.py … 180`) → đáy y 3.45 (trên đầu cao nhất 3.31, giơ tay nắm được). Gần: cách đều 1.2 u, canh giữa cửa sổ (ngắn 3, dài 5) = 16; xa: đúng giữa 2 tay nắm gần = 12 (đáy 4.04). Tên NPC giờ chồng lên tay nắm (chữ vẽ đè, vẫn đọc được) |
| 2026-12-07 | Tay nắm: vòng 3 (user) | cùng GPT_01 | Chờ user xem | Hàng xa nhìn "sao sao" → **tạm tắt** `Straps_Far` (GameObject inactive, giữ lại để làm sau). Hạ thêm 0.2 → đáy y 3.25 (dây kéo dài 252 px, sprite 1146 px, PPU 360) |
| 2026-12-07 | Đồ gắn tường (4 món, nền xanh) | `train_wall_deco\GPT_01` | ĐẠT (Claude), chờ user xem | Vẽ thật, không chữ, đúng hình REF (tấm đỏ chữ nhật, thẻ bản đồ, bảng xanh, quảng cáo ngang 4.2:1). Màu sáng/tươi hơn HEX yêu cầu (đỏ #BF495D, giấy #DBBCCA, trời #F1AC8D) → tint SpriteRenderer (0.9, 0.9, 0.93). Hậu kỳ `fe-experiment\tools\cut_multi.py` (tách món theo dải trống). `TrainArt/WallDeco`: mỗi cửa trái = nút (y 3.3) + bản đồ, phải = nút + bảng xanh (đỉnh ngang nhau ~2.96), PPU 700, dải tường cạnh cửa đo ~0.43–0.45 u; `AdStrips` trên cửa sổ 2, 3 (PPU 740, 1.52 × 0.36 u, y 4.21; tay nắm giữa vắt ngang trước). Order −13 |
| 2026-12-07 | Khớp nối + vách đầu toa: 3 hướng (§2.5) | `train_end\GPT_01` | user chọn **khớp nối A + vách C** | Vẽ thật, đúng dải; tấm nhỏ (210 px, 1 : 3.3) → vòng 02 vẽ to |
| 2026-12-07 | Khớp nối A + vách C, vòng 02 | `train_end\GPT_02` | ĐẠT (Claude), chờ user xem | 2 tấm 481 × 1186 (1 : 2.5), 8 nếp đều. Hậu kỳ `fe-experiment\tools\cut_end.py`: cắt vào 3 px, lặp hàng trần +143 / sàn +18, chia khớp nối 2 nửa. PPU 182.7, pivot tại vạch sàn (212/1341), scale y 1.0346 để trần khớp 4.4. Gắn con `Art` của `ConnectorRight` (nửa trái, 32–33.3), `ConnectorLeft` (nửa phải, −1.3–0), `EndWallLeft` (−2.6–0), `EndWallRight` (lật, 32–34.6); bù scale cha (EndWall cha bị scale greybox); greybox con tắt renderer, giữ collider; order −14. Bật/tắt theo toa vẫn do override scene (T1 LE, T4 RE). Còn lệch: sàn vách đầu toa tối hơn `TRN_Floor`; ngoài vách là khoảng đen (camera chưa dừng, DL-539) |
| 2026-12-07 | Sửa 2 chỗ lệch (user) | — | Xong, chờ user xem | (1) Camera **đã** dừng ở đầu tàu (`TrainLayout` 0–135.8) → vách đầu toa không bao giờ thấy; user chọn nới: `CameraConfig.EndMargin` = 2.6 (BASELINE FOR TESTING), `CameraRig.ClampX` nới 2 đầu. Play: camera x 3.53 / 132.27, khung −2.6…/…138.4, không khoảng đen. (2) Sàn: `TRN_Floor_End` = 990 cột trái của `TRN_Floor` lật gương (liền mạch ở x 0), con `FloorArt` của `EndWallLeft/Right`, order −13 |
| 2026-12-07 | Vách đầu toa lệch dải (user hỏi, `work/Ques1.png`) | — | Xong, chờ user xem | Lỗi của prompt 02: tả trần là **một khối chàm** 0–17.6 %, trong khi toa có 3 dải (CeilingTop chàm · Ceiling tím nhạt 4.4–5.2 · dải chàm trên tường 4.1–4.4) + chân tường đậm; vách vẽ riêng nên dải không nối. Sửa (`fe-experiment\tools\build_endwall.py`): nền = 80 cột tường trơn mép trái `TRN_WallBay_Short` lặp gương (PPU 236.1, 0–4.4), dán cửa + tay vịn cắt từ GPT_02 (co theo PPU); trần = `TRN_Ceiling_End` / `TRN_CeilingTop_End` (2.6 u trái của sprite trần, lật gương). Con `Art` / `CeilingArt` / `CeilingTopArt` / `FloorArt`, pivot dưới-phải, phải = scale −1. **Bài học:** mảnh nối liền toa (vách đầu, khớp nối) phải lấy dải ngang từ chính sprite toa đã duyệt, chỉ xin ChatGPT vẽ "vật" (cửa, nếp) |

Việc nên làm đầu tiên: một cụm mẫu (cửa sổ + đoạn băng ghế + đoạn tường/sàn/trần), rồi ghi kết quả vào bảng này.

## 7. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-12-06 (lần 2) | Tile dựng bằng script từ kit (`fe-experiment\tools\build_train_tiles.ps1`; cỡ theo prefab: trần 0.25, tường trên 0.6, tường dưới 2.0 có chân tường 0.38, sàn 1.2 phần thấy dưới y 0 — PROVISIONAL). Prompt vòng 01: `work\train_window\PROMPT_01.md` (khung cửa sổ ~2:1), `work\train_door\PROMPT_01.md` (cửa nguyên bộ 3:4) |
| 2026-12-06 | DL-538: thêm `TRAIN_STYLE.md` §1.3.1 (tách lớp, 11 lớp, gắn `TrainArt` Tiled/Sliced, bước bảng kit); trả lời Q2–Q5, cách lặp Q7. Đo prefab: cửa sổ 3.8/5.3/5.3/3.8 × 1.8 (y 2.0–3.8), cửa 3 × 4 ở x 6.5/16/25.5, trần y 4.4–4.65, sàn −0.3–0. Lệch REF: đáy cửa sổ REF ≈ y 1.6 (prefab 2.0), cao cửa sổ REF ≈ 1.74 (khớp). Vòng prompt đầu: `work\train_kit\PROMPT_01.md` |
| 2026-12-03 | ChatGPT vẽ, Claude chấm (DL-532–DL-534): bỏ nhánh SVG dự phòng khỏi `TRAIN_STYLE.md` (§1.10, §2.2 bước 2–3, §2.3, cổng IoU/ΔE/onion ở §2.4; bước 4 thành "Prompt ChatGPT") và `ENVIRONMENT_COMMON.md` (§1.5, Phần 2); bỏ §4 "Giá trị đặc thù công cụ" ở file này. Số đo REF giữ nguyên |
| 2026-11-30 (lần 2) | Áp dụng quyết định chung `y = 0` là đường chân người (từ Seats Q11) vào `TRAIN_STYLE.md` §1.2 |
| 2026-11-30 | Tạo `TRAIN_STYLE.md` và `TRAIN_LOG.md` từ bản nháp `TRAIN_SKILL_DRAFT.md`, kế thừa cấu trúc Characters. Đo thô lại vài mốc trên REF1, phát hiện bản nháp ghi sai độ rộng cửa sổ thứ hai |
