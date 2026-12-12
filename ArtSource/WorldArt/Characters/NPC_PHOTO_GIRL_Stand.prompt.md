# NPC_PHOTO_GIRL_Stand — dáng đứng Quỳnh Anh cầm máy ảnh hồng (vẽ lại 2026-12-12)

- **Trạng thái:** user duyệt 2026-12-12 (`GPT_Stand_01.png`, vòng 01). Thay sprite cũ cắt từ bảng thiết kế (đầu to, ~2.6 lần chiều cao đầu;
  user đã phóng to PPU 422.8 → 329.6 làm cả người to quá). PROPOSED: màu máy ảnh, dáng cúi xem ảnh, dây quấn cổ tay PHẢI (Claude đề xuất, user duyệt qua ảnh).
- **Yêu cầu user:** giữ thiết kế bảng `NPC_PHOTO_GIRL_Sheet.png` (vòng 03), tỉ lệ chuẩn như NPC khác, đổi dáng thành cầm máy ảnh hồng
  (máy ảnh hồng có dây: DL-514).
- **Ảnh gốc:** `NPC_PHOTO_GIRL_Stand.png` (= `fe-experiment\work\char_quynhanh\GPT_Stand_01.png`, 1024×1536 RGBA; alpha sạch, vùng quầng sáng
  chỉ nằm ở pixel alpha 0). Đính khi vẽ: 1. `NPC_PHOTO_GIRL_Sheet.png`, 2. `NPC_ANH_DUONG_Stand.png` (mẫu tỉ lệ).
- **Xử lý:** alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 507×1448; người cao 1436 px.
- **Unity:** cao **2.85 u** (lần đầu 3.0 u / PPU 478.667; user 2026-12-12 thấy hơi cao → hạ một chút, thấp hơn Ánh Dương 2.93, không vẽ lại) → **PPU 503.86**; pivot Custom (0.4389, 0.0041) = giữa hai giày, đế.
  Gắn vào `BaoEvent_Test` → `NPCs/NPC_PHOTO_GIRL/Body` (cùng file PNG, thay nội dung). Bản cũ: `fe-experiment\work\char_quynhanh\backup_old_stand\`.

## Prompt

```text
Image 1 is the approved design sheet of Quỳnh Anh, a young woman in her early twenties (the GIRL): three views of the same character. It sets her design: hair, face, clothes, bag, colors and drawing style.
Image 2 is another approved character from the same game, standing in a three-quarter view and holding an object in both hands at chest height. Use it ONLY as the example of BODY PROPORTIONS (head size compared with the body, leg length, shoulder width) and of how hands holding an object are drawn in this game. Do not copy that person, her clothes or her hair.
Draw THE GIRL STANDING, in a three-quarter view facing the viewer's LEFT (like the left figure of image 1), holding a small pink camera in both hands, and give me the result as a PNG with a real transparent background.

MANDATORY RULES (follow them literally; do NOT guess, do NOT add anything that is not written here):
R1. She keeps EXACTLY her approved design from image 1: the same long beige-blonde hair, blonde from root to tip, combed back into one ponytail tied at mid-height with a plain dark hair tie, the same softly parted front bangs; the same white short-sleeved button-up shirt with a soft pointed collar, tucked in; the same small warm-yellow cat graphic on her LEFT chest; the same dark indigo straight-leg jeans; the same small cream shoes; the same small brown flap shoulder bag on her LEFT shoulder with its short strap. Same thin soft outline slightly darker than each local color, same flat soft cel shading. Nothing else is added.
R2. NEW PROPORTIONS (the only design change): she must have the same adult head-to-body proportions as the character in image 2. Her head (top of the hair to the chin) is about ONE THIRD of the distance from her chin to the soles of her shoes, about the same head-to-height ratio as image 2. The head is NOT wider than her shoulders plus the upper arms. Longer legs than in image 1: the jeans make up a little more than half of her full height. Slim adult build, a little shorter and slimmer than image 2. Do NOT make the head bigger than in image 2 relative to the body; NOT chibi, NOT a child.
R3. Face: ONLY two small solid dark oval eyes, like image 1, looking down at the back of the camera. NO eyebrows, NO nose, NO mouth, NO blush, NO glasses.
R4. Hands: simple rounded "mitten" hands like images 1 and 2, the same small size; NO separate fingers, NO finger lines. Where a hand closes around the camera, at most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never an outline-colored finger line.
R5. Every color area is ONE flat, uniform fill. No blotches, speckles, glow, shine, sparkles, lens flare or gradients, including on the camera and its lens.
R6. No text, letters, numbers, logos, brand marks or icons anywhere, including on the camera and the bag.

THE CAMERA
1. A small compact digital camera with softly rounded corners, about as wide as her two hands side by side, in flat pastel pink #F2A7C0 with a slightly darker pink #D98AA6 outline and shade.
2. One round lens on the front: a pale pink ring around a flat dark grey-violet #3E3A47 lens disc. One small round button on the top. Nothing else on it.
3. A thin pink #F2A7C0 strap fixed at the camera's left side, hanging in a loose loop around her RIGHT wrist.

POSE
4. She stands relaxed, both feet flat on the floor, weight even, shoulders loose, body turned three-quarters toward the viewer's LEFT.
5. She holds the camera in front of her chest with BOTH hands, a little below the chin, so it does NOT cover her face: her RIGHT hand holds the camera's right end, her LEFT hand supports the left end from below. The lens points toward the viewer's LEFT, the direction she faces; we see the camera's front and lens side at an angle.
6. Her head tilts slightly down toward the camera, as if checking a photo she just took. Cheerful, gentle, a little dreamy.
7. The bag stays on her LEFT shoulder, hanging at her left hip, its strap crossing in front of her LEFT shoulder; the cat graphic stays visible above it. The ponytail falls behind her neck.

LAYOUT AND SCALE
8. Canvas: portrait 2:3, 1024x1536. The whole figure fits with a small empty margin on every side; she fills about 90% of the canvas height. Do not crop anything.
9. Floor line: both shoe soles rest on one horizontal line about 40 px above the bottom edge. The centre of her body is at the horizontal centre of the canvas.

TRANSPARENCY
10. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any color.
11. No halo or glow around the outline; every gap that shows background is fully transparent: between the arms and the body, between the legs, inside the strap loop.
12. The character fully opaque, including light parts (white shirt, cream shoes, pink camera).
13. Nothing added: no floor, no shadow under her, no sparkles, no hearts, no border, no text, no watermark. Use the image tool; do not write or run code.

Before you finish, check each point and fix the image if any fails: (a) head about one third of chin-to-sole, same proportion feel as image 2, not chibi; (b) only two eye dots, no mouth, no nose, no eyebrows; (c) mitten hands, no finger lines; (d) the plain pink camera with one lens and no text is held at chest height in both hands, not covering her face, strap on her RIGHT wrist; (e) ponytail, white shirt with the yellow cat on her LEFT chest, dark jeans, cream shoes and the brown bag on her LEFT shoulder exactly as in image 1; (f) three-quarter view facing the viewer's LEFT, both shoes on the floor line; (g) truly transparent background, no checkerboard, no glow.
```
