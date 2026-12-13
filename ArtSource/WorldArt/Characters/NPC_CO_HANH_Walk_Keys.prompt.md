# NPC_CO_HANH_Walk (Cô Hạnh, 4 khung, như Báo/Nhi): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm 1 ảnh:
`D:\CODE\MonHoc\ThietKeGame\Ba_Ngay_Len_Dinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_CO_HANH_Stand.png`
Lưu ảnh tải về: `D:\CODE\MonHoc\ThietKeGame\Ba_Ngay_Len_Dinh\fe-experiment\work\walk_day2\co_hanh\GPT_A.png`
Màu đo từ Stand (574×1205), 2026-12-13. Khác Nhi: hai tay ôm bao trước bụng nên **tay không đung đưa**; bước ngắn (1/5 chiều cao), người hơi đổ trước;
hình rộng (bao) nên mỗi hình cao ~740 px để vừa ô 384 px.

```text
The attached image is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for her look: drawing style, line thickness, colors, proportions, face, clothes, the bag.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
She is a working woman of about 50 carrying a big, heavy wrapped bundle along a train carriage: a careful, slightly heavy walk with SHORT steps, the upper body leaning forward a little under the weight. She WALKS (she does not run, does not shuffle her feet on the floor). She walks toward the viewer's LEFT, IN PLACE (like on a treadmill): her body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 740 px tall from the top of the cap to the soles, her hips at the horizontal center of the cell. Nothing cut off (the bundle included); figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same dark grey baseball cap worn low, short dark hair under it, the same white face mask covering nose and mouth, the same dark grey high-collar zip jacket, the same dark grey gloves, the same big off-white wrapped bundle with ONE tied knot on top, the same wide straight black trousers reaching the shoes, the same low dark shoes. Nothing added, nothing missing. No bag strap, no phone.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), slightly darker than each local color. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: cap #4C4B4D, skin around the eyes #CF9776, mask #F1EAE6, jacket and gloves #5E5D5F, bundle #DFD4CB with a few soft lighter folds, trousers #353333, shoes #333131. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same head and cap size relative to the body, same round, solid build, same long wide trousers, same small shoes, same mitten-shaped gloved hands. NOT a bigger head, NOT shorter legs, NOT chibi-er, NOT slimmer, NOT younger.
R5. Face: only two small solid dark oval eyes between the cap brim and the mask, exactly as in the attached image. NO eyebrows, NO eyelashes, NO visible nose or mouth.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width, same bundle size. Only the legs, the trouser shapes and a tiny up-down movement of the whole upper body (with the bundle) change between poses.
R7. ATTITUDE: upper body leaning forward a little (about 5 degrees), shoulders slightly rounded, head facing ahead toward the viewer's LEFT (NOT turned to the viewer). NOT running, NOT bouncy, NOT swaying the hips, NOT limping.
R8. ARMS AND BUNDLE: the arms DO NOT swing. In every pose both gloved hands keep holding the bundle against her belly EXACTLY as in the attached image (one hand supporting it from below on the left side of the picture, the other hand steadying its right side). The bundle, both arms and the hands move only together with the upper body; the bundle keeps the same shape, size, folds and knot in every pose.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket hem (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far leg partly hidden behind the near leg. The wide trousers follow each leg (two clear trouser legs). Knees soft; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R11. No cast shadow, no ground line drawn, no motion lines, no sweat drops, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel just touching the ground in front, toe up; far foot behind on its toes; feet apart about ONE FIFTH of her height (short, careful steps). Legs cross in an X under the jacket (R9). Arms and bundle as in R8. Body at normal height.
K4 PASSING: near leg planted straight under the body, foot flat. Far foot in the air, swinging forward, lifted only a little (ankle height), right beside the near ankle. Body at its highest (a tiny lift).
K7 CONTACT, far leg forward: far heel just touching the ground in front, toe up; near foot behind on its toes; SAME feet distance as K1. Legs form an upside-down V (R9). Body at normal height.
K10 PASSING: far leg planted straight under the body, foot flat. Near foot in the air, swinging forward, lifted only a little, right beside the far ankle. Body at its highest (a tiny lift).
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 740 px tall, soles on one line 40 px above the bottom, the bundle not cut off; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) head and cap size, solid build and leg length like the attached image; (e) all 4 the same character and the same size; (f) both hands hold the bundle in every pose, arms not swinging, bundle identical; (g) K1 legs cross in an X, K7 legs an upside-down V, two clear trouser legs; (h) K1 and K7 have the same short stride; in K4 and K10 the swinging foot is in the air right beside the planted ankle; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: she must look EXACTLY like the attached image, only the walking pose changes.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3. Gắn: `NPC_CO_HANH_Walk_01..04`, thêm `NpcWalkAnimator` cho Cô Hạnh trong scene, 5 fps (chậm hơn nếu user thấy vội).

## Vòng A2 (user 2026-12-13: "kiểu đi giống Báo; cô Hạnh phải bước ngắn, thấp, từ tốn"; giữ tốc độ chung 2 u/s)
Chat MỚI, đính kèm `NPC_CO_HANH_Stand.png`; lưu `fe-experiment\work\walk_day2\co_hanh\GPT_A2.png`. Bước 1/6 chiều cao, chân nhấc ~1/3 cao giày, gối gần thẳng, gần như không nhấp nhô; gắn 7 fps.

```text
The attached image is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for her look: drawing style, line thickness, colors, proportions, face, clothes, the bag.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
She is a working woman of about 50 carrying a big, heavy wrapped bundle along a train carriage: a slow, modest, careful walk with VERY SHORT, LOW steps, the feet staying close to the floor, the upper body leaning forward a little under the weight. She is NOT a young person striding: no long steps, no high knees, no swinging legs. She WALKS (she does not run, does not hop). She walks toward the viewer's LEFT, IN PLACE (like on a treadmill): her body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 740 px tall from the top of the cap to the soles, her hips at the horizontal center of the cell. Nothing cut off (the bundle included); figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same dark grey baseball cap worn low, short dark hair under it, the same white face mask covering nose and mouth, the same dark grey high-collar zip jacket, the same dark grey gloves, the same big off-white wrapped bundle with ONE tied knot on top, the same wide straight black trousers reaching the shoes, the same low dark shoes. Nothing added, nothing missing. No bag strap, no phone.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), slightly darker than each local color. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: cap #4C4B4D, skin around the eyes #CF9776, mask #F1EAE6, jacket and gloves #5E5D5F, bundle #DFD4CB with a few soft lighter folds, trousers #353333, shoes #333131. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same head and cap size relative to the body, same round, solid build, same long wide trousers, same small shoes, same mitten-shaped gloved hands. NOT a bigger head, NOT shorter legs, NOT chibi-er, NOT slimmer, NOT younger.
R5. Face: only two small solid dark oval eyes between the cap brim and the mask, exactly as in the attached image. NO eyebrows, NO eyelashes, NO visible nose or mouth.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width, same bundle size. Only the legs, the trouser shapes and a tiny up-down movement of the whole upper body (with the bundle) change between poses.
R7. ATTITUDE: upper body leaning forward a little (about 5 degrees), shoulders slightly rounded, head facing ahead toward the viewer's LEFT (NOT turned to the viewer). Almost NO up-down movement of the body (at most 1 percent of her height). NOT running, NOT bouncy, NOT striding, NOT swaying the hips, NOT limping.
R8. ARMS AND BUNDLE: the arms DO NOT swing. In every pose both gloved hands keep holding the bundle against her belly EXACTLY as in the attached image (one hand supporting it from below on the left side of the picture, the other hand steadying its right side). The bundle, both arms and the hands move only together with the upper body; the bundle keeps the same shape, size, folds and knot in every pose.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket hem (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far leg partly hidden behind the near leg. The wide trousers follow each leg (two clear trouser legs). Knees almost straight, only slightly bent; the legs stay close together and nearly vertical; the planted foot is flat on the ground line. The trouser legs only part a little.
R10. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R11. No cast shadow, no ground line drawn, no motion lines, no sweat drops, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel just touching the ground in front, toe up; far foot behind on its toes; feet apart only about ONE SIXTH of her height, heel to heel (short, low steps: much shorter than a normal adult stride). The back foot is NOT raised high: only its heel lifts a little, the toe stays on the floor. Legs cross in an X under the jacket (R9). Arms and bundle as in R8. Body at normal height.
K4 PASSING: near leg planted straight under the body, foot flat. Far foot just off the floor (the sole lifted only about one third of the shoe height, NOT higher), flat, right beside the near ankle, NOT behind the body. Body at the same height as in K1 (almost no lift).
K7 CONTACT, far leg forward: far heel just touching the ground in front, toe up; near foot behind with only its heel lifted a little; SAME short feet distance as K1. Legs form an upside-down V (R9). Body at normal height.
K10 PASSING: far leg planted straight under the body, foot flat. Near foot just off the floor (sole lifted only about one third of the shoe height), flat, right beside the far ankle, NOT behind the body. Body at the same height as in K7 (almost no lift).
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 740 px tall, soles on one line 40 px above the bottom, the bundle not cut off; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) head and cap size, solid build and leg length like the attached image; (e) all 4 the same character and the same size; (f) both hands hold the bundle in every pose, arms not swinging, bundle identical; (g) K1 legs cross in an X, K7 legs an upside-down V, two clear trouser legs; (h) K1 and K7 have the same SHORT stride (about one sixth of her height); in K4 and K10 the swinging foot is only just off the floor right beside the planted ankle, NOT lifted behind; the legs stay close and nearly straight; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: she must look EXACTLY like the attached image, only the walking pose changes.
```

## Kết quả đang dùng (2026-12-13)
- Vòng A (bước dài kiểu Báo) bị user bác. Vòng A2 → `GPT_B.png`; khung 3 (K7) lỗi chân → prompt `PROMPT_B_fix3.txt` (sửa chân khung 3) → `GPT_C.png` = `NPC_CO_HANH_Walk_Keys.png`, dùng cả 4 khung của GPT_C.
- Hậu kỳ: alpha = (a − 170)/78 (ChatGPT trả alpha bán trong suốt), `cut_walk_frames.py --grid=1x4` (canvas 370 × 756, pivot (0.5, 0.0086)), màu kéo về Stand (tối / xám / da).
- Unity: `NPC_CO_HANH_Walk_01..04`, **PPU 274.3** (passing cao = Stand 2.738 u, nhích 1.5 % vì đầu walk to hơn ~3 %), `NpcWalkAnimator` trên `NPC_CO_HANH` (sao chép thông số Nhi), **4 fps** (user: chậm dần 7 → 5 → 4; có thể chỉnh tiếp). Tốc độ đi giữ chung 2 u/s (user).
- Nhún (user duyệt 2026-12-13): khung 2 và 4 (passing) nâng phần trên hông lên 7 px (≈1 % chiều cao), giãn dải đùi (60–80 % chiều cao hình) để nối liền; khung 1, 3 giữ nguyên. Áp dụng cho các walk ngày 2 tiếp theo.
