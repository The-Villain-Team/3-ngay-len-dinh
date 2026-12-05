# NPC_KHANH_Sheet: bảng thiết kế Anh Khánh (NPC_KHANH)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 04). Dùng làm ảnh tham chiếu cho dáng của Khánh. Chưa làm sprite từng dáng. PROPOSED (mã màu, bên cầm hoa/điện thoại do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_KHANH_Sheet.png` (bản `GPT_04.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..04.md` ở `fe-experiment\work\char_khanh\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 5), Investigate KHANH_BOUQUET / KHANH_PHONE / KHANH_SHIRT, thoại D1 của Khánh.
- **Lệch so với INPUT.md bên dưới (user quyết ở các vòng sau, theo ảnh thật user đưa):** áo + quần **toàn đen** (không còn áo kem + quần nâu), tóc/kính theo ảnh thật (tỉ lệ tóc 7/3), có **đồng hồ đeo tay TRÁI** (INPUT ghi "không đồng hồ") và **camera sau** nhỏ trên điện thoại tay PHẢI. Hoa hồng trong ảnh cuối là màu hồng, không đỏ như INPUT. Cần cập nhật bảng màu/Investigate nếu dùng làm nguồn chính thức.
- **Ghi chú:** KHANH_SHIRT (áo kem) trong Investigate không còn khớp thiết kế đen; cần user quyết khi làm sprite.

## Đầu vào user (INPUT ban đầu, vòng 01)
# INPUT — Anh Khánh (NPC_KHANH)

## A. Person and role

Khánh is a young adult man, 25–28, on his way to propose to his girlfriend. He carries red roses and keeps checking the time on his phone. The sources differ on the station name. This sheet depicts his standing pose without a station setting.

## B. First impression and build

Neat, sincere and visibly nervous. Slightly slender with medium-width shoulders, about one third of a reference head taller than the standing girl at a common world scale. His feet stay planted, knees close but unlocked, shoulders slightly raised, and upper body inclined a little toward the bouquet. The bouquet held against his left chest is his main silhouette cue.

## C. Likeness and clothes

- Use the supplied photo for his short, full, softly side-swept dark hair and the shape of his glasses. Keep the compact sides, some visible forehead and ears, a slightly stronger upper rim and fine lower rims around gently rounded rectangular lenses. Translate these features into the game's flat graphic style, with two small dark oval eyes and no other drawn facial features.
- Pressed cream-white collared shirt. The long sleeves have a single shallow turn-up, low on each forearm. Straight chestnut-brown trousers and small light-brown shoes with rounded toes. The clothing comes from the approved design.
- His LEFT arm cradles a large bouquet of red roses wrapped in pale cream kraft paper, with a small understated tie. His RIGHT hand alone holds an upright dark phone at abdomen height. In the front view the bouquet is on the viewer's right and the phone is on the viewer's left.

## D. Investigation details

KHANH_BOUQUET, KHANH_PHONE and KHANH_SHIRT. The bouquet overlaps roughly the left half of his chest while leaving the face, collar and a useful area of the shirt readable. The phone stays readable beside the bouquet in the front and three-quarter views. In strict left profile it appears only as far as genuine projection allows. The screen is dark and blank.

## E. Color translation

| Design color | Working prompt palette |
|---|---|
| Soft black-brown hair | #2E272A |
| Warm medium skin | #C8987D |
| Charcoal glasses | #3A3537 |
| Cream-white shirt | #F5EBDD |
| Chestnut trousers | #795643 |
| Light-brown shoes | #A67858 |
| Red roses | #AE404A, #892E3D |
| Pale cream kraft and tie | #E8D2B1, #B38D72 |
| Dark phone and blank display | #37333D, #26252E |

## F. Exclusions

No watch from the photo, ring box, vest, tie, logos, text, visible digits, detailed anatomy or photo background. The charcoal glasses and hairstyle carry the likeness. The rest follows the game's approved visual style and this brief.


## Prompt vòng 01

# NPC_KHANH — PROMPT_01

Round 01 — Initial character sheet. Khánh is 25–28, with slightly rolled sleeves, the bouquet in his left arm and the phone in his right hand. The supplied photo is his likeness reference.

Attach these five images in order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(3).png — Khánh's likeness reference for hair and glasses.

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see the same drawing style and presentation. Attached image 5 is the photo reference for Khanh's recognizable haircut and glasses only. Translate those features into the drawing style of image 2. Do not copy the photo's clothes, watch, pose, scenery, lighting, facial anatomy or realistic proportions.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, head size vs shoulders, simplified limbs, tiny mitten hands and small shoes, within the specified adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a young adult aged 25–28, drawn in the same flat style and with the same head and hand style as the girl, with his OWN slightly slender build and nervous standing pose described below. Keep the simplified game proportions. Do not make him look like a teenager, more realistic or more chibi than the references.
Do not copy their faces, hair, clothes or colors. Do not draw the train, train interior, background scenery, other characters or game UI.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes seen clearly through the glasses where visible. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The glasses rim is a continuous frame shape around each lens and never becomes a separate eyebrow stroke. Leave plain smooth forehead skin between the hairline and the frame.
R3. Hair is only the shapes described in the card. Match the photo's short, softly full crown, subtle side sweep and compact sides with a few clean shapes. Keep the forehead and ears visible and lock the same sweep and part in all views. No spikes, upright quiff, dangling fringe, individual strands or smooth bowl-cut fringe.
R4. The large pink-rose bouquet is always supported by HIS LEFT arm against the left front of the chest. His RIGHT hand alone holds the phone at abdomen height on his right, a little forward and clear of the bouquet in views 1 and 3. Front mapping: bouquet on viewer's RIGHT, phone on viewer's LEFT. The phone's long axis is near-vertical, its top tips subtly toward him, and the blank screen faces him rather than being presented to the viewer. Never swap, mirror or duplicate either item. Left and right always refer to Khanh's own body.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character and the same held pose: same hair, glasses, sleeve rolls, clothes, bouquet, phone, small shoes and proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere. The phone screen is dark and blank. The wrappers and clothing have no marks or print.
R8. In the three-quarter view (view 1), his far RIGHT hand must be fully readable as a small mitten-hand grip holding the phone, with its outline clear of both the torso and bouquet. Place it slightly forward at abdomen height within the prescribed pose, with a small clear gap where needed. Fingers remain simplified into a single grip. His LEFT hand supports the lower wrap and is visible only where physically exposed. No extra hand and no change in which hand holds which item.
R9. AGE AND LOOK: Khanh must read at first glance as a neat, sincere and slightly nervous young adult of 25–28. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same design, pose, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height. Align the crown, eyes, glasses, collar, shoulders, rolled cuffs, bouquet top and base, phone height, trouser hems and shoe soles where physically visible. The views do not show successive movements.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would really be hidden from that angle must stay hidden or be seen only at its true foreshortened edge. Do not slide, rotate or raise a prop within his grip just to make it visible. Use the VIEW VISIBILITY list in the TASK. The only visibility adjustment is the planned forward separation of the right hand specified in R8, built into the single shared pose.
R12. SYNC CHECKLIST: use this table to check the same fixed design in every view. Rotation changes visibility only.

