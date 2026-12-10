# NPC_KHANH_GIRLFRIEND_Sheet: bảng thiết kế Bạn gái Khánh (NPC_KHANH_GIRLFRIEND)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 03). Dùng làm ảnh tham chiếu cho dáng đứng của Bạn gái Khánh. Chưa làm sprite từng dáng. PROVISIONAL/PROPOSED (tên làm việc, mã màu, bên túi/điện thoại do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..03.md` ở `fe-experiment\work\char_khanhgf\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 6), thoại D1 của Bạn gái Khánh.
- **Lệch dữ liệu:** hồ sơ cũ ghi 2 con gấu trên móc khóa; thiết kế này dùng 1 gấu + 1 hamster (user quyết). Nếu Investigate/dữ liệu còn ghi 2 gấu thì cần đồng bộ.
- **Chưa đo:** chiều cao so với Khánh (đầu cô thấp hơn đỉnh đầu Khánh khoảng 0.70 chiều cao đầu của anh) chưa đo bằng số trên ảnh.

## Đầu vào user (INPUT)
# INPUT — Bạn gái Khánh (NPC_KHANH_GIRLFRIEND)

Status: PROVISIONAL — approved for the first design pass. Working name: Bạn gái Khánh.

## A. Person and role

A young adult woman, 22–24, about to study abroad. She feels torn about ending the relationship and keeps opening and closing her chat. The standing sheet captures a quiet moment of hesitation over her phone.

## B. Build, height and attitude

Slightly slender with narrow, gently drawn-in shoulders and a small downward head inclination. At the same world scale and on the same ground line, her crown is about 0.70 of Khánh's own head height below his crown in his approved standing sheet. Measure Khánh's head from crown to chin. Keep the adult proportions and simple shapes of Character_REF. Her two small oval eyes and slightly turned-in posture convey quiet sadness and thoughtfulness.

## C. Design

- Black shoulder-length hair with a side part, softly curved ends and one side tucked behind an ear. The left tuck is the working choice for turnarounds.
- Light sage-grey cardigan, cream T-shirt, beige midi skirt and small ivory canvas shoes.
- Small cream shoulder bag on her LEFT shoulder against the left hip. Her LEFT hand loosely holds the strap. One keyring carries one small brown bear and one small pale-yellow hamster. The bear has round ears and a compact body. The hamster has smaller ears and round cheeks.
- Dark phone in her RIGHT hand at chest height, portrait orientation, with a blank screen facing her. Her face remains readable. One tiny rear camera dot is visible only if the back corner faces the viewer.

## D. Investigation details

The eye pose, phone and bag carry the investigation details. The older dossier lists two bears. The design for this pass specifies one bear and one hamster. Show each charm clearly in the front and three-quarter turns and respect normal occlusion in profile.

## E. Working palette

| Element | Color |
|---|---|
| Hair | Soft Black #272631 |
| Skin | Warm Peach #E7B69D |
| Cardigan | Sage Grey #9BA89A |
| T-shirt | Cream #F3EBDD |
| Skirt | Light Beige #D9C6AE |
| Shoes and bag | Ivory #EEE4D4 |
| Bear charm | Soft Brown #A87D5D |
| Hamster charm | Pale Yellow #EED58F |
| Phone | Charcoal #35343E |


## Prompt vòng 01

# NPC_KHANH_GIRLFRIEND — PROMPT_01

Round 01 — Provisional design pass for Bạn gái Khánh.

Attach the five images in this order.

1. REF(3).png — full train scene and overall art direction.
2. Character_REF(3).png — primary character proportion, face, hand and rendering reference.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, for rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, for rendering and presentation.
5. The approved Khánh three-view sheet — comparison for world scale and height only.

