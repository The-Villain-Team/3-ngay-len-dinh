# NPC_DOZING_STUDENT_Sheet: bảng thiết kế sinh viên ngủ gật (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 02 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi ngủ gật. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_DOZING_STUDENT_Sheet.png` (= `fe-experiment\work\char_dozing_student\GPT_02.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_dozing_student\` (INPUT.md, PROMPT_01.md, PROMPT_02.md, GPT_01.png).
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ngồi Seat_08 toa 1 (T1-08, ghế hành khách nền mọi ngày), ngủ gật; không tương tác riêng, bấm vào hiện suy nghĩ của nhân vật chính "(Sinh viên nước mình vất vả)". ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** nam ~19, sinh viên năm nhất thức trắng ôn thi; gầy, vai hẹp, cao hơn cô gái REF ~nửa đầu (cả người ~4 đầu, cùng khuôn bạn nam cặp đôi); tóc Soft Black `#2A272E` rối vừa ngủ dậy: bên PHẢI bẹp, bên TRÁI vểnh lọn; thun rộng cobalt `#3F5FA8` viền cổ `#F2F0EC`; jean nhạt `#8FA8C8`; vớ trắng `#F2F0EC` + dép quai hậu `#7D7A80`; balo đen to `#2C2A30` đeo sau lưng (túi trước `#45434B`). Không sách, không nón.
- **Lịch sử vòng:** vòng 01 đúng thiết kế nhưng sai tỉ lệ (~5.3 đầu, đầu nhỏ, cổ dài, tay chân que) do yêu cầu "cao lêu nghêu, cao hơn cô gái ~2/3 đầu". Vòng 02 thêm ảnh 4 (bảng bạn nam cặp đôi) làm khuôn tỉ lệ + luật R13, hạ chiều cao còn ~nửa đầu → đạt (~4.1 đầu).
- **Ghi chú chấm:** mắt vẫn hơi dẹt (gần vạch) ở góc 3/4 và chính diện; ở góc nghiêng thấy túi trước balo như một mảng bên hông; lọn tóc vểnh nhiều hơn 3 một chút. User chấp nhận cả ba.
- **Bước dáng ngồi ngủ gật:** ôm nguyên balo trước bụng, mắt nhắm, đầu gục.

## Ảnh đính kèm (vòng 02)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_QUAN_Sheet.png` (cùng phong cách, phải khác) · 4. `NPC_SLEEPY_COUPLE_BOY_Sheet.png` (khuôn tỉ lệ)

## Prompt vòng 02 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_dozing_student\PROMPT_02.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet of another student from the same game: copy its sheet layout and drawing style, but the new character must look clearly DIFFERENT from him (different body, hair, clothes, colors and vibe). Attached image 4 is another approved character sheet from the same game: it is the PROPORTION TEMPLATE. Copy its body proportions exactly (head size relative to the body, number of head heights, neck length, arm and leg thickness, hand and foot size); copy nothing else from it (not its hair, clothes, colors, bag or vibe).

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a university freshman of about 19, drawn at the same scale and with the same body template as the girl and the man in image 4, NOT a child, NOT a schoolboy, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO dark circles, NO eye bags, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is plain skin between the fringe and the eyes. The fringe tips must not look like eyebrows.
R4. The messy "just woke up" hair is ASYMMETRIC and stays the same in every view: the hair on HIS RIGHT side is pressed FLAT against the head (as if he slept on that side); on HIS LEFT side, at the upper side of the head above the ear, exactly THREE short rounded tufts stick up and out. It is still short hair: it does not cover the ears, does not reach the collar, and is NOT a girl's haircut.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients inside clothing, skin, hair or the backpack.
R6. All three views show the identical character: same hair, same tee, same jeans, same socks and sandals, same backpack, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patches or icons anywhere (the tee and the backpack are plain).
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the tee or the torso. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: he must read at first glance as a university freshman of about 19: a little older than the seated boy in image 2, younger-looking than a working adult. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair tufts, eyes, shoulders, backpack top and bottom, tee hem, wrists, jeans hems, sandal soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the man in image 4, only very slightly flatter (tired); they are clearly OVALS, NOT thin lines or slits; the same size in every view.
  (2) HAIR: right side flat, exactly three tufts on his left side (R4), the same short uneven fringe.
  (3) TEE: the same oversized cobalt tee with the same thin white collar trim, the hem at the same height (just below the hips), sleeves ending just above the elbows.
  (4) BACKPACK: the same big black backpack worn on his BACK with both straps over both shoulders; its top sits a little above his shoulder line and its bottom a little below his waist, in every view.
  (5) SOCKS AND SANDALS: white socks covering the feet and ankles, grey strap sandals with a heel strap, the same in every view.
R13. PROPORTIONS (most important fix): the whole figure, from the top of the hair to the sandal soles, is about 3.9 of his own head heights (head height = top of the hair to the chin), exactly like the man in image 4. His head is the SAME size as the head of the man in image 4 and of the girl in image 2: NOT smaller. His neck is short, like the neck of the man in image 4 (the visible part about one sixth of a head height). His thinness shows ONLY in WIDTH: narrower shoulders, a flatter torso and slightly thinner arms and legs than the man in image 4. Do NOT make him thin or tall by shrinking the head, stretching the neck, the torso or the legs, or drawing stick-thin limbs. With his head on a line with the head of the man in image 4, his feet would be on the same ground line.

