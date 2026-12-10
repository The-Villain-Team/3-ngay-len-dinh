---
name: fe-lighting-fx
description: Lighting and effects for "3 Ngày lên đỉnh" — URP 2D Lights, post-processing Volume profiles, interaction highlight effects (hover outline). Claude builds these in Unity; ChatGPT only paints lighting concept images as targets. Use when adding light, color grading, vignette or visual effects.
---

# Frontend: Lighting & FX

> Trạng thái: **đã có pass 1 (DL-542)**; mục "Đặc thù" bên dưới vẫn là khung, bổ sung dần khi làm thật.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md` và `Documentation/Design/FRONTEND_GUIDE.md` §1.1, §2–§4, §7.

## Đầu vào từ user (DL-535)
Trước khi làm, **hỏi user template** `templates/LIGHTING_TEMPLATE.md` (quy tắc: `fe-common/SKILL.md` mục "Đầu vào từ user").

## Phạm vi
`Frontend/LightingFX/` — `Lights`, `PostProcessing`, `InteractionFX`. Đổi Renderer/Project Settings cần team duyệt.

## Ai làm (FRONTEND_GUIDE §1.1)
- **Claude (C):** 2D Light, Volume (màu tổng thể, bloom nhẹ, vignette), hover outline, sprite hiệu ứng mềm (vệt nắng, quầng sáng: SVG gradient → PNG).
- **ChatGPT (GPT, chỉ tham chiếu):** concept ánh sáng / giờ trong ngày (vẽ lại một cảnh đã duyệt ở các giờ khác nhau) làm "đích" để Claude chỉnh đèn.
- **Cách làm ánh sáng: TBD** (FRONTEND_GUIDE §7). Hướng user nghiêng: **ánh sáng có hướng do Unity làm**, không vẽ sẵn vào ảnh.
  Trong lúc chờ, mọi prompt ChatGPT dùng khối ánh sáng tạm (`fe-common/PROMPT_GUIDE.md` §2.3): sprite chỉ có sáng tối theo khối.

## Hướng thử khi xây skill (PROPOSED, chưa chốt; kiểm lại tài liệu Unity 6000.6 trước khi dùng)
- URP 2D có: đèn toàn cảnh (Global Light 2D), đèn vùng/hình tự do (Spot, Freeform, Sprite Light 2D), bóng đổ 2D (Shadow Caster 2D), normal map cho sprite, Volume post-processing.
- Thử tái tạo không khí art bible: đèn toàn cảnh tông lạnh (bóng xanh tím) + đèn ấm hình vệt nắng qua cửa sổ + Volume nhẹ; so với concept GPT.
- Kiểm: nhân vật và vật tương tác vẫn rõ; hover outline cần alpha sạch ở mọi sprite; hiệu năng (Profiler).

## Cách đã dựng (lighting pass 1, 2026-12-08; DL-542 PROVISIONAL — user duyệt bằng mắt: "tạm ổn")
Chi tiết, giá trị, bẫy: `fe-experiment/work/lighting/SESSION_NOTE.md`. Tóm tắt:
- `Prefabs/Train/LightingRig` (đèn nền theo lớp + Volume `PP_Day1`) có trong mọi scene test; camera bật Post Processing.
- Vệt nắng / quầng đèn trần / bóng cột nằm trong `Carriage.prefab/TrainArt/Lighting`; `SunlightFlicker` (trên `SunPatches`) làm vệt nắng dao động nhẹ khi tàu chạy, đứng yên khi dừng ga.
- Nhân vật mới: menu **Tools → Áp ánh sáng cho nhân vật** (Sprite-Lit + Shadow Caster + bóng chân; chạy lại an toàn).
- **Quy tắc vật lý (user yêu cầu, không khắt khe nhưng không mất tự nhiên):** một hướng sáng duy nhất (từ trên-phải xuống trái); mọi vệt nắng và bóng cùng hướng nghiêng; chỉ có bóng đổ ở nơi nắng rơi vào; người không đổ bóng lên người; không chồng bóng giả lên bóng thật; chuyển động ánh sáng nhỏ, chậm, mượt (không chớp gắt).
- Bóng 2D chỉ tin ảnh Play Mode (`unity command capture game_view`).

## Đặc thù (TBD)
- Thiết lập 2D Light, Volume
- Kiểm tra hiệu năng (Profiler)
- Checklist kiểm tra
