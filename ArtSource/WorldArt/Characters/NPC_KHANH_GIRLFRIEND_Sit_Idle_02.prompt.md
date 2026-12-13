# NPC_KHANH_GIRLFRIEND_Sit_Idle_02 — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cử chỉ ngồi yên: buồn, khung 2/2 (thở dài).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_MINHANH_I2.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13.
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Sit_Idle_02.png` (= `fe-experiment\work\expr_round2\GPT_MINHANH_I2.png`). Sprite dáng gốc: `NPC_KHANH_GIRLFRIEND_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 577×1400.
- **Unity:** PPU **581.34** (chân (legs) khớp sprite gốc); pivot Custom (0.4483, 0.02086).

## Prompt (PROMPT_IDLE.md)

## MA-I2. Thở dài, cúi sâu → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_MINHANH_I2.png`

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale, the body shape and the seated legs.
Image 2 is the same character's approved design sheet.
This image is one in-between frame of a short idle animation (the young woman, sad about leaving to study abroad, puts her phone down and sighs heavily). Draw THE SAME character, IDENTICAL to image 1 except for what is described below. Give me the result as a PNG with a real transparent background.

FRAME: heavy sigh
1. Both hands rest loosely on her lap, holding the SAME plain dark phone lying flat on her thighs, screen down.
2. Eyes: closed, drawn as two short downward-curved arcs. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (sad).
3. Head bowed low, shoulders dropped and rounded forward (a heavy sigh). The back does NOT bend at the waist.
4. Extra mark: one small pale grey-blue (#A9C3E8) sigh puff (a little rounded cloud shape) beside her face on the viewer's right.
5. Everything else is EXACTLY as image 1: the head size, the hair, the cardigan, the shoulder bag with the two bear charms on her LEFT side (viewer's right).

LOWER BODY LOCKED
6. From the waist down she is IDENTICAL to image 1, as if traced: the same skirt, knees, lower legs and cream shoes on the same floor line. Do NOT draw the seat or any furniture.

MANDATORY RULES
7. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
8. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige skirt, cream shoes, the cream shoulder bag with the two bear charms and the SAME plain dark phone.
9. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
10. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
11. FRONT view, facing the camera squarely, exactly like image 1. Do not mirror the character.

TRANSPARENCY
12. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
13. No background halo; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the bag strap and the body.
14. The character fully opaque, including the cream top, the cream bag, the cream shoes and the sigh puff.
15. Nothing added except the sigh puff in point 4: no seat, no shadow, no glow, no tears, no gloom lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: skirt, knees, legs and shoes identical to image 1; phone lying on her lap; head bowed low, closed sad eyes; one sigh puff only; no mouth and no nose; real transparent background.
```
