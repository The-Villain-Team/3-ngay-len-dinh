# NPC_KHANG_Walk (4 khung, như Cô Hạnh): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm `Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANG_Stand.png`. Lưu `fe-experiment\work\walk_day2\khang\GPT_A.png`.
Màu đo từ Stand (506×1401), 2026-12-13. Kiểu đi: bị vạch trần, đi vội, hơi cúi, buông tay khoanh và vung tay, bước vừa 1/4 (PROPOSED). Hậu kỳ: nhún 7 px ở khung 2, 4.

```text
The attached image is the approved in-game standing sprite of a character in my 2D game. It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image, in a three-quarter view facing the viewer's LEFT.
He is a chubby man of about 38 with a round belly who pretended to be a station employee and has just been exposed: he hurries away along a train carriage with a quick, slightly flustered walk, head a little lowered, MEDIUM steps, his arms UNCROSSED and swinging. He WALKS fast (he does not run, both feet never leave the ground at the same time). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the cap to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same blue-grey cap, short black hair, the same flat closed eye lines, the same blue-grey short-sleeved shirt tight over the round belly with white buttons, the same dark lanyard with a plain beige card on the chest, the same wide black belt with a grey buckle, the same dark charcoal trousers, the same black shoes. Nothing added, nothing missing. No bag, no phone, no text on the card.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), slightly darker than each local color. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: cap and shirt #7C8494, skin #E4AC8C, hair #342C34, card #E8C8B0, belt #343434, trousers #3C3C44, shoes #34343C. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same head and cap size relative to the body, same round chubby build and belly, same leg length, same short sleeves and thick arms, same shoes. NOT slimmer, NOT a bigger head, NOT shorter legs, NOT chibi-er, NOT more realistic.
R5. Face: only the two flat dark closed eye lines exactly as in the attached image (he avoids looking at anyone). NO eyebrows, NO nose, NO mouth, NO sweat drops.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width. Only the legs, the arms, the lanyard card and a tiny up-down movement change between poses.
R7. ATTITUDE: leaning forward a little (about 5 degrees), head slightly lowered, shoulders a little raised, facing ahead toward the viewer's LEFT (NOT turned to the viewer). In a hurry but NOT running, NOT a cartoon dash, NOT bouncy.
R8. ARMS: the arms are NOT crossed. Both arms swing clearly but naturally, opposite to the legs, elbows slightly bent, closed hands: when the near leg is forward the FAR arm (left side of the picture) is forward and the NEAR arm (right side of the picture) is back; when the far leg is forward it is the other way round. Hands stay at belly height or lower.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the belt (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far leg partly hidden behind the near leg. Two clear trouser legs. Knees soft; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT.
R11. No cast shadow, no ground line drawn, no motion lines, no speed lines, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near leg forward: near heel touching the ground in front, toe up; far foot behind on its toes; feet apart about ONE QUARTER of his height. Legs cross in an X under the belt (R9). Far arm forward, near arm back. Body at normal height.
K4 PASSING: near leg planted straight under the body, foot flat. Far foot in the air swinging forward, lifted a little (about ankle height), right beside the near ankle. Both arms near the sides of the body. Body at its highest (a tiny lift).
K7 CONTACT, far leg forward: far heel touching the ground in front, toe up; near foot behind on its toes; SAME feet distance as K1. Legs form an upside-down V (R9). Near arm forward, far arm back. Body at normal height.
K10 PASSING: far leg planted straight under the body, foot flat. Near foot in the air swinging forward, lifted a little, right beside the far ankle. Both arms near the sides of the body. Body at its highest (a tiny lift).
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom, nothing cut off; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) head and cap size, chubby build and leg length like the attached image; (e) all 4 the same character and the same size; (f) arms uncrossed and swinging opposite to the legs; (g) K1 legs cross in an X, K7 legs an upside-down V, two clear trouser legs; (h) K1 and K7 have the same stride; in K4 and K10 the swinging foot is beside the planted ankle; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like the attached image, only the walking pose, the uncrossed arms and the three-quarter left view change.
```
