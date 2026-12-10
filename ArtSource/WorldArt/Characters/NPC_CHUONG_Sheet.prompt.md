# NPC_CHUONG_Sheet: bảng thiết kế Chương (NPC_CHUONG)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 02). Dùng làm ảnh tham chiếu cho dáng của Chương. Chưa làm sprite từng dáng. PROPOSED (mã màu, dây đeo xanh navy, bên thẻ do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CHUONG_Sheet.png` (bản `GPT_02.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md`, `PROMPT_02.md` ở `fe-experiment\work\char_chuong\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 4), Investigate CHUONG_UNIFORM / CHUONG_BADGE, thoại D1 của Chương.
- **Quyết định user (2026-12-04):** tuổi 42–48, thẻ trống (mã LC-07 và logo để cho màn cận cảnh điều tra), áo xanh trời nhạt + quần navy, đầu trần.
- **Vòng 02:** sửa dây đeo vòng qua cả hai bên cổ, thẻ giữa ngực; đơn giản hóa giày, mũi giày theo hướng dáng.

## Đầu vào user (INPUT)
# INPUT — Chương (NPC_CHUONG)

## A. Person and role

Chương is a 42–48-year-old man working as a metro station employee. The character documents describe him as tall, broad, tan-skinned and in uniform. He appears in Car 1 on Day 1. The GDD uses “anh,” while the in-game dialogue uses “chú.” The approved age follows the dialogue.

## B. First impression and build

Calm, approachable, upright and responsible. About one head taller than the standing girl in Character_REF at the same world scale. Broad, level shoulders, a full chest, a trim midsection and long limbs. Neutral upright stance with arms lowered. His silhouette is tall and straight with broad shoulders and close-cropped hair, distinct from Bao's athletic spikes, Quan's cat-ear hood and the worker's broad, shorter figure in a hard hat.

## C. Visible design

- Hair and head: short black hair close to the head, a neat side part, a little grey at both temples, ears visible, bareheaded.
- Skin and face: tan skin, slightly long face with a softly squared jaw, small solid dark oval eyes with a calm forward gaze. Render with the simple face, small mitten hands and soft flat shading of Character_REF.
- Uniform: neatly tucked short-sleeved light sky-blue collared shirt, navy straight-leg trousers, plain black belt and small black shoes.
- ID card: small upright ivory rectangle on a thin lanyard, resting on Chương's upper LEFT chest (the viewer's RIGHT in the front view). The entire card face is blank.

## D. Investigation details

CHUONG_UNIFORM and CHUONG_BADGE are the two investigation details. The card has the same visual emphasis as the uniform details. Show its face from the front and three-quarter angles, and its natural edge in left profile where visible. The code LC-07 and metro logo belong to the separate close-up investigation view.

## E. Color translation for the prompt

| Approved description | Prompt color |
|---|---|
| Xanh trời nhạt | Light Sky Blue #9FC3E0 |
| Xanh than | Navy #29364C |
| Đen (thắt lưng, giày) | Soft Black #2C2B32 |
| Trắng ngà (thẻ) | Muted Ivory #E8DFD0 |
| Da ngăm | Warm Tan #BB8B6A |
| Tóc đen, mai hơi bạc | Soft Black #2B2830, Ash Grey #85818A |

