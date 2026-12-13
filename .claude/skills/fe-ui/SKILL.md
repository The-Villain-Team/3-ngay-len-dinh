---
name: fe-ui
description: UI skinning for "3 Ngày lên đỉnh" — 9-slice UI kit, HUD, dialogue box, thought panel, toast, confirm prompt, Focus View (uGUI + TextMeshPro prefabs in Prefabs/UI). Writes ChatGPT prompts for UI mockups, illustrated icons and close-up images, evaluates them, builds the precise 9-slice kit and layouts itself. Use when designing, prompting, evaluating, exporting or applying UI sprites, colors or layouts.
---

# Frontend: UI

> Trạng thái: **UI skin v1 đã làm (DL-555, 2026-12-09)** — xem mục cuối. Vai trò theo workflow ChatGPT (DL-539) đã có; thông số chi tiết xây khi thử nghiệm.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md`, `fe-common/PROMPT_GUIDE.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4.

## Đầu vào từ user (DL-542)
Trước khi làm, **hỏi user template** (quy tắc: `fe-common/SKILL.md` mục "Đầu vào từ user"):
- Màn hình / khối UI (mockup, 9-slice, bố cục HUD, hội thoại, suy nghĩ, toast, xác nhận, khung Focus View, PhotoMinigame, WorldText): `templates/UI_SCREEN_TEMPLATE.md`
- Icon (minh họa và chức năng): `templates/UI_ICON_TEMPLATE.md`
- Ảnh cận cảnh từng món của Focus View: `fe-world-art/templates/INVESTIGATE_TEMPLATE.md`

## Phạm vi
`Frontend/UI/` — `Kit`, `Hud`, `Dialogue`, `Thought`, `Toast`, `Confirm`, `FocusView`, `PhotoMinigame`, `WorldText`.
Prefab gắn vào: `Game/Assets/_Project/Prefabs/UI/` (giữ nguyên logic).
Hud, icon kính lúp, PhotoMinigame, WorldText đang **vẽ bằng code** → xem `FRONTEND_GUIDE.md` §4.1, xin duyệt sửa code trước.

## Ai làm gì (FRONTEND_GUIDE §1.1)

| Loại | Ai | Claude làm |
|---|---|---|
| Mockup màn hình UI (khuôn nhìn tổng thể) | GPT, chỉ tham chiếu | Soạn prompt (`PROMPT_GUIDE.md` §2.2-E, chưa thử), đánh giá; lấy màu, bo góc, độ dày viền, khoảng cách từ mockup |
| UI Kit 9-slice (panel, nút, khung, ô phím) | GPT→C | **Tự vẽ SVG chính xác** theo mockup đã duyệt → PNG; đặt viền 9-slice trong Sprite Editor |
| Icon minh họa (Công đức, kính lúp…) | GPT | Soạn prompt (chưa có mẫu: công thức `PROMPT_GUIDE.md` §0, một icon một ảnh trên nền xám nhạt như §2.2-B), đánh giá ở kích thước thật, hậu kỳ |
| Icon chức năng đơn giản (mũi tên, đóng, gợi ý chuột/phím) | C | Tự vẽ SVG → PNG, cùng độ dày nét |
| Bố cục HUD, hội thoại, suy nghĩ, toast, xác nhận | C | Dựng/sửa prefab uGUI trong Editor (giữ logic) |
| FocusView: ảnh cận cảnh từng món | GPT | Prompt theo **mẫu M2 đã thử** (`fe-common/PROMPT_EXAMPLES.md`; quy tắc ở `fe-world-art/INVESTIGATE_STYLE.md` §1.13): đính REF + sheet nhân vật đã duyệt; không chữ/số đọc được |
| PhotoMinigame (khung ngắm, lớp phủ) | GPT→C | Mockup GPT; Claude dựng sprite (giữa trong suốt chính xác) |
| WorldText (nền bong bóng nếu có) | C | — |

## Lưu ý riêng của UI khi soạn prompt mockup
- Nội dung màn hình lấy từ game hiện tại (không có phím E: click chuột; giờ theo ga, không đồng hồ; Công đức, không tiền xu; không Pause/ba lô
  trong Prototype 1). Không xin ChatGPT viết chữ thật; chữ là khối giữ chỗ (chữ do TextMeshPro vẽ).
- Mockup chỉ là khuôn: không cắt mockup làm sprite.

