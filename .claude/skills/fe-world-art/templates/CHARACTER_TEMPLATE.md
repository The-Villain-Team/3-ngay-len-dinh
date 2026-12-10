# Template đầu vào: Nhân vật (thiết kế mới / bảng thiết kế)

> **Dùng khi:** làm một nhân vật mới (NPC chính, NPC phụ, nhân vật người chơi) — bước "bảng thiết kế" (3 góc nhìn).
> Làm dáng đứng/ngồi trong game cho nhân vật **đã duyệt thiết kế** → dùng `CHARACTER_POSE_TEMPLATE.md`.
> **Cách điền:** tả bằng lời thường, theo cảm nhận của bạn. Không cần số đo, mã màu, tiếng Anh, thuật ngữ — Claude lo.
> Ô không biết → để trống hoặc ghi `?`: Claude lấy từ dữ liệu game (GDD, hồ sơ nhân vật, thoại) hoặc hỏi lại. Ô có **(*)** là cần thiết.
> Bản đầu 2026-12-03; thêm/bớt ô khi làm thật.
> **Với bộ nhân vật theo `CHARACTERDOCS.docx`:** Claude điền sẵn bản đề xuất (có vibe riêng) và user góp ý/duyệt, không cần điền từ đầu (`CHARACTER_STYLE.md` §2A.1 bước 0). Cập nhật 2026-12-03 (làm thật Báo).

## A. Là ai
- **(*) Tên nhân vật:**
- Vai trong truyện (một câu, nếu muốn):
- **(*) Tuổi / lứa tuổi** (trẻ em, học sinh, sinh viên, người đi làm, trung niên, người già…):
- Giới:
- Nghề / hoàn cảnh nhìn ra được từ trang phục (nếu có):

## B. Ấn tượng đầu tiên
- Nhìn thoáng qua thấy người này thế nào? (3–5 từ cảm nhận; ví dụ: *năng động, hơi bừa, vui vẻ*):
- Vóc dáng (gầy, đậm, cao, thấp, bình thường…):
- Dáng đứng / thần thái (thẳng lưng, khom, tay đút túi, rụt rè, tự tin…):
- Nếu chỉ nhìn **bóng đen** từ xa, điều gì giúp nhận ra ngay? (tóc, mũ, balo, dáng…):

## C. Ngoại hình nhìn thấy
- **(*) Tóc** (màu, dài/ngắn, kiểu, mái, buộc…):
- Da (sáng, ngăm, hồng hào…):
- Mặt — điểm riêng nếu có (kính, nốt ruồi, băng dán…). *Phong cách chung là mặt rất đơn giản; chỉ ghi điểm thật sự đặc trưng.*
- **(*) Áo trên** (loại, màu, cảm giác cũ/mới, rộng/vừa…):
- **(*) Quần / váy:**
- Giày / dép:
- Phụ kiện (túi, mũ, đồng hồ, điện thoại, balo…), ghi **bên trái hay phải** nếu bạn biết:

## D. Chi tiết để điều tra trên người (nếu có)
- Món nào người chơi có thể soi kỹ? (liệt kê; Claude sẽ đối chiếu dữ liệu điều tra của nhân vật):
- Món nào phải **thấy được từ góc nào** (ví dụ "đồng hồ phải thấy được"):
- *Không cần nói món nào là manh mối — mọi món sẽ được vẽ nổi như nhau.*

## E. Màu và cảm giác
- Tông màu chung của nhân vật (ấm, lạnh, nhạt, tươi, trầm…):
- Màu chủ đạo / màu nhấn bạn muốn (tả bằng lời: "cam đất", "xanh than"…):
- Cần khác hẳn nhân vật nào đã có? (để không bị giống):

## F. Không muốn
- Những thứ **không** được có / không được giống (ví dụ: không trông như trẻ con, không đeo kính…):

## G. Ảnh bạn có (tùy chọn)
- Ảnh tham khảo / phác tay / ảnh chụp trang phục (đường dẫn hoặc đính trong chat) + bạn thích điều gì ở ảnh đó:

## H. Ghi chú khác
-

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** thẻ nhân vật (`CHARACTER_STYLE.md` §2A.2, mẫu M1) + kiểm kê (§2.1 bước 0). B (và A) → khối `BUILD` + `VIBE` + kiểu tóc riêng (`CHARACTER_STYLE.md` §2A.6b: vóc dáng, chiều cao so với cô gái REF, điều KHÔNG được, tóc khác các nhân vật đã duyệt); A → dòng "Người", câu rào nhóm tuổi và khối `AGE LOOK` theo bảng tuổi `CHARACTER_STYLE.md` §2A.6 (tuổi phải **đọc ra** được, khác các nhân vật đã duyệt); B → silhouette, dáng (dáng "có vibe" chỉ dùng cho sprite game; bảng thiết kế vẫn thả tay để khoá thiết kế); C → các dòng tóc/áo/quần/giày/phụ kiện (Claude đổi màu lời → tên + HEX gần nhất trong bảng màu, ghi trong gói prompt để user xem lại); D → chi tiết điều tra (kèm hình, hướng, mặt nào của cơ thể, góc nào thấy/che: `VIEW VISIBILITY` §2A.7) + câu cùng độ nổi (đối chiếu `Data/Investigate/<NPC>.json`, `INVESTIGATE_TEMPLATE.md`); E → màu nội dung; F → dòng cấm / rào; G → ảnh đính thêm (nói rõ vai trò).
- **Claude tự lo:** khuôn người theo REF, góc nhìn, hướng mặt, bố cục bảng, ánh sáng, nền, kích thước, tên file.
- Ô (*) trống và dữ liệu game cũng không có → **hỏi user**, không bịa. Chỉ có mô tả chung (NPC phụ) → đề xuất xin 2–3 phương án trang phục (§2A.5).
