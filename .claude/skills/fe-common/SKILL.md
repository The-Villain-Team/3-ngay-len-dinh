---
name: fe-common
description: Shared rules for all Frontend work (Art, UI, typography, animation, lighting/FX) in "3 Ngày lên đỉnh". ChatGPT draws most art from prompts Claude writes; Claude evaluates, requests fixes, post-processes and implements in Unity. Read before any fe-* skill and before writing an image prompt, evaluating a ChatGPT image, or creating, naming, importing or swapping any visual asset, sprite, UI skin, font, animation or light.
---

# Frontend: quy tắc chung

> Trạng thái: **workflow ChatGPT (DL-539, 2026-12-03).** Các skill riêng (`fe-world-art`, `fe-ui`, `fe-typography`, `fe-animation`,
> `fe-lighting-fx`) đọc file này trước, rồi bổ sung phần đặc thù của loại mình.

## Vai trò của Claude trong Frontend

**ChatGPT vẽ, Claude đưa vào game.** Claude Code không gọi ChatGPT trực tiếp; user chuyển prompt và ảnh giữa hai bên.
Với mỗi asset, tra `FRONTEND_GUIDE.md` §1.1 xem ai làm:
- **GPT:** **hỏi user template đầu vào** (mục dưới) → Claude soạn gói prompt → đánh giá ảnh → prompt sửa (nếu cần) → hậu kỳ → gắn vào Unity → kiểm tra.
- **GPT→C:** ChatGPT vẽ mẫu/thiết kế (theo gói prompt), Claude dựng bản dùng trong game (SVG → PNG hoặc trong Unity) cho khớp mẫu.
- **C:** Claude tự làm (SVG → PNG, prefab, cấu hình, code đã được duyệt).
- **TBD:** hỏi user trước khi làm.

Cách làm từng bước (công thức prompt, gói prompt, khối dùng lại, đánh giá KT1–KT8 và PC1–PC6, prompt sửa, hậu kỳ, lưu file, Sổ bẫy ChatGPT):
**`PROMPT_GUIDE.md` (cùng thư mục)**. Ba prompt đã cho kết quả đúng vibe REF (chuẩn so sánh): **`PROMPT_EXAMPLES.md`**. Đọc cả hai trước khi soạn prompt hay đánh giá ảnh.

## Đầu vào từ user: template (DL-542, user 2026-12-03)

Workflow: **user điền template → Claude soạn prompt → ChatGPT vẽ → user + Claude đánh giá/phản hồi → chốt hoặc sửa.**
Template là phiếu mô tả **bằng cảm nhận** (không số đo, không kỹ thuật); phần kỹ thuật, thông số, tiếng Anh do Claude (và ChatGPT) chịu trách nhiệm.

**Quy tắc:**
1. **Mỗi lần user nói làm một thứ FE nào, Claude hỏi user template của thứ đó trước** (nêu tên + đường dẫn template; đề nghị chép bản trống ra
   `fe-experiment\work\<asset>\INPUT.md` để user điền, hoặc user trả lời ngay trong chat). Chưa có template đã điền → chưa soạn prompt.
   Loại Claude tự làm (**C**) cũng hỏi template nếu có (để biết cảm giác user muốn).
2. Ô trống / `?` → Claude lấy từ dữ liệu game (GDD, JSON, prefab) hoặc REF; ô **(*)** trống mà dữ liệu cũng không có → hỏi lại, **không bịa**.
   Template mâu thuẫn dữ liệu game (JSON điều tra, GDD) → báo user, không tự chọn.
3. Claude "dịch" cảm nhận → prompt: màu lời → tên + HEX gần nhất, cảm giác → thuộc tính nhìn thấy được. Gói prompt có mục **"Từ template → prompt"**
   (`PROMPT_GUIDE.md` §1) để user thấy Claude hiểu thế nào. Ý trong template chạm tới **quyết định còn mở** (Phần 3 của file phụ) → vẫn hỏi chốt.
