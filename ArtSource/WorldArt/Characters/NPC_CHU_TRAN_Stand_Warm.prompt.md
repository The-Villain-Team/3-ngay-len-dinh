# NPC_CHU_TRAN_Stand_Warm — biểu cảm khi nói chuyện (T2), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_TRAN_T2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CHU_TRAN_Stand_Warm.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_TRAN_T2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CHU_TRAN_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 453×1369.
- **Unity:** PPU **453.23** (lum; khớp đầu 1.08); pivot Custom (0.4989, 0.00511) = giữa hai chân, đế.

## Prompt (PROMPT_TRAN.md)

## T2. Mỉm cười ấm áp → lưu `GPT_TRAN_T2.png`
Thoại: "Ùm, con bé cũng giống như tia nắng của gia đình chú vậy.", "(Chú mỉm cười, vuốt nhẹ trang sổ.)", "Ùm chú cảm ơn.", "Ùm chú cảm ơn con. Chú sẽ tìm cách gặp lại nó."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: warm, tender smile, full of love for his daughter
1. Eyes: both eyes closed as small gentle upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1. Eyebrows: two short thin eyebrow strokes in the hair colour, soft, tilted slightly up at the inner ends (tender).
2. Arms and hands: the notebook is now OPEN, held flat in the hand on the viewer's RIGHT at chest height, the open pages facing up and a little toward the viewer; the hand on the viewer's LEFT rests flat and gently on the open page, stroking it. The open pages are pale cream with only a few faint thin grey lines, NO letters, NO readable writing.
3. Head and body: head lifted a little compared with image 1 and tilted slightly to the side, shoulders relaxed.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; sandals on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the short black hair, the beige short-sleeved shirt with buttons, the brown belt with a grey buckle, the blue-grey trousers, the brown sandals, and the brown notebook (the dark pen may lie on the open page).
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1, the notebook the same size as in image 1 when closed (twice as wide when open). Portrait canvas 1024x1536, the figure centred horizontally, sandals near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the beige shirt and the cream pages.
14. Nothing added: no seat, no shadow under the character, no glow, no hearts, no speech bubble, no motion lines, no text or letters anywhere, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; notebook open with no writing; mitten hands; real transparent background.
```
