# PLAYER_Stand_Smug — biểu cảm khi nói chuyện (P1), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_PLAYER_P1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `PLAYER_Stand_Smug.png` (= `fe-experiment\work\dialogue_expr\GPT_PLAYER_P1.png`, 1024×1536 RGBA). Sprite dáng gốc: `PLAYER_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 508×1464.
- **Unity:** PPU **472.16** (đầu khớp `PLAYER_Stand`: tỉ lệ 1.3025); pivot Custom (0.439, 0.0041) = giữa hai giày, đế.

## Prompt (PROMPT_PLAYER.md)

## P1. Khoe / tự tin (đứng) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\PLAYER_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\PLAYER_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_PLAYER_P1.png`

Thoại: "Mình hay được khen là thợ chụp đại tài đấy", "Thì mình đã nói rồi mà"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: smug, proudly showing off
1. Eyes: both eyes closed as small upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1. Eyebrows: two short thin eyebrow strokes in the hair colour, raised confidently, visible above the glasses.
2. Arms and hands: his RIGHT hand (on the viewer's LEFT) is raised to his chest, the thumb pointing at himself; his LEFT hand rests on his LEFT hip, elbow out.
3. Head and body: chest pushed out, chin raised a little, head tipped slightly back.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the glasses (eyes drawn inside the lenses), messy dark hair with the cowlick, open navy jacket, cream T-shirt, grey trousers, white shoes and the small dark backpack worn on his back.
8. Hands: small rounded mitten hands with NO separated fingers, except one short rounded thumb on the RIGHT hand. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream T-shirt and the white shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
