# NPC_MARKET_GRANDMA_Sit_*: dáng ngồi + vòng lặp khung (PROPOSED)

- **Trạng thái:** user cho import 2026-12-11. Ảnh gốc ChatGPT (chưa hậu kỳ): `NPC_MARKET_GRANDMA_Sit_Tap1.png` = `GPT_01.png`, `NPC_MARKET_GRANDMA_Sit_Tap2.png` = `GPT_B2.png` trong `fe-experiment\work\char_market_grandma_sit\`.
- **Prompt:** `fe-experiment\work\char_market_grandma_sit\PROMPT_01.md` (khung A) + `PROMPT_02.md` (các khung sau, sửa từ khung A).
- **Động tác:** Đấm vai: nắm tay phải đặt lên vai trái ↔ nhấc lên. `GPT_B` (vai bị mất) bỏ, thay bằng `GPT_B2`.
- **Hậu kỳ:** alpha ≤25 → 0, ≥250 → 255; mọi khung cắt **chung một khung** (hợp bbox + 6 px). Game: `Frontend/WorldArt/Characters/NPC_MARKET_GRANDMA_Sit_*.png`, PPU 475 (theo cỡ đầu so với bảng thiết kế, cân với chiều cao ngồi), pivot (0.509, 0.0064) = giữa bàn chân / đế.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T1/MarketGrandma` (T1-07 `MarketGrandma` x 22.85); `NPC/SpriteFrameLoop` trên Body: Tap1 ↔ Tap2, giữ 0.18–0.35 s. Hành khách nền của ghế đó tắt renderer.
