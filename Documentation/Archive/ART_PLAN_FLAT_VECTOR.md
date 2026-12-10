# Kế hoạch đồ họa: Flat Vector 2D

> **Trạng thái: PROPOSED** (Claude soạn ngày 2026-11-22 theo yêu cầu của người dùng). Người dùng đã chọn phong cách
> **Flat Vector 2D**. Mọi con số, công cụ và thứ tự bên dưới chỉ là đề xuất. Các mục đánh dấu **[Cần quyết định]** phải được
> duyệt trước khi làm (package, Project Settings, cấu trúc). GDD không quy định phong cách hình ảnh. Prototype 1 vẫn ưu tiên
> chơi được hơn đẹp (DL-104, DL-218), nên phần đồ họa đi **song song** và **không được làm hỏng gameplay hay test**.

## 1. Những gì đã có trong game (ràng buộc kỹ thuật)

| Mục | Hiện tại | Ý nghĩa cho đồ họa |
|---|---|---|
| Góc nhìn | Ngang (side view), camera chỉ theo trục ngang | Vẽ nhân vật và toa tàu nhìn nghiêng / 3/4 nghiêng |
| Khung hình | Camera orthographic size 2.925 → khung **10.4 × 5.85 unit** | 1 unit ≈ 185 px ở màn 1080p |
| NPC greybox | Hình chữ nhật cao khoảng **2.4 unit** | Nhân vật xuất ra cao khoảng **450 px** (1080p) hoặc 900 px (bản @2x) |
| Renderer | URP 2D Renderer | Có thể dùng 2D Light nhẹ và post-processing (vignette, color grading) |
| UI | uGUI + TextMeshPro, font LiberationSans-Vietnamese, canvas tham chiếu 1920 × 1080 | Skin UI là các sprite 9-slice; font mới phải có đủ dấu tiếng Việt |
| Bối cảnh | Tuyến metro Bến Thành – Suối Tiên (ga Nhà hát Thành phố, An Phú, …) | Cửa sổ nhìn ra thành phố, đoạn đi trên cao |
| Hạn chế | NPC **chưa có tư thế ngồi**; NPC nền (đám đông) đang là bản sao xám của sprite cô gái | Mỗi NPC cần sprite **đứng + ngồi**; đám đông cần bộ thân dùng lại được |

## 2. Hướng dẫn phong cách (style guide)

> **[Ghi chú 2026-11-26]** Phong cách chuẩn là `ARTGUIDE.md` (DL-538). Mục này không còn áp dụng; giữ để tham khảo.

- **Hình khối:** khối phẳng, góc bo, ít chi tiết. Mỗi khối chỉ có 1 tông chính và **1 tông bóng** (không gradient,
  hoặc gradient rất nhẹ cho bầu trời).
- **Viền:** chọn một trong hai và dùng nhất quán **[Cần quyết định]**: (a) không viền, tách khối bằng màu (gọn, hiện đại),
  **đề xuất**; (b) viền mảnh tối màu 2–3 px @1x (dễ đọc hơn khi nhiều NPC đứng chồng nhau).
- **Bảng màu:** giới hạn 16–20 màu cho toàn game. Gợi ý: nội thất toa sáng, trung tính (xám xanh, kem), NPC dùng màu
  bão hòa vừa phải để nổi trên nền, màu nhấn cho thứ tương tác được (spot Investigate, NPC hover).
  Ánh sáng theo thời gian: mỗi ngày một bộ màu cửa sổ (sáng / chiều / hoàng hôn) nếu sau này có Ngày 2–3.
- **Tỉ lệ nhân vật:** khoảng 5–6 đầu (bán thực tế, hợp thể loại truyện đời thường). Mặt đơn giản: mắt chấm hoặc mắt hạt,
  biểu cảm qua lông mày và miệng.
- **Nhận diện NPC bằng hình bóng (silhouette):** mỗi nhân vật có 1 đặc điểm nhìn từ xa là nhận ra: Khánh ôm bó hoa,
  cô gái có kẹp tóc hồng, anh công nhân có vết băng bó, … (lấy đúng chi tiết đã có trong GDD và spot Investigate,
  không thêm chi tiết cốt truyện mới).
