# UI_DayEnd_PhoneHand — tay trái cầm điện thoại (màn tổng kết cuối ngày, bản B)

- **Người vẽ:** ChatGPT, vòng 08 (2026-12-13). **User duyệt bằng mắt:** "chốt bản GPT_08_B.png" (2026-12-13).
- **Đầu vào user:** cuối mỗi ngày là UI "đưa tay cầm điện thoại và xem", kết quả hiện dạng tin nhắn chat; team chọn style Investigate (bản B);
  cách cầm + vị trí + góc nghiêng giống `fe-experiment\work\end_screen\Ref.png`; nét vẽ = style Investigate (không chép nét của Ref);
  tay / ngón cỡ vừa, không "phồng".
- **Ảnh đính kèm:** 1 `Ref.png` (chỉ dáng cầm) · 2 `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png` (chỉ nét vẽ).
- **File này:** PNG gốc ChatGPT (1024², nền trong suốt, màn hình xanh #00FF00).
- **Game:** `Frontend/UI/DayEnd/UI_DayEnd_PhoneHand.png` = bản đã tách màn xanh + khử viền xanh; `UI_DayEnd_PhoneScreenMask.png` = mặt nạ
  màn hình (nới 3 px vào dưới viền). Tạo bằng `fe-experiment\work\end_screen\src\key_green.py`.
  Màn hình đo được: 330 × 699 px tại (568.9, 523.9), nghiêng 9.4° theo chiều kim đồng hồ.
- Lịch sử các vòng (01–07 bị loại): `fe-experiment\work\end_screen\SESSION_NOTE.md`.

## Prompt (vòng 08, nguyên văn)
Xem `fe-experiment\work\end_screen\PROMPT_08_B.md` (bản lưu ngoài repo). Tóm tắt các điểm chính:
- Ảnh 1 chỉ lấy dáng cầm, vị trí, cỡ, góc nghiêng; không lấy viền đen dày, màu phẳng, nút home, màn hình xanh nhạt, watermark.
- Ảnh 2 chỉ lấy cách vẽ: viền mực navy `#231E48`, gạch bóng mảnh, màu dịu phẳng, da `#F1B79F`, cổ tay áo `#4A6188`.
- Điện thoại: thân navy `#2F3062` viền mực, camera dạng viên thuốc, không nút; màn hình một mảng `#00FF00` phẳng.
- R6: tay và ngón cỡ vừa, mỗi ngón ≈ 1/6 bề ngang điện thoại, không phồng.
