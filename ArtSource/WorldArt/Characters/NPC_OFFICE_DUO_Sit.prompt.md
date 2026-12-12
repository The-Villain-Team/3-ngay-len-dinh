# NPC_OFFICE_DUO: ông chú ngủ gật + chị văn phòng, T3-07 + T3-08, 1 sprite chung, 4 khung (DL-599)

- **Trạng thái:** làm 2026-12-13; user duyệt 2 bảng thiết kế; các khung ngồi user đã lưu, Claude kiểm tra đạt; **chưa được user xem trong game**. Chỉ ngày 1.
- **Thiết kế:** `fe-experiment\work\char_office_uncle\INPUT.md`, `char_office_lady\INPUT.md`. Bảng `NPC_OFFICE_UNCLE_Sheet.png` (= `GPT_02.png`: GPT_01 sửa bằng `PROMPT_02_COPY.txt` → áo đóng thùng, không hói; mẫu thân `NPC_OFFICE_MAN_Sheet.png`),
  `NPC_OFFICE_LADY_Sheet.png` (= `GPT_01.png`; mẫu thân `NPC_LIPSTICK_LADY_Sheet.png`).
- **Khung (ảnh gốc ChatGPT):** `NPC_OFFICE_DUO_Sit_Doze` (= `char_office_duo_sit\GPT_01.png`, user lưu tên `GPT-01.png`, Claude đổi tên; prompt `PROMPT_01_Doze_COPY.txt`, mẫu cặp `NPC_INDIA_DUO_Sit_Talk.png`),
  `_Nod`, `_Lean`, `_Glance` (`GPT_02_Nod.png`, `GPT_03_Lean.png`, `GPT_04_Glance.png`; prompt `PROMPT_02..04_*.txt`, sửa từ GPT_01).
- **Hậu kỳ** (`od_post.py`): khung sau = Doze + vùng đổi (Nod: nửa trái y < 700, x < 772; Lean/Glance: y < 700); dời −2/−1/−2 hàng; chỉnh màu từng mảng. Cắt 694 × 892.
- **Đo:** tâm chân chú x 166.5, chị x 564 → cách 397.5 px = 1.15 u ở **PPU 345**; pivot (0.5263, 0.009) = giữa hai người, đế giày.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/OfficeDuo` (x 23.35 = giữa Seat_07/08; bản sao `IndiaDuo`): `DialogueProp` `D0_OFFICE_DUO`, `DayProp` ngày 1 che `Seat_07/08/Passenger`, collider 2.2 × 2.6 (0, 1.3);
  vòng Doze, Doze, Nod, Doze, Lean, Lean, Glance, Glance, Lean, Doze; giữ 0.5–1.0 s.
