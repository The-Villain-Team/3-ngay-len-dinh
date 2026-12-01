---
name: fe-common
description: Shared rules for all Frontend work (Art, UI, typography, animation, lighting/FX) in "3 Ngày lên đỉnh". Read before any fe-* skill and before creating, exporting, naming, importing or swapping any visual asset, sprite, UI skin, font, animation or light. Use when the user asks to add/replace art, skin the UI, or set up visual assets.
---

# Frontend: quy tắc chung

> Trạng thái: **khung + quy tắc chung**. Các skill riêng (`fe-world-art`, `fe-ui`, `fe-typography`, `fe-animation`,
> `fe-lighting-fx`) đọc file này trước, rồi bổ sung phần đặc thù của loại mình.

## Nguồn sự thật
- `Documentation/Design/FRONTEND_GUIDE.md` — cấu trúc thư mục, quy ước tên, quy trình, quy định. **Đọc mục liên quan trước khi làm.**
- `Documentation/Design/DECISION_LOG.md` § 24 (DL-514 – DL-517) và các DL về UI/art (DL-104, DL-218, DL-411, DL-454, DL-504, DL-505).
- **Phong cách:** `Documentation/Design/ARTGUIDE.md` + ảnh tham chiếu `REF1.png` (cảnh Ánh Dương đã duyệt) (DL-517).
  Không theo style phẳng của ART_PLAN §2. Tóm tắt ở mục "Phong cách" bên dưới.
- Frontend làm song song với Backend; DL-104/DL-218 không chặn việc làm art/UI thật (DL-517).
- Mâu thuẫn giữa skill này và FRONTEND_GUIDE → FRONTEND_GUIDE thắng; báo user để sửa skill.

## Quy tắc bắt buộc
1. **5 nhóm, 2 cây thư mục giống nhau:** file gốc ở `ArtSource/<Nhóm>/<Loại>/`, file game ở
   `Game/Assets/_Project/Frontend/<Nhóm>/<Loại>/`. Không đặt asset Frontend ở chỗ khác; không đặt `.cs` trong `Frontend/`.
2. **Định dạng:** vẽ gốc SVG → xuất PNG @2x nền trong suốt → import Unity (DL-514). Không dùng package Vector Graphics.
3. **Tên file** theo FRONTEND_GUIDE §3: ASCII, `PascalCase`, tiền tố theo loại; file gốc và PNG cùng tên; nhân vật dùng ID trong `NpcIds.cs`.
4. **Thay áo, giữ xương:** chỉ đổi sprite/màu/font; không sửa collider, ID, marker, logic. Cần code → hỏi user trước.
5. **Unity:** scene/prefab/asset sửa trong Editor (user hoặc Unity MCP); Unity phải đóng nếu sửa file `.unity/.prefab/.asset` từ ngoài.
   Luôn giữ `.meta` đi kèm. Đọc lại giá trị và xem Git diff sau khi sửa.
6. **Không thêm package, không sửa Project Settings, không đổi quyết định đã chốt** khi chưa hỏi user (Art Lead).
7. **Không bịa** chi tiết nhân vật/đồ vật/cốt truyện; lấy từ GDD và dữ liệu có sẵn.
8. **Kiểm tra:** sau khi gắn asset, chạy EditMode + PlayMode liên quan, chơi thử `Scenes/Test/BaoEvent_Test`, chụp Game view.
   Không khẳng định đã kiểm tra nếu chưa chạy.
9. **Git:** không stage/commit/push; user commit bằng GitHub Desktop. Nhắc commit cả `.png + .meta + .svg`.
10. **Làm song song:** chỉ sửa thư mục được giao; một prefab/scene chỉ một người sửa tại một thời điểm.

## Phong cách (tóm tắt ARTGUIDE — chi tiết và nguyên văn: `ARTGUIDE.md`)

**Hướng:** Soft Cel-Shaded 2D, side-view, stylized realistic. Đời thường, ấm áp, nhẹ nhàng; dễ thương nhưng không trẻ con.
**Nguyên tắc:** *"Simple shapes, warm atmosphere, natural colors, and expressive characters."*

**Bảng màu gốc** (định hướng, không phải giới hạn tuyệt đối — ARTGUIDE §2.1):

