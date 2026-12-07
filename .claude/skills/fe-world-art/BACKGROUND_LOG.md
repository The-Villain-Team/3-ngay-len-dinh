# Backgrounds: nhật ký, mô tả sơ bộ REF1 và số đo thô

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Dùng khi kê nội dung prompt và khi chấm ảnh (`BACKGROUND_STYLE.md` §2.0 bước 2, bước 4).
>
> **Mục đích:** lưu bằng chứng dùng để xây skill Backgrounds (mô tả REF1, số đo, kết quả các lần thử), để quy tắc chung không bị nhiễm số liệu của một cảnh (bẫy BB9).
>
> **Độ tin cậy:** mô tả và số trong §1 lấy từ bản nháp `BACKGROUND_SKILL_DRAFT.md`, là **INFERRED** (ước lượng bằng mắt). Chỗ ghi **MEASURED (thô)** ở §2 là đo bằng script quét màu trên ảnh REF (1672×941, nay ở `ArtSource/_Reference/REF.png`), sai số ~±5 px. Chỉ là số tham khảo; kích thước thật lấy từ prefab.
>
> **Cách dùng:** mở khi viết prompt cho một cảnh ngoài, khi hiệu chỉnh cổng, hoặc khi thêm kết quả thử mới (ghi vào §5). Không chép số ở đây vào quy tắc chung.

## 1. Kiểm kê sơ bộ cảnh ngoài trong REF1 (INFERRED)

Cảnh ngoài chỉ thấy **qua các ô cửa sổ và ô kính cửa tàu** (khoảng 3 ô, y ≈ 215–495 px):

| Thứ | Vị trí (px REF1) | Quan sát |
|---|---|---|
| **Bầu trời** | Phủ toàn ô cửa | Xanh `#548CDC`, sáng dần về chân trời |
| **Mây** | Nhiều đám lớn, bo tròn | Trắng, đổ bóng hồng-tím ở mặt dưới; cạnh mềm, không viền |
| **Toà nhà** | Cửa sổ 1, bên trái (x ≈ 530–670, y ≈ 350–490) | Khối chữ nhật xanh xám, thấp hơn mây, hơi nhạt (xa) |
| **Cầu / đường cao** | Nằm ngang ở y ≈ 400–415, xuyên qua cửa sổ 1, cửa sổ 2 và cả ô kính cửa tàu bên trái | Dải trắng xanh nhạt, mảnh, kéo dài |
| **Sông** | Đáy cửa sổ (y ≈ 450–490) | Xanh lam, có vệt sáng |
| **Thuyền buồm** | Cửa sổ 1 (x ≈ 745, y ≈ 430–470) và ô kính cửa | Nhỏ, trắng |
| **Cây / bụi** | Đáy cửa sổ (x ≈ 650–730), và cửa sổ bên trái bị cắt | Xanh lá, mảng lớn bo tròn |

**Nhận xét (INFERRED, đa số xác nhận bằng mắt trên ảnh):**
- Đường cầu nằm **cùng một độ cao** ở ô kính cửa, cửa sổ 1 và cửa sổ 2: cảnh ngoài là **một toàn cảnh liền** nhìn qua các lỗ.
- Ba tầng độ sâu: trời và mây (xa nhất); toà nhà và cầu (giữa); sông, thuyền, cây (gần nhất). Tầng xa nhạt hơn, ít tương phản hơn.
- Cảnh hơi mềm/nhoè nhẹ so với toa và nhân vật (ARTGUIDE §5.3).
- Giờ: thể hiện qua màu trời (UI trong REF1 hiện 14:32). Nắng chéo trong toa là ánh sáng của toa, không thuộc Backgrounds.

**REF1 không cho thấy:** ban đêm, bình minh, hoàng hôn, trời mưa; sân ga hoặc ga dừng; tàu đi qua cầu hay hầm; bên phải của toa (phía kia thành toa); các đoạn khác của tuyến; cảnh ngoài khi camera cuộn tới toa khác.

**Không thuộc Backgrounds** (dù nằm trong ảnh): khung cửa sổ, kính, trụ tường (Train), cột vịn và bóng lá tiền cảnh (Foreground), nắng chéo trong toa (ánh sáng), UI, nhân vật, ghế.

## 2. Số đo thô (MEASURED, thô, ±5 px)

Đo bằng script quét pixel trên `REF.png`.

| Thứ | Kết quả đo thô (px REF1) | Quy đổi |
|---|---|---|
| Ô kính cửa tàu: rộng (phần thấy cảnh ngoài) | x ≈ 114 – 265 (≈ 150 px) | ≈ 0.94 unit |
| Ô kính cửa tàu: cao | y ≈ 223 – 479 (≈ 256 px) | ≈ 1.6 unit |
| Cửa sổ 1: phần thấy cảnh ngoài, rộng | x ≈ 490 – 1019 (≈ 530 px) | ≈ 3.3 unit |
| Cửa sổ 2: phần thấy cảnh ngoài, rộng | x ≈ 1084 – ≥ 1376; nhìn bằng mắt tới ≈ 1413 (≈ 330 px) | ≈ 2.05 unit (cột tiền cảnh che phần phải) |
| Dải y của cửa sổ lớn (nhìn bằng mắt, khớp bản nháp) | ≈ 222 – 492 | ≈ 1.7 – 3.4 unit so với đế giày (y ≈ 765) |
| Đường cầu | y ≈ 400–415 (xác nhận bằng mắt: cùng độ cao ở ô kính cửa, cửa sổ 1, cửa sổ 2). Quét màu tự động nhiễu do mây nên **chưa đo chắc** | |

## 3. Lệch giữa bản nháp, REF1 và prefab

