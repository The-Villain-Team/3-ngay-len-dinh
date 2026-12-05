# Template đầu vào: Kiểu chữ (font)

> **Dùng khi:** chọn hoặc đổi font cho chữ trong game (hội thoại, tên, HUD, tiêu đề…). Claude làm hết (ChatGPT không tạo được font): đề xuất vài font
> miễn phí đủ dấu tiếng Việt để bạn chọn, rồi đưa vào Unity.
> **Cách điền:** tả cảm giác chữ. Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Chữ ở đâu
- **(*) Dùng cho** (đánh dấu): [ ] hội thoại [ ] tên người nói [ ] suy nghĩ [ ] HUD / số [ ] nút [ ] tiêu đề / menu [ ] bong bóng trên đầu [ ] khác:
- Một font cho tất cả, hay mỗi chỗ một kiểu?

## B. Cảm giác
- **(*) Chữ nên trông thế nào** (tròn mềm, viết tay, gọn hiện đại, cổ điển, dễ thương…):
- Đậm hay mảnh? To hay vừa?
- Ưu tiên **dễ đọc** hay **có cá tính**?
- Suy nghĩ của nhân vật có cần khác lời nói không (nghiêng, nhạt hơn…)?

## C. Không muốn
-

## D. Ví dụ bạn thích (tùy chọn)
- Tên font / game / ảnh chụp chữ bạn thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** skill `fe-typography` (KHUNG): B, C → lọc 2–4 font giấy phép mở đủ dấu tiếng Việt, đưa ảnh so sánh (câu tiếng Việt có dấu thật) để user chọn; đổi font là quyết định của user (DL-454). Tạo TMP Font Asset trong Editor.
- **Claude tự lo:** giấy phép, bộ ký tự, Font Asset, cỡ chữ cụ thể, độ tương phản trên nền UI.
