# NPC_CO_LAN_Walk (4 khung, như Cô Hạnh): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm `Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_CO_LAN_Stand.png`. Lưu `fe-experiment\work\walk_day2\co_lan\GPT_A.png`.
Màu đo từ Stand (370×1193), 2026-12-13. Kiểu đi: bà cụ đi chậm, hơi khom, bước ngắn thấp (1/6 chiều cao) như Cô Hạnh; tay trái hình xách túi đung đưa nhẹ, tay kia vung rất ít (PROPOSED). Hậu kỳ: nhún 7 px ở khung 2, 4.

```text
The attached image is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for her look: drawing style, line thickness, colors, proportions, face, clothes, the bag.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
She is a small, thin grandmother of about 70 walking slowly along a train carriage, carrying a plastic bag of fruit: a slow, gentle, slightly stooped walk with SHORT, LOW steps, the feet staying close to the floor, head a little forward. NOT a young person striding: no long steps, no high knees. NOT limping, NOT using a cane. She WALKS (she does not run, does not hop). She walks toward the viewer's LEFT, IN PLACE (like on a treadmill): her body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 800 px tall from the top of the hair to the soles, her hips at the horizontal center of the cell. Nothing cut off (the bag included); figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same silver-grey hair with a side-swept fringe and a low bun at the nape, the same mint-green long-sleeved Vietnamese blouse (ao ba ba) with a row of round buttons down the front and side slits, the same wide dark brown trousers, the same light brown strap sandals, the same transparent plastic bag with a yellow mango, an orange and a green guava inside, held in the hand on the LEFT side of the picture. Nothing added, nothing missing. No cane, no hat, no glasses.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), slightly darker than each local color. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: hair #D8CCC8, skin #ECB48C, blouse #A4BCAC, trousers #644C44, sandals #AC8464, bag transparent with a light grey outline. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same big round head relative to the body, same small thin build, same blouse length, same wide trousers, same small feet, same mitten-shaped hands. NOT a bigger head, NOT shorter legs, NOT chibi-er, NOT taller, NOT younger.
R5. Face: only two small solid dark oval eyes, exactly as in the attached image. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO wrinkles drawn.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width, same bag size. Only the legs, the trouser shapes, the free arm, the bag and a tiny up-down movement of the upper body change between poses.
R7. ATTITUDE: slightly stooped, shoulders a little rounded, head a little forward, facing ahead toward the viewer's LEFT (NOT turned to the viewer). Almost NO up-down movement of the body. NOT bouncy, NOT striding, NOT swaying the hips, NOT limping.
R8. ARMS AND BAG: the arm on the LEFT side of the picture hangs down and holds the bag by its handles; the bag hangs below the hand and sways only a LITTLE (a few degrees) with the steps, keeping the same shape, size and fruit. The other arm (on the RIGHT side of the picture) hangs relaxed beside the body and swings only a LITTLE, opposite to the legs. Hands stay at hip height.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the blouse hem (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far leg partly hidden behind the near leg. The wide trousers follow each leg (two clear trouser legs). Knees slightly bent; the legs stay close together; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R11. No cast shadow, no ground line drawn, no motion lines, no sweat drops, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel just touching the ground in front, toe up; far foot behind; feet apart only about ONE SIXTH of her height (short, low steps). The back foot is NOT raised high: only its heel lifts a little, the toe stays on the floor. Legs cross in an X under the blouse (R9). Free arm a little forward, bag as in R8. Body at normal height.
K4 PASSING: near leg planted under the body, foot flat. Far foot just off the floor (the sole lifted only about one third of the sandal height), flat, right beside the near ankle, NOT behind the body. Free arm beside the body.
K7 CONTACT, far leg forward: far heel just touching the ground in front, toe up; near foot behind with only its heel lifted a little; SAME short feet distance as K1. Legs form an upside-down V (R9). Free arm a little back. Body at normal height.
K10 PASSING: far leg planted under the body, foot flat. Near foot just off the floor (sole lifted only about one third of the sandal height), flat, right beside the far ankle, NOT behind the body. Free arm beside the body.
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 800 px tall, soles on one line 40 px above the bottom, the bag not cut off; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) head size, thin build and leg length like the attached image; (e) all 4 the same character and the same size; (f) the bag is held in the hand on the LEFT side of the picture in every pose, same bag and fruit, only a small sway; the other arm swings only a little; (g) K1 legs cross in an X, K7 legs an upside-down V, two clear trouser legs; (h) K1 and K7 have the same SHORT stride (about one sixth of her height); in K4 and K10 the swinging foot is only just off the floor right beside the planted ankle; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: she must look EXACTLY like the attached image, only the walking pose changes.
```

## Kết quả đang dùng (2026-12-13, user duyệt)
- GPT_A bước quá dài (≈1/3 chiều cao) → sửa trong cùng chat bằng prompt "chỉ đổi chân, bước ≈1/7" → `GPT_B.png` = `NPC_CO_LAN_Walk_Keys.png`.
- Hậu kỳ: alpha (a − 150)/98, `cut_walk_frames.py --grid=1x4` (canvas 316 × 771, pivot (0.5, 0.00843)), khớp màu mềm theo 5 vùng (tóc, da, áo, quần, dép), nhún 7 px ở khung 2, 4.
- Unity: PPU 320.6 (cao = Stand 2.358 u); `NpcWalkAnimator` (thông số Nhi) **2.5 fps**; `NpcActor._walkSpeedScale` **0.6** (user: "già rồi, đi chậm hơn"; tốc độ riêng 1.2 u/s).
