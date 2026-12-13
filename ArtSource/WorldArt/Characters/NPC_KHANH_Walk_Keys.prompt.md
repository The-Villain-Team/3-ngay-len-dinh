<!-- User duyệt 2026-12-13 (GPT_A.png). Hậu kỳ: clean_sheet.py → split_blobs.py → cut_walk_frames.py --grid=1x1 (canvas 422×898, pivot (0.5, 0.00724)); PPU 280.73 = khung passing cao bằng NPC_KHANH_Stand. Gắn NpcWalkAnimator 5 fps (BaoEvent_Test). -->

# NPC_KHANH_Walk (4 khung, như Báo / Quân, 5 fps, DL-584): ảnh A = 4 tư thế khoá K1 / K4 / K7 / K10

Dùng ở: cảnh cầu hôn (Khánh đi cùng nhân vật chính rồi một mình tới chỗ Minh Anh), user 2026-12-13.
Lựa chọn của Claude (**PROPOSED**, user đổi được):
- Điện thoại **cất đi** (như mọi hình cầu hôn KS1–KS4).
- **Tay gần (bên phải ảnh, có đồng hồ) ôm bó hoa** trước ngực, đứng yên khi đi. **Tay xa** (bên trái ảnh) đung đưa.
- Dáng đi: bước dài vừa, hơi vội, người hơi nghiêng tới trước, lưng thẳng, mắt nhìn phía trước. Đọc ra là "hồi hộp, quyết tâm", không phải chạy.

**Chống lỗi nhấc sai đùi ở K4 / K10 (user 2026-12-13: Player hay bị):** chân nhấc lên luôn là chân **vừa ở phía SAU** ở tư thế chạm gót trước đó
(K4 nhấc chân XA, vẽ phía sau chân trụ; K10 nhấc chân GẦN, vẽ đè lên chân trụ). Ghi rõ thứ tự vẽ (chân nào đè chân nào) vì hai ống quần Khánh
cùng màu đen. Đính thêm 4 khung đi của Báo (`REF_BAO_LEGS.png`) làm mẫu nhịp chân, như Player PROMPT_04. Bàn chân nhấc: thấp, mũi chúc xuống,
ngay **sau** cổ chân trụ; K4 và K10 là cùng một tư thế đổi chân.

