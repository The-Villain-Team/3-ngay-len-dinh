# NPC_CHUONG_Stand_Idle_03 — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cử chỉ đứng yên: lau mồ hôi, khung 3/3 (vẩy tay).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_CHUONG_I3.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: không vẽ giọt mồ hôi.
- **Ảnh gốc:** `NPC_CHUONG_Stand_Idle_03.png` (= `fe-experiment\work\expr_round2\GPT_CHUONG_I3.png`). Sprite dáng gốc: `NPC_CHUONG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 745×1500.
- **Unity:** PPU **453.78** (chân (legs) khớp sprite gốc); pivot Custom (0.6438, 0.00389).

## Prompt (PROMPT_IDLE.md)

## C-I3. Vẩy tay, thở ra → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_CHUONG_I3.png`

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale, the view and the body.
Image 2 is the same character's approved design sheet.
This image is one in-between frame of a short idle animation (the man has just wiped his forehead and gives his hand a loose shake). Draw THE SAME character, IDENTICAL to image 1 except for what is described below. Give me the result as a PNG with a real transparent background.

FRAME: shaking the hand loose
1. His RIGHT arm (the arm on the viewer's LEFT, nearer the front) is bent, the forearm pointing out sideways toward the viewer's left at shoulder height, the mitten hand open and loose, a little away from the head, as if giving the hand a small shake.
2. Eyes: the same dark ovals as image 1, half-closed (top third cut by a straight lid line), tired. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends.
3. Everything else is EXACTLY as image 1, as if traced: the head size, angle and position, the hair, the torso, the LEFT arm hanging down, the hips, the legs and the shoes on the same floor line.
4. No sweat: do NOT draw any sweat drop, droplet, water or shine anywhere.

MANDATORY RULES
5. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
6. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark hair with the grey patch at the temple, light blue short-sleeved shirt with collar, the lanyard with the cream ID badge, black belt, navy trousers and black shoes. No towel, no handkerchief, no new objects.
7. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
8. Same pixel scale: the head exactly the same size and at the same place as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
9. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT. Do not mirror the character.

TRANSPARENCY
10. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
11. No background halo; every gap that shows background is fully transparent: between each arm and the body, between the legs.
12. The character fully opaque, including the cream ID badge.
13. Nothing added: no sweat drops, no droplets, no seat, no shadow, no glow, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: only the RIGHT arm, eyes and eyebrows changed; NO sweat drops anywhere; legs, hips, torso, head size and position identical to image 1; no mouth and no nose; real transparent background.
```