## UI skin v1 (DL-555, 2026-12-09) — đã làm, thông số PROPOSED
Lần này user cho tự do: **Claude tự điền template, tự vẽ mockup và kit** (không qua ChatGPT); mockup đặt lên ảnh chụp game → user duyệt → dựng.
Hồ sơ: `fe-experiment\work\ui_kit\` (`INPUT.md`, `MOCKUP_0x.png`, `SESSION_NOTE.md`).

**Cách vẽ:** SVG viết tay (gradient + viền sáng trong + bóng đổ mềm) → PNG @2x bằng resvg (node, ngoài repo). Import: Sprite, **PPU 200**
(canvas reference PPU 100 → hiện đúng cỡ 1x), không mip, Clamp, Uncompressed, FullRect, 9-slice border = (bóng + bo) × 2.
**Bóng đổ nằm trong sprite** (lề trong suốt P = 18 cho viên/nút tròn, 28 cho panel) → rect = phần nhìn thấy + 2P; layout bù bằng
spacing âm (14 − 2P), padding cộng P, và `Image.raycastPadding = P` để vùng bấm đúng phần nhìn thấy.

| Màu | Giá trị |
|---|---|
| Panel / viên | gradient `#3B4381 → #2B3166` 94 %, viền sáng trong 2 px `#FFF1E6` 20 % |
| Nhấn (tên người nói, nút đồng ý, +Công đức) | `#F8CD9E → #EFAE76`, chữ `#2D346C` |
| Hover lựa chọn | `#FFF1E6 → #F3D9C6`, chữ navy đậm, ▸ hổ phách |
| Suy nghĩ | `#7A6AA3 → #5F5088`, chữ nghiêng |
| Chữ thường | `#FFF1E6` |

Font: `FNT_NunitoSemiBold_SDF` (Bold → ExtraBold, Italic → MediumItalic qua weight table; atlas tĩnh 1024 có đủ tiếng Việt).
Nunito cao dòng hơn Liberation: ô chữ một dòng phải cao ≥ 1.35 × cỡ chữ, nếu không TMP (Ellipsis) không vẽ gì.

**Bẫy đã gặp:** scene ghi đè kích thước/vị trí root prefab (Toast, ConfirmPrompt) → sửa prefab không thấy đổi; kiểm tra override sau mỗi lần sửa.
`GetComponent<T>() ?? AddComponent<T>()` hỏng với component Unity (null giả) trong script Editor. Toast / popup Công đức chỉ hiện ~1.5 s:
muốn chụp thì tạm dừng Play Mode vài frame sau khi hiện.

**Vòng 2 (DL-556):** FocusView (nền dim navy, cửa sổ panel, banner viên, "Lượt điều tra" + gợi ý thành chip trên cùng, **ô manh mối = chip
hổ phách cao 312 px trên đáy** để không bị bong bóng suy nghĩ đè); viền hover theo dáng sprite (`Interaction/SpriteOutline`, kem `#FFE9C4`,
rộng 0.022 u, thở nhẹ; ghế giữ viền vẽ sẵn); màn "Ngày N" nền `#1B1F48`; `UI/UiFadeIn` (0.1–0.2 s, lựa chọn lần lượt 0.05 s) + `UI/UiBob` mũi tên.
**Kiểm tra chồng lấn:** bong bóng suy nghĩ ở đáy (cao tới ~300 px) → không đặt chữ nào khác ở dải đáy khi suy nghĩ có thể hiện.

**Mini game (DL-622):** 4 màn (Chụp ảnh, Đồng hồ, Hứng đồ cô Hạnh, Game điện thoại nhóc) dùng khung chung `UI/MinigameFrame` + `UI/MinigameArt` (sprite `Frontend/UI/Minigame/UI_Minigame_*`; art từng game trong `Frontend/UI/<Tên>Minigame/`). Quy trình: template `INPUT_0x` → user duyệt → prompt ảnh (mỗi ảnh một chat ChatGPT) → kiểm → cắt (numpy + Pillow) → code. Chữ tối thiểu; đúng = hổ phách, sai = san hô, thường = kem. Ghi chú + script: `fe-experiment/work/minigame_ui/`.
**Chưa làm:** giấy so sánh của Nguyên (làm sau), font mặc định TMP (Dev Panel vẫn Liberation Sans).
