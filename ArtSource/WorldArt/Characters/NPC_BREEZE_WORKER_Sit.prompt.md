# NPC_BREEZE_WORKER_Sit_*: dáng ngồi + vòng lặp khung (PROPOSED)

- **Trạng thái:** user cho import 2026-12-11. Ảnh gốc ChatGPT (chưa hậu kỳ): `NPC_BREEZE_WORKER_Sit_Breeze1.png` = `GPT_01.png`, `NPC_BREEZE_WORKER_Sit_Breeze2.png` = `GPT_B.png` trong `fe-experiment\work\char_breeze_worker_sit\`.
- **Prompt:** `fe-experiment\work\char_breeze_worker_sit\PROMPT_01.md` (khung A) + `PROMPT_02.md` (các khung sau, sửa từ khung A).
- **Động tác:** Thỉnh thoảng ngẩng mặt, nhắm mắt hóng gió. Khung B nghiêng yếu (đầu lệch ~16 px); user cho dùng tạm 2026-12-11, có thể làm lại.
- **Hậu kỳ:** alpha ≤25 → 0, ≥250 → 255; mọi khung cắt **chung một khung** (hợp bbox + 6 px). Game: `Frontend/WorldArt/Characters/NPC_BREEZE_WORKER_Sit_*.png`, PPU 424.5 (theo cỡ đầu so với bảng thiết kế, cân với chiều cao ngồi), pivot (0.4805, 0.0063) = giữa bàn chân / đế.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T1/BreezeWorker` (T1-11 `BreezeWorker` x 34.90); `NPC/SpriteFrameLoop` trên Body: Breeze1 ↔ Breeze2, giữ 1.5–4 s. Hành khách nền của ghế đó tắt renderer.
