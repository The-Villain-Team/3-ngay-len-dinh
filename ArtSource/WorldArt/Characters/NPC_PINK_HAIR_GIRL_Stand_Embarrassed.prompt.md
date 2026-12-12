# NPC_PINK_HAIR_GIRL_Stand_Embarrassed — biểu cảm khi nói chuyện (N4), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_NHI_N4.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_PINK_HAIR_GIRL_Stand_Embarrassed.png` (= `fe-experiment\work\dialogue_expr\GPT_NHI_N4.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_PINK_HAIR_GIRL_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 480×1453.
- **Unity:** PPU **480.57** (đầu khớp `NPC_PINK_HAIR_GIRL_Stand`: tỉ lệ 1.005; cả người cao hơn gốc 7% → lấy cỡ giữa khớp đầu 465.07 và khớp chiều cao (user 2026-12-13)); pivot Custom (0.4885, 0.00413) = giữa hai giày, đế.

## Prompt (PROMPT_NHI.md)

## N4. Ngượng ngùng (đứng) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_PINK_HAIR_GIRL_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_PINK_HAIR_GIRL_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_NHI_N4.png`

Thoại: "Thật ra... cũng đẹp đấy.", "Sau này cứ đường đường chính chính mà chụp hình cho mình nhé."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: shy and flustered, quietly pleased
1. Eyes: dark oval eyes shifted toward the far side of the face, glancing away. Eyebrows: no eyebrows (as in image 1).
2. Arms and hands: her RIGHT hand (on the viewer's LEFT) tucks a lock of hair behind her ear, elbow raised; her LEFT hand holds her RIGHT elbow across her body.
3. Head and body: head turned slightly away and tilted down, shoulders drawn in a little.
4. Extra mark: two soft pink (#F2A0A8) oval blush patches on the cheeks just under the eyes, flat, no hatching.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the pink bob hair with the cat hair clip, the gold necklace with the small pendant, dark grey T-shirt, grey wide trousers, cream shoes and the pink watch on her LEFT wrist.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The pink watch stays on her LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
