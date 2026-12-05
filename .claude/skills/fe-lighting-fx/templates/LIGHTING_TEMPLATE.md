# Template đầu vào: Ánh sáng, không khí và hiệu ứng

> **Dùng khi:** muốn chỉnh ánh sáng / không khí của cảnh (nắng qua cửa sổ, giờ trong ngày, màu tổng thể) hoặc hiệu ứng (viền sáng khi rê chuột, vệt nắng, quầng sáng…).
> ChatGPT có thể vẽ một **ảnh concept ánh sáng** làm đích; Claude dựng ánh sáng/hiệu ứng thật trong Unity.
> **Cách điền:** tả cảm giác, như bạn đang ngồi trong toa. Loại đèn, thông số: Claude lo. Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Làm gì
- **(*) Loại** (đánh dấu): [ ] ánh sáng / không khí của cảnh [ ] giờ trong ngày [ ] hiệu ứng khi rê chuột / tương tác [ ] hiệu ứng khác:
- Áp dụng ở đâu (cả toa, một khoảnh khắc, một vật…):

## B. Cảm giác (ánh sáng, không khí)
- **(*) Không khí muốn có** (ấm áp, uể oải buổi trưa, man mác chiều tà, lạnh đêm, căng thẳng…):
- Ánh sáng từ đâu, mạnh hay dịu (nắng qua cửa sổ, đèn trần…):
- Bóng tối nhiều hay ít? Tông bóng (xanh tím như art bible, hay khác)?
- Có thay đổi theo thời gian/ga không?

## C. Hiệu ứng tương tác (nếu chọn)
- Khi rê chuột lên người/vật, bạn muốn thấy gì (viền sáng, sáng lên, nảy nhẹ…)?
- Rõ cỡ nào (rất rõ hay tinh tế)?

## D. Không muốn
- (ví dụ: không chói, không làm mờ nhân vật):

## E. Ảnh bạn có (tùy chọn)
- Ảnh / cảnh phim có ánh sáng bạn thích + điểm thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** skill `fe-lighting-fx` (KHUNG). Concept ánh sáng: `PROMPT_GUIDE.md` §2.2-E, đính cảnh đã duyệt ("same scene, at <giờ/không khí>"), ảnh được có ánh sáng đầy đủ; B → mô tả ánh sáng trong prompt và đích chỉnh đèn. C → hover outline (đang là khung chữ nhật vàng).
- **Claude tự lo:** 2D Light, Volume, hiệu năng, giữ nhân vật và vật tương tác rõ; cách làm ánh sáng chưa chốt (`FRONTEND_GUIDE.md` §7) → hỏi trước khi đổi Renderer/Project Settings.
