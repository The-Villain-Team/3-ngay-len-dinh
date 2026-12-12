# NPC_FAN_GRANDPA_Sit_*: dáng ngồi + vòng lặp khung (PROPOSED)

- **Trạng thái:** user cho import 2026-12-11. Ảnh gốc ChatGPT (chưa hậu kỳ): `NPC_FAN_GRANDPA_Sit_Fan1.png` = `GPT_02.png`, `NPC_FAN_GRANDPA_Sit_Fan2.png` = `GPT_B.png` trong `fe-experiment\work\char_fan_grandpa_sit\`.
- **Prompt:** `fe-experiment\work\char_fan_grandpa_sit\PROMPT_01.md` (khung A) + `PROMPT_01b.md` + `PROMPT_02.md` (các khung sau, sửa từ khung A).
- **Động tác:** Quạt bằng tay TRÁI, quạt bên phải màn hình (user chọn). Khung A = `GPT_02` (sửa từ `GPT_01` theo `PROMPT_01b.md`).
- **Hậu kỳ:** alpha ≤25 → 0, ≥250 → 255; mọi khung cắt **chung một khung** (hợp bbox + 6 px). Game: `Frontend/WorldArt/Characters/NPC_FAN_GRANDPA_Sit_*.png`, PPU 465 (theo cỡ đầu so với bảng thiết kế, cân với chiều cao ngồi), pivot (0.3594, 0.0059) = giữa bàn chân / đế.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T1/FanGrandpa` (T1-12 `FanGrandpa` x 35.90); `NPC/SpriteFrameLoop` trên Body: Fan1 ↔ Fan2, giữ 0.25–0.45 s. Hành khách nền của ghế đó tắt renderer.
