# NPC_KHANH_GIRLFRIEND_Stand_Sad — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: Minh Anh đứng, buồn (p3, p4).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_MINHANH_S2.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: Minh Anh ĐỨNG lúc cầu hôn.
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Stand_Sad.png` (= `fe-experiment\work\expr_round2\GPT_MINHANH_S2.png`). Sprite dáng gốc: `NPC_KHANH_GIRLFRIEND_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 514×1494.
- **Unity:** PPU **551.23** (đầu khớp sprite gốc); pivot Custom (0.4932, 0.00469).

## Prompt (PROMPT_PROPOSAL.md)

## MA-S2. Buồn ("thật ra em sắp phải đi du học", "Em nghĩ chúng ta...") → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_MINHANH_S2.png`

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: sad and heavy-hearted, telling her boyfriend she must leave to study abroad
1. Eyes: short flat dark lines looking down toward the floor on the viewer's left. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (sad).
2. Arms and hands: both hands held together low in front of her skirt, holding the SAME plain dark phone loosely between them, the screen turned toward her.
3. Head and body: head bowed, shoulders dropped and drawn in.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige long skirt, cream shoes, the cream shoulder bag with the two bear charms on the same shoulder as image 1 and the SAME plain dark phone.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the bag strap and the body, between the shoes.
13. The character fully opaque, including the cream top, the cream bag and the cream shoes.
14. Nothing added: no seat, no shadow, no glow, no tears, no gloom lines, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: head bowed, flat-line eyes, sad eyebrows; both hands low holding the phone; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; real transparent background.
```
