# NPC_CHU_TRAN_Sheet: bảng thiết kế Chú Trần (NPC_CHU_TRAN)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_03.png`, vòng 03, thay bản vòng 02 đã duyệt 2026-12-04). Dùng làm ảnh tham chiếu cho dáng đứng cầm sổ của Chú Trần. Chưa làm sprite từng dáng. PROPOSED (mã màu, vị trí bút, kiểu tóc do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CHU_TRAN_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..02.md`, `NPC_CHU_TRAN_PROMPT_03.md` ở `fe-experiment\work\char_chutran\`). Bản vòng 02 (tóc bạc) vẫn còn là `GPT_02.png` trong thư mục nháp.
- **Nguồn:** `CHARACTERDOCS.docx` (Chú Trần, ba của Ánh Dương), thoại D2. ID `NPC_CHU_TRAN` theo `NpcIds.cs`.
- **Thiết kế duyệt:** nam ~52–58, gầy, thấp hơn cô gái REF, cúi đầu về phía sổ; **tóc đen tự nhiên** chải lệch, sơ mi kem ngả vàng sơ vin, quần xám xanh, thắt lưng da nâu, dép quai ngang nâu; hai tay giữ sổ bìa nâu trơn trước bụng, bút bi đen kẹp giữa trang.
- **Lệch so với INPUT (quyết định của user vòng 03):** INPUT ghi "tóc hoa râm thưa"; vòng 03 đổi toàn bộ tóc bạc thành **đen**, không còn sợi bạc. Cần đồng bộ nếu dữ liệu/Investigate còn mô tả tóc hoa râm. Tên Ánh Dương không có trên sổ (để cho màn cận cảnh điều tra).

## Đầu vào user (INPUT vòng 01)
# INPUT — Chú Trần (NPC_CHU_TRAN)

## A. Nhân vật

Chú Trần, khoảng 52–58 tuổi, là ba của Ánh Dương và xuất hiện ở Ngày 2. Chú từ quê lên Sài Gòn đã hai ngày nhưng vẫn ngại gặp con. Khi xem kỹ cuốn sổ, người chơi phát hiện chú đang tập viết tên Ánh Dương.

## B. Vóc dáng và tư thế

Người gầy, thấp hơn cô gái REF khoảng một phần tư đầu khi so ở cùng tỷ lệ. Vai xuôi và hơi co lại, lưng cong nhẹ, đầu cúi về phía sổ. Cả hai chân đặt vững. Khuỷu tay sát thân, hai tay giữ sổ trước bụng. Dáng điềm, kín đáo, như đang đắn đo.

## C. Khuôn mặt, tóc và trang phục

Mặt thuôn, da nâu sạm nắng, mắt oval nhỏ hơi cụp. Tóc hoa râm thưa, rẽ lệch rồi chải ngang qua trán, để lộ tai. Sơ mi ngắn tay màu kem ngả vàng, hơi cũ, sơ vin vào quần dài xám xanh rộng nhẹ. Thắt lưng da nâu và dép quai ngang nâu cũ.

## D. Đạo cụ và manh mối

Một cuốn sổ nhỏ bìa nâu khép lại, giữ bằng cả hai tay trước bụng. Tay trái đỡ gáy và cạnh dưới, tay phải giữ góc dưới phía đối diện. Một cây bút bi đen kẹp giữa các trang, nắp nhô nhẹ ở mép trên. Bìa sổ trơn. Tên Ánh Dương dành cho ảnh cận cảnh điều tra, không xuất hiện trên sheet.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da sạm nắng, mắt | #AA775A, #29252B |
| Tóc hoa râm, mảng bạc | #565152, #AAA4A0 |
| Sơ mi kem ngả vàng | #DCCCAA |
| Quần xám xanh | #69747A |
| Thắt lưng, dép | #735744, #896D56 |
| Bìa sổ, mép giấy, bút | #8A654D, #E3D7BF, #302E33 |

## F. Phạm vi

Một sheet ba góc toàn thân của cùng một tư thế. Nét mềm, mảng màu phẳng, mắt tối giản và tay mitten theo REF. Không thêm nón, khăn, túi, kính, râu, chữ hoặc phụ kiện ngoài mô tả.


## Prompt vòng 01

# NPC_CHU_TRAN — PROMPT_01

