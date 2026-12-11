# NPC_MU_BOY_Sheet: bảng thiết kế bé trai tò mò áo MU (con ông bố T1-10) (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_MU_BOY_Sheet.png` (= `fe-experiment\work\char_mu_boy\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_mu_boy\` (INPUT.md, PROMPT_01.md).
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ghế T1-09, x 24.85, thay `NPC_CROWD_09_Sit`; con của `NPC_SLEEPY_DAD` (T1-10). Bấm vào: NVC nghĩ "(Thằng bé nhìn cái gì cũng thấy lạ)" (Claude đề xuất, user sửa sau). ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** bé ~7–8, da như bố `#D49A78`, tóc đen `#2B2729` mái tua tủa; áo đấu đỏ trơn `#C8323A` cổ chữ V + viền tay trắng `#F2F0EC` (user chọn: không chữ/số/logo); short trắng; tất đen dài dưới gối `#2C2A2E`; giày đen đế trắng.
- **Đo:** 3 góc cao 836–837 px (đỉnh tóc y 96, đế giày y 933); đầu ~264 px → ~3.2 đầu (tỉ lệ trẻ em). Chiều cao game đề xuất **2.00 u** (= bé hành khách nền CROWD_03/09).
- **Ghi chú chấm:** Đạt; mái tóc ra kiểu lọn rủ hơn là "dựng tua tủa" — chấp nhận.
- **Bước dáng:** ngồi chính diện, chân đung đưa không chạm sàn hoặc chạm nhẹ, ngoái đầu nhìn quanh tò mò (đề xuất).

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_SLEEPY_DAD_Sheet.png` (bố: bố cục, màu da + tóc) · 4. `NPC_CROWD_A_Sheet.png` (bé trai bên phải: khuôn tỉ lệ trẻ em)

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_mu_boy\PROMPT_01.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is the approved character sheet of the new boy's FATHER: copy its sheet layout and drawing style; the boy has the same skin color and the same black hair color as his father, but nothing else from him. Attached image 4 shows three approved background passengers: the YOUNG BOY on the right of image 4 is the PROPORTION TEMPLATE: the new boy has exactly his head size, body proportions and height; copy nothing else from him (not his hair, clothes or colors).

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors, the same hair rendering, tiny mitten hands and small shoes
He must look like he belongs in the same game and the same scene as those characters: a boy of about 7 or 8, drawn at the same scale as the girl in image 2 and with the same child proportions as the young boy in image 4, NOT a toddler, NOT a teenager, NOT more realistic.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO beard, NO stubble, NO blush, NO wrinkles, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is a clear band of plain skin between the hair and the eyes. No hair tips that look like eyebrows.
R4. His hair is short black hair with a short spiky fringe of 4 or 5 small rounded points sticking up and slightly forward at the front; it stays the same in every view. It hugs the head, is not wider than the head, does not cover the ears.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients inside clothing, skin, hair or the outfit.
R6. All three views show the identical character: same hair, same clothes, same footwear, same outfit, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patterns, patches, badges or icons anywhere (the football shirt is completely plain: NO crest, NO number, NO name, NO sponsor, NO brand mark, NO stripes).
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the clothes or the torso. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: he must read at first glance as a lively, curious boy of about 7 or 8, the same age as the young boy in image 4. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, shoulders, hems, wrists, the outfit, footwear soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the young boy in image 4, nicely round (wide awake, curious); the same size in every view.
  (2) HAIR: short black hair with the small spiky fringe (R4).
  (3) SHIRT: the same plain red short-sleeve football shirt with a white V-neck collar and thin white sleeve cuffs, hanging just over the hips.
  (4) SHORTS, SOCKS AND SHOES: the same white sports shorts to mid-thigh, the same long black football socks to just below the knees, the same black sports shoes with white soles.
  (5) NO PROPS: no ball, no bag, no phone in any view.
R13. PROPORTIONS: he has exactly the head size, child proportions and height of the young boy on the right of image 4 (about 0.7 of the girl's height in image 2; a big head compared with his body, short torso, short thin arms and legs). Do NOT make him taller, older or more realistic, and do NOT make him a chubby toddler.

CHARACTER "MU BOY" (keep this design exactly the same in every image):
- Person: boy of about 7 or 8, the son of the man in image 3, a little football fan, skin Warm Tan #D49A78 (the same as his father).
- VIBE (most important): curious, lively, a little cheeky boy who looks around at everything: bright, wide-awake and eager. He must NOT look shy, sad, naughty-mean or sleepy. Show the vibe only with flat tools: an upright, springy stance with the chin slightly up, round wide-awake eye ovals, the spiky fringe and the bright football kit.
- BUILD: a slim small boy, the same proportions and height as the young boy in image 4 (R13).
- Face: two small solid dark Ink #28252D oval eyes only (R2), round, the same size as the young boy's eyes in image 4. No eyebrows, no nose, no mouth.
- Hair: Soft Black #2B2729 (the same as his father), short, with a small spiky fringe of 4 or 5 rounded points sticking up and slightly forward at the front, at most one broad flat shade shape (R4). Ears visible.
- Shirt: a plain short-sleeve football shirt in Football Red #C8323A with a white #F2F0EC V-neck collar and thin white #F2F0EC cuffs at the ends of the sleeves; loose fit, hanging just over the hips. Completely plain: no crest, no number, no name, no sponsor, no stripes, no logo (R7).
- Shorts: plain white #F2F0EC sports shorts to mid-thigh.
- Socks: long black #2C2A2E football socks pulled up to just below the knees.
- Shoes: small black #2C2A2E sports shoes with white #F2F0EC soles, small and simple like the shoes in image 2.
- AGE LOOK (about 7–8; keep the flat simple style of image 2, no realism):
  * Face: round with soft full cheeks, like the young boy in image 4, a small chin.
  * Eyes: round solid dark ovals the same size as the young boy's in image 4, set a little below the middle of the face.
  * Ears: small.
  * Neck: very short.
  * Shoulders: narrow.
  * Torso and legs: short torso, short thin arms and legs; the whole figure the same height as the young boy in image 4 (R13).
- Hands: both hands are the same small mitten hands as in image 2, hanging loosely at his sides; both fully visible as described in R8.
- No accessories at all (no ball, no bag, no cap, no watch, no wristband, no phone).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed with both arms down at his sides:
1) three-quarter view facing the viewer's LEFT (his LEFT side is the near side; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (his LEFT side),
3) front view.
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): both eyes (far eye slightly narrower), his left ear if not covered by hair, the front of the clothes, the red shirt with its white V-neck collar and the white cuff of the near sleeve, the white shorts, the long black socks; his right hand shown fully per R8. The far (right) ear is not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, at most ONE ear, his left arm in front, the spiky fringe pointing forward in profile, the shirt hanging just over the hips, the shorts and the long black sock of the near leg. Hisright arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears, the full white V-neck collar, both white sleeve cuffs, the white shorts and both long black socks, both hands, both feet.
Identical hair, outfit and outfit in all three, except for what is naturally hidden as listed above. No props other than the outfit, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no wrinkles, and a band of skin between the hair and the eyes; (b) the shirt is plain red with a white V-neck collar and white cuffs and has NO crest, number, name, sponsor or stripes; (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots and no patterns; (e) the outfit (red shirt, white shorts, long black socks, black shoes with white soles) is the same in all three views and he holds nothing; (f) no extra items; (g) he reads as a lively, curious boy of about 7 or 8 with exactly the head size, proportions and height of the young boy in image 4, and the same skin and hair color as his father in image 3; (h) in view 1 his right hand is fully visible like the left hand; (k) every R12 item is the same in all three views; (m) R13 proportions are respected.
If the proportions differ from the templates named above, I will ask you to redo it, so match them first.
```
