# NPC_KHANH_Sit_Idle_02 — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cử chỉ ngồi yên: hồi hộp, khung 2/2 (ôm bó hoa).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_I2.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13.
- **Ảnh gốc:** `NPC_KHANH_Sit_Idle_02.png` (= `fe-experiment\work\expr_round2\GPT_KHANH_I2.png`). Sprite dáng gốc: `NPC_KHANH_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 468×1517.
- **Unity:** PPU **527.29** (chân (legs) khớp sprite gốc); pivot Custom (0.5035, 0.00493).

## Prompt (PROMPT_IDLE.md)

## K-I2. Ôm chặt bó hoa, nhìn xuống → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_KHANH_I2.png`

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale, the body shape and the seated legs.
Image 2 is the same character's approved design sheet.
This image is one in-between frame of a short idle animation (the young man is nervous because he is about to propose; he hugs the bouquet and checks the flowers). Draw THE SAME character, IDENTICAL to image 1 except for what is described below. Give me the result as a PNG with a real transparent background.

FRAME: hugging the bouquet nervously
1. His LEFT hand (on the viewer's RIGHT) pulls the SAME pink bouquet in kraft paper closer, upright against the middle of his chest, the flowers just under his chin. The bouquet is the SAME size as in image 1: the cluster of pink flowers about as wide as his face. The silver watch stays tight on his LEFT wrist.
2. His RIGHT hand (on the viewer's LEFT) still holds the SAME plain dark phone, lowered to rest on his RIGHT thigh, the screen down. Phone the SAME size as in image 1.
3. Head bowed slightly, looking down at the flowers. Eyes: dark ovals inside the glasses, looking down. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends. Shoulders raised a little (tense).
4. Extra mark: a faint soft rose (#D77A91) blush patch on each cheek, below the glasses.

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
13. The character fully opaque, including the kraft paper wrapping and the pink flowers.
14. Nothing added except the blush in point 4: no seat, no shadow, no glow, no hearts, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: hips, thighs, knees and shoes identical to image 1; bouquet same size, hugged to the chest in the LEFT hand; phone same size on the RIGHT thigh; no mouth and no nose; real transparent background.
```