- **Đọc được:** NPC phải tách khỏi nền ở độ thu nhỏ 50%. Kiểm tra bằng cách chuyển ảnh chụp màn hình sang thang xám.

## 3. Quy trình kỹ thuật (pipeline)

1. **Công cụ vẽ:** Figma, Inkscape (miễn phí) hoặc Affinity Designer / Illustrator. Lưu file gốc (`.fig` / `.svg` / `.afdesign`)
   **ngoài** thư mục Unity hoặc trong `Art/Source/` nếu team đồng ý **[Cần quyết định]**.
2. **Đưa vào Unity** **[Cần quyết định]**:
   - **(Đề xuất) Xuất PNG @2x** rồi import dạng Sprite. Không cần package mới, ổn định, dễ làm.
   - Hoặc dùng package **Vector Graphics** (`com.unity.vectorgraphics`) để import SVG trực tiếp: nét luôn sắc khi zoom,
     nhưng là package preview và cần sửa `Packages/manifest.json` (cần team duyệt).
3. **Import settings (PNG):** Sprite (2D and UI), Pixels Per Unit **370** cho bản @2x (≈ 185 @1x, khớp khung 5.85 unit),
   Filter Bilinear, Compression High Quality hoặc None, tắt Mip Maps, pivot **Bottom Center** cho nhân vật (chân chạm sàn).
> **[Ghi chú 2026-11-26]** Mục 2 (định dạng) đã chốt ở DL-535; mục 4 (thư mục, tên file) được thay bằng
> `FRONTEND_GUIDE.md` (DL-536). Phần dưới giữ để tham khảo.

4. **Cấu trúc thư mục** (đề xuất): `Art/Characters/<NPC_ID>/`, `Art/Train/`, `Art/Backgrounds/`, `Art/Investigate/`,
   `Art/UI/`. Tên file: `<NPC_ID>_<pose>.png` (ví dụ `NPC_KHANH_stand.png`, `NPC_KHANH_sit.png`).
5. **Sprite Atlas** theo khu vực (nhân vật, toa tàu, UI) để giảm draw call.
6. **Sorting Layers** **[Cần quyết định, sửa Project Settings]**: `Background` (cửa sổ, thành phố) → `TrainBack` (tường, ghế)
   → `Characters` → `TrainFront` (tay vịn, cột phía trước) → `FX`. Hiện tại dự án có thể đang dùng Order in Layer; cần kiểm tra
   trước khi đổi.
7. **Hoạt ảnh** **[Cần quyết định]**:
   - (Đề xuất cho Prototype) **thay sprite theo tư thế** (đứng / ngồi / đi 4–6 frame) + nhún nhẹ bằng code. Rẻ, hợp flat vector.
   - Hoặc **cut-out rig** bằng package 2D Animation + PSD Importer: mượt hơn nhưng tốn công rig và cần thêm package.
8. **Thay greybox an toàn:** chỉ đổi sprite trên `SpriteRenderer`; **giữ nguyên collider, vị trí marker và ID** để test
   EditMode/PlayMode không vỡ. Sau mỗi đợt: chạy toàn bộ test + chơi thử `BaoEvent_Test`.

## 4. Danh sách asset (theo thứ tự ưu tiên)

| Ưu tiên | Nhóm | Nội dung | Ghi chú |
|---|---|---|---|
| 1 | Bộ toa tàu (modular) | Tường + cửa sổ, ghế dọc (ngồi được), cửa lên xuống, khớp nối giữa các toa, sàn, tay vịn, đèn trần | Ghép thành 4 toa T1–T4; ghế phải khớp vị trí anchor ghế hiện có |
| 2 | Nhân vật chính | Đứng, ngồi, đi, đứng dậy | Người chơi nhìn thấy nhiều nhất |
| 3 | NPC có tên | Báo, Quân, cô gái kẹp tóc hồng, Khánh, bạn gái Khánh, anh công nhân, Chương, Tân, Ánh Dương | Mỗi NPC: đứng + ngồi (+ 1 biểu cảm nếu có cảnh cần) |
| 4 | Cửa sổ / nền | Thành phố nhìn từ tuyến trên cao, 2–3 lớp parallax, cảnh sân ga | Cuộn ngang khi tàu chạy, dừng khi vào ga |
| 5 | Skin UI | Hộp thoại, bong bóng suy nghĩ, nút lựa chọn, toast, hộp xác nhận, HUD thể lực / công đức | 9-slice; giữ chữ dễ đọc (DL-218) |
| 6 | Cận cảnh Investigate | Đồng hồ, kẹp tóc, thẻ sinh viên, dây chuyền, túi áo, … (các spot đang là greybox) | Vẽ to hơn vì xem trong Focus View |
| 7 | Cảnh Ending | Ending 1 (cầu hôn) và Ending 2 (nhìn qua cửa sổ ở ga An Phú, hai người đứng đối diện, không lộ kết quả) | Theo đúng Visual Direction của GDD §9 |
| 8 | Đám đông / NPC câu giờ | 3–4 bộ thân cơ bản × đổi màu áo, tóc, phụ kiện | Dùng cho hành khách nền và các NPC câu giờ sắp viết |

