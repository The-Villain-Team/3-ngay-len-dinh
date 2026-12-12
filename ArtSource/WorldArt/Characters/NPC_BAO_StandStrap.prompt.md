# NPC_BAO_StandStrap: Báo đứng nắm tay nắm (lúc bình thường)

- **Trạng thái:** user duyệt 2026-12-11 (vòng 02, `GPT_Bao_Raise_A.png`), đã gắn vào `BaoEvent_Test` qua `NPC/NpcStrapPose` (DEV_NOTES § NPC).
- **Hậu kỳ:** bỏ đốm gần trong suốt, alpha ≥ 245 → 255, cắt sát + đệm 6 px; giữ đúng tỉ lệ sprite Stand (PPU 377.59, pivot = đế giày).
- **Nháp + ảnh gốc:** `fe-experiment\work\bao_strap\` (ngoài repo).

Prompt đã dùng (nguyên văn file `PROMPT_02.md`):
# Báo giơ tay nắm (lúc bình thường), vòng 02: KHÔNG vẽ tay nắm

2026-12-11. User: sợ tay nắm ChatGPT vẽ không khớp tay nắm trong game → **ChatGPT chỉ vẽ Báo giơ tay, bàn tay nắm lại (rỗng)**;
Claude ghép với tay nắm thật của game (`TRN_HandStrap.png`) trong Unity. Thay `PROMPT_01.md` (vòng 01 không dùng).

## Cách ghép trong game (Claude làm sau khi user duyệt ảnh)
- Nắm tay của Báo vẽ **trước** thanh ngang dưới cùng của tam giác tay nắm (Báo hiện trên tay nắm): thanh ngang lộ ra hai bên nắm tay, hai cạnh xiên của tam giác đi lên phía sau nắm tay.
- Hạ riêng sợi tay nắm phía trên Báo (hoặc dời Báo một chút) cho thanh ngang nằm đúng giữa nắm tay. Lý do: tay giơ thẳng của nhân vật chỉ tới khoảng ngang đỉnh tóc, trong khi tay nắm game treo cao hơn.
- Vòng tròn đỏ trong ảnh hướng dẫn = chỗ đặt nắm tay (đã tính theo cỡ tay nắm trong game sau khi hạ).

## Claude đã chọn (giữ từ vòng 01)
1. **Tay PHẢI của Báo** giơ lên (bên TRÁI màn hình); tay trái có vòng đeo tay (manh mối) vẫn buông.
2. Mặt, hướng nhìn, vẻ tự tin giữ y nguyên sprite đứng.

## Đính kèm (đúng thứ tự)
1. `D:\Project\3ngaylendinh\fe-experiment\work\bao_strap\INPUT_Bao_Stand_1024x1536.png`
2. `D:\Project\3ngaylendinh\fe-experiment\work\bao_strap\GUIDE_Bao_Fist_Target.png` (vòng tròn đỏ = chỗ nắm tay)
3. `D:\Project\3ngaylendinh\fe-experiment\work\intro_gameplay\REF_HandCrease.png`

**Lưu kết quả:** `D:\Project\3ngaylendinh\fe-experiment\work\bao_strap\GPT_Bao_Raise_A.png`
Mở **chat mới**, đính 3 ảnh rồi dán khối dưới đây.

```
Image 1 is an approved game sprite: Bao, a young man in running clothes, standing in a three-quarter view facing the viewer's LEFT, both arms hanging at his sides, on a transparent background. His RIGHT arm is the one on the VIEWER'S LEFT; his LEFT arm, with the dark tracker band on the wrist, is on the VIEWER'S RIGHT.
Image 2 is a layout guide on a grey background: the same Bao with a RED CIRCLE above the top-left of his head. The red circle marks exactly where his raised fist must be. It is only a marker: do NOT draw the circle, the cross or the grey background.
Image 3 is an enlarged close-up of this game's hand style: simple rounded mitten hands with a brown outline; the only inner detail is one very faint, thin, slightly darker skin-tone crease, left out where the pose hides it.
EDIT image 1 so that Bao RAISES his RIGHT arm and closes his hand as if gripping an overhead hand strap on a train. The strap itself is added later by the game, so do NOT draw any strap, handle, ring, bar or pole: the fist holds nothing visible. Change ONLY what is listed under CHANGE; every other pixel stays exactly as in image 1.