```text
Image 1 shows the game's full art direction. Image 2 is the main reference for character proportions, small oval eyes, soft outlines, mitten hands and small shoes. Images 3 and 4 show the approved rendering and sheet presentation. Use image 5 only to establish the age-appropriate world scale and the height difference relative to Khanh. Show only the female character in the final sheet.

Draw the same flat soft cel-shaded game style as image 2. Use simple rounded body and limb shapes, small solid dark oval eyes, soft local-color outlines, a few flat color shapes in the hair, tiny hands and simple low shoes. She is a 22–24-year-old adult with a slightly slender silhouette, longer adult limb proportions, narrow shoulders and a compact adult head in the REF style. Keep her stature shorter through the scale and build, without enlarging the head or shortening the legs into child proportions.

MANDATORY RULES (follow literally; omit any feature not described):
R1. Draw exactly the character, garments and props listed below. Maintain the listed anatomical sides throughout all three views.
R2. Draw only two small solid dark oval eyes from the front. Let their gaze read as lowered toward the phone, with a subtly downcast placement and a gentle tilt in the ovals. In left profile show only one oval. No eyebrows, eyelashes, detailed pupils, nose, mouth, tears, blush or extra marks.
R3. The hair is BLACK, shoulder-length, side-parted, with softly curved ends and one side tucked behind HER LEFT ear. Use the same tuck side and hair length in every view. Keep the face and her left shoulder hardware readable where physically visible.
R4. Her RIGHT hand alone holds the phone upright near the lower chest with the blank screen toward her. The bag strap goes over HER LEFT shoulder and the bag rests against HER LEFT hip. Her left hand lightly holds the strap. In front view the phone sits on viewer's LEFT and the bag on viewer's RIGHT. Do not mirror, switch or duplicate the props.
R5. Use uniform flat fills with softened boundaries and thin contours slightly darker than the local fill. Use only a few broad flat color shapes for form. No realistic texture, strong shine, gradients or hard sculptural shading.
R6. All three views depict the same adult, the same standing pose, and the same garment, hair and prop design. Keep shoulders slightly drawn in, head gently inclined toward her phone, and feet planted without changing the pose between views.
R7. No letters, numbers, branding, screen content or printed garment graphics. The two animal silhouettes are the only bag charms.
R8. Keep the small hands readable. Use one rounded thumb contour and one short soft crease wherever the thumb is visible, while keeping the fingers one simple mitten mass. Place the right phone hand a little forward, so the existing grip is readable in front and three-quarter views. Let the left hand sit naturally on the strap, without hiding the bag charms.
R9. HEIGHT AND ATTITUDE: compare the crown heights on a shared ground line and at the same world scale as image 5. Her crown is lower than Khanh's by about 0.70 times HIS crown-to-chin head height. Preserve that gap; do not scale her up to fill the canvas or portray her as a child. Show quiet sadness and hesitation through the lowered gaze, gently drawn-in shoulders and careful hold on the phone.
R10. SYNC: rotate one figure as a whole. Align the crown, eyes, neck, shoulder strap, phone, bag, charm attachment, skirt hem and shoes wherever visible. All three figures have the same height and scale and are aligned on one baseline. Do not add a height chart, guide marks or Khanh to the output.
R11. Respect natural occlusion. The phone may become an edge or disappear behind the near forms in left profile. Show the same bag and keyring from their actual angle. Do not shift the phone, rotate the charms independently, or move the bag to reveal hidden details.
R12. Use this consistency table before finishing.

| Feature | View 1: three-quarter left | View 2: strict left profile | View 3: front |
| --- | --- | --- | --- |
| Eyes and hair | Near left ear visible at the tuck, two small eye ovals where visible, far oval narrower | One small eye, left ear and tucked side, shoulder-length silhouette | Two eyes aimed down, same side part and left tuck on viewer's right |
| Phone and hands | Right phone grip readable in front of the torso where exposed, left hand on strap | Near left hand on strap, far right hand and phone only where naturally exposed | Phone in right hand on viewer's left, left hand on strap on viewer's right |
| Bag and charms | Same near left-hip bag and two readable charms where exposed | Same near-side bag, ring and charms foreshortened or partly overlapped naturally | Bag on viewer's right, one ring with one brown bear and one pale-yellow hamster |
| Outfit and shoes | Same cardigan, cream tee and beige midi skirt; low shoes point forward into the left-facing turn | Same layers and skirt hem; near toe points left | Same clean layers and hem, both low shoes point toward the viewer |

CHARACTER CARD:
- Age and build: woman, 22–24. Slightly slender adult, with narrow shoulders, a soft neck and simple long adult legs in the REF style. Modestly inclined head and slightly drawn-in shoulders. Knees relaxed and feet resting naturally on the same ground plane.
- Face: Warm Peach #E7B69D. Use only small solid Ink #27232D ovals in a soft, plainly drawn face. Suggest her quiet mood by gaze and posture, with no extra facial anatomy.
- Hair: Soft Black #272631, shoulder-length, with a discreet side part and a soft outward bend at the ends. Tuck her left side behind the left ear. Hair may use one quiet broad shade shape, with no shiny streaks, stray strands, clip or tie.
- Clothing: light Sage Grey #9BA89A cardigan with a simple open front and straight lightweight sleeves above her hands, over a plain Cream #F3EBDD tee. Light Beige #D9C6AE midi skirt with a soft modest A-line shape, hem around mid-calf, almost no drawn folds. Small Ivory #EEE4D4 canvas shoes with rounded toes and softly flat profiles. Keep the torsos and limbs simplified and pose-consistent.
- Bag: one small Ivory #EEE4D4 shoulder bag with a slim matching strap over HER LEFT shoulder. The bag rests against her left hip. Keep it a single soft rounded shape with minimal seams. The left hand lightly grasps the strap above the bag; keep the fingers as a simple mitten hold.
- Keyring: attach one subtle small ring at the exposed outer strap anchor on the left bag. Hang exactly TWO small charms from the same ring with short separate loops. One is a Soft Brown #A87D5D bear with round ears and a compact, rounded body. The other is a Pale Yellow #EED58F hamster with smaller ears, a lower plump shape, and wide round cheeks. Keep both distinguishable at sprite scale using silhouette and color; no detailed faces, fur, lettering or additional accessories. Position the two so their silhouettes read independently in the front and three-quarter views while remaining physically attached to the one ring.
- Phone: one small Charcoal #35343E rectangle with softly rounded corners, held in her right hand at the lower chest, screen tilted toward her and kept blank. If the rear top corner is visible, use one tiny flat dark camera dot, with no flash, camera island or branding.
- No glasses, hair clips, jewellery, suitcase, bags beyond the single left shoulder bag, or extra props.

TASK: one horizontal 3:2 reference sheet on an opaque, plain flat light-grey #E8E8E8 background. Three full-body, non-overlapping figures, same measured size on one baseline and with adequate margins.

1) Three-quarter view facing viewer's LEFT.
2) Strict LEFT profile facing viewer's LEFT.
3) Front facing the viewer.

Use flat, even, soft light, with no cast shadow, ground shadow, rim light or reflections. Add no labels, arrows, swatches or scenery.

Before finishing, confirm the same adult silhouette in all three views, the target 0.70-Khanh-head height gap at a shared world scale, black shoulder-length hair, sole phone in HER RIGHT hand, cream bag on HER LEFT shoulder, exactly one brown bear and one pale-yellow hamster on its keyring, and natural visibility of eyes, hands and props.
```


