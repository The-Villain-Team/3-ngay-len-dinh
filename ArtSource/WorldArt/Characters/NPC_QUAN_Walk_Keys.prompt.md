# NPC_QUAN_Walk (4 khung, như Báo): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm 1 ảnh:
`D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_QUAN_Stand.png`
Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\quan\GPT_A.png`
Màu đo từ Stand (752×1282), 2026-12-12.

```text
The attached image is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
He is a chubby, shy-looking university student walking along a train carriage: SHORT, slightly quick steps with a small waddle from his round body, shoulders a little drawn in, arms swinging only a little close to his body, head slightly lowered. Timid and polite, NOT sneaky. He WALKS (he does not run). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the hood ears to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same face (two small flat sleepy eye dashes), black messy hair under the hood, purple open hoodie-jacket with the HOOD UP and two cat ears on the hood, long sleeves, pale lilac buttoned shirt over a big round belly, teal lanyard with a small beige card on the chest, small round pink star pin on the jacket chest on the LEFT side of the picture, chest pocket with a few white cards on the RIGHT side of the picture, pink watch on the wrist of the arm on the RIGHT side of the picture (the arm nearer the viewer), dark trousers, off-white shoes. Nothing added, nothing missing. No bag.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), in the same dark tone as the attached image. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: jacket and hood #6C5C89, hair #3B3342, skin #F2C6B2, shirt #DFD5E8, trousers #413C50, shoes #E9DCD3, lanyard #66979F, card beige, watch pink #F8CED1. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same big head relative to the body, same round chubby build and big belly, same short legs, same jacket length, same small shoes, same mitten hands. NOT slimmer, NOT taller, NOT a bigger head, NOT more muscular, NOT chibi-er, NOT more realistic.
R5. Face: only the two small flat dark eye dashes exactly as in the attached image. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width. Only the legs, the arms, the lanyard card and a tiny up-down movement change between poses.
R7. ATTITUDE: slightly drawn-in shoulders, head a little lowered but the face still clearly visible, looking ahead toward the viewer's LEFT (NOT turned to the viewer). Timid, NOT sneaking, NOT tiptoeing, NOT crouching, NOT hunched over, NOT bouncy, NOT a cartoon waddle.
R8. ARMS: both arms hang close to the sides of the body in the jacket sleeves, small closed mitten hands, elbows slightly bent. They swing only a LITTLE, opposite to the legs: when the near leg is forward the FAR arm (left side of the picture) is a little forward and the NEAR arm (right side of the picture, with the watch) a little back; when the far leg is forward it is the other way round. Hands stay below the belly, never in front of the chest.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh. Knees soft; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R11. No cast shadow, no ground line drawn, no motion lines, no blur, no ghost images, no text, letters, numbers or logos (nothing written on the card).

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel just touching the ground in front, toe up; far foot behind on its toes; feet apart about one fifth of his height (a SHORT step). Legs cross in an X under the jacket (R9). Far arm a little forward, near arm a little back. Body at normal height, tilted very slightly toward the front leg (the small waddle).
K4 PASSING: near leg planted straight under the body, foot flat. Far foot in the air, swinging forward, lifted only a little (ankle height), right beside the near ankle. Both arms beside the body. Body at its highest (a tiny lift).
K7 CONTACT, far leg forward: far heel just touching the ground in front, toe up; near foot behind on its toes; SAME feet distance as K1. Legs form an upside-down V (R9). Far arm a little back, near arm (with watch) a little forward. Body at normal height, tilted very slightly toward the front leg.
K10 PASSING: far leg planted straight under the body, foot flat. Near foot in the air, swinging forward, lifted only a little, right beside the far ankle. Both arms beside the body. Body at its highest (a tiny lift).
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground. The lanyard card swings very slightly with each step.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) big head, round chubby body and short legs like the attached image; (e) all 4 the same character and the same size; (f) K1 legs cross in an X, K7 legs an upside-down V; (g) K1 and K7 have the same SHORT stride; in K4 and K10 the swinging foot is in the air right beside the planted ankle; (h) hood with cat ears up, star pin on the left side of the picture, pocket cards and watch on the right side; arms swing only a little; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like the attached image, only the walking pose changes.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3. Gắn: `NPC_QUAN_Walk_01..04`, thêm `NpcWalkAnimator` cho Quân trong scene (như Báo), 5 fps.
