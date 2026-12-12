# NPC_MUSIC_GIRL_Sit — T2-03 nữ sinh viên nghe nhạc (DL-587)

- **Nguồn:** ChatGPT. Bảng 3 góc `NPC_MUSIC_GIRL_Sheet.png` (bản indie, user duyệt 2026-12-12; bản đầu quá đơn giản đã bỏ).
  Khung ngồi: `NPC_MUSIC_GIRL_Sit_Bob2.png` (thẳng, mắt "n" vui, túi tote trên đùi, điện thoại tay trái có dây tai nghe),
  `_BobL.png` / `_BobR.png` (đầu nghiêng trái / phải theo nhạc), sửa từ Bob2. Prompt gốc: `fe-experiment/work/char_music_girl_sit/`.
- **Xử lý:** khoá chân (hàng ≥ 1010) theo Bob2; alpha ≤25 → 0, ≥250 → 255; khung cắt chung.
  Màu: ánh xạ màu affine theo vùng thân (khớp Bob2, chênh trung vị 3 → 0.7), rồi chỉnh riêng tóc + tai nghe vùng đầu.
  Lượt 2 (user 2026-12-12, khung chưa đồng bộ): BobL / BobR lấy nguyên phần từ hàng 584 trở xuống (tay, điện thoại, túi, váy, chân) của Bob2 (hoà 10 px),
  áo thun làm phẳng theo từng hàng về màu Bob2 (BobL có vệt 2 tông), cúc áo BobL chỉnh về màu Bob2 → chỉ đầu, tóc, dây tai nghe phần trên thay đổi giữa các khung.
- **Đo:** chụp tai nghe bảng vs khung ngồi tỉ lệ ≈ 1.38; sau khi đặt vào ghế user chưa duyệt cỡ, chỉnh **PPU 460** (cao ngồi 2.63 u, ngang ông chú).
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_MUSIC_GIRL_Sit_*.png`, pivot Custom (0.5204, 0.0058) = giữa hai chân, đế giày.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/MusicGirl` tại Seat_03 (bản sao cấu trúc `MuBoy`): `DialogueProp` `D0_MUSIC_GIRL`, `DayProp` ngày 1 (che `Seat_03/Passenger`);
  `SpriteFrameLoop` BobL, Bob2, BobR, Bob2; giữ 0.3–0.5 s.
