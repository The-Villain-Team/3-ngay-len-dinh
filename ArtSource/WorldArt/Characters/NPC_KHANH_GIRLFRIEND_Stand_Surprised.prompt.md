# NPC_KHANH_GIRLFRIEND_Stand_Surprised — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: Minh Anh đứng, bất ngờ (p1).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_MINHANH_S1.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: Minh Anh ĐỨNG lúc cầu hôn.
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Stand_Surprised.png` (= `fe-experiment\work\expr_round2\GPT_MINHANH_S1.png`). Sprite dáng gốc: `NPC_KHANH_GIRLFRIEND_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 451×1481.
- **Unity:** PPU **522.46** (đầu khớp sprite gốc); pivot Custom (0.4246, 0.00405).

## Prompt (PROMPT_PROPOSAL.md)

## MA-S1. Bất ngờ ("Khánh? Sao anh lại ở đây...") → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_MINHANH_S1.png`

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: startled and surprised, her boyfriend suddenly appears in front of her
1. Eyes: big round dark ovals, each with one tiny white highlight dot, looking toward the viewer's left. Eyebrows: two short thin strokes in the hair colour, raised high.
2. Arms and hands: her hand on the viewer's LEFT still holds the SAME plain dark phone, now lowered to waist height, forgotten; her other hand is raised to the middle of her chest, the mitten hand lightly pressed there.
3. Head and body: upper body leaning slightly back, shoulders lifted a little.
4. Extra mark: three short pale yellow (#F4BE8A) surprise strokes fanning out above her head.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the extra mark, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige long skirt, cream shoes, the cream shoulder bag with the two bear charms on the same shoulder as image 1 and the SAME plain dark phone.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the bag strap and the body, between the shoes.
13. The character fully opaque, including the cream top, the cream bag and the cream shoes.
14. Nothing added except the mark in point 4: no seat, no shadow, no glow, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: big surprised eyes, raised eyebrows; phone lowered; one hand on the chest; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; real transparent background.
```
