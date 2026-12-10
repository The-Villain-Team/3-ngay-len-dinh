# NPC_TAN_Sheet: bảng thiết kế Tân (NPC_TAN)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 03). Dùng làm ảnh tham chiếu cho dáng gọi điện đứng của Tân. Chưa làm sprite từng dáng. PROPOSED (mã màu do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_TAN_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..03.md` ở `fe-experiment\work\char_tan\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 7), thoại D1/D2/D3 của Tân. Hồ sơ không có file Investigate riêng cho Tân.
- **Ghi chú:** ảnh duyệt có mắt là hai nét ngang ngắn (mắt nheo), khác "oval nheo nhẹ" trong INPUT; user chấp nhận. Chỉ có dáng đứng gọi điện; chưa có dáng cho Ngày 2/3.

## Đầu vào user (INPUT)
# INPUT — Tân (NPC_TAN)

## A. Person and role

Tân is a 33–38-year-old office worker with a recurring cameo. He lectures someone over the phone about helping others on Day 1, refuses to help on Day 2, and comes forward as a witness on Day 3.

## B. Build and attitude

Tall and slim, about one third of a reference head taller than the standing girl at a common world scale. Narrow shoulders and a subtly self-important upright stance, with the head level. He reads as preachy, insincere, two-faced and casually rude. Convey that through the composed stance, the clipped way he holds the phone at his ear, and mildly narrowed oval eyes. Keep the neutral rounded REF chin with no change to its shape or tilt.

## C. Approved design

- Black hair combed neatly back, with close-cut sides and a visible forehead. The grooming reads through simple grouped shapes.
- Pressed white collared shirt, sleeves rolled to the elbows. Wine-red tie sitting slightly askew toward his right, ash-grey trousers, plain black belt and small black shoes.
- His LEFT hand holds a small dark phone against his LEFT ear. His RIGHT arm hangs naturally beside him, with a relaxed mitten hand. All three views turn the same pose around.
- No additional accessories. This sheet covers his standing phone-call pose.

## D. Investigation details

The dossier lists no dedicated investigation file for Tân. The phone belongs to his call animation.

## E. Working colors

| Element | Color |
|---|---|
| Hair | Soft Black #2A272C |
| Skin | Warm Beige #DCAD91 |
| Shirt | Soft White #F2EEE8 |
| Tie | Wine Red #80404C |
| Trousers | Ash Grey #66636A |
| Belt and shoes | Soft Black #2B292F |
| Phone | Charcoal #39363E |


## Prompt vòng 01

# NPC_TAN — PROMPT_01

Round 01 — Standing phone-call design. Approved age and build, original REF chin, swept-back black hair, white shirt with rolled sleeves, slightly askew wine-red tie, phone held to the left ear.

Attach the four references in this order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of Bao and Quan, shown ONLY so you can see the same drawing style and presentation.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, simplified limbs, tiny mitten hands and small shoes, adapted to the approved tall, slim adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a 33–38-year-old office worker with his own slim silhouette and one fixed standing phone-call pose. Keep the head level and retain the simple rounded REF chin and jaw contour. Do not copy the references' specific clothes, faces or hair. The sheet contains only the character and his phone.

