# NPC_BE_BI_Sheet: bảng thiết kế Bé Bi (NPC_BE_BI)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (`GPT_01.png`). Dùng làm ảnh tham chiếu cho dáng đứng ôm tranh của Bé Bi. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu hai búi tóc, nội dung tranh do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_BE_BI_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md`, `PROMPT_02.md` ở `fe-experiment\work\char_bebi\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Bé Bi), thoại D3. ID `NPC_BE_BI` khớp `NpcIds.cs`. Con của Chị Xuân và Anh Dũng.
- **Thiết kế duyệt:** bé gái 5 tuổi, cao ~một nửa cô gái REF, đầu to, tóc đen mái ngố hai búi tròn buộc thun vàng, áo thun vàng, short xanh trời, giày vải trắng; hai tay giữ tờ tranh kem trước ngực, tranh vẽ ba (áo xám xanh), mẹ (áo xanh ngọc) và Bi (áo vàng) nét sáp ngây ngô. Ở góc nghiêng chỉ thấy cạnh mỏng của tờ giấy.
- **Ghi chú:** (1) `PROMPT_02.md` là prompt sửa (đổi mặt trời in giữa áo ba thành huy hiệu nhỏ cài ngực phải); ảnh duyệt không rõ đã áp dụng vòng này hay chưa. Mặt trời trên áo ba trong ảnh rất nhỏ, khó thấy tia khi xem cỡ nhỏ; cần kiểm lại ở ảnh cận cảnh điều tra và khớp với huy hiệu Anh Dũng (đĩa tròn vàng cam, tám tia ngắn). (2) Tư thế nắm tay mẹ (tay PHẢI Bi nắm tay TRÁI Chị Xuân) là biến thể sau, chưa vẽ.

## Đầu vào user (INPUT)
# INPUT — Bé Bi (NPC_BE_BI)

## A. Nhân vật

Bé Bi là bé gái 5 tuổi, con của Chị Xuân và Anh Dũng, xuất hiện ở Ngày 3. Bé háo hức đi Suối Tiên với mẹ. Bi mang bức tranh vẽ ba, mẹ và mình. Mặt trời trên áo ba trong tranh là manh mối liên kết với huy hiệu thật của Anh Dũng.

## B. Tỷ lệ và tư thế

Bi cao khoảng một nửa cô gái REF ở cùng thang đo, đầu chiếm khoảng một phần ba chiều cao, mặt tròn, má đầy, tay chân ngắn và cổ rất ngắn. Sheet vẽ Bi đứng riêng, hai chân chạm đất, hai tay giữ hai mép dưới của tờ tranh trước ngực. Tư thế nắm tay mẹ là biến thể sau: tay phải của Bi nắm tay trái Chị Xuân, tay trái Bi giữ tranh.

## C. Tóc, mặt và trang phục

Tóc đen, mái ngố ngắn, hai búi nhỏ tròn hai bên đầu, buộc bằng hai dây thun vàng. Mắt chấm oval nhỏ, tròn hơn mắt người lớn. Áo thun vàng nắng, quần short xanh trời, giày vải trắng nhỏ.

## D. Bức tranh và manh mối

Một tờ giấy kem cỡ A4 đặt dọc, mặt tranh hướng về trước. Nét sáp ngây ngô vẽ đúng ba người: ba cao nhất mặc áo xám xanh, mẹ mặc áo xanh ngọc, Bi thấp nhất mặc áo vàng. Trên áo ba có một mặt trời nhỏ gồm đĩa tròn vàng cam và tám tia ngắn. Không chữ, cảnh nền hoặc mặt trời thứ hai. Mẫu mặt trời này dùng cho huy hiệu của Anh Dũng.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt, tóc | #D39B7D, #28252D, #302B30 |
| Áo và dây thun vàng | #F4C94A |
| Quần short xanh | #85B7D7 |
| Giày vải trắng | #F1EBE1 |
| Nền giấy kem | #F3E9D4 |
| Áo ba trong tranh, áo mẹ | #697C8B, #648D88 |
| Mặt trời trong tranh | #F2B942, #D78C39 |

## F. Phạm vi

