# NPC_LIPSTICK_LADY_Sheet: bảng thiết kế chị văn phòng dặm son (T2-07) (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 06 ngày 2026-12-12. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_LIPSTICK_LADY_Sheet.png` (= `fe-experiment\work\char_lipstick_lady\GPT_06.png`, chưa hậu kỳ). Nháp + lịch sử 6 vòng: `fe-experiment\work\char_lipstick_lady\INPUT.md`.
- **Nguồn:** NPC mới do user đặt (2026-12-12), ghế **T2-07**, chỉ ngày 1 (DL-580, DL-583). Bấm vào: NVC nghĩ "(Nét đẹp trưởng thành)" (user).
- **Thiết kế duyệt:** nữ ~28, vibe gợi cảm bạo dạn (user đổi ở vòng 4): tóc đỏ dài xoã gợn sóng ngôi lệch; kính mắt mèo gọng đen tròng oval; áo chữ V đen trong blazer xám mở;
  chân váy bút chì xám than tới gối; tất đen liền (không lưới); giày cao gót đen mũi nhọn; túi hộp đen vai PHẢI; dáng đồng hồ cát. Mặt chỉ hai chấm mắt (không vẽ môi).
- **Lịch sử:** v1 bob nâu + blazer xám + sơ mi hồng → v1b đuôi gà đen (GPT_01) → v2 mái + ngôi (bỏ) → v3 ngực đầy hơn → v4 đổi vibe (tóc đỏ, áo V, tất lưới) → v5 tất đen liền + kính mắt mèo → v6 kính oval.
- **Bước dáng (INPUT §E):** ngồi chính diện, túi trên đùi, tay TRÁI cầm gương hộp phấn, tay PHẢI cầm thỏi son; khung `Look`, `Apply`, `Check`.

## Ảnh đính kèm
- Vòng 01: 1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_MUSIC_GIRL_Sheet.png`
- Vòng 03–06: chỉ ảnh của vòng trước (GPT_01 → 03, GPT_03 → 04, GPT_04 → 05, GPT_05 → 06).

## Prompt vòng 01
```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet from the same game of a young woman: copy its sheet layout, drawing style and pixel scale, but the new character must look clearly DIFFERENT from her and a little OLDER (a working woman of about 28).

Draw a new character in EXACTLY the same style as the characters in images 2 and 3. Copy them as closely as possible:
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors, the same hair rendering, tiny mitten hands and small shoes
The STANDING GIRL in image 2 is the PROPORTION TEMPLATE: the new character has her height, head size and young-adult proportions. Do not copy the faces, hair, clothes or colors of images 2 and 3, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO lips, NO lipstick color on the face, NO blush, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is a clear band of plain skin between the hair and the eyes.
R4. Her hair is black #2B2829, pulled back smoothly and tied in a sleek HIGH PONYTAIL at the back of the crown with a small black hair tie; the ponytail is straight, hangs down behind her head and ends just below the nape (above the shoulder blades). The hairline is neat with NO bangs and a slightly off-center part line on HER RIGHT side; two very short thin wisps may frame the face at the temples, ending above the jaw. BOTH ears are visible. No bob, no bun, no braid, no low ponytail. It stays the same in every view.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients.
R6. All three views show the identical character: same hair, same clothes, same shoes, same bag, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patterns, stripes, patches, badges, name tags, lanyards or icons anywhere. NO glasses, NO earrings, NO necklace, NO watch, NO phone, NO mirror, NO lipstick in her hands on this sheet.
R8. In the three-quarter view (view 1), her RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as her left hand, NOT covered or cut off by the clothes, the bag or the torso. This changes ONLY the visibility of the right hand.
R9. AGE: she must read at first glance as a neat, mature young working woman of about 28, clearly not a student. Show this ONLY through the sleek high ponytail, the blazer and pencil skirt, the low heels and a straight, composed posture. Do NOT use wrinkles or any detail not listed.
R10. SYNC: the three views are one single character turned around. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, ponytail tie, eyes, shoulders, waist, wrists, skirt hem, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle stays hidden. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes in image 3.
  (2) HAIR: black hair pulled back into a sleek HIGH ponytail at the back of the crown, both ears visible (R4).
  (3) BLOUSE: the same plain dusty-pink blouse with a small round neckline, tucked into the skirt.
  (4) BLAZER: the same plain dove-grey blazer, worn OPEN (unbuttoned), long sleeves to the wrists.
  (5) SKIRT AND SHOES: the same charcoal pencil skirt ending at the knees, the same nude low pointed heels, bare legs in skin color.
  (6) BAG: one small black boxy handbag hanging from her RIGHT shoulder by a thin strap, resting at her RIGHT hip.