Working color choices include a muted navy lanyard (#45556D) and a black belt with a matching dark keeper. Carry forward the approved uniform palette when designing Khang's imitation.

## F. Exclusions

No hat, glasses, facial hair, wrinkle lines, eyebrows, police or security gear, extra accessories, lettering, digits, logos or icons. Preserve the simple adult proportions of the game style.

User decisions, 2026-12-04 — age 42–48, blank card, light sky-blue and navy uniform, bare head.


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


## Prompt vòng 02 (cuối, đã duyệt)
# NPC_CHUONG — PROMPT_02

Round 02 — User feedback: route the lanyard around both sides of the neck and center the card. Simplify the shoes and align the toes with each pose.

Attach these five images in this exact order.

1. REF(3).png — full train scene and game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character-style and scale reference.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation reference.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation reference.
5. image(1).png — Chuong’s round 01 result, the image to edit.

```text
Edit attached image 5 in place. Use it as the source of truth for the existing character, pose, proportions, colors, outlines, background and layout. Make exactly two edits in all three views: reroute the lanyard naturally around both sides of the neck with the card centered on the chest, and simplify the shoes with toes oriented to match the pose. Preserve all other details, including the collar shape and trouser hems. Restore the original shirt fill and placket wherever exposed by moving the old strap and card. Use the original drawing brief below as context for these two edits only.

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
R4. The lanyard is a continuous loop that passes behind the neck and comes forward along BOTH sides of the neck at the collar opening. The two front lengths hang in a natural V and meet at the top center of the small upright blank card, directly over the shirt placket at the existing height. The loop sits around the neck with neither length routed over a shoulder. In left profile show the card only at its natural thin edge where visible.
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
| Lanyard | Two branches emerge from their respective sides of the neck where visible and converge on the chest centerline in perspective | Near branch follows the neck and chest contour, far branch hidden where occluded | One branch from each side of the collar opening, forming a centered V over the placket |
| Blank ivory card | Upright blank face foreshortened on the chest centerline | Only its true thin edge where visible along the chest contour | Full blank face at the same height, centered over the placket |
| Arms and hands | Both hands fully readable with the same mitten shape and one crease each | Near arm and one mitten hand with the same crease | Both arms lowered, same hand shape and one crease each |
| Belt, trousers and shoes | Same belt height, plain dark keeper, straight navy legs and two small black shoes with toes angled forward toward the viewer’s LEFT | Same belt at waist, near leg and one simple side silhouette with the toe pointing LEFT, far leg and shoe hidden by alignment | Same belt and dark keeper, both straight legs and both small shoes with toes facing the viewer |
| Finish | Same local colors and soft outline | Same local colors and soft outline | Same local colors and soft outline |

CHARACTER "CHUONG" (keep this design exactly the same in every image):
- Person: man, 42–48, a metro station employee. VIBE: upright, calm, approachable, responsible, and trustworthy. Show this through his unforced upright posture, steady gaze and tidy uniform. No scowl, swagger, stiff parade pose, actor-like glamour or realistic detail.
- BUILD: tall and broad, about one head taller than the standing girl in image 2 at the same world scale. Level broad shoulders, full chest, a straight boxy upper torso and a trim waist and belly. Long, simply shaped arms and legs, a firm neck, small hands and small shoes. Keep the short, rounded shape language of the reference and build height through his torso and limbs. Stand evenly on both feet, head level, arms hanging naturally beside the hips, with just enough separation to show the far hand in view 1.
- Face: Warm Tan #BB8B6A skin, slightly long face with a softly squared jaw and smooth cheeks. Only small solid dark ovals in Soft Ink #25232C, upright to slightly rounded and spaced naturally at mid-face, with a calm forward gaze. In the front view the eyes are symmetric at the same height. In view 1 the eyes shift toward the viewer's LEFT with the turn and the far eye is slightly narrower. In profile only one eye is seen, near the front edge of the face, at the same height. Two small simple ears, each visible only from the appropriate angle. No other facial marks or features.
- Hair: Soft Black #2B2830, cropped short and close to the head. One shallow side part originates on HIS LEFT (viewer's RIGHT in the front view), with the short top mass swept gently toward HIS RIGHT, staying close to the crown. Short sides above the ears and a close-cut nape. Exactly one small Ash Grey #85818A patch at each temple, integrated into the hair silhouette. Keep the hairline above the eyes, both ears uncovered, and the silhouette low and smooth. No spikes, tall quiff, stray strands, drawn part line, hair shine or headwear.
- Uniform shirt: Light Sky Blue #9FC3E0, a neat short-sleeved collared station uniform shirt, fitted at the shoulders and tucked all the way into the trousers. Two simple flat collar tips, a subtle narrow front placket in the same color family, short sleeves ending above the elbows, and a clean straight tuck line at the waist. No drawn pockets, epaulettes, patches, chest decorations or conspicuous buttons. Use only the minimal construction lines needed to read the shirt.
- Lanyard and staff card: a single thin flat Muted Navy #45556D lanyard around the neck, visually subtle. The loop passes behind the neck and a thin length comes forward from each side of the neck at the collar opening. The two lengths lie naturally over the shirt and meet in a V centered on the shirt placket. The single small upright rectangular Muted Ivory #E8DFD0 card hangs from that point, resting flat at the center of the chest directly over the placket at its original height. Both branches are visible in front view and foreshorten naturally as the torso turns. It has softly rounded corners, a thin local-color contour and one perfectly blank fill across the entire face. Keep the card subdued, with the same level of detail and visual emphasis as the shirt's collar and placket. No text, numbers, marks, symbols, picture, color blocks, visible fastener or sleeve.
- Trousers and belt: straight-leg Navy #29364C uniform trousers from the waist to the tops of the shoes. One simple leg separation and plain hems, with almost no folds. A narrow horizontal Soft Black #2C2B32 belt at the tucked shirt waist, with a small same-color rectangular keeper at the center front, without shiny hardware.
- Shoes: small, low-profile plain black uniform shoes in Soft Black #2C2B32. Draw each as one soft, flat silhouette with a gently rounded toe and a simple flat base. If a sole edge is visible, use only a thin, subtle Dark Sole #24232B line. Use just enough shape to read as shoes at sprite size. No chunky sole, boxy heel, separate top or side planes, seams, visible laces, glossy shine or added hardware. Keep each heel under its existing trouser leg and each shoe on the original baseline. In three-quarter view both toes follow the stance forward, angled toward the viewer’s LEFT. In left profile the visible toe points straight LEFT. In front view both toes point forward toward the viewer and the shape is foreshortened.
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
- View 1: show the left temple and left ear, two eyes with the far one slightly narrower, both sides of the collar as visible, the front of the tucked shirt, the visible lanyard branches converging from the two sides of the neck and the foreshortened blank card at the chest centerline, both hands fully visible per R8, belt, both trouser legs and both simple shoe shapes with toes angled toward the viewer’s LEFT. Hide his right ear and far cheek.
- View 2: show one eye, his left ear and left grey temple, the profile of the short hair, the near collar tip and near sleeve, his left arm and mitten hand, the visible near branch of the strap, the centered card's natural thin edge where it clears the chest contour, the side of the belt, the near trouser leg and the simple left shoe in profile with the toe pointing LEFT. Hide the right eye, ear, arm and hand. Keep far leg and shoe behind the near leg and shoe in the aligned neutral stance. No front-facing card rectangle or belt keeper in profile.
- View 3: show both eyes, ears and grey temples, both collar tips, both sleeve hems, both hands, both lanyard branches forming a centered V and the full blank card face over the placket, the belt and its small center keeper, both trouser legs and both simple shoes with toes facing the viewer.

No props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) Chương reads as a calm middle-aged metro employee, with a tall, broad, upright silhouette distinct from the reference characters; (b) the hair is close-cropped, side-parted and bareheaded, with two small grey temple shapes that appear only where visible; (c) the eyes are small solid dark ovals and the face has no other marks; (d) the uniform is light sky blue and navy, neatly tucked, with the plain black belt and shoes; (e) the lanyard passes around both sides of the neck and converges at the entirely blank card centered over the shirt placket, with the same visual emphasis as the uniform details; (f) the right hand is completely visible in view 1; (g) face, hands, outline and flat uniform color areas match the reference rendering; (h) all figures share one height, scale and baseline; (i) each view hides naturally occluded details as listed; (j) the opaque plain light-grey canvas contains only the three figures; (k) every item of R12 holds; (l) the shoes are simple, low, flat shapes, each toe follows the pose and each sole stays on the existing baseline.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```
