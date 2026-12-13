# NPC_PHOTO_GIRL_Stand_Talk — Quỳnh Anh ngẩng lên nhìn NVC khi nói chuyện, Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`fe-experiment\work\photo_girl_talk\GPT_01.png`).
- **Đầu vào user (2026-12-13):** "lúc nói chuyện với NVC Quỳnh Anh cũng nên quay mặt lên nhìn NVC chứ không phải cứ nhìn máy ảnh".
- **Dùng:** `DialogueActing.HeldScenes` giữ "Talk" cho Quỳnh Anh suốt `D1_PHOTO_GIRL` và `D1_PHOTO_GIRL_RESULT` (biểu cảm riêng của câu vẫn thắng).
- **Xử lý:** bỏ quầng sáng nền (alpha 170→248), giữ mảng lớn, cắt sát + đệm 6 px → 498×1451.
- **Unity:** PPU **505.6** (cao bằng `NPC_PHOTO_GIRL_Stand`: 2.87 u); pivot Custom (0.4207, 0.0041) = giữa hai giày, đế. Thêm vào `Data/TalkExpressions.asset`.

## Prompt
```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view. In image 1 she looks DOWN at her camera.
Draw THE SAME character in the SAME view, changing ONLY the head angle, the eyes, the arms and hands described below. Give me the result as a PNG with a real transparent background.

POSE: she looks up from her camera and talks to a person standing in front of her (on the viewer's LEFT), friendly and attentive.
1. Head: lifted and straight, NOT looking down any more; the face is turned toward the viewer's LEFT and looks straight ahead at the eye height of a standing person.
2. Eyes: two normal small dark oval eyes, open, looking toward the viewer's LEFT. No eyebrows.
3. Arms and hands: both arms relaxed and lowered; both hands hold the SAME small pastel pink compact camera (one round dark lens, one small top button, thin pink strap looped around her RIGHT wrist) low in front of her belly. She does NOT look at the camera.
4. Body, legs and feet: exactly as in image 1, both shoes flat on the same floor line.

MANDATORY RULES
5. Same face style as image 1: NO mouth, NO nose, no teeth, no blush marks that are not in image 1. No sweat drops, no sparkles, no symbols.
6. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the beige-blonde ponytail with the dark hair tie, white short-sleeved shirt with the small yellow cat on her LEFT chest, dark indigo jeans, cream shoes, the brown flap bag on her LEFT shoulder and the SAME pastel pink camera with its pink strap, always in her hands. The camera has no text or logo.
7. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
8. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
9. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
10. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
11. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the ponytail and the neck, between the bag strap and the body, inside the camera strap loop.
12. The character fully opaque, including the light parts: the white shirt, the cream shoes, the yellow cat and the pink camera.
13. Nothing added: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: head lifted, looking ahead to the viewer's left, NOT at the camera; no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