## 5. Các mốc (milestone) đề xuất

| Mốc | Việc | Xong khi |
|---|---|---|
| M0 Style test | 1 khoang toa (2 ghế + cửa sổ) + nhân vật chính + 1 NPC, ghép vào một scene thử | Người dùng duyệt phong cách, bảng màu, có viền hay không |
| M1 Toa tàu | Bộ toa modular thay greybox trong `BaoEvent_Test` | Đi hết 4 toa không lỗi, ghế ngồi đúng chỗ, test pass |
| M2 Nhân vật | Nhân vật chính + NPC có tên (đứng + ngồi) | Mọi sự kiện Ngày 1 vẫn chạy đúng; bổ sung tư thế ngồi cho NPC (cần code nhỏ) |
| M3 Không khí | Parallax cửa sổ, 2D Light nhẹ, vignette / color grading | Vẫn đủ sáng để đọc chữ và nhận ra NPC |
| M4 UI skin | Hộp thoại, suy nghĩ, HUD, toast, xác nhận | Chữ tiếng Việt đúng dấu, không che gameplay |
| M5 Investigate + Ending | Cận cảnh các spot, cảnh Ending 1/2 | Spot vẫn bấm giữ được đúng vùng |
| M6 Đám đông | Bộ thân dùng lại + đổi màu cho hành khách nền / NPC câu giờ | Thay bản sao xám của cô gái |

## 6. Cần người dùng quyết định trước khi bắt đầu

1. Có viền hay không viền (mục 2). **Đề xuất:** không viền.
2. PNG @2x hay package Vector Graphics (mục 3.2). **Đề xuất:** PNG @2x.
3. Hoạt ảnh thay sprite hay cut-out rig (mục 3.7). **Đề xuất:** thay sprite.
4. Thêm Sorting Layers vào Project Settings (mục 3.6).
5. Ai vẽ và bằng công cụ gì; có giữ file gốc trong repo không (mục 3.1).
6. Font UI mới (nếu muốn đổi Liberation Sans): phải có đủ ký tự tiếng Việt.

## 7. Ghi chú cho NPC câu giờ (việc người dùng định làm tiếp)

- Đây là **nội dung mới**: tên, lời thoại, số ga tốn thêm là do người dùng quyết định; Claude chỉ hỗ trợ kỹ thuật.
- Cách thêm theo hệ thống có sẵn (DEV_NOTES § Adding content): hằng số trong `NpcIds`, GameObject + `NpcActor` trong scene
  (đăng ký trong `NpcMoverHost`), file thoại JSON trong `Data/Dialogue`, gán vào `_dialogueFiles` và `_npcDialogues` của
  `StorySystemsHost`. Giữ quy tắc DL-501: mỗi menu có "Investigate" (nếu NPC có spot) và lựa chọn rời đi ("Mà thôi.").
- **Làm tốn thời gian:** thời gian trong game tính bằng ga (DL-488). Một lựa chọn thoại có thể tiêu ga bằng effect
  `{ "type": "Command", "command": "SPEND_STATIONS", "args": "1:<KHÓA_DUY_NHẤT>" }` (đã dùng trong `D1_KHANH.json`); khóa
  giúp chỉ trừ một lần. Ai muốn trừ nhiều lần thì cần quyết định thêm.
- **Đồ họa:** NPC câu giờ dùng bộ thân đám đông (mốc M6) đổi màu, không cần vẽ riêng.