4. Template đã điền lưu ở `fe-experiment\work\<asset>\INPUT.md`; khi asset đạt, chép vào `<Tên>.prompt.md` ở `ArtSource/` (mục "Đầu vào user").
5. Template là bản sống: làm thật thấy thiếu/thừa ô → sửa template (ghi ngày ở dòng "Bản đầu…") và báo user; đổi lớn → hỏi trước.
6. Phần cuối mỗi template ("Dành cho Claude") ghi ô nào đi vào đâu trong prompt — cập nhật khi đổi ô.
7. **Ngoại lệ Characters (user 2026-12-03):** làm theo thứ tự `CHARACTERDOCS.docx`; thay vì chờ user điền template, Claude **đề xuất bản đã điền** (đọc tài liệu + JSON + thoại, vibe riêng cho từng nhân vật), user góp ý/duyệt rồi mới soạn prompt (`fe-world-art/CHARACTER_STYLE.md` §2A.1).
8. **Prompt chặt, không để ChatGPT đoán (user 2026-12-03):** mô tả hình/vị trí/hướng/bên/cỡ cụ thể, có khối `MANDATORY RULES` và câu tự kiểm tra, mỗi lỗi từng gặp thành một câu cấm; vòng sau kế thừa nguyên prompt và chỉ thêm. Chi tiết: `PROMPT_GUIDE.md` §0, §2.5; mẫu M4.

9. **Dán nguyên prompt vào câu trả lời (user 2026-12-10):** mỗi lần đưa prompt, dán toàn bộ prompt trong khối code ngay trong câu trả lời,
   kèm ảnh cần đính (theo thứ tự) và chỗ lưu ảnh tải về; vẫn lưu một bản ở `PROMPT_<nn>.md`. Không chỉ đưa đường dẫn file.
10. **Tay và phụ kiện cổ tay (user 2026-12-10):** luôn ghi rõ trong prompt: bàn tay kiểu "găng" bo tròn đơn giản, không tách ngón; lằn tay = MỘT nét
    cong ngắn rất mờ, màu da đậm hơn một chút (không bao giờ màu viền tối), hở hai đầu, nằm trong nắm tay chỗ ngón cái gặp các ngón; tư thế che
    thì bỏ. Không viết "outline colour" cho lằn tay (ChatGPT sẽ vẽ đường ngón). Đồng hồ / vòng đeo **sát cổ tay cạnh bàn tay**, không giữa cẳng tay.
    Coi chừng ảnh tham chiếu là ảnh chụp: hướng / chữ trong ảnh hay lọt vào kết quả.
11. **Một phong cách cho cả khung hình (user 2026-12-10):** người phụ (crowd) VÀ nền toa tàu vẽ cùng nét mực, cùng độ dày viền, cùng mật độ nét,
    cùng mức chi tiết với NPC chính. NPC nổi bật chỉ nhờ vị trí, cỡ, ánh sáng, độ bão hoà màu. **Không bao giờ** viết "fewer lines", "softer",
    "less detail", "toned down" cho nền hay người phụ.
12. **Mỗi nhân vật phải khác nhau (user 2026-12-03):** vóc dáng, chiều cao, vibe, tóc riêng; Báo (hay bất kỳ bảng đã duyệt nào) **không** phải khuôn
    mặc định. Điền BUILD + VIBE (kèm danh sách "không được") + tóc cho từng người (`fe-world-art/CHARACTER_STYLE.md` §2A.6b); so bảng mới cạnh bảng
    đã duyệt (che màu đi để so dáng).
13. **User duyệt bằng mắt là chốt (user 2026-12-10):** khi user đã nói ảnh "ổn / đã duyệt", không đòi vẽ lại vì số đo. Nêu rủi ro đo được trong
    MỘT dòng rồi làm tiếp; chỉ sửa sau nếu trong game thấy lỗi. User đang gấp → chọn đường ngắn nhất, ít lượt ChatGPT nhất.
