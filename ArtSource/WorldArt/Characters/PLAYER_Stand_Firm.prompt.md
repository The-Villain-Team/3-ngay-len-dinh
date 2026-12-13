# PLAYER_Stand_Firm — biểu cảm khi nói chuyện (P7), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_PLAYER_P7.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `PLAYER_Stand_Firm.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_PLAYER_P7.png`, 1024×1536 RGBA). Sprite dáng gốc: `PLAYER_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 561×1479.
- **Unity:** PPU **503.88** (lum; khớp đầu 1.39); pivot Custom (0.5579, 0.00406) = giữa hai chân, đế.

## Prompt (PROMPT_PLAYER.md)

## P7. Chất vấn, nghiêm (đứng) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\PLAYER_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\PLAYER_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr_day2\GPT_PLAYER_P7.png`
Thoại (Khang): "Khoan đã anh, em thấy anh phạt vậy chưa đúng lắm.", "Bảng nội quy ghi là không được ăn uống trên tàu…", "Phạt thì phải có biên bản, biên lai đàng hoàng chứ anh?", "Nhân viên metro ở đây ai cũng có mã LC hết…", "Có chuyện gì vậy anh?" ; (Nguyên, khi đã nhường ghế và đang đứng) "Anh thu 500 triệu, sao bên nhóm chỉ nhận 500 nghìn?"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: firm and serious, calmly calling someone out
1. Eyes: both eyes dark ovals with a FLAT top edge (narrowed, focused), looking forward toward the viewer's LEFT, inside the glasses. Eyebrows: two short thin eyebrow strokes in the hair colour, visible above the glasses, angled DOWN toward the middle (stern, not angry).
2. Arms and hands: the hand on the viewer's LEFT is raised forward at chest height, palm open and facing forward toward the viewer's LEFT, like saying "hold on, wait"; the hand on the viewer's RIGHT hangs at his side as a loose closed mitten.
3. Head and body: upper body leaning slightly forward toward the viewer's LEFT, chin level, back straight, standing his ground.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the glasses (eyes drawn inside the lenses), messy dark hair with the cowlick, open navy jacket, cream T-shirt, grey trousers, white shoes and the small dark backpack worn on his back.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hand included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the cream T-shirt and the white shoes.
14. Nothing added: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
