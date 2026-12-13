# NPC_SHY_GIRL_Stand_* — bạn nữ rụt rè đứng ngưỡng mộ cặp đôi (user duyệt 2026-12-13)

Dùng: sau cảnh cầu hôn của Khánh, trong màn đen cô nhường ghế T4-11 cho Khánh và đứng bên trái cặp đôi, lặp
Base → Admire → Admire → Dreamy → Admire (`ProposalOnlooker._admire`, giữ 0.6–1.2 s/khung).

File gốc (ChatGPT, user duyệt): `NPC_SHY_GIRL_Stand_Base.png` (GPT_01), `_Admire.png` (GPT_02), `_Dreamy.png` (GPT_03).
Hậu kỳ (`fe-experiment/tools/shy_girl_stand_post.py`): bỏ quầng sáng nền (alpha 170→248), **thêm 2 má hồng #F4A296** (user 2026-12-13:
"lúc đứng mất 2 má hồng → bổ sung") đặt theo vị trí + góc nghiêng mắt của từng khung, căn chân theo Base, cắt chung khung 486×1386.
Import: Single, PPU 570 (cùng cỡ đầu khung ngồi), pivot (0.4928, 0.0029) = giữa hai bàn chân, Mesh Tight, không nén.

## Đầu vào user
# INPUT — Bạn nữ nhút nhát ĐỨNG ngưỡng mộ (NPC_SHY_GIRL_Stand_*, PROPOSED, Claude đề xuất 2026-12-13)

> User 2026-12-13: sau màn chớp đen của cảnh cầu hôn, cô ấy nhường ghế T4-11 cho Khánh, **đứng gần đó**, có **animation nhìn sang ngưỡng mộ** cặp đôi.
> Không cần đi bộ (chuyển chỗ trong lúc màn đen). Thiết kế giữ nguyên bảng đã duyệt `NPC_SHY_GIRL_Sheet.png` + khung ngồi đã duyệt.

Vị trí: đứng bên TRÁI Khánh (T4-11) trên màn hình, khoảng x 153.2 (cửa giữa-phải toa 4 ở 150.0; bench C kết thúc 146.3) → mọi ánh nhìn hướng sang PHẢI người xem.
Vẽ thẳng mặt như các khung ngồi (mắt liếc phải), không vẽ ¾ quay trái + lật, để giống khung ngồi.

Khung đứng:
- **Stand_Base** — đứng thẳng, hai chân khép, hai tay (găng nửa trong tay áo) chắp trước ngực, mắt chấm liếc sang PHẢI.
- **Stand_Admire** — mắt cong cười (U ngược), đầu nghiêng ~8° sang PHẢI, vai nhô lên chút, tay vẫn chắp trước ngực (như `Sit_Happy`).
- **Stand_Dreamy** — hai tay áp vào nhau dưới cằm, đầu nghiêng ~12° sang PHẢI, người nghiêng nhẹ sang phải, mắt cong cười.

Vòng (đề xuất): Base → Admire → Admire → Dreamy → Admire, giữ 0.6–1.2 s mỗi khung. Không má hồng, không tim, không lấp lánh (giống quy tắc khung ngồi).

## Prompt

### PROMPT_01_StandBase
Attach in this order:
- Image 1: 3-ngay-len-dinh/ArtSource/WorldArt/Characters/NPC_SHY_GIRL_Sheet.png
- Image 2: 3-ngay-len-dinh/Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_SHY_GIRL_Sit_Base.png
Save result as: fe-experiment/work/char_shy_girl_stand/GPT_01.png

```
Image 1 is the approved character design sheet of a shy young woman (three standing views). Image 2 is the approved in-game sprite of the SAME girl sitting: it shows the exact face, line weight, colors and drawing style used in the game.
Draw this same girl STANDING, as ONE single full-body figure, and give me the result as a PNG with a real transparent background, portrait canvas 1024 x 1536 px.

MANDATORY RULES (follow them literally; do NOT add anything that is not written here):
R1. Identity: exactly the girl of images 1 and 2: dark brown chin-length bob with thick straight bangs (#3A2E2C), loose lavender hoodie (#B9A7DA) with the hood lying on her back and two drawstrings, sleeves long enough to cover half of each hand, navy pleated knee-length skirt (#3D4670), white knee socks (#F2F1EC), small brown flat shoes (#8A5A44). Same body size, head size and proportions as the RIGHT (front) view of image 1. No glasses, no bag, no phone, no accessories.
R2. Face: ONLY two small dark oval eyes, like image 2. NO cheek blushes, NO pink on the cheeks, NO eyebrows, NO nose, NO mouth, NO sweat drops, NO hearts, NO sparkles, NO symbols, NO motion lines.
R3. Style: exactly the line style of image 2: thin soft outline slightly darker than each local color; every color area is ONE perfectly flat, uniform fill; no shading, no gradients, no glow, no texture, no fabric folds except the skirt pleat lines and the hoodie seams already in image 1.
R4. Hands: simple rounded mitten hands without separate fingers, half covered by the lavender sleeves. No extra hands.
R5. Real alpha channel: every background pixel fully transparent; no checkerboard, no white or grey background, no floor, no shadow under the feet, no glow around the figure.
R6. No text, letters, numbers or logos anywhere.

POSE
1. Front view, like the RIGHT figure of image 1: she stands straight, feet close together, both shoes flat on one horizontal floor line, toes pointing to the viewer.
2. Both sleeve-covered mitten hands are clasped together in front of the middle of her chest, the elbows close to her body (shy and gentle).
3. Her head is straight; both eyes look SLIGHTLY toward the viewer's RIGHT, exactly like image 2.

FRAMING
4. The whole figure is centered horizontally. The soles of the shoes sit 20 px above the bottom edge of the canvas; the top of the hair is about 80 px below the top edge.

Before answering, check: one girl only; front view; hands clasped at the chest; eyes looking slightly to the viewer's right; no blush, no mouth, no nose; transparent background; same colors and line style as image 2.
```

