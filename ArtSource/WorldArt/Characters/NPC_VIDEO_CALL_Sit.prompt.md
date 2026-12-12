# NPC_VIDEO_CALL: ông cụ gọi video + cháu gái, T2-11 + T2-12, 1 sprite chung, 4 khung (DL-590)

- **Trạng thái:** làm 2026-12-12; user duyệt 2 bảng thiết kế và 4 khung; **chưa được user xem trong game**. Chỉ ngày 1 (DL-585).
- **Thiết kế:** phiếu `fe-experiment\work\char_video_call\INPUT.md`. Bảng `NPC_CALL_GRANDPA_Sheet.png` (= `GPT_01_GRANDPA.png`, prompt `PROMPT_01_GRANDPA.md`) +
  `NPC_CALL_GRANDDAUGHTER_Sheet.png` (= `GPT_02_GRANDAUGHTER.png`, prompt `PROMPT_02_GRANDDAUGHTER.md`; vòng 01 giống Milk Tea Girl nên user đổi sang tóc bob nâu khói, đồ hiện đại).
- **Khung (ảnh gốc ChatGPT, nền trong suốt có quầng sáng):** `NPC_VIDEO_CALL_Sit_Squint` (= `char_video_call_sit\GPT_01.png`, prompt `PROMPT_01_Squint.md`; ông cầm máy tay TRÁI, mắt gạch ngang),
  `_Point` (= `GPT_02_Point.png`, cháu chạm cạnh máy), `_Close` (= `GPT_03_Close.png`, ông kéo máy sát mặt, mắt tròn), `_Wave` (= `GPT_04_Wave.png`, ông vẫy, hai người mắt cười); prompt `PROMPT_0{2,3,4}_*.txt` (sửa từ Squint).
- **Hậu kỳ:** alpha ≤ 40 → 0, bỏ quầng (alpha < 128 cách nét đặc > 2.5 px, giữ nét mảnh như gọng kính), ≥ 245 → 255; bỏ mảng lẻ < 200 px. Mọi khung sau dời +1 hàng.
  Khung sau = Squint + chỉ dán vùng đổi (viền mờ σ 1.5): Point = cháu (x ≥ 690, y < 720); Close = ông phần trên (x < 800, y < 560); Wave = ông phần trên + bên tay phải tới đùi (x < 560, y < 720) + mặt cháu.
  Màu: dời toàn cục theo trung vị vùng chung (Point +1/+3/+2, Close -2, Wave -6/-4/-3). Cắt chung khung 770 × 905.
- **Đo:** sàn y 896 (trong PNG); tâm chân ông x 206.5, cháu x 631 → cách 1.29 u ở **PPU 330** (hai người ngồi rộng hơn 1 ghế, mỗi người lệch ~0.14 u ra ngoài tâm ghế); cao ngồi 2.70 u.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_VIDEO_CALL_Sit_*.png`, PPU 330, pivot Custom (0.5438, 0.0088) = giữa hai đôi chân, đế giày; importer chép từ `NPC_GAME_DUO_Sit_Play1`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/VideoCall` (x local 35.4 = giữa Seat_11/12; bản sao `GameDuo`): `DialogueProp` `D0_VIDEO_CALL`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_11/12/Passenger`),
  collider (1.95 × 2.6, offset -0.1, 1.33); `Body` `SpriteFrameLoop` Squint, Point, Squint, Close, Wave, Wave; giữ 0.7–1.4 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
