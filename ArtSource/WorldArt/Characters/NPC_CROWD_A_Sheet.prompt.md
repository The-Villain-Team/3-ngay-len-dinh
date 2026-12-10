# NPC_CROWD_A_Sheet: hành khách nền nhóm A (CROWD_01 nam trẻ, CROWD_02 nữ trẻ, CROWD_03 bé trai)

- **Trạng thái:** user duyệt 2026-12-09 (vòng 01, nháp `GPT_01_A.png` ở `fe-experiment\work\char_crowd\`). Chỉ góc 3/4 hướng trái. PROPOSED.
- **Chiều cao trong game (PROPOSED, theo tỉ lệ trong ảnh, nữ = 2.90):** CROWD_01 3.04 · CROWD_02 2.90 · CROWD_03 2.00.

## INPUT.md

# INPUT — Hành khách nền (NPC_CROWD_*)

Trạng thái: PROPOSED (Claude đề xuất 2026-12-09 theo yêu cầu user: random nam, nữ, người già, trẻ con; không nổi bật; outfit đơn giản; nhìn là biết nhân vật phụ; được đổi màu quần áo của cùng một người nếu cần nhiều).

## A. Vai trò trong game

Sau cảnh Đào đối chất Quân (DL-502), mọi ghế trống của toa được lấp bằng hành khách nền: occupant `NPC_CROWD_<ghế>`, không bấm được. Code hiện chép sprite của Đào rồi tô xám (`StorySystemsHost.SpawnCrowd`). Một toa có 12 ghế, nên có thể cần tới khoảng 10 hành khách cùng lúc.

## B. Nguyên tắc nhìn (khác hẳn nhân vật chính truyện)

- Màu **trung tính, ngả xám, độ bão hòa thấp**, tương phản thấp giữa các món; không màu tươi, không màu nhận diện của nhân vật có thoại.
- Quần áo trơn, kiểu thường ngày, **không phụ kiện, không đạo cụ**, không chi tiết điều tra.
- Dáng đứng trung tính, tay buông, mặt hướng theo thân; không động tác kể chuyện.
- Cùng phong cách REF (mắt oval, tay mitten, nét mảnh, bóng phẳng).
- Chỉ cần **góc ¾ hướng trái** (góc dùng trong game), không cần sheet ba góc.

## C. Sáu người gốc (2 ảnh × 3 người)

| ID đề xuất | Người | Chiều cao so với cô gái REF | Tóc | Quần áo |
|---|---|---|---|---|
| CROWD_01 | Nam trẻ đi làm ~25–30 | cao hơn ~1/4 đầu | đen ngắn gọn | polo xám tro trơn, quần tây xám than, giày đen |
| CROWD_02 | Nữ trẻ ~24–28 | bằng | đen búi thấp sau gáy | sơ mi tay ngắn be nhạt, quần ống suông xanh xám, giày bệt nâu xám |
| CROWD_03 | Bé trai ~7–8 | ~0.55 | đen ngắn tròn | áo thun xanh rêu nhạt, quần short xanh than, giày vải xám |
| CROWD_04 | Đàn ông trung niên ~48–55 | cao hơn ~1/5 đầu, hơi đậm người | đen pha muối tiêu, cắt ngắn | sơ mi tay ngắn xanh ô liu xám, quần kaki nâu xám, giày nâu sẫm |
| CROWD_05 | Bà cụ ~68–75 | thấp hơn ~2/3 đầu, hơi còng | xám bạc uốn ngắn | áo cánh tay dài tím nhạt xám, quần đen, dép quai hậu xám |
| CROWD_06 | Ông cụ ~68–75 | thấp hơn ~1/4 đầu, hơi khom | đỉnh hói, hai bên tóc bạc ngắn | sơ mi tay ngắn xanh xám nhạt, quần nâu sẫm, dép quai hậu nâu |

## D. Biến thể màu (nếu cần thêm)

Sau khi 6 người gốc đạt: mỗi người một bản đổi màu quần áo (giữ người, dáng, tóc, da), dùng prompt sửa riêng. Tổng 12 hành khách đủ lấp một toa mà ít trùng.

## E. Phạm vi

Mỗi ảnh ngang 3:2, ba người đứng cạnh nhau, cùng thang đo, cùng đường chân, đều quay ¾ về bên trái người xem. Không chữ, logo, túi, điện thoại, kính, mũ, trang sức.


## PROMPT_01.md

# NPC_CROWD — PROMPT_01 (nhóm A: CROWD_01, 02, 03)

Vòng 01 · Ba hành khách nền: nam trẻ đi làm, nữ trẻ, bé trai. Chỉ góc ¾ hướng trái, màu trung tính, không phụ kiện.

## Ảnh đính kèm theo thứ tự

1. `REF.png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF.png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_THIEN_AN_Sheet.png` — mẫu đã duyệt; hành khách nền phải **kém nổi bật hơn** nhân vật này.

```text
Draw three original Vietnamese BACKGROUND PASSENGERS for a train game. They are extras who fill empty seats; they must read at a glance as minor, forgettable people, clearly less eye-catching than the named characters. Image 1 establishes the game's art direction; use it only for style and ignore its lighting. Match the standing girl and seated boy in image 2 exactly in simplified proportions, tiny mitten hands, small shoes, small solid oval eyes, thin soft local-color contours and flat soft cel-shading. Image 3 is an approved named character: these three passengers must look plainer, greyer and less detailed than him.

MANDATORY RULES

R1. Draw exactly three people, standing side by side in this order from viewer's left to right: (1) young working man, (2) young woman, (3) young boy. No other people or objects.
R2. ALL three face the same way: three-quarter view facing the viewer's LEFT, like the standing girl in image 2. Same viewing angle for all three.
R3. Small solid dark oval eyes only, far eye slightly narrower. No eyebrows, lashes, eye whites, pupils, nose, mouth or expression marks. Calm neutral look.
R4. Neutral relaxed standing pose: feet planted, arms hanging naturally at the sides, both mitten hands empty and visible, head level.
R5. Plain everyday clothes with NO prints, patterns, logos, text, stripes or trims. No bags, phones, glasses, hats, jewelry, watches, lanyards or props of any kind.
R6. MUTED palette: every garment is a desaturated, slightly greyed mid-tone; low contrast between top and bottom. No bright, saturated or pastel-pink colors.
R7. Even flat fills, thin soft contours slightly darker than the fill, only a few broad shading shapes. No textures, gradients, highlights or detailed folds.
R8. Shared world scale and one baseline: all soles on the same horizontal line. Heights relative to the standing girl in image 2: man about one quarter of a head TALLER, woman the SAME height, boy about 0.55 of her height.
R9. Keep generous empty space between the three figures so each can be cut out separately; no overlap.

CHARACTER CARDS

1. Young working man, 25–30. Average build. Skin #D2A084. Short neat black hair #2D292C close to the head, ears visible. Plain ash-grey #8E9096 short-sleeved polo shirt, charcoal #4A4C52 straight trousers, small black shoes #2F2E33.
2. Young woman, 24–28. Slim, average build. Skin #E0AB8E. Black hair #2D282C pulled back into a small low bun at the nape, no fringe, ears visible. Plain pale beige #D9CFC0 short-sleeved blouse with a small round collar, tucked in; muted grey-blue #7D8794 straight wide trousers to the ankle; flat grey-brown shoes #7A6E66.
3. Young boy, 7–8. Thin. Skin #D8A285. Short rounded black hair #2C2729. Plain faded moss-green #8C977F short-sleeved T-shirt, navy-grey #4E5566 shorts to just above the knee, small grey canvas shoes #8D8E93 with white soles.

TASK

Output one horizontal 3:2 image on an opaque flat light-grey #E8E8E8 background with the three full-body figures as described. Use even soft light. No scenery, labels, arrows, UI, floor marks or cast shadows. Before finishing, verify: three people, all three-quarter facing the viewer's LEFT, plain muted clothes, no accessories, empty hands, correct relative heights, one shared baseline, and none more eye-catching than the named character in image 3.
```