MANDATORY RULES (follow them literally; if it is not described, leave it out):
R1. Draw exactly the items in the character card, in the listed colors and positions. Show only what the angle naturally reveals.
R2. Keep the same neutral, simple rounded chin and jaw shape as the REF style. Do not raise, thrust forward, enlarge, angularize or otherwise reshape the chin to suggest attitude. Keep the head level. The face has only small solid dark oval eyes, with no eyebrows, eyelashes, nose, mouth, blush, cheek marks or expression lines. The visible eyes may be subtly flatter than the REF ovals. Give the paired ovals a very slight downward cant at their inner ends, within the same tiny eye shape. Keep the gaze forward and composed.
R3. Hair is short and black, combed back in a smooth low silhouette, with a visible forehead and close-cut sides. Use a few broad flat shapes to suggest grooming. No glossy gel effects, spikes, tall quiff, realistic shaving texture or individual strands.
R4. His LEFT hand always holds one near-vertical charcoal phone at HIS LEFT ear, with its upper edge near ear level and its screen toward the ear. The phone and mitten grip can cover the near ear naturally, while leaving the visible eye and lower face readable. In front view the phone and raised arm are on the viewer's RIGHT. His RIGHT arm hangs beside the body. Never swap or mirror the two arms.
R5. Every color area is one clean, uniform flat fill with soft shape edges. No blotches, speckles, gradients, spots of glare, glossy surfaces, or hard sculptural shading.
R6. All three views show the identical office worker in one fixed phone-call pose. Same haircut, face, collar, sleeve rolls, tie, belt, trousers, shoes, phone, hands and proportions.
R7. No text, letters, numbers, logos, symbols, screen content or decorations anywhere. The phone is a plain pocket-sized shape.
R8. In the three-quarter view, the far RIGHT relaxed mitten hand must remain readable. Let it hang slightly clear of the right hip with only the natural separation needed to see its outline. Keep the arm lowered. Never point, gesture or raise the right hand.
R9. AGE AND ATTITUDE: he reads as an office worker aged 33–38 who feels entitled to lecture others, casually rude and insincere beneath a composed exterior. Express the impression through the tall narrow stance, slight upper-body self-importance, clipped phone hold, small eyes and neatly arranged hair. Keep the same stock REF facial anatomy and the same neutral chin throughout. Avoid theatrical anger or caricature.
R10. SYNC: rotate one figure at the same scale, holding precisely the same pose. Align the crown, eye line, chin, shoulder line, collar, tie tip, rolled cuffs, phone height, lowered wrist, trouser hems and shoe soles where visible. All three figures share one ground line and the same height.
R11. Follow real occlusion. A far elbow, hand or eye that is hidden by the turn stays hidden. Keep the phone against the left ear without rotating it separately to show the device. Foreshorten the knot, tie and phone consistently with the body and hand.
R12. SYNC CHECKLIST:

| Feature | Three-quarter left | Left profile | Front |
| --- | --- | --- | --- |
| Head and hair | Level head, same swept-back crown and narrow far side | Same forehead outline, swept-back crown and neutral REF chin contour | Level head, same chin and same hairline |
| Eyes and ears | Two tiny ovals, far oval narrower as needed, near ear partly obscured by phone | One tiny eye in the same vertical position, near ear partly obscured by phone | Two small ovals, left ear naturally partly hidden by phone |
| Left arm and phone | Near arm raised, same mitten grip and the same handset beside the ear | Near forearm and grip readable, phone beside the visible left ear, foreshortened as needed | Raised arm and phone on viewer's right |
| Right arm | Relaxed far hand readable below the rolled cuff | Far limb hidden where it aligns with the torso | Lowered arm and relaxed hand on viewer's left |
| Shirt and tie | White shirt and wine-red tie turned with the torso | Only real collar and tie edge wherever visible | Same white collar and rolls, tie blade drifting slightly to his right (viewer's left) |
| Trousers, belt, shoes | Same ash-grey legs and black belt; toes angled forward toward viewer's left | Same near leg, belt edge and low shoe with toe pointing left | Same belt and legs; low shoes with toes facing forward |

CHARACTER "TAN":
- Person: Vietnamese adult man, 33–38, office worker. He gives the impression of someone lecturing a caller with casual condescension. His stance is composed and a little self-important, with shoulders held neatly back and torso upright. Keep the head naturally level. No head tilt, chin pose or exaggerated facial anatomy.
- BUILD: slim and narrow-shouldered, about one third of a reference head taller than the standing girl at the same world scale. Modestly tall through the body and legs. Use the same soft neck, limbs and body proportions as the adult game style. Keep both feet planted and toe directions natural. No muscle or joint rendering.
- Face: Warm Beige #DCAD91. Keep the standard rounded game-style head and neutral chin contour. Use only small solid Ink #25222B oval eyes, with a subtle inner cant as described in R2. No other facial features.
- Hair: Soft Black #2A272C, neatly combed back off the forehead, short close-cut sides and tidy nape. Draw a single smooth main shape with one or two quiet flat accents. Keep the crown compact.
- Shirt and tie: pressed Soft White #F2EEE8 shirt tucked into the trousers, with a narrow collar and both sleeves rolled just to the elbows. One simple flat cuff shape per roll, visible wherever the angle allows. A Wine Red #80404C tie with a small plain knot sits slightly askew, with the blade drifting subtly toward HIS RIGHT. Solid color, no pin or pattern.
- Trousers and belt: plain straight Ash Grey #66636A trousers, soft long leg shapes and a belt in Soft Black #2B292F. A small tonal belt keeper may be represented as one understated shape. Minimal seams.
- Shoes: small Soft Black #2B292F dress shoes with softly rounded toes and a thin tonal sole edge only where needed. A low flat silhouette and no chunky platforms, separate planes, laces or shine. Toes follow each view of the existing stance.
- Phone and hands: one slim Charcoal #39363E rounded rectangle, held upright against HIS LEFT ear by the left mitten hand. Its screen faces inward and is dark and blank if any edge is visible. Show the back or edge according to the rotation. His right mitten hand hangs relaxed by his right side, with at most one soft crease. No fully separated fingers.
- AGE LOOK: a slim established adult with a tidy short cut, visible neck, pressed office shirt and deliberate posture, rendered with the same soft face and chin as the REF. Do not add wrinkles, stubble, a stern brow or a pronounced jaw.
- No other accessories. No glasses, lanyard, watch, bag, jacket, headset or hat.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A horizontal 3:2 character reference sheet, opaque plain light-grey background #E8E8E8. Draw the same character three times, full body, same scale, side by side, not overlapping. Align crowns and soles. The figure rotates as a whole while the left hand stays at the left ear and the right arm stays lowered.

1) Three-quarter view facing the viewer's LEFT.
2) Strict LEFT profile facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY:
- View 1: two eye ovals where visible, the right-hand silhouette relaxed by the far hip, and the left hand and phone beside the near ear. The phone must not cover either visible eye. Both shoes follow the direction of the turn.
- View 2: one eye, true near-side head and chin outline, the raised left forearm and phone at the left ear, and the near left shoe pointing left. The far right arm and shoe remain hidden wherever overlapped.
- View 3: two eye ovals, phone and raised left arm on viewer's RIGHT, lowered right arm on viewer's LEFT, tie slightly toward viewer's LEFT, and both shoe toes oriented forward.

No extra props, labels, arrows or swatches.

Before finishing, verify the level head and unmodified REF chin, office-worker age and slim build, the restrained condescending attitude, the compact swept-back hair, the white rolled-sleeve shirt and wine-red tie, the phone at the LEFT ear in every view, the lowered RIGHT arm, and the shared scale, alignment and occlusion in R12.
```


## Prompt vòng 02

# NPC_TAN — PROMPT_02

Round 02 — Refine only the eyes, hair, shirt and tie so Tân reads as smug, dismissive and casually disrespectful.

Attach the five images in this order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(7).png — round 01 Tân sheet and the only image to edit.

```text
Edit image 5 in place across all three views. Confine the changes to his eye ovals, hair, white shirt and wine-red tie, according to the instructions below. Preserve the original head tilt, chin, face contour, other facial areas, ears, skin, body proportions, arm and hand positions, phone, trousers, belt, shoes, view angles, background, baseline and rendering. The phone remains against his left ear and the right arm remains lowered. Use the existing image as the source of truth for all other details.

Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of Bao and Quan, shown ONLY so you can see the same drawing style and presentation.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, simplified limbs, tiny mitten hands and small shoes, adapted to the approved tall, slim adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a 33–38-year-old office worker with his own slim silhouette and one fixed standing phone-call pose. Keep the head level and retain the simple rounded REF chin and jaw contour. Do not copy the references' specific clothes, faces or hair. The sheet contains only the character and his phone.

