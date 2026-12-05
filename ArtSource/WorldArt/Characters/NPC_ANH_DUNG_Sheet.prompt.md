# NPC_ANH_DUNG_Sheet: bảng thiết kế Anh Dũng (NPC_ANH_DUNG)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (vòng 04). Dùng làm ảnh tham chiếu cho dáng đứng của Anh Dũng (bố bé Bi). Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu cặp, vệt lấm do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_ANH_DUNG_Sheet.png` (bản `GPT_04.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `NPC_ANH_DUNG_INPUT.md`, `NPC_ANH_DUNG_PROMPT_01..04.md` ở `fe-experiment\work\char_anhdung\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Anh Dũng), thoại D3. ID `NPC_ANH_DUNG` khớp `NpcIds.cs`. Bố của Bé Bi, chồng Chị Xuân; huy hiệu mặt trời do Bi tặng là manh mối nối với bức tranh của Bi.
- **Thiết kế duyệt:** nam ~40–45, dáng vừa bụng hơi mềm, vai chùng, lưng hơi khom; tóc đen ngắn hơi rối, bạc thái dương; sơ mi xanh xám mở cúc trên cùng xắn tay, quần tây xám than, giày đen cũ, có vài vệt lấm nhẹ; huy hiệu mặt trời nhỏ (tâm vàng cam, tám tia) ở ngực PHẢI (bên trái người xem ở chính diện), tay PHẢI chạm mép dưới; tay TRÁI xách cặp công sở xám đen có quai ngắn, khóa kéo và góc sờn.
- **Lệch so với INPUT (quyết định của user ở vòng 02–04):** vòng 02 cặp to hơn và thêm vệt lấm; vòng 03–04 bỏ **thẻ hành lý** (trông như thẻ giá) thay bằng **đầu kéo khóa thông thường**, con trượt đặt đúng trên đường khóa. Bản duyệt không còn thẻ hành lý.
- **Lưu ý:** huy hiệu khớp mẫu mặt trời trong tranh của Bé Bi (`NPC_BE_BI_Sheet`); ở góc nghiêng trái huy hiệu bị che (ngực phải quay ra xa), đúng thực tế. Tám tia khó đếm ở cỡ nhỏ, cần ảnh cận cảnh điều tra riêng.

## Đầu vào user (INPUT)
# INPUT — Anh Dũng (NPC_ANH_DUNG)

## A. Nhân vật

Anh Dũng là bố của Bé Bi, khoảng 40–45 tuổi. Anh thường xa nhà vì công việc. Trên tàu anh có vẻ mệt mỏi, hay nhìn ra cửa sổ và chạm vào huy hiệu mặt trời Bi tặng.

## B. Tỷ lệ và tư thế

Dáng người vừa, bụng hơi mềm, vai chùng, lưng hơi khom và đầu hơi cúi. Cao hơn cô gái trong Character_REF khoảng một phần năm chiều cao đầu của cô, tính ở cùng thang đo. Đứng trên hai chân, tay phải chạm nhẹ từ dưới mép huy hiệu, tay trái duỗi và xách cặp thấp bên đùi trái. Vẻ trầm và mệt thể hiện qua dáng và mắt.

## C. Tóc, mặt và trang phục

Tóc đen ngắn, ôm đầu, hơi rối, chân tóc lùi nhẹ ở hai bên trán, điểm bạc ở thái dương. Mắt oval đen nhỏ, hơi dẹt. Sơ mi xanh xám trơn, mở cúc trên cùng, tay áo xắn đồng đều đến ngay dưới khuỷu. Quần tây xám than, giày đen hơi cũ.

## D. Đạo cụ và manh mối

- Một huy hiệu nhỏ hình mặt trời, tâm tròn vàng cam và tám tia ngắn, ghim ở ngực **phải của Anh Dũng**. Ở góc chính diện, huy hiệu nằm bên trái người xem. Tay phải chạm nhẹ mép dưới, để lộ mặt huy hiệu.
- Một cặp công sở vải xám đen, thân chữ nhật bo nhẹ, quai ngắn, góc hơi sờn, một khóa kéo và một thẻ hành lý nhỏ để trống. Cặp đủ chỗ cho tài liệu và một bộ đồ thay, gợi thói quen đi làm xa. Tay trái luôn xách cùng một cặp.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt | #D39B7D, #28252D |
| Tóc, bạc thái dương | #302B30, #8B8583 |
| Sơ mi xanh xám | #697C8B |
| Quần xám than, giày đen | #3E4148, #302D30 |
| Cặp xám đen, thẻ hành lý | #42444A, #8E8580 |
| Tâm mặt trời, tám tia | #F2B942, #D78C39 |

