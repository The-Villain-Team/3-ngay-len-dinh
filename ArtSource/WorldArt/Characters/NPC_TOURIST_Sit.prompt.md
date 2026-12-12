# NPC_TOURIST_Sit — T2-08 ông du khách dò bản đồ metro

- **Nguồn:** ChatGPT, từ bảng `NPC_TOURIST_Sheet.png` (user duyệt 2026-12-12). Prompt gốc + ảnh: `fe-experiment/work/char_tourist_sit/` (NOTES.md).
  Khung `Read` = GPT_02 (GPT_01 lộ mặt trong bản đồ ra phía người xem → vẽ lại: mặt ngoài trơn, bìa navy có biểu tượng đầu tàu trắng + logo 3 tuyến, không chữ).
  `Turn` = GPT_03 (bản đồ xoay ~25°, đầu nghiêng), `LookUp` = GPT_04 (ngẩng nhìn bảng ga, bản đồ hạ xuống ba lô), sửa từ GPT_02. User duyệt cả ba 2026-12-12.
- **Xử lý** (Pillow + numpy chạy tạm bằng `uv run --with`): Turn / LookUp khớp màu affine theo Read (đo trên phần dưới hàng 900), rồi lấy nguyên phần từ hàng 900 trở xuống
  (ba lô, quần, chân) của Read (hoà 10 px) → chân, ba lô không nhảy. Alpha ≤25 → 0, ≥250 → 255; khung cắt chung 628×1455 (đệm 6 px).
- **Đo:** vành mũ bảng 216 px, khung ngồi 417 px (×1.931); bảng cao 917 px = 3.30 u (cao hơn Tân 3.14 u) → **PPU 536**, cao ngồi 2.69 u.
  Pivot Custom (0.5064, 0.0048) = giữa hai chân, đế dép.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_TOURIST_Sit_{Read,Turn,LookUp}.png`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/Tourist` tại Seat_08 (bản sao cấu trúc `MusicGirl`): `DialogueProp` `D0_TOURIST`,
  `DayProp` ngày 1 (che `Seat_08/Passenger`); `SpriteFrameLoop` Read, Read, Turn, Read, LookUp; giữ 0.7–1.4 s (PROPOSED).
