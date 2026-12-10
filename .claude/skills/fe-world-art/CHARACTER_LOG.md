# Characters: nhật ký thử nghiệm và số đo REF1

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Khi vẽ nhân vật không cần đọc file này.
>
> **Mục đích:** lưu bằng chứng đã dùng để xây skill và hiệu chỉnh ngưỡng (kết quả các lần thử, số đo từ REF1), để:
> - người làm skill biết con số trong `CHARACTER_STYLE.md` đến từ đâu;
> - quy tắc chung không bị nhiễm số liệu của một nhân vật (bẫy B9, B12).
>
> **Cách dùng:** chỉ mở khi cần hiệu chỉnh ngưỡng/mốc, hoặc khi thêm một nhân vật thử nghiệm mới (ghi thêm vào đây).
> Không chép số ở đây vào quy tắc chung. Mốc tham khảo trong `CHARACTER_STYLE.md` §1.2 là bản quy đổi tương đối từ các số này.
>
> Thử nghiệm 1–2 là lần Claude vẽ SVG (trước 2026-12-03); số IoU/ΔE chỉ còn là bằng chứng lịch sử. Giá trị riêng của công cụ SVG (§5 cũ) đã bỏ 2026-12-03 (DL-541), xem lịch sử Git.

## 1. Kết quả các lần thử

| Ngày | Nhân vật | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| 2026-11-26 | `NPC_ANH_DUONG_Stand` (nữ, đứng; "thử nghiệm 1") | v1 | sharp 94.0, giống REF1 ~94% khi chấm điểm tổng; qua 1/18 cổng bộ phận | Nhìn bằng mắt vẫn sai tóc, cổ áo, túi, tay; 17/18 bộ phận trượt |
| 2026-11-27 | `NPC_ANH_DUONG_Stand` | v2 | qua 11/18 cổng bộ phận | 7 bộ phận còn trượt đều là bộ phận nhỏ/mảnh, đã soát bằng mắt. Danh sách 7 bộ phận: chưa ghi (TBD) |
| 2026-11-27 | Cậu con trai ngồi trong REF1 ("thử nghiệm 2"), chưa có NPC_ID | v1 | qua 12/13 ngay lần vẽ đầu | Ngoài repo, chưa gắn vào game |
| 2026-12 (thử bằng Claude Desktop + ChatGPT) | Báo (`BAO`), sheet 3 góc (3/4, nghiêng, chính diện) | M1 | Đúng vibe REF bằng mắt: tỉ lệ ~3.6 đầu, mắt bầu dục đậm, không mũi/miệng, tay tròn, viền mảnh cùng tông; đúng màu HEX; đồng hồ và băng keo thấy được nhưng không nổi bật | Ảnh 1536×1024 RGB (không alpha), nền xám nhạt. Trông **trẻ** hơn tuổi GDD (REF vẽ người lớn cũng trẻ). Chưa duyệt làm bản chính thức; chưa làm sprite trong game (A2). Prompt nguyên văn: `fe-common/PROMPT_EXAMPLES.md` M1; file ở `fe-experiment\result\scene_d1_bao\chatgpt\` |

Nhận xét dùng để rút quy tắc:
- Điểm tổng (sharp) cao không bảo đảm hình đúng (bẫy B8) → chấm theo từng bộ phận.

## 2. Số đo từ REF1 (2 nhân vật REF1; đơn vị pixel REF1, 1 unit = 160.85 px)

Dùng để hiệu chỉnh mốc tương đối trong `CHARACTER_STYLE.md` §1.2.

| Thứ | Số đo | Mốc tương đối đã quy đổi |
|---|---|---|
| Chiều cao nhân vật đứng (đỉnh tóc → đế giày) | ~397 px ≈ 2.47 unit | — |
| Đầu (đỉnh tóc → cằm) | ~100 px ≈ 1/4 chiều cao | đầu ≈ 1/4 chiều cao |
| Mắt | rx ~3–3.5, ry ~6.5–7 px | rx ≈ 3–3.5%, ry ≈ 6.5–7% chiều cao đầu |
| Cổ (đoạn lộ) | 10–20 px | ≈ 10–20% chiều cao đầu |
| Tay | bề ngang ~18–20 px | ≈ 18–20% chiều cao đầu |
| Gọng kính | ~3.6 px | tham khảo độ mảnh nét phụ kiện (§1.1) |
| Nét trong (nếp, gấu, rãnh lọn) | 1–1.5 px | tham khảo độ mảnh nét trong (§1.1) |

Lượng bóng đo trên REF1:
- Phần lớn bộ phận chỉ 0–8% diện tích tối hơn nền; chỗ nhiều nhất ~15–22%.
- Tham khảo khi chấm bằng mắt: bóng theo khối chỉ chiếm phần nhỏ mảng (§1.1, §1.5).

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
| B11 | Thử nghiệm 1 v2 lần 1: hở đỉnh "cửa sổ" mái, cổ chân đè gấu quần |

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-11-27 | Quy trình mới `CHARACTER_STYLE.md`: ba tầng, kiểm kê, mask REF, cổng theo bộ phận, Sổ bẫy B1–B11 |
| 2026-11-30 | Tái cấu trúc thành Phần 1 (quy tắc thiết kế) / Phần 2 (làm việc với REF) / Phụ lục; sau đó tổng quát hoá: tách số đo REF1 sang file này, thêm §1.3 biến thể, §1.6 liền mạch và hợp lý (F1–F30, T1–T6), Phần 3 ánh sáng/animation chưa chốt, brief cho nhân vật không có REF, Sổ bẫy B12–B15 |
| 2026-11-30 | Bố cục lại `SKILL.md` thành khung chung cho nhiều thành phần (thêm Train); chuyển ràng buộc ánh sáng/animation dùng chung lên `SKILL.md` §1.5; `CHARACTER_STYLE.md` Phần 3 chỉ giữ chỗ gắn thẻ riêng của Characters |
| 2026-12-03 | DL-539/521: ChatGPT vẽ. Thêm Phần 2A (làm việc với ChatGPT: sheet → sprite, thẻ nội dung, chấm); §1.1–§1.2 viết lại theo REF (≈ 3.5–4 đầu, không mũi/miệng, tay tròn); Phần 2 cũ thành "(CŨ, SVG)"; bẫy B16–B18 |
| 2026-12-03 | DL-541, user duyệt: bỏ phần dự phòng SVG. `CHARACTER_STYLE.md`: bỏ §1.8 `data-part`, Phần 2 bước 1–6, §2.2 công cụ, §2.3 cổng IoU/ΔE/onion, F26/F27/F30, T1, B10, B15; viết lại F28, F29, T4–T6, §2.4, B1/B4/B4b/B5/B8/B9/B11/B13/B14 cho ảnh PNG; Phần 2 giữ kiểm kê (§2.1 bước 0) và brief (§2.4). File này: bỏ §5 (giá trị công cụ), dòng blur/bóng chân SVG, bẫy B10 |
