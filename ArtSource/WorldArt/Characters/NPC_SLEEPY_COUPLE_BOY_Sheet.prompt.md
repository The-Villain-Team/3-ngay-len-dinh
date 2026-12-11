# NPC_SLEEPY_COUPLE_BOY_Sheet: bảng thiết kế bạn nam cặp đôi ngủ (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngủ chung với bạn nữ (`NPC_SLEEPY_COUPLE_GIRL`). Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_SLEEPY_COUPLE_BOY_Sheet.png` (= `fe-experiment\work\char_couple_boy\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_couple_boy\` (INPUT.md, PROMPT_01.md).
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ngồi ghế đầu toa bên TRÁI màn hình, ngủ, bạn gái tựa đầu vào vai TRÁI của cậu; không tương tác riêng, bấm vào chỉ hiện suy nghĩ của nhân vật chính. ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** nam ~22, mảnh, vai hơi xuôi, vibe hiền lành; tóc nâu sẫm `#4A3630` bông mềm, mái trên mắt; cardigan sage `#A3B59A` mặc mở (bo `#8EA384`), thun kem `#F3E6D3`, kaki be `#CDB896`, giày vải `#F2ECE2`; túi tote đất nung `#C27C5E` cầm tay TRÁI.
- **Ghi chú chấm:** đạt R1–R12; trông hơi trẻ (gần 18–20) so với dự kiến 22, user chấp nhận. Tóc có một vệt sáng trên đỉnh (R5 chỉ cho mảng tối) — chấp nhận.
- **Bước dáng ngủ:** thêm tai nghe dây dùng chung (cậu đeo tai TRÁI), ôm túi tote trước bụng, mắt nhắm.

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_KHANH_Sheet.png` (cùng phong cách, phải khác)

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_couple_boy\PROMPT_01.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet from the same game: it shows the sheet layout and the same drawing style, but the new character must look clearly DIFFERENT from that man.

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a young adult of about 22, drawn at the same scale and with the same body template as the girl, NOT a child, NOT a teenager, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: the fringe ends clearly ABOVE the eyes, with a visible band of plain skin between the fringe tips and the eyes. No strand of hair crosses or touches the eyes. The fringe tips must not look like eyebrows.
R4. The hair is a clearly MASCULINE short-to-medium boy's haircut: short tapered nape, hair covering only the upper half of each ear. It is NOT a bob, NOT a bowl cut, NOT long curtains, NOT reaching the jaw or the collar.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin, hair or the bag.
R6. All three views show the identical character: same hair shape, same cardigan, same tee, same trousers, same shoes, same tote bag, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints or icons anywhere (the tote bag is plain).
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the cardigan or the torso. His right arm hangs down slightly apart from the body with a small gap between hand and hip. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: he must read at first glance as a young adult of about 22: older than the seated boy in image 2, NOT a schoolboy, and NOT as mature as the man in image 3. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, stubble, beard, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, shoulders, cardigan hem, wrists, bag bottom, trouser hems, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2.
  (2) HAIR: the same soft fluffy rounded masses, the same fringe height above the eyes, the same ear coverage (upper half of the ear hidden, lower half and earlobe visible), the same short tapered nape.
  (3) CARDIGAN: always worn OPEN, the cream tee visible as a vertical strip between the two front edges in the front and three-quarter views; the same slightly darker ribbed hem band, cuffs and front edges.
  (4) TOTE BAG: always held by both of its handles in his LEFT hand, hanging straight down beside his left thigh, the bag bottom always at the same height (a little above the knee).
  (5) SHOES: the same off-white canvas shoes with a thin sole line.

CHARACTER "COUPLE BOY" (keep this design exactly the same in every image):
- Person: young adult man of about 22, skin Warm Light #EDB89C.
- VIBE (most important): gentle, kind, soft-spoken, a little shy; the kind of quiet, tidy boyfriend everyone trusts. He must NOT look cool, edgy, sporty, confident or idol-handsome, and NOT sloppy or creepy. Show the vibe only with flat tools: slightly sloping relaxed shoulders, head tilted a little forward and slightly to one side, soft rounded eye ovals with a calm, friendly look, loose comfortable clothes.
- BUILD: slim, slightly narrow and gently sloping shoulders (about one and a quarter head-widths), flat chest and belly, arms and legs of ordinary length; about half a head taller than the girl in image 2. Relaxed standing posture, a very slight forward lean of the head, both arms hanging loosely.
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth. No glasses.
- Hair: Warm Dark Brown #4A3630 (clearly brown, NOT black), with at most one broad slightly darker flat shade shape #3A2A26. Soft, fluffy, rounded masses with a little volume on top, like freshly washed hair. A thin, airy fringe made of 3 or 4 soft rounded tips that ends above the eyes (R3). The sides fall softly over the upper half of each ear; the nape is short and tapered (R4). The hair hugs the head and is only slightly wider than the head because of its fluffiness.
- Tee: plain round-neck T-shirt in Warm Cream #F3E6D3, seen only between the open cardigan edges and at the neckline.
- Cardigan: loose, slightly oversized long-sleeve knit cardigan in Sage Green #A3B59A, worn OPEN, hem at the upper thigh, plain front edges with no visible buttons. The ribbed hem band, the two ribbed cuffs and the two front edges are simple flat bands in a slightly darker Sage #8EA384. The sleeves are a little long and end at the wrist, covering the wrist but not the hands. No pockets drawn, no pattern.
- Trousers: straight-leg chinos in Beige #CDB896, full length, a clean hem just above the shoes, almost no folds.
- Shoes: simple low canvas shoes in off-white #F2ECE2 with a thin warm grey sole #CFC6BA, small and simple like in image 2.
- Tote bag (his only accessory): a plain medium-size canvas tote bag in Dusty Terracotta #C27C5E, a soft rectangle about as wide as his torso and about as tall as from his hip to a little above his knee, with two thin shoulder handles in the same color. He holds both handles in his LEFT hand, so the bag hangs straight down beside his left thigh, its flat front face toward the outside of his body. The bag is soft and slightly rounded at the bottom corners, flat fill, no print, no logo, no pocket, no zipper.
- AGE LOOK (about 22; keep the flat simple style of image 2, no realism):
  * Face: a soft oval, slightly longer than the seated boy's round face, with a soft rounded chin; gentle, not angular. No plump baby cheeks.
  * Eyes: two solid dark ovals, slightly smaller than the seated boy's eyes, a little rounder and softer than the eyes of the man in image 3, set at the middle height of the face.
  * Ears: small.
  * Neck: visible, slim.
  * Shoulders: narrow-ish and gently sloping, under the loose cardigan.
  * Torso and legs: a little longer than the seated boy's; the whole figure is about half a head taller than the girl in image 2.
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; his left hand closes around the bag handles; both hands fully visible as described in R8.
- No other accessories (no earphones, no headphones, no watch, no glasses, no necklace, no backpack, no phone, no hat).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing with both arms hanging at his sides and the tote bag in his LEFT hand:
1) three-quarter view facing the viewer's LEFT (the tote bag in his left hand is on the near side, in front of his left thigh; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (the tote bag hangs beside his near left leg),
3) front view (the tote bag in his left hand is on the viewer's RIGHT side, because that is his left).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): both eyes (far eye slightly narrower), his left ear half covered by hair, the open cardigan with the cream tee strip, his left hand holding the tote bag with the bag's front face visible, his right hand shown fully per R8. The back of the head and the far (right) cheek and ear are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, ONE ear half covered by hair, the cardigan seen from the side (the tee shows only as a thin sliver at the front edge if at all), his left arm in front holding the tote bag seen from its side as a thin soft shape with its handles. His right arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears with the upper halves covered by hair, the full open cardigan with the cream tee strip down the middle, both cuffs, both hands, the tote bag hanging from his left hand on the viewer's RIGHT, both shoes.
Identical hair, outfit and tote bag in all three, except for what is naturally hidden as listed above. No props other than the tote bag, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, and the fringe ends above the eyes with plain skin between; (b) the hair is brown, soft and fluffy, covers only the upper half of the ears, with a short nape, and is clearly a boy's haircut, not a bob; (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots; (e) the tote bag is in his LEFT hand in every view (viewer's RIGHT in the front view) and is plain with no print; (f) no extra items (no earphones, no watch, no glasses); (g) he reads as a gentle young man of about 22: slim, sloping shoulders, soft face, about half a head taller than the girl in image 2, not a teenager and not cool or sporty; (h) in view 1 his right hand is fully visible like the left hand; (k) every R12 item is the same in all three views.
If the proportions still differ from image 2, I will ask you to redo it, so match image 2's body proportions first.
```
