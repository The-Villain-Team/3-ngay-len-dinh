# NPC_DIVA_DUO: mẹ diva + con trai "sigma", T4-09 + T4-10, 1 sprite chung, 4 khung (DL-602)

- **Trạng thái:** làm 2026-12-13; user duyệt 2 bảng thiết kế; khung ngồi user lưu, Claude kiểm tra; **chưa được user xem trong game**. Chỉ ngày 1.
- **Thiết kế:** `fe-experiment\work\char_diva_mom\INPUT.md`, `char_sigma_son\INPUT.md`; bảng `NPC_DIVA_MOM_Sheet.png` (mẫu thân `NPC_KID_MOM_Sheet.png`), `NPC_SIGMA_SON_Sheet.png` (mẫu thân `NPC_MU_BOY_Sheet.png`); prompt `PROMPT_01_COPY.txt` (sinh bằng `gen_diva.py`, scratchpad).
- **Khung (ảnh gốc ChatGPT, `char_diva_duo_sit\`):** `_Base` (= `GPT_01.png`, prompt `PROMPT_01_Base_COPY.txt`, mẫu cặp `NPC_INDIA_DUO_Sit_Talk.png`), `_StrokeA` (`GPT_02.png`, tay áp góc hàm), `_StrokeB` (`GPT_03.png`, tay đỡ chóp cằm), `_Glance` (`GPT_04.png`).
  ChatGPT vẽ khung Glance từ dáng gốc (không đỡ cằm, chỉ liếc mắt); giữ vì vẫn hợp.
- **Hậu kỳ** (`dv_post.py` + `dv_fix.py`): khung sau = Base + vùng y < 700, dời −1 hàng; chỉnh màu từng mảng; `dv_fix.py` tô phẳng tóc mẹ và con bằng màu tóc khung Base (khung 3, 4 bị loang). Cắt 709 × 949.
- **Đo:** tâm chân mẹ x 211, con x 575.5 → pivot (0.5547, 0.0074); **PPU 350** (380 trông nhỏ hơn cặp ông bà bên cạnh).
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T4/DivaDuo` (x 25.35 = giữa Seat_09/10; bản sao `OfficeDuo`): `D0_DIVA_DUO`, `DayProp` ngày 1 che `Seat_09/10/Passenger`, collider 2.0 × 2.5 (0, 1.25);
  vòng Base, Base, StrokeA, StrokeB, StrokeA, StrokeB, Base, Glance, Glance, Base; giữ 0.45–1.0 s.
