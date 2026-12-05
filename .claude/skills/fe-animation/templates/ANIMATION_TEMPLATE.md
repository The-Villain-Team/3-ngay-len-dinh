# Template đầu vào: Chuyển động (nhân vật, vật, UI, cảnh nền)

> **Dùng khi:** muốn một thứ trong game chuyển động: nhân vật đi/ngồi xuống/cử chỉ, tàu rung, UI trượt/mờ, cảnh ngoài cuộn…
> **Cách điền:** tả như bạn đang xem nó chuyển động. Số khung, tốc độ, cách làm trong Unity: Claude lo. Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.
> Cách làm hoạt ảnh nhiều khung (ChatGPT vẽ từng khung?) **chưa chốt** — Claude sẽ hỏi khi làm.

## A. Cái gì chuyển động
- **(*) Đối tượng** (nhân vật nào / tàu / khối UI nào / cảnh ngoài):
- **(*) Chuyển động gì** (đi bộ, ngồi xuống, đứng dậy, vẫy tay, rung nhẹ, trượt vào, mờ dần, cuộn…):
- Xảy ra lúc nào (liên tục, khi bấm, khi tàu chạy/dừng…):

## B. Cảm giác
- Nhanh hay chậm? Mượt hay giật nhẹ kiểu vẽ tay?
- Tính cách trong chuyển động (uể oải, hăng hái, rụt rè, nảy, nhẹ nhàng…):
- Mạnh hay rất tinh tế (người chơi gần như không để ý)?

## C. Bắt đầu và kết thúc
- Bắt đầu từ dáng/vị trí nào, kết thúc ở đâu? Có lặp lại không?

## D. Không muốn
- (ví dụ: không lắc mạnh gây chóng mặt):

## E. Ví dụ bạn thích (tùy chọn)
- Game / phim / video có chuyển động giống ý bạn + điểm thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** skill `fe-animation` (KHUNG). Chuyển động Claude làm (đổi tư thế, nhún, rung, UI, parallax): B, C → thời lượng, easing, biên độ (ghi đề xuất cụ thể cho user duyệt). Hoạt ảnh nhiều khung: hướng PROPOSED — mọi khung trong **một ảnh**, đính `Stand` đã duyệt; B → số khung/nhịp đề xuất (8 hoặc 12 khung/giây); hỏi user trước vì cách làm chưa chốt.
- **Claude tự lo:** Animator/tween, căn chân giữa các khung, tốc độ khung; cần code → hỏi user.
