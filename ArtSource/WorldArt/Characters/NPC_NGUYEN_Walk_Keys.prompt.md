# NPC_NGUYEN_Walk — 4 khung khoá K1/K4/K7/K10, 5 fps (DL-584)

- **Trạng thái:** user duyệt 2026-12-14 (`fe-experiment\work\walk_day2\nguyen\GPT_A.png`). Đầu vào: `INPUT.md` cùng thư mục (lịch thiệp, tự tin, hai tay ôm hộp).
- **Xử lý:** `clean_sheet.py` → `split_blobs.py` → `cut_walk_frames.py --grid=1x1` → canvas 438×887, pivot (0.5, 0.00733); PPU = chiều cao khung passing / chiều cao Stand trong game.

# NPC_NGUYEN_Walk (4 khung, 5 fps, DL-584): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Input đã duyệt: `INPUT.md` (user 2026-12-14 "cứ theo đề xuất": lịch thiệp, tự tin; bị vạch trần bỏ đi = cùng bộ này chạy nhanh hơn).
Nguyên trong game đứng **chính diện**; walk vẽ **¾ quay TRÁI** như mọi walk (giống Khang: Stand khác góc, prompt ghi rõ).
Kế thừa prompt Khánh (`walk_day1/khanh/PROMPT_A.md`): hai tay ôm đồ không vung, chống nhấc sai đùi ở K4/K10, đính 4 khung chân Báo làm nhịp.

Gửi: **CHAT MỚI** ChatGPT, đính kèm 2 ảnh theo thứ tự:
1. `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_NGUYEN_Stand.png` (diện mạo)
2. `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\player\REF_BAO_LEGS.png` (mẫu nhịp chân: 4 khung đi của Báo)
Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\walk_day2\nguyen\GPT_A.png`
Màu đo từ Stand (463×1440), 2026-12-14.

```text
Attached image 1 is the approved in-game standing sprite of a character in my 2D game, drawn in FRONT view. It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes, the box and the watch. Below, "the attached image" always means image 1.
Attached image 2 shows the 4 walk poses of ANOTHER character of the same game (a boy in an orange tee and navy shorts). Use it ONLY as the model for the LEG MOVEMENT and the rhythm of the step: how far apart the feet are, how the back foot lifts only a little, how the body moves up and down. Do NOT copy anything of his look: no orange tee, no shorts, no headband, no bare legs, no sash, no bandage.

