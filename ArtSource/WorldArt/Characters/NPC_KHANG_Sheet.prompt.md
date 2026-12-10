# NPC_KHANG_Sheet: bảng thiết kế Khang (NPC_KHANG)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 01, duyệt ngay lần đầu). Dùng làm ảnh tham chiếu cho dáng đứng khoanh tay của Khang. Chưa làm sprite từng dáng. PROPOSED (mã màu, bên bung vạt áo, độ nghiêng mũ do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_KHANG_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md` ở `fe-experiment\work\char_khang\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 9), thoại D2 của Khang. Khang giả nhân viên ga: đồng phục cùng phom với Chương nhưng màu xám tro xỉn (Chương: xanh trời nhạt + navy), thẻ giả BL-10 (thẻ thật bắt đầu bằng LC).
- **Thiết kế duyệt:** nam 35–40, bụng tròn nhô, khoanh tay thấp, mũ lưỡi trai xanh xám, thẻ be trên dây sẫm giữa ngực (mặt thẻ trơn, mã BL-10 để cho màn cận cảnh), sơ mi xám xanh chật bụng, quần xám than, thắt lưng đen bản rộng, giày đen.
- **Lưu ý:** mắt trong ảnh là nét ngang khép (vẻ vênh váo, mắt dẹt), đậm hơn "oval nhỏ hơi dẹt" trong INPUT; user chấp nhận. Chưa có dáng khác.

## Đầu vào user (INPUT)
# INPUT — Khang (NPC_KHANG)

## A. Vai trò

Khang, nam 35–40 tuổi, xuất hiện Ngày 2. Anh giả làm nhân viên ga để xin ghế và bắt phạt Hoa Mai vì mang trà sữa. Thẻ giả mang mã BL-10. Nếu đã nói chuyện với Chương, người chơi biết mã nhân viên thật bắt đầu bằng LC.

## B. Dáng và tư thế

Dáng cao to, hơi cao hơn cô gái REF khoảng một phần tư đầu ở cùng tỷ lệ. Vai rộng xuôi, cổ ngắn dày, bụng tròn nhô rõ cả khi nhìn nghiêng. Chân đứng hơi dạng, lưng thẳng, cằm nhấc nhẹ. Hai tay khoanh thấp ngang bụng trên, dưới mép thẻ. Cẳng tay trái nằm ngoài cẳng tay phải.

## C. Mặt và mũ

Mặt rộng, má đầy, mắt oval nhỏ hơi dẹt. Dáng đứng và mắt tạo vẻ vênh váo, khó chịu. Mai tóc đen cắt ngắn, tai lộ. Mũ lưỡi trai xanh xám trơn, vành hướng ra trước, nghiêng nhẹ về bên phải của Khang.

## D. Đồng phục và manh mối

Sơ mi tay ngắn có cổ cùng phom cơ bản với đồng phục Chương. Áo xanh xám tro xỉn, chật ở bụng, vạt bên phải của Khang bung nhẹ khỏi quần. Quần xám than, thắt lưng đen bản rộng, giày da đen sờn. Thẻ be nhỏ đeo trên dây sẫm, nằm ở giữa ngực, hơi nghiêng và lộ rõ phía trên tay. Mã BL-10 dành cho phần xem cận cảnh khi điều tra. Mặt thẻ trên sheet để trơn, cùng mức độ nổi với các chi tiết đồng phục.

## E. Bảng màu

| Chi tiết | Màu |
| --- | --- |
| Da, mắt, tóc | #C69779, #25232C, #2B2830 |
| Mũ, sơ mi | #586675, #798996 |
| Quần, thắt lưng, giày | #343942, #29292E, #2E2C31 |
| Dây đeo, thẻ | #46515F, #DED1BC |

## F. Phạm vi sheet

Ba góc toàn thân của cùng một tư thế đứng, không chữ, số, logo, kính, râu hoặc phụ kiện ngoài mô tả. Giữ phong cách cel-shading phẳng của game.


## Prompt vòng 01 (đã duyệt)

# NPC_KHANG — PROMPT_01

Vòng 01 · Khang, nhân viên ga giả ở Ngày 2. Dáng cao to bụng tròn, mũ lưỡi trai đội lệch, khoanh tay thấp dưới thẻ.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và phong cách chung của game.
2. `Character_REF(3).png` — cô gái đứng và cậu trai ngồi, chuẩn nét vẽ và tỷ lệ.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet và đối chiếu vóc dáng.

