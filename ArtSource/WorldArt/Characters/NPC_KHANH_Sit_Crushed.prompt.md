# NPC_KHANH_Sit_Crushed — biểu cảm khi nói chuyện (K4), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_K4_04.png`, vòng 04). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_KHANH_Sit_Crushed.png` (= `fe-experiment\work\dialogue_expr\GPT_KHANH_K4_04.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANH_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 581×1482.
- **Unity:** PPU **548.34** (đầu khớp `NPC_KHANH_Sit`: tỉ lệ 1.2375); pivot Custom (0.4096, 0.00405) = giữa hai giày, đế.

## Prompt (PROMPT_KHANH.md)

## K4. Suy sụp — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_KHANH_K4_02.png`

Thoại: "...", "Trời ơi... sao lại thành ra thế này chứ. Vậy tôi còn cầu hôn cô ấy để làm gì nữa..."

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: crushed and heartbroken
1. Eyes: eyes as short flat dark lines inside the glasses, looking down at the floor. Eyebrows: two short thin eyebrow strokes in the hair colour, tilted up at the inner ends (despair).
2. Arms and hands: his RIGHT arm hangs limp straight down beside his RIGHT knee, the hand loosely holding the phone, about to slip; his LEFT hand holds the bouquet loosely on his lap, the bouquet tipped over sideways so the flowers droop down toward the floor beside his LEFT knee.
3. Head and body: shoulders dropped and rounded, head hung low; the despair is shown by the head, shoulders and arms ONLY. Do NOT lean forward from the hips, do NOT bend at the waist, do NOT rest the elbows on the knees: the back stays against the (invisible) backrest as in image 1.
4. Extra mark: none.
5. LOWER BODY LOCKED: from the waist down he is IDENTICAL to image 1, as if traced: same hips, same width, same seated position, same knees, same lower legs, same shoes on the same floor line. The hips are NOT wider than in image 1, NOT shifted sideways, NOT twisted, NOT tilted; no bulge or bump at the hips, waist or thighs; the shirt hem sits at the same height as in image 1. Every change happens ABOVE the belt line only. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes, the silver watch on his LEFT wrist, the SAME pink bouquet in kraft paper as in image 1 and the SAME plain dark phone as in image 1 (a small dark rounded rectangle, no logo, no text). The phone is ALWAYS in his RIGHT hand (on the viewer's LEFT), never dropped, never missing, never moved to the other hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The silver watch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the bouquet and the arms.
13. The character fully opaque, including the light parts: the kraft paper wrapping and the pink flowers.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```

## Prompt sửa

# Khánh K4 (suy sụp) — vẽ lại từ đầu, vòng 03 (2026-12-12)

Lỗi vòng 02 (`GPT_KHANH_K4.png`): đùi/hông khác sprite gốc; tay phải buông thõng ngoài gối, bó hoa chĩa xuống đất.
User: đùi giữ nguyên như sprite gốc; vẫn cầm điện thoại và hoa bình thường nhưng chùng xuống, đặt ngay trên đùi; mặt như vòng 02 (mô tả bằng chữ). **Không đính bản nháp cũ.**

**Cách gửi:** mở **chat ChatGPT mới**, đính **2 ảnh theo thứ tự**:
1. `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_Sit.png`
2. `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_Sheet.png`

Dán khối dưới, gửi 1 lần. Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_KHANH_K4_03.png`

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale, the body shape and the seated legs.
Image 2 is the same character's approved design sheet.
Draw THE SAME character, seated, in the SAME front view, changing ONLY the face, the head angle, the shoulders and where the hands rest, as described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: crushed and heartbroken
1. Eyes: short flat dark lines inside the glasses, looking down at his lap. Eyebrows: two short, thin eyebrow strokes in the hair colour, tilted up at the inner ends (despair).
2. Head and shoulders: head bowed low, shoulders dropped and rounded. The back stays upright against the (invisible) backrest as in image 1. Do NOT lean forward from the hips, do NOT bend at the waist, do NOT rest the elbows on the knees.
3. RIGHT hand (on the viewer's LEFT): still holds the SAME plain dark phone as in image 1, held the normal way, but the arm has sunk down so the hand and phone rest on top of his RIGHT thigh, just above the knee, the phone lying flat with the screen facing down. Hand and phone stay inside the outline of the leg.
4. LEFT hand (on the viewer's RIGHT): still holds the SAME pink bouquet in kraft paper as in image 1, held the normal way around the paper cone with the watch visible, but the arm has sunk down so the bouquet lies tilted across his lap on his LEFT thigh, the flowers leaning toward the viewer's right. It does NOT point at the floor and does NOT hang off the leg.

LOWER BODY LOCKED
5. From the waist down he is IDENTICAL to image 1, as if traced: the same hips, the same width, the same thighs, the same knees, the same lower legs and the same black shoes on the same floor line. The torso has the same length as in image 1 and the shirt hem sits at the same height. The hips are NOT wider, NOT longer, NOT shifted sideways, NOT twisted; no bulge or bump at the hips, waist or thighs. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the bowed head, the dropped shoulders and the sunken hands.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes and the silver watch tight on his LEFT wrist right next to the hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. FRONT view, facing the camera squarely, exactly like image 1. Do not mirror the character.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the kraft paper wrapping and the pink flowers.
14. Nothing added: no seat, no shadow under the character, no glow, no tears, no gloom lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: hips, thighs, knees and shoes match image 1; phone in the RIGHT hand lying on the RIGHT thigh; bouquet in the LEFT hand lying across the LEFT thigh; head bowed, flat-line eyes, eyebrows tilted up inside; no mouth and no nose; real transparent background.
```

---

## Sửa cỡ bó hoa + điện thoại (vòng 04, user duyệt K4_03 trừ chỗ này)

Đo `GPT_KHANH_K4_03.png` so với sprite gốc (theo cỡ đầu): phần hoa hồng chỉ còn ~3/4 diện tích (~15% nhỏ hơn mỗi chiều); điện thoại dài gần bằng nhưng trông nhỏ vì nằm úp.
**Gửi tin nhắn dưới ngay trong chat đã ra K4_03.** Lưu: `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_KHANH_K4_04.png`

```
Keep this last image exactly as it is (face, head, shoulders, hips, legs, shoes, hand positions, colours, canvas and the head size). Fix ONLY the size of the two props:

1. The bouquet is too small. Make the bouquet the SAME size as in image 1, measured against his head: the cluster of pink flowers about as wide as his face, the kraft paper cone as long as in image 1. It stays in the same place and angle, held in his LEFT hand, lying tilted across his LEFT thigh, flowers leaning toward the viewer's right.
2. The phone is the SAME size as in image 1 (about as long as his hand plus half), still in his RIGHT hand, lying flat on his RIGHT thigh, screen down.
3. Nothing else changes. Same transparent background, no checkerboard, no halo, nothing added.
```