| Same feature | View 1 — three-quarter left | View 2 — left profile | View 3 — front |
| --- | --- | --- | --- |
| Hair | Same rounded crown, side sweep and compact near side | Same crown and short nape in silhouette | Same sweep and part as the photo, visible forehead and both ears |
| Glasses and eyes | Near lens full width in perspective, far lens narrower where visible, one near arm, two oval eyes with the far oval narrower | Only the near lens as naturally foreshortened, one glasses arm and one eye | Two matching soft rectangular lenses, one small bridge, two oval eyes |
| Shirt and cuffs | Cream shirt visible around left-chest bouquet, both lower-forearm rolls wherever exposed | Near rolled left cuff where it clears the wrap, only the visible shirt and collar surfaces | Same collar and exposed shirt on his right, same small roll on each sleeve |
| Bouquet | Same left-arm cradle, large pink rose cluster and cream wrap overlap the left chest in perspective | Near bouquet overlaps torso in its true side silhouette, with left arm supporting it | On viewer's RIGHT, same rose cluster and tie, overlapping about half the chest |
| Phone and right hand | Right-hand grip and angle readable forward of torso at abdomen height, dark back or narrow edge as physically seen | Far right hand and phone hidden where overlapped, sliver only if actually visible | On viewer's LEFT, separate from bouquet, same hand, height and tilt, mostly dark back or edge |
| Trousers and shoes | Straight chestnut legs, low shoes with toes angled forward toward viewer's LEFT | Straight near leg, simple near shoe with toe pointing LEFT, far lower limb hidden where it aligns | Straight chestnut legs, both small softly rounded shoe silhouettes facing forward |
| Finish | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours |

CHARACTER "KHANH" (keep this design exactly the same in every image):
- Person: man, 25–28, preparing to propose, neatly dressed and sincerely nervous.
- VIBE AND BUILD: slightly slender adult with medium shoulders, about one third of the standing girl's head height taller than her at the same world scale. A compact simplified adult head, slim arms, gently straight legs, small mitten hands and small feet. Both feet are planted, knees near each other but relaxed, shoulders slightly raised, and the torso inclines slightly toward the bouquet. The head remains almost level. Nervousness comes from this restrained posture and how carefully he holds the roses. No dramatic hunch, crossed legs, or exaggerated expression.
- Face: Warm Medium Skin #C8987D, simple softly oval face with a gently narrowed lower jaw. Eyes are two small solid dark ovals #242127 looking generally forward. In front both eyes are visible and consistent in size and height. In three-quarter the eyes shift toward the turn and the far eye is narrower. In profile keep one eye at the same height. Plain skin and a simple outer face silhouette. No drawn features beyond the eyes.
- Hair: Soft Black-Brown #2E272A. Use image 5's short haircut with a softly full rounded top, subtle sideways sweep, compact short sides and a tidy short nape. Use one main mass and only a couple of flat clumps. Keep part of the forehead open and leave the ears free. Keep the same direction and silhouette as the head turns.
- Glasses: one pair, based on image 5. Dark Charcoal #3A3537, softly squared lenses with subtly rounded lower corners, a slightly stronger continuous upper rim, fine lower rims and a small central bridge. Thin straight arms reach the ears. Clear lenses show the underlying skin fill and the two eye dots. No lens reflections, tint, glare, floating eyebrow marks or oversized frames.
- Shirt: pressed Cream White #F5EBDD neatly tucked into the trousers, with a simple open collar and subtle placket. Both long sleeves are lightly turned up once at the low forearm, just above the wrists. Use a single narrow cuff shape in Warm Cream #E2D4C5 on each visible roll. Simple smooth shirt surfaces, with only the shape change needed where the bent arms rest. No jacket, tie, pocket decoration, or visible undershirt.
- Trousers: straight Chestnut Brown #795643 trousers with a clean waist and plain hems. Show only the lines needed for the two leg shapes.
- Shoes: small low Light Brown #A67858 shoes, each a soft flat silhouette with a gently rounded toe. A thin darker edge #845A43 may describe the sole. Flat base and little interior detail. No blocks, bulky heel, separate planes, laces, hard seams or shiny hardware. Point the toes naturally along the stance in each view.
- Bouquet: a large bunch of pink roses held in the crook of HIS LEFT arm at the left front of his chest. The left hand supports the tapered lower wrap near the tied end. Keep the compact group of rounded blooms in Soft Rose Pink #E8A4B5 with a few Dusty Rose Pink #C87592 flats. Each bloom is one or two simple soft shapes. Wrap in plain Pale Cream Kraft #E8D2B1 with at most one broad overlapping paper flap and a short subdued tie #B38D72 below the blossoms. The bouquet rises to the upper chest below the collar and covers roughly half the chest, leaving the face and glasses fully visible and the opposite shirt panel readable. The pink comes from the flowers. No petal spirals, extra decorations, printed paper or cellophane shine.
- Phone: one slim upright dark rounded rectangle #37333D held loosely by HIS RIGHT hand at abdomen height. Its near-vertical axis tips slightly back toward him. The blank face #26252E looks inward toward him and stays at the same angle relative to the right forearm in every view. Draw the plain dark back or actual edge when the front is turned away. No display contents, clock digits, camera decoration or logo.
- Hands: small simple mitten shapes with at most one soft grip crease each. The left cradles the bouquet and the right grips the phone. Fingers do not separate into detailed anatomy.
- AGE LOOK: a young working-age adult, with a softly oval face, a defined neck, medium shoulders and an adult torso-to-leg proportion within the simplified REF style. His tidy shirt fit and softly narrowed jaw support this age. No sharp jaw sculpting, photo-real features or mature expression marks.
- No other accessories. No watch, ring box, bag, hat, tie or jacket.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Khanh on an opaque, plain flat light-grey background #E8E8E8, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping. Align soles on one baseline and crowns at one height. Use the same standing pose and rotate the whole character with the bouquet and phone attached to their original grips.
1) Three-quarter view facing the viewer's LEFT.
2) Pure LEFT side view facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: show the near left ear, the glasses with the far lens narrower, the two visible oval eyes, the bouquet supported against his left chest, and a readable right-hand phone grip beside it at abdomen height. Keep the exposed shirt, both trouser legs and the simple forward-angled shoes readable. Hide the far ear.
- View 2: show only the near left ear, near glasses lens as foreshortened and its arm, one eye and the real side silhouette of the bouquet and cradle. The bouquet projects forward from the chest. Show the left cuff and hand only where exposed. The far right hand and phone remain tucked behind the near forms wherever occluded. Show a thin exposed edge only if the shared pose naturally reveals it. The near shoe points LEFT.
- View 3: show two lenses, two eyes, both ears, the exposed collar and shirt, bouquet and left hand on viewer's RIGHT, right hand and phone on viewer's LEFT, both cuffs where exposed, both trouser legs and both shoes with toes facing forward.

