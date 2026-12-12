# PLAYER_Walk (4 khung, như Báo): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm 2 ảnh theo thứ tự:
1. `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\PLAYER_Stand.png` (diện mạo)
2. `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\PLAYER_Walk_01.png` (dáng đi đã duyệt: tay nắm quai balo)

Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\player\GPT_A.png`

```text
Attached image 1 is the approved in-game standing sprite of my playable character (three-quarter view facing the viewer's LEFT). It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes.
Attached image 2 is one approved frame of his previous walk. Use it ONLY for his walking attitude and for how his near hand holds the backpack strap. Do NOT copy its leg pose.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
He is a calm university student walking along a train carriage, looking for a free seat: an ordinary, relaxed, unhurried walk. He WALKS (he does not run). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the hair to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS IMAGE 1, in every pose: same face, hair silhouette and tuft, glasses, open indigo jacket, cream tee, grey trousers, off-white shoes, charcoal backpack with two straps. Nothing added, nothing missing.
R2. LINE: exactly the line of image 1: a THIN, soft outline (about 3 px at this size), outline color #2E2F35. NOT thicker, NOT bolder than image 1.
R3. COLORS: exactly the flat colors of image 1: hair #3D363B, skin #F8BB9A, jacket #4A586F, tee #F5DDCF, trousers #716F79, shoes #F6DFD2, backpack #464249. Each color area is ONE flat even fill with the same very soft cel shading as image 1: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly image 1: same head size relative to the body, same leg length, same jacket length, same small shoes. NOT a bigger head, NOT shorter legs, NOT bigger shoes, NOT chibi-er, NOT more realistic.
R5. Face: only the glasses and two small solid dark oval eyes, exactly as in image 1. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush. No strand of hair over the eyes. No reflections on the glasses.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width. Only the legs, the free arm and a tiny up-down movement change between poses.
R7. ATTITUDE: back straight, upright, shoulders relaxed and level (NOT hunched, NOT slumped), head upright looking straight ahead toward the viewer's LEFT (NOT lowered, NOT turned to the viewer). NOT sneaking, NOT tiptoeing, NOT crouching, NOT bouncy, NOT marching.
R8. STRAP HAND: the hand on the RIGHT side of the picture (the arm nearer the viewer, in front of the backpack) holds the backpack's front shoulder strap at chest height, exactly as in image 2: small mitten hand wrapped around the strap, elbow bent and relaxed close to the body. It stays STILL in the same place in all 4 poses.
R9. FREE ARM: the arm on the LEFT side of the picture hangs from the jacket's shoulder at the side of the body, SLIM exactly like the arms in image 1, elbow very slightly bent, small closed mitten hand. It swings a little, opposite to the legs: forward when the NEAR leg is forward (K1), back when the FAR leg is forward (K7), beside the body in K4 and K10. NOT stuck to the front of the chest, NOT a stiff stump.
R10. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh. Knees soft; the planted foot is flat on the ground line.
R11. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as image 1.
R12. No cast shadow, no ground line drawn, no motion lines, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel just touching the ground in front, toe up; far foot behind on its toes; feet apart about one quarter of his height (a calm, medium stride). Legs cross in an X under the jacket (R10). Free arm forward. Body at normal height.
K4 PASSING: near leg planted straight under the body, foot flat. Far foot in the air, swinging forward, lifted only a little (ankle height), right beside the near ankle. Free arm beside the body. Body at its highest (a tiny lift).
K7 CONTACT, far leg forward: far heel just touching the ground in front, toe up; near foot behind on its toes; SAME feet distance as K1. Legs form an upside-down V (R10). Free arm back. Body at normal height.
K10 PASSING: far leg planted straight under the body, foot flat. Near foot in the air, swinging forward, lifted only a little, right beside the far ankle. Free arm beside the body. Body at its highest (a tiny lift).
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with image 1 and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom; (b) thin outline like image 1, not thicker; (c) colors like image 1, not darker; (d) head size, build and leg length like image 1; (e) all 4 the same character and the same size; (f) K1 legs cross in an X, K7 legs an upside-down V; (g) K1 and K7 have the same stride; in K4 and K10 the swinging foot is in the air right beside the planted ankle; (h) the near hand holds the backpack strap at chest height and does not move; the free arm swings opposite to the legs; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like image 1, only the walking pose changes.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3: K1 = X, K7 = V; tỉ lệ = Stand; 2 chạm gót cùng độ rộng bước; tay quai đứng yên. Sai → vẽ lại đúng khung đó (tối đa 1 lượt).
Gắn: 4 ảnh → `PLAYER_Walk_01..04` (12 ảnh cũ giữ bản gốc ở `ArtSource`), `PlayerWalkAnimator` 5 fps, giữ tốc độ đi 1.50 u/s.
