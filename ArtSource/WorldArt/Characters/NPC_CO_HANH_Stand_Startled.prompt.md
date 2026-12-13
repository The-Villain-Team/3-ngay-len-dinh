# NPC_CO_HANH_Stand_Startled — biểu cảm khi nói chuyện (H3), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_HANH_H3.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CO_HANH_Stand_Startled.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_HANH_H3.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CO_HANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 570×1461.
- **Unity:** PPU **527.9** (height (head match locked on the cap, 2026-12-14); khớp đầu 1.405); pivot Custom (0.407, 0.00479) = giữa hai chân, đế.

## Prompt (PROMPT_HANH.md)

## H3. Hốt hoảng (đồ rơi) → lưu `GPT_HANH_H3.png`
Thoại: "Ối cháu ơi... tàu giật một cái, đồ trong túi cô rơi tứ tung hết rồi.", "Thôi cháu ơi, rơi lung tung hết rồi..."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: startled, dismayed, "oh no, everything fell out!"
1. Eyes: both eyes larger round dark ovals, wide open. Eyebrows: two short thin eyebrow strokes in the hair colour, just under the cap brim, raised high and tilted up at the inner ends.
2. Arms and hands: both gloved hands raised beside her face, open, palms toward the viewer, in shock. The cloth bundle bag is no longer in her arms: it hangs from her forearm on the viewer's RIGHT by its knot, loose, half empty and sagging, the knot undone.
3. Head and body: upper body jerked slightly back, shoulders up, head looking down toward the floor in front of her (toward the viewer's LEFT).
4. Extra mark: one LARGE light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline beside the temple, touching the outline of the cap or hair; plus three tiny short straight "shock" strokes in dark grey above the cap.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: the white face mask still covers the lower face; NO mouth, NO nose drawn. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra marks in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark grey cap, the short black hair, the white face mask with its ear loop, the dark grey zip jacket with a stand collar, the dark grey mitten gloves, the cream cloth bundle bag, the black trousers and the black shoes.
8. Hands: the dark grey gloves are small rounded mittens with NO separated fingers.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the white mask and the cream bag.
14. Nothing added except the extra marks in point 4: NO food, boxes or objects falling or on the floor, no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: mask still on, no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten gloves; nothing falling; real transparent background.
```
