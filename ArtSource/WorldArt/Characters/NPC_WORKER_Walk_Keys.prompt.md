# NPC_WORKER_Walk (4 khung, như Báo, khập khiễng nhẹ): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Gửi: **CHAT MỚI** ChatGPT, đính kèm 1 ảnh:
`D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_WORKER_Stand.png`
Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\worker\GPT_A.png`
Màu đo từ Stand (716×1406), 2026-12-12. Chân băng = chân XA (bên trái hình) = chân phải của anh.
Khác quy tắc R4 của WALK_CYCLE (2 bước bằng nhau): cố ý cho bước lên chân đau ngắn hơn (user chọn khập khiễng nhẹ).

```text
The attached image is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes.

TASK: I am making a 4-frame looping WALK CYCLE of exactly this character for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image.
He is a sturdy, tired construction worker walking along a train carriage with a SLIGHT LIMP: his bandaged leg hurts, so he puts less weight on it. Heavy, solid steps, arms swinging only a little. The limp is small and natural, NOT exaggerated. He WALKS (he does not run). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the helmet to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same face (two small dark eyes with heavy lids, a small calm smile line), short black hair under the helmet, ochre-yellow hard hat, loose olive-green round-neck tee with rolled-up sleeves and three pale dust patches (on the chest on the LEFT side of the picture, on the shoulder on the RIGHT side of the picture, low on the front on the LEFT side of the picture), a small frayed edge at the sleeve end on the LEFT side of the picture, brown work trousers with a small torn hole below the knee on the leg on the RIGHT side of the picture, the trouser leg on the LEFT side of the picture rolled up above a dirty beige BANDAGE wrapped around the lower leg with a small tan tape patch, a red tape measure clipped at the hip pocket on the RIGHT side of the picture, dark brown work shoes. Nothing added, nothing missing. No gloves, no bag.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), dark warm brown like the attached image. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: helmet #CA9B50, skin #D7A17D, hair near-black, tee #7E745A, dust patches #BEAF9F, trousers #856651, bandage #C8AC8C with grey-brown dirt marks, tape measure red, shoes #624A3F. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same head size relative to the body, same broad boxy build, same thick arms and legs, same tee length, same shoes, same big mitten hands. NOT slimmer, NOT taller, NOT a bigger head, NOT more muscular, NOT chibi-er, NOT more realistic.
R5. Face: only the two small dark eyes with heavy lids and the small smile line, exactly as in the attached image. NO eyebrows, NO nose, NO blush.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width. Only the legs, the arms and a small up-down movement change between poses.
R7. ATTITUDE: upright but tired, shoulders slightly heavy, head level looking ahead toward the viewer's LEFT (NOT turned to the viewer). NOT hunched, NOT dragging the foot, NOT hopping, NOT a cartoon limp.
R8. ARMS: thick arms with big closed mitten hands, elbows slightly bent, swinging only a LITTLE from the shoulders, opposite to the legs: when the near leg is forward the FAR arm (left side of the picture) is a little forward and the NEAR arm (right side of the picture) a little back; when the far leg is forward it is the other way round.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the tee (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh. Knees soft; the planted foot is flat on the ground line.
R10. THE SORE LEG is the FAR leg (the leg on the LEFT side of the picture, with the rolled-up trouser and the bandage). The bandage stays on that leg in every pose and is always visible.
R11. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R12. No cast shadow, no ground line drawn, no motion lines, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer, the healthy one; far leg = the bandaged sore leg; "forward" = toward the viewer's LEFT; feet distance measured heel to heel)
K1 CONTACT, near (healthy) leg forward: near heel just touching the ground in front, toe up; far (bandaged) foot behind on its toes; feet apart about one quarter of his height. Legs cross in an X under the tee (R9). Far arm a little forward, near arm a little back. Body at normal height.
K4 PASSING on the healthy leg: near leg planted straight under the body, foot flat, carrying the weight firmly. Far (bandaged) foot in the air, swinging forward, lifted only a little, right beside the near ankle. Both arms beside the body. Body at its highest (a small lift).
K7 CONTACT, far (bandaged) leg forward: far heel touching the ground in front; near foot behind on its toes; a slightly SHORTER step than K1 (about one fifth of his height), because he does not want to stretch the sore leg. Legs form an upside-down V (R9). Far arm a little back, near arm a little forward. Body at normal height.
K10 PASSING on the sore leg: far (bandaged) leg planted under the body, foot flat, knee a little bent because it hurts. Near foot in the air, swinging forward, right beside the far ankle. Both arms beside the body. Body slightly LOWER than in K4 and leaning a tiny bit toward the healthy side, as he spends as little time as possible on the sore leg.
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) broad boxy build, thick limbs and head size like the attached image; (e) all 4 the same character and the same size; (f) K1 legs cross in an X, K7 legs an upside-down V; (g) K7 stride a little shorter than K1; K10 body a little lower than K4; in K4 and K10 the swinging foot is right beside the planted ankle; (h) the bandage and rolled-up trouser stay on the leg on the LEFT side of the picture, the tape measure on the RIGHT hip, dust patches in place; (i) the limp is slight, not a cartoon; (j) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like the attached image, only the walking pose changes.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3 (trừ "2 bước bằng nhau": K7 cố ý ngắn hơn). Gắn: `NPC_WORKER_Walk_01..04`, thêm `NpcWalkAnimator` cho công nhân trong scene, 5 fps.
