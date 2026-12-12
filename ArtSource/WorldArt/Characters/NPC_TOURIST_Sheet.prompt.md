# NPC_TOURIST_Sheet: bảng thiết kế ông du khách nước ngoài cầm bản đồ metro (T2-08) (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-12. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_TOURIST_Sheet.png` (= `fe-experiment\work\char_tourist\GPT_01.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_tourist\` (INPUT.md, PROMPT_01_COPY.txt).
- **Nguồn:** NPC mới do user đặt (2026-12-12), ghế **T2-08**, chỉ ngày 1 (DL-580). Bấm vào: NVC nghĩ "(Ông khách này đang dò xem còn mấy ga nữa thì xuống)" (Claude đề xuất, user duyệt). ID chưa có trong `NpcIds.cs` (là `DialogueProp`, không cần).
- **Thiết kế duyệt:** Tây ~58, cao to xương, bụng nhẹ; da `#F0C2AA`; tóc bạc vàng `#CFC4A8` chỉ lộ ở thái dương + gáy; mũ bucket kaki `#CBB98F`; sơ mi ngắn tay xanh ngọc `#7FB7B4` bỏ ngoài; short kaki túi hộp `#A8946C`; tất trắng cổ cao + dép quai hậu nâu `#6A4E3A` (user giữ); ba lô xanh rêu `#5E6B4E` hai quai; bản đồ metro gấp kem `#F3EBD8` có đường tuyến màu, không chữ, cầm tay TRÁI.
- **Ghi chú chấm:** Đạt. Bản đồ đúng tay trái ở cả 3 góc; dép + tất rõ; không râu, không chữ.
- **Bước dáng (đề xuất, INPUT §E):** ngồi chính diện, ba lô trên đùi, hai tay mở bản đồ; khung `Read`, `Turn`, `LookUp`.

## Ảnh đính kèm (vòng 01)
1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/Character_REF.png` · 3. `NPC_OFFICE_MAN_Sheet.png` (bố cục, cỡ; phải khác, cao to và lớn tuổi hơn)

## Prompt vòng 01 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_tourist\PROMPT_01_COPY.txt`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet from the same game of a man of about 40: copy its sheet layout, drawing style and pixel scale, but the new character must look clearly DIFFERENT from that man: a TALLER, bigger-boned and OLDER Western tourist (about 58).

Draw a new character in EXACTLY the same style as the characters in images 2 and 3. Copy them as closely as possible:
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors, the same hair rendering, tiny mitten hands and small shoes
Do not copy that man's hair, clothes or watch, only the drawing style, the pixel scale and the body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO beard, NO moustache, NO stubble, NO blush, NO wrinkles, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. The hat brim and the hair never cross or touch the eyes; there is a clear band of plain skin between the brim and the eyes.
R4. He wears a soft bucket hat that covers the top of his head. Under the hat only a little short pale grey-blond #CFC4A8 hair shows: at both temples just above the ears, and at the back of the neck. The hat never comes off. It stays the same in every view.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients.
R6. All three views show the identical character: same hat, same hair, same clothes, same socks and sandals, same backpack, same map, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, flags, prints, patterns, stripes, patches, badges or icons anywhere, including on the map, the hat, the shirt and the backpack. NO camera, NO glasses, NO sunglasses, NO watch, NO phone, NO water bottle.
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the clothes or the torso. This changes ONLY the visibility of the right hand.
R9. AGE AND ORIGIN: he must read at first glance as a friendly Western tourist of about 58. Show this ONLY through his fair pinkish sun-touched skin, the pale grey-blond hair at the temples, his tall big-boned build with a slight belly, and the tourist outfit. Do NOT use wrinkles, a beard or any detail not listed.
R10. SYNC: the three views are one single character turned around. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hat, hat brim, eyes, shoulders, shirt hem, wrists, shorts hem, sock tops, sandal soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle stays hidden. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the man in image 3.
  (2) HAT AND HAIR: the same khaki bucket hat, grey-blond hair only at the temples and the nape (R4).
  (3) SHIRT: the same plain soft-teal short-sleeve shirt with a small turned-down collar, the top button open, worn untucked over the shorts.
  (4) SHORTS: the same beige-brown cargo shorts ending just above the knees, one flat side pocket on each thigh.
  (5) SOCKS AND SANDALS: white crew socks pulled up on the lower legs, worn inside brown strap sandals.
  (6) BACKPACK: a small moss-green backpack worn on BOTH shoulders, two straps visible over the front of the shoulders.
  (7) MAP: one folded paper metro map held CLOSED (folded into a small rectangle) in his LEFT hand.
