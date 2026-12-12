# NPC_KHANH_GIRLFRIEND_Sit_Flustered — biểu cảm khi nói chuyện (G2), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANHGF_G2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Sit_Flustered.png` (= `fe-experiment\work\dialogue_expr\GPT_KHANHGF_G2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANH_GIRLFRIEND_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 584×1486.
- **Unity:** PPU **597.73** (đầu khớp `NPC_KHANH_GIRLFRIEND_Sit`: tỉ lệ 1.3675); pivot Custom (0.4366, 0.00471) = giữa hai giày, đế.

## Prompt (PROMPT_KHANHGF.md)

## G2. Bối rối, từ chối — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_GIRLFRIEND_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_GIRLFRIEND_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_KHANHGF_G2.png`

Thoại: "...Hả?", "Xin lỗi nha, mình có bạn trai rồi"

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: caught off guard, politely turning someone down
1. Eyes: both eyes larger round dark ovals. Eyebrows: no eyebrows (as in image 1).
2. Arms and hands: her RIGHT hand (on the viewer's LEFT) raised in front of her chest, palm toward the viewer, as a gentle 'no'; her LEFT hand holds the phone on her lap.
3. Head and body: upper body leaning back and slightly away, head pulled back.
4. Extra mark: one small light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline, beside the temple, touching the outline of the head or hair.
5. Seated exactly as in image 1: same invisible seat height, knees, lower legs and feet in the same place on the floor line; do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige skirt, cream shoes, the cream shoulder bag with the two bear charms on her LEFT side and the SAME plain dark phone as in image 1.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the bag strap and the body.
13. The character fully opaque, including the light parts: the cream top, the cream bag and the cream shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