| Màu | HEX | Dùng cho |
|---|---|---|
| Deep Indigo | `#2D346C` | Vùng tối, bóng đổ |
| Night Blue | `#343C74` | Khung cửa, chi tiết tối, **nền UI** |
| Soft Purple | `#6C5C94` | Bóng trung gian |
| Sky Blue | `#548CDC` | Bầu trời, cảnh ngoài |
| Soft Blue | `#A9C3E8` | Áo, vật liệu sáng |
| Burgundy Red | `#9C3C5C` | Ghế tàu, điểm nhấn môi trường |
| Warm Cream | `#F8E2D2` | Trang phục, vật liệu sáng |
| Peach Skin | `#F5C0B1` | Da, ánh sáng ấm |
| Soft Rose | `#D77A91` | Điểm nhấn phụ |
| Warm Amber | `#F4BE8A` | Ánh nắng |
| Off-white | `#FFF1E6` | Highlight, **chữ UI** |

**Màu sắc:**
- Ấm (kem, đào, hồng) cho ánh sáng, da, trang phục; lạnh (xanh lam, tím, indigo) cho bóng, môi trường, vùng tối.
- **Không dùng đen tuyệt đối làm bóng** → dùng xanh đậm / tím đậm. Không neon. Nền bão hòa vừa; nhân vật đủ nổi; màu nhấn có kiểm soát.
- Mỗi vật thể: **Base + Shadow (ngả xanh/tím) + Highlight (ngả vàng/cam)**. Vật đơn giản không cần nhiều cấp màu.

**Nhân vật:** người thật đơn giản hóa; đầu không quá lớn (không chibi); tóc vẽ mảng lớn; nếp áo đơn giản.
Mỗi NPC có **silhouette riêng** (tóc, màu áo, phụ kiện, dáng), không dựa vào khuôn mặt. Bóng mềm, mảng sáng tối rõ.
**Không viền đen dày**; viền tối cùng tông khi cần. Mọi NPC **cùng tỷ lệ, độ dày viền, mức chi tiết, cách vẽ tóc và bóng**.

**Môi trường:** khối rõ, hơi bo tròn, ít chi tiết thừa. Ghế form rõ, màu nổi; cửa sổ lớn; khung cửa và thanh vịn xanh tím đậm.
Chia lớp Background / Midground / Foreground, không che mất gameplay. Thiết kế **modular** (cửa sổ, cửa, ghế, sàn, tường, tay nắm treo).

**Ánh sáng:** nắng ấm từ cửa sổ, bóng mềm có hướng, bóng tông lạnh, ánh sáng giảm dần nhẹ. Bloom, glow, blur nền, color grading
dùng **nhẹ**; nhân vật và vật tương tác phải luôn rõ nét.

**Đồ vật:** cùng ngôn ngữ với môi trường; nhận ra được ở kích thước nhỏ; có base + shadow; **không texture ảnh chụp**.

**UI:** hòa với thế giới game; panel **bo góc**; nền **navy/indigo** (có thể bán trong suốt); **chữ trắng ngà**; icon đơn giản;
highlight vừa phải; không quá rực hay nhiều trang trí. Prompt tương tác ("Nói chuyện", "Ngồi xuống", "Điều tra"): dễ nhìn,
không che nhân vật, cùng kiểu chữ và bo góc.

**Không:** neon toàn cảnh · chibi/cartoon quá mức · viền đen dày mọi vật · gradient trên từng chi tiết · texture photorealistic ·
quá nhiều chi tiết nhỏ · mỗi NPC một kiểu vẽ · hy sinh khả năng đọc gameplay để đẹp hơn.

**Asset đạt khi:** đúng phong cách · hiển thị tốt ở kích thước thật trong game · không làm khó đọc gameplay ·
gắn vào được mà không phá cấu trúc gameplay. Luôn kiểm tra ở đúng kích thước hiển thị.

**Thứ tự ARTGUIDE gợi ý** (§9, tham khảo; user chưa chốt thứ tự chung): nhân vật mẫu → cụm ghế + cửa sổ mẫu → thử trong Unity →
chỉnh palette/tỷ lệ/shading → chốt Visual Standard → nhân rộng → animation và polish.

## Báo cáo
Ngắn gọn, tiếng Việt dễ hiểu (user mới học Unity/Git): Đã làm · Kiểm tra · Cần user · Git · Tiếp theo.
