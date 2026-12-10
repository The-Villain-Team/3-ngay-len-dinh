# Template đầu vào: Ghế tàu (băng ghế, ghế trang trí, hành khách nền)

> **Dùng khi:** vẽ băng ghế trong toa (băng 2 chỗ, băng 4 chỗ) hoặc ghế trang trí / bóng hành khách nền.
> **Cách điền:** tả bằng lời thường, theo cảm nhận. Số chỗ, khoảng cách, độ cao: Claude đọc từ game. Ô trống → Claude bám ảnh REF hoặc hỏi lại.
> Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Làm phần nào
- **(*) Loại** (đánh dấu): [ ] băng ghế người chơi ngồi được [ ] ghế trang trí (chỉ để nhìn) [ ] hành khách nền [ ] khác:

## B. Cảm giác của ghế
- Ghế nhìn thế nào: êm/cứng, mới/cũ, mời ngồi hay chật chội?
- Màu đệm, màu lưng, màu khung (tả bằng lời; để trống = giống REF):
- Có gối tựa đầu, vách chắn ở đầu băng, tay vịn không?

## C. Ghế trống và ghế có người
- Ghế trống cần dễ nhận ra cỡ nào? (người chơi phải thấy ngay chỗ nào ngồi được):
- Ý tưởng cho ghế "đang giữ chỗ" (nếu có — ví dụ có túi đặt lên; *chỉ ý tưởng, Claude sẽ hỏi lại vì có thể cần quyết định*):

## D. Hành khách nền / ghế trang trí (nếu chọn ở A)
- Nên rõ hay mờ nhạt? Có dáng người hay chỉ bóng?
- Cảm giác đông hay vắng?

## E. Không muốn
-

## F. Ảnh bạn có (tùy chọn)
- Ảnh ghế tàu thật / tham khảo + điều bạn thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** kiểm kê `SEAT_STYLE.md` §2.2 bước 0; B → màu/hình tả bằng lời trong prompt (REF: đệm đỏ san hô, gối tựa be ấm); C, D → các câu hỏi mở Q3–Q9, Q12 (`SEAT_STYLE.md` Phần 3) — **ý của user ở đây là đầu vào để hỏi quyết định, không tự chốt**; E → dòng cấm.
- **Claude tự lo:** số chỗ và bước 1.0 từ prefab, hai băng trong cùng một ảnh, ghế trống không vẽ trạng thái, định dạng B, pivot, gắn `SeatBand_<nhóm>`.