No extra props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) the photo's hair silhouette and fine glasses are recognizable in the flat REF style; (b) the face has only small dark oval eyes behind clear lenses; (c) he reads as a slightly slender adult, 25–28, about one third of a head taller than the REF girl at a common scale; (d) the cream shirt stays pressed and both sleeves have the same shallow roll just above the wrist; (e) only his left arm supports the large bouquet and only his right hand holds the phone; (f) the blank phone and right-hand grip are readable in front and three-quarter views; (g) the bouquet does not conceal the face, glasses or whole shirt; (h) the shoes have small flat shapes and their toe directions match their views; (i) all figures share the same pose, scale, heights and baseline; (j) the opaque plain grey canvas contains only the three figures and their held items; (k) every item of R12 holds.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```


## Prompt vòng 02

# NPC_KHANH — PROMPT_02

Round 02 — Refine the existing sheet with a medium-length 7/3 side part and the all-black outfit from the photo.

Attach these six images in order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(6).png — real-life reference for the 7/3 haircut and all-black outfit.
6. image(5).png — existing Khánh sheet, the image to edit.

```text
Edit attached image 6 in place across all three views. Use image 6 as the source of truth for the character and composition. Make exactly two edits: refine the hair into the medium-length 7/3 style below, and match the all-black outfit in image 5. Preserve the face, glasses, skin tone, body proportions, pose, hand positions and grips, pink bouquet with its cream wrap and tie, phone, framing, baseline, scale, background and rendering of image 6. Keep each shoe in its existing position and direction. Apply the original brief below only where it supports those two edits.

Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see the same drawing style and presentation. Attached image 5 is the photo reference for the haircut and all-black outfit. Use image 6 for the existing glasses and all other likeness details. Translate the hair and clothing into the drawing style of image 2. Do not copy the photo’s watch, hands-in-pockets pose, scenery, lighting, facial anatomy or realistic proportions.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, head size vs shoulders, simplified limbs, tiny mitten hands and small shoes, within the specified adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a young adult aged 25–28, drawn in the same flat style and with the same head and hand style as the girl, with his OWN slightly slender build and nervous standing pose described below. Keep the simplified game proportions. Do not make him look like a teenager, more realistic or more chibi than the references.
Do not copy their faces, hair, clothes or colors. Do not draw the train, train interior, background scenery, other characters or game UI.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes seen clearly through the glasses where visible. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The glasses rim is a continuous frame shape around each lens and never becomes a separate eyebrow stroke. Leave plain smooth forehead skin between the hairline and the frame.
R3. Use a distinct, asymmetric 7/3 side part with medium-length hair. Sweep the smaller 30 percent section gently upward from the part. Let the larger 70 percent section fall softly forward and slightly down over the upper forehead. Follow image 5 for which side carries the fuller section, and keep that handedness as the head rotates. Keep the lifted side low and rounded, the drape clear of the glasses, and the shape clean and flat. No spikes, high quiff, individual strands or even bowl-cut fringe.
R4. The large pink-rose bouquet is always supported by HIS LEFT arm against the left front of the chest. His RIGHT hand alone holds the phone at abdomen height on his right, a little forward and clear of the bouquet in views 1 and 3. Front mapping: bouquet on viewer's RIGHT, phone on viewer's LEFT. The phone's long axis is near-vertical, its top tips subtly toward him, and the blank screen faces him rather than being presented to the viewer. Never swap, mirror or duplicate either item. Left and right always refer to Khanh's own body.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character and the same held pose: same hair, glasses, sleeve rolls, clothes, bouquet, phone, small shoes and proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere. The phone screen is dark and blank. The wrappers and clothing have no marks or print.
R8. In the three-quarter view (view 1), his far RIGHT hand must be fully readable as a small mitten-hand grip holding the phone, with its outline clear of both the torso and bouquet. Place it slightly forward at abdomen height within the prescribed pose, with a small clear gap where needed. Fingers remain simplified into a single grip. His LEFT hand supports the lower wrap and is visible only where physically exposed. No extra hand and no change in which hand holds which item.
R9. AGE AND LOOK: Khanh must read at first glance as a neat, sincere and slightly nervous young adult of 25–28. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same design, pose, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height. Align the crown, eyes, glasses, collar, shoulders, rolled cuffs, bouquet top and base, phone height, trouser hems and shoe soles where physically visible. The views do not show successive movements.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would really be hidden from that angle must stay hidden or be seen only at its true foreshortened edge. Do not slide, rotate or raise a prop within his grip just to make it visible. Use the VIEW VISIBILITY list in the TASK. The only visibility adjustment is the planned forward separation of the right hand specified in R8, built into the single shared pose.
R12. SYNC CHECKLIST: use this table to check the same fixed design in every view. Rotation changes visibility only.

| Same feature | View 1 — three-quarter left | View 2 — left profile | View 3 — front |
| --- | --- | --- | --- |
| Hair | Same asymmetric 7/3 part, low lift on the smaller section and a soft drape on the fuller section, where visible | Same medium-length crown and forehead contour as they appear in left profile | Clear off-center 7/3 split, smaller section swept upward, larger section softly falling down the upper forehead |
| Glasses and eyes | Near lens full width in perspective, far lens narrower where visible, one near arm, two oval eyes with the far oval narrower | Only the near lens as naturally foreshortened, one glasses arm and one eye | Two matching soft rectangular lenses, one small bridge, two oval eyes |
| Shirt and cuffs | Black shirt visible around left-chest bouquet, short untucked hem and both lower-forearm rolls wherever exposed | Same black collar and untucked hem, near rolled left cuff where it clears the wrap | Same open black collar, untucked hem and small roll on each sleeve |
| Bouquet | Same left-arm cradle, large pink rose cluster and cream wrap overlap the left chest in perspective | Near bouquet overlaps torso in its true side silhouette, with left arm supporting it | On viewer's RIGHT, same rose cluster and tie, overlapping about half the chest |
| Phone and right hand | Right-hand grip and angle readable forward of torso at abdomen height, dark back or narrow edge as physically seen | Far right hand and phone hidden where overlapped, sliver only if actually visible | On viewer's LEFT, separate from bouquet, same hand, height and tilt, mostly dark back or edge |
| Trousers and shoes | Relaxed straight black legs and small black shoes with toes angled forward toward viewer's LEFT | Same relaxed near leg and simple near shoe with toe pointing LEFT, far lower limb hidden where it aligns | Relaxed straight black legs and both small softly rounded black shoe silhouettes facing forward |
| Finish | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours |

CHARACTER "KHANH" (keep this design exactly the same in every image):
- Person: man, 25–28, preparing to propose, neatly dressed and sincerely nervous.
- VIBE AND BUILD: slightly slender adult with medium shoulders, about one third of the standing girl's head height taller than her at the same world scale. A compact simplified adult head, slim arms, gently straight legs, small mitten hands and small feet. Both feet are planted, knees near each other but relaxed, shoulders slightly raised, and the torso inclines slightly toward the bouquet. The head remains almost level. Nervousness comes from this restrained posture and how carefully he holds the roses. No dramatic hunch, crossed legs, or exaggerated expression.
- Face: Warm Medium Skin #C8987D, simple softly oval face with a gently narrowed lower jaw. Eyes are two small solid dark ovals #242127 looking generally forward. In front both eyes are visible and consistent in size and height. In three-quarter the eyes shift toward the turn and the far eye is narrower. In profile keep one eye at the same height. Plain skin and a simple outer face silhouette. No drawn features beyond the eyes.
- Hair: Soft Black-Brown #2E272A. A medium-length 7/3 side part modeled on image 5. Separate it into two unequal masses from a clear off-center part. The smaller 3 section is swept gently UP, forming a low rounded lift. The larger 7 section sweeps across and hangs slightly DOWN onto the upper forehead in a single soft, controlled drape, leaving skin visible above the existing glasses. Keep most of the forehead and the ears readable and the nape tidy. Draw with a few broad flat shapes. Preserve the same part, drape and length in all three views.
- Glasses: one pair, identical to image 6. Dark Charcoal #3A3537, softly squared lenses with subtly rounded lower corners, a slightly stronger continuous upper rim, fine lower rims and a small central bridge. Thin straight arms reach the ears. Clear lenses show the underlying skin fill and the two eye dots. No lens reflections, tint, glare, floating eyebrow marks or oversized frames.
- Shirt: a pressed black long-sleeved button-up in Soft Black #24232B, based on image 5, with a simple open spread collar and a subtle black-on-black placket. Wear it untucked, with a short rounded hem resting over the waistband at the upper hips. Preserve the approved single shallow turn-up on each sleeve just above the wrist, rendered in tonal Black #2E2C34. Keep the fabric flat and readable against the trousers. No jacket, tie, pocket decoration, or visible undershirt.
- Trousers: relaxed straight-leg black trousers in Deep Black #1D1D24, with a modestly wider cut like image 5. Keep the same leg lengths, stance, hems near the tops of the shoes and figure scale as image 6. Let the hem fall cleanly, with only the lines needed for two distinct leg shapes.
- Shoes: plain black #212127, matching the outfit in image 5. Keep image 6’s existing small, low, gently rounded soft silhouettes and flat bases. A subtle darker sole edge #18181E may define the base. No bulky heel, separate planes, laces, hard seams or shiny hardware. Preserve the existing shoe position and toe direction in each view.
- Bouquet: a large bunch of pink roses held in the crook of HIS LEFT arm at the left front of his chest. The left hand supports the tapered lower wrap near the tied end. Keep the compact group of rounded blooms in Soft Rose Pink #E8A4B5 with a few Dusty Rose Pink #C87592 flats. Each bloom is one or two simple soft shapes. Wrap in plain Pale Cream Kraft #E8D2B1 with at most one broad overlapping paper flap and a short subdued tie #B38D72 below the blossoms. The bouquet rises to the upper chest below the collar and covers roughly half the chest, leaving the face and glasses fully visible and the opposite shirt panel readable. The pink comes from the flowers. No petal spirals, extra decorations, printed paper or cellophane shine.
- Phone: one slim upright dark rounded rectangle #37333D held loosely by HIS RIGHT hand at abdomen height. Its near-vertical axis tips slightly back toward him. The blank face #26252E looks inward toward him and stays at the same angle relative to the right forearm in every view. Draw the plain dark back or actual edge when the front is turned away. No display contents, clock digits, camera decoration or logo.
- Hands: small simple mitten shapes with at most one soft grip crease each. The left cradles the bouquet and the right grips the phone. Fingers do not separate into detailed anatomy.
- AGE LOOK: a young working-age adult, with a softly oval face, a defined neck, medium shoulders and an adult torso-to-leg proportion within the simplified REF style. His tidy shirt fit and softly narrowed jaw support this age. No sharp jaw sculpting, photo-real features or mature expression marks.
- No other accessories. No watch, ring box, bag, hat, tie or jacket.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Khanh on an opaque, plain flat light-grey background #E8E8E8, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping. Align soles on one baseline and crowns at one height. Use the same standing pose and rotate the whole character with the bouquet and phone attached to their original grips.
1) Three-quarter view facing the viewer's LEFT.
2) Pure LEFT side view facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: show the near left ear, the glasses with the far lens narrower, the two visible oval eyes, the bouquet supported against his left chest, and a readable right-hand phone grip beside it at abdomen height. Keep the exposed shirt, both trouser legs and the simple forward-angled shoes readable. Hide the far ear.
- View 2: show only the near left ear, near glasses lens as foreshortened and its arm, one eye and the real side silhouette of the bouquet and cradle. The bouquet projects forward from the chest. Show the left cuff and hand only where exposed. The far right hand and phone remain tucked behind the near forms wherever occluded. Show a thin exposed edge only if the shared pose naturally reveals it. The near shoe points LEFT.
- View 3: show two lenses, two eyes, both ears, the exposed collar and shirt, bouquet and left hand on viewer's RIGHT, right hand and phone on viewer's LEFT, both cuffs where exposed, both trouser legs and both shoes with toes facing forward.

No extra props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) the medium-length 7/3 side part has its small section lifted and its larger section falling softly down, with the existing fine glasses unchanged; (b) the face has only small dark oval eyes behind clear lenses; (c) he reads as a slightly slender adult, 25–28, about one third of a head taller than the REF girl at a common scale; (d) the open-collar shirt, relaxed straight trousers and shoes all read as black, with the shirt untucked and its existing shallow sleeve rolls visible; (e) only his left arm supports the large bouquet and only his right hand holds the phone; (f) the blank phone and right-hand grip are readable in front and three-quarter views; (g) the bouquet does not conceal the face, glasses or whole shirt; (h) the shoes have small flat shapes and their toe directions match their views; (i) all figures share the same pose, scale, heights and baseline; (j) the opaque plain grey canvas contains only the three figures and their held items; (k) every item of R12 holds.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```