| Điều | Kết quả | Hệ quả |
|---|---|---|
| Bản nháp ghi dải y cửa sổ ≈ 2.0–3.8 unit (greybox) | REF1 đo ≈ 1.7–3.4 unit so với đế giày: **thấp hơn ~0.3 unit** | REF1 không phải bản đồ layout; kích thước và vị trí cửa sổ lấy từ prefab (Nguyên tắc nền 2, bẫy BB9) |
| Greybox: `Window_1` 3.8 unit, `Window_2` 5.3 unit (hai ô hẹp, hai ô rộng) | REF1: cửa sổ rộng ≈ 3.3 unit (phần thấy) và cửa sổ hẹp ≈ 2.05 unit; thứ tự và tỉ lệ không ứng từng ô của prefab | Không ánh xạ một-một REF1 ↔ prefab; mỗi cửa sổ đo riêng |
| Bản nháp: "đường cầu cùng độ cao qua các ô" | Xác nhận bằng mắt | Thành quy tắc "toàn cảnh liền" (`BACKGROUND_STYLE.md` §1.3, BE2) |
| Số px khác trong §1 (toà nhà, sông, thuyền, cây) | INFERRED | Chỉ tham khảo, không dùng như số đo (bẫy BB9) |

## 4. Hiện trạng game (tham khảo, đọc lại từ prefab/scene khi làm)

Ghi nhận lúc viết bản nháp (BASELINE FOR TESTING): chưa có art Backgrounds; "cảnh ngoài" hiện chỉ là màu xanh nhạt phẳng `#ADD1EB` của sprite `Window_n` (Environment, order 1); layer `Background` chỉ chứa `Wall` và `FarWall` (32×4.4) của toa; không có code parallax; camera follow ngang, `orthographicSize 2.925`, màn ~10.4 × 5.85 unit, tâm y = 2.2, nền camera xám tối `#1F2126`; đoàn tàu ≈ 130 unit; 14 ga Ngày 1, một ga = một đơn vị thời gian (DL-488), sự kiện `StationArrived` chưa có hình ảnh; Prototype 1 chỉ có Ngày 1. Bảng đầy đủ: `BACKGROUND_STYLE.md` §2.1.

## 5. Kết quả các lần thử

| Ngày | Lớp | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| 2026-12 (thử bằng Claude Desktop + ChatGPT) | Panorama ban ngày (trời, mây, nhà, cầu, sông, thuyền, cây) | M3 | Đúng vibe REF bằng mắt; cầu nằm ngang suốt chiều rộng; không chép khung cửa/người/UI | 1536×1024, một ảnh liền (không tách lớp). Trời **tươi hơn** REF (REF có lớp nắng/bloom của toa). Độ phân giải thiếu cho @2x (§1.3 của STYLE). Chưa đặt vào Unity. Prompt: `fe-common/PROMPT_EXAMPLES.md` M3 |

| 2026-12-07 | Panorama ban ngày, **lặp ngang** | GPT_01 (`fe-experiment/work/background`) | **Đạt, đã gắn** | User duyệt INPUT: vẽ mới dựa trên M3 (đính M3 làm ảnh 2), lặp ngang, đứng yên theo màn hình (Q2 = f 0), sân ga hoãn. Prompt dải %: cầu 58–62 % → ra 60.5–63 %, giống ở 2 mép. Hậu kỳ `tools/make_tile_bg.py` (hoà mép 120 px, cắt hàng 240–900) → `BG_Outside_Day.png` 1416×660, PPU 280, Repeat, FullRect. Prefab `Prefabs/Train/OutsideView.prefab` (SpriteRenderer Tiled 13.6 u, Background o=1, trên FarWall), con của `Main Camera` ở TrainSlice_Test / BaoEvent_Test / BaoInvestigate_Test, local (0, 0.796, 10) → cầu ≈ y 2.7. BK1 đạt (cầu cùng độ cao qua cửa sổ + kính cửa; khớp nối / vách đầu toa che). Trời tươi hơn REF (như M3) — chỉnh bằng ánh sáng sau. Chưa cuộn (cần code, `fe-animation`) |

Việc nên làm tiếp: chốt Q1 (cấu trúc cửa sổ) và Q2 (cách đặt/cuộn) với Art Lead, rồi đặt panorama M3 vào Unity phía sau khung cửa sổ, đứng yên, so với REF1 ở kích thước thật; ghi kết quả vào bảng này.

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-11-30 | Tạo `BACKGROUND_STYLE.md` và `BACKGROUND_LOG.md` từ bản nháp `BACKGROUND_SKILL_DRAFT.md`, kế thừa `ENVIRONMENT_COMMON.md`. Đo thô lại REF1: xác nhận cầu cùng độ cao qua các ô, phát hiện REF1 lệch prefab về dải y và kích thước cửa sổ. Thêm công thức độ phủ theo cách đặt lớp, và đề xuất mặc định cho Q1–Q11 |
| 2026-12-03 | DL-532/521: ChatGPT vẽ. Panorama một ảnh là mặc định (tách lớp chưa thử); thêm §2.0 quy trình M3, câu mô tả §1.1 theo M3, ghi chú độ phân giải §1.3, bẫy BB11–BB13 |
| 2026-12-03 | DL-534 (user duyệt): bỏ phần dự phòng SVG khỏi `BACKGROUND_STYLE.md` (§1.14 `data-part`, §2.2 quy trình vẽ/đo, §2.3 công cụ, §2.5, BB8, cổng IoU/ΔE/onion, comment SVG). Quy tắc "không bịa khi không có REF" chuyển vào §2.0 bước 2; §2.4 viết lại thành cổng chấm bằng mắt (KT/PC, BK). Không đánh số lại. File này bỏ chữ "đo lại bằng `gridcrop.ps1`" (công cụ đã xoá); REF nay ở `ArtSource/_Reference/REF.png` |