## F. Phạm vi

Một sheet ngang 3:2, ba góc toàn thân của riêng Anh Dũng, cùng thang đo và đường nền. Thứ tự từ trái qua phải là góc ¾ hướng trái, nghiêng hẳn hướng trái và chính diện. Ba góc dùng cùng tư thế và thiết kế, với che khuất tự nhiên khi xoay.


## Prompt vòng 01

# NPC_CHUONG — PROMPT_01

Round 01 — Initial design sheet from the approved character input of 2026-12-04.

Attach these four images in this exact order.

1. REF(3).png — full train scene and game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character-style and scale reference.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation reference.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation reference.

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see the same drawing style and presentation. Chuong has his own build, hair, clothes and expression as described below.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, head size vs shoulders, simplified limbs, tiny mitten hands and small shoes, within the specified adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a middle-aged metro station employee, age 42–48, drawn in the same flat style and with the same head and hand style as the girl, with his OWN tall, broad, upright build described in the card. Keep the simplified game proportions. Do not make him look younger, more realistic, more stylized or more chibi than the references.
Do not copy their faces, hair, clothes or colors. Do not draw the train, train interior, background scenery, other characters or game UI.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. Leave plain smooth forehead skin between the hairline and the eyes.
R3. Hair is only the shapes described in the card: short, neat and close to the head, with one side part and one muted grey shape at each temple. The hairline sits clearly above both eyes and both brows are absent. The hair leaves the ears uncovered.
R4. The small ID card sits upright and flat against the front surface of his upper LEFT chest (viewer’s RIGHT in the front view). It hangs from the same thin neck lanyard in each view and turns with the torso. The face is entirely blank. In the left profile the card is seen only at its natural thin edge where visible.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character: same haircut and grey temples, same face, same shirt, same card and lanyard, same belt, same trousers, same shoes, same proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere. The ID card face is one plain ivory fill with no writing, markings, portrait, picture, logo, blocks or stripes.
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer’s left side of the image) must be fully visible and readable as a hand, exactly like his left hand: the same mitten-hand shape, the same size, and the same soft crease line that separates the fingers from the palm, NOT hidden by the shirt, the torso or the trousers. His right arm hangs slightly apart from the body so that the whole right hand shows beside the hip, with a small gap of background visible between hand and torso. This changes only the visibility of the far hand. Do not redesign the hand style.
R9. AGE AND LOOK: Chuong must read at first glance as a calm, approachable, middle-aged metro station employee of 42–48. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same hair, grey temples, shirt, lanyard, ID card, belt, trousers, shoes, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: crown, eyes, ears, shoulders, collar, card top and bottom where visible, elbows, waist, wrists, trouser hems and shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would be visible from that side is drawn. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body, or turned away from the viewer) must stay hidden or be seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST: use this table to check the same fixed design in every view. Rotation changes visibility only.

| Same feature | View 1 — three-quarter left | View 2 — left profile | View 3 — front |
| --- | --- | --- | --- |
| Hair and temples | Same close-cropped side-parted silhouette, left temple grey patch visible | Same low crown and part where visible, one left temple grey patch | Same part rooted on his LEFT, with one small grey patch at each temple |
| Eyes and ears | Two dark ovals shifted toward the direction of the turn, far eye slightly narrower, only left ear | One dark oval near the front edge of the face, only left ear | Two equal dark ovals symmetrically spaced, both ears |
| Shirt and body | Same collar, short sleeves and tucked waist on the same broad upright torso | Collar in profile, near sleeve, same chest depth, upright back and tucked waist | Both collar tips, level broad shoulders, both sleeve hems, same fitted waist |
| Lanyard | Same thin muted navy strap draped toward the upper left chest, only visible sections | Near strap section follows neck and shirt contour, far section hidden | Same strap around neck, front ends converge at the top of the card on his left |
| Blank ivory card | Same upright card face foreshortened on upper LEFT chest | Only its true thin edge where visible along the upper chest contour | Full blank face at the same height, on viewer's RIGHT |
| Arms and hands | Both hands fully readable with the same mitten shape and one crease each | Near arm and one mitten hand with the same crease | Both arms lowered, same hand shape and one crease each |
| Belt, trousers and shoes | Same belt height, plain dark keeper, straight navy legs and small black shoes | Same belt at waist, near leg and shoe, far leg and shoe hidden by alignment | Same belt and dark keeper, both straight legs and both small shoes |
| Finish | Same local colors and soft outline | Same local colors and soft outline | Same local colors and soft outline |

