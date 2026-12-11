# NPC_SLEEPY_DAD_Sheet: bảng thiết kế ông bố ngủ gật (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi ngủ. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_SLEEPY_DAD_Sheet.png` (= `fe-experiment\work\char_sleepy_dad\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_sleepy_dad\` (INPUT.md, PROMPT_01.md).
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Bố của bé trai hành khách nền ở T1-09 (`NPC_CROWD_09_Sit`); ngồi Seat_10 toa 1 (T1-10), ngủ xổng xài, đầu ngửa nghiêng về phía con; cặp văn phòng dưới ghế. Bấm vào: NVC nghĩ "(Trông chú ngủ thật thoải mái)". ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** nam ~40, nhân viên văn phòng, đậm, bụng tròn, hiền xuề xòa; da `#D49A78`; tóc đen `#2B2729` ngắn rẽ ngôi; sơ mi công sở tay ngắn `#A9BCCB` mở 2 nút cổ, bỏ trong quần; thắt lưng đen `#2A282C` khoá xám `#A7A6A8`; quần tây xám than `#4A4A52`; giày tây đen `#2C2A2E`; cặp văn phòng nâu sẫm `#6B4A3A` khoá đồng `#B39A62` (tay TRÁI trong bảng).
- **Đo:** 3 góc cao 922–923 px (đỉnh tóc y 58, đế giày y 981); đầu ~240 px → ~3.85 đầu; bề ngang đầu chính diện 268 px. So bảng sinh viên (941 px) cùng thang → cao ~98%.
- **Ghi chú chấm:** đạt R13 (tỉ lệ). Ngôi tóc ở góc chính diện nằm lệch bên TRÁI màn hình (prompt xin bên PHẢI màn hình) — user chấp nhận; dáng sau bám theo góc chính diện của bảng.
- **Bước dáng ngủ:** ngồi chính diện xổng xài, đầu ngửa ra sau + nghiêng về bên PHẢI của ông (trái màn hình, phía con), cặp đặt trên sàn dưới ghế, mắt nhắm.

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_DOZING_STUDENT_Sheet.png` (bố cục + khuôn cỡ đầu/chiều cao, phải khác)

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_sleepy_dad\PROMPT_01.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet of another man from the same game. Image 3 has two jobs: (a) copy its sheet layout and drawing style; (b) it is the SCALE TEMPLATE: the new man has exactly the same head size and the same total height as the man in image 3. Everything else about the new man must look clearly DIFFERENT from image 3 (different age, body, hair, clothes, colors and vibe).

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those characters: a father of about 40, drawn at the same scale and with the same body template as the girl and the man in image 3, NOT a young man, NOT an old man, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO beard, NO stubble, NO moustache, NO blush, NO wrinkles, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is a clear band of plain forehead skin between the hair and the eyes. No hair tips that look like eyebrows.
R4. The hair is short, neat office-worker hair with a side parting on HIS LEFT side; it stays the same in every view. It hugs the head, is not wider than the head, does not cover the ears and does not reach the collar.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients inside clothing, skin, hair, the briefcase or the shoes.
R6. All three views show the identical character: same hair, same shirt, same belt, same trousers, same shoes, same briefcase, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patches, pens, badges or icons anywhere (the shirt pocket area is plain, the briefcase is plain).
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the shirt or the torso. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: he must read at first glance as a father of about 40: clearly older than the young man in image 3, clearly younger than an old man. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, grey hair, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, shoulders, belt, briefcase top and bottom, trouser hems, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the man in image 3, slightly flatter (a tired dad), clearly ovals, not lines; the same size in every view.
  (2) HAIR: short neat Soft Black hair with the parting on HIS LEFT side (R4).
  (3) SHIRT: the same short-sleeve Pale Steel Blue office shirt with a turned-down collar, the top two buttons open, tucked into the trousers; the sleeves end at mid upper arm.
  (4) BELT AND TROUSERS: the same black belt with a small dull grey buckle at the front, the same Charcoal trousers, the hems resting on the shoes.
  (5) BRIEFCASE: the same Dark Brown briefcase held by its top handle in his LEFT hand, hanging straight down beside his LEFT leg, in every view.
R13. PROPORTIONS: the whole figure, from the top of the hair to the shoe soles, is about 3.9 of his own head heights (head height = top of the hair to the chin), like the man in image 3. His head is the SAME size as the head of the man in image 3: NOT smaller. His sturdiness shows ONLY in WIDTH and roundness: broader, rounder shoulders, a thicker torso, a round belly and thicker arms and legs than the man in image 3. Do NOT make him heavy by shrinking the head, by making him shorter, or by adding realistic fat folds.

CHARACTER "SLEEPY DAD" (keep this design exactly the same in every image):
- Person: man, a father of about 40, an office worker on his way home with his young son, skin Warm Tan #D49A78.
- VIBE (most important): a kind, easygoing, tired dad at the end of a long work day: relaxed, a bit untidy, warm and a little funny. He must NOT look like a boss or a businessman, NOT elegant, NOT stern, NOT old, NOT sporty. Show the vibe only with flat tools: a relaxed posture with slightly rounded shoulders, the round belly, eye ovals a little flatter than round, the loosened open collar and slightly rumpled-looking but still flat-colored shirt.
- BUILD: stocky: broad, rounded shoulders (about one and a half head-widths), a thick torso with a round belly that pushes the shirt slightly forward over the belt, thick arms and legs; about half a head TALLER than the girl in image 2, exactly the same height as the man in image 3 (R13).
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth. No glasses.
- Hair: Soft Black #2B2729, short and neat with a side parting on HIS LEFT side, at most one broad flat shade shape. Ears visible.
- Shirt: a plain short-sleeve office shirt (button-up dress shirt) in Pale Steel Blue #A9BCCB with a turned-down pointed collar in the same color; the top two buttons are open, showing a small V of skin at the neck; one thin vertical button-placket line down the middle of the front, no visible buttons below the collar; tucked into the trousers. No pocket, no tie, no undershirt showing.
- Belt: a plain black belt #2A282C with a small dull grey rectangular buckle #A7A6A8 at the front.
- Trousers: plain straight dress trousers in Charcoal #4A4A52, full length, the hems resting on the shoes.
- Shoes: simple black leather office shoes #2C2A2E with flat soles, small and simple like the shoes in image 2.
- Briefcase (his only accessory): a plain, flat, rectangular office briefcase in Dark Brown #6B4A3A with rounded corners, a small top handle, one flap line across the front and one small dull brass clasp #B39A62 in the middle of the flap. It is held by its top handle in his LEFT hand, hanging straight down beside his LEFT leg; it is about as wide as his hips and about two-thirds as tall as it is wide, and its bottom hangs at about knee height. No logo, no shoulder strap, no stickers.
- AGE LOOK (about 40; keep the flat simple style of image 2, no realism):
  * Face: a little wider and fuller than the face of the man in image 3, a rounded-square jaw, the lower part of the face slightly heavy; no plump baby cheeks.
  * Eyes: two solid dark ovals the same size as the eyes of the man in image 3, a little flatter, set at the middle height of the face.
  * Ears: small.
  * Neck: short and thick.
  * Shoulders: broad and rounded.
  * Torso and legs: thick torso with a round belly, legs of normal length; the whole figure about 3.9 head heights and about half a head taller than the girl in image 2 (R13).
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; his RIGHT hand hangs loosely at his side, his LEFT hand holds the briefcase handle; both fully visible as described in R8.
- No other accessories (no tie, no watch, no glasses, no phone, no ring, no pen, no bag other than the briefcase).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed with both arms down at his sides:
1) three-quarter view facing the viewer's LEFT (his LEFT side is the near side; the briefcase hangs from his LEFT hand on the viewer's RIGHT side of his body; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (his LEFT side; the briefcase hangs from his LEFT hand in front of his left leg, seen as its flat side),
3) front view (the briefcase in his LEFT hand on the viewer's RIGHT; the hair parting on the viewer's RIGHT side of the head).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): both eyes (far eye slightly narrower), his left ear, the hair parting on the near side of the head, the front of the shirt with the open collar and the placket line, the belt buckle, the belly, the briefcase hanging from his left hand on the viewer's right side of his body showing its front with the flap and clasp; his right hand shown fully per R8. The far (right) ear is not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, ONE ear, the parting on the top-left of the head, the round belly in profile, his left arm in front, the briefcase hanging from his left hand beside his left leg showing its flat front. His right arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears, the parting on the viewer's RIGHT side of the head, the full open collar with the small V of skin, the placket line, the belt and buckle, both hands, the briefcase hanging from his LEFT hand on the viewer's RIGHT, both shoes.
Identical hair, outfit and briefcase in all three, except for what is naturally hidden as listed above. No props other than the briefcase, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no beard or stubble, no wrinkles, and a band of forehead skin between the hair and the eyes; (b) the hair parting is on his LEFT side in every view (viewer's RIGHT in the front view); (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots; (e) the briefcase is in his LEFT hand in every view (viewer's RIGHT in the front view) and is plain with no logo; (f) no extra items (no tie, no watch, no glasses, no phone); (g) he reads as a stocky, easygoing dad of about 40, clearly older than the man in image 3 and not old; (h) in view 1 his right hand is fully visible like the left hand; (k) every R12 item is the same in all three views; (m) R13: the whole figure is about 3.9 head heights, his head is as big as the head of the man in image 3, and he is as tall as him, only wider.
If the proportions still differ from image 3, I will ask you to redo it, so match image 3's head size and height first.
```
