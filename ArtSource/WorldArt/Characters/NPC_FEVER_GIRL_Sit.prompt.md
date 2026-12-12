# NPC_FEVER_GIRL: bạn nữ bị sốt, T3-06, 3 khung (DL-599)

- **Trạng thái:** làm 2026-12-13; user duyệt bảng thiết kế; các khung ngồi user đã lưu, Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1.
- **Thiết kế:** phiếu `fe-experiment\work\char_fever_girl\INPUT.md`; bảng `NPC_FEVER_GIRL_Sheet.png` (= `GPT_01.png`, prompt `PROMPT_01_COPY.txt`; mẫu thân `NPC_SLEEPY_COUPLE_GIRL_Sheet.png`).
- **Khung (ảnh gốc ChatGPT):** `NPC_FEVER_GIRL_Sit_Rest` (= `char_fever_girl_sit\GPT_01.png`, prompt `PROMPT_01_Rest_COPY.txt`, mẫu ngồi `NPC_BOOKWORM_Sit_Read.png`), `_Nod` (`GPT_02_Nod.png`), `_Touch` (`GPT_03_Touch.png`); prompt `PROMPT_02_Nod.txt`, `PROMPT_03_Touch.txt` (sửa từ GPT_01).
  Khung Rest vẽ mắt hơi xếch (trông cau có hơn là mệt) và đầu gần như thẳng; user chưa yêu cầu sửa.
- **Hậu kỳ** (`fg_post.py` rồi `fg_fix2.py` + `fg_fix.py`, scratchpad): user báo tóc lệch giữa các khung, nên **tóc lấy từ khung Rest cho cả 3 khung**. Nod = Rest + mắt nhắm lấy từ GPT_02 (đầu không còn cúi); Touch = GPT_03 nhưng tóc thay bằng Rest, giữ cánh tay giơ lên, tô lại vùng tóc sau cánh tay cũ. Cắt 429 × 1058.
- **PNG game:** `NPC_FEVER_GIRL_Sit_*.png`, **PPU 440** (420 trông to hơn Khánh), pivot (0.493, 0.0066).
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/FeverGirl` (x 14.55 = Seat_06; bản sao `NoFlower`): `DialogueProp` `D0_FEVER_GIRL`, `DayProp` ngày 1 che `Seat_06/Passenger`, collider 1.0 × 2.4 (0, 1.2); vòng Rest, Rest, Nod, Rest, Rest, Touch, Rest; giữ 0.6–1.2 s.
