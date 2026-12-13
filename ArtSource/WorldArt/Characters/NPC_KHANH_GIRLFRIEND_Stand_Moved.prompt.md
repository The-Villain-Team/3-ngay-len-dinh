# NPC_KHANH_GIRLFRIEND_Stand_Moved — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: Minh Anh đứng, xúc động che miệng (lúc Khánh quỳ).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_MINHANH_S3.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: Minh Anh ĐỨNG lúc cầu hôn; dáng như cô gái bên trái Pos.png.
- **Ảnh gốc:** `NPC_KHANH_GIRLFRIEND_Stand_Moved.png` (= `fe-experiment\work\expr_round2\GPT_MINHANH_S3.png`). Sprite dáng gốc: `NPC_KHANH_GIRLFRIEND_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 531×1509.
- **Unity:** PPU **572.1** (đầu khớp sprite gốc); pivot Custom (0.4388, 0.00398).

## Prompt (PROMPT_PROPOSAL.md)

## MA-S3. Xúc động, hai tay che miệng (lúc Khánh quỳ cầu hôn) → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_MINHANH_S3.png`

Mẫu dáng: cô gái tóc ngắn bên trái trong `Pos.png` (chỉ mô tả bằng chữ, không đính).

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: deeply moved and overwhelmed, her boyfriend kneels in front of her and proposes
1. Hands: the phone is put away and NOT visible. BOTH mitten hands pressed together over the lower half of her face, covering where the mouth would be, the top of the hands just under the eyes, elbows close to the body. The hands do NOT cover the eyes.
2. Eyes: big dark ovals, each with two tiny white highlight dots, glistening, looking DOWN toward the viewer's left (at the man kneeling there). Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends.
3. Extra marks: a soft rose (#D77A91) blush patch on each cheek beside the hands; one small light-blue (#A9C3E8) tear drop at the outer corner of each eye.
4. Head and body: head bowed slightly toward the viewer's left, shoulders drawn up a little.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the long dark hair, sage green cardigan, cream top, beige long skirt, cream shoes and the cream shoulder bag with the two bear charms on the same shoulder as image 1.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the bag strap and the body, between the shoes.
13. The character fully opaque, including the cream top, the cream bag and the cream shoes.
14. Nothing added except the marks in point 3: no seat, no shadow, no glow, no hearts, no sparkles, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no phone; both hands over the lower face, eyes visible and looking down-left; blush + one small tear per eye; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; real transparent background.
```