CHARACTER "CHUONG" (keep this design exactly the same in every image):
- Person: man, 42–48, a metro station employee. VIBE: upright, calm, approachable, responsible, and trustworthy. Show this through his unforced upright posture, steady gaze and tidy uniform. No scowl, swagger, stiff parade pose, actor-like glamour or realistic detail.
- BUILD: tall and broad, about one head taller than the standing girl in image 2 at the same world scale. Level broad shoulders, full chest, a straight boxy upper torso and a trim waist and belly. Long, simply shaped arms and legs, a firm neck, small hands and small shoes. Keep the short, rounded shape language of the reference and build height through his torso and limbs. Stand evenly on both feet, head level, arms hanging naturally beside the hips, with just enough separation to show the far hand in view 1.
- Face: Warm Tan #BB8B6A skin, slightly long face with a softly squared jaw and smooth cheeks. Only small solid dark ovals in Soft Ink #25232C, upright to slightly rounded and spaced naturally at mid-face, with a calm forward gaze. In the front view the eyes are symmetric at the same height. In view 1 the eyes shift toward the viewer's LEFT with the turn and the far eye is slightly narrower. In profile only one eye is seen, near the front edge of the face, at the same height. Two small simple ears, each visible only from the appropriate angle. No other facial marks or features.
- Hair: Soft Black #2B2830, cropped short and close to the head. One shallow side part originates on HIS LEFT (viewer's RIGHT in the front view), with the short top mass swept gently toward HIS RIGHT, staying close to the crown. Short sides above the ears and a close-cut nape. Exactly one small Ash Grey #85818A patch at each temple, integrated into the hair silhouette. Keep the hairline above the eyes, both ears uncovered, and the silhouette low and smooth. No spikes, tall quiff, stray strands, drawn part line, hair shine or headwear.
- Uniform shirt: Light Sky Blue #9FC3E0, a neat short-sleeved collared station uniform shirt, fitted at the shoulders and tucked all the way into the trousers. Two simple flat collar tips, a subtle narrow front placket in the same color family, short sleeves ending above the elbows, and a clean straight tuck line at the waist. No drawn pockets, epaulettes, patches, chest decorations or conspicuous buttons. Use only the minimal construction lines needed to read the shirt.
- Lanyard and staff card: a single thin flat Muted Navy #45556D lanyard around the neck, visually subtle. Its front hangs a little toward HIS LEFT, ending high on the chest at a single small upright rectangular Muted Ivory #E8DFD0 card. The card lies flat against the front of HIS upper LEFT chest, just off the center placket toward the left shoulder, below the collar tips and well above the belt. In the front view it sits on the viewer's RIGHT. It has softly rounded corners, a thin local-color contour and one perfectly blank fill across the entire face. Keep the card subdued, with the same level of detail and visual emphasis as the shirt's collar and placket. No text, numbers, marks, symbols, picture, color blocks, visible fastener or sleeve.
- Trousers and belt: straight-leg Navy #29364C uniform trousers from the waist to the tops of the shoes. One simple leg separation and plain hems, with almost no folds. A narrow horizontal Soft Black #2C2B32 belt at the tucked shirt waist, with a small same-color rectangular keeper at the center front, without shiny hardware.
- Shoes: small, rounded, plain black uniform shoes in Soft Black #2C2B32, with a subtle Dark Sole #24232B band. No visible laces, glossy shine or added hardware.
- Hands: the same small rounded mitten hands as in image 2, Warm Tan #BB8B6A, each with one soft crease. No separate fingers or realistic anatomy. Both fully visible in the three-quarter view as required by R8.
- AGE LOOK (middle-aged working adult, 42–48): a slightly longer face with a softly squared jaw, small dark oval eyes, a firm visible neck, level broad shoulders and a full upper torso. His neatly cropped hair and muted grey temples give the age cue. Keep his long legs and upright posture in the simple proportions of image 2. Preserve the same calm, approachable read from all angles. No wrinkles, facial hair or sculpted anatomy.
- No other accessories. No hat, glasses, jewelry, gloves, bag, police or security insignia, baton, radio or handcuffs.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Chuong on an opaque, plain flat light-grey background #E8E8E8, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping. Align the soles on one baseline and the crowns at one height. Keep both feet grounded, arms hanging and head level.
1) Three-quarter view facing the viewer's LEFT.
2) Pure LEFT side view facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: show the left temple and left ear, two eyes with the far one slightly narrower, both sides of the collar as visible, the front of the tucked shirt, the visible lanyard and foreshortened blank card on HIS upper LEFT chest, both hands fully visible per R8, belt, both trouser legs and both shoes. Hide his right ear and far cheek.
- View 2: show one eye, his left ear and left grey temple, the profile of the short hair, the near collar tip and near sleeve, his left arm and mitten hand, the visible section of the strap, the card's true thin edge where it clears the chest contour, the side of the belt, the near trouser leg and left shoe. Hide the right eye, ear, arm and hand. Keep far leg and shoe behind the near leg and shoe in the aligned neutral stance. No front-facing card rectangle or belt keeper in profile.
- View 3: show both eyes, ears and grey temples, both collar tips, both sleeve hems, both hands, the lanyard and full blank card face on the viewer's RIGHT, the belt and its small center keeper, both trouser legs and shoes.

