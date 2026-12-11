# NPC_BREEZE_WORKER_Sheet: bảng thiết kế anh thanh niên lao động hóng ké gió quạt (ID tạm, PROPOSED)

- **Trạng thái:** user duyệt vòng 02 ngày 2026-12-11. Dùng làm ảnh tham chiếu cho dáng ngồi. Chưa có sprite dáng.
- **Ảnh gốc:** `NPC_BREEZE_WORKER_Sheet.png` (= `fe-experiment\work\char_breeze_worker\GPT_02.png`, chưa hậu kỳ). Nháp: `fe-experiment\work\char_breeze_worker\`.
- **Nguồn:** NPC mới do user đặt (2026-12-11), không có trong `CHARACTERDOCS.docx`/JSON. Ghế T1-11, x 34.90, thay `NPC_CROWD_11_Sit`; ông cụ cầm quạt ở T1-12 (bên PHẢI màn hình). Bấm vào: NVC nghĩ "(Anh này hóng ké gió quạt của ông bên cạnh)" (Claude đề xuất, user sửa sau). ID chưa có trong `NpcIds.cs`.
- **Thiết kế duyệt:** nam ~27, lao động, vạm vỡ (vai rộng tròn, ngực chữ V mềm, tay to, không vẽ đường cơ); da `#C98B66`; tóc đen `#2B2729` vuốt dựng nhọn; áo sát nách xanh lá sẫm `#4F6E45`; khăn xanh ngọc nhạt `#8FB8B0` vắt cổ; băng cổ tay nâu `#7A5236` hai bên; quần kaki ô liu `#8A8466` xắn gấu; dép tông xanh than `#3E4A6B`.
- **Đo:** 3 góc cao 950–954 px (đỉnh tóc y 35, đế dép y 986–989); đầu (gồm tóc dựng) ~255 px → ~3.75 đầu. Chiều cao game đề xuất **3.14 u** (như các nam trưởng thành).
- **Ghi chú chấm:** Vòng 01 (áo ba lỗ trắng, húi cua) user chưa ưng; vòng 02 lấy ý chung từ ảnh mẫu `refer.webp` của user (nhân vật hoạt hình có sẵn) — **không chép nhân vật đó, không đính ảnh mẫu cho ChatGPT**. Đạt.
- **Bước dáng:** ngồi chính diện, nghiêng người về bên PHẢI màn hình (phía ông cụ T1-12) để hưởng ké gió, mắt nhắm khoan khoái (đề xuất).

## Ảnh đính kèm
3. `NPC_DOZING_STUDENT_Sheet.png` (bố cục + khuôn cỡ đầu/chiều cao, phải khác)

## Prompt vòng 02 (đạt)
Chép nguyên văn từ `fe-experiment\work\char_breeze_worker\PROMPT_02.md`:

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is an approved character sheet of another young man from the same game. Image 3 has two jobs: (a) copy its sheet layout and drawing style; (b) it is the SCALE TEMPLATE: the new man has exactly the same head size and the same total height as the man in image 3. Everything else about the new man must look clearly DIFFERENT from image 3 (different body, hair, clothes, colors and vibe).

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors, the same hair rendering, tiny mitten hands and small shoes
He must look like he belongs in the same game and the same scene as those characters: a young working man of about 27, drawn at the same scale and with the same body template as the girl in image 2 and the man in image 3, NOT a teenager, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO beard, NO stubble, NO blush, NO wrinkles, NO lines or strokes above or below the eyes. In the front view the two eyes sit on one level, symmetric about the middle of the face; in the three-quarter view they shift toward the side the face turns to, the far eye slightly narrower; in the side view only ONE eye.
R3. Hair: no strand of hair crosses or touches the eyes; there is a clear band of plain skin between the hair and the eyes. No hair tips that look like eyebrows.
R4. His hair is short black hair brushed UP and back into a few big pointed spikes that sweep up from the forehead toward the back, like a lively flame shape; it stays the same in every view. The sides are short and close to the head, the ears are visible, and the spikes are at most about a quarter of a head tall.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, speckles, glow, shine or gradients inside clothing, skin, hair or the towel.
R6. All three views show the identical character: same hair, same clothes, same footwear, same towel, same proportions.
R7. Do not add text, letters, numbers, logos, symbols, prints, patterns, patches, badges or icons anywhere (the tank top, towel and trousers are plain).
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, the same mitten shape and size as his left hand, NOT covered or cut off by the clothes or the torso. This changes ONLY the visibility of the right hand: do not change anything else.
R9. AGE: he must read at first glance as a young working man of about 27: a little older and sturdier than the man in image 3, clearly an adult. Show this ONLY through the proportions and shapes in the AGE LOOK block. Do NOT use wrinkles, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hair, eyes, shoulders, hems, wrists, the towel, footwear soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as the real figure would look from that angle. A detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body) stays hidden or is seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8.
R12. SYNC CHECKLIST, the same fixed design in every view; nothing may change between views except what the rotation hides:
  (1) EYES: two small solid dark ovals as in R2, the same size as the eyes of the man in image 3, round and open; the same size in every view.
  (2) HAIR: the same short black hair brushed up and back into a few big pointed spikes (R4).
  (3) TOP, TOWEL AND WRISTBANDS: the same dark green sleeveless top; the same plain pale teal towel draped around the back of his neck with both ends hanging down over the front of his chest; the same brown wristband on BOTH wrists.
  (4) TROUSERS: the same loose olive khaki work trousers with the hems rolled up to mid-calf.
  (5) FLIP-FLOPS: the same navy rubber flip-flops on bare feet.
