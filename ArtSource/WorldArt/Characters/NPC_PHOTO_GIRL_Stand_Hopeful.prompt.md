# NPC_PHOTO_GIRL_Stand_Hopeful — Quỳnh Anh mắt long lanh, cầm máy ảnh trước ngực, Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`fe-experiment\work\photo_girl_talk\GPT_03.png`, sửa từ `NPC_PHOTO_GIRL_Stand_Talk`).
- **Đầu vào user (2026-12-13):** khi người chơi chọn giúp chụp ảnh, Quỳnh Anh nhìn NVC với đôi mắt long lanh, hai tay cầm máy ảnh trước ngực.
- **Dùng:** phản ứng `DialogueActing.Reactions["D1_PHOTO_GIRL/ready_nvc"]` (cô không nói, hiện ngay khi NVC nói "Mình chụp cho…").
- **Xử lý:** như Talk → 501×1453. **Unity:** PPU **506.3** (cao 2.87 u), pivot (0.4212, 0.0041). Trong `Data/TalkExpressions.asset`.

## Prompt
```
Image 1 is one approved game character talking to someone (standing, three-quarter view), on a transparent background. Edit image 1 and give me the result as a PNG with a real transparent background, on the SAME canvas size.
KEEP PIXEL-IDENTICAL: the canvas, the position and size of the girl, the head, the hair, the body, legs, shoes, bag, colours and drawing style. Change ONLY the eyes and the arms and hands described below.

EXPRESSION: hopeful and delighted, she looks with shining eyes at the person on the viewer's LEFT who just offered to take her photo.
1. Eyes: both eyes a little larger dark ovals, each with TWO small white highlight dots (one bigger in the upper part, one tiny in the lower part), so the eyes look sparkling and moist. Still looking toward the viewer's LEFT. No eyebrows.
2. Arms and hands: both forearms raised; BOTH small mitten hands hold the SAME small pastel pink compact camera (one round dark lens, one small top button, thin pink strap looped around her RIGHT wrist) together in front of the middle of her chest, lens facing the viewer's LEFT, elbows close to her body.
3. Head, body, legs and feet: exactly as in image 1.

MANDATORY RULES
4. Same face style as image 1: NO mouth, NO nose, no teeth, no blush marks, no tears running down. No sparkles or stars around the head, no hearts, no symbols, no motion lines.
5. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. The camera has no text or logo.
6. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
7. Same view as image 1: body and face turned toward the viewer's LEFT. Do not mirror the character.

TRANSPARENCY
8. Real alpha channel: every background pixel fully transparent; no checkerboard, no background colour, no halo or glow around the outline; all gaps (between arms and body, between the legs, between ponytail and neck, inside the camera strap loop) fully transparent.
9. Nothing added: no shadow, no glow, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: only the eyes, arms and hands changed; camera held with both hands in front of the chest; shining eyes with white highlights looking to the viewer's left; no mouth, no nose; same size as image 1; real transparent background.
```
