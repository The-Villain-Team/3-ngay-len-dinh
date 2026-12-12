---
name: fe-animation
description: Animation for "3 Ngày lên đỉnh" — character pose swaps (stand/sit/walk), frame-by-frame walk cycles (ChatGPT draws every frame from Claude's prompts; Claude checks by measurement, post-processes and attaches to PlayerWalkAnimator), light motion (bob, train shake), UI motion (slide, fade), parallax background scrolling. Use when adding or changing movement of characters, UI or backgrounds.
---

# Frontend: Animation

> Trạng thái: **đi bộ frame-by-frame có quy trình (DL-550; Player duyệt 2026-12-08, quy trình nhanh cho nhân vật mới PROPOSED): xem `WALK_CYCLE.md`.**
> Phần còn lại (đổi tư thế, chuyển động UI, parallax) vẫn là KHUNG.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md`, `fe-common/PROMPT_GUIDE.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4, §7.

## Đầu vào từ user (DL-542)
Trước khi làm, **hỏi user template** `templates/ANIMATION_TEMPLATE.md` (quy tắc: `fe-common/SKILL.md` mục "Đầu vào từ user").

## Phạm vi
`Frontend/Animation/` — `CharacterPoses`, `Motion`, `UIMotion`, `Parallax`. Code vẫn nằm ở `Scripts/`; thêm code phải hỏi trước.

## Ai làm (FRONTEND_GUIDE §1.1)
- **Claude (C):** đổi tư thế (Stand ↔ Sit), chuyển động nhẹ (nhún, tàu rung), chuyển động UI, cuộn parallax — cấu hình/Animator/tween; ảnh lấy từ WorldArt.
- **Hoạt ảnh nhiều khung (đi bộ):** **frame-by-frame, ChatGPT vẽ toàn bộ khung** (DL-550); Claude viết prompt, kiểm bằng số, hậu kỳ
  (cắt, chuẩn cỡ, căn thân, chỉnh màu theo Stand), gắn vào `PlayerWalkAnimator`. Không rig, không ảnh dáng mẫu do Claude vẽ. Chi tiết: `WALK_CYCLE.md`.

## Tóm tắt đi bộ (đọc `WALK_CYCLE.md` §0, §3, §7 trước khi làm)
- **Từ 2026-12-12 (DL-584): 4 khung khoá, 5 fps cho mọi nhân vật (như Báo); Player làm lại theo kiểu này** (bản 12 khung cũ lưu ở
  `ArtSource/WorldArt/Characters/PLAYER_Walk_12f/`). Quy trình nhanh: 1 ảnh ChatGPT 4 tư thế (lưới 1×4) → lọc rác alpha → tách từng hình
  theo vùng liền → `cut_walk_frames.py --grid=1x1` → PPU sao cho tư thế passing cao bằng Stand. Phần dưới (12 khung) là quy trình cũ.
- 12 khung, 12 fps, 1 bước = 6 khung, trượt đều. Player duyệt ở vòng 13 (2026-12-08).
- Làm kiểu **pose-to-pose**: 1 ảnh 4 tư thế khoá → 4 ảnh in-between (2 khung × 2 bản) → chọn bằng số đo. Không xin cả vòng theo mô tả.
- 3 lỗi gây khựng phải kiểm từ ảnh đầu: **chồng chân X/V ở góc ¾** (chân gần trước = X, chân xa trước = V, không đổi giữa chừng);
  **bàn chân trụ lùi đều** mỗi khung; **mọi khung cùng tỉ lệ + độ dày nét** (không chỉ cùng chiều cao, cùng màu).
- Bảng kiểm §7 + bảng "bệnh → sửa nhanh" §8; lệnh hậu kỳ §6.
- User xem bằng mắt trước, test kỹ thuật sau.
- Chưa thử: NPC đi bộ (cần đổi màu trong script đo), nhân vật khác vóc dáng, ngồi xuống / đứng dậy.

## Đặc thù (TBD)
- Cách đổi tư thế (Animator hay code), tween
- Checklist kiểm tra
