# NPC_INDIA_DUO: hai ông Ấn Độ nói chuyện, T3-01 + T3-02, 1 sprite chung, 4 khung (DL-594)

- **Trạng thái:** làm 2026-12-12; user duyệt 2 bảng thiết kế và khung Talk; 3 khung sau user đã lưu, Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1 (DL-585).
- **Thiết kế:** phiếu `fe-experiment\work\char_india_duo\INPUT.md`. Bảng `NPC_INDIA_KURTA_Sheet.png` (= `GPT_01_KURTA.png`, prompt `PROMPT_01_KURTA_COPY.txt`) +
  `NPC_INDIA_SHIRT_Sheet.png` (= `GPT_01_SHIRT.png`, prompt `PROMPT_01_SHIRT_COPY.txt`; bảng vẽ mắt gạch, dáng ngồi dùng mắt chấm). Ảnh mẫu dáng người: `NPC_OFFICE_MAN_Sheet.png`.
- **Khung (ảnh gốc ChatGPT, nền trong suốt có quầng sáng):** `NPC_INDIA_DUO_Sit_Talk` (= `char_india_duo_sit\GPT_01.png`, prompt `PROMPT_01_Talk_COPY.txt`; mẫu cặp ngồi `NPC_MOM_KID_Sit_Look.png`),
  `_WobbleR` / `_WobbleL` (= `GPT_02_WobbleR.png` / `GPT_03_WobbleL.png`, ông sơ mi nghiêng đầu ~15° mắt cười), `_Twist` (= `GPT_04_Twist.png`); prompt `PROMPT_02_WobbleR.txt`, `PROMPT_03_WobbleL.txt`, `PROMPT_04_Twist.txt` (sửa từ Talk).
- **Hậu kỳ:** alpha ≤ 40 → 0, bỏ quầng (alpha < 128 cách nét đặc > 2.5 px), ≥ 245 → 255; bỏ mảng lẻ < 200 px. Mọi khung sau dời +1 hàng.
  Khung sau = Talk + chỉ dán vùng đổi (viền mờ σ 2): Wobble = đầu ông sơ mi (x ≥ 790, y < 350); Twist = y < 715, x < 930, trừ đầu ông sơ mi. Màu: dời theo trung vị vùng chung, rồi **chỉnh từng mảng màu** (user thấy lệch màu giữa các khung: da mặt ông sơ mi ở Wobble sáng hơn tới +18): bảng màu phẳng của Talk trong vùng quanh chỗ ghép, mỗi mảng của khung sau dời về màu Talk gần nhất (quyết định trên ảnh lọc trung vị 7 px, dời mượt σ 3, giữ nét); sau chỉnh lệch ≤ 2. Cắt chung 850 × 952. Script `id_post.py` (scratchpad).
- **Đo:** sàn y 944 (trong PNG); tâm chân ông kurta x 214, ông sơ mi x 642.5 → cách 428 px = **1.24 u ở PPU 345** (rộng hơn 1 ghế như cặp video call); cao ngồi 2.71 u.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_INDIA_DUO_Sit_*.png`, PPU 345, pivot Custom (0.5038, 0.0074) = giữa hai người, đế giày; importer chép từ `NPC_GAME_DUO_Sit_Play1`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/IndiaDuo` (x local 2.0 = giữa Seat_01/02; bản sao `Carriage_T2/GameDuo`): `DialogueProp` `D0_INDIA_DUO`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_01/02/Passenger`),
  collider (2.2 × 2.75, offset 0, 1.38); `Body` `SpriteFrameLoop` Talk, Talk, WobbleR, WobbleL, WobbleR, WobbleL, Talk, Twist, Twist; giữ 0.35–0.7 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