R13. PROPORTIONS: the whole figure, from the top of the hair to the soles, is about 3.9 of his own head heights, exactly like the man in image 3. His head is the SAME size as the head of the man in image 3: NOT smaller. His strong build shows ONLY in WIDTH and shape: clearly broader, rounded shoulders, a broad chest that narrows to the waist (a soft V shape), and thick upper arms, much wider than the man in image 3. Do NOT make him strong by shrinking the head, stretching the body, or drawing realistic muscle lines, veins or abs: the muscles are only big simple rounded shapes.

CHARACTER "BREEZE WORKER" (keep this design exactly the same in every image):
- Person: young man, a manual worker of about 27 (construction helper), skin Sun Tan #C98B66.
- VIBE (most important): a strong, cheerful, proud young worker who likes to show off his strength a little: confident, friendly, cheeky and funny, sweating in the heat. He must NOT look threatening, angry, dirty or rough, NOT like a student. Show the vibe only with flat tools: a confident chest-out stance with the chin slightly up, the big rounded shoulders and arms, the spiky hair, the towel around his neck and the rolled-up trousers.
- BUILD: strong and broad: rounded shoulders about one and three-quarter head-widths, a broad chest narrowing to a normal waist (soft V shape), thick rounded upper arms and forearms, sturdy legs, NO drawn muscle lines; about half a head TALLER than the girl in image 2, exactly the same height as the man in image 3 (R13).
- Face: two small solid dark Ink #28252D oval eyes only (R2). No eyebrows, no nose, no mouth.
- Hair: Soft Black #2B2729, short, brushed up and back into a few big pointed spikes, short close sides, at most one broad flat shade shape (R4). Ears visible.
- Top: a plain sleeveless top (tank top) with a round neck and wide armholes in Dark Leaf Green #4F6E45, fitted over the broad chest, the hem just over the hips. No print.
- Wristbands: one plain Brown #7A5236 band around EACH wrist, about as wide as a third of his hand length. No print.
- Towel: a plain small towel in Pale Teal #8FB8B0 draped around the back of his neck, both ends hanging down over the front of his chest to about the middle of the chest, flat and simple. No stripes, no print.
- Trousers: loose straight work trousers in Olive Khaki #8A8466, the hems rolled up in one neat flat cuff to mid-calf, showing bare lower legs.
- Flip-flops: simple Navy #3E4A6B rubber flip-flops (thong sandals) on bare feet.
- AGE LOOK (about 27; keep the flat simple style of image 2, no realism):
  * Face: a slightly squarer oval than the man in image 3, a firm soft jaw; no baby cheeks.
  * Eyes: two solid dark ovals the same size as the eyes of the man in image 3, set at the middle height of the face.
  * Ears: small.
  * Neck: visible, a little thicker than the man in image 3.
  * Shoulders: broad and rounded.
  * Torso and legs: the same lengths as the man in image 3; the whole figure about 3.9 head heights (R13).
- Hands: both hands are the same small mitten hands as in image 2, hanging loosely at his sides; both fully visible as described in R8.
- No other accessories (no hat, no helmet, no tools, no watch, no bag, no phone, no headband).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of this character on a plain flat light-grey background, landscape 3:2, laid out like image 3. Show the SAME character three times, full body, same scale, side by side, not overlapping, with comfortable margins, standing relaxed with both arms down at his sides:
1) three-quarter view facing the viewer's LEFT (his LEFT side is the near side; BOTH hands fully visible, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (his LEFT side),
3) front view.
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): both eyes (far eye slightly narrower), his left ear if not covered by hair, the front of the clothes, the round neck of the top, the towel around the back of the neck with both ends hanging over the chest, the rolled trouser cuffs and bare lower legs; his right hand shown fully per R8. The far (right) ear is not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, at most ONE ear, his left arm in front, the towel around the neck in profile with its near end hanging in front of the chest, the rolled cuff of the near trouser leg. Hisright arm, right hand, right eye and right ear are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes level and symmetric, both ears, the full round neck, both towel ends hanging over the chest, both rolled cuffs and bare lower legs, both flip-flops, both hands, both feet.
Identical hair, outfit and towel in all three, except for what is naturally hidden as listed above. No props other than the towel, no labels, arrows or swatches, no seats or scenery.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no mouth, no wrinkles, and a band of skin between the hair and the eyes; (b) the towel is around the back of his neck with both ends hanging over the front of his chest in every view, and a brown wristband is on each wrist (where visible); (c) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far eye, ear, arm or hand in the side view); (d) all flat colors uniform with no spots and no patterns; (e) the dark green sleeveless top, the towel, the wristbands, the rolled-up trousers and the flip-flops are the same in all three views and plain; (f) no extra items; (g) he reads as a strong, cheerful, proud young worker of about 27 with spiky hair and a broad V-shaped upper body, the same height and head size as the man in image 3; (h) in view 1 his right hand is fully visible like the left hand; (k) every R12 item is the same in all three views; (m) R13 proportions are respected.
If the proportions differ from the templates named above, I will ask you to redo it, so match them first.
```
