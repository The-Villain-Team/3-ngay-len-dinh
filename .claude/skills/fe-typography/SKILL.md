---
name: fe-typography
description: Fonts for "3 Ngày lên đỉnh" — Vietnamese-capable font files and TextMeshPro Font Assets. Claude handles this group itself (ChatGPT cannot make font files). Use when adding, changing or generating a font or TMP Font Asset.
---

# Frontend: Typography

> Trạng thái: **KHUNG — chưa có nội dung.** Sẽ được xây khi user (Art Lead) và Claude thử nghiệm loại này.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4.

## Đầu vào từ user (DL-523)
Trước khi làm, **hỏi user template** `templates/TYPOGRAPHY_TEMPLATE.md` (quy tắc: `fe-common/SKILL.md` mục "Đầu vào từ user").

## Phạm vi
`Frontend/Typography/` — `Fonts`, `FontAssets`. Font hiện tại: Liberation Sans (DL-454); đổi font cần quyết định của user.

## Ai làm (FRONTEND_GUIDE §1.1)
**Claude làm hết (C).** ChatGPT không tạo được file font, và chữ tiếng Việt có dấu trong ảnh ChatGPT hay sai → **không bao giờ để chữ trong ảnh**.
Claude chọn font giấy phép mở đủ dấu tiếng Việt (đề xuất cho user chọn), tạo TMP Font Asset trong Editor.
Có thể dùng mockup UI của ChatGPT (`fe-ui`) chỉ để tham khảo cảm giác kiểu chữ.

## Đặc thù (TBD)
- Bộ ký tự tiếng Việt, cách tạo TMP Font Asset
- Checklist kiểm tra