## Prompt vòng 03

# NPC_KHANH — PROMPT_03

Round 03 — Add the reference wristwatch to Khánh’s left wrist on the approved sheet.

Attach these seven images in order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(6).png — real-life reference for the 7/3 haircut and all-black outfit.
6. image(4).png — approved three-view Khánh sheet and the only image to edit.
7. image(9).png — watch design reference only.

```text
Edit attached image 6 in place across its three views. Make exactly ONE change: add the wristwatch from image 7 to Khanh’s LEFT wrist, on the arm cradling the pink bouquet. Use image 6 as the source of truth for every other pixel. Confine the edit to the existing left-wrist area in each view, between the black rolled cuff and the hand. Preserve the approved hair, face, glasses, skin, clothes, sleeves, pose, hand silhouettes and grips, pink bouquet with its cream paper and tie, phone, proportions, shoe direction, scale, outline, lighting and background. Use the original design brief below as context only. Do not redraw or adjust the approved sheet to make the watch more visible.

Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see the same drawing style and presentation. Attached image 5 is the photo reference for the haircut and all-black outfit. Use image 6 for the existing glasses and all other likeness details. Translate the hair and clothing into the drawing style of image 2. Do not copy the watch from image 5 or any of its pose, scenery, lighting, facial anatomy or realistic proportions. Attached image 7 is the only reference for the new watch: take its steel bracelet and rounded-square black analog face, rendered at the sheet’s existing simplification level. Do not copy the photo’s hand or background.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, head size vs shoulders, simplified limbs, tiny mitten hands and small shoes, within the specified adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a young adult aged 25–28, drawn in the same flat style and with the same head and hand style as the girl, with his OWN slightly slender build and nervous standing pose described below. Keep the simplified game proportions. Do not make him look like a teenager, more realistic or more chibi than the references.
Do not copy their faces, hair, clothes or colors. Do not draw the train, train interior, background scenery, other characters or game UI.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes seen clearly through the glasses where visible. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The glasses rim is a continuous frame shape around each lens and never becomes a separate eyebrow stroke. Leave plain smooth forehead skin between the hairline and the frame.
R3. Use a distinct, asymmetric 7/3 side part with medium-length hair. Sweep the smaller 30 percent section gently upward from the part. Let the larger 70 percent section fall softly forward and slightly down over the upper forehead. Follow image 5 for which side carries the fuller section, and keep that handedness as the head rotates. Keep the lifted side low and rounded, the drape clear of the glasses, and the shape clean and flat. No spikes, high quiff, individual strands or even bowl-cut fringe.
R4. The large pink-rose bouquet is always supported by HIS LEFT arm against the left front of the chest. His RIGHT hand alone holds the phone at abdomen height on his right, a little forward and clear of the bouquet in views 1 and 3. Front mapping: bouquet on viewer's RIGHT, phone on viewer's LEFT. The phone's long axis is near-vertical, its top tips subtly toward him, and the blank screen faces him rather than being presented to the viewer. Never swap, mirror or duplicate either item. Left and right always refer to Khanh's own body. The one wristwatch goes only on his LEFT wrist, immediately on the hand side of the existing rolled cuff, on the wrist supporting the bouquet. In the front view it is on the viewer’s RIGHT. Anchor the case to the back of that wrist and rotate the same watch with the forearm.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character and the same held pose: same hair, glasses, watch, sleeve rolls, clothes, bouquet, phone, small shoes and proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere. The phone screen is dark and blank. The wrappers and clothing have no marks or print. The watch has plain hour batons and analog hands only on the dial, with no branding, logo, letters, numbers or date display.
R8. In the three-quarter view (view 1), his far RIGHT hand must be fully readable as a small mitten-hand grip holding the phone, with its outline clear of both the torso and bouquet. Place it slightly forward at abdomen height within the prescribed pose, with a small clear gap where needed. Fingers remain simplified into a single grip. His LEFT hand supports the lower wrap and is visible only where physically exposed. No extra hand and no change in which hand holds which item.
R9. AGE AND LOOK: Khanh must read at first glance as a neat, sincere and slightly nervous young adult of 25–28. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same design, pose, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height. Align the crown, eyes, glasses, collar, shoulders, rolled cuffs, bouquet top and base, phone height, trouser hems and shoe soles where physically visible. The views do not show successive movements.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would really be hidden from that angle must stay hidden or be seen only at its true foreshortened edge. Do not slide, rotate or raise a prop within his grip just to make it visible. Use the VIEW VISIBILITY list in the TASK. The only visibility adjustment is the planned forward separation of the right hand specified in R8, built into the single shared pose.
R12. SYNC CHECKLIST: use this table to check the same fixed design in every view. Rotation changes visibility only.

| Same feature | View 1 — three-quarter left | View 2 — left profile | View 3 — front |
| --- | --- | --- | --- |
| Hair | Same asymmetric 7/3 part, low lift on the smaller section and a soft drape on the fuller section, where visible | Same medium-length crown and forehead contour as they appear in left profile | Clear off-center 7/3 split, smaller section swept upward, larger section softly falling down the upper forehead |
| Glasses and eyes | Near lens full width in perspective, far lens narrower where visible, one near arm, two oval eyes with the far oval narrower | Only the near lens as naturally foreshortened, one glasses arm and one eye | Two matching soft rectangular lenses, one small bridge, two oval eyes |
| Shirt and cuffs | Black shirt visible around left-chest bouquet, short untucked hem and both lower-forearm rolls wherever exposed | Same black collar and untucked hem, near rolled left cuff where it clears the wrap | Same open black collar, untucked hem and small roll on each sleeve |
| Left wristwatch | Same steel bracelet and case on the bouquet-side wrist. Show the black dial only to the extent the back of the wrist faces the viewer | Same bracelet and case on the near left wrist, foreshortened in its true position beside the rolled cuff | On viewer’s RIGHT, on the bouquet arm. Show the actual visible dial or narrow case edge and bracelet as the wrist turns |
| Bouquet | Same left-arm cradle, large pink rose cluster and cream wrap overlap the left chest in perspective | Near bouquet overlaps torso in its true side silhouette, with left arm supporting it | On viewer's RIGHT, same rose cluster and tie, overlapping about half the chest |
| Phone and right hand | Right-hand grip and angle readable forward of torso at abdomen height, dark back or narrow edge as physically seen | Far right hand and phone hidden where overlapped, sliver only if actually visible | On viewer's LEFT, separate from bouquet, same hand, height and tilt, mostly dark back or edge |
| Trousers and shoes | Relaxed straight black legs and small black shoes with toes angled forward toward viewer's LEFT | Same relaxed near leg and simple near shoe with toe pointing LEFT, far lower limb hidden where it aligns | Relaxed straight black legs and both small softly rounded black shoe silhouettes facing forward |
| Finish | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours |

CHARACTER "KHANH" (keep this design exactly the same in every image):
- Person: man, 25–28, preparing to propose, neatly dressed and sincerely nervous.
- VIBE AND BUILD: slightly slender adult with medium shoulders, about one third of the standing girl's head height taller than her at the same world scale. A compact simplified adult head, slim arms, gently straight legs, small mitten hands and small feet. Both feet are planted, knees near each other but relaxed, shoulders slightly raised, and the torso inclines slightly toward the bouquet. The head remains almost level. Nervousness comes from this restrained posture and how carefully he holds the roses. No dramatic hunch, crossed legs, or exaggerated expression.
- Face: Warm Medium Skin #C8987D, simple softly oval face with a gently narrowed lower jaw. Eyes are two small solid dark ovals #242127 looking generally forward. In front both eyes are visible and consistent in size and height. In three-quarter the eyes shift toward the turn and the far eye is narrower. In profile keep one eye at the same height. Plain skin and a simple outer face silhouette. No drawn features beyond the eyes.
- Hair: Soft Black-Brown #2E272A. A medium-length 7/3 side part modeled on image 5. Separate it into two unequal masses from a clear off-center part. The smaller 3 section is swept gently UP, forming a low rounded lift. The larger 7 section sweeps across and hangs slightly DOWN onto the upper forehead in a single soft, controlled drape, leaving skin visible above the existing glasses. Keep most of the forehead and the ears readable and the nape tidy. Draw with a few broad flat shapes. Preserve the same part, drape and length in all three views.
- Glasses: one pair, identical to image 6. Dark Charcoal #3A3537, softly squared lenses with subtly rounded lower corners, a slightly stronger continuous upper rim, fine lower rims and a small central bridge. Thin straight arms reach the ears. Clear lenses show the underlying skin fill and the two eye dots. No lens reflections, tint, glare, floating eyebrow marks or oversized frames.
- Shirt: a pressed black long-sleeved button-up in Soft Black #24232B, based on image 5, with a simple open spread collar and a subtle black-on-black placket. Wear it untucked, with a short rounded hem resting over the waistband at the upper hips. Preserve the approved single shallow turn-up on each sleeve just above the wrist, rendered in tonal Black #2E2C34. Keep the fabric flat and readable against the trousers. No jacket, tie, pocket decoration, or visible undershirt.
- Trousers: relaxed straight-leg black trousers in Deep Black #1D1D24, with a modestly wider cut like image 5. Keep the same leg lengths, stance, hems near the tops of the shoes and figure scale as image 6. Let the hem fall cleanly, with only the lines needed for two distinct leg shapes.
- Shoes: plain black #212127, matching the outfit in image 5. Keep image 6’s existing small, low, gently rounded soft silhouettes and flat bases. A subtle darker sole edge #18181E may define the base. No bulky heel, separate planes, laces, hard seams or shiny hardware. Preserve the existing shoe position and toe direction in each view.
- Bouquet: a large bunch of pink roses held in the crook of HIS LEFT arm at the left front of his chest. The left hand supports the tapered lower wrap near the tied end. Keep the compact group of rounded blooms in Soft Rose Pink #E8A4B5 with a few Dusty Rose Pink #C87592 flats. Each bloom is one or two simple soft shapes. Wrap in plain Pale Cream Kraft #E8D2B1 with at most one broad overlapping paper flap and a short subdued tie #B38D72 below the blossoms. The bouquet rises to the upper chest below the collar and covers roughly half the chest, leaving the face and glasses fully visible and the opposite shirt panel readable. The pink comes from the flowers. No petal spirals, extra decorations, printed paper or cellophane shine.
- Phone: one slim upright dark rounded rectangle #37333D held loosely by HIS RIGHT hand at abdomen height. Its near-vertical axis tips slightly back toward him. The blank face #26252E looks inward toward him and stays at the same angle relative to the right forearm in every view. Draw the plain dark back or actual edge when the front is turned away. No display contents, clock digits, camera decoration or logo.
- Hands: small simple mitten shapes with at most one soft grip crease each. The left cradles the bouquet and the right grips the phone. Fingers do not separate into detailed anatomy.
- AGE LOOK: a young working-age adult, with a softly oval face, a defined neck, medium shoulders and an adult torso-to-leg proportion within the simplified REF style. His tidy shirt fit and softly narrowed jaw support this age. No sharp jaw sculpting, photo-real features or mature expression marks.
- Wristwatch: one small analog wristwatch on the back of HIS LEFT wrist, directly beside the existing cuff on the hand side, worn snugly around the wrist rather than over the sleeve. Match image 7: a softly rounded-square cushion-shaped steel case and bevel in muted Silver Grey #A4A8AC, a black dial #222329, and an integrated silver-grey metal link bracelet drawn with just a few broad rectangular link shapes. Use a few fine pale baton indices and two simple pale hands, approximately 9:10, only when the dial is visible. A tiny side crown may appear if the angle naturally reveals it. Keep the scale understated and use flat fills, subtle tonal edges and no glare or metallic reflections. No numerals, date window, brand name, badge, tiny texture or extra dial ornament. The bracelet follows the existing wrist and recedes behind it naturally. Keep the cuff, grip and bouquet in their original positions, allowing them to occlude any portion that they naturally cover. Never add a watch to the phone-holding right wrist.
- No other accessories. No ring box, bag, hat, tie or jacket.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Khanh on an opaque, plain flat light-grey background #E8E8E8, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping. Align soles on one baseline and crowns at one height. Use the same standing pose and rotate the whole character with the bouquet and phone attached to their original grips.
1) Three-quarter view facing the viewer's LEFT.
2) Pure LEFT side view facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: show the near left ear, the glasses with the far lens narrower, the two visible oval eyes, the bouquet supported against his left chest, and a readable right-hand phone grip beside it at abdomen height. Keep the exposed shirt, both trouser legs and the simple forward-angled shoes readable. Hide the far ear.
- View 2: show only the near left ear, near glasses lens as foreshortened and its arm, one eye and the real side silhouette of the bouquet and cradle. The bouquet projects forward from the chest. Show the left cuff and hand only where exposed. The far right hand and phone remain tucked behind the near forms wherever occluded. Show a thin exposed edge only if the shared pose naturally reveals it. The near shoe points LEFT.
- View 3: show two lenses, two eyes, both ears, the exposed collar and shirt, bouquet and left hand on viewer's RIGHT, right hand and phone on viewer's LEFT, both cuffs where exposed, both trouser legs and both shoes with toes facing forward.

No extra props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) the medium-length 7/3 side part has its small section lifted and its larger section falling softly down, with the existing fine glasses unchanged; (b) the face has only small dark oval eyes behind clear lenses; (c) he reads as a slightly slender adult, 25–28, about one third of a head taller than the REF girl at a common scale; (d) the open-collar shirt, relaxed straight trousers and shoes all read as black, with the shirt untucked and its existing shallow sleeve rolls visible; (e) only his left arm supports the large bouquet and only his right hand holds the phone; (f) the blank phone and right-hand grip are readable in front and three-quarter views; (g) the bouquet does not conceal the face, glasses or whole shirt; (h) the shoes have small flat shapes and their toe directions match their views; (i) all figures share the same pose, scale, heights and baseline; (j) the opaque plain grey canvas contains only the three figures and their held items; (k) every item of R12 holds; (l) the only visual addition is the same correctly oriented silver-bracelet watch with a black rounded-square dial on the LEFT wrist in each view, visible only as the existing pose allows.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```


