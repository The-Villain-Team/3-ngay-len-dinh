# NPC_GRANDMA_DUO: bà cho cháu uống nước, T3-11 + T3-12, 1 sprite chung, 4 khung (DL-600)

- **Trạng thái:** làm 2026-12-13; user duyệt 2 bảng thiết kế (giữ cháu mắt nhắm của GPT_01) và đổi ý tưởng từ "vỗ lưng cháu ngủ" sang "bà đưa nước cho cháu"; khung ngồi Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1.
- **Thiết kế:** `fe-experiment\work\char_grandma_pat\INPUT.md`, `char_grandkid_sleep\INPUT.md`; bảng `NPC_GRANDMA_PAT_Sheet.png` (mẫu thân `NPC_MARKET_GRANDMA_Sheet.png`), `NPC_GRANDKID_SLEEP_Sheet.png` (mẫu thân `NPC_GAMER_KID_Sheet.png`).
- **Khung (ảnh gốc ChatGPT, `char_grandma_duo_sit\`):** `_Base` (= `GPT_01.png`, prompt `PROMPT_01_Base_COPY.txt`, mẫu cặp `NPC_INDIA_DUO_Sit_Talk.png`), `_Offer` (`GPT_02.png`), `_Drink` (`GPT_03.png`), `_Pat` (`GPT_04.png`, bà xoa đầu cháu); prompt `PROMPT_02..04_*.txt`.
  Mắt cháu ChatGPT vẽ cong kiểu cười hơn là ngái ngủ; giữ vì user chọn bảng đó.
- **Hậu kỳ** (`gm_post.py`): khung sau = Base + vùng y < 720, dời −1/0/0 hàng; chỉnh màu từng mảng. Cắt 772 × 945.
- **Đo:** tâm chân bà x 197.5, cháu x 606 (chân cháu lơ lửng, không chạm sàn) → pivot (0.5204, 0.0074) = giữa hai người, đế giày bà; **PPU 385** (345 làm bà to hơn mọi người).
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/GrandmaDuo` (x 35.4 = giữa Seat_11/12; bản sao `OfficeDuo`): `D0_GRANDMA_DUO`, `DayProp` ngày 1 che `Seat_11/12/Passenger`, collider 2.2 × 2.6 (0, 1.3);
  vòng Base, Base, Offer, Drink, Drink, Offer, Base, Pat, Pat, Base; giữ 0.6–1.2 s.