Một sheet ba góc toàn thân chỉ có Bé Bi, với cùng một tư thế ôm tranh. Chị Xuân và Anh Dũng chỉ xuất hiện dưới dạng hình vẽ trên tờ giấy.


## Prompt vòng 01

# NPC_BE_BI — PROMPT_01

Vòng 01 · Bé Bi 5 tuổi, hai búi tóc, áo vàng nắng và quần short xanh trời, cầm tranh gia đình bằng hai tay.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ và thang đo của người lớn.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.
5. `NPC_CHI_XUAN_Sheet.png` — mẫu đã duyệt của mẹ Bi, dùng để đối chiếu tỷ lệ và màu áo mẹ trên tranh.

```text
Draw one original Vietnamese NPC named Bé Bi (NPC_BE_BI), a five-year-old girl on her way to Suối Tiên with her mother. Image 1 establishes the game's art direction. Use the soft local outlines, flat cel-shading, simple dark oval eyes and mitten hands of image 2. Use images 3 and 4 for turnaround presentation. Image 5 shows her mother for a height and clothing-color reference. Show Bé Bi alone in each view, with her family visible only as three child-drawn figures on the page she holds.

Bi is curious and excited. Use preschool-age proportions: a round head with full cheeks, very short neck, short gently rounded arms and legs, small mitten hands and small shoes. At the same world scale her crown, excluding her buns, reaches about half the height of the standing girl in image 2. Her head accounts for approximately one third of her standing height.

MANDATORY RULES

R1. Draw only Bé Bi, her approved clothing and one sheet of paper. Keep the same scale, pose, anatomy, colors and prop in all views.
R2. Use small solid dark oval eyes with rounder shapes than the adult eyes in image 2. Keep two slightly low-set eyes in front, a narrower far eye when turned and one in strict profile. No eyebrows, lashes, sclera, pupils, nose, mouth or other face marks.
R3. Show two small round black buns on opposite sides high on the head, each tied with a simple yellow band. Keep the same short blunt fringe above the eyes, with a strip of visible forehead. Let the far bun disappear in profile where the head blocks it.
R4. Bi holds one portrait-oriented cream drawing sheet by both lower side edges in front of her lower chest. Use both hands in the same places and keep them below the family figures and sun. Keep the vertical sheet angled slightly forward with its illustrated side facing in the same direction as Bi's torso.
R5. Keep each color region flat, with subtle broad shading and thin soft contours. The drawing uses simple crayon-like filled shapes and lightly uneven strokes. No realistic paper texture, glitter or detailed facial anatomy.
R6. Use one fixed standing pose. Bi stands on both feet, elbows loosely bent close to her sides, head gently curious and sheet held close. Keep all three views at the same height and ground line.
R7. The only artwork on the page is a childlike drawing of exactly three people. Father is tallest and wears a blue-grey shirt, mother is medium-height and wears muted teal based on image 5, and Bi is the smallest and wears yellow. Use simple stick-like limbs and flat shapes. No writing, lettering, numerals, sky, grass, house or decorative border.
R8. Put one small sun on the father's shirt in the drawing, at his chest. Use a golden-orange circle with exactly eight short ochre rays. Keep it distinct from the blue-grey shirt and clear of Bi's hands. This is the design to reuse for the father's real badge. Add no sun elsewhere.
R9. AGE AND BUILD. Bi must read as a five-year-old child through the short limbs, big round head, small stature and steady but slightly tentative stance. Keep her silhouette childlike within the same flat rendering system as the adult references.
R10. SYNC. Rotate one figure with one sheet of paper. Lock crown and bun positions, eye height, shoulders, sleeves, sheet height, grips, shorts hems and soles. Keep the composition on the paper identical wherever visible.
R11. Let the page turn naturally with the torso. In strict left profile it is mostly edge-on. Show the drawing only where its front surface can actually be seen. Keep the true placements of the three figures and the single sun. Hide the far hand naturally when covered.
R12. Check the feature mapping across all three views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair and eyes | Same buns and fringe, both eyes where visible | Near bun and one eye; far bun hidden where blocked | Two matching buns with yellow ties and two round eye ovals |
| Holding pose | Near hand and exposed far grip at the same lower side edges | Near hand supports the edge, far grip hidden where blocked | Both small hands hold the lower side edges without covering the family |
| Drawing | Three foreshortened people and the sun where exposed | Mostly the paper edge, no drawing on the back | Three people clearly visible and eight short rays on the father's shirt |
| Outfit | Yellow tee, blue shorts and white flats | Same sleeve, shorts hem and small shoe | Same three color blocks and both shoes grounded |

CHARACTER CARD

- Face and hair. Warm peach skin #D39B7D, Ink #28252D eyes, soft black hair #302B30, two small round buns and muted yellow ties. Keep the cheeks softly round and the fringe simple and short.
- Clothes. Sunny yellow #F4C94A plain short-sleeved crew-neck tee, sky blue #85B7D7 plain shorts and small off-white #F1EBE1 canvas shoes. No graphics, lace detail, bag or accessories.
- Paper. One portrait-oriented A4-size cream #F3E9D4 page relative to Bi. Keep it large enough to read the family on the front view and small enough to leave her chin and face clear. Show three childlike figures: father on the left of the page in blue-grey #697C8B, mother on the right in muted teal #648D88, and small Bi between them in yellow #F4C94A. Place one golden-orange disk #F2B942 with eight short ochre rays #D78C39 on the father's chest. Use an original simple drawing with no text or background.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 character sheet on opaque flat light-grey #E8E8E8. Show three full-body views with equal scale, comfortable margins and a shared baseline.

1. Three-quarter facing viewer's LEFT. Show the near and exposed far grips and the portions of the picture visible in perspective.
2. Strict LEFT profile facing viewer's LEFT. Show one eye, near bun and the actual narrow paper projection.
3. Front facing the viewer. Show both hands holding the page, exactly three family figures and one sun on the father's shirt.

Use even soft light. No scenery, captions, UI, arrows, cast shadows or extra characters outside the picture. Before finishing, check that Bi reads as five years old in all three views and that the same drawing contains exactly three people and one eight-ray sun on the father's shirt.
```