14. **Quy tắc là điểm xuất phát (user 2026-12-03):** mỗi loại asset khi làm thật sẽ cần chỉnh; ảnh thử là thử nghiệm. Thấy cần đổi → chỉnh, ghi lại
    vào skill / file phụ của loại đó; quyết định lớn → hỏi user.

**Thư mục làm việc ngoài repo (cả team dùng chung một cấu trúc):** `fe-experiment\` đặt **cùng cấp với thư mục repo**
(vd. `D:\Project\3ngaylendinh\fe-experiment\` cạnh `D:\Project\3ngaylendinh\3-ngay-len-dinh\`).
`work\<asset>\` = nháp, `INPUT.md`, `PROMPT_<nn>.md`, `GPT_<nn>.png`, `EVAL_<nn>.md`; `result\<asset>\` = bản cuối;
`tools\` = script Python hậu kỳ (cần Python + Pillow + numpy; chạy bằng `py`). Bản duyệt cuối mới đưa vào `ArtSource/` trong repo.
Thành viên mới: xin bản zip `fe-experiment` (ít nhất `tools\` và các `work\` mẫu) từ người đang giữ.

**Mục lục template:**

| Loại / thành phần | Template |
|---|---|
| Nhân vật mới (bảng thiết kế) | `fe-world-art/templates/CHARACTER_TEMPLATE.md` |
| Dáng nhân vật trong game (Stand/Sit) | `fe-world-art/templates/CHARACTER_POSE_TEMPLATE.md` |
| Chi tiết điều tra + ảnh cận cảnh Focus View | `fe-world-art/templates/INVESTIGATE_TEMPLATE.md` |
| **Investigate (đồ họa B) 1/3: Character** — Claude điền đề xuất từ bảng A + hồ sơ, user duyệt | `fe-world-art/templates/INVESTIGATE_CHARACTER_TEMPLATE.md` |
| Investigate (đồ họa B) 2/3: Background (chưa có template; đầu vào nền ở §2.1 bước 2 của `fe-world-art/INVESTIGATE_BACKGROUND_STYLE.md`, style chốt DL-544) | — |
| Investigate (đồ họa B) 3/3: Spot + cận cảnh (chưa có template; khung: `fe-world-art/INVESTIGATE_SPOT_STYLE.md`) | — |
| Toa tàu (tường, cửa sổ, cửa, khớp nối, sàn, trần) | `fe-world-art/templates/TRAIN_TEMPLATE.md` |
| Ghế | `fe-world-art/templates/SEAT_TEMPLATE.md` |
| Tiền cảnh | `fe-world-art/templates/FOREGROUND_TEMPLATE.md` |
| Cảnh ngoài cửa sổ | `fe-world-art/templates/BACKGROUND_TEMPLATE.md` |
| Concept cảnh / key art (tham chiếu) | `fe-world-art/templates/SCENE_CONCEPT_TEMPLATE.md` |
| Màn hình / khối UI (mockup, 9-slice, bố cục) | `fe-ui/templates/UI_SCREEN_TEMPLATE.md` |
| Icon | `fe-ui/templates/UI_ICON_TEMPLATE.md` |
| Chuyển động | `fe-animation/templates/ANIMATION_TEMPLATE.md` |
| Ánh sáng, không khí, hiệu ứng | `fe-lighting-fx/templates/LIGHTING_TEMPLATE.md` |
| Font | `fe-typography/templates/TYPOGRAPHY_TEMPLATE.md` |

Thêm loại mới → tạo template cùng cấu trúc (phần cho user: A cái gì · B cảm giác · chi tiết · không muốn · ảnh có sẵn; phần "Dành cho Claude") và thêm vào bảng.

## Nguồn sự thật
- `Documentation/Design/FRONTEND_GUIDE.md` — phạm vi và ai làm (§1, §1.1), thư mục (§2), tên (§3), workflow 9 bước và lưu file (§4),
  quy định (§5), chưa chốt (§7). **Đọc mục liên quan trước khi làm.**
- `Documentation/Design/DECISION_LOG.md` § 24–25 (DL-535 – DL-538, DL-539 – DL-541) và các DL về UI/art (DL-104, DL-218, DL-411, DL-454, DL-504, DL-505).
- **Phong cách:** ảnh mẫu **`ArtSource/_Reference/REF.png`** (tài liệu cũ gọi là `REF1.png`) là phần chính của art bible; `ARTGUIDE.md` là phần chữ (DL-538).
  **Khi soạn prompt và chấm ảnh, REF thắng chữ ARTGUIDE** nếu hai bên khác nhau (DL-540). Không theo style phẳng của ART_PLAN §2. Tóm tắt ở mục "Phong cách" bên dưới.
- Frontend làm song song với Backend; DL-104/DL-218 không chặn việc làm art/UI thật (DL-538).
- Mâu thuẫn giữa skill này và FRONTEND_GUIDE → FRONTEND_GUIDE thắng; báo user để sửa skill.

## Quy tắc bắt buộc
1. **5 nhóm, 2 cây thư mục giống nhau:** file gốc ở `ArtSource/<Nhóm>/<Loại>/`, file game ở
   `Game/Assets/_Project/Frontend/<Nhóm>/<Loại>/`. Không đặt asset Frontend ở chỗ khác; không đặt `.cs` trong `Frontend/`.
2. **Định dạng (DL-539):** loại ChatGPT vẽ → file gốc là **PNG ChatGPT đã duyệt + `<Tên>.prompt.md`**; loại Claude làm → file gốc **SVG** (DL-535).
   File game là PNG nền trong suốt (trừ cảnh nền tràn khung và ảnh cận cảnh Focus View), đã hậu kỳ theo thang game (PPU 370). Không dùng package Vector Graphics.
   Nháp và các vòng sửa để **ngoài repo** (`fe-experiment\work\<asset>\`).
3. **Tên file** theo FRONTEND_GUIDE §3: ASCII, `PascalCase`, tiền tố theo loại; file gốc và PNG cùng tên; nhân vật dùng ID trong `NpcIds.cs`.
4. **Thay áo, giữ xương:** chỉ đổi sprite/màu/font; không sửa collider, ID, marker, logic. Cần code → hỏi user trước.
5. **Unity:** scene/prefab/asset sửa trong Editor (user hoặc Unity MCP); Unity phải đóng nếu sửa file `.unity/.prefab/.asset` từ ngoài.
   Luôn giữ `.meta` đi kèm. Đọc lại giá trị và xem Git diff sau khi sửa.
6. **Không thêm package, không sửa Project Settings, không đổi quyết định đã chốt** khi chưa hỏi user (Art Lead).
7. **Không bịa** chi tiết nhân vật/đồ vật/cốt truyện trong prompt; lấy từ template user điền, GDD và dữ liệu có sẵn; thiếu thì hỏi user trước khi soạn prompt.
8. **User duyệt mắt** mọi ảnh trước khi hậu kỳ và gắn; Claude chỉ kết luận "đạt về kỹ thuật/phong cách theo tiêu chí", không tự coi là đã duyệt.
9. **Kiểm tra:** sau khi gắn asset, chạy EditMode + PlayMode liên quan, chơi thử `Scenes/Test/BaoEvent_Test`, chụp Game view.
   Không khẳng định đã kiểm tra nếu chưa chạy.
10. **Git:** không stage/commit/push; user commit bằng GitHub Desktop. Nhắc commit cả `.png + .meta` + file gốc (`.png` + `.prompt.md` hoặc `.svg`).
11. **Làm song song:** chỉ sửa thư mục được giao; một prefab/scene chỉ một người sửa tại một thời điểm.

## Phong cách (tóm tắt ARTGUIDE — chi tiết và nguyên văn: `ARTGUIDE.md`)

> Dùng để **hiểu tinh thần** và chọn **màu nội dung** (HEX) khi soạn prompt. **Không dán đoạn này vào prompt**: phong cách đi bằng ảnh REF + thuộc tính
> quan sát được (`PROMPT_GUIDE.md` §0, §2.1). Cập nhật 2026-12-03 theo kết quả thử ChatGPT (`PROMPT_EXAMPLES.md`).

**REF khác chữ ARTGUIDE ở đâu (theo REF khi soạn prompt, DL-540):**

| Điểm | ARTGUIDE (chữ) | REF + kết quả thử (ảnh) |
|---|---|---|
| Tỉ lệ nhân vật | "stylized realistic", "đầu không quá lớn, không chibi" | Đầu to vừa: cả người ≈ 3.5–4 lần chiều cao đầu (ước lượng bằng mắt, đo lại khi chốt); **không chibi hơn REF, không thật hơn REF** |
| Mặt | biểu cảm | Mắt elip đặc nhỏ màu tối; **không mũi, không miệng**; biểu cảm qua tư thế/hướng nhìn |
| Bàn tay, chân | — | Bàn tay "găng" nhỏ (không vẽ ngón), giày nhỏ |
| Viền | "không viền đen dày; viền tối cùng tông khi cần" | Viền **mảnh, mềm, đậm hơn màu tại chỗ một chút** (có viền, không phải không viền) |
| Mức chi tiết người | "nếp áo đơn giản" | Gần như **không nếp vải**, không đường cơ/khớp; mảng màu phẳng |
| Nhân vật vs môi trường | cùng soft cel-shading | Nhân vật **phẳng hơn**; môi trường và cảnh nền "soft painterly", có gradient mềm trong mảng lớn |
| Ánh sáng | nắng ấm, bóng tím | REF có nắng chéo ấm + bóng tím **nhưng asset không mang** (Unity làm, FRONTEND_GUIDE §7) |

**Hướng:** Soft Cel-Shaded 2D, side-view (camera nhìn ngang toa), nhân vật đơn giản hoá theo khuôn REF. Đời thường, ấm áp, nhẹ nhàng; dễ thương nhưng không trẻ con.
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

**Nhân vật:** theo khuôn người của REF (bảng trên); tóc vẽ mảng lớn bo tròn, ôm đầu.
Mỗi NPC có **silhouette riêng** (tóc, màu áo, phụ kiện, dáng), không dựa vào khuôn mặt (mặt mọi người gần giống nhau theo phong cách).
**Không viền đen dày**; viền mảnh cùng tông. Mọi NPC **cùng khuôn người, độ dày viền, mức chi tiết, cách vẽ tóc** — đạt bằng cách luôn đính ảnh nhân vật mẫu.

**Môi trường:** khối rõ, hơi bo tròn, ít chi tiết thừa. Ghế form rõ, màu nổi; cửa sổ lớn; khung cửa và thanh vịn xanh tím đậm.
Chia lớp Background / Midground / Foreground, không che mất gameplay. Thiết kế **modular** (cửa sổ, cửa, ghế, sàn, tường, tay nắm treo).

**Ánh sáng:** art bible muốn nắng ấm từ cửa sổ, bóng mềm có hướng, bóng tông lạnh. **Ánh sáng có hướng sẽ do Unity làm** (hướng user
nghiêng tới, chưa chốt — FRONTEND_GUIDE §7); ảnh ChatGPT chỉ có sáng tối theo khối (`PROMPT_GUIDE.md` §2.3).
Bloom, glow, blur nền, color grading dùng **nhẹ**; nhân vật và vật tương tác phải luôn rõ nét.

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
Khi bắt đầu một thứ FE: hỏi template (tên + đường dẫn). Khi đưa gói prompt: **dán nguyên prompt** (khối code) + ảnh cần đính + chỗ lưu ảnh tải về + đường dẫn file `PROMPT_<nn>.md`. Khi đánh giá: ĐẠT/SỬA/LOẠI + lỗi chính + đường dẫn `EVAL_<nn>.md`.
