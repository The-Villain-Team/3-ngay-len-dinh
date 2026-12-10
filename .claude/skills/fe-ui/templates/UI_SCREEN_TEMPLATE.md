# Template đầu vào: Màn hình / khối UI (mockup → bộ khung 9-slice, bố cục)

> **Dùng khi:** thiết kế giao diện cho một màn hình hoặc một khối UI: HUD, hộp hội thoại, khung suy nghĩ, thông báo (toast), hộp xác nhận,
> khung Focus View, khung chụp ảnh (PhotoMinigame), bong bóng chữ trên đầu (WorldText)…
> ChatGPT vẽ **mockup** (ảnh tham chiếu); Claude dựng bộ khung/nút chính xác và bố cục trong Unity theo mockup đã duyệt.
> **Cách điền:** tả bằng lời thường, theo cảm nhận. Kích thước, bo góc, độ dày viền, font: Claude lo. Ô trống → Claude theo phong cách chung (nền navy/indigo, chữ trắng ngà, bo góc) hoặc hỏi lại.
> Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Làm phần nào
- **(*) Màn hình / khối** (đánh dấu): [ ] HUD [ ] hội thoại [ ] suy nghĩ [ ] toast [ ] xác nhận [ ] Focus View (khung) [ ] chụp ảnh [ ] bong bóng chữ [ ] khác:
- Nó xuất hiện lúc nào, người chơi làm gì với nó? (đọc, bấm chọn, chờ…):

## B. Cảm giác
- UI nên tạo cảm giác gì (nhẹ nhàng, rõ ràng, ấm, như sổ tay, như điện thoại…)?
- **Nổi bật** hay **hòa vào cảnh**?
- Trang trí nhiều hay tối giản?
- Hình dáng khung (bo tròn mềm, vuông vức, như giấy, như bong bóng…):
- Màu (để trống = navy/indigo + chữ trắng ngà như art bible):

## C. Bên trong có gì
- Những thứ phải hiện (tên người nói, chữ, nút, biểu tượng, số Công đức, ga hiện tại…):
- Cái gì quan trọng nhất, mắt phải thấy trước:
- Nút / lựa chọn (bao nhiêu, kiểu gì):

## D. Vị trí theo cảm nhận
- Muốn nó nằm ở đâu (dưới màn hình, góc trên, giữa…)? Không được che gì?

## E. Chuyển động (nếu có ý)
- Hiện ra / biến mất kiểu gì (trượt lên, mờ dần, bật nảy…) — sẽ chuyển sang `fe-animation`:

## F. Không muốn
-

## G. Ảnh bạn có (tùy chọn)
- Ảnh UI game khác / app bạn thích + thích điểm gì:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** prompt mockup `PROMPT_GUIDE.md` §2.2-E (chưa thử): REF làm ảnh 1 (cảnh nền), A + C → nội dung màn hình (chỉ thứ game hiện có: click chuột, giờ theo ga, Công đức; chữ là khối giữ chỗ), B → tả hình khung/màu bằng lời, D → bố cục, F → dòng cấm. E → ghi lại cho `fe-animation`.
- **Sau duyệt:** Claude lấy màu, bo góc, độ dày viền, khoảng cách từ mockup → vẽ SVG 9-slice (GPT→C) → dựng prefab uGUI (giữ logic). Phần đang vẽ bằng code (HUD, PhotoMinigame, WorldText) → xin duyệt sửa code trước (`FRONTEND_GUIDE.md` §4.1).
- **Claude tự lo:** kích thước, 9-slice, font (TextMeshPro), độ tương phản, không che nhân vật.
