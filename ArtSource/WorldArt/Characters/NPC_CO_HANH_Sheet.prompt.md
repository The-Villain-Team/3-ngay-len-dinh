# NPC_CO_HANH_Sheet: bảng thiết kế Cô Hạnh (NPC_CO_HANH)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_05.png`, vòng 05, thay bản vòng 03 đã duyệt 2026-12-04). Dùng làm ảnh tham chiếu cho dáng đứng ôm túi của Cô Hạnh. Chưa làm sprite từng dáng. PROPOSED (mã màu, hình nút buộc túi do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CO_HANH_Sheet.png` (bản `GPT_05.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..03.md`, `NPC_CO_HANH_PROMPT_04..05.md` ở `fe-experiment\work\char_cohanh\`). Bản vòng 03 (nón lá be, áo nâu be) vẫn còn là `GPT_03.png` trong thư mục nháp.
- **Nguồn:** `CHARACTERDOCS.docx` (Cô Hạnh), thoại D2. ID `NPC_CO_HANH` khớp `NpcIds.cs`.
- **Thiết kế duyệt:** nữ ~45–52, dáng tròn thấp, khom nhẹ, **nón lưỡi trai đen xám đội thấp**, khẩu trang trắng, **áo khoác xám trung tính kéo kín cổ**, găng xám mitten, quần đen, giày vải đen; hai tay ôm túi ni lông trắng đục buộc một nút trên đỉnh, che phần lớn bụng.
- **Lệch so với INPUT (quyết định của user/team sau vòng 03):** vòng 04 (theo góp ý của team) đổi áo nâu be thành xám (~#626469) và đổi nón lá thành nón lưỡi trai đội thấp; vòng 05 thu đầu và nón còn ~92%. INPUT ghi "nón vải rộng vành xám", "áo chống nắng nâu be". Bản duyệt trông kín đáo, hơi khả nghi hơn bản trước.
- **Cần đồng bộ:** Investigate/dữ liệu của Cô Hạnh nếu còn mô tả nón lá hoặc áo nâu be. Áo xám và găng xám khá gần nhau về màu, cần phân biệt khi làm sprite.

## Đầu vào user (INPUT vòng 01)
# INPUT — Cô Hạnh (NPC_CO_HANH)

## A. Nhân vật

Cô Hạnh xuất hiện Ngày 2. Cô khoảng 45–52 tuổi, ăn mặc kín và ôm chặt một túi lớn bọc ni lông. Vẻ lo lắng và cách cô giữ túi khiến người chơi tò mò. Bên trong là hộp cơm và đồ dùng cô mang cho chồng con làm việc xa nhà.

## B. Vóc dáng và tư thế

Dáng người tròn, vai xuôi, thấp hơn cô gái REF khoảng một phần ba đầu khi so ở cùng tỷ lệ và không tính nón. Cô hơi khom về trước vì túi nặng, chân đứng vững, hai tay ôm sát túi trước bụng. Tay trái đỡ dưới đáy, tay phải áp vào bên túi để túi không nghiêng.

## C. Khuôn mặt và trang phục

Nón vải rộng vành xám, khẩu trang trắng che mũi và miệng, chỉ lộ vùng mắt và một chút tóc đen ngắn dưới vành. Mắt oval nhỏ hơi tròn, có vẻ lo lắng. Áo chống nắng dài tay nâu be kéo kín cổ, găng xám, quần dài đen và giày vải đen kín gót.

## D. Đạo cụ

Một túi lớn, phồng mềm, bọc ni lông trắng đục nhiều lớp và buộc một nút trên đỉnh. Túi che phần lớn bụng. Dùng vài nếp bọc rộng, đọc được cách gói mà vẫn che kín đồ bên trong. Không lộ quai hộp cơm, hình dáng đồ vật hoặc chữ trên túi.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da vùng mắt, mắt, tóc | #C79478, #28252D, #333035 |
| Nón vải, găng | #79777A, #77777B |
| Khẩu trang | #F2F1ED |
| Áo chống nắng nâu be | #948374 |
| Quần, giày vải | #302F33, #2C2B30 |
| Ni lông trắng đục, mảng nếp | #EDEAE3, #D6D1C9 |

## F. Phạm vi

Một sheet ba góc toàn thân của cùng một tư thế. Giữ phong cách cel-shading phẳng, viền mảnh mềm, mắt tối giản và tay mitten của game. Chỉ có một túi, không thêm kính, trang sức, logo, chữ hoặc phụ kiện ngoài mô tả.


## Prompt vòng 01

# NPC_CO_HANH — PROMPT_01

Vòng 01 · Sheet ba góc cho Cô Hạnh, 45–52 tuổi, mặc bộ chống nắng kín và ôm túi bọc ni lông trắng đục trước bụng.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — bối cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC, Cô Hạnh (NPC_CO_HANH), a woman aged 45–52. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small solid dark oval eyes, mitten hands, small shoes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show approved turnaround presentation. Give Cô Hạnh her own short, softly rounded build, modest sun-protection clothes and two-handed bundle hold.

She is bringing food and supplies to her husband and child, who work away from home. Her covered face and protective grip make the player curious about the bundle. She is a worried, caring woman carrying something heavy. Convey this through the small visible eyes, slightly forward shoulders and careful hold.

MANDATORY RULES

R1. Draw exactly one character with the clothing and single wrapped bag specified below. Keep the same anatomical sides, items, colors and dimensions throughout.
R2. Show only small solid dark oval eyes in the opening between the brim and mask. The eyes are slightly round and attentive, with no brows, lashes, whites, separate pupils or facial marks. Cover the nose and mouth entirely with the mask.
R3. Use one plain low-crowned grey cloth sun hat with a wide, softly drooping brim. Keep the brim high enough for the eyes to remain readable wherever visible. Show short dark hair only as small simple shapes beneath the brim. Keep the same hat and mask placement across views.
R4. She holds the bundle snugly at belly height with both gloved hands. HER LEFT hand supports the lower-left side from beneath and HER RIGHT hand steadies the right side. In front view her supporting left hand is on the viewer's RIGHT. Preserve these positions and let the actual bundle hide parts of the grips.
R5. Use even flat fills with limited broad cel-shaded shapes. Give the plastic a few simple flattened folds, with no noisy wrinkles, glossy streaks, refraction or transparency. Keep the gloves, jacket and hat matte.
R6. Use one shared standing pose. Shoulders slope slightly and turn a little inward, torso leans forward a touch, elbows stay close and both feet are grounded. The bag rests against her abdomen. Keep the same weight distribution, bag angle and grip in every view.
R7. Keep the jacket, mask, hat, gloves, shoes and bundle free of labels, print, text and logos. Draw one opaque wrapping around the bundle, with one visible tied knot and no contents or handles showing through.
R8. Keep hands small and mitten-shaped inside the gloves. Use a single soft thumb shape where exposed. Draw no finger lines. In front and three-quarter view, keep the two grips separately readable where the pose exposes them. Hide the far grip in profile wherever the parcel blocks it.
R9. AGE AND BUILD. Cô Hạnh is 45–52 years old, softly rounded, with sloped shoulders, a broad midsection and an adult frame. Her crown beneath the hat is about one third of a reference head shorter than the girl in image 2 at the same world scale. Use clothing, build and posture to convey age within the game's simplified style.
R10. SYNC. Rotate the same woman in place. Lock crown and brim height, eye line, mask, shoulders, gloves, bag knot, bag base, trouser hems and shoe soles across the three views. Use one shared baseline and scale.
R11. Respect real occlusion. The brim, mask and opening rotate with her head. The bag and both arms rotate with her torso. Keep the knot attached to the same point. Do not move the far hand or turn the bundle independently to expose it.
R12. Check the feature mapping across all three views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hat, eyes and mask | Soft wide brim, two eyes where visible, far eye slightly narrowed, same fitted mask | Brim and mask in profile, one near eye, far features hidden | Same wide brim with two small eyes, white mask covering the lower face |
| Build and stance | Round torso, slightly forward shoulders, bundle close to belly | Modest forward lean and bag protrusion clearly visible | Low shoulders, compact stance and bundle centered over abdomen |
| Gloved hands | Near left hand supports the lower edge, far right hand steadies the side where exposed | Near left grip beneath the bag, far grip hidden where overlapped | Left support on viewer's right, right stabilizing grip on viewer's left |
| Wrapped bag | Opaque off-white wrapping, same top knot and a few broad folds | Same knot and bag depth, folds continue around visible side | Wide soft silhouette across belly, single knot on top, no contents visible |
| Clothing and shoes | High collar, long sleeves, dark straight legs and low shoes | Same layers and hems, near toe points left | Same closed collar, two gloved hands and two low dark shoes |

CHARACTER CARD

- Head and face. Warm skin #C79478 visible only around the eyes. Small softly rounded dark ovals #28252D. Short dark brown-black hair #333035, with one small lock shape under the brim where physically visible.
- Hat. Plain muted grey #79777A fabric hat, low rounded crown and a wide, relaxed brim that gently dips at the sides. Use a single broad shade under the brim. No bow, strap, emblem or trim.
- Mask. One plain off-white #F2F1ED cloth mask from just below the eyes to the chin, with a soft contour, one understated fold and short ear loops only where exposed. Keep the lower face fully covered.
- Sun jacket and gloves. Plain taupe #948374 lightweight long-sleeved sun jacket, zipped high to the base of the mask, with simple tapered sleeves. Grey matte gloves #77777B cover both hands and meet the sleeves with no exposed wrists. Keep the layer practical and subdued.
- Trousers and shoes. Plain straight black trousers #302F33 and small black canvas slip-ons #2C2B30 with closed heels and rounded toes. Use understated edges and almost no folds.
- Bundle. One large soft-sided bag wrapped in layered opaque off-white plastic #EDEAE3. Rounded boxy shape, slightly flattened at the bottom by the supporting hand, extending across most of her waist. Use two or three broad muted fold shapes #D6D1C9 that lead up to one tied knot on top. Keep the bundle completely closed. No interior silhouettes, protruding objects, separate exposed straps or visible food container.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 character sheet on an opaque light-grey #E8E8E8 background. Show three full-body views in this order with equal scale, clear margins and one baseline.

1. Three-quarter facing the viewer's LEFT. Show the front and left side, the near left grip, and as much of the far grip as the bundle naturally exposes.
2. Strict LEFT profile facing the viewer's LEFT. Show the near eye, profile of the mask and brim, short forward lean and bag depth. Keep the far grip hidden where the bag overlaps it.
3. Front facing the viewer. Show both eyes, the two distinct glove grips, the opaque bag centered against the belly and the one knot above it.

Use flat, even light. No captions, scenery, UI, floor markings or cast shadows. Before finishing, verify that the same worried middle-aged woman appears at one scale in all three views, the hat leaves the eyes readable, both hands plausibly bear the bundle, and the opaque wrapping conceals all contents.
```


## Prompt vòng 02

# NPC_CO_HANH — PROMPT_02

Vòng 02 · Thay mũ vải xám của Cô Hạnh bằng nón lá Việt Nam ở cả ba góc.

**Ảnh đính kèm.** `image(20261204-135618).png` — sheet vòng 01, ảnh duy nhất cần chỉnh.

```text
Edit the attached character sheet in place. Make exactly one design change in all three views: replace Cô Hạnh's existing grey cloth sun hat with a traditional Vietnamese nón lá. Use the supplied sheet as the source of truth for the character, pose, rendering and layout.

Draw a plain Vietnamese conical palm-leaf hat. Use one softly pointed apex and continuous, straight-to-gently-curved sides extending toward a single broad circular rim. The cone and rim form one continuous shape. Keep the scale practical for her head and close to the existing brim's width. Sit it naturally on her head with the front rim above her eyes, so both the eyes and white face mask remain as readable as in the input.

Use a muted natural straw beige with a slightly darker underside and a thin, soft warm-brown rim line. Add at most two faint curved rib lines where they help the surface read as a nón lá. Match the sheet's simple flat cel-shading and local outline weight. Omit loose straps, ribbons, decoration, lettering and realistic woven texture.

Show the same hat in the leftmost three-quarter view, middle left profile and rightmost front view. Turn it with her head and foreshorten the circular rim naturally. Keep the same cone height, rim width and fit in all three views.

Limit the edit to the old and new hat outlines and the tiny areas they reveal. Where the old hat extends beyond the new one, restore the adjoining background or existing hair as appropriate. Preserve the hair design, head proportions, eyes, face mask and ear loops, pose, jacket, gloves, bag and knot, trousers, shoes, colors, lighting, figure spacing and framing. Return the complete three-view sheet at the original 1536 × 1024 size.

Before finishing, verify that the same straw-colored Vietnamese nón lá reads clearly in all three views and that the hat replacement is the only visible change.
```


## Prompt vòng 03

# NPC_CO_HANH — PROMPT_03

Vòng 03 · Thu nhỏ nón lá khoảng 20% ở cả ba góc.

**Ảnh đính kèm.** `image(20261204-140055).png` — sheet vòng 02, ảnh duy nhất cần chỉnh.

```text
Edit the attached three-view character sheet in place. Make exactly one design change: reduce the size of Cô Hạnh's existing Vietnamese nón lá in each view. The image is the source of truth for the hat design, character and layout.

Scale the entire hat uniformly to about 80% of its current size. Reduce the brim diameter and cone height together by the same proportion. Keep the same conical silhouette, tip angle, rim shape, tilt, perspective, natural leaf color, underside tone and faint rib lines. In front view, the outer rim should sit slightly inside the character's full shoulder width.

Anchor the smaller hat where it rests on her head. Keep the front rim above the eyes so the eyes and white mask are as readable as in the input. Use the same scale reduction in the leftmost three-quarter, middle left-profile and rightmost front views. Keep the head itself at its original size and position.

Limit the edit to the old and new hat footprints and their immediate edges. Restore the original background or adjoining dark hair only where the smaller hat uncovers it. Preserve the character's face, hair design, mask and ear loops, pose, proportions, clothes, gloves, wrapped bag and knot, trousers, shoes, colors, shading, spacing and framing. Return the complete sheet at its original 1536 × 1024 size.

Before finishing, verify that all three hats are proportionally smaller and still match each other. Compare with the input to confirm that only the hat size and the areas it uncovers have changed.
```


## Prompt vòng 04

# NPC_CO_HANH — PROMPT_04

Vòng tinh chỉnh theo góp ý của team · Đổi áo khoác sang xám và thay nón lá bằng nón lưỡi trai đội thấp.

## Ảnh đính kèm

`image(20261205-023311).png` — sheet Cô Hạnh ba góc, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached Cô Hạnh three-view character sheet in place. Make exactly two design changes in all three views: recolor her existing jacket grey, and replace her conical hat with a low-worn baseball cap. Use the supplied sheet as the source of truth for everything else.

1. GREY JACKET. Recolor only the warm taupe jacket fabric to a muted neutral medium-dark grey (base near #626469). Adapt the existing shadows, highlights and outline to the new grey while keeping the same shading shapes and contrast. Preserve the jacket's exact cut, high collar, zipper and pull, seams, sleeves, cuffs, folds, hem and fit. Keep the jacket visually distinct from her darker trousers and gloves.

2. BASEBALL CAP. Replace the entire conical hat with one plain charcoal fabric baseball cap (base near #404247). Fit a compact rounded crown close to the existing head and use a short, gently curved visor pointing forward along her gaze. Lower the visor so its edge sits just above the existing eyes wherever they are visible. Give the visor a slight downward pitch without tilting the head. Paint a restrained, cool soft-edged shadow that reaches the tops of the visible eyes while their oval shapes remain readable. Together with the existing white mask, the low visor should leave a narrow strip of visible face. Make the first impression distinctly suspicious and guarded through that partial concealment and the subdued grey jacket. Keep her eyes, gaze, face shape, mask and pose exactly as in the source. Keep the cap plain and unbranded. Remove the old hat silhouette and restore only the background or existing dark hair newly exposed by the change.

Rotate the same cap with the head: show the foreshortened brim in the leftmost three-quarter view, its short forward projection in the center left profile, and the centered curve in the rightmost front view. Keep the crown fit, brim height and color consistent.

Limit the edit to the jacket fabric and the old and new hat footprints, including the immediate brim shade and any newly exposed hair or background. Preserve her head position, eyes, hairstyle, white mask, gloves, the tied off-white bundle, both hand grips, trousers, shoes, proportions, stances, outlines, background, spacing and framing. Return the full three-view sheet at the original 1536 × 1024 dimensions.

Before finishing, verify that the same grey jacket and low-worn charcoal cap appear in all three views, that the brim shade reaches the upper edge of the visible eyes, and that the face, bundle, pose and layout still match the input.
```


## Prompt vòng 05 (cuối, đã duyệt)

# NPC_CO_HANH — PROMPT_05

Vòng 05 · Thu nhỏ đồng đều đầu và nón lưỡi trai của Cô Hạnh.

## Ảnh đính kèm

`image(20261205-023908).png` — sheet Cô Hạnh vòng 04, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached Cô Hạnh three-view character sheet in place. Make one proportional adjustment in all three views: reduce her existing head and baseball cap together to about 92% of their current size.

Scale the head and cap as one unit by the same factor in both width and height. Include the hairstyle, ears, face, eyes, white mask and straps, cap crown, visor and brim shadow, so all their relative proportions and placements remain the same. Anchor the scale at the existing base of the head where it meets the high jacket collar. Keep the neck and collar in place and reconnect the smaller head cleanly at that same point. Preserve the same head angle and gaze in each view.

The cap must keep the same snug fit, crown shape, short curved visor, and low brim over the eyes. Preserve the existing narrow strip of visible face between the brim and the mask and the soft shadow at the eyes. The approved guarded expression should read the same at the smaller scale.

Apply the same reduction in the leftmost three-quarter view, middle strict left profile and rightmost front view. Limit cleanup to the old and new head-and-cap outlines and the immediate head-to-collar junction. Restore any newly exposed background to match its surroundings. Preserve the original body size, gray jacket and collar, gloves, tied bundle, hand positions, trousers, shoes, pose, spacing, ground line, colors and rendering. Return the full sheet at the original 1536 × 1024 dimensions.

Before finishing, verify that the head and cap are slightly smaller relative to the shoulders in all three views, remain correctly fitted to each other, and retain the same low-brim look.
```
