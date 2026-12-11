# NPC_SLEEPY_DAD_Sleep: ông bố ngủ xổng xài, đầu ngửa nghiêng về phía con, cặp dưới ghế, chính diện (PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Ảnh gốc ChatGPT (nền trong suốt) = `NPC_SLEEPY_DAD_Sleep.png` (= `fe-experiment\work\char_dad_sleep\GPT_01.png`).
- **Thiết kế:** bảng `NPC_SLEEPY_DAD_Sheet.png`. Ngồi chính diện, tụt người, lưng ngả, gối dạng rộng; đầu ngửa + nghiêng ~20° về bên TRÁI màn hình (phía con ở T1-09); tay phải buông cạnh đùi, tay trái trên bụng; cặp đứng trên sàn giữa hai cẳng chân; mắt nhắm. Vị trí: Seat_10 toa 1 (`Carriage.prefab` Seat_10 x 25.85).
- **Đo:** ảnh 1024×1536. Thân phóng ×1.89 so với bảng (cặp ~290/152 px, khoá thắt lưng ~90/48 px) → **PPU 556** (294 px/u × 1.89). **Đầu chỉ phóng ~×1.3–1.45 → nhỏ hơn thiết kế ~25–30%**; Claude đề xuất sửa (`PROMPT_02.md`, chưa gửi), user chọn dùng ảnh vòng 01. Cao ngồi ≈ 2.37 u.
- **Alpha:** alpha thật; thân alpha 253, quầng chỉ là màu trong pixel alpha 0 (~30k pixel alpha 1–25). Hậu kỳ: alpha ≤ 25 → 0 (RGB 0), alpha ≥ 250 → 255.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_SLEEPY_DAD_Sleep.png` 758×1322 (cắt x 111–868, y 108–1429), PPU 556, pivot Custom (0.5290, 0.0025) = tâm hông, đế giày; cỡ ≈ 1.36 × 2.38 u.
- **Thoại:** `Data/Dialogue/D0_SLEEPY_DAD.json` (NVC nghĩ: "(Trông chú ngủ thật thoải mái)").
- **Ảnh đính kèm:** 1 `NPC_SLEEPY_DAD_Sheet.png` · 2 `PLAYER_Sit.png` (mẫu cách vẽ ngồi).

## Prompt vòng 01 (đạt)
```text
Image 1 is the approved design sheet of a man (the DAD): three views of the same character; it also sets the pixel scale.
Image 2 is another approved character from the same game sitting in front view: use it ONLY as the example of how a seated front-view figure is drawn in this game (thighs, knees, lower legs, feet on the floor). Do not copy that person or that calm pose.
Draw THE DAD SITTING ASLEEP, sprawled comfortably on an invisible seat, seen from the FRONT, and give me the result as a PNG with a real transparent background.

MANDATORY RULES (follow them literally; do NOT guess, do NOT add anything that is not written here):
R1. He keeps EXACTLY his approved design from image 1: the same short Soft Black hair with the parting exactly as in the FRONT view of image 1, the same short-sleeve Pale Steel Blue office shirt with the top two buttons open and tucked in, the same black belt with the small grey buckle, the same Charcoal trousers, the same black leather shoes, the same Dark Brown briefcase with its brass clasp, the same stocky build with the round belly, the same proportions, the same thin soft outline, flat soft shading and small mitten hands. Nothing is added.
R2. Face: because he is asleep, each eye is drawn as ONE short, soft, downward-curved closed-eye arc (a gentle "u" shape) in Ink #28252D, at the same place and about the same width as the open eye ovals in image 1. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO open mouth, NO drool, NO blush, NO "Zzz", NO snoring marks, NO sweat drops, NO bubbles, NO symbols.
R3. Every color area is ONE perfectly flat, uniform fill. No blotches, speckles, glow, shine or gradients.
R4. No text, letters, numbers, logos or icons anywhere (the shirt and the briefcase stay plain).
R5. FRONT VIEW: his chest, belly, hips, knees and feet face the viewer, like the front view in image 1. Only his head (and a slight lean of his upper body) tilts as described below.

LAYOUT AND SCALE
1. Canvas: portrait 2:3, 683x1024, the same pixel scale as image 1: his head is exactly the same size as his head in image 1.
2. Floor line: the bottoms of both shoes and of the briefcase sit on one horizontal floor line about 40 px above the bottom edge of the canvas, as in image 1.
3. The centre of his hips is at the horizontal centre of the canvas. Do not crop or zoom; leave a small empty margin on every side.
4. Seat height: he sits on an invisible seat whose top surface is 238 px above the floor line. NATURAL THIGHS, as in image 2: the thighs point toward the viewer, so from the front they are seen nearly end-on and mostly hidden behind the knees; each knee reads as the softly rounded top of its trouser leg, about the same width as the lower leg; NO bulging or ballooning thighs, no round blobs at the knees. Do NOT draw the seat, a bench, a backrest or any furniture.

POSE (sprawled and relaxed, deeply asleep)
5. He has slumped down: his hips have slid a little forward on the seat and his back leans far back against the invisible backrest, his shoulders loose and dropped, his round belly sticking up and forward a little.
6. Legs spread wide: his knees are wide apart, clearly wider than his hips, the lower legs angle slightly outward, both feet flat on the floor line far apart, the toes of the shoes pointing a little outward.
7. Head: his head is tipped BACK (chin raised a little, so a bit of his neck shows below the chin and the face looks slightly shorter) and tilted toward HIS RIGHT, which is the viewer's LEFT, as if he fell asleep leaning toward the seat next to him. Tilt the head about 20 degrees toward the viewer's LEFT; his upper body leans slightly toward the viewer's LEFT too. The head stays attached to the neck naturally and keeps its full size.
8. Arms: his RIGHT arm (on the viewer's LEFT) hangs loosely down beside his right thigh, the hand resting limply at the seat edge beside his hip; his LEFT hand (on the viewer's RIGHT) rests loosely on top of his round belly. Both mitten hands visible.
9. Briefcase: the same Dark Brown briefcase from image 1 stands upright ON THE FLOOR under the seat, between his two lower legs, its front (with the flap line and brass clasp) facing the viewer, its bottom on the floor line, its handle on top. It is the same size as in image 1; his lower legs may overlap its side edges a little. He is not holding it.
10. Calm, comfy and a little funny: a tired dad sound asleep on the train. Not sick, not drunk, not sad.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any color.
12. No background halo around the outline; every gap that shows background is fully transparent: between the arms and the body, between the legs and around the briefcase, and under the thighs.
13. The character and the briefcase fully opaque, including the light parts: the pale blue shirt.
14. Nothing added: no seat, no shadow under the character, no glow, no border, no text, no watermark. Use the image tool; do not write or run code.

Before you finish, check each point and fix the image if any fails: (a) closed-eye arcs only, no eyebrows, no mouth, no "Zzz"; (b) his head is tipped back and tilted toward the viewer's LEFT, full size, a little neck showing; (c) he is slumped and sprawled: back leaning back, knees wide apart, feet far apart on the floor line; (d) his right hand (viewer's left) hangs by his thigh and his left hand (viewer's right) rests on his belly; (e) the briefcase stands on the floor between his lower legs, front facing the viewer, not in his hand; (f) body, hips, knees and feet face the viewer, thighs not bulging; (g) the design matches image 1 exactly and nothing is added; (h) the background is truly transparent with no checkerboard.
```