Gửi: **CHAT MỚI** ChatGPT, đính kèm 2 ảnh theo thứ tự:
1. `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_Stand.png` (diện mạo)
2. `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\player\REF_BAO_LEGS.png` (mẫu nhịp chân: 4 khung đi của Báo)
Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\walk_day1\khanh\GPT_A.png`
Màu đo từ Stand (438×1406), 2026-12-13.

```text
Attached image 1 is the approved in-game standing sprite of a character in my 2D game (three-quarter view facing the viewer's LEFT). It is the ONLY reference for his look: drawing style, line thickness, colors, proportions, face, clothes. Below, "the attached image" always means image 1.
Attached image 2 shows the 4 walk poses of ANOTHER character of the same game (a boy in an orange tee and navy shorts). Use it ONLY as the model for the LEG MOVEMENT and the rhythm of the step: how far apart the feet are, how the back foot lifts only a little, how the body moves up and down. Do NOT copy anything of his look: no orange tee, no shorts, no headband, no bare legs, no sash, no bandage.

TASK: I am making a 4-frame looping WALK CYCLE of exactly the character of image 1 for a 2D side-scrolling game. Draw the 4 KEY POSES of the cycle (K1, K4, K7, K10) in ONE image. The legs move like the 4 poses of image 2, in the same order.
He is a slim young man in black, walking along a train carriage to propose to his girlfriend: medium-length, slightly hurried steps, upper body leaning very slightly forward, back straight, head up, looking ahead toward the viewer's LEFT. Nervous but determined. He WALKS (he does not run). He walks toward the viewer's LEFT, IN PLACE (like on a treadmill): his body stays at the center of each frame.

LAYOUT AND FORMAT
- One landscape image 1536 x 1024 px, 4 equal invisible cells in ONE row (each 384 px wide). K1, K4, K7, K10 from left to right.
- One full-body figure per cell, about 860 px tall from the top of the hair to the soles, his hips at the horizontal center of the cell. Nothing cut off; figures never touch each other.
- The soles of the supporting foot sit on ONE shared horizontal ground line, 40 px above the bottom edge of the image, in every pose.
- Transparent background: a PNG with a real alpha channel, every background pixel fully transparent. Do NOT draw a checkerboard. Do NOT fill the background with any color. No grid lines, no borders, no numbers, no labels, no text.

MANDATORY RULES
R1. SAME LOOK AS THE ATTACHED IMAGE, in every pose: same face (two dark oval eyes inside black rectangular glasses), dark brown side-parted hair, black long-sleeved shirt with a collar, black trousers, black shoes, silver watch on the wrist of the arm on the RIGHT side of the picture (the arm nearer the viewer), the SAME pink bouquet in kraft paper with a brown ribbon. Nothing added, nothing missing. The PHONE is put away: NO phone anywhere. No bag.
R2. LINE: exactly the line of the attached image: a THIN, soft outline (about 3 px at this size), in the same dark tone as the attached image. NOT thicker, NOT bolder than the attached image.
R3. COLORS: exactly the flat colors of the attached image: hair #372C2A, skin #FCAE80, shirt #252324, trousers #221F20, shoes #2D2A2C, kraft paper #F3C092, flowers #EF95A7 with darker petals #CE667E, watch silver with a dark face. Each color area is ONE flat even fill with the same very soft cel shading as the attached image: no blotches, no light spots, no glow, no gradient, no extra fold lines. NOT darker, NOT more saturated, NOT more contrast. The black clothes stay soft charcoal black like the attached image, with the same faint lighter folds, NOT pure black.
R4. PROPORTIONS: exactly the attached image: same big head relative to the body, same slim build, same long legs, same shirt length, same mitten hands, same bouquet size (the cluster of pink flowers about as wide as his face). NOT shorter, NOT a bigger head, NOT more muscular, NOT chibi-er, NOT more realistic.
R5. Face: only the two dark oval eyes inside the glasses exactly as in the attached image. NO eyebrows, NO nose, NO mouth, NO blush, NO sweat drops.
R6. SAME SCALE IN EVERY POSE: same head size, same body height, same torso width. Only the legs, the far arm, a slight bounce of the flowers and a tiny up-down movement change between poses.
R7. ATTITUDE: back straight, head up, upper body leaning very slightly forward, face looking ahead toward the viewer's LEFT (NOT turned to the viewer). Eager and determined, NOT sneaking, NOT tiptoeing, NOT crouching, NOT hunched over, NOT running, NOT bouncy.
R8. ARMS: the NEAR arm (right side of the picture, with the watch) holds the bouquet upright against the front of his chest, exactly like the attached image, and does NOT swing: the same bouquet in the same place in all 4 poses. The FAR arm (left side of the picture) hangs at his side in the sleeve with a small closed mitten hand, elbow slightly bent, and swings opposite to the legs: a little forward when the near leg is forward, a little back when the far leg is forward.
R9. LEGS, three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the shirt (an X). When the FAR leg is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh. Knees soft; the planted foot is flat on the ground line.
R10. View angle never changes: three-quarter view facing the viewer's LEFT, exactly as the attached image.
R11. No cast shadow, no ground line drawn, no motion lines, no blur, no ghost images, no hearts, no text, letters, numbers or logos.

THE 4 KEY POSES (near leg = the leg closer to the viewer, ALWAYS drawn in front of the far leg where they overlap; far leg = the leg farther from the viewer, partly hidden behind the near leg; "forward" = toward the viewer's LEFT; feet distance measured heel to heel). Both trouser legs are black, so keep a clear thin outline between them where they overlap. Legs like the same pose in image 2.
K1 CONTACT, near leg forward (like pose 1 of image 2): near leg almost straight, heel just touching the ground in front, toe up; far leg BEHIND, on its toes; feet apart about one third of his height. Legs cross in an X under the shirt (R9). Far arm a little back. Body at normal height.
K4 PASSING (like pose 2 of image 2): the NEAR leg (the one that was in FRONT in K1) is now planted straight under the body, foot flat on the ground line. The FAR leg (the one that was BEHIND in K1) is the lifted one: knee softly bent, its foot only a LITTLE off the ground (about ankle height), toe pointing down, right beside and just behind the planted ankle, drawn BEHIND the planted near leg (partly hidden by it). Far arm straight down beside the body. Body a tiny bit higher.
K7 CONTACT, far leg forward (like pose 3 of image 2): far leg almost straight, heel just touching the ground in front, toe up; near leg BEHIND, on its toes; SAME feet distance as K1. Legs form an upside-down V (R9). Far arm a little forward. Body at normal height.
K10 PASSING (like pose 4 of image 2): the SAME pose as K4 with the legs swapped. The FAR leg (the one that was in FRONT in K7) is now planted straight under the body, foot flat. The NEAR leg (the one that was BEHIND in K7) is the lifted one: knee softly bent, foot only a LITTLE off the ground, toe down, right beside and just behind the planted ankle, drawn IN FRONT of the planted far leg. Far arm straight down beside the body. Body a tiny bit higher.
THE LIFTED LEG IS ALWAYS THE LEG THAT WAS BEHIND IN THE CONTACT POSE BEFORE IT: K4 lifts the FAR leg (behind in K1), K10 lifts the NEAR leg (behind in K7). NEVER lift the leg that was in front; the leg that was in front is the one standing straight and flat.
K1 and K7 are the ONLY contact poses: in K4 and K10 exactly one foot touches the ground. K4 and K10 must look like the same step: the lifted foot at the same small height and the same place in both. The knee of the lifted leg is NEVER raised high in front and the heel is NEVER kicked high behind.

Use the image tool. Do not write or run code. Do not ask me questions: just produce the image.

Before you finish, compare with the attached image and fix if any point fails: (a) 4 figures in one row, each about 860 px tall, soles on one line 40 px above the bottom; (b) thin outline like the attached image, not thicker; (c) colors like the attached image, soft charcoal black clothes, not pure black; (d) big head, slim body and long legs like the attached image; (e) all 4 the same character and the same size; (f) K1 legs cross in an X, K7 legs an upside-down V; (g) K1 and K7 have the same stride; in K4 and K10 the lifted foot is only a little off the ground, just behind the planted ankle, the same in both; (g2) the lifted leg is the RIGHT one: in K4 the FAR leg is lifted and drawn behind the straight planted NEAR leg; in K10 the NEAR leg is lifted and drawn in front of the straight planted FAR leg; (g3) the legs move like image 2 and nothing of the look of image 2 was copied; (h) NO phone; the bouquet held against the chest by the near arm with the watch, same place in all 4; only the far arm swings; (i) real transparent background, no checkerboard, no shadow, no text.
Most important: he must look EXACTLY like the attached image, only the walking pose changes.
```

## Claude kiểm (sau khi có GPT_A.png)
WALK_CYCLE §7 dòng 1–3 (X/V, tỉ lệ = Stand, 2 chạm gót cùng độ rộng bước) + bó hoa đứng yên cùng chỗ.
**Kiểm riêng K4 / K10 (nhấc đúng đùi):** K1 chân gần trước → K4 chân gần phải là chân THẲNG đứng, chân xa nhấc (vẽ sau). K7 chân xa trước →
K10 chân xa thẳng đứng, chân gần nhấc (vẽ đè trước). Nhìn chồng K1→K4→K7→K10: bàn chân trụ ở K4 phải nằm đúng chỗ bàn chân trước của K1
(lùi về dưới hông), không đổi chân. Sai → xin vẽ lại đúng khung đó, đính sheet đã cắt, nói rõ "lift the FAR leg, the near leg stays planted". Gắn: `NPC_KHANH_Walk_01..04`,
thêm `NpcWalkAnimator` cho Khánh trong scene (như Báo / Quân), 5 fps; PPU sao cho tư thế passing cao bằng Stand.