R13. PROPORTIONS: the same height, head size and young-adult proportions as the standing girl in image 2; a slim, average build. Do NOT make her taller, curvier, more realistic or doll-like.

CHARACTER "LIPSTICK LADY" (keep this design exactly the same in every image):
- Person: woman of about 28, skin Light Peach #F2C7A5.
- VIBE (most important): a neat, composed office worker on her way to work, a little busy, tidy and self-assured. She must NOT look glamorous, haughty, sexy or sad. Show the vibe only with flat tools: straight back, shoulders level, head held up, hands relaxed.
- BUILD: average height, slim (R13).
- Face: two small solid dark Ink #28252D oval eyes only (R2).
- Hair: as R4.
- Blouse: plain dusty-pink #E8B9B4 blouse, small round neckline, no collar, no buttons visible, tucked into the skirt.
- Blazer: plain dove-grey #B8B5BE blazer with simple notched lapels, worn open, long sleeves ending at the wrists, hip length. No pocket emblem, no buttons drawn except one small button on each front edge.
- Skirt: plain charcoal #3A3740 pencil skirt, straight, ending at the knees.
- Legs: bare, skin color.
- Shoes: plain nude-beige #C9997E low-heeled pointed pumps, small and simple like the shoes in images 2 and 3.
- Bag: ONE small boxy black #2A2629 handbag on a thin black strap over her RIGHT shoulder, the bag resting at her RIGHT hip. Plain, no clasp logo.
- Hands: small mitten hands hanging loosely at her sides; both fully visible as described in R8.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed with both arms down at her sides:
1) three-quarter view facing the viewer's LEFT (her LEFT side is the near side; BOTH hands fully visible, including her RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (her LEFT side),
3) front view.
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: both eyes (far eye slightly narrower), her LEFT ear, the ponytail showing behind her head, the open blazer with the pink blouse showing in the middle, the skirt, both legs and both shoes; the bag strap over the far (right) shoulder and the bag partly visible at her far hip; her right hand shown fully per R8.
- View 2: ONE eye, her LEFT ear, the hair pulled back in profile with the high ponytail and its tie clearly visible at the back of the crown, hanging to just below the nape, the near (left) blazer sleeve and hand, the skirt in profile, the near leg and shoe. The bag on her right side, her right arm, right hand and right ear are hidden behind the body and are NOT drawn, except the thin strap crossing over the top of her right shoulder if it would really show.
- View 3: both eyes level and symmetric; both ears visible; the hair smooth and pulled back, the ponytail mostly hidden behind her head (only a little of it may show behind the neck); the open blazer and the pink blouse; both hands; the bag on the viewer's LEFT side at her right hip; both legs and both shoes.
No props in her hands, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no lips, no blush; (b) the hair is BLACK and tied in a sleek HIGH ponytail, both ears visible, no bangs; (c) dusty-pink blouse under an OPEN dove-grey blazer, charcoal pencil skirt to the knees, nude low heels; (d) the black bag hangs from her RIGHT shoulder only; (e) the three figures have the same height and feature heights, and nothing hidden is drawn; (f) all flat colors uniform; (g) she reads as a neat working woman of about 28, clearly a different person from image 3; (h) in view 1 her right hand is fully visible.
```

## Prompt vòng 03
```text
Attached image 1 is an approved character sheet from my game: a young office woman of about 28 shown in three views (three-quarter, side, front), wearing a pink blouse under an open grey blazer.
EDIT image 1. Change ONLY what is listed under CHANGE; every other pixel stays exactly as in image 1.

CHANGE (the same change in all three views, kept in sync)
1. Give her a slightly fuller, more adult-woman chest: the front of the pink blouse curves out a little more at chest height, as a soft, simple rounded shape, in the same flat simplified style as the rest of the body. It is a modest, natural change for a woman of about 28, NOT exaggerated, NOT tight, NOT revealing.
2. Front and three-quarter views: the pink blouse is a little wider and rounder at chest height between the open blazer fronts; the blazer fronts follow the new shape naturally and stay open. At most one short soft shading line under the chest; no extra folds, no cleavage, no neckline change.
3. Side view: the chest shows a gentle rounded curve in profile under the blazer, slightly more forward than in image 1.