## Prompt vòng 04 (cuối, đã duyệt)

# NPC_KHANH — PROMPT_04

Round 04 — Simplify the existing left wristwatch and add a minimal rear phone camera.

Attach these seven images in order.

1. REF(3).png — full train scene and the game's art direction.
2. Character_REF(3).png — standing girl and seated boy, primary character style and scale.
3. NPC_BAO_Sheet(2).png — approved Bao sheet, rendering and presentation.
4. NPC_QUAN_Sheet(1).png — approved Quan sheet, rendering and presentation.
5. image(6).png — real-life reference for the 7/3 haircut and all-black outfit.
6. image(20261204-022729).png — approved round 03 three-view Khánh sheet and the only image to edit.
7. image(9).png — watch design reference only.

```text
Edit attached image 6 in place. Make exactly TWO local edits across the three views: simplify the existing watch on Khanh’s LEFT wrist and add one small rear camera lens to the existing phone in his RIGHT hand, only where its back and that corner are visible. Work inside the existing watch and phone-back shapes. Use image 6 as the source of truth for all other pixels. Preserve the watch placement, scale and silhouette, the phone’s shape, color, position, angle and grip, and the entire approved character, props, poses, outlines, lighting, background and layout. Use the original brief below as context only. Do not rotate or reposition anything to show these details.

Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see the same drawing style and presentation. Attached image 5 is the photo reference for the haircut and all-black outfit. Use image 6 for the existing glasses and all other likeness details. Translate the hair and clothing into the drawing style of image 2. Do not copy the watch from image 5 or any of its pose, scenery, lighting, facial anatomy or realistic proportions. Attached image 7 provides the watch’s recognizable design: silver metal bracelet and rounded-square black analog dial. Use only those large shape and color cues and simplify the existing watch in image 6 to match the rest of the character sheet. Do not copy the photo’s hand or background.

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same compact head-to-body proportions, head size vs shoulders, simplified limbs, tiny mitten hands and small shoes, within the specified adult build below
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a young adult aged 25–28, drawn in the same flat style and with the same head and hand style as the girl, with his OWN slightly slender build and nervous standing pose described below. Keep the simplified game proportions. Do not make him look like a teenager, more realistic or more chibi than the references.
Do not copy their faces, hair, clothes or colors. Do not draw the train, train interior, background scenery, other characters or game UI.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes seen clearly through the glasses where visible. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The glasses rim is a continuous frame shape around each lens and never becomes a separate eyebrow stroke. Leave plain smooth forehead skin between the hairline and the frame.
R3. Use a distinct, asymmetric 7/3 side part with medium-length hair. Sweep the smaller 30 percent section gently upward from the part. Let the larger 70 percent section fall softly forward and slightly down over the upper forehead. Follow image 5 for which side carries the fuller section, and keep that handedness as the head rotates. Keep the lifted side low and rounded, the drape clear of the glasses, and the shape clean and flat. No spikes, high quiff, individual strands or even bowl-cut fringe.
R4. The large pink-rose bouquet is always supported by HIS LEFT arm against the left front of the chest. His RIGHT hand alone holds the phone at abdomen height on his right, a little forward and clear of the bouquet in views 1 and 3. Front mapping: bouquet on viewer's RIGHT, phone on viewer's LEFT. The phone's long axis is near-vertical, its top tips subtly toward him, and the blank screen faces him rather than being presented to the viewer. Never swap, mirror or duplicate either item. Left and right always refer to Khanh's own body. The one wristwatch goes only on his LEFT wrist, immediately on the hand side of the existing rolled cuff, on the wrist supporting the bouquet. In the front view it is on the viewer’s RIGHT. Anchor the case to the back of that wrist and rotate the same watch with the forearm.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character and the same held pose: same hair, glasses, watch, sleeve rolls, clothes, bouquet, phone, small shoes and proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere. The phone screen is dark and blank. The wrappers and clothing have no marks or print. The watch dial has just two simple hands. The tiny rear camera lens on the phone back is the only phone marking. No branding, logo, letters, numbers or date display.
R8. In the three-quarter view (view 1), his far RIGHT hand must be fully readable as a small mitten-hand grip holding the phone, with its outline clear of both the torso and bouquet. Place it slightly forward at abdomen height within the prescribed pose, with a small clear gap where needed. Fingers remain simplified into a single grip. His LEFT hand supports the lower wrap and is visible only where physically exposed. No extra hand and no change in which hand holds which item.
R9. AGE AND LOOK: Khanh must read at first glance as a neat, sincere and slightly nervous young adult of 25–28. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same design, pose, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height. Align the crown, eyes, glasses, collar, shoulders, rolled cuffs, bouquet top and base, phone height, trouser hems and shoe soles where physically visible. The views do not show successive movements.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would really be hidden from that angle must stay hidden or be seen only at its true foreshortened edge. Do not slide, rotate or raise a prop within his grip just to make it visible. Use the VIEW VISIBILITY list in the TASK. The only visibility adjustment is the planned forward separation of the right hand specified in R8, built into the single shared pose.
R12. SYNC CHECKLIST: use this table to check the same fixed design in every view. Rotation changes visibility only.

| Same feature | View 1 — three-quarter left | View 2 — left profile | View 3 — front |
| --- | --- | --- | --- |
| Hair | Same asymmetric 7/3 part, low lift on the smaller section and a soft drape on the fuller section, where visible | Same medium-length crown and forehead contour as they appear in left profile | Clear off-center 7/3 split, smaller section swept upward, larger section softly falling down the upper forehead |
| Glasses and eyes | Near lens full width in perspective, far lens narrower where visible, one near arm, two oval eyes with the far oval narrower | Only the near lens as naturally foreshortened, one glasses arm and one eye | Two matching soft rectangular lenses, one small bridge, two oval eyes |
| Shirt and cuffs | Black shirt visible around left-chest bouquet, short untucked hem and both lower-forearm rolls wherever exposed | Same black collar and untucked hem, near rolled left cuff where it clears the wrap | Same open black collar, untucked hem and small roll on each sleeve |
| Left wristwatch | Same small silhouette in the same place on the bouquet-side wrist, with a single silver bezel, a flat black dial and two simple hands where visible | Same watch on the near left wrist, with the bracelet and dial naturally foreshortened | Same watch on viewer’s RIGHT, with only the actual exposed dial or edge visible |
| Bouquet | Same left-arm cradle, large pink rose cluster and cream wrap overlap the left chest in perspective | Near bouquet overlaps torso in its true side silhouette, with left arm supporting it | On viewer's RIGHT, same rose cluster and tie, overlapping about half the chest |
| Phone and right hand | Existing grip and angle, with one tiny lens in the upper-left corner when reading the visible back upright | Far hand and phone remain hidden wherever occluded. Draw the camera only if that corner of the back is genuinely visible | On viewer's LEFT, same grip, height and tilt, with the same single lens in the same rear corner where visible |
| Trousers and shoes | Relaxed straight black legs and small black shoes with toes angled forward toward viewer's LEFT | Same relaxed near leg and simple near shoe with toe pointing LEFT, far lower limb hidden where it aligns | Relaxed straight black legs and both small softly rounded black shoe silhouettes facing forward |
| Finish | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours | Same flat fills and locally tinted thin contours |

CHARACTER "KHANH" (keep this design exactly the same in every image):
- Person: man, 25–28, preparing to propose, neatly dressed and sincerely nervous.
- VIBE AND BUILD: slightly slender adult with medium shoulders, about one third of the standing girl's head height taller than her at the same world scale. A compact simplified adult head, slim arms, gently straight legs, small mitten hands and small feet. Both feet are planted, knees near each other but relaxed, shoulders slightly raised, and the torso inclines slightly toward the bouquet. The head remains almost level. Nervousness comes from this restrained posture and how carefully he holds the roses. No dramatic hunch, crossed legs, or exaggerated expression.
- Face: Warm Medium Skin #C8987D, simple softly oval face with a gently narrowed lower jaw. Eyes are two small solid dark ovals #242127 looking generally forward. In front both eyes are visible and consistent in size and height. In three-quarter the eyes shift toward the turn and the far eye is narrower. In profile keep one eye at the same height. Plain skin and a simple outer face silhouette. No drawn features beyond the eyes.
- Hair: Soft Black-Brown #2E272A. A medium-length 7/3 side part modeled on image 5. Separate it into two unequal masses from a clear off-center part. The smaller 3 section is swept gently UP, forming a low rounded lift. The larger 7 section sweeps across and hangs slightly DOWN onto the upper forehead in a single soft, controlled drape, leaving skin visible above the existing glasses. Keep most of the forehead and the ears readable and the nape tidy. Draw with a few broad flat shapes. Preserve the same part, drape and length in all three views.
- Glasses: one pair, identical to image 6. Dark Charcoal #3A3537, softly squared lenses with subtly rounded lower corners, a slightly stronger continuous upper rim, fine lower rims and a small central bridge. Thin straight arms reach the ears. Clear lenses show the underlying skin fill and the two eye dots. No lens reflections, tint, glare, floating eyebrow marks or oversized frames.
- Shirt: a pressed black long-sleeved button-up in Soft Black #24232B, based on image 5, with a simple open spread collar and a subtle black-on-black placket. Wear it untucked, with a short rounded hem resting over the waistband at the upper hips. Preserve the approved single shallow turn-up on each sleeve just above the wrist, rendered in tonal Black #2E2C34. Keep the fabric flat and readable against the trousers. No jacket, tie, pocket decoration, or visible undershirt.
- Trousers: relaxed straight-leg black trousers in Deep Black #1D1D24, with a modestly wider cut like image 5. Keep the same leg lengths, stance, hems near the tops of the shoes and figure scale as image 6. Let the hem fall cleanly, with only the lines needed for two distinct leg shapes.
- Shoes: plain black #212127, matching the outfit in image 5. Keep image 6’s existing small, low, gently rounded soft silhouettes and flat bases. A subtle darker sole edge #18181E may define the base. No bulky heel, separate planes, laces, hard seams or shiny hardware. Preserve the existing shoe position and toe direction in each view.
- Bouquet: a large bunch of pink roses held in the crook of HIS LEFT arm at the left front of his chest. The left hand supports the tapered lower wrap near the tied end. Keep the compact group of rounded blooms in Soft Rose Pink #E8A4B5 with a few Dusty Rose Pink #C87592 flats. Each bloom is one or two simple soft shapes. Wrap in plain Pale Cream Kraft #E8D2B1 with at most one broad overlapping paper flap and a short subdued tie #B38D72 below the blossoms. The bouquet rises to the upper chest below the collar and covers roughly half the chest, leaving the face and glasses fully visible and the opposite shirt panel readable. The pink comes from the flowers. No petal spirals, extra decorations, printed paper or cellophane shine.
- Phone: one slim upright dark rounded rectangle #37333D held loosely by HIS RIGHT hand at abdomen height. Its near-vertical axis tips slightly back toward him. The blank face #26252E looks inward toward him and stays at the same angle relative to the right forearm in every view. Keep the entire phone silhouette, existing color and rotation. Add exactly one tiny flat near-black circular rear lens #25242A in the upper-left corner when looking straight at the upright back, inset lightly from both edges. Foreshorten it with the back plane. Show it only when that corner of the back is exposed. No camera island, second lens, ring, flash, highlight, display contents, clock digits or logo.
- Hands: small simple mitten shapes with at most one soft grip crease each. The left cradles the bouquet and the right grips the phone. Fingers do not separate into detailed anatomy.
- AGE LOOK: a young working-age adult, with a softly oval face, a defined neck, medium shoulders and an adult torso-to-leg proportion within the simplified REF style. His tidy shirt fit and softly narrowed jaw support this age. No sharp jaw sculpting, photo-real features or mature expression marks.
- Wristwatch: simplify the existing small analog watch on the back of HIS LEFT wrist, beside the existing rolled cuff. Keep its exact location, size and outer silhouette from image 6. Match the reference through a single flat silver-grey rounded-square bezel #A4A8AC, one flat near-black dial #222329, and a silver-grey bracelet suggested by at most two broad link breaks on the visible band. On the visible dial, use only two short, discreet pale hands at the existing angle. Omit ticks, minute dots, screws, crown detail, bevel lines, extra highlights, logos, dates and reflections. Keep the same bracelet and case angle in each view, following the existing wrist and its natural occlusion. Match the visual simplicity of the eyeglass frames and the cuff. Do not add a watch to the right wrist.
- No other accessories. No ring box, bag, hat, tie or jacket.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Khanh on an opaque, plain flat light-grey background #E8E8E8, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping. Align soles on one baseline and crowns at one height. Use the same standing pose and rotate the whole character with the bouquet and phone attached to their original grips.
1) Three-quarter view facing the viewer's LEFT.
2) Pure LEFT side view facing the viewer's LEFT.
3) Front view facing the viewer.

VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: show the near left ear, the glasses with the far lens narrower, the two visible oval eyes, the bouquet supported against his left chest, and a readable right-hand phone grip beside it at abdomen height. Keep the exposed shirt, both trouser legs and the simple forward-angled shoes readable. Hide the far ear.
- View 2: show only the near left ear, near glasses lens as foreshortened and its arm, one eye and the real side silhouette of the bouquet and cradle. The bouquet projects forward from the chest. Show the left cuff and hand only where exposed. The far right hand and phone remain tucked behind the near forms wherever occluded. Show a thin exposed edge only if the shared pose naturally reveals it. The near shoe points LEFT.
- View 3: show two lenses, two eyes, both ears, the exposed collar and shirt, bouquet and left hand on viewer's RIGHT, right hand and phone on viewer's LEFT, both cuffs where exposed, both trouser legs and both shoes with toes facing forward.

No extra props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) the medium-length 7/3 side part has its small section lifted and its larger section falling softly down, with the existing fine glasses unchanged; (b) the face has only small dark oval eyes behind clear lenses; (c) he reads as a slightly slender adult, 25–28, about one third of a head taller than the REF girl at a common scale; (d) the open-collar shirt, relaxed straight trousers and shoes all read as black, with the shirt untucked and its existing shallow sleeve rolls visible; (e) only his left arm supports the large bouquet and only his right hand holds the phone; (f) the blank phone and right-hand grip are readable in front and three-quarter views; (g) the bouquet does not conceal the face, glasses or whole shirt; (h) the shoes have small flat shapes and their toe directions match their views; (i) all figures share the same pose, scale, heights and baseline; (j) the opaque plain grey canvas contains only the three figures and their held items; (k) every item of R12 holds; (l) the LEFT wristwatch has the same placement and recognizable silver bracelet and black rounded-square dial, simplified into unobtrusive flat shapes; (m) the existing phone has a single tiny rear lens that appears only where that corner is visible. Everything outside these two small edit areas matches image 6.
If the proportions still differ from image 2, match its drawing style and head and hand style first while keeping the build in the card.
```
