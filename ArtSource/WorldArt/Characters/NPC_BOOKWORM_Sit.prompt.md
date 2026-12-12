# NPC_BOOKWORM: thanh niên đọc sách mắt đỏ sưng, T2-07, 3 khung (DL-591)

- **Trạng thái:** làm 2026-12-12; user duyệt bảng thiết kế và khung Read; Blink và Rub user đã lưu, Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1 (DL-585).
- **Thiết kế:** phiếu `fe-experiment\work\char_bookworm\INPUT.md`. Bảng `NPC_BOOKWORM_Sheet.png` (= `GPT_02.png`, tóc chẻ giữa 5/5 thập niên 90; `GPT_01.png` tóc rẽ lệch không dùng), prompt `PROMPT_01_COPY.txt` (bản sửa tóc).
  Ảnh mẫu khi vẽ bảng: `REF.png`, `Character_REF.png`, `NPC_DOZING_STUDENT_Sheet.png` (chỉ lấy dáng người trẻ).
- **Khung (ảnh gốc ChatGPT, nền trong suốt có quầng sáng):** `NPC_BOOKWORM_Sit_Read` (= `char_bookworm_sit\GPT_01.png`, prompt `PROMPT_01_Read_COPY.txt`; mẫu ngồi `NPC_OFFICE_MAN_Sit_Rest.png`),
  `_Blink` (= `GPT_02_Blink.png`, mắt nhắm cong), `_Rub` (= `GPT_03_Rub.png`, kính đẩy lên trán, dụi mắt, sách úp trên đùi); prompt `PROMPT_02_Blink.txt`, `PROMPT_03_Rub.txt` (sửa từ Read).
- **Hậu kỳ:** alpha ≤ 40 → 0, bỏ quầng (alpha < 128 cách nét đặc > 2.5 px), ≥ 245 → 255; bỏ mảng lẻ < 200 px. Blink = Read + chỉ vùng mặt (y 540–680, x 380–680 trong ảnh gốc);
  Rub dời (-2 hàng, +1 cột), lấy phần trên hàng 1120, chân/giày/đáy túi lấy từ Read; viền mờ σ 2. Màu dời theo trung vị vùng chung (Blink -3, Rub +1/+4/+2). Cắt chung 476 × 1168. Script `bw_post.py` (scratchpad).
- **Đo:** bảng cao 902 px như bảng chú văn phòng (286.6 px/u). Khung ngồi vẽ chân dài hơn tỉ lệ nên chọn **PPU 420** (cao ngồi 2.77 u, đầu 0.87 u) cho hợp ông khách du lịch T2-08 bên cạnh (đã chụp kiểm tra).
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_BOOKWORM_Sit_*.png`, PPU 420, pivot Custom (0.5221, 0.006) = giữa hai chân, đế giày; importer chép từ `NPC_GAME_DUO_Sit_Play1`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/Bookworm` (x local 22.85 = Seat_07; bản sao `OfficeMan`): `DialogueProp` `D0_BOOKWORM`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_07/Passenger`),
  collider (1.1 × 2.75, offset 0, 1.4); `Body` `SpriteFrameLoop` Read, Read, Blink, Read, Rub; giữ 0.7–1.4 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