No props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) Chương reads as a calm middle-aged metro employee, with a tall, broad, upright silhouette distinct from the reference characters; (b) the hair is close-cropped, side-parted and bareheaded, with two small grey temple shapes that appear only where visible; (c) the eyes are small solid dark ovals and the face has no other marks; (d) the uniform is light sky blue and navy, neatly tucked, with the plain black belt and shoes; (e) the small card is entirely blank, sits on HIS upper LEFT chest and is no more visually prominent than the uniform details; (f) the right hand is completely visible in view 1; (g) face, hands, outline and flat uniform color areas match the reference rendering; (h) all figures share one height, scale and baseline; (i) each view hides naturally occluded details as listed; (j) the opaque plain light-grey canvas contains only the three figures; (k) every item of R12 holds.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```


## Prompt vòng 02

# NPC_ANH_DUNG — PROMPT_02

Vòng 02 · Chỉnh cặp to vừa phải để ra dáng cặp đi làm, thêm vài vệt lấm nhẹ lên quần áo.

## Ảnh đính kèm

`image(20261205-012621).png` — sheet Anh Dũng vòng 01, ảnh duy nhất dùng để chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Anh Dũng in place. Make exactly two local changes in all three views: make his existing work bag a little larger and more like a document briefcase, and add a few faint smudges to his clothes. Use the attached sheet as the source of truth for the approved design.

1. WORK BAG. Keep the same dark graphite bag in his anatomical LEFT hand, with the same grip and handle position. In the front view the bag stays on the viewer's right. Widen the bag body by about 25% and increase its height by about 5–10%, measured without the handle. Give the case a more horizontal, softly rectangular silhouette and a slightly straighter top and base so it looks like it can carry A4 documents. Preserve the same rounded corners, matte material, zipper, blank hanging tag and existing light wear at the lower corners. Keep it beside the thigh, with the bottom near knee level. Show the broader front panel in the front and three-quarter views. In strict profile, show only the narrow side of the same bag, with a subtle increase in depth. Keep the case compact enough for daily commuting.

2. LIGHT CLOTHING SMUDGES. Add three small, low-contrast cloth smudges: one on the outer edge of the anatomically LEFT rolled cuff, one low on the LEFT side of the shirt just above the hem, and one faint mark on the outer front of the LEFT trouser knee. Use muted tones close to the existing fabric colors and simple, irregular shapes with soft edges in the sheet's flat cel-shaded style. Make each mark look like light everyday dirt from travel. Keep the marks small and sparse, with the same placement on the same garment surfaces through the rotation. Show each mark only where the fabric surface is visible. Leave the area around the sun badge clear.

Limit the edit to the old and new bag footprints and the three small clothing areas. Preserve Anh Dũng's head, face, hair, body, proportions, standing pose, hands, the sun badge pinned to his right chest, garment cuts and base colors, buttons, folds, shoes, outlines, lighting, background, spacing and shared baseline. Return the full three-view sheet at 1536 × 1024.

Before finishing, check that the bag reads as a modestly larger work briefcase in the same left-hand grip, the smudges are subtle on the clothes, and all other details match the attached sheet.
```


