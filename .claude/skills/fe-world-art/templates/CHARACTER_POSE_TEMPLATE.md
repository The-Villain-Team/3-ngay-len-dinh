# Template đầu vào: Dáng nhân vật trong game (Stand / Sit / dáng khác)

> **Dùng khi:** nhân vật **đã có bảng thiết kế được duyệt**, cần ảnh dáng để đưa vào game. Chưa có thiết kế → `CHARACTER_TEMPLATE.md` trước.
> Hoạt ảnh nhiều khung (đi bộ, cử chỉ) → `fe-animation/templates/ANIMATION_TEMPLATE.md`.
> **Cách điền:** tả bằng lời thường. Ô trống → Claude dùng mặc định hoặc hỏi lại. Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Ai, dáng gì
- **(*) Nhân vật:** (tên)
- **(*) Dáng:** đứng / ngồi / khác (tả):
- Dùng lúc nào trong game (đứng chờ, ngồi ghế tàu, khi nói chuyện…):

## B. Cảm giác của dáng
- Thoải mái hay căng thẳng? Mệt, vui, buồn, đang bận việc gì?
- Tay làm gì (buông, khoanh tay, cầm điện thoại, ôm túi…):
- Đầu / mắt nhìn đâu (thẳng, cúi, nhìn ra cửa sổ…):
- (Ngồi) ngồi kiểu gì (thẳng lưng, ngả, bắt chéo chân, ôm balo trên đùi…):

## C. Khác với bảng thiết kế (nếu có)
- Món nào bỏ ra / thêm vào ở dáng này (ví dụ: cởi mũ khi ngồi):
- Chi tiết điều tra nào **vẫn phải thấy** ở dáng này:

## D. Không muốn
-

## E. Ảnh bạn có (tùy chọn)
- Ảnh dáng tham khảo + điều bạn thích ở ảnh:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** `PROMPT_GUIDE.md` §2.2-A2 (chưa thử), đính REF + bảng thiết kế đã duyệt (+ cậu trai ngồi trong `Character_REF.png` cho Sit); B → câu tả dáng; C → "same design except…"; D → dòng cấm.
- **Claude tự lo:** góc 3/4 (PROVISIONAL, DL-541), khung dọc, nền xám, "no bench", chiều cao/pivot/hậu kỳ (`SKILL.md` §2.3–§2.4).
- Ô B trống → dáng thả lỏng mặc định, ghi rõ trong gói prompt để user xem.