KEEP EXACTLY AS IN IMAGE 1
4. The head, the hair and ponytail, the eyes, the shoulders, the waist, the hips, the arms, the hands, the skirt, the legs, the shoes, the bag and its strap, all colors, all outlines, the canvas size, and the positions and heights of all three figures. Do not crop or zoom. The neckline stays the same small round neckline, buttoned blouse stays fully covering.
5. The same thin soft outline and the same flat colors, one flat fill per area.

RULES
6. The face keeps ONLY the two small solid dark oval eyes: NO eyebrows, NO nose, NO mouth, NO blush.
7. No text, letters, logos or anything added. Same plain flat light-grey background.

Before you finish, check: (a) only the chest is a little fuller, modest and simple, the same in all three views; (b) the blouse still covers fully with the same small round neckline, blazer still open; (c) everything else identical to image 1, including the hair and the three figure heights.
```

## Prompt vòng 04
```text
Attached image 1 is a character sheet from my game: a young office woman of about 28 shown in three views (three-quarter, side, front). It sets the drawing style, the pixel scale, the layout and the body template.
EDIT image 1 to REDESIGN her look into a bold, confident, sexy office woman. Change ONLY what is listed under CHANGE; keep everything listed under KEEP.

VIBE (most important): a bold, self-assured, glamorous grown woman who knows she is attractive and enjoys it: confident and a little daring, fashionable, never shy. She is an adult office worker on her way to work, clearly about 28. Show the vibe through the outfit, the hair and a confident stance: chest up, shoulders back, the weight on one leg so the hips shift very slightly to one side. Keep it stylish and fully clothed, in the same cute, simple, flat game style; NOT vulgar, NOT a pin-up pose.

CHANGE (the same design in all three views, kept in sync: same heights in every view)
1. HAIR: long, glossy, vivid RED hair #B8322E, loose (no ponytail), with big soft waves, falling past the shoulders to the upper back; a deep side part on HER RIGHT side, the front sweeping over to HER LEFT in a smooth voluminous wave that stays ABOVE the eyes (a clear band of plain skin between hair and eyes); both ears hidden by the hair. One flat red fill with at most one slightly darker red #8E2624 shade area for the waves.
2. CHEST: a clearly fuller, curvy adult bust, drawn as soft simple rounded shapes in the same flat simplified style; waist a little more defined, hips a little rounder (hourglass figure). No exaggeration beyond a curvy adult woman.
3. TOP: replace the pink round-neck blouse with a fitted BLACK #2A2629 V-neck top with a deep but modest V neckline (ending a little above the bust line, showing only the upper chest skin; no cleavage line drawn), tucked into the skirt. The grey blazer stays open over it.
4. LEGS: sheer BLACK FISHNET tights on both legs from the skirt hem down into the shoes: a fine, even diamond net of thin black lines over the skin color, the same net size on both legs and in every view. This is the ONLY pattern allowed on the character.
5. SHOES: black #2A2629 pointed high-heel pumps (higher than in image 1, a thin heel), small and simple like the shoes in image 1.

KEEP EXACTLY AS IN IMAGE 1
6. The face with ONLY the two small solid dark oval eyes (NO eyebrows, NO nose, NO mouth, NO lips, NO blush, NO lashes), the head size, the skin color, the open dove-grey blazer, the charcoal pencil skirt and its length, the small black boxy handbag on her RIGHT shoulder, the hands, the canvas size, the layout, and the positions and heights of all three figures. Do not crop or zoom.
7. The same thin soft outline and the same flat colors style: every area one flat fill (except the fishnet lines).

RULES
8. No text, letters, numbers, logos or symbols anywhere. No jewelry, no glasses, no hearts, no sparkles. Same plain flat light-grey background.
9. Physical realism of each view: in the side view only ONE eye, the hair in profile falling down her back, her right arm and the bag body hidden behind her.

