# NPC_PHOTO_GIRL_Stand_Excited — biểu cảm khi nói chuyện (A3), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_PHOTO_A3.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_PHOTO_GIRL_Stand_Excited.png` (= `fe-experiment\work\dialogue_expr\GPT_PHOTO_A3.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_PHOTO_GIRL_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 862×1525.
- **Unity:** PPU **563.06** (đầu khớp `NPC_PHOTO_GIRL_Stand`: tỉ lệ 1.1175); pivot Custom (0.424, 0.00459) = giữa hai giày, đế.

## Prompt (PROMPT_PHOTO.md)

## A3. Phấn khích — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_PHOTO_GIRL_Stand.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_PHOTO_A3.png`

Thoại: "Quaoo, có một tấm đẹp quá nè", "QUAOOOO, trời ơi tấm nào cũng đẹp hết luôn", "Bạn chụp với mình một tấm hình nha"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: thrilled and bubbling with excitement
1. Eyes: both eyes larger dark ovals, each with ONE tiny white highlight dot in the upper part. Eyebrows: two short thin eyebrow strokes in the hair colour, raised high.
2. Arms and hands: her RIGHT hand (on the viewer's LEFT) holds the SAME small pastel pink compact camera as in image 1 (one round dark lens, one small top button, thin pink strap looped around her RIGHT wrist), no logo, no text raised high above her shoulder; her LEFT hand is a small fist at chest height.
3. Head and body: happy and lively in the upper body only: head lifted, shoulders up, ponytail swinging a little. Legs straight and relaxed exactly as in image 1, both shoes flat on the floor line, NOT jumping, NOT hopping, knees NOT bent, feet NOT lifted.
4. Extra mark: two tiny four-point star sparkles in warm cream (#FFF1E6) with a thin soft-gold outline, touching the outline of the head.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the beige-blonde ponytail with the dark hair tie, white short-sleeved shirt with the small yellow cat on her LEFT chest, dark indigo jeans, cream shoes, the brown flap bag on her LEFT shoulder and the SAME pastel pink camera with its pink strap looped around her RIGHT wrist, always in her hands. The camera has no text or logo.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head, between the ponytail and the neck, between the bag strap and the body, inside the camera strap loop.
13. The character fully opaque, including the light parts: the white shirt, the cream shoes, the yellow cat and the pink camera.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```

## Prompt sửa

# Quỳnh Anh A3 (phấn khích) — sửa vòng 02 (2026-12-12)

Lỗi vòng 01 (`GPT_PHOTO_A3.png`): cô nhảy lên (hai chân co, giày rời sàn). User: chỉ vui mừng, chân đứng như bình thường.
Giữ nguyên: tay giơ máy ảnh, nắm tay trước ngực, mắt có chấm sáng, chân mày, 2 ngôi sao lấp lánh.

**Cách gửi:** gửi tin nhắn dưới đây **ngay trong chat cũ** đã ra `GPT_PHOTO_A3.png` (chat đó vẫn còn ảnh 1 và prompt gốc).
Nếu chat cũ mất, mở chat mới, đính 1 ảnh
`D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_PHOTO_GIRL_Stand.png`
rồi dán prompt A3 trong `PROMPT_PHOTO.md` (đã sửa phần chân).
Lưu ảnh tải về: `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_PHOTO_A3_02.png`

```
Fix ONLY the legs of the last image; keep everything else exactly the same (face, eyes with the white highlight dots, eyebrows, the two sparkles, the raised arm holding the pink camera, the fist at the chest, the bag, the ponytail, colours and size).

1. She is NOT jumping. Both legs straight and relaxed, exactly like the standing legs in image 1: the two jeans legs hang straight down side by side, knees NOT bent.
2. Both cream shoes rest flat on the same floor line at the bottom, near the bottom edge with a small margin, like image 1. No foot lifted, no toe pointing down.
3. The upper body stays happy and lively, but the whole figure stands still on the floor.
4. Same transparent background, no checkerboard, no halo, nothing added.
```