## Prompt vòng 02

# NPC_KHANH_GIRLFRIEND — PROMPT_02

Round 02 — Eye-only correction for the existing sheet. Keep the approved design and poses.

Attach the six images in this order.

1. REF(3).png — full train scene and overall art direction.
2. Character_REF(3).png — primary character proportion, face, hand and rendering reference.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, for rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, for rendering and presentation.
5. The approved Khánh three-view sheet — comparison for world scale and height only.
6. image(8).png — the existing sheet and the only image to edit.

```text
Edit image 6 in place. Modify only the small eye areas in all three views. Remove the old eye marks cleanly and restore the local skin fill only where needed to redraw the eyes. Image 6 is the source of truth for every pixel outside those areas: retain the face shape, head tilt, nose-free and mouth-free rendering, hair, ears, pose, body scale, clothes, skin tone and shading, both hands, phone and camera, bag, both charms, background and framing. Do not redraw the sheet or move a pose to improve the gaze.

Image 1 shows the game's full art direction. Image 2 is the main reference for character proportions, small oval eyes, soft outlines, mitten hands and small shoes. Images 3 and 4 show the approved rendering and sheet presentation. Use image 5 only to establish the age-appropriate world scale and the height difference relative to Khanh. Show only the female character in the final sheet.

Draw the same flat soft cel-shaded game style as image 2. Use simple rounded body and limb shapes, small solid dark oval eyes, soft local-color outlines, a few flat color shapes in the hair, tiny hands and simple low shoes. She is a 22–24-year-old adult with a slightly slender silhouette, longer adult limb proportions, narrow shoulders and a compact adult head in the REF style. Keep her stature shorter through the scale and build, without enlarging the head or shortening the legs into child proportions.

MANDATORY RULES (follow literally; omit any feature not described):
R1. Draw exactly the character, garments and props listed below. Maintain the listed anatomical sides throughout all three views.
R2. Use only small, solid Ink #27232D eyes as soft rounded ovals. Use the two front eyes in image 6 as the size reference. Round the ovals just slightly for a kind, gentle expression and keep the same small adult eye scale. Give them nearly upright axes with only the subtle inclination that follows the existing head angle. Use placement and the existing tilt of the face for a soft gaze toward the phone. View 1 is the priority: place the two centers on the same projected eye line across the turned face, let the far eye be slightly narrower but close in apparent height to the near eye, and keep both comfortably within the face. Reduce the oversized, sharply slanted near eye and avoid a tiny pinched far eye. In view 2 use exactly one compact oval matched to the other views, with natural profile placement. In view 3 use two matched eyes at the same height with even spacing. No brows, eyelashes, irises, eye whites, pupils drawn separately, highlights, tears, blush, nose, mouth or expression lines.
R3. The hair is BLACK, shoulder-length, side-parted, with softly curved ends and one side tucked behind HER LEFT ear. Use the same tuck side and hair length in every view. Keep the face and her left shoulder hardware readable where physically visible.
R4. Her RIGHT hand alone holds the phone upright near the lower chest with the blank screen toward her. The bag strap goes over HER LEFT shoulder and the bag rests against HER LEFT hip. Her left hand lightly holds the strap. In front view the phone sits on viewer's LEFT and the bag on viewer's RIGHT. Do not mirror, switch or duplicate the props.
R5. Use uniform flat fills with softened boundaries and thin contours slightly darker than the local fill. Use only a few broad flat color shapes for form. No realistic texture, strong shine, gradients or hard sculptural shading.
R6. All three views depict the same adult, the same standing pose, and the same garment, hair and prop design. Keep shoulders slightly drawn in, head gently inclined toward her phone, and feet planted without changing the pose between views.
R7. No letters, numbers, branding, screen content or printed garment graphics. The two animal silhouettes are the only bag charms.
R8. Keep the small hands readable. Use one rounded thumb contour and one short soft crease wherever the thumb is visible, while keeping the fingers one simple mitten mass. Place the right phone hand a little forward, so the existing grip is readable in front and three-quarter views. Let the left hand sit naturally on the strap, without hiding the bag charms.
R9. HEIGHT AND ATTITUDE: compare the crown heights on a shared ground line and at the same world scale as image 5. Her crown is lower than Khanh's by about 0.70 times HIS crown-to-chin head height. Preserve that gap; do not scale her up to fill the canvas or portray her as a child. Show quiet sadness and hesitation through the lowered gaze, gently drawn-in shoulders and careful hold on the phone.
R10. SYNC: rotate one figure as a whole. Align the crown, eyes, neck, shoulder strap, phone, bag, charm attachment, skirt hem and shoes wherever visible. All three figures have the same height and scale and are aligned on one baseline. Do not add a height chart, guide marks or Khanh to the output.
R11. Respect natural occlusion. The phone may become an edge or disappear behind the near forms in left profile. Show the same bag and keyring from their actual angle. Do not shift the phone, rotate the charms independently, or move the bag to reveal hidden details.
R12. Use this consistency table before finishing.

| Feature | View 1: three-quarter left | View 2: strict left profile | View 3: front |
| --- | --- | --- | --- |
| Eyes and hair | Keep existing hair and near ear. Two small rounded ovals on one projected eye line, with only modest narrowing of the far eye | Keep the existing silhouette and left ear. One compact, soft oval adapted to profile | Keep the existing hair, side part and tuck. Two equal, softly rounded small ovals at the same height |
| Phone and hands | Right phone grip readable in front of the torso where exposed, left hand on strap | Near left hand on strap, far right hand and phone only where naturally exposed | Phone in right hand on viewer's left, left hand on strap on viewer's right |
| Bag and charms | Same near left-hip bag and two readable charms where exposed | Same near-side bag, ring and charms foreshortened or partly overlapped naturally | Bag on viewer's right, one ring with one brown bear and one pale-yellow hamster |
| Outfit and shoes | Same cardigan, cream tee and beige midi skirt; low shoes point forward into the left-facing turn | Same layers and skirt hem; near toe points left | Same clean layers and hem, both low shoes point toward the viewer |

CHARACTER CARD:
- Age and build: woman, 22–24. Slightly slender adult, with narrow shoulders, a soft neck and simple long adult legs in the REF style. Modestly inclined head and slightly drawn-in shoulders. Knees relaxed and feet resting naturally on the same ground plane.
- Face: preserve the existing skin, shading, chin, facial proportions and head angles from image 6. Change the eyes only, using small solid Ink #27232D ovals with gently rounded ends. Let the eyes read as kind and quietly thoughtful, with soft downcast attention to the phone. Keep the expressions and eye scale coherent between all three views.
- Hair: Soft Black #272631, shoulder-length, with a discreet side part and a soft outward bend at the ends. Tuck her left side behind the left ear. Hair may use one quiet broad shade shape, with no shiny streaks, stray strands, clip or tie.
- Clothing: light Sage Grey #9BA89A cardigan with a simple open front and straight lightweight sleeves above her hands, over a plain Cream #F3EBDD tee. Light Beige #D9C6AE midi skirt with a soft modest A-line shape, hem around mid-calf, almost no drawn folds. Small Ivory #EEE4D4 canvas shoes with rounded toes and softly flat profiles. Keep the torsos and limbs simplified and pose-consistent.
- Bag: one small Ivory #EEE4D4 shoulder bag with a slim matching strap over HER LEFT shoulder. The bag rests against her left hip. Keep it a single soft rounded shape with minimal seams. The left hand lightly grasps the strap above the bag; keep the fingers as a simple mitten hold.
- Keyring: attach one subtle small ring at the exposed outer strap anchor on the left bag. Hang exactly TWO small charms from the same ring with short separate loops. One is a Soft Brown #A87D5D bear with round ears and a compact, rounded body. The other is a Pale Yellow #EED58F hamster with smaller ears, a lower plump shape, and wide round cheeks. Keep both distinguishable at sprite scale using silhouette and color; no detailed faces, fur, lettering or additional accessories. Position the two so their silhouettes read independently in the front and three-quarter views while remaining physically attached to the one ring.
- Phone: one small Charcoal #35343E rectangle with softly rounded corners, held in her right hand at the lower chest, screen tilted toward her and kept blank. If the rear top corner is visible, use one tiny flat dark camera dot, with no flash, camera island or branding.
- No glasses, hair clips, jewellery, suitcase, bags beyond the single left shoulder bag, or extra props.

TASK: one horizontal 3:2 reference sheet on an opaque, plain flat light-grey #E8E8E8 background. Three full-body, non-overlapping figures, same measured size on one baseline and with adequate margins.

1) Three-quarter view facing viewer's LEFT.
2) Strict LEFT profile facing viewer's LEFT.
3) Front facing the viewer.

Use flat, even, soft light, with no cast shadow, ground shadow, rim light or reflections. Add no labels, arrows, swatches or scenery.

Before finishing, compare with image 6 and check that only the eye areas differ. View 1 must have two close-sized, softly rounded eye marks correctly placed along the turned face, view 2 must show only one compact eye, and view 3 must show a matched pair. Across all three views keep the eye style small, gentle and subtly downcast.
```