Before you finish, check: (a) long loose wavy RED hair in all three views, parted on her right, hair never touching the eyes; (b) fuller curvy bust and hourglass figure, same in every view; (c) black V-neck top under the open grey blazer, skirt unchanged; (d) black fishnet on both legs, same net size in every view; (e) black high heels; (f) face still only two eye dots; (g) she reads at first glance as a bold, confident, sexy grown woman, stylish and fully clothed; (h) all three figures still the same height and in the same place as image 1.
```

## Prompt vòng 05
```text
Attached image 1 is an approved character sheet from my game: a bold red-haired office woman shown in three views (three-quarter, side, front), wearing black fishnet tights. She must look bold, confident and sexy.
EDIT image 1. Change ONLY the tights and add the glasses as described under CHANGE; every other pixel stays exactly as in image 1.

CHANGE (the same in all three views)
1. Replace the fishnet tights with plain, OPAQUE solid BLACK tights #36323B on both legs, from the skirt hem down into the shoes: one perfectly flat, uniform black fill per leg, with NO net, NO pattern, NO skin showing through, NO shine or highlight stripe. Keep the exact same leg shapes, positions and outlines.
2. The black high-heel pumps stay as they are, in a slightly deeper black #1F1C20, with a thin outline so the shoes still read as separate from the tights.
3. GLASSES: add a pair of sleek, sexy CAT-EYE glasses: a thin glossy black #1F1C20 frame whose outer upper corners sweep up into sharp pointed wings, small and elegant, in proportion to her face. Each of her two existing eye dots sits clearly INSIDE one lens, unchanged in size and position; the lenses are fully clear (the skin shows through), with no tint, no reflection, no shine marks. A thin bridge between the lenses at the eye level; in the front view the glasses are symmetric; in the three-quarter view the far lens is slightly narrower; in the side view only the near lens and the thin arm running back to the hair are visible. The glasses sit at exactly the same height in all three views. The hair stays above the frame and never covers the eyes.

KEEP EXACTLY AS IN IMAGE 1
4. The red wavy hair, the face (still NO eyebrows, NO nose, NO mouth, NO lips), the black V-neck top, the open grey blazer, the charcoal pencil skirt, the handbag, the hands, the body shape, the colors, the outlines, the canvas size, and the positions and heights of all three figures. Do not crop or zoom. Same plain flat light-grey background.

RULES
5. No text, letters, logos, jewelry or anything else added.

Before you finish, check: (a) both legs are solid flat black tights with no net pattern in all three views; (b) the shoes still read as separate black heels; (c) black cat-eye glasses with pointed upswept corners in all three views, each eye dot inside a clear lens; (d) everything else identical to image 1.
```

## Prompt vòng 06 (đạt)
```text
Attached image 1 is an approved character sheet from my game: a bold red-haired office woman with black cat-eye glasses, shown in three views (three-quarter, side, front).
EDIT image 1. Change ONLY the shape of the glasses lenses as described under CHANGE; every other pixel stays exactly as in image 1.

CHANGE (the same in all three views)
1. Make each lens a little more OVAL and taller: a soft rounded oval about one and a half times as tall as now, with a smoothly rounded bottom edge instead of the flat narrow almond shape. The lens is still a bit wider than tall.
2. Keep the cat-eye character: the outer upper corner of each frame still sweeps up into a small pointed wing, softer and shorter than in image 1, rising from the top of the oval.
3. Same thin glossy black frame, same thin bridge, same clear lenses (skin shows through, no tint, no shine). Each eye dot stays exactly where it is, same size, sitting in the middle of its lens with a little space all around it. The glasses stay at the same height in all three views; in the side view only the near lens (now oval) and the thin arm running back into the hair.

KEEP EXACTLY AS IN IMAGE 1
4. The red wavy hair, the face (NO eyebrows, NO nose, NO mouth, NO lips), the black V-neck top, the open grey blazer, the charcoal pencil skirt, the solid black tights, the black heels, the handbag, the hands, the body, all colors, outlines, the canvas size, and the positions and heights of all three figures. Do not crop or zoom. Same plain flat light-grey background.

RULES
5. No text, letters, logos, jewelry or anything else added.

Before you finish, check: (a) both lenses are softer, taller ovals with a small upswept wing at the outer upper corner, in all three views; (b) each eye dot sits inside its lens with space around it; (c) everything else identical to image 1.
```