CHARACTER "DOZING STUDENT" (keep this design exactly the same in every image):
- Person: young man, a university freshman of about 19, skin Warm Light #E2A98A.
- VIBE (most important): an exhausted student who stayed up all night studying for an exam: sleepy, drained, a little scruffy and a little funny. He must NOT look creepy, shifty or suspicious, NOT neat and handsome, NOT sporty. Show the vibe only with flat tools: very tired posture with dropped, slightly rounded shoulders (a light droop, NOT a hunchback), head hanging a little forward, eye ovals a little flatter than round with a blank sleepy look, the messy hair, the oversized tee and the heavy backpack.
- BUILD: thin and a little lanky, with the body proportions of image 4 (R13): narrow shoulders (about one and a quarter head-widths, a little narrower than the man in image 4), a flat thin torso, arms and legs a little thinner than his but of the same length; about half a head TALLER than the girl in image 2, the same height as the man in image 4. Clearly different from the round, short, heavy body of the student in image 3.
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth. No glasses.
- Hair: Soft Black #2A272E, short, with at most one broad flat shade shape. Messy "just woke up" hair exactly as in R4: flattened on HIS RIGHT side, three short rounded tufts sticking up and out on HIS LEFT side, a short uneven fringe of 3 or 4 rounded tips ending well above the eyes. Ears visible.
- Tee: an oversized plain short-sleeve crew-neck T-shirt in Cobalt Blue #3F5FA8 with a thin collar trim in off-white #F2F0EC, like a simple faculty uniform tee. It hangs loosely on his thin body, the hem just below the hips, the sleeves wide and ending just above the elbows. No print, no logo, no pocket.
- Jeans: straight-leg jeans in Light Denim Blue #8FA8C8, full length, the hems resting just above the socks. No rips, no visible stitching, no belt.
- Socks and sandals: plain white crew socks #F2F0EC covering the feet and ankles, worn with simple Warm Grey #7D7A80 strap sandals: a flat sole, two straps across the top of the foot and one heel strap behind the heel. The white socks are clearly visible between the straps. Small and simple like the shoes in image 2.
- Backpack (his only accessory): a big, plain black school backpack in Soft Black #2C2A30 worn on his BACK, both shoulder straps over both shoulders, the straps in the same black. The backpack body is a soft rounded rectangle, a little wider than his narrow shoulders, its top a little above his shoulder line and its bottom a little below his waist, about as deep (front to back) as his torso. One flat front pocket in Dark Grey #45434B on the back of the bag. No logo, no zipper teeth, no keychains.
- AGE LOOK (about 19; keep the flat simple style of image 2, no realism):
  * Face: a soft oval of the same size as the face of the man in image 4, a little narrower than the seated boy's round face, a soft chin; no plump baby cheeks.
  * Eyes: two solid dark ovals the same size as the seated boy's eyes, only very slightly flatter (ovals, NOT lines), set at the middle height of the face.
  * Ears: small.
  * Neck: visible, thin and SHORT, the same length as the neck of the man in image 4.
  * Shoulders: narrow and dropped.
  * Torso and legs: the same lengths as the man in image 4, only thinner; the whole figure is about 3.9 head heights and about half a head taller than the girl in image 2 (R13).
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line, hanging loosely at the ends of his long arms; both fully visible as described in R8.
- No other accessories (no book, no phone, no earphones, no watch, no glasses, no hat, no bag other than the backpack).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing with both arms hanging loosely at his sides:
1) three-quarter view facing the viewer's LEFT (his LEFT side with the three hair tufts is the near side; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (his LEFT side with the hair tufts; the backpack seen fully from the side behind his back),
3) front view (the hair tufts on his left, which is the viewer's RIGHT; the flat side of the hair on the viewer's LEFT).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): both eyes (far eye slightly narrower), his left ear, the three tufts on the near side of the head, the front of the tee with the collar trim, the left shoulder strap over the chest, the side of the backpack showing behind his back on the viewer's RIGHT; his right hand shown fully per R8. The far (right) ear, the back of the head and the front pocket of the backpack are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, ONE ear, the tufts sticking up from the top-left of the head, the left strap over the shoulder, the whole backpack in profile behind his back (its full depth visible), his left arm in front. His right arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears, the three tufts on the viewer's RIGHT side of the head and the flattened hair on the viewer's LEFT side, the full collar trim, both shoulder straps over the chest, only the outer edges of the backpack peeking out just beside both shoulders and arms (the front pocket is NOT visible), both hands, both sandals with white socks.
Identical hair, outfit and backpack in all three, except for what is naturally hidden as listed above. No props, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no dark circles, and the fringe ends above the eyes; (b) the hair is flat on his right side and has exactly three tufts on his left side in every view (viewer's RIGHT in the front view); (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots; (e) the backpack is worn on his back in every view, big, plain, black; (f) no extra items (no book, no phone, no glasses, no hat); (g) he reads as a thin, exhausted freshman of about 19, about half a head taller than the girl in image 2, clearly not like the student in image 3; (h) in view 1 his right hand is fully visible like the left hand; (k) every R12 item is the same in all three views; (m) R13: the whole figure is about 3.9 head heights, his head is as big as the head of the man in image 4, his neck is short, and his eyes are ovals, not lines.
If the proportions still differ from image 4, I will ask you to redo it, so match image 4's body proportions first (head size, number of head heights, neck length).
```