MANDATORY RULES (follow them literally; if it is not described, leave it out):
R1. Draw exactly the items in the character card, in the listed colors and positions. Show only what the angle naturally reveals.
R2. Preserve the exact neutral chin, jaw contour and level head in image 5. Replace the tall open eye dots with small solid dark oval dots, distinctly flatter and a little wider, like a restrained half-lidded squint drawn as a single flat shape per eye. In front view shift both small ovals subtly together toward HIS RIGHT (viewer’s LEFT) within the same eye band to give a dismissive sidelong glance. Give each oval a very slight downward cant toward its inner end. In three-quarter view project that same glance naturally, with the far eye shorter. In left profile show only the one near eye, as a slightly flattened solid oval. Keep both ovals small and readable at sprite size. No eyelid lines, eyebrows, eyelashes, eye whites, pupils drawn separately, nose, mouth, blush or expression lines.
R3. Hair stays short, black and pushed back with close-cut sides and a visible forehead. Replace the high, evenly shaped, polished sweep with a lower, slightly uneven swept-back shape. Shape the crown as one compressed dominant clump and one smaller flattened clump, with a slight offset at the existing part. Use at most one muted flat accent. No polished shine bands, spikes, stray strands, tall quiff or shaving texture.
R4. His LEFT hand always holds one near-vertical charcoal phone at HIS LEFT ear, with its upper edge near ear level and its screen toward the ear. The phone and mitten grip can cover the near ear naturally, while leaving the visible eye and lower face readable. In front view the phone and raised arm are on the viewer's RIGHT. His RIGHT arm hangs beside the body. Never swap or mirror the two arms.
R5. Every color area is one clean, uniform flat fill with soft shape edges. No blotches, speckles, gradients, spots of glare, glossy surfaces, or hard sculptural shading.
R6. All three views show the identical office worker in one fixed phone-call pose. Same haircut, face, collar, sleeve rolls, tie, belt, trousers, shoes, phone, hands and proportions.
R7. No text, letters, numbers, logos, symbols, screen content or decorations anywhere. The phone is a plain pocket-sized shape.
R8. In the three-quarter view, the far RIGHT relaxed mitten hand must remain readable. Let it hang slightly clear of the right hip with only the natural separation needed to see its outline. Keep the arm lowered. Never point, gesture or raise the right hand.
R9. AGE AND ATTITUDE: preserve the same 33–38-year-old office worker and original stance. His dismissive side-eye, slightly disorderly swept-back hair and carelessly worn office shirt and tie should read as smug and casually rude, like someone lecturing on the phone who assumes he is always right. Keep the expression understated and avoid theatrical anger or caricature. Do not change the head pose, chin or any facial feature other than the eye ovals.
R10. SYNC: rotate one figure at the same scale, holding precisely the same pose. Align the crown, eye line, chin, shoulder line, collar, tie tip, rolled cuffs, phone height, lowered wrist, trouser hems and shoe soles where visible. All three figures share one ground line and the same height.
R11. Follow real occlusion. A far elbow, hand or eye that is hidden by the turn stays hidden. Keep the phone against the left ear without rotating it separately to show the device. Foreshorten the knot, tie and phone consistently with the body and hand.
R12. SYNC CHECKLIST:

| Feature | Three-quarter left | Left profile | Front |
| --- | --- | --- | --- |
| Head and hair | Original head and chin, lower uneven swept-back clumps turned with the head | Same low swept-back shapes in profile; original level head and neutral chin | Same low silhouette with the same asymmetry and visible forehead |
| Eyes and ears | Same flattened eye ovals and sidelong gaze, far oval foreshortened; existing ear occlusion | One flattened solid oval, same ear and phone as before | Two slightly narrowed ovals with a subtle shared glance toward his right; existing ears unchanged |
| Left arm and phone | Near arm raised, same mitten grip and the same handset beside the ear | Near forearm and grip readable, phone beside the visible left ear, foreshortened as needed | Raised arm and phone on viewer's right |
| Right arm | Relaxed far hand readable below the rolled cuff | Far limb hidden where it aligns with the torso | Lowered arm and relaxed hand on viewer's left |
| Shirt and tie | Same slightly rumpled white shirt with uneven cuff folds and lowered crooked wine-red knot | Same loosened collar and knot turned in profile, visible cuff and folds only where exposed | One collar point sitting a little higher, top button undone, knot below collar center, tie drifting to his right (viewer's left), and mismatched cuff folds |
| Trousers, belt, shoes | Same ash-grey legs and black belt; toes angled forward toward viewer's left | Same near leg, belt edge and low shoe with toe pointing left | Same belt and legs; low shoes with toes facing forward |

CHARACTER "TAN":
- Person: Vietnamese adult man, 33–38, office worker. He gives the impression of someone lecturing a caller with casual condescension. His stance is composed and a little self-important, with shoulders held neatly back and torso upright. Keep the head naturally level. No head tilt, chin pose or exaggerated facial anatomy.
- BUILD: slim and narrow-shouldered, about one third of a reference head taller than the standing girl at the same world scale. Modestly tall through the body and legs. Use the same soft neck, limbs and body proportions as the adult game style. Keep both feet planted and toe directions natural. No muscle or joint rendering.
- Face: match the existing skin, chin, jaw, ears, and head contour in image 5. Alter only the two visible Ink #25222B eye ovals, small and distinctly flattened, with the subtle side glance and mild cant in R2. No added facial features.
- Hair: Soft Black #2A272C, still combed back off the forehead, short at the sides and nape. Make the existing sweep lower and mildly uneven, using two broad compressed shapes and one quiet flat accent at most. Keep the part on its existing side. The silhouette should look hurriedly pushed back.
- Shirt and tie: keep the Soft White #F2EEE8 tucked-in office shirt and use a slightly duller tone only for two or three broad, soft fabric creases near the waist and the raised elbow. Show the collar top button undone, with one collar point slightly higher. Keep both sleeves rolled near the elbows and the existing arm pose. Make the right roll slightly looser and lower along the forearm than the left, using clean flat cuff shapes. Keep the Wine Red #80404C tie. Drop and cant the knot a little below the open collar, make its knot visibly crooked and let the blade drift toward HIS RIGHT with a slight twist, still ending around its original height. Preserve the plain cloth, muted palette and simple construction.
- Trousers and belt: plain straight Ash Grey #66636A trousers, soft long leg shapes and a belt in Soft Black #2B292F. A small tonal belt keeper may be represented as one understated shape. Minimal seams.
- Shoes: small Soft Black #2B292F dress shoes with softly rounded toes and a thin tonal sole edge only where needed. A low flat silhouette and no chunky platforms, separate planes, laces or shine. Toes follow each view of the existing stance.
- Phone and hands: one slim Charcoal #39363E rounded rectangle, held upright against HIS LEFT ear by the left mitten hand. Its screen faces inward and is dark and blank if any edge is visible. Show the back or edge according to the rotation. His right mitten hand hangs relaxed by his right side, with at most one soft crease. No fully separated fingers.
- AGE LOOK: preserve the same adult proportions and deliberate posture. Let the narrow glance, low uneven sweep and loose collar and tie convey attitude. Keep the REF chin and the existing level head. No wrinkles, stubble or extra facial lines.
- No other accessories. No glasses, lanyard, watch, bag, jacket, headset or hat.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A horizontal 3:2 character reference sheet, opaque plain light-grey background #E8E8E8. Draw the same character three times, full body, same scale, side by side, not overlapping. Align crowns and soles. The figure rotates as a whole while the left hand stays at the left ear and the right arm stays lowered.

1) Three-quarter view facing the viewer's LEFT.
2) Strict LEFT profile facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY:
- View 1: two eye ovals where visible, the right-hand silhouette relaxed by the far hip, and the left hand and phone beside the near ear. The phone must not cover either visible eye. Both shoes follow the direction of the turn.
- View 2: one eye, true near-side head and chin outline, the raised left forearm and phone at the left ear, and the near left shoe pointing left. The far right arm and shoe remain hidden wherever overlapped.
- View 3: two eye ovals, phone and raised left arm on viewer's RIGHT, lowered right arm on viewer's LEFT, tie slightly toward viewer's LEFT, and both shoe toes oriented forward.

