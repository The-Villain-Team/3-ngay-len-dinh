# Template đầu vào: Tiền cảnh (vật ở sát camera: cột vịn, tay nắm treo, tay vịn, bóng lá…)

> **Dùng khi:** vẽ vật nằm **trước** nhân vật, gần người xem, để tạo chiều sâu.
> **Cách điền:** tả bằng lời thường, theo cảm nhận. Vị trí chính xác, độ dày, độ cao: Claude tính. Ô trống → Claude bám ảnh REF hoặc hỏi lại.
> Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Làm vật gì
- **(*) Vật** (đánh dấu): [ ] cột vịn đứng [ ] tay nắm treo [ ] tay vịn ngang [ ] bóng lá / vật khung mép màn hình [ ] khác:

## B. Cảm giác
- Tiền cảnh nên **nổi bật** hay **chìm, kín đáo**?
- Nhiều hay ít (thỉnh thoảng một cột, hay dày đặc)?
- Nó giúp cảm giác gì (đang ở trong tàu thật, chật chội, có chiều sâu…)?
- Màu / vật liệu (để trống = giống cột trong toa):

## C. Vị trí theo cảm nhận
- Muốn thấy nó ở đâu trên màn hình (gần cửa, giữa toa, rải đều…)?
- Có chỗ nào **tuyệt đối không được che** không (ngoài nhân vật và chỗ bấm — Claude đã tự giữ)?

## D. Không muốn
-

## E. Ảnh bạn có (tùy chọn)
-

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** kiểm kê `FOREGROUND_STYLE.md` §2.2 bước 0; B, C → ý của user cho các đề xuất Q1–Q10 (Phần 3: đường chân tiền cảnh, số cột, vị trí…) — **vẫn phải hỏi chốt Q1 trước khi soạn prompt**; B màu → câu màu trong prompt; D → dòng cấm.
- **Claude tự lo:** độ dày so với cột sau, chiều cao, đường chân `y = −d`, vùng an toàn không che gameplay, định dạng B, không collider.