## Prompt vòng 03

# NPC_ANH_DUNG — PROMPT_03

Vòng 03 · Thay chi tiết trông như thẻ giá trên cặp bằng đầu kéo khóa thông thường.

## Ảnh đính kèm

`image(20261205-013220).png` — sheet Anh Dũng vòng 02, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Anh Dũng in place. Make one local correction in all three views: replace the dangling rectangular tag and its loop with a standard zipper slider and a small metal pull tab on the existing work bag.

Remove the tag and its entire thin loop. Restore the original graphite fabric and any existing seam or zipper track where the tag and loop covered them. Place one small muted gunmetal slider directly on the existing upper zipper track. Attach a short, narrow rounded pull tab directly to the slider. Let it rest close against the top seam and keep its length roughly one third of the removed tag's height. Render the hardware with the same understated flat shading as the rest of the bag. No string, hanging label, price tag, lettering or extra zipper hardware.

Keep the slider in the same physical spot along the zipper in every view. Show it only where that spot is visible, with natural foreshortening or occlusion in the middle profile. The handle stays exactly as shown in the input.

Limit the edit to the tag and loop footprints and the immediate area of the zipper slider. Preserve the approved bag size, shape, color, zipper path, worn corners, position and left-hand grip. Preserve Anh Dũng's appearance, pose, sun pin, outfit, existing clothing smudges, and the sheet's style, background, layout and original 1536 × 1024 dimensions. Return the complete three-view sheet.

Before finishing, confirm that the tag and loop are gone in all three views and that the new pull tab is visibly attached to a slider on the original zipper track wherever visible.
```


## Prompt vòng 04 (cuối, đã duyệt)

# NPC_ANH_DUNG — PROMPT_04

Vòng 04 · Đặt con trượt ngay trên đường khóa kéo hiện có và bỏ sợi dây nối.

## Ảnh đính kèm

`image(20261205-013624).png` — sheet Anh Dũng vòng 03, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached Anh Dũng three-view character sheet in place. Make one local correction to the existing briefcase zipper hardware. Seat the slider directly on the existing zipper track and remove the cord connecting the two.

Erase the entire thin cord and any leftover attachment marks. Restore the bag fabric or zipper track beneath the cord, matching the surrounding shapes and colors. At the spot where the cord meets the upper zipper track, place the small metal slider body centered on and overlapping the track. Align the body with the local direction of the track, so the track meets the slider at its ends. There must be no gap between the slider body and the track.

Keep the current short muted metal pull tab. Its base meets the slider body directly at the built-in hinge, and the tab rests flat beside the track. The track, slider body and pull tab should read as a single compact zipper assembly. No string, loop, strap, chain or separate extender between any of these parts.

Apply the correction in the three-quarter and front views. Keep the hardware at the same physical point on the same bag through the turn. In the middle strict profile, keep it hidden wherever the position is already occluded in the input.

Limit the edit to the cord and the tiny area needed to seat the slider and attach the pull. Preserve the rest of the original zipper path, bag shape and size, bag handle, worn corners, left-hand grip and all other details of the character, clothing, existing smudges, sun badge, poses, background and layout. Return the full sheet at the original 1536 × 1024 size.

Before finishing, confirm that the slider sits on the track itself, that the pull tab joins it directly, and that no cord remains.
```
