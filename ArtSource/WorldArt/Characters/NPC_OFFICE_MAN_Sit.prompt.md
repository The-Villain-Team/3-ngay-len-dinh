# NPC_OFFICE_MAN_Sit — T2-06 chú văn phòng khó chịu vì Tân (DL-587)

- **Nguồn:** ChatGPT. Bảng 3 góc `NPC_OFFICE_MAN_Sheet.png` (user duyệt). Khung ngồi: `NPC_OFFICE_MAN_Sit_Rest.png` (khoanh tay, nhắm mắt nghỉ),
  `_Glare.png` (đầu quay về phía Tân, mắt liếc "\ /", vai rút, hai tay vẫn khoanh). Glare vẽ lần 3: v1 chưa đủ khó chịu, v2 có tay bịt tai (user bỏ tay, giữ mắt liếc).
  Prompt gốc: `fe-experiment/work/char_office_man_sit/`.
- **Xử lý:** Glare dời (+3, +30 px) cho thắt lưng trùng Rest, lấy nửa trên Glare (trên hàng 1008) ghép chân Rest → chân, thắt lưng không nhảy.
  Alpha ≤25 → 0, ≥250 → 255; khung cắt chung. Màu chỉnh riêng áo, da, tóc, tóc bạc theo Rest (lệch ≤ 6).
- **Đo:** đầu rộng 297 px (bảng 210, thang 286.6 px/u) → **PPU 405**, cao ngồi 2.61 u. Pivot Custom (0.4636, 0.0057).
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_OFFICE_MAN_Sit_*.png`.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T2/OfficeMan` tại Seat_06 (cạnh Tân ở T2-05): `DialogueProp` `D0_OFFICE_MAN`, `DayProp` ngày 1 (che `Seat_06/Passenger`);
  `SpriteFrameLoop` Rest, Rest, Rest, Glare; giữ 0.8–1.6 s.
