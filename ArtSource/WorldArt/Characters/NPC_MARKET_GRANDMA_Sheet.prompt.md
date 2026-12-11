# NPC_MARKET_GRANDMA_Sheet: bảng thiết kế bà cụ đi chợ sớm (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_MARKET_GRANDMA_Sheet.png` (= `fe-experiment\work\char_market_grandma\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_market_grandma\` (INPUT.md, PROMPT_01.md).
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ghế T1-07, x 22.85, thay `NPC_CROWD_07_Sit`. Bấm vào: NVC nghĩ "(Bà đi chợ sớm thật)" (Claude đề xuất, user sửa sau). ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** bà ~70, nhỏ, còng nhẹ; tóc bạc búi sau gáy rẽ giữa; áo bà ba tay dài trơn tím nhạt `#A895B0` hàng nút cùng màu; quần lụa đen ống rộng `#2F2C33`; dép nhựa quai ngang nâu nhạt `#A98A6C`; giỏ nhựa đỏ `#C8504A` lưới ô vuông móc cẳng tay TRÁI.
- **Đo:** 3 góc cao 789–791 px (đỉnh tóc y 143–145, đế dép y 934); đầu ~225 px → ~3.5 đầu. Chiều cao game đề xuất **2.66 u** (thấp hơn cô gái REF ~nửa đầu, theo cách tính "nửa đầu ≈ 0.24 u" của các nhân vật trước).
- **Ghi chú chấm:** Đạt; giỏ có lưới ô vuông rõ hơn mô tả "vài đường" — chấp nhận.
- **Bước dáng:** ngồi chính diện, giỏ đặt trên đùi, hai tay đặt trên giỏ (đề xuất).

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_SLEEPY_DAD_Sheet.png` (bố cục + cỡ đầu, phải khác)

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_market_grandma\PROMPT_01.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet of a man from the same game: copy its sheet layout and drawing style, and draw the new character's head the SAME size as his head; everything else about the new character must look clearly DIFFERENT from him.

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors, the same hair rendering, tiny mitten hands and small shoes
She must look like she belongs in the same game and the same scene as those characters: a grandmother of about 70, drawn at the same scale and with the same body template as the girl in image 2, NOT a young woman, NOT more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO beard, NO stubble, NO blush, NO wrinkles, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is a clear band of plain skin between the hair and the eyes. No hair tips that look like eyebrows.
R4. Her hair is grey, pulled back from a centre parting into one small round bun at the back of the head; it stays the same in every view. It hugs the head, is not wider than the head, and no strands hang loose.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients inside clothing, skin, hair or the market basket.
R6. All three views show the identical character: same hair, same clothes, same footwear, same market basket, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patterns, patches, badges or icons anywhere (the clothes are plain; the basket only has the simple woven grid described below, no print).
R8. In the three-quarter view (view 1), her RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as her left hand, NOT covered or cut off by the clothes or the torso. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: she must read at first glance as a small, kind grandmother of about 70, clearly older than the girl in image 2 and the man in image 3. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, shoulders, hems, wrists, the market basket, footwear soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the girl in image 2, slightly flatter (kind, a bit sleepy-early-morning); the same size in every view.
  (2) HAIR: grey, centre parting, one small round bun at the back of the head (R4).
  (3) TOP: the same plain long-sleeve ao ba ba blouse in Faded Lilac, hip length, with its straight side slits.
  (4) TROUSERS AND SANDALS: the same wide black silk trousers to the ankles, the same light brown plastic slide sandals.
  (5) BASKET: the same red plastic market basket hanging from the crook of her LEFT arm (forearm bent up at the elbow, the two handles over her forearm), in every view.
R13. PROPORTIONS: her head is the SAME size as the head of the man in image 3 and of the girl in image 2: NOT smaller. She is small: about half a head SHORTER than the girl in image 2, with a slightly short torso, narrow sloping shoulders, and a gentle forward stoop of the upper back (a light curve, NOT a strongly bent back). Do NOT make her small by shrinking the head.

CHARACTER "MARKET GRANDMA" (keep this design exactly the same in every image):
- Person: woman, a grandmother of about 70 on her way to or from the early-morning market, skin Warm Light Tan #DDA484.
- VIBE (most important): a kind, hard-working, brisk little grandmother: simple, neat, warm. She must NOT look frail or sick, NOT grumpy, NOT rich or fancy. Show the vibe only with flat tools: a small figure with a gentle stoop, a neat bun, a plain traditional blouse, the basket on her arm.
- BUILD: small and slight, narrow sloping shoulders, a slightly short torso, thin arms and legs; about half a head SHORTER than the girl in image 2 (R13); a gentle forward stoop of the upper back.
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth, no glasses.
- Hair: Soft Grey #B9B5B2 with at most one broad flat shade shape in Warm Grey #9E9994, a centre parting, pulled back into one small round bun at the back of the head (R4). Ears visible.
- Top: a plain traditional Vietnamese ao ba ba blouse with long sleeves to the wrists, a small round neckline, a row of small buttons down the front in the same color (no contrasting buttons), hip length with short straight side slits, in Faded Lilac #A895B0. No pattern, no print, no pocket.
- Trousers: wide, loose, straight black silk trousers #2F2C33 to the ankles.
- Sandals: simple Light Brown #A98A6C plastic slide sandals with one wide strap across the top of the foot; bare feet, no socks.
- Basket (her only accessory): a classic Vietnamese red plastic market basket in Market Red #C8504A: a round-cornered rectangular open basket, wider than tall, with two curved handles on top; its sides show a simple woven grid of thin slightly darker red lines #A63F3A (a few straight lines only, no tiny detail). It hangs from the crook of her LEFT arm: her left forearm is bent up at the elbow in front of her waist and both handles rest over the forearm, the basket hanging just below. The basket is empty. About as wide as her hips.
- AGE LOOK (about 70; keep the flat simple style of image 2, no realism):
  * Face: a soft oval, slightly narrower at the chin, a little smaller-looking cheeks than the girl in image 2; no baby fat.
  * Eyes: two solid dark ovals the same size as the girl's eyes, slightly flatter, set a little below the middle of the face.
  * Ears: small.
  * Neck: short, thin.
  * Shoulders: narrow and sloping, slightly rounded forward.
  * Torso and legs: slightly short torso, thin legs; the whole figure about half a head shorter than the girl in image 2 (R13).
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; her RIGHT hand hangs loosely at her side, her LEFT hand rests near her waist with the basket handles over the forearm; both fully visible as described in R8.
- No other accessories (no hat, no conical hat, no glasses, no bag other than the basket, no jewelry, no food in the basket).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed, her right arm down at her side and her left forearm bent up in front of her waist carrying the basket (as in the character card):
1) three-quarter view facing the viewer's LEFT (her LEFT side is the near side; BOTH hands fully visible, including her RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (her LEFT side),
3) front view.
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees her LEFT side and front): both eyes (far eye slightly narrower), her left ear if not covered by hair, the front of the clothes, the red basket hanging from her left forearm in front of her waist on the near side, showing its front with the woven grid, her bun at the back of the head; her right hand shown fully per R8. The far (right) ear is not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only her LEFT side): ONE eye, at most ONE ear, her left arm in front, the bun at the back of the head clearly visible, the gentle stoop in profile, the basket hanging from her left forearm in front of her body showing its side. Herright arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears, the centre parting (the bun is hidden behind the head except maybe a small edge), the round neckline and the front buttons, the basket on her LEFT forearm on the viewer's RIGHT, both hands, both feet.
Identical hair, outfit and market basket in all three, except for what is naturally hidden as listed above. No props other than the market basket, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no wrinkles, and a band of skin between the hair and the eyes; (b) her hair is grey with a centre parting and one small bun at the back in every view where the back of the head shows; (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots and no patterns; (e) the red basket hangs from the crook of her LEFT arm in every view (viewer's RIGHT in the front view), empty, with only a simple woven grid; (f) no extra items; (g) she reads as a small, kind grandmother of about 70, half a head shorter than the girl in image 2, with a gentle stoop, her head as big as the head of the man in image 3; (h) in view 1 her right hand is fully visible like the left hand; (k) every R12 item is the same in all three views; (m) R13 proportions are respected.
If the proportions differ from the templates named above, I will ask you to redo it, so match them first.
```
