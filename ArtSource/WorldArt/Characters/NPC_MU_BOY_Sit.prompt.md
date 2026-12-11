# NPC_MU_BOY_Sit_*: dáng ngồi + vòng lặp khung (PROPOSED)

- **Trạng thái:** user cho import 2026-12-11. Ảnh gốc ChatGPT (chưa hậu kỳ): `NPC_MU_BOY_Sit_Swing1.png` = `GPT_01.png`, `NPC_MU_BOY_Sit_Swing2.png` = `GPT_B.png`, `NPC_MU_BOY_Sit_Swing3.png` = `GPT_C.png` trong `fe-experiment\work\char_mu_boy_sit\`.
- **Prompt:** `fe-experiment\work\char_mu_boy_sit\PROMPT_01.md` (khung A) + `PROMPT_02.md` (các khung sau, sửa từ khung A).
- **Động tác:** Đung đưa chân luân phiên.
- **Hậu kỳ:** alpha ≤25 → 0, ≥250 → 255; mọi khung cắt **chung một khung** (hợp bbox + 6 px). Game: `Frontend/WorldArt/Characters/NPC_MU_BOY_Sit_*.png`, PPU 519 (theo cỡ đầu so với bảng thiết kế, cân với chiều cao ngồi), pivot (0.464, 0.0059) = giữa bàn chân / đế.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T1/MuBoy` (T1-09 `MuBoy` x 24.85, Body y +0.04 (mông chạm mép đệm ghế, chân vẫn lơ lửng; trước là +0.23 trông như ngồi trên không), Body Order in Layer 2 (tay luôn trên tay `SleepyDad`)); `NPC/SpriteFrameLoop` trên Body: Swing1, Swing2, Swing1, Swing3, giữ 0.25–0.45 s. Hành khách nền của ghế đó tắt renderer.
