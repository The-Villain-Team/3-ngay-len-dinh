# NPC_PINK_HAIR_GIRL_Sit_Surprised — biểu cảm khi nói chuyện (N1), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_NHI_N1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_PINK_HAIR_GIRL_Sit_Surprised.png` (= `fe-experiment\work\dialogue_expr\GPT_NHI_N1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_PINK_HAIR_GIRL_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 494×1516.
- **Unity:** PPU **624.76** (đầu khớp `NPC_PINK_HAIR_GIRL_Sit`: tỉ lệ 1.3125; cả người cao hơn gốc 6% → lấy cỡ giữa khớp đầu 606.64 và khớp chiều cao (user 2026-12-13)); pivot Custom (0.499, 0.00462) = giữa hai giày, đế.

## Prompt (PROMPT_NHI.md)

## N1. Bất ngờ (ngồi) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_PINK_HAIR_GIRL_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_PINK_HAIR_GIRL_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_NHI_N1.png`

Thoại: "Trời, cậu hỏi thẳng như vậy luôn hả?"

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: taken aback by a blunt question
1. Eyes: both eyes larger round dark ovals, wide open. Eyebrows: two short thin eyebrow strokes in the hair colour, raised high.
2. Arms and hands: her RIGHT hand (on the viewer's LEFT) pressed flat on her chest; her LEFT hand stays on her knee with the watch visible.
3. Head and body: upper body leaning back against the invisible backrest, head pulled back a little.
4. Extra mark: none.
5. Seated exactly as in image 1: same invisible seat height, knees, lower legs and feet in the same place on the floor line; do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the pink bob hair with the cat hair clip, the gold necklace with the small pendant, dark grey T-shirt, grey wide trousers, cream shoes and the pink watch on her LEFT wrist.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The pink watch stays on her LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