R13. PROPORTIONS: the same head size and adult proportions as the man in image 3, but he is about one third of a head TALLER, with broader shoulders and a slight rounded belly under the shirt. Do NOT make him fat, muscular, a giant or more realistic.

CHARACTER "TOURIST" (keep this design exactly the same in every image):
- Person: Western man of about 58, skin fair pinkish, sun-touched #F0C2AA.
- VIBE (most important): a cheerful, curious tourist exploring a new city on his own, relaxed and a little lost but happy. He must NOT look grumpy, rich, sloppy or silly. Show the vibe only with flat tools: an easy, slightly loose stance, shoulders relaxed, head up as if looking around.
- BUILD: tall, big-boned, broad shoulders, slight belly (R13).
- Face: two small solid dark Ink #28252D oval eyes only (R2).
- Hat: plain khaki #CBB98F soft bucket hat with a short sloping brim all around, no band, no logo.
- Hair: as R4.
- Shirt: plain soft-teal #7FB7B4 short-sleeve shirt, small turned-down collar, top button open, untucked, no pocket emblem, no pattern.
- Shorts: plain beige-brown #A8946C cargo shorts ending just above the knees, with one flat rectangular side pocket on the outside of each thigh.
- Socks: plain white #F2F0EC crew socks pulled up to mid-calf.
- Sandals: plain brown #6A4E3A strap sandals (two straps over the foot and one strap behind the heel), worn over the white socks, small and simple.
- Backpack: small moss-green #5E6B4E backpack on both shoulders; from the front only its two shoulder straps show; from the side and three-quarter view its body shows behind his back.
- Map: one folded paper map, cream #F3EBD8, folded into a small rectangle about the size of his hand, held in his LEFT hand; on its visible face only a few thin colored lines (red, blue, yellow) and small dots, NO letters.
- Hands: small mitten hands hanging loosely at his sides, the left one holding the folded map; both fully visible as described in R8.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed with both arms down at his sides:
1) three-quarter view facing the viewer's LEFT (his LEFT side is the near side; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (his LEFT side),
3) front view.
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1: both eyes (far eye slightly narrower), the hat, his LEFT ear with grey-blond hair at the temple, the front of the teal shirt, both backpack straps and a little of the backpack behind his near shoulder, the shorts with the near side pocket, both socks and sandals, the folded map in his near (left) hand; his right hand shown fully per R8. The far ear is not shown.
- View 2: ONE eye, ONE ear with hair at the temple, the hat in profile, the backpack in profile on his back, the near shoulder strap, his left arm in front with the folded map in his hand, the slight belly in profile, the near shorts pocket, the near sock and sandal. His right arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3: both eyes level and symmetric, both ears with grey-blond hair at the temples, the full collar, both backpack straps over the shoulders (the backpack body itself hidden behind him), both short sleeves, both hands with the folded map in his LEFT hand (on the viewer's RIGHT side of the image), both shorts pockets, both socks and both sandals.
No other props, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no beard, no wrinkles; (b) the khaki bucket hat in every view, grey-blond hair only at the temples and nape; (c) the teal short-sleeve shirt is plain and untucked, NO camera, NO glasses; (d) cargo shorts with side pockets, white socks inside brown sandals; (e) the backpack is on both shoulders; (f) the folded map with NO letters is in his LEFT hand only; (g) the three figures have the same height and feature heights, and nothing hidden is drawn; (h) all flat colors uniform; (i) he reads as a tall, friendly Western tourist of about 58, clearly a different and taller person than the man in image 3; (j) in view 1 his right hand is fully visible.
```
