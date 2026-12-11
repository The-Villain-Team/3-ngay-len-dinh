# NPC_SLEEPY_COUPLE_GIRL_Sheet: bảng thiết kế bạn nữ cặp đôi ngủ (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngủ chung với bạn nam (`NPC_SLEEPY_COUPLE_BOY`). Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_SLEEPY_COUPLE_GIRL_Sheet.png` (= `fe-experiment\work\char_couple_girl\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_couple_girl\`.
- **Nguồn:** NPC mới do user đặt (2026-12-11). Ngồi ghế thứ hai đầu toa (bên PHẢI màn hình), ngủ, tựa đầu vào vai TRÁI bạn nam; không tương tác riêng. ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** nữ ~21, cá tính, đường phố; tóc wolf cut ngang vai, lớp trên Soft Black `#2A2630`, lớp dưới teal `#3F9A96`; choker đen; 3 khuyên bạc `#C9CCD1` chỉ ở tai TRÁI (1 vòng dái tai + 2 chấm vành tai); áo khoác dù xám than `#4A4A52` mặc mở (bo `#3B3B42`); croptop đỏ đô `#8A3E50` dài tới cạp (không hở bụng); quần túi hộp ô liu `#5C6146`; boot đế dày `#2E2A2C`/`#4A4446`.
- **Ghi chú chấm:** đạt R1–R12 (khuyên đúng tai trái ở cả 3 góc, teal chỉ ở lớp dưới, túi hộp đúng chỗ). Bảng tự co theo khung nên cao bằng bảng bạn nam; chênh chiều cao (thấp hơn ~nửa đầu) sẽ đặt ở bước dáng ngủ.
- **Bước dáng ngủ:** tai nghe dây dùng chung (cô đeo tai PHẢI), mắt nhắm.

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_SLEEPY_COUPLE_BOY_Sheet.png`

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_couple_girl\PROMPT_01.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is the approved character sheet of her boyfriend from the same game: copy its sheet layout, its scale and its drawing style exactly, but the new character must look clearly DIFFERENT from him.

Draw a new character in EXACTLY the same style as the two characters in image 2 and the boy in image 3. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
She must look like she belongs in the same game and the same scene as those characters: a young adult woman of about 21, drawn at the same scale and with the same body template as the girl in image 2, NOT a child, NOT a teenager, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO lipstick, NO blush, NO cheek marks, NO eyeliner, NO lines or strokes above the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: the fringe ends clearly ABOVE the eyes, with a visible band of plain skin between the fringe tips and the eyes. No strand of hair crosses or touches the eyes. The fringe tips must not look like eyebrows.
R4. TWO-TONE HAIR: the top layer is Soft Black; the teal color is ONLY the hidden under-layer. Teal shows only (a) as the lower layer peeking out under the black top layer at both sides of the head, from about ear level down to the shoulders, and (b) at the ends of the hair at the back of the neck. The crown, the top of the head and the fringe are always black, never teal. The teal is a calm muted teal, NOT neon, NOT glowing, NOT blue, NOT green. It is NOT a pink bob and NOT fully dyed hair.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no shine on the jacket or boots, no burnt-out highlights, no gradients inside clothing, skin or hair (the black-to-teal change is a clear flat shape boundary, not a gradient).
R6. All three views show the identical character: same hair shape and colors, same jacket, top, choker, cargo trousers, boots and earrings, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patches or icons anywhere.
R8. In the three-quarter view (view 1), her RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as her left hand, NOT covered or cut off by the jacket or the torso. Her right arm hangs down slightly apart from the body with a small gap between hand and hip. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: she must read at first glance as a young adult woman of about 21: about the same age as the girl in image 2 and the boy in image 3, NOT a schoolgirl, NOT a child, NOT older. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use makeup, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, earrings, choker, shoulders, jacket hem, wrists, cargo pockets, trouser hems, boot soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2.
  (2) HAIR: the same shaggy layered wolf-cut silhouette, the same black top and fringe, the same teal under-layer showing at the same places (R4).
  (3) EARRINGS: ONLY on her LEFT ear: one small silver hoop on the earlobe and two tiny silver studs higher up on the outer rim of the ear. Her RIGHT ear has NO earrings. The left ear's lower half is visible below the hair so the earrings show wherever the left ear is visible.
  (4) CHOKER: one thin plain soft black band snug around the middle of the neck, no pendant.
  (5) JACKET: always worn OPEN, the burgundy top visible as a vertical strip between the two front edges in the front and three-quarter views; the same darker cuff and hem bands.
  (6) CARGO TROUSERS: one flat rectangular cargo pocket on the OUTER side of each thigh, at the same height.
  (7) BOOTS: the same chunky boots with the same thick sole.

CHARACTER "COUPLE GIRL" (keep this design exactly the same in every image):
- Person: young adult woman of about 21, skin Warm Light Peach #E8AE92.
- VIBE (most important): cool, confident, a little nonchalant, street style; she clearly has her own taste and attitude, and is the more outgoing one of the couple. She must NOT look angry, aggressive, punk-scary or rebellious, NOT childish or cute-girly, and NOT like a model. Show the vibe only with flat tools: chin very slightly raised, shoulders relaxed and slightly back, weight a little more on one leg, eye ovals a little flatter (wider than tall) with a calm, slightly bored look, the oversized jacket and chunky boots.
- BUILD: slim and compact, ordinary female build, shoulders about one and a quarter head-widths; exactly the same height as the girl in image 2, so about half a head SHORTER than the boy in image 3. Relaxed standing posture, both arms hanging loosely.
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth, no makeup. No glasses.
- Hair: a shoulder-length WOLF CUT: shaggy, choppy layers with soft rounded volume at the crown, shorter layers framing the face around cheek level, and longer tapered pointed ends that reach the top of the shoulders. A short choppy fringe of 3 or 4 rounded pointed tips that ends above the eyes (R3). Top layer Soft Black #2A2630; under-layer muted Teal #3F9A96 showing only as described in R4. At most one broad slightly lighter flat shape on the black top layer, no shiny streaks. On her LEFT side the hair falls behind the upper ear so the lower half of the LEFT ear and its earrings are visible; on her RIGHT side the hair covers the ear down to the lobe. The hair is a little wider than the head because of its layers, but never wider than her shoulders.
- Earrings: on her LEFT ear only, in Silver #C9CCD1: one small hoop on the earlobe and two tiny round studs on the outer rim above it. Small and subtle, no bigger than the eye dots.
- Choker: one thin plain band in Soft Black #2A2630 snug around the middle of the neck, no pendant, no buckle.
- Top: a plain short-sleeve cropped T-shirt in Muted Burgundy #8A3E50 that ends exactly at the high waistband of the trousers (no bare belly). Plain round neckline, no print.
- Jacket: an oversized, boxy nylon windbreaker jacket in Charcoal #4A4A52, worn OPEN, hem at the hip, long sleeves that end at the wrist with slightly gathered cuffs, a simple small stand collar. The two front edges, the cuffs and the hem band are simple flat bands in a darker Charcoal #3B3B42. Matte, no shine, no zipper teeth drawn, no pockets drawn, no logo.
- Trousers: high-waisted, wide-leg cargo trousers in Dark Olive #5C6146, full length, the hem resting on the boots. One flat rectangular cargo pocket with a flat flap on the outer side of each thigh, in the same olive with a thin darker outline #4C513A. Almost no folds.
- Boots: chunky lace-less ankle boots in Warm Black #2E2A2C with a thick flat platform sole in Dark Warm Grey #4A4446; a little bigger than the girl's shoes in image 2 but still small and simple.
- AGE LOOK (about 21; keep the flat simple style of image 2, no realism):
  * Face: a soft oval like the girl in image 2, a slightly more defined, slightly pointed chin; no plump baby cheeks.
  * Eyes: two solid dark ovals the same size as the girl's eyes in image 2, a little flatter, set at the middle height of the face.
  * Ears: small.
  * Neck: visible, slim (the choker sits on it).
  * Shoulders: slim, under the boxy jacket that makes the upper body look a little wider.
  * Torso and legs: the same as the girl in image 2; the wide trousers make the legs look straight and solid.
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; both fully visible as described in R8.
- No other accessories (no earphones, no headphones, no bag, no phone, no watch, no bracelet, no rings, no hair clip, no hat, no glasses, no right-ear earrings).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out exactly like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing with both arms hanging at her sides:
1) three-quarter view facing the viewer's LEFT (her LEFT ear with the earrings is on the near side and visible; BOTH hands fully visible, including her RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (her LEFT ear with the earrings visible),
3) front view (her LEFT ear with the earrings is on the viewer's RIGHT side, because that is her left).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees her LEFT side and front): both eyes (far eye slightly narrower), the lower half of her left ear with the hoop and two studs, the teal under-layer at the near side and the hair ends, the choker, the open jacket with the burgundy strip, the near cargo pocket on her left thigh, both boots; her right hand shown fully per R8. The back of the head and the far (right) cheek and ear are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only her LEFT side): ONE eye, ONE ear (the left one) with the hoop and two studs, the teal under-layer under the black layer at the side and at the ends behind the neck, the choker seen from the side, the jacket from the side, the left cargo pocket on the outer thigh, the near boot in front. Her right arm, right hand, right eye, right ear and the right cargo pocket are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric; her LEFT ear's lower half with the earrings on the viewer's RIGHT; her RIGHT ear (viewer's LEFT) covered by hair down to the lobe with NO earrings; the teal under-layer peeking out on both sides below ear level; the full choker; the full open jacket with the burgundy strip down the middle; both cuffs, both hands; both cargo pockets seen at the outer edges of the thighs; both boots.
Identical hair, outfit and earrings in all three, except for what is naturally hidden as listed above. No props, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no makeup, and the fringe ends above the eyes with plain skin between; (b) the hair is a shaggy shoulder-length wolf cut, black on top, with teal ONLY on the under-layer as in R4, not neon; (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm, hand or pocket in the side view); (d) all flat colors uniform with no spots and no shine; (e) earrings ONLY on her LEFT ear (viewer's RIGHT in the front view), none on the right ear; (f) no extra items (no earphones, no bag, no watch); (g) she reads as a cool, confident young woman of about 21, same height as the girl in image 2 and about half a head shorter than the boy in image 3, not a child, not angry; (h) in view 1 her right hand is fully visible like the left hand; (k) every R12 item is the same in all three views.
If the proportions still differ from image 2, I will ask you to redo it, so match image 2's body proportions first.
```
