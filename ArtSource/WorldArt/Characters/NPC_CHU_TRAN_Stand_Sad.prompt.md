# NPC_CHU_TRAN_Stand_Sad — biểu cảm khi nói chuyện (T1), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_TRAN_T1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CHU_TRAN_Stand_Sad.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_TRAN_T1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CHU_TRAN_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 481×1467.
- **Unity:** PPU **505.68** (lum; khớp đầu 1.205); pivot Custom (0.5177, 0.00409) = giữa hai chân, đế.

## Prompt (PROMPT_TRAN.md)

## T1. Buồn, nhớ con → lưu `GPT_TRAN_T1.png`
Thoại: "Nè, đây là tên con gái chú. Lâu lắm rồi chú không gặp nó.", "…chú với nó cãi nhau nên cũng không còn liên lạc nữa.", "Hồi đó chú ép nó học IT…", "…rồi chặn điện thoại chú luôn.", "Lần này chú lên Sài Gòn hai hôm rồi… mà vẫn chưa gặp được nó."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: quietly sad, missing his daughter, regretful
1. Eyes: both eyes half-closed and looking down: each eye a dark half oval with a FLAT top edge. Eyebrows: two short thin eyebrow strokes in the hair colour, tilted UP at the inner ends (sad).
2. Arms and hands: both hands hold the closed brown notebook low against his belly, pressed to him, as if holding something precious.
3. Head and body: head bowed a little lower than in image 1, shoulders drooping and rounded, back slightly curved.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; sandals on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the short black hair, the beige short-sleeved shirt with buttons, the brown belt with a grey buckle, the blue-grey trousers, the brown sandals, and the brown notebook with the dark pen clipped on top.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1, the notebook the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, sandals near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the beige shirt.
14. Nothing added: no seat, no shadow under the character, no glow, no tears, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head and notebook the same size as in image 1; mitten hands; real transparent background.
```
