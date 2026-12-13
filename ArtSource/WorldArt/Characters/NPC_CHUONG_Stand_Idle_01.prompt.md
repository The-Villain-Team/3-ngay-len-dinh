# NPC_CHUONG_Stand_Idle_01 — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cử chỉ đứng yên: lau mồ hôi, khung 1/3 (tay đưa lên).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_CHUONG_I1.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: không vẽ giọt mồ hôi.
- **Ảnh gốc:** `NPC_CHUONG_Stand_Idle_01.png` (= `fe-experiment\work\expr_round2\GPT_CHUONG_I1.png`). Sprite dáng gốc: `NPC_CHUONG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 535×1517.
- **Unity:** PPU **458.99** (chân (legs) khớp sprite gốc); pivot Custom (0.5058, 0.00464).

## Prompt (PROMPT_IDLE.md)

## C-I1. Tay đang đưa lên → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_CHUONG_I1.png`

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale, the view and the body.
Image 2 is the same character's approved design sheet.
This image is one in-between frame of a short idle animation (the man wipes sweat off his forehead because the carriage is hot). Draw THE SAME character, IDENTICAL to image 1 except for what is described below. Give me the result as a PNG with a real transparent background.

FRAME: arm rising
1. His RIGHT arm (the arm on the viewer's LEFT, nearer the front) is bent and halfway up: the forearm angled up, the mitten hand at the height of his chin, a little in front of his face, the back of the hand toward the viewer.
2. Eyes: the same dark ovals as image 1, looking slightly up. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (tired from the heat).
3. Everything else is EXACTLY as image 1, as if traced: the head size, head angle and position, the hair, the torso, the LEFT arm hanging down, the hips, the legs and the shoes on the same floor line.

MANDATORY RULES
4. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
5. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark hair with the grey patch at the temple, light blue short-sleeved shirt with collar, the lanyard with the cream ID badge, black belt, navy trousers and black shoes. No towel, no handkerchief, no new objects.
6. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
7. Same pixel scale: the head exactly the same size and at the same place as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
8. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT. Do not mirror the character.

TRANSPARENCY
9. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
10. No background halo; every gap that shows background is fully transparent: between each arm and the body, between the raised arm and the head, between the legs.
11. The character fully opaque, including the cream ID badge.
12. Nothing added: no seat, no shadow, no glow, no motion lines, NO sweat drops or droplets anywhere, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: only the RIGHT arm and the eyebrows changed; legs, hips, torso, head size and position identical to image 1; no mouth and no nose; real transparent background.
```
