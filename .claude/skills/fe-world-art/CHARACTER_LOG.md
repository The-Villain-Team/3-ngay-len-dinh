# Characters: nhật ký thử nghiệm và số đo REF1

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Khi vẽ nhân vật không cần đọc file này.
>
> **Mục đích:** lưu bằng chứng đã dùng để xây skill và hiệu chỉnh ngưỡng (kết quả các lần thử, số đo từ REF1), để:
> - người làm skill biết con số trong `CHARACTER_STYLE.md` đến từ đâu;
> - quy tắc chung không bị nhiễm số liệu của một nhân vật (bẫy B9, B12).
>
> **Cách dùng:** chỉ mở khi cần hiệu chỉnh ngưỡng/mốc, hoặc khi thêm một nhân vật thử nghiệm mới (ghi thêm vào đây).
> Không chép số ở đây vào quy tắc chung. Mốc tham khảo trong `CHARACTER_STYLE.md` §1.2 là bản quy đổi tương đối từ các số này.

## 1. Kết quả các lần thử

| Ngày | Nhân vật | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| 2026-11-26 | `NPC_ANH_DUONG_Stand` (nữ, đứng; "thử nghiệm 1") | v1 | sharp 94.0, giống REF1 ~94% khi chấm điểm tổng; qua 1/18 cổng bộ phận | Nhìn bằng mắt vẫn sai tóc, cổ áo, túi, tay; 17/18 bộ phận trượt |
| 2026-11-27 | `NPC_ANH_DUONG_Stand` | v2 | qua 11/18 cổng bộ phận | 7 bộ phận còn trượt đều là bộ phận nhỏ/mảnh, đã soát bằng mắt. Danh sách 7 bộ phận: chưa ghi (TBD) |
| 2026-11-27 | Cậu con trai ngồi trong REF1 ("thử nghiệm 2"), chưa có NPC_ID | v1 | qua 12/13 ngay lần vẽ đầu | Ngoài repo, chưa gắn vào game |

Nhận xét dùng để rút quy tắc:
- Điểm tổng (sharp) cao không bảo đảm hình đúng (bẫy B8) → cổng theo từng bộ phận.
- Bộ phận nhỏ/mảnh hay trượt IoU dù nhìn đúng → ngưỡng riêng cho bộ phận nhỏ (≥ 0.80) và soát bằng mắt (bẫy B10).

## 2. Số đo từ REF1 (2 nhân vật REF1; đơn vị pixel REF1, 1 unit = 160.85 px)

Dùng để hiệu chỉnh mốc tương đối trong `CHARACTER_STYLE.md` §1.2.

| Thứ | Số đo | Mốc tương đối đã quy đổi |
|---|---|---|
| Chiều cao nhân vật đứng (đỉnh tóc → đế giày) | ~397 px ≈ 2.47 unit | — |
| Đầu (đỉnh tóc → cằm) | ~100 px ≈ 1/4 chiều cao | đầu ≈ 1/4 chiều cao |
| Mắt | rx ~3–3.5, ry ~6.5–7 px | rx ≈ 3–3.5%, ry ≈ 6.5–7% chiều cao đầu |
| Cổ (đoạn lộ) | 10–20 px | ≈ 10–20% chiều cao đầu |
| Tay | bề ngang ~18–20 px | ≈ 18–20% chiều cao đầu |
| Gọng kính | ~3.6 px | giữ nguyên (nét phụ kiện mảnh, §1.1) |
| Nét trong (nếp, gấu, rãnh lọn) | 1–1.5 px | giữ nguyên (§1.1) |
| Blur nhóm nhân vật | `stdDeviation .45` | giữ nguyên (§1.1) |
| Bóng dưới chân (đã dùng trước đây) | elip màu tối của cảnh, opacity ~.35, blur 2 | Đang chờ quyết định ánh sáng (Phần 3) |

Lượng bóng đo trên REF1:
- Phần lớn bộ phận chỉ 0–8% diện tích tối hơn nền; chỗ nhiều nhất ~15–22%.
- Căn cứ cho ngưỡng "bóng ≤ ~30% mảng" ở `CHARACTER_STYLE.md` §2.3.

## 3. Quan sát màu từ REF1

- Màu mỗi nhân vật khác nhau kể cả da và mắt: nữ có mắt navy, da hồng nhạt; nam có mắt nâu-đen ấm, da đào cam.
  Căn cứ cho "không dùng màu chuẩn chung" (§1.4).
- Màu trung tính (trắng/kem/be/xám) trong REF1 đã nhuốm ánh sáng cảnh: giày trắng đo ra hồng-tím nhạt.
  Căn cứ cho vấn đề "màu đo chứa ánh sáng REF1" (Phần 3).

## 4. Số liệu các ví dụ trong Sổ bẫy

| Bẫy | Số liệu |
|---|---|
| B1 | Thử nghiệm 1: tóc IoU 0.82, tay sau 0.33 ở v1 → 0.96 / 0.90 ở v2 |
| B2 | Thử nghiệm 1: cổ áo IoU 0.39 ở v1 → 0.90 ở v2 |
| B3 | Thử nghiệm 1 v1: thiếu chân mày phải, túi quần |
| B4 | Thử nghiệm 1 v1: tai ΔE 10.6. Thử nghiệm 2: mắt chép màu navy từ nhân vật 1, đúng là nâu-đen (ΔE 12 → 3) |
| B4b | Thử nghiệm 1 v1: túi/quần/giày ΔE 0.3–1.6 (không trôi dù nhìn thấy lệch) |
| B5 | Thử nghiệm 1 v1: cổ gradient dài sáng, ΔE 4.2, IoU 0.50 |
| B8 | Thử nghiệm 1 v1: sharp 94.0 nhưng 17/18 bộ phận trượt |
| B10 | Thử nghiệm 2: mắt, IoU = 1.000 do mask và bản vẽ cùng hình học |
| B11 | Thử nghiệm 1 v2 lần 1: hở đỉnh "cửa sổ" mái, cổ chân đè gấu quần |

## 5. Giá trị đặc thù công cụ

- `scene.ps1` hiện mặc định thay nhóm dòng 324/384 trong `art-wip\uikit\ref1.svg` cho nhân vật nữ đứng (thử nghiệm 1) và 385/423 cho cậu con trai ngồi (thử nghiệm 2).
- Số dòng này hard-code theo `ref1.svg`; TBD: sửa để truyền theo id nhóm.

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-11-27 | Quy trình mới `CHARACTER_STYLE.md`: ba tầng, kiểm kê, mask REF, cổng theo bộ phận, Sổ bẫy B1–B11 |
| 2026-11-30 | Tái cấu trúc thành Phần 1 (quy tắc thiết kế) / Phần 2 (làm việc với REF) / Phụ lục; sau đó tổng quát hoá: tách số đo REF1 sang file này, thêm §1.3 biến thể, §1.6 liền mạch và hợp lý (F1–F30, T1–T6), Phần 3 ánh sáng/animation chưa chốt, brief cho nhân vật không có REF, Sổ bẫy B12–B15 |
| 2026-11-30 | Bố cục lại `SKILL.md` thành khung chung cho nhiều thành phần (thêm Train); chuyển ràng buộc ánh sáng/animation dùng chung lên `SKILL.md` §1.5; `CHARACTER_STYLE.md` Phần 3 chỉ giữ chỗ gắn thẻ riêng của Characters |
