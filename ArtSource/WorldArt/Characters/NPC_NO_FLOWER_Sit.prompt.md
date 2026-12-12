# NPC_NO_FLOWER: thanh niên ghét hoa, T3-03, 4 khung (DL-595)

- **Trạng thái:** làm 2026-12-13; user duyệt bảng thiết kế và các khung ngồi (qua ảnh); **chưa được user xem trong game**. Chỉ ngày 1 (Khánh và bó hoa chỉ có ngày 1).
- **Thiết kế:** phiếu `fe-experiment\work\char_noflower\INPUT.md`. Bảng `NPC_NO_FLOWER_Sheet.png` = `GPT_02b.png`: GPT_01 (prompt gốc, mũ hạ) → GPT_02 (sửa bằng `PROMPT_02_COPY.txt`: mũ trùm, tay đút túi, biển cấm nhỏ trên mũ) → Claude tô xoá biển cấm trên mũ (user bỏ). `PROMPT_01_COPY.txt` bị sửa sau khi vẽ, không còn là bản gốc. Ảnh mẫu: `Character_REF.png`, `NPC_BOOKWORM_Sheet.png`.
  Lỗi nhỏ còn trên bảng: góc nghiêng vẽ biển ngực lệch sang hông (khung ngồi nhìn thẳng nên không ảnh hưởng).
- **Khung (ảnh gốc ChatGPT, nền trong suốt có quầng sáng):** `NPC_NO_FLOWER_Sit_Sit` (= `char_noflower_sit\GPT_01.png`, prompt `PROMPT_01_Sit_COPY.txt`; mẫu dáng ngồi `NPC_BOOKWORM_Sit_Read.png`),
  `_Glare` (= `GPT_02_Glare.png`), `_BrushUp` (= `GPT_03_BrushUp.png`), `_BrushDown` (= `GPT_03_BrushDown.png`, user lưu tên 03); prompt `PROMPT_02_Glare.txt`, `PROMPT_03_BrushUp.txt`, `PROMPT_04_BrushDown.txt` (mỗi khung sửa từ GPT_01).
- **Hậu kỳ** (`nf_post.py`, scratchpad, cùng cách `id_post.py`): làm sạch alpha, bỏ quầng; khung sau = Sit + vùng đổi (Glare: y < 745; Brush: y < 1095); BrushUp dời −1 hàng; chỉnh màu từng mảng về bảng màu của Sit. Cắt chung 455 × 1157.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_NO_FLOWER_Sit_*.png`, **PPU 465** (PPU 420 trông to hơn Khánh vì mũ trùm; đã chụp so sánh), pivot Custom (0.4989, 0.0061) = giữa hai chân, đế giày; importer chép từ `NPC_GAME_DUO_Sit_Play1`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T3/NoFlower` (x local 11.55 = Seat_03; bản sao `Carriage_T2/OfficeMan`): `DialogueProp` `D0_NO_FLOWER`, `HoverHighlight`, `DayProp` (ngày 1; che `Seat_03/Passenger`), collider 1.0 × 2.5 (offset 0, 1.25);
  `Body` `SpriteFrameLoop` Sit, Sit, Sit, Glare, Glare, BrushUp, BrushDown, BrushUp, BrushDown; giữ 0.3–0.7 s. Thoại thêm vào `StorySystemsHost._dialogueFiles`.