TASK: I am making a 4-frame looping WALK CYCLE of exactly the character of image 1 for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image, in a THREE-QUARTER VIEW FACING THE VIEWER'S LEFT (image 1 is a front view: turn him to three-quarter left, keep everything else).
He is a tall, slim man of about 32 who collects charity donations on a train: polite, confident, trustworthy-looking, like an office worker. He walks along the carriage with even, medium, unhurried steps, back straight, head up, looking ahead toward the viewer's LEFT, holding his donation box in front of his chest with BOTH hands. He WALKS (he does not run). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the hair to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same face (two small dark oval eyes inside rectangular brown glasses), short black side-swept hair, the open grey-brown zip jacket with two flap pockets, the light blue collared shirt, dark charcoal trousers, grey shoes with two light stripes, the SAME ivory donation box (slot on top, torn brown tape at the corners, pale coral oval sticker on the front), and the gold watch with a brown leather strap on his LEFT wrist. Nothing added, nothing missing. No bag, no phone, no money, no tie.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), slightly darker than each local color. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: hair #303030, skin #F0B898, jacket #807868 with shade #686058, shirt #B8C0D0, trousers #383840, shoes #686058 with light stripes, box #E8D0B8, sticker pale coral #D9937E, tape brown, watch case gold #D4AF37 with an ivory face and a dark brown strap #50372F, glasses brown #6B4A3A. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast.
R4. PROPORTIONS: exactly the attached image: same big head relative to the body, same tall slim build, same long legs, same jacket length, same mitten hands, same box size relative to his head (the box a little narrower than his head is wide, exactly as in image 1). NOT shorter, NOT a bigger head, NOT more muscular, NOT chibi-er, NOT more realistic.
R5. Face: only the two small dark oval eyes inside the glasses exactly as in the attached image. NO eyebrows, NO nose, NO mouth, NO blush, NO sweat drops.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width, same box size. Only the legs, a tiny up-down movement of the whole body and of the box change between poses.
R7. ATTITUDE: back straight, head up, shoulders relaxed and level, face looking ahead toward the viewer's LEFT (NOT turned to the viewer). Calm, polite and self-assured. NOT sneaking, NOT tiptoeing, NOT crouching, NOT hunched over, NOT running, NOT bouncy.
R8. ARMS: BOTH arms hold the donation box in front of his lower chest, one hand under each bottom corner, exactly like the attached image but seen in three-quarter view. The arms do NOT swing: the box stays in the same place against the body in all 4 poses (it only moves up and down together with the body). The box front with the coral sticker faces toward the viewer's left-front so the sticker stays visible. The gold watch on his LEFT wrist (the arm nearer the viewer, on the RIGHT side of the picture) stays visible at the side of the box in all 4 poses.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh. Both trouser legs are dark charcoal, so keep a clear thin outline between them where they overlap. Knees soft; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT in all 4 poses.
R11. No cast shadow, no ground line drawn, no motion lines, no blur, no ghost images, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer, ALWAYS drawn in front of the far leg where they overlap; far leg = the leg farther from the viewer, partly hidden behind the near leg; "forward" = toward the viewer's LEFT; feet distance measured heel to heel). Legs like the same pose in image 2.
K1 CONTACT, near leg forward (like pose 1 of image 2): near leg almost straight, heel just touching the ground in front, toe up; far leg BEHIND, on its toes; feet apart about one third of his height. Legs cross in an X under the jacket (R9). Body at normal height.
K4 PASSING (like pose 2 of image 2): the NEAR leg (the one that was in FRONT in K1) is now planted straight under the body, foot flat on the ground line. The FAR leg (the one that was BEHIND in K1) is the lifted one: knee softly bent, its foot only a LITTLE off the ground (about ankle height), toe pointing down, right beside and just behind the planted ankle, drawn BEHIND the planted near leg (partly hidden by it). Body and box a tiny bit higher.
K7 CONTACT, far leg forward (like pose 3 of image 2): far leg almost straight, heel just touching the ground in front, toe up; near leg BEHIND, on its toes; SAME feet distance as K1. Legs form an upside-down V (R9). Body at normal height.
K10 PASSING (like pose 4 of image 2): the SAME pose as K4 with the legs swapped. The FAR leg (the one that was in FRONT in K7) is now planted straight under the body, foot flat. The NEAR leg (the one that was BEHIND in K7) is the lifted one: knee softly bent, foot only a LITTLE off the ground, toe down, right beside and just behind the planted ankle, drawn IN FRONT of the planted far leg. Body and box a tiny bit higher.
THE LIFTED LEG IS ALWAYS THE LEG THAT WAS BEHIND IN THE CONTACT POSE BEFORE IT: K4 lifts the FAR leg (behind in K1), K10 lifts the NEAR leg (behind in K7). NEVER lift the leg that was in front; the leg that was in front is the one standing straight and flat.
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground. K4 and K10 must look like the same step: the lifted foot at the same small height and the same place in both. The knee of the lifted leg is NEVER raised high in front and the heel is NEVER kicked high behind.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, not darker; (d) big head, tall slim body and long legs like the attached image; (e) all 4 the same character, the same size, the same box size; (f) all 4 in three-quarter view facing the viewer's LEFT; (g) K1 legs cross in an X, K7 legs an upside-down V; (h) K1 and K7 have the same stride; in K4 and K10 the lifted foot is only a little off the ground, just behind the planted ankle, the same in both; (h2) the lifted leg is the RIGHT one: in K4 the FAR leg is lifted and drawn behind the straight planted NEAR leg; in K10 the NEAR leg is lifted and drawn in front of the straight planted FAR leg; (h3) the legs move like image 2 and nothing of the look of image 2 was copied; (i) both hands hold the box in front of the chest, the arms do not swing, sticker and gold watch visible in all 4; (j) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like the attached image, only the walking pose and the three-quarter left view change.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3 (X/V, tỉ lệ = Stand, 2 chạm gót cùng độ rộng bước) + hộp đứng yên cùng chỗ, đồng hồ thấy được.
Kiểm riêng K4/K10 nhấc đúng đùi (như Khánh). Gắn: `NPC_NGUYEN_Walk_01..04`, `NpcWalkAnimator` có sẵn, 5 fps; PPU sao cho passing cao bằng Stand.
Bỏ đi khi bị vạch trần (`NGUYEN_EXPOSED_LEAVE`): cùng 4 khung, tốc độ đi + fps nhanh hơn (user 2026-12-14).
