# PLAYER_Sit_Smug — biểu cảm khi nói chuyện (P2), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_PLAYER_P2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `PLAYER_Sit_Smug.png` (= `fe-experiment\work\dialogue_expr\GPT_PLAYER_P2.png`, 1024×1536 RGBA). Sprite dáng gốc: `PLAYER_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 490×1485.
- **Unity:** PPU **546.02** (đầu khớp `PLAYER_Sit`: tỉ lệ 1.51); pivot Custom (0.5204, 0.00404) = giữa hai giày, đế.

## Prompt (PROMPT_PLAYER.md)

## P2. Khoe / tự tin (ngồi) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\PLAYER_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\PLAYER_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_PLAYER_P2.png`

Thoại: "Đa cấp thì miễn bàn nhé", "Này, cái đồng hồ của anh bảo anh mới chạy có 300m thôi mà"

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: smug and unimpressed, calling someone's bluff
1. Eyes: half-closed eyes: each eye a dark half oval with a flat top edge, looking straight ahead. Eyebrows: two short thin eyebrow strokes in the hair colour, one raised a little higher than the other.
2. Arms and hands: both arms folded across his chest, the mitten hands tucked against the upper arms.
3. Head and body: back upright against the invisible backrest, chin raised slightly.
4. Extra mark: none.
5. Seated exactly as in image 1: same invisible seat height, knees, lower legs and feet in the same place on the floor line; do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the glasses (eyes drawn inside the lenses), messy dark hair with the cowlick, open navy jacket, cream T-shirt, grey trousers, white shoes and the small dark backpack worn on his back.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream T-shirt and the white shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