## Prompt vòng 03 (cuối, đã duyệt)

# NPC_KHANH_GIRLFRIEND — PROMPT_03

Round 03 — The design is accepted. Repair only the small neck–hair junction artifact in pose 1.

Attach the six images in this order.

1. REF(3).png — full train scene and overall art direction.
2. Character_REF(3).png — primary character proportion, face, hand and rendering reference.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, for rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, for rendering and presentation.
5. The approved Khánh three-view sheet — comparison for world scale and height only.
6. image(20261204-061919).png — accepted round 02 result and the only image to edit.

```text
Edit image 6 in place. Make exactly one local correction on the leftmost figure (pose 1, three-quarter view facing viewer’s left). Clean up the small overlap glitch where the dark cheek-side lock meets the exposed neck, directly below the visible ear and beside the lower jaw. Remove the thin stray brown edge where it peeks out from behind the lock. Reconnect only the broken section of the hair–skin boundary so the neck reads as one continuous skin shape from below the chin to the existing collar and the lock overlaps it cleanly. Match the neighboring skin and hair fills and the existing thin, soft contour. Keep the original jaw, ear, lower hair curl, overall hair silhouette and neckline in their current positions.

Image 6 is the source of truth for every pixel outside this small junction. Preserve the existing eyes, face, head tilt, body proportions, pose, clothes, hands, phone and camera, bag and both charms, colors, shading, background, scale, spacing, and baseline. Leave the middle and right figures exactly as supplied. The inherited character brief below documents the existing design and carries no additional edits.

Image 1 shows the game's full art direction. Image 2 is the main reference for character proportions, small oval eyes, soft outlines, mitten hands and small shoes. Images 3 and 4 show the approved rendering and sheet presentation. Use image 5 only to establish the age-appropriate world scale and the height difference relative to Khanh. Show only the female character in the final sheet.

Draw the same flat soft cel-shaded game style as image 2. Use simple rounded body and limb shapes, small solid dark oval eyes, soft local-color outlines, a few flat color shapes in the hair, tiny hands and simple low shoes. She is a 22–24-year-old adult with a slightly slender silhouette, longer adult limb proportions, narrow shoulders and a compact adult head in the REF style. Keep her stature shorter through the scale and build, without enlarging the head or shortening the legs into child proportions.

MANDATORY RULES (follow literally; omit any feature not described):
R1. Draw exactly the character, garments and props listed below. Maintain the listed anatomical sides throughout all three views.
R2. Preserve every existing eye in image 6 exactly as drawn across all three views, including its shape, size, angle, color and position. Keep the existing gaze. No eyebrows, eyelashes, eye whites, separate pupils, highlights, tears, blush, nose or mouth.
R3. The hair is BLACK, shoulder-length, side-parted, with softly curved ends and one side tucked behind HER LEFT ear. Use the same tuck side and hair length in every view. Keep the face and her left shoulder hardware readable where physically visible.
R4. Her RIGHT hand alone holds the phone upright near the lower chest with the blank screen toward her. The bag strap goes over HER LEFT shoulder and the bag rests against HER LEFT hip. Her left hand lightly holds the strap. In front view the phone sits on viewer's LEFT and the bag on viewer's RIGHT. Do not mirror, switch or duplicate the props.
R5. Use uniform flat fills with softened boundaries and thin contours slightly darker than the local fill. Use only a few broad flat color shapes for form. No realistic texture, strong shine, gradients or hard sculptural shading.
R6. All three views depict the same adult, the same standing pose, and the same garment, hair and prop design. Keep shoulders slightly drawn in, head gently inclined toward her phone, and feet planted without changing the pose between views.
R7. No letters, numbers, branding, screen content or printed garment graphics. The two animal silhouettes are the only bag charms.
R8. Keep the small hands readable. Use one rounded thumb contour and one short soft crease wherever the thumb is visible, while keeping the fingers one simple mitten mass. Place the right phone hand a little forward, so the existing grip is readable in front and three-quarter views. Let the left hand sit naturally on the strap, without hiding the bag charms.
R9. HEIGHT AND ATTITUDE: compare the crown heights on a shared ground line and at the same world scale as image 5. Her crown is lower than Khanh's by about 0.70 times HIS crown-to-chin head height. Preserve that gap; do not scale her up to fill the canvas or portray her as a child. Show quiet sadness and hesitation through the lowered gaze, gently drawn-in shoulders and careful hold on the phone.
R10. SYNC: rotate one figure as a whole. Align the crown, eyes, neck, shoulder strap, phone, bag, charm attachment, skirt hem and shoes wherever visible. All three figures have the same height and scale and are aligned on one baseline. Do not add a height chart, guide marks or Khanh to the output.
R11. Respect natural occlusion. The phone may become an edge or disappear behind the near forms in left profile. Show the same bag and keyring from their actual angle. Do not shift the phone, rotate the charms independently, or move the bag to reveal hidden details.
R12. Use this consistency table before finishing.

| Feature | View 1: three-quarter left | View 2: strict left profile | View 3: front |
| --- | --- | --- | --- |
| Eyes and hair | Preserve both existing eyes, the ear and the haircut. Repair only the tiny hair–neck overlap under the visible ear | Preserve the existing eye, ear and hair exactly | Preserve the existing eyes, ears and hair exactly |
| Phone and hands | Right phone grip readable in front of the torso where exposed, left hand on strap | Near left hand on strap, far right hand and phone only where naturally exposed | Phone in right hand on viewer's left, left hand on strap on viewer's right |
| Bag and charms | Same near left-hip bag and two readable charms where exposed | Same near-side bag, ring and charms foreshortened or partly overlapped naturally | Bag on viewer's right, one ring with one brown bear and one pale-yellow hamster |
| Outfit and shoes | Same cardigan, cream tee and beige midi skirt; low shoes point forward into the left-facing turn | Same layers and skirt hem; near toe points left | Same clean layers and hem, both low shoes point toward the viewer |

CHARACTER CARD:
- Age and build: woman, 22–24. Slightly slender adult, with narrow shoulders, a soft neck and simple long adult legs in the REF style. Modestly inclined head and slightly drawn-in shoulders. Knees relaxed and feet resting naturally on the same ground plane.
- Face: preserve the eyes, skin, shading, chin, facial proportions and head angles from image 6. Keep all facial pixels intact.
- Hair: Soft Black #272631, shoulder-length, with a discreet side part and a soft outward bend at the ends. Tuck her left side behind the left ear. Hair may use one quiet broad shade shape, with no shiny streaks, stray strands, clip or tie.
- Clothing: light Sage Grey #9BA89A cardigan with a simple open front and straight lightweight sleeves above her hands, over a plain Cream #F3EBDD tee. Light Beige #D9C6AE midi skirt with a soft modest A-line shape, hem around mid-calf, almost no drawn folds. Small Ivory #EEE4D4 canvas shoes with rounded toes and softly flat profiles. Keep the torsos and limbs simplified and pose-consistent.
- Bag: one small Ivory #EEE4D4 shoulder bag with a slim matching strap over HER LEFT shoulder. The bag rests against her left hip. Keep it a single soft rounded shape with minimal seams. The left hand lightly grasps the strap above the bag; keep the fingers as a simple mitten hold.
- Keyring: attach one subtle small ring at the exposed outer strap anchor on the left bag. Hang exactly TWO small charms from the same ring with short separate loops. One is a Soft Brown #A87D5D bear with round ears and a compact, rounded body. The other is a Pale Yellow #EED58F hamster with smaller ears, a lower plump shape, and wide round cheeks. Keep both distinguishable at sprite scale using silhouette and color; no detailed faces, fur, lettering or additional accessories. Position the two so their silhouettes read independently in the front and three-quarter views while remaining physically attached to the one ring.
- Phone: one small Charcoal #35343E rectangle with softly rounded corners, held in her right hand at the lower chest, screen tilted toward her and kept blank. If the rear top corner is visible, use one tiny flat dark camera dot, with no flash, camera island or branding.
- No glasses, hair clips, jewellery, suitcase, bags beyond the single left shoulder bag, or extra props.

TASK: one horizontal 3:2 reference sheet on an opaque, plain flat light-grey #E8E8E8 background. Three full-body, non-overlapping figures, same measured size on one baseline and with adequate margins.

1) Three-quarter view facing viewer's LEFT.
2) Strict LEFT profile facing viewer's LEFT.
3) Front facing the viewer.

Use flat, even, soft light, with no cast shadow, ground shadow, rim light or reflections. Add no labels, arrows, swatches or scenery.

Before finishing, compare the edit against image 6. Verify one smooth hair–skin boundary at the repaired junction in pose 1, with the same visible neck, hair shape and head tilt. Confirm that every area outside that tiny junction, including all eyes and the entire middle and right figures, is identical to image 6.
```