### PROMPT_02_Admire
Attach: Image 1 = fe-experiment/work/char_shy_girl_stand/GPT_01_APPROVED.png
Save result as: fe-experiment/work/char_shy_girl_stand/GPT_02.png

```
Image 1 is the approved shy girl standing ("BASE"). Edit image 1 and give me the result as a PNG with a real transparent background, on the SAME canvas size (1024 x 1536).
KEEP PIXEL-IDENTICAL: the canvas, the position and size of the girl, the floor line, legs, socks, shoes and skirt, the hoodie, hair and colors, and the drawing style. Change ONLY what is written below.

MANDATORY RULES (follow them literally; do NOT add anything that is not written here):
R1. Face: still ONLY the two small dark eyes, NO cheek blushes, NO pink on the cheeks. NO eyebrows, NO nose, NO mouth, NO sweat drops, NO tears, NO hearts, NO sparkles, NO symbols, NO motion lines.
R2. Every color area is ONE perfectly flat, uniform fill, thin soft outline, same as image 1. No glow, shine or gradients.
R3. No text, letters, numbers or logos anywhere.
R4. REALISTIC PROPORTIONS: the head and arms keep exactly the same size as in image 1; nothing stretched; no extra hands; the hands stay small mitten hands half covered by the lavender sleeves.
R5. Real alpha channel: every background pixel fully transparent; no checkerboard, no dark or black background, no glow or halo around the figure.

CHANGE
1. ADMIRE: she watches a happy couple on the viewer's RIGHT and admires them. Her head tilts a little (about 8 degrees) toward the viewer's RIGHT; her shoulders lift a little.
2. Both eyes are drawn as two small UPWARD-CURVED closed arcs (smiling eyes, like upside-down "U" shapes), in the same dark ink color.
3. The hands stay clasped together in front of the middle of her chest, exactly as in image 1.

Before answering, check: only the head tilt, the shoulders and the eyes changed; legs, skirt and shoes are identical to image 1; no blush, no mouth; transparent background with no halo.
```

### PROMPT_03_Dreamy
Attach: Image 1 = fe-experiment/work/char_shy_girl_stand/GPT_01_APPROVED.png
Save result as: fe-experiment/work/char_shy_girl_stand/GPT_03.png

```
Image 1 is the approved shy girl standing ("BASE"). Edit image 1 and give me the result as a PNG with a real transparent background, on the SAME canvas size (1024 x 1536).
KEEP PIXEL-IDENTICAL: the canvas, the position and size of the girl, the floor line, legs, socks, shoes and skirt, hair and colors, and the drawing style. Change ONLY what is written below.

MANDATORY RULES (follow them literally; do NOT add anything that is not written here):
R1. Face: still ONLY the two small dark eyes, NO cheek blushes, NO pink on the cheeks. NO eyebrows, NO nose, NO mouth, NO sweat drops, NO tears, NO hearts, NO sparkles, NO symbols, NO motion lines.
R2. Every color area is ONE perfectly flat, uniform fill, thin soft outline, same as image 1. No glow, shine or gradients.
R3. No text, letters, numbers or logos anywhere.
R4. REALISTIC PROPORTIONS: the head and arms keep exactly the same size as in image 1; nothing stretched; no extra hands; the hands stay small mitten hands half covered by the lavender sleeves.
R5. Real alpha channel: every background pixel fully transparent; no checkerboard, no dark or black background, no glow or halo around the figure.

CHANGE
1. DREAMY: she is touched, watching a happy couple on the viewer's RIGHT. Her head tilts about 12 degrees toward the viewer's RIGHT and her upper body leans very slightly toward the viewer's RIGHT; her feet stay exactly where they are in image 1.
2. Both eyes are drawn as two small UPWARD-CURVED closed arcs (smiling eyes, like upside-down "U" shapes), in the same dark ink color.
3. Both sleeve-covered mitten hands are pressed together, palms touching, just under her chin, the elbows close to her body.

Before answering, check: the feet, socks and shoes are identical to image 1; hands under the chin; head tilted to the viewer's right; no blush, no mouth; transparent background with no halo.
```
