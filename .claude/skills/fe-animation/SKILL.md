---
name: fe-animation
description: Animation for "3 Ngày lên đỉnh" — character pose swaps (stand/sit/walk), frame-by-frame cycles, light motion (bob, train shake), UI motion (slide, fade), parallax background scrolling. Claude builds motion in Unity; frames would be drawn by ChatGPT from Claude's prompts (not decided yet). Use when adding or changing movement of characters, UI or backgrounds.
---

# Frontend: Animation

> Trạng thái: **KHUNG — chưa có nội dung.** Sẽ được xây khi user (Art Lead) và Claude thử nghiệm loại này.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md`, `fe-common/PROMPT_GUIDE.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4, §7.

## Đầu vào từ user (DL-535)
Trước khi làm, **hỏi user template** `templates/ANIMATION_TEMPLATE.md` (quy tắc: `fe-common/SKILL.md` mục "Đầu vào từ user").

## Phạm vi
`Frontend/Animation/` — `CharacterPoses`, `Motion`, `UIMotion`, `Parallax`. Code vẫn nằm ở `Scripts/`; thêm code phải hỏi trước.

## Ai làm (FRONTEND_GUIDE §1.1)
- **Claude (C):** đổi tư thế (Stand ↔ Sit), chuyển động nhẹ (nhún, tàu rung), chuyển động UI, cuộn parallax — cấu hình/Animator/tween; ảnh lấy từ WorldArt.
- **Hoạt ảnh nhiều khung (đi bộ, cử chỉ): TBD** (FRONTEND_GUIDE §7). Hướng user nghiêng: **frame-by-frame do ChatGPT vẽ** (không rigging).

## Hướng thử khi xây skill (PROPOSED, chưa chốt)
- Xin ChatGPT **mọi khung của một chuyển động trong cùng một ảnh** (sprite sheet), đính `Stand` đã duyệt; Claude cắt, căn chân cùng một đường, cùng chiều cao.
- Tốc độ khung: thử **8 và 12 khung/giây** (game vẫn chạy 60 fps); đi bộ 6 hoặc 8 khung, ngồi xuống 3–4 khung.
- Dùng chung giữa các nhân vật: **khuôn dáng** (hình người trơn theo vóc dáng: người lớn, trẻ em, người già) đính vào prompt; cùng số khung, nhịp,
  cách căn chân; cùng cấu trúc Animator (Animator Override Controller, mỗi nhân vật chỉ thay clip). Hình từng khung vẫn vẽ riêng cho từng nhân vật.
- Rủi ro chính: nhân vật "rung" do các khung lệch nhau (bẫy GB3 trong `PROMPT_GUIDE.md` §8).

## Đặc thù (TBD)
- Cách đổi tư thế (Animator hay code), tween
- Checklist kiểm tra