MANDATORY RULES (follow them literally; do NOT guess, do NOT add anything that is not written here):
R1. Only his RIGHT arm (viewer's left) changes. His head, face, hair, headband, bandage, eyes, torso, shirt, chest band, shorts, legs, shoes and his LEFT arm with the tracker band stay pixel-identical to image 1.
R2. Same canvas (1024x1536), same figure size and position: his shoe soles, head and body stay exactly where they are in image 1. Do not crop, zoom, move or redraw the figure.
R3. NO strap, NO handle, NO triangle, NO ring, NO bar, NO rail, NO pole, NO object of any kind in or near the hand. The fist is empty.
R4. Hands are simple rounded mitten shapes with NO separate fingers and NO finger lines. The only inner detail allowed is one very faint, thin crease in a slightly darker SKIN tone (never the dark outline colour), as in image 3.
R5. Same flat style as image 1: same outline thickness and colour, flat uniform colour fills, no gradients, no shading spots, no glow.

CHANGE
1. His RIGHT arm (the arm on the VIEWER'S LEFT) is raised UP above his shoulder: the upper arm goes up from the shoulder, slightly outward to the viewer's left, the elbow only slightly bent, the forearm nearly vertical, so the fist ends up INSIDE the red circle of image 2, beside the top-left of his head. The arm passes BESIDE his head, not in front of his face or hair: the whole face, both eyes, the headband and the hair stay fully visible.
2. The fist: a closed rounded mitten fist, the same size and skin colour as his other hand in image 1, the back of the hand toward the viewer and the knuckle side pointing up-left, as if the hand is wrapped around a HORIZONTAL bar that runs left-right through the middle of the fist. The fist is a little wider than tall. One faint skin-tone crease where the thumb meets the fingers, as in image 3.
3. The short Warm Amber sleeve with its Night Blue cuff stays on his upper arm near the shoulder; because the arm is raised, the sleeve opening now points up along the raised arm. The shirt side under the raised arm stays smooth; no armpit details, no skin showing at the waist.
4. The rest of the raised arm is plain skin with the same brown outline as his other arm, same arm thickness as in image 1. No muscles, no elbow lines.
5. Vibe stays "normal Bao": relaxed and confident, as in image 1. He holds on casually; his body is NOT pulled, NOT leaning, NOT on tiptoe.

KEEP EXACTLY AS IN IMAGE 1
6. His LEFT arm (viewer's right) still hangs relaxed at his side with the tracker band on the wrist: same position, same band, same screen with the light-blue bars.
7. Head looking toward the viewer's left, small solid oval eyes, no eyebrows, no nose, no mouth, bandage on his left cheek (viewer's right), cream headband, spiky black hair, amber tee with the diagonal Night Blue chest band, indigo shorts with the light-blue side stripe, cream running shoes with pink soles: identical.

TRANSPARENCY
8. Real alpha channel: every background pixel fully transparent, including the gap between the raised arm and the head. No grey background, no red circle, no checkerboard, no halo around the outline.
9. Bao fully opaque.
10. Nothing added: no strap, no handle, no train, no shadow, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

Before you finish, check: only his right arm (viewer's left) is raised; the empty closed fist sits where the red circle was; NO strap or handle is drawn; the face and hair are not covered; the left arm with the tracker band still hangs unchanged; same figure size and position; transparent background with no red marks.
```

## Sau khi có kết quả
- Gửi Claude `GPT_Bao_Raise_A.png`. Claude kiểm: cỡ người khớp sprite cũ, nắm tay đúng chỗ, không có tay nắm/vòng đỏ, mặt + đồng hồ không đổi, nền trong suốt.
- Claude làm ảnh xem trước: Báo + `TRN_HandStrap.png` đúng cỡ game, để user duyệt chỗ ghép trước khi gắn vào Unity.

