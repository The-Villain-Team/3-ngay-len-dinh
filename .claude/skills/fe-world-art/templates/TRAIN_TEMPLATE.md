# Template đầu vào: Toa tàu (tường, cửa sổ, cửa, khớp nối, sàn, trần)

> **Dùng khi:** vẽ một hoặc vài mô-đun của toa tàu. Ghế → `SEAT_TEMPLATE.md`; cột vịn phía trước → `FOREGROUND_TEMPLATE.md`; cảnh ngoài cửa sổ → `BACKGROUND_TEMPLATE.md`.
> **Cách điền:** tả bằng lời thường, theo cảm nhận. Kích thước, số lượng, cách ghép: Claude đọc từ game. Ô trống → Claude bám ảnh REF hoặc hỏi lại.
> Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Làm phần nào
- **(*) Phần cần vẽ** (đánh dấu): [ ] tường [ ] cửa sổ [ ] cửa ra vào [ ] khớp nối giữa toa / đầu toa [ ] sàn [ ] trần [ ] khác:
- Làm cho toa nào / mọi toa giống nhau?

## B. Cảm giác của toa
- Toa này tạo cảm giác gì? (ấm cúng, sạch sẽ hiện đại, hơi cũ, đông đúc, yên tĩnh…):
- Giống tàu kiểu gì ngoài đời (tàu điện đô thị, tàu hỏa cũ…), nếu bạn hình dung được:
- So với ảnh REF: giữ nguyên / khác ở đâu?

## C. Từng phần (chỉ điền phần đã chọn ở A)
- Tường (màu, trơn hay có tấm ốp, có áp phích/bản đồ không):
- Cửa sổ (to/nhỏ, bo tròn hay vuông, khung màu gì):
- Cửa (kiểu cửa, có ô kính không; cần cả lúc đóng và lúc mở?):
- Sàn (màu, cảm giác vật liệu: nhựa, gỗ, kim loại…):
- Trần (đèn, tay nắm treo, quạt…):
- Khớp nối / đầu toa (nếu có ý tưởng):

## D. Toa khác nhau thế nào (nếu có nhiều toa)
- Các toa giống hệt nhau, hay mỗi toa có điểm riêng (màu ghế, áp phích…)?

## E. Không muốn
- (ví dụ: không quá bóng loáng, không chữ quảng cáo…):

## F. Ảnh bạn có (tùy chọn)
- Ảnh toa tàu thật / tham khảo + điều bạn thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** kiểm kê `TRAIN_STYLE.md` §2.2 bước 0 (hồ sơ mô-đun + danh mục vật thể); B, C → câu màu/vật liệu tả bằng lời trong khối "Môi trường trong toa" (`PROMPT_GUIDE.md` §2.1); E → dòng cấm; F → ảnh đính thêm.
  Phần không có trong REF (đầu toa, khớp nối, cửa mở…): template là nguồn mô tả của user (`TRAIN_STYLE.md` §2.5); vẫn mơ hồ → đề xuất xin 2–3 hướng.
- **Claude tự lo:** kích thước và số lượng từ `Carriage.prefab`, định dạng B, mép ghép liền, lỗ cửa sổ, ánh sáng, hậu kỳ, gắn prefab.