No extra props, labels, arrows or swatches.

Before finishing, compare with image 5 and verify that only the eyes, hair, shirt and tie have changed. Check for small flattened eyes with a dismissive side glance, a low uneven swept-back silhouette, slightly asymmetric white cuffs and collar, and a visibly loose, crooked wine-red tie. Keep the chin, head pose, body, phone, hands, trousers, belt, shoes, background and layout exactly as in the edit target. Rotate the same details consistently through all three views.
```


## Prompt vòng 03 (cuối, đã duyệt)

# NPC_TAN — PROMPT_03

Round 03 — Restore the mitten-hand thumb cues and add a minimal rear phone camera.

Attach the five images in this order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(10).png — approved round 02 Tân sheet and the only image to edit.

```text
Edit image 5 in place across all three views. Make exactly two local corrections: restore the small thumb contour and crease on every visible hand, and add one tiny rear camera lens to the existing phone where its back is visible. Preserve the approved eyes, hair, face and chin, white shirt, wine-red tie, trousers, belt, shoes, skin colors, arm angles, wrist positions, phone silhouette and tilt, background, baseline, composition and rendering. Keep the same left-hand grip against the left ear and the lowered right arm. Modify only the small visible hand areas and the rear-camera area. The original character brief below is context; image 5 is the final authority for all other details.

Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of Bao and Quan, shown ONLY so you can see the same drawing style and presentation.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, simplified limbs, tiny mitten hands and small shoes, adapted to the approved tall, slim adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a 33–38-year-old office worker with his own slim silhouette and one fixed standing phone-call pose. Keep the head level and retain the simple rounded REF chin and jaw contour. Do not copy the references' specific clothes, faces or hair. The sheet contains only the character and his phone.

MANDATORY RULES (follow them literally; if it is not described, leave it out):
R1. Draw exactly the items in the character card, in the listed colors and positions. Show only what the angle naturally reveals.
R2. Preserve the exact neutral chin, jaw contour and level head in image 5. Replace the tall open eye dots with small solid dark oval dots, distinctly flatter and a little wider, like a restrained half-lidded squint drawn as a single flat shape per eye. In front view shift both small ovals subtly together toward HIS RIGHT (viewer’s LEFT) within the same eye band to give a dismissive sidelong glance. Give each oval a very slight downward cant toward its inner end. In three-quarter view project that same glance naturally, with the far eye shorter. In left profile show only the one near eye, as a slightly flattened solid oval. Keep both ovals small and readable at sprite size. No eyelid lines, eyebrows, eyelashes, eye whites, pupils drawn separately, nose, mouth, blush or expression lines.
R3. Hair stays short, black and pushed back with close-cut sides and a visible forehead. Replace the high, evenly shaped, polished sweep with a lower, slightly uneven swept-back shape. Shape the crown as one compressed dominant clump and one smaller flattened clump, with a slight offset at the existing part. Use at most one muted flat accent. No polished shine bands, spikes, stray strands, tall quiff or shaving texture.
R4. His LEFT hand always holds one near-vertical charcoal phone at HIS LEFT ear, with its upper edge near ear level and its screen toward the ear. The phone and mitten grip can cover the near ear naturally, while leaving the visible eye and lower face readable. In front view the phone and raised arm are on the viewer's RIGHT. His RIGHT arm hangs beside the body. Never swap or mirror the two arms.
R5. Every color area is one clean, uniform flat fill with soft shape edges. No blotches, speckles, gradients, spots of glare, glossy surfaces, or hard sculptural shading.
R6. All three views show the identical office worker in one fixed phone-call pose. Same haircut, face, collar, sleeve rolls, tie, belt, trousers, shoes, phone, hands and proportions.
R7. No text, letters, numbers, logos, symbols or screen content. Keep the phone plain except for one small flat dark rear camera lens near its top corner. No camera island, ring, extra lens or flash.
R8. Preserve each wrist position and existing mitten-hand scale. Every exposed hand must read as a hand: use one subtle rounded thumb lobe in its outline where the thumb is exposed and one short curved crease to separate the thumb from the palm or folded fingers. Use the same soft thin line weight as the skin outline in the approved sheet, slightly darker than the local skin fill. No finger segments, nail lines, or extra creases. The right hand hangs in exactly its existing position. Only draw the thumbs and creases where the corresponding hand is visible.
R9. AGE AND ATTITUDE: preserve the same 33–38-year-old office worker and original stance. His dismissive side-eye, slightly disorderly swept-back hair and carelessly worn office shirt and tie should read as smug and casually rude, like someone lecturing on the phone who assumes he is always right. Keep the expression understated and avoid theatrical anger or caricature. Do not change the head pose, chin or any facial feature other than the eye ovals.
R10. SYNC: rotate one figure at the same scale, holding precisely the same pose. Align the crown, eye line, chin, shoulder line, collar, tie tip, rolled cuffs, phone height, lowered wrist, trouser hems and shoe soles where visible. All three figures share one ground line and the same height.
R11. Follow real occlusion. A far elbow, hand or eye that is hidden by the turn stays hidden. Keep the phone against the left ear without rotating it separately to show the device. Foreshorten the knot, tie and phone consistently with the body and hand.
R12. SYNC CHECKLIST:

| Feature | Three-quarter left | Left profile | Front |
| --- | --- | --- | --- |
| Head and hair | Original head and chin, lower uneven swept-back clumps turned with the head | Same low swept-back shapes in profile; original level head and neutral chin | Same low silhouette with the same asymmetry and visible forehead |
| Eyes and ears | Same flattened eye ovals and sidelong gaze, far oval foreshortened; existing ear occlusion | One flattened solid oval, same ear and phone as before | Two slightly narrowed ovals with a subtle shared glance toward his right; existing ears unchanged |
| Left arm and phone | Same grip by the left ear, with a single short thumb crease and the tiny lens where that rear corner is visible | Same raised near hand with its single visible thumb crease and the same lens naturally foreshortened if exposed | Same raised hand on viewer's right, thumb crease and rear lens drawn only on their visible surfaces |
| Right arm | Same lowered hand below the rolled cuff, with a subtly rounded thumb and one short crease | Far limb stays hidden where it aligns with the torso | Same lowered hand on viewer's left, with a small thumb lobe along the inside edge and one short crease |
| Shirt and tie | Same slightly rumpled white shirt with uneven cuff folds and lowered crooked wine-red knot | Same loosened collar and knot turned in profile, visible cuff and folds only where exposed | One collar point sitting a little higher, top button undone, knot below collar center, tie drifting to his right (viewer's left), and mismatched cuff folds |
| Trousers, belt, shoes | Same ash-grey legs and black belt; toes angled forward toward viewer's left | Same near leg, belt edge and low shoe with toe pointing left | Same belt and legs; low shoes with toes facing forward |

CHARACTER "TAN":
- Person: Vietnamese adult man, 33–38, office worker. He gives the impression of someone lecturing a caller with casual condescension. His stance is composed and a little self-important, with shoulders held neatly back and torso upright. Keep the head naturally level. No head tilt, chin pose or exaggerated facial anatomy.
- BUILD: slim and narrow-shouldered, about one third of a reference head taller than the standing girl at the same world scale. Modestly tall through the body and legs. Use the same soft neck, limbs and body proportions as the adult game style. Keep both feet planted and toe directions natural. No muscle or joint rendering.
- Face: match the existing skin, chin, jaw, ears, and head contour in image 5. Alter only the two visible Ink #25222B eye ovals, small and distinctly flattened, with the subtle side glance and mild cant in R2. No added facial features.
- Hair: Soft Black #2A272C, still combed back off the forehead, short at the sides and nape. Make the existing sweep lower and mildly uneven, using two broad compressed shapes and one quiet flat accent at most. Keep the part on its existing side. The silhouette should look hurriedly pushed back.
- Shirt and tie: keep the Soft White #F2EEE8 tucked-in office shirt and use a slightly duller tone only for two or three broad, soft fabric creases near the waist and the raised elbow. Show the collar top button undone, with one collar point slightly higher. Keep both sleeves rolled near the elbows and the existing arm pose. Make the right roll slightly looser and lower along the forearm than the left, using clean flat cuff shapes. Keep the Wine Red #80404C tie. Drop and cant the knot a little below the open collar, make its knot visibly crooked and let the blade drift toward HIS RIGHT with a slight twist, still ending around its original height. Preserve the plain cloth, muted palette and simple construction.
- Trousers and belt: plain straight Ash Grey #66636A trousers, soft long leg shapes and a belt in Soft Black #2B292F. A small tonal belt keeper may be represented as one understated shape. Minimal seams.
- Shoes: small Soft Black #2B292F dress shoes with softly rounded toes and a thin tonal sole edge only where needed. A low flat silhouette and no chunky platforms, separate planes, laces or shine. Toes follow each view of the existing stance.
- Phone: retain the exact existing Charcoal #39363E phone, silhouette, ear contact, grip and angle. The screen stays inward and blank. Place a single tiny flat near-black circular lens #26242B near the top-left corner when looking straight at the upright back. Make it clearly readable against the phone back and small enough for this flat style. The camera follows the rear surface as it rotates, appears only when the corner is truly exposed, and never wraps onto the side or screen.
- Hands: keep the same small mitten hands, wrist positions and soft skin fills. On the LEFT hand, use one small curved line at the thumb base to indicate its grip around the phone edge. Make only the smallest local outline correction needed for a rounded thumb where it is exposed. The phone edge stays in place and the remaining fingers stay one simple mass. On the lowered RIGHT hand, in the front and three-quarter views, add a very small rounded thumb lobe at the inward-facing edge and one short curved line into the palm. Make it read as a relaxed hand attached to the same wrist. Keep the far right hand hidden in the left profile wherever it was hidden in image 5. No extra finger outlines, realistic anatomy, gestures, or enlargement.
- AGE LOOK: preserve the same adult proportions and deliberate posture. Let the narrow glance, low uneven sweep and loose collar and tie convey attitude. Keep the REF chin and the existing level head. No wrinkles, stubble or extra facial lines.
- No other accessories. No glasses, lanyard, watch, bag, jacket, headset or hat.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A horizontal 3:2 character reference sheet, opaque plain light-grey background #E8E8E8. Draw the same character three times, full body, same scale, side by side, not overlapping. Align crowns and soles. The figure rotates as a whole while the left hand stays at the left ear and the right arm stays lowered.

1) Three-quarter view facing the viewer's LEFT.
2) Strict LEFT profile facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY:
- View 1: two eye ovals where visible, the right-hand silhouette relaxed by the far hip, and the left hand and phone beside the near ear. The phone must not cover either visible eye. Both shoes follow the direction of the turn.
- View 2: one eye, true near-side head and chin outline, the raised left forearm and phone at the left ear, and the near left shoe pointing left. The far right arm and shoe remain hidden wherever overlapped.
- View 3: two eye ovals, phone and raised left arm on viewer's RIGHT, lowered right arm on viewer's LEFT, tie slightly toward viewer's LEFT, and both shoe toes oriented forward.

No extra props, labels, arrows or swatches.

Before finishing, compare against image 5. Check that each exposed mitten hand has one readable thumb crease and the original wrist and grip, and that the phone has one small rear lens at the same physical corner wherever visible. Everything outside those local hand and rear-camera areas must match image 5.
```
