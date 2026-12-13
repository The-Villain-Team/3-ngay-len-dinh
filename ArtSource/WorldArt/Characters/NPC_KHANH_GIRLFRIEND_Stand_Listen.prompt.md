# NPC_KHANH_GIRLFRIEND_Stand_Listen — vòng 2 biểu cảm (2026-12-13)

- **Là gì:** cầu hôn: Minh Anh đứng lắng nghe Khánh (p5–p8).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_MINHANH_S4.png`).
- **Đầu vào user:** user: không quay về dáng mặc định, giữ biểu cảm.
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Stand_Listen.png` (= `fe-experiment\work\expr_round2\GPT_MINHANH_S4.png`). Sprite gốc: `NPC_KHANH_GIRLFRIEND_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2b.py`: dọn alpha, cắt sát + đệm 6 px → 459×1477.
- **Unity:** PPU **527.06** (đầu khớp sprite gốc (pha chiều cao vì người cao hơn ≥6%)); pivot Custom (0.4412, 0.00406).

## Prompt (PROMPT_LISTEN.md)

# MA-S4. Minh Anh đứng — lắng nghe Khánh (p5–p8: "Không!" … "cùng nhau tìm cách được không em?") (2026-12-13)

User 2026-12-13: cảnh cầu hôn không quay về dáng mặc định (cầm điện thoại); mỗi người giữ biểu cảm cuối + vẽ 1 ảnh này.
Trong game: từ câu "Không!" (p5) tới p8 Minh Anh hiện ảnh này (code đã sẵn, key `Listen`); chưa có ảnh thì tạm giữ mặt buồn.
Kế thừa nguyên khối prompt MA-S1…S3 (`PROMPT_PROPOSAL.md`), chỉ đổi phần EXPRESSION + SELF-CHECK.

**1 chat ChatGPT mới.** Đính theo thứ tự:
1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_GIRLFRIEND_Stand.png`
2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_GIRLFRIEND_Sheet.png`

Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_MINHANH_S4.png`

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: listening closely and quietly to her boyfriend, who stands in front of her and tells her he does not want to lose her; she is touched, a little sad, hopeful
1. Eyes: dark ovals, each with one tiny white highlight dot, looking straight toward the viewer's LEFT and slightly UP (at a taller man standing there), steady, not looking down. Eyebrows: two short thin strokes in the hair colour, tilted up a little at the inner ends (soft, moved).
2. Arms and hands: the phone is put away and NOT visible. Both mitten hands lightly clasped together in front of her waist, over the top of the skirt, elbows relaxed close to the body.
3. Head and body: head raised and turned toward the viewer's left, chin level; shoulders relaxed, body very slightly leaning forward toward the viewer's left (listening).
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige long skirt, cream shoes and the cream shoulder bag with the two bear charms on the same shoulder as image 1.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the bag strap and the body, between the shoes.
13. The character fully opaque, including the cream top, the cream bag and the cream shoes.
14. Nothing added: no seat, no shadow, no glow, no tears, no blush, no sweat drops, no hearts, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no phone visible; both hands clasped at the waist; eyes looking left and slightly up, not down; soft raised inner eyebrows; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; no tears or blush; real transparent background.
```
