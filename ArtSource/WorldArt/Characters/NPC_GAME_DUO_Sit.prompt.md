# NPC_GAME_DUO: hai học sinh chơi game, T2-01 + T2-02, 1 sprite chung, 4 khung (PROPOSED)

- **Trạng thái:** làm 2026-12-12; Claude đánh giá đạt; **chưa được user xem trong game**. Ngày 1 only (DL-585).
- **Thiết kế:** phiếu `fe-experiment\work\char_game_duo\INPUT.md`. Bảng `NPC_GAME_DUO_A_Sheet.png` (A, nóng tính, trái) + `NPC_GAME_DUO_B_Sheet.png` (B, bình thản, phải).
  User 2026-12-12 (DL-586): đeo **khăn quàng đỏ**, học sinh **cấp 2 (~14)**; khăn chỉ có ở dáng ngồi (bảng không vẽ lại).
- **Khung (ảnh gốc ChatGPT, nền trong suốt):** `NPC_GAME_DUO_Sit_Play1` (= `char_game_duo_sit\GPT_01.png`), `Play2` (= `GPT_B`, A nghiêng máy),
  `PunchL` (= `GPT_C`, A đấm vai B, B né), `PunchR` (= `GPT_D`, B đấm lại, A né; vòng 1 `GPT_D_v1_thickline.png` bỏ vì viền đen dày, vẽ lại có câu "pixel-identical").
  Prompt: `char_game_duo_sit\PROMPT_01.md` (khung A), `PROMPT_02.md` + `PROMPT_0{2,3,4}_*.txt` (khung sau, sửa từ khung A).
- **Hậu kỳ:** chân (từ y 760, hòa 740–760) lấy từ khung A cho mọi khung → chân không giật; alpha ≤ 25 → 0, ≥ 250 → 255, RGB trong suốt → 0; cắt chung khung (hợp bbox + 6 px) 677×863.
  Đồng bộ màu (user 2026-12-12, frame nhấp nháy sáng/tối): mỗi khung dời màu theo từng vùng về trung vị của `Play1` (vùng = bảng 18 màu của Play1), 2 lượt; chênh lớn nhất trước 14 / 24 / 42 → sau ≤ 4 (trên 255). Lượt 2 (user: điện thoại xanh vẫn nháy): món nhỏ chỉnh riêng theo Play1: điện thoại xanh (lệch tới 18), khăn/dây đỏ (tới 9), tóc A (tới 6) → khớp trung vị Play1.
- **Đo:** sàn y 982; tâm chân A x 612.5, B x 913.5 (cách 301 px); đầu A ≈ bảng (thang 1.0) → A đứng 959 px ≈ 2.90 u → **PPU 330**; hai hông cách 0.91 u (ghế cách 1.0 u, ngồi sát).
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_GAME_DUO_Sit_*.png`, PPU 330, pivot Custom (0.5377, 0.007) = giữa hai chân đôi, đế giày; cỡ 2.05 × 2.62 u.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/GameDuo` (x local 2.0 = giữa Seat_01/02; bản sao cấu trúc `MuBoy`): `DialogueProp` `D0_GAME_DUO`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_01/02/Passenger`);
  `Body` `SpriteFrameLoop` 18 khung = (Play1, Play2) × 4, PunchL, (Play1, Play2) × 4, PunchR; giữ 0.4–0.9 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
