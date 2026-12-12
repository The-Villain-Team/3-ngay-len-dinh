# NPC_MOM_KID: bé gái ngắm cửa sổ + mẹ, T2-09 + T2-10, 1 sprite chung, 3 khung (DL-589)

- **Trạng thái:** làm 2026-12-12; user duyệt bảng thiết kế, 3 khung và bản gắn trong game (2026-12-12); sau đó user bỏ tay mẹ vịn lưng bé (bàn tay nhìn dị) → mẹ chỉ ngồi nhìn, hai tay trên túi. Chỉ ngày 1 (DL-585).
- **Thiết kế:** phiếu `fe-experiment\work\char_mom_kid\INPUT.md`. Bảng `NPC_WINDOW_KID_Sheet.png` (bé ~6, 4 góc gồm sau lưng; = `GPT_01_KID.png`) +
  `NPC_KID_MOM_Sheet.png` (mẹ ~32; = `GPT_01_MOM.png`). Prompt bảng: `char_mom_kid\PROMPT_01_KID.md`, `PROMPT_01_MOM.md` (đạt vòng 01).
- **Khung (ảnh gốc ChatGPT, nền trong suốt có quầng sáng mờ):** `NPC_MOM_KID_Sit_Look` (= `char_mom_kid_sit\GPT_01c.png`, sửa từ `GPT_01.png` bằng `PROMPT_05_NoHold.txt`; `PROMPT_04_FixHand.txt` bị bỏ),
  `_Point` (= `GPT_02_Point.png`, bé giơ tay phải chỉ ra cửa sổ), `_Turn` (= `GPT_03_Turn.png`, bé quay đầu sang mẹ, cả hai mắt cười); prompt `PROMPT_02_Point.txt`, `PROMPT_03_Turn.txt` (sửa từ Look).
- **Hậu kỳ:** alpha ≤ 40 → 0, bỏ quầng (alpha < 250 cách nét đặc > 2.5 px), ≥ 245 → 255. Point dời (-2 hàng, +2 cột), Turn (-2, +1) cho khớp Look mới.
  Point / Turn = khung Look + chỉ dán vùng đổi: phần trên người bé (x < 742, trên mép tay mẹ cũ trong khung nguồn) và chỉ hai mắt cười của mẹ (Turn; mắt chấm của Look tô màu da trước), viền mờ σ 1.5; Point xoá thêm mảnh bàn tay bé của Look còn sót ở hông; còn lại (mẹ, chân bé, sandal) lấy nguyên từ Look → không giật.
  Màu: dời toàn cục theo trung vị vùng chung (Point -9/-9/-11, Turn ≈ 0). Cắt chung khung 658 × 931. Script: `post4.py` (scratchpad).
- **Đo:** sàn y 923 (trong PNG); bé và mẹ cách 1.03 u ở **PPU 330** (như GameDuo); cao ngồi 2.75 u; tay bé chạm mép lưng ghế (~1.69 u).
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_MOM_KID_Sit_*.png`, PPU 330, pivot Custom (0.4981, 0.0075); importer chép từ `NPC_GAME_DUO_Sit_Play1`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/MomKid` (x local 25.35 = giữa Seat_09/10; bản sao `GameDuo`): `DialogueProp` `D0_MOM_KID`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_09/10/Passenger`),
  collider (1.9 × 2.7, offset 0, 1.38); `Body` `SpriteFrameLoop` Look, Look, Point, Look, Turn; giữ 0.6–1.2 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