## Prompt vòng 02 (soạn để sửa mặt trời; chưa xác nhận đã dùng)

# NPC_BE_BI — PROMPT_02

Vòng 02 · Đổi hình mặt trời in giữa áo ba Bi thành huy hiệu mặt trời nhỏ cài ở ngực phải của ba trong bức tranh.

**Ảnh đính kèm.** `image(20261204-155937).png` — sheet vòng 01 và ảnh duy nhất cần chỉnh.

```text
Edit the attached Bé Bi character sheet in place. Make exactly one local correction inside the family illustration on the paper she holds: replace the large sun print on the drawn father's shirt with a small pinned sun-shaped badge on the father's anatomical RIGHT chest.

Remove the centered sun and restore the existing blue-grey shirt fill and child-drawn texture underneath. Draw one small pin badge near his right upper chest, below the collar and clearly inside the shirt outline. Within the family illustration, the father faces forward, so his right chest is on the viewer's LEFT side of his own torso. The badge should be about one quarter of his drawn shirt width, including the rays.

Keep the established sun emblem: a golden-orange round center and eight short rays. Use a thin slightly darker rim and a tiny flat overlap shadow to show it is a separate pin sitting on the shirt. Render it in the same simple, slightly uneven crayon style as the family illustration. The badge exists on the father's shirt inside the drawing. The paper stays flat and carries only the child's illustration.

Place the same badge at the same spot on the father's shirt in the leftmost three-quarter view and the rightmost front view, following the paper's projection. In the middle left-profile view, keep the page edge-on as in the source, with the badge hidden along with the illustration.

Limit the edit to the old sun area and the new badge area on the drawn father's shirt. Preserve the three family figures, their faces and poses, all clothing colors, the paper, Bé Bi's hands, body, hair, expression, clothing, shoes, poses, background and layout. Return the full three-view sheet at the original 1536 × 1024 size.

Before finishing, confirm there is one small pinned sun badge on the father's right chest in each readable view, with clean blue-grey shirt fabric where the large sun print used to be. Compare the rest of the sheet with the input.
```
