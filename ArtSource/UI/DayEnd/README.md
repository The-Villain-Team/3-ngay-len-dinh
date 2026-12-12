# UI / DayEnd — màn tổng kết cuối ngày dạng điện thoại (bản B, style Investigate)

| File game (`Frontend/UI/DayEnd/`) | Nguồn ở đây | Ai làm |
|---|---|---|
| `UI_DayEnd_PhoneHand.png`, `UI_DayEnd_PhoneScreenMask.png` | `UI_DayEnd_PhoneHand.png` + `.prompt.md` | ChatGPT (vòng 08), Claude tách màn xanh |
| `UI_DayEnd_BgHome.png` (1920 × 1080, đã làm mờ 5 px + giảm màu 0.85 như mockup B) | `UI_DayEnd_BgHome.png` (gốc ChatGPT, GPT_BG_02, user chốt 2026-12-13) + `.prompt.md` | ChatGPT, Claude làm mờ |
| `UI_DayEnd_Round`, `Circle`, `Burst`, `Heart`, `AvatarCrush`, `PhotoCouple`, `Hatch`, `Halftone`, `Paper` | `.svg` cùng tên | Claude |
| `UI_DayEnd_PhotoSelfie.png`, `UI_DayEnd_AvatarQuynhAnh.png` | PNG cùng tên (ghép từ sprite game `PLAYER_Stand`, `NPC_PHOTO_GIRL_Stand` và ảnh chụp toa) | Claude |

Xuất lại PNG: `fe-experiment\work\end_screen\src\render_sprites.ps1` (Chrome headless, nền trong suốt; ảnh 2x, PPU 200).
Mockup đã duyệt: `fe-experiment\work\end_screen\FINAL_B*.png`.
