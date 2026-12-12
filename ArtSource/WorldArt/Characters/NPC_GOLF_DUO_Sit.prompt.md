# NPC_GOLF_DUO: hai thanh niên vừa đánh golf về, T3-09 + T3-10, 1 sprite chung, 4 khung (DL-600)

- **Trạng thái:** làm 2026-12-13; user duyệt 2 bảng thiết kế; khung ngồi user lưu, Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1.
- **Thiết kế:** `fe-experiment\work\char_golf_sharp\INPUT.md`, `char_golf_flex\INPUT.md`; bảng `NPC_GOLF_SHARP_Sheet.png`, `NPC_GOLF_FLEX_Sheet.png` (= `GPT_01.png`, prompt `PROMPT_01_COPY.txt`, mẫu thân `NPC_SLEEPY_COUPLE_BOY_Sheet.png`).
- **Khung (ảnh gốc ChatGPT, `char_golf_duo_sit\`):** `_Base` (= `GPT_01.png`, prompt `PROMPT_01_Base_COPY.txt`, mẫu cặp `NPC_INDIA_DUO_Sit_Talk.png`), `_Show` (= `GPT_02b.png`, `PROMPT_02_Show_v2.txt`;
  `GPT_02.png` bỏ vì tay cầm điện thoại bị vặn ngược), `_Swing` (`GPT_03.png`), `_Flick` (`GPT_04.png`); các prompt sau đính kèm lại GPT_01 để sửa từ khung gốc.
- **Hậu kỳ** (`gd_post.py`, cách `id_post.py`): khung sau = Base + vùng đổi (Show/Flick y < 720; Swing y < 720 và x > 680), dời −1/−2/−2 hàng; chỉnh màu từng mảng. Cắt 966 × 925.
- **Đo:** tâm chân T3-09 x 160, T3-10 x 568 → pivot (0.3768, 0.0086) = giữa hai người, đế giày; **PPU 360** (345 trông to hơn cặp văn phòng).
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/GolfDuo` (x 25.35 = giữa Seat_09/10; bản sao `OfficeDuo`): `D0_GOLF_DUO`, `DayProp` ngày 1 che `Seat_09/10/Passenger`, collider 2.2 × 2.6 (0, 1.3);
  vòng Base, Base, Show, Show, Base, Swing, Swing, Base, Flick, Base; giữ 0.6–1.2 s.
