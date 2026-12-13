# NPC_KHANH_Sit_Idle_01 — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cử chỉ ngồi yên: hồi hộp, khung 1/2 (liếc điện thoại).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_I1_nodrop.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: bỏ giọt mồ hôi → Claude xoá bằng script (GPT_KHANH_I1_nodrop.png).
- **Ảnh gốc:** `NPC_KHANH_Sit_Idle_01.png` (= `fe-experiment\work\expr_round2\GPT_KHANH_I1_nodrop.png`). Sprite dáng gốc: `NPC_KHANH_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 445×1390.
- **Unity:** PPU **504.03** (chân (legs) khớp sprite gốc); pivot Custom (0.5061, 0.00424).

## Prompt (PROMPT_IDLE.md)

## K-I1. Liếc điện thoại xem giờ → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_KHANH_I1.png`

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale, the body shape and the seated legs.
Image 2 is the same character's approved design sheet.
This image is one in-between frame of a short idle animation (the young man is nervous because he is about to propose; he checks the time on his phone). Draw THE SAME character, IDENTICAL to image 1 except for what is described below. Give me the result as a PNG with a real transparent background.

FRAME: nervously checking the phone
1. His RIGHT hand (on the viewer's LEFT) lifts the SAME plain dark phone up close in front of his chest, just below his chin, the screen toward his face. The phone is the SAME size as in image 1.
2. Head tilted down toward the phone. Eyes: dark ovals inside the glasses, looking down at the phone. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (worried).
3. Extra mark: one small light-blue (#A9C3E8) teardrop sweat drop with a thin darker blue outline beside his head on the viewer's right.
4. His LEFT hand (on the viewer's RIGHT) holds the SAME pink bouquet in kraft paper EXACTLY as in image 1: same place, same angle, same size, the silver watch tight on his LEFT wrist.

LOWER BODY LOCKED
5. From the waist down he is IDENTICAL to image 1, as if traced: the same hips, thighs, knees, lower legs and black shoes on the same floor line. The torso has the same length; the shirt hem at the same height. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes and the silver watch tight on his LEFT wrist right next to the hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. FRONT view, facing the camera squarely, exactly like image 1. Do not mirror the character.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the kraft paper wrapping, the pink flowers and the sweat drop.
14. Nothing added except the sweat drop in point 3: no seat, no shadow, no glow, no clock, nothing drawn on the phone screen, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: hips, thighs, knees and shoes identical to image 1; phone raised in the RIGHT hand, same size; bouquet unchanged in the LEFT hand; one sweat drop; no mouth and no nose; real transparent background.
```