```text
Draw one original Vietnamese NPC named Khang (NPC_KHANG), a man aged 35–40 posing as a station employee. Image 1 establishes the game's art direction. Match the character rendering in image 2 as closely as possible: compact adult game proportions, small solid dark oval eyes, tiny mitten hands, small shoes, thin soft local-color outlines and simple flat cel-shading. Images 3 and 4 show the approved turnaround presentation. Khang has his own tall, broad build, protruding belly, low crossed-arm stance and slightly crooked uniform cap.

Khang should read as officious and smug at a glance. Express it through a lifted chin, a planted stance, small slightly flattened eyes and the way he wears his ill-fitting station shirt. He is pretending to be a station employee. Keep the design grounded in the game's simplified visual language.

MANDATORY RULES

R1. Draw only the character, clothing and accessories in the card. Keep the same colors, scale and anatomical sides throughout.
R2. Draw small solid dark flattened ovals for eyes. Keep the front pair on a single eye line with similar size and spacing around the facial center. Foreshorten the far eye in three-quarter view. Show one eye in strict profile. Use a subtly narrowed shape to suggest annoyance. No eyebrows, lashes, white sclera, nose, mouth, facial hair or expression lines.
R3. Use short soft-black hair, visible mainly at the temples and nape. Keep the cap angled slightly down toward HIS RIGHT, with its visor pointing forward along the head. In front view the rightward tilt reads toward the viewer's LEFT. Keep both eyes clear of the visor.
R4. Center the lanyard and one small staff card on the chest. Let the card rotate slightly in its own plane, around its attachment, with its lower edge still clearly above the crossed arms. Keep the beige card face blank in the sheet. The story code BL-10 belongs to the separate investigation close-up and must never appear on this canvas.
R5. Use even flat fills, subtle local-color contours and a few broad flat shade shapes. Show the tight shirt with two short soft pull creases near the placket and a slightly lifted hem. No split fabric, gradients, heavy wrinkles, gloss or realistic anatomy.
R6. Use one fixed standing pose. Feet are planted slightly wider than hips, knees loose, torso upright and chin slightly raised. Cross both forearms low across the upper belly. HIS LEFT forearm rests in front of HIS RIGHT forearm at the crossing. Keep the round belly visible below the arms and in the side silhouette.
R7. No writing, numbers, logos or marks on the cap, shirt, blank card, belt or shoes. No other props or accessories.
R8. Use small mitten hands, one soft thumb shape wherever the grip exposes it, and no individual finger lines. Keep the ends of both forearms readable in front and three-quarter views. Let the hands tuck into the opposing forearms naturally. Never add a visible hand where it would be hidden.
R9. AGE AND BUILD. A 35–40-year-old adult with softly sloping wide shoulders, a short thick neck, full cheeks, broad torso and a round belly that projects forward. At the same scale the crown, excluding the cap, is about one quarter of a reference head taller than the standing girl in image 2. Keep the tall, planted stance, short cap silhouette and lifted chin distinct from Quan's compact, hunched posture.
R10. SYNC. Rotate one character as a whole. Keep crown, eye line, visor angle, shoulders, elbows, crossed forearms, belt, hem, badge height and shoe soles coordinated across all three views. All figures share one baseline and scale.
R11. Respect occlusion. The far eye, ear and forearm disappear where blocked. Keep the card flat to the upper chest and let it foreshorten with the torso. Do not rotate the card toward the viewer or raise the arms to expose details.
R12. Check this same-design mapping across all views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Build | Broad torso, softly projecting belly, planted stance | Thick neck, strong belly projection and upright stance | Wide soft shoulders, rounded waist, feet slightly apart |
| Cap and eyes | Same slight cap tilt, forward visor, two dark eye ovals where exposed | Forward visor in silhouette, near ear and one oval | Visor projects forward, tilt dips toward viewer's left, both eyes visible |
| Crossed arms | Same low crossing with left forearm outermost | Near left arm visible, far right arm only if exposed | Left forearm crosses in front of right, below the card |
| Shirt and belt | Tight placket and visible untucked hem only where exposed | Shirt follows the belly, far loose hem hidden if overlapped | His right hem peeks out on viewer's left; belt visible where shirt permits |
| Staff card | Blank card visibly tilted, above both arms | Only the true edge where visible | One blank beige card centered at chest, tipped slightly to his left |
| Trousers and shoes | Same dark trouser legs and rounded toes following the turn | Near toe points left, far shoe hidden if aligned | Both small dark shoes point forward |

CHARACTER CARD

- Face. Warm tan #C69779, broad rounded lower face, softly full cheeks, a simple lower-jaw contour and two small ears. Eyes in Soft Ink #25232C. A slightly shallower oval than the REF eyes carries the stern look. Keep facial planes smooth and simplified.
- Hair and cap. Short Soft Black #2B2830 hair at the temples and nape. One plain dusty blue-grey cap #586675, with a low rounded crown, small curved visor and one simple shade shape under the brim. The brim points forward, while the cap as a whole dips slightly on HIS RIGHT. No emblem, piping or lettering.
- Shirt. Washed ash-blue #798996 short-sleeved button-front uniform shirt with a simple pointed collar and narrow placket. Use the basic cut of a station uniform, darkened and desaturated relative to light sky blue. The shirt strains gently over the belly. Its hem is tucked on HIS LEFT. A short loose section emerges above the belt on HIS RIGHT. Keep the belly clear in silhouette. No patch, epaulettes or logo.
- Trousers and belt. Straight charcoal trousers #343942, a wide matte black belt #29292E with a small dull rectangular buckle where exposed. Keep the buckle subordinate to the card.
- Shoes. Small rounded black leather shoes #2E2C31, plain uppers with a thin muted scuff at each toe where visible. Keep a flat base and minimal detail.
- Lanyard and card. One muted dark blue-grey lanyard #46515F forming a natural V from both sides of the neck. One small beige staff card #DED1BC, rectangular with softly rounded corners, hangs at the upper chest. Tilt it a few degrees so the lower edge shifts toward HIS LEFT. Keep the entire card above the forearms, subdued and blank.

TASK AND VIEW VISIBILITY

One horizontal 3:2 sheet with an opaque plain light-grey #E8E8E8 background. Show exactly three full-body figures at equal scale on one baseline with clear margins. Use even soft light.

1. Three-quarter view facing viewer's LEFT. Show the near left side and front, the low crossed arms, belly volume, and the card above the forearms.
2. Strict LEFT profile facing viewer's LEFT. Let the visor, thick neck and belly projection read clearly in silhouette. Show the near arm and only the actual exposed edge of the card.
3. Front facing the viewer. Show the same wide stance and low crossed arms, the centered blank card above them, and the shirt hem and cap tilt on the viewer's LEFT where applicable.

No captions, labels, UI, scenery or cast shadows. Before finishing, verify the same scale, cap tilt and pose in all views, a clear round belly, arms below the staff card, the loose hem on his right, and natural occlusion throughout.
```
