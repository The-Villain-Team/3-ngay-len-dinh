---
name: fe-ui
description: UI skinning for "3 Ngày lên đỉnh" — 9-slice UI kit, HUD, dialogue box, thought panel, toast, confirm prompt, Focus View (uGUI + TextMeshPro prefabs in Prefabs/UI). Writes ChatGPT prompts for UI mockups, illustrated icons and close-up images, evaluates them, builds the precise 9-slice kit and layouts itself. Use when designing, prompting, evaluating, exporting or applying UI sprites, colors or layouts.
---

# Frontend: UI

> Trạng thái: **KHUNG — chưa thử.** Vai trò theo workflow ChatGPT (DL-532) đã có; thông số chi tiết xây khi thử nghiệm.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md`, `fe-common/PROMPT_GUIDE.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4.

## Đầu vào từ user (DL-535)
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

## Đặc thù (TBD, chốt khi thử)
- Bảng màu, kích thước, bo góc, viền 9-slice của UI kit
- Prefab nào dùng sprite nào
- Checklist kiểm tra
