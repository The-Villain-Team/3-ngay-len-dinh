# NPC_LIPSTICK_LADY_Sit — T2-07 chị văn phòng dặm son (DL-588)

- **Nguồn:** ChatGPT, từ bảng `NPC_LIPSTICK_LADY_Sheet.png` (user duyệt 2026-12-12). Prompt gốc + ảnh: `fe-experiment/work/char_lipstick_lady_sit/` (NOTES.md).
  `Look` = GPT_01 (tay TRÁI cầm hộp phấn mở cạnh mặt, tay PHẢI cầm son ngang ngực), `Apply` = GPT_02 (đầu son chạm vùng dưới mặt, không vẽ môi),
  `Check` = GPT_03 (nghiêng đầu ngắm gương, son hạ xuống túi), sửa từ GPT_01. User duyệt cả ba 2026-12-12.
- **Xử lý** (Pillow + numpy qua `uv run --with`): Apply co ×0.99 (dịch lên 4 px), Check co ×0.962 (dịch lên 10 px) quanh đế giày cho váy/chân trùng Look;
  khớp màu affine trên các điểm tương ứng toàn hình (chỉ đo vùng tối dưới túi thì hệ số lệch 0.4–0.7: đã bỏ cách đó); lấy nguyên phần từ hàng 980
  trở xuống (váy, chân, giày) của Look (hoà 10 px). Alpha ≤25 → 0, ≥250 → 255; khung cắt chung 476×1238 (đệm 6 px).
- **Đo:** bề ngang kính bảng 153 px, khung ngồi 209 px (×1.366); bảng cao 895 px = 2.90 u → **PPU 422**, cao ngồi 2.93 u (ChatGPT vẽ cẳng chân dài,
  nên ngồi gần bằng đứng; đặt vào Seat_07 đầu vẫn cùng cỡ hàng ghế, Claude giữ). Pivot Custom (0.4863, 0.0057) = giữa hai mũi giày, đế.
- **Sửa ống chân (user 2026-12-12, "ngồi lơ lửng"):** cả ba khung co đoạn ống chân hàng 870–1100 (230 px) còn 145 px (Lanczos), phần trên và giày giữ nguyên; ảnh 476×1153, cao ngồi **2.73 u**, hông hạ 0.2 u xuống mặt đệm. Pivot (0.4863, 0.0061). Bản trước khi sửa: `fe-experiment/work/char_lipstick_lady_sit/backup_before_shin_fix/`.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_LIPSTICK_LADY_Sit_{Look,Apply,Check}.png`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T4/LipstickLady` tại Seat_04 (user 2026-12-12 đổi chỗ T2-07 ↔ T4-04; bản sao cấu trúc `MusicGirl`): `DialogueProp` `D0_LIPSTICK_LADY`, `DayProp` ngày 1
  (che `Carriage_T4/Seats/Seat_04/Passenger`); `SpriteFrameLoop` Look, Apply, Apply, Check, Look; giữ 0.5–1.0 s (PROPOSED).
