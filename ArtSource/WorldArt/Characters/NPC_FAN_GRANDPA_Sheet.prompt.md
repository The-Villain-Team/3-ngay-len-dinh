# NPC_FAN_GRANDPA_Sheet: bảng thiết kế ông cụ cầm quạt (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 02 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_FAN_GRANDPA_Sheet.png` (= `fe-experiment\work\char_fan_grandpa\GPT_02.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_fan_grandpa\`.
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ghế T1-12, x 35.90, thay `NPC_CROWD_12_Sit`; anh thanh niên hóng ké ở T1-11 (bên TRÁI màn hình). Bấm vào: NVC nghĩ "(Ông quạt mát ghê)" (Claude đề xuất, user sửa sau). ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** ông ~72, gầy, còng nhẹ; da `#D29C7C`; tóc bạc `#ECE9E4` thưa chải ngược, trán cao, không râu; sơ mi cộc tay be `#D9CBB0` bỏ ngoài; quần nâu sẫm `#5A4A3E`; dép quai hậu nâu `#7A5A44`; quạt đan tròn màu rơm `#C9AE7E` có vòng chấm hồng sẫm `#B8406E`, cán tròn vàng cam `#C98B3A`, cầm tay TRÁI (bảng).
- **Đo:** 3 góc cao 904–909 px (đỉnh tóc y 63–67, đế dép y 971–972); đầu ~240 px → ~3.8 đầu. Chiều cao game đề xuất **2.90 u** (= cô gái REF).
- **Ghi chú chấm:** Vòng 01: mắt lệch kiểu (chấm tròn + vạch) và quạt hình giọt nước; vòng 02 sửa trên ảnh vòng 01 theo ảnh mẫu quạt `refer.jpg` của user. Đạt.
- **Bước dáng:** ngồi chính diện, tay PHẢI cầm quạt phe phẩy (gió hướng về bên TRÁI màn hình, phía anh thanh niên), tay trái đặt trên đùi (đề xuất).

## Ảnh đính kèm
vòng 02: 1. `GPT_01.png` (ảnh cần sửa) · 2. `refer.jpg` (ảnh chụp quạt thật). Vòng 01: REF, Character_REF, `NPC_SLEEPY_DAD_Sheet.png`.

## Prompt vòng 02 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_fan_grandpa\PROMPT_02.md`:

```text
Image 1 is a character reference sheet of an old man (three views: three-quarter, side, front) for a 2D game. Image 2 is a photo of a real Vietnamese woven hand fan.
Redraw image 1 with ONLY the two fixes below. Keep everything else exactly the same: the same three poses, positions, heights and proportions, the same white hair, beige shirt, brown trousers and sandals, the same skin color, the same flat soft cel-shading and thin soft outline, the same plain light-grey background and 3:2 landscape canvas.

FIX 1, EYES: in all three views the eyes must be the SAME design: small solid dark Ink #28252D ovals, a little wider than tall (calm, slightly flat), all the same size. Three-quarter view: two eyes, both this same oval shape (the far eye only slightly narrower), NOT one round dot and one dash. Side view: one eye, the same oval shape. Front view: two eyes, the same oval shape, level and symmetric. No eyebrows, no nose, no mouth, no lines above or below the eyes.

FIX 2, FAN: replace the teardrop-shaped object in his LEFT hand with a hand fan shaped like the fan in image 2, simplified into the flat style of image 1:
- The blade is a nearly ROUND disc, slightly wider than it is tall, its lower edge narrowing into the top of the handle (like image 2). It is about as wide as his torso is wide.
- The blade is Straw Tan #C9AE7E with a slightly darker edge #A88C5E; the woven texture is shown ONLY by a few thin slightly darker lines #B0935F: three or four curved lines following the round shape and a few straight lines fanning out from the handle. No tiny weave detail, no photo texture.
- One thin ring of short dashes in Deep Pink #B8406E runs around the blade a little inside the edge, like the pink stitching in image 2.
- The handle is a short, straight, round stick in Golden Orange #C98B3A, about as long as his hand, sticking down from the bottom of the blade.
- He holds the fan by its handle in his LEFT hand, the blade pointing DOWN beside his LEFT thigh (blade below the hand), in every view: three-quarter view and side view on the near side showing the flat face of the blade; front view on the viewer's RIGHT showing the flat face of the blade.
- The fan is the same size and shape in all three views.

RULES
R1. Change nothing else. Do not add any other object, text, letters, numbers or logos.
R2. Every color area is ONE perfectly flat, uniform fill (except the few texture lines and the pink dash ring on the fan). No gradients, glow or photo textures.
R3. Keep the three figures at the same height and the same feature heights as in image 1.

Before you finish, check: (a) all five eyes are the same small dark oval shape and size; (b) the fan blade is nearly round with a straight round handle, plain straw color with only a few lines and one pink dashed ring, held blade-down in his LEFT hand in all three views; (c) nothing else changed.
```
