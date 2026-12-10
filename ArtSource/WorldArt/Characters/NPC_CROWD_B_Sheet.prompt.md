# NPC_CROWD_B_Sheet: hành khách nền nhóm B (CROWD_04 trung niên, CROWD_05 bà cụ, CROWD_06 ông cụ)

- **Trạng thái:** user duyệt 2026-12-09 (vòng 01, nháp `GPT_01_B.png` ở `fe-experiment\work\char_crowd\`). Chỉ góc 3/4 hướng trái. PROPOSED.
- **Chiều cao trong game (PROPOSED, cùng thang với nhóm A):** CROWD_04 3.10 · CROWD_05 2.61 · CROWD_06 2.83.

## PROMPT_02.md

# NPC_CROWD — PROMPT_02 (nhóm B: CROWD_04, 05, 06)

Vòng 01 của nhóm B · Ba hành khách nền: đàn ông trung niên, bà cụ, ông cụ. Cùng khung với PROMPT_01. **Gửi sau khi nhóm A đạt**, đính kèm thêm ảnh nhóm A để giữ cùng kiểu.

## Ảnh đính kèm theo thứ tự

1. `REF.png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF.png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_THIEN_AN_Sheet.png` — mẫu đã duyệt; hành khách nền phải **kém nổi bật hơn** nhân vật này.
4. Ảnh nhóm A đã duyệt (`GPT_xx.png` của PROMPT_01) — cùng mức đơn giản, màu, góc nhìn và thang đo.

```text
Draw three more original Vietnamese BACKGROUND PASSENGERS for the same train game, as a matching set to the three passengers in image 4. They are extras who fill empty seats; they must read at a glance as minor, forgettable people, clearly less eye-catching than the named characters. Image 1 establishes the game's art direction; use it only for style and ignore its lighting. Match image 2 exactly in simplified proportions, tiny mitten hands, small shoes, small solid oval eyes, thin soft local-color contours and flat soft cel-shading. Image 3 is an approved named character: these passengers must look plainer, greyer and less detailed than him. Image 4 shows the approved first set of passengers: match their simplicity, muted colors, viewing angle, size and presentation exactly.

MANDATORY RULES

R1. Draw exactly three people, standing side by side in this order from viewer's left to right: (1) middle-aged man, (2) elderly woman, (3) elderly man. No other people or objects.
R2. ALL three face the same way: three-quarter view facing the viewer's LEFT, the same angle as the figures in image 4.
R3. Small solid dark oval eyes only, far eye slightly narrower. No eyebrows, lashes, eye whites, pupils, nose, mouth, wrinkles or expression marks. Calm neutral look.
R4. Neutral relaxed standing pose: feet planted, arms hanging naturally at the sides, both mitten hands empty and visible. The two elderly people stand with a slight forward stoop and rounded shoulders.
R5. Plain everyday clothes with NO prints, patterns, logos, text, stripes or trims. No bags, phones, glasses, hats, canes, jewelry, watches or props of any kind.
R6. MUTED palette: every garment is a desaturated, slightly greyed mid-tone; low contrast between top and bottom. No bright or saturated colors.
R7. Even flat fills, thin soft contours slightly darker than the fill, only a few broad shading shapes. No textures, gradients, highlights or detailed folds.
R8. Same world scale as image 4 and one baseline: all soles on the same horizontal line. Heights relative to the standing girl in image 2: middle-aged man about one fifth of a head TALLER, elderly woman about two thirds of a head SHORTER, elderly man about one quarter of a head SHORTER.
R9. Keep generous empty space between the three figures so each can be cut out separately; no overlap.

CHARACTER CARDS

1. Middle-aged man, 48–55. Solid, slightly heavy build with a soft belly. Skin #C99475. Short salt-and-pepper hair, black #3A3537 with grey #8F8A88 at the sides, close to the head. Plain muted olive-grey #7F8370 short-sleeved button shirt, untucked; grey-brown #7C7265 straight khaki trousers; dark brown shoes #4A3D36.
2. Elderly woman, 68–75. Small, thin, slightly bent. Skin #D2A086. Short soft permed grey-silver hair #B9B5B2, rounded and close to the head, ears visible. Plain dusty greyish-lilac #A79EA8 long-sleeved simple blouse with a round neck; black #343238 loose trousers to the ankle; grey #7F7D80 sandals with a heel strap.
3. Elderly man, 68–75. Thin, slightly stooped. Skin #BE8A6C. Bald on top with short silver-white hair #CFCBC6 at the sides and back. Plain pale grey-blue #A4AEB4 short-sleeved button shirt, tucked in, thin dark belt; dark brown #5A4A42 trousers; brown #7A6556 sandals with a heel strap.

TASK

Output one horizontal 3:2 image on an opaque flat light-grey #E8E8E8 background with the three full-body figures as described. Use even soft light. No scenery, labels, arrows, UI, floor marks or cast shadows. Before finishing, verify: three people, all three-quarter facing the viewer's LEFT, plain muted clothes, no accessories, empty hands, correct relative heights, one shared baseline, and the same simplicity and size as the passengers in image 4.
```
