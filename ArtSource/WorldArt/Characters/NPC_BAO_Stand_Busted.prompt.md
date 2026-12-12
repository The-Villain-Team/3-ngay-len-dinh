# NPC_BAO_Stand_Busted — biểu cảm khi nói chuyện (B2), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_BAO_B2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_BAO_Stand_Busted.png` (= `fe-experiment\work\dialogue_expr\GPT_BAO_B2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_BAO_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 511×1510.
- **Unity:** PPU **492.1** (đầu khớp `NPC_BAO_Stand`: tỉ lệ 1.0525); pivot Custom (0.4883, 0.00397) = giữa hai giày, đế.

## Prompt (PROMPT_BAO.md)

## B2. Bị lật tẩy đồng hồ — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_BAO_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_BAO_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_BAO_B2.png`

Thoại: "Ơ... ơ... chắc là nó bị hỏng ở đâu đó rồi.", "À mà thôi, anh cũng hồi phục rồi..."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: caught lying, flustered and dodging
1. Eyes: dark oval eyes shifted toward the far side of the face, looking away from the viewer's left. Eyebrows: no eyebrows (as in image 1).
2. Arms and hands: his RIGHT hand (on the viewer's LEFT) scratches the back of his head; his LEFT arm is pulled behind his back, hiding the smartwatch wrist from view.
3. Head and body: shoulders hunched, head turned slightly away, leaning back a little.
4. Extra mark: one larger light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline beside the temple, touching the headband.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the cream headband, spiky dark hair, cheek bandage, orange T-shirt with navy trims, navy crossbody strap, navy shorts with the light stripe, the smartwatch on his LEFT wrist and the cream shoes.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The smartwatch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream headband, the bandage and the cream shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