Vòng 01 · Chú Trần, 52–58 tuổi, mặc sơ mi kem cũ và giữ cuốn sổ khép bằng hai tay.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Chú Trần (NPC_CHU_TRAN), a man aged 52–58. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in compact adult proportions, small solid dark oval eyes, tiny mitten hands, small footwear, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Chú Trần his own lean build, sparse salt-and-pepper hair, old cream shirt and two-handed notebook hold.

He is Ánh Dương's father. He has come from the countryside to Sài Gòn and has yet to work up the courage to see his daughter. Give him a reserved, thoughtful demeanor through his drawn-in shoulders, slightly bowed head and quiet grip on his notebook. Keep the emotion understated.

MANDATORY RULES

R1. Draw one character, one notebook and one pen, and only the clothes specified below. Keep the same physical design, pose and colors across all angles.
R2. Draw small solid dark oval eyes with a gentle lowered placement consistent with the slightly inclined head. Show two eyes in front, a narrower far eye in three-quarter view and one eye in profile. No eyebrows, lashes, sclera, nose, mouth, facial hair or wrinkles.
R3. Draw thinning salt-and-pepper hair close to the scalp. Use a soft off-center part on his left and comb a sparse front section toward his right. Render the silver with two or three broad subdued shapes. Leave both ears uncovered. Avoid a tall quiff, hard part line and individual strands.
R4. Chú Trần holds one closed brown notebook with both hands at abdomen height. HIS LEFT hand supports the spine and lower-left edge. HIS RIGHT hand steadies the opposite lower corner. Keep one capped black ballpoint pen tucked lengthwise near the notebook's fore edge, with only the cap protruding a little at the top. The covers stay closed and the pages remain together.
R5. Use flat fills, a few broad shadow shapes and thin softened outlines. Suggest wear with a muted shirt color and one quiet darker shape at its hem or collar. No loud stains, distressed texture, heavy wrinkles or reflective details.
R6. Use one fixed standing pose, with feet comfortably planted, knees relaxed, rounded shoulders and elbows drawn in. Hold the closed notebook close to the abdomen in portrait orientation, with the cover facing gently forward and upward. Keep its height and angle consistent as he turns.
R7. Keep the notebook cover, paper edges, pen, shirt and all other details free of text, digits and logos. The written name belongs only to a separate investigation close-up.
R8. Simplify the hands into small mitten grips. Use a soft thumb shape where it rests against the cover. In front and three-quarter views, let the two grips read where the notebook exposes them. Hide the far grip in profile wherever the book blocks it.
R9. AGE AND BUILD. Draw a lean, sun-tanned man aged 52–58, with a long face, narrow sloping shoulders and a modest forward bend of the neck. At the same scale his crown is roughly one quarter of a reference head below the standing girl's crown. Express age through hair, body shape and posture.
R10. SYNC. Rotate one figure in place. Lock crown, eye height, collar, shoulder line, wrist heights, notebook top and base, pen placement, trouser hems and soles. Use one shared baseline and equal figure scale.
R11. Let the notebook, pen and hands rotate with the body. Show the closed page block and cap only from angles that expose them. Keep the spine and fore edge on their original sides and let the far hand disappear naturally.
R12. Verify the mapping below.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair and eyes | Near ear, soft side sweep, two dark ovals where visible | Same thin hair silhouette, near ear and one oval | Same subtle part and brush direction, both ears and eyes |
| Build and stance | Narrow shoulders drawn in, head lowered slightly | Clear slight forward inclination, relaxed knees | Slim torso, low shoulders, feet grounded |
| Notebook and grips | Near left hand supports the spine; right hand at the opposite corner where exposed | Book foreshortened closely in front of the belly, near grip visible | Closed brown cover, each hand at its own lower corner, spine on viewer's right |
| Pen | Small dark cap only if its top edge is visible | Same cap from its true angle, where exposed | One cap peeks above the top near the fore edge on viewer's left |
| Clothes and footwear | Same tucked short-sleeved shirt, old belt and brown sandals | Same collar, sleeve and hem, near toe facing left | Same shirt and belt, both trouser legs and sandals |

CHARACTER CARD

