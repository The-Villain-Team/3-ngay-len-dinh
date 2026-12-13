# NPC_PHOTO_GIRL_Stand_Happy — Quỳnh Anh nhìn NVC cười tít mắt, Ngày 1

- **Trạng thái:** user đưa vào 2026-12-13 (`fe-experiment\work\photo_girl_talk\GPT_02.png`, sửa từ `NPC_PHOTO_GIRL_Stand_Talk`).
- **Đầu vào user (2026-12-13):** câu "Đúng rùi, mình thích cảnh trên tàu lắm…" và "Ổn mà! Cảm ơn bạn lần nữa nha." → nhìn NVC như dáng Talk nhưng cười tít mắt.
- **Dùng:** `"expression": "Happy"` ở `D1_PHOTO_GIRL` `ask_girl`, `after_girl`.
- **Xử lý:** như Talk → 518×1455. **Unity:** PPU **506.7** (cao 2.87 u), pivot (0.4469, 0.0041). Trong `Data/TalkExpressions.asset`.

## Prompt
```
Image 1 is one approved game character talking to someone (standing, three-quarter view), on a transparent background. Edit image 1 and give me the result as a PNG with a real transparent background, on the SAME canvas size.
KEEP PIXEL-IDENTICAL: the canvas, the position and size of the girl, the head angle, the arms, the hands holding the pink camera, the body, legs, shoes, bag, hair, colours and drawing style. Change ONLY the eyes and add the small head tilt below.

EXPRESSION: she beams at the person she talks to, eyes squeezed shut with joy.
1. Eyes: both eyes drawn as two small UPWARD-CURVED closed arcs (smiling closed eyes, like upside-down "U" shapes) in the same dark ink colour, at the same place as the eyes of image 1.
2. Head: tilted very slightly (about 5 degrees) toward the viewer's LEFT, still facing the person on the viewer's LEFT.

MANDATORY RULES
3. Same face style as image 1: NO mouth, NO nose, no teeth, no eyebrows. No sweat drops, no sparkles, no hearts, no symbols, no motion lines.
4. Every colour area keeps exactly the flat soft shading and thin outline of image 1. No glow, no gradients added.
5. Hands: small rounded mitten hands with NO separated fingers, exactly as in image 1.
6. Same view as image 1: body and face turned toward the viewer's LEFT. Do not mirror the character.

TRANSPARENCY
7. Real alpha channel: every background pixel fully transparent; no checkerboard, no background colour, no halo around the outline; all gaps (between arms and body, between the legs, between ponytail and neck, inside the camera strap loop) fully transparent.
8. Nothing added: no shadow, no glow, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: only the eyes and the small head tilt changed; closed smiling arc eyes; no mouth, no nose; same pose and size as image 1; real transparent background.
```
