# NPC_DOZING_STUDENT_Sleep: sinh viên ngồi ngủ gật ôm balo, chính diện (PROPOSED)

- **Trạng thái:** user duyệt vòng 02 ngày 2026-12-11. Ảnh gốc ChatGPT (nền trong suốt) = `NPC_DOZING_STUDENT_Sleep.png` (= `fe-experiment\work\char_dozing_sleep\GPT_02.png`).
- **Thiết kế:** bảng `NPC_DOZING_STUDENT_Sheet.png`. Ngồi chính diện, balo tháo khỏi vai dựng trên đùi, hai tay ôm; đầu gục thẳng về trước (không nghiêng), mắt nhắm. Vị trí: Seat_08 toa 1 (`Carriage.prefab` Seat_08 x 23.85).
- **Vòng:** 01 đầu nghiêng sang bên → user muốn gục thẳng về trước; 02 đạt.
- **Đo:** ảnh 1024×1536 (ChatGPT không theo khung 683×1024 đã xin). Bề ngang đầu 352 px (bảng chính diện 258 px) → thang 1.364 × 299.7 px/u = **PPU 408.9** (đối chiếu bề ngang vai ~1.4, khớp). Đế dép y 1403, tâm hai chân x 510.5. Ngồi cao ~2.82 u: chân dưới ChatGPT vẽ dài hơn mặt đệm 0.81 u yêu cầu (~1.1 u), giống các sprite ngồi trước (cặp đôi 3.06 u) — chấp nhận theo tiền lệ.
- **Alpha:** alpha thật; thân alpha 254, "quầng" chỉ là màu trong pixel alpha 0 (~11.7k pixel alpha 1–25). Hậu kỳ: alpha ≤ 25 → 0 (RGB 0), alpha ≥ 250 → 255.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_DOZING_STUDENT_Sleep.png` 410×1164 (cắt x 304–713, y 244–1407), PPU 408.9, pivot Custom (0.5037, 0.00344) = giữa hai chân, đế dép; cỡ ≈ 1.00 × 2.85 u. Hậu kỳ bằng PowerShell/System.Drawing.
- **Thoại:** `Data/Dialogue/D0_DOZING_STUDENT.json` (NVC nghĩ: "(Sinh viên nước mình vất vả)").
- **Ảnh đính kèm:** 1 `NPC_DOZING_STUDENT_Sheet.png` · 2 `PLAYER_Sit.png` (mẫu cách vẽ ngồi).

## Prompt vòng 02 (đạt)
```text
Image 1 is the approved design sheet of a young man (the STUDENT): three views of the same character; it also sets the pixel scale.
Image 2 is another approved character from the same game sitting in front view: use it ONLY as the example of how a seated front-view figure is drawn in this game (thighs, knees, lower legs, feet on the floor). Do not copy that person.
Draw THE STUDENT SITTING ASLEEP on an invisible seat, seen from the FRONT, and give me the result as a PNG with a real transparent background.

MANDATORY RULES (follow them literally; do NOT guess, do NOT add anything that is not written here):
R1. He keeps EXACTLY his approved design from image 1: the same messy Soft Black hair (pressed flat on HIS RIGHT side, the short tufts sticking up on HIS LEFT side), the same oversized Cobalt Blue tee with the thin off-white collar trim, the same Light Denim Blue straight jeans, the same white socks and Warm Grey strap sandals, the same big plain black backpack with its Dark Grey front pocket, the same proportions, the same thin soft outline, flat soft shading and small mitten hands. Nothing is added.
R2. Face: because he is asleep, each eye is drawn as ONE short, soft, downward-curved closed-eye arc (a gentle "u" shape) in Ink #28252D, at the same place and about the same width as the open eye ovals in image 1. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO drool, NO blush, NO "Zzz", NO sweat drops, NO bubbles, NO symbols.
R3. Every color area is ONE perfectly flat, uniform fill. No blotches, speckles, glow, shine or gradients.
R4. No text, letters, numbers, logos or icons anywhere (the tee and the backpack stay plain).
R5. FRONT VIEW: his chest, hips, knees and feet face the viewer squarely, like the front view in image 1. Only his head droops straight forward as described below.

LAYOUT AND SCALE
1. Canvas: portrait 2:3, 683x1024, the same pixel scale as image 1: his head is exactly the same size as his head in image 1.
2. Floor line: the bottoms of both sandals sit on one horizontal floor line about 40 px above the bottom edge of the canvas, as in image 1.
3. The centre of his hips is at the horizontal centre of the canvas. Do not crop or zoom; leave a small empty margin on every side.
4. Seat height: he sits on an invisible seat whose top surface is 243 px above the floor line. NATURAL THIGHS, as in image 2: the thighs point straight at the viewer, so from the front they are seen end-on and almost hidden behind the knees; each knee reads only as the softly rounded top of its jeans leg, about the same width as the lower leg; NO bulging or ballooning thighs, no round blobs at the knees, nothing sticking out sideways at the hips. Knees close together, lower legs vertical, both feet flat on the floor line, side by side. Do NOT draw the seat, a bench, a backrest or any furniture.

POSE
5. He has taken the backpack OFF his shoulders: NO straps over his shoulders. The backpack stands upright on his lap, its front (with the Dark Grey front pocket) facing the viewer, its bottom resting on his thighs and its top at about his chest height. It is the same big backpack as in image 1, the same size.
6. He hugs the backpack with both arms wrapped around it in front of his belly; both mitten hands are visible on the front of the backpack.
7. His shoulders are dropped and relaxed, his upper back slightly rounded forward. He has nodded off: his head droops STRAIGHT FORWARD and DOWN toward his chest, like a person dozing off while sitting. The head does NOT tilt to either side: it stays centred above his neck and chest, upright left-to-right, with the middle of the face on the vertical centre line of his body. Because the head is bowed forward and we look at him from the front: we see more of the top of his hair, the face looks shorter and sits lower, the closed eyes are lower on the head, the chin is tucked in close to the top of the backpack, and the neck is almost hidden. The head stays attached naturally and keeps its full size. The flat side of his hair is on the viewer's LEFT and the tufts on the viewer's RIGHT, as in the front view of image 1.
8. Calm, sleepy and a little funny, an exhausted student dozing on a train. Not sad, not sick.

TRANSPARENCY
9. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any color.
10. No background halo around the outline; every gap that shows background is fully transparent: between the arms and the body, between the legs, and under the thighs.
11. The character fully opaque, including the light parts: the collar trim and the white socks.
12. Nothing added: no seat, no shadow under the character, no glow, no border, no text, no watermark. Use the image tool; do not write or run code.

Before you finish, check each point and fix the image if any fails: (a) closed-eye arcs only, no eyebrows, no mouth, no "Zzz"; (b) his head is bowed STRAIGHT FORWARD, NOT tilted to either side: centred above the body, more of the top of the hair visible, face shorter and lower, chin tucked close to the top of the backpack, full size; (c) the backpack is upright on his lap, hugged with both arms, both hands visible, front pocket facing the viewer, no straps on his shoulders; (d) hair flat on the viewer's LEFT, tufts on the viewer's RIGHT, both sides of the head at the same height (no sideways tilt); (e) body, hips, knees and feet face the viewer, thighs not bulging, both sandals with white socks on one floor line; (f) the design matches image 1 exactly and nothing is added; (g) the background is truly transparent with no checkerboard.
```