- Face. Sun-tanned brown skin #AA775A, a softly narrow long face and small Ink #29252B eye ovals. Keep his head inclined slightly toward the notebook.
- Hair. Muted salt-and-pepper base #565152 with soft ash-grey shapes #AAA4A0. Thin coverage, shallow side part and low side sweep. Keep the simple edge around the ears and nape.
- Shirt. Short-sleeved collared shirt in muted yellowed cream #DCCCAA. Softly worn, tucked into trousers, with a plain collar and understated placket. Sleeve hems above the elbow.
- Trousers and footwear. Slightly loose blue-grey trousers #69747A, an old brown leather belt #735744 with one small muted buckle, and small worn brown slip-on sandals #896D56 with a single broad strap across each foot.
- Notebook and pen. One palm-sized muted brown notebook #8A654D, with a blank soft-cornered cover and thin cream page edges #E3D7BF. Keep it closed, with its spine on HIS LEFT and its fore edge on HIS RIGHT. One capped dark ballpoint #302E33 sits between the pages near the fore edge. Only a short piece of the cap protrudes above the top.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 sheet on an opaque plain light-grey #E8E8E8 background. Show three full-body views at equal scale with comfortable margins, separated silhouettes and one baseline.

1. Three-quarter facing viewer's LEFT. Show the close two-handed hold, visible brown cover and near hand at the spine.
2. Strict LEFT profile facing viewer's LEFT. Show one eye, the inclined head and the book's exposed profile. Keep the far hand hidden wherever overlapped.
3. Front facing the viewer. Show both grips at the lower corners, the closed blank notebook and one small cap peeking above the edge.

Use even soft light, with no scenery, ground shadows, labels, arrows or UI. Before finishing, verify that the notebook remains closed, both hands support it, the one pen is tucked between pages, and all three views match in scale, pose and design.
```


## Prompt vòng 02

# NPC_CHU_TRAN — PROMPT_02

Vòng 02 · Đổi toàn bộ màu tóc Chú Trần sang bạc ở cả ba góc. Giữ nguyên kiểu tóc và phần còn lại của sheet.

**Ảnh đính kèm.** `image(20261204-142645).png` — sheet vòng 01 và ảnh duy nhất cần chỉnh.

```text
Edit the attached three-view sheet in place. Make exactly one change: recolor all of Chú Trần's existing hair to natural silver-grey in each view. The input controls the character, hairstyle, pose, lighting and layout.

Recolor the entire hair mass, including the crown, side-combed fringe, temples, sideburns and nape wherever visible. Use a soft silver-grey base (#C9C6C3), light silver for the existing lighter shapes (#E1DFDC) and muted medium silver-grey for the existing shaded shapes (#9E9A98). Keep the soft local outline and the same shading boundaries. The crown and fringe should read as silver just like the sides. Leave no dark brown or black masses in the hair. Keep the finish matte and softly cel-shaded.

Preserve the exact hair silhouette, length, part, direction of the sweep, hairline and existing shapes. Use the same silver palette in the leftmost three-quarter, middle left-profile and rightmost front view. Limit all edits to the existing hair area and its contour color only.

Preserve the head and face, skin, ears, eyes, pose, proportions, clothes, closed notebook, pen, hands, shoes, background, figure spacing and framing. Return the full three-view sheet at its original 1536 × 1024 canvas size.

Before finishing, verify that the whole hairstyle reads as silver in all three views and that the hair color is the only change from the input.
```


## Prompt vòng 03 (cuối, đã duyệt)

# NPC_CHU_TRAN — PROMPT_03

Vòng tinh chỉnh · Đổi toàn bộ tóc bạc của Chú Trần thành tóc đen tự nhiên.

## Ảnh đính kèm

`image(20261205-025013).png` — sheet Chú Trần ba góc, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Chú Trần in place. Make exactly one change: recolor all of his existing silver hair to natural, matte black in all three views.

Recolor the entire hair mass, including the crown, side-swept fringe, both temples, sideburns and nape wherever visible. Use soft neutral black for the main hair mass (around #302C2B), a slightly lighter dark tone for existing highlights (around #403B39), and deep black for existing shadows and outlines (around #221F1E). Recolor every existing silver shape, including the pale streaks at the temples and fringe. The highlights should read as light on black hair, with no remaining silver or grey locks.

Keep the exact hairstyle, hairline, silhouette, part, existing shading boundaries and contour thickness. Apply the same palette in the leftmost three-quarter view, middle left profile and rightmost front view. Limit the edit to the existing hair area. Preserve the face, skin, ears, body proportions, poses, clothing, notebook and pen, sandals, background and layout. Return the full sheet at the original 1536 × 1024 dimensions.
```
