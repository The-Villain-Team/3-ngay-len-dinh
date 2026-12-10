# Template đầu vào: Chi tiết điều tra (món đồ trên người NPC + ảnh cận cảnh khi soi)

> **Dùng khi:** vẽ các món người chơi soi kỹ trên một NPC — cả **trên người nhân vật** (tầng thế giới) lẫn **ảnh cận cảnh** hiện ra khi điều tra
> (Focus View; dùng chung cho `fe-ui` FocusView).
> **Cách điền:** tả bằng lời thường, theo cảm nhận. Không cần vị trí ô, kích thước. Ô trống → Claude lấy từ dữ liệu điều tra (JSON) / GDD hoặc hỏi lại.
> Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Của ai
- **(*) NPC:**
- Đã có bảng thiết kế nhân vật được duyệt chưa? (có / chưa):

## B. Từng món (chép khối này cho mỗi món)
### Món 1
- **(*) Món gì** (càng cụ thể càng tốt: "đồng hồ thể thao mặt tròn", không chỉ "đồng hồ"):
- Ở đâu trên người (cổ tay trái, túi áo, trên má…):
- Trông thế nào khi **nhìn thường** (màu, to/nhỏ, mới/cũ):
- Khi **soi kỹ** thì thấy thêm gì? (vết xước, vải sờn, hoạ tiết nhỏ, khoá dây… — chỉ điều bạn muốn/biết; Claude kiểm lại với câu thoại khi điều tra):
- Cảm giác muốn người chơi có khi soi (tò mò, "à ra thế", thương cảm…):
- Món này có xuất hiện ở người khác nữa không? (ví dụ cùng một kiểu kẹp tóc):

### Món 2
- …

## C. Cảm giác chung khi điều tra
- Ảnh cận cảnh nên "wow" theo kiểu nào (chi tiết vật liệu, dấu vết câu chuyện, màu đẹp…):
- Điều gì **không** được lộ ra quá rõ (để không đoán trước manh mối):

## D. Không muốn
-

## E. Ảnh bạn có (tùy chọn)
- Ảnh tham khảo món đồ + điều bạn thích ở ảnh:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** kiểm kê `INVESTIGATE_STYLE.md` §2.2 (đối chiếu `Data/Investigate/<NPC>.json`: `info`/`thought` là nguồn chính; template là cảm nhận bổ sung; **mâu thuẫn với JSON → báo user**, không sửa JSON).
  Tầng thế giới: B → dòng chi tiết điều tra trong thẻ nhân vật (`CHARACTER_TEMPLATE.md`, M1) + câu cùng độ nổi. Tầng cận cảnh: B "soi kỹ" + C → 2–3 chi tiết được phép thêm trong prompt M2 (§1.13).
  Món dùng chung → làm `INV_<Món>` trước (§1.4).
- **Claude tự lo:** bên TRÁI/PHẢI theo hướng mặt, độ nổi đồng đều, bố cục vuông 1:1, nền, kích thước, đối chiếu `region`.
- Không nói với ChatGPT món nào là manh mối (`INVESTIGATE_STYLE.md` §1.3).
