# Investigate Inputs: danh sách và câu hỏi chung

> Mỗi nhân vật điều tra được (có `Data/Investigate/<ID>.json`) có **một file** ở thư mục này: đầu vào nhân vật B + pose + nền + **3 prompt**
> (1 nhân vật có pose · 2 nền quanh nhân vật, không người · 3 ảnh ghép). Cấu trúc, quy tắc điền: `_TEMPLATE.md`. Quy tắc vẽ:
> `.claude/skills/fe-world-art/INVESTIGATE_CHARACTER_STYLE.md`, `INVESTIGATE_BACKGROUND_STYLE.md` (DL-536, DL-537).
> **Trước khi chạy prompt của một nhân vật:** đọc mục 0 "CHƯA CHỐT" của file đó **và** các câu chung G1–G7 dưới đây, **hỏi user**, sửa file theo câu trả lời, rồi mới đưa prompt.
> Tạo 2026-12-05 (Claude điền đề xuất từ ảnh đã duyệt + mô tả trong game). **Chưa prompt nào được duyệt** ngoài phần của Báo đã ghi.

## Danh sách
| NPC_ID | Tên | Ngày | Đứng / ngồi lúc điều tra (đề xuất) | Số điểm CHƯA CHỐT (mục 0) | Trạng thái |
|---|---|---|---|---|---|
| `NPC_BAO` | Báo | 1 | Đứng, nắm tay nắm (user chọn khi thử) | 4 | **File mẫu**; ảnh B + ảnh ghép + nền trống đã duyệt; Prompt 1 (pose) chưa chạy |
| `NPC_QUAN` | Quân | 1 | Đứng gù (chỗ xin ghế như Báo) | 9 | Chờ duyệt |
| `NPC_PINK_HAIR_GIRL` | Nhi (cô gái kẹp tóc hồng) | 1 | Ngồi T1-03 | 9 | Chờ duyệt (tên Sheet "Đào" ≠ thoại "Nhi") |
| `NPC_WORKER` | Anh công nhân | 1 | Đứng, tay phải nắm cột | 9 | Chờ duyệt (toa/chỗ chung chung: anh đến chỗ người chơi ngồi) |
| `NPC_CHUONG` | Chương | 1 | Đứng thẳng, cạnh cửa | 8 | Chờ duyệt |
| `NPC_KHANH` | Anh Khánh | 1 | Ngồi T3-05 (Sheet/GDD: đứng) | 7 | Chờ duyệt |
| `NPC_KHANH_GIRLFRIEND` | Bạn gái Khánh | 1 | Ngồi T4-12 (Sheet: đứng) | 8 | Chờ duyệt |
| `NPC_KHANG` | Khang | 2 | Đứng giữa lối đi toa 2 | 7 | Chờ duyệt |
| `NPC_CO_HANH` | Cô Hạnh | 2 | Đứng xin ghế (hoặc ngồi sau đó) | 8 | Chờ duyệt (chỗ đứng trùng Báo) |
| `NPC_GIA_HUY` | Gia Huy | 3 | Đứng, cạnh cửa nối toa | 9 | Chờ duyệt (hình xăm lệch với Thiên Bảo) |
| `NPC_THIEN_BAO` | Thiên Bảo | 3 | Đứng trước cửa trượt | 9 | Chờ duyệt (túi ví: quần jean ≠ áo khoác) |
| `NPC_BE_BI` | Bé Bi | 3 | Ngồi cạnh mẹ (Sheet: đứng) | 9 | Chờ duyệt |
| `NPC_ANH_DUNG` | Anh Dũng | 3 | Đứng cạnh cửa, nhìn ra ngoài | 8 | Chờ duyệt |

Liên kết cần giữ khớp giữa các file: kẹp tóc hồng (Quân ↔ Nhi) · thẻ nhân viên LC-07 / BL-10 (Chương ↔ Khang) · hình xăm rồng (Gia Huy ↔ Thiên Bảo) · mặt trời (tranh của Bi ↔ huy hiệu Anh Dũng).

## Trả lời của user (2026-12-05)
- **G1:** theo đề xuất: nền **không người** (CONFIRMED).
- **G2:** ngoài cửa sổ do thành phần **Backgrounds** của `fe-world-art` phụ trách; user sẽ làm Train, Seats, Backgrounds, Foreground của màn chơi thường **trước**, rồi mới làm nhân vật + nền investigate. Nền investigate theo kết quả đó.
- **G3, G4:** **để sau**: sửa khi đã thiết kế và implement Train + Seats (dáng ngồi, ghế thật). Không sửa các file bây giờ.
- **Các chỗ lệch ảnh ↔ game** (mục 0 từng file, danh sách cuối file này): **quyết khi làm từng nhân vật**.
- G5–G7: chưa trả lời; hỏi khi làm từng nhân vật.

## Câu hỏi chung (áp cho nhiều nhân vật; hỏi user một lần)
| # | Câu hỏi | Nhân vật | Đề xuất của Claude |
|---|---|---|---|
| G1 | **Người khác quanh nhân vật** lúc điều tra (NVC, khách ngồi cạnh, mẹ của Bi, Hoa Mai cạnh Khang…): vẽ hay để trống? | Tất cả | Nền **không người** (quy tắc nền, nhân vật nổi); hỏi có muốn khách mờ/cắt khung |
| G2 | **Ngoài cửa sổ** (BG3): thành phố ban ngày hay đường hầm (đoạn đầu tuyến chạy ngầm)? | Tất cả | Giữ thành phố ban ngày (BASELINE) tới khi chốt |
| G3 | **Nhân vật ngồi ở Prompt 1** (ảnh nhân vật riêng, chưa có ghế): vẽ đứng theo Sheet rồi để Prompt 3 cho ngồi, **hay** vẽ ngồi trên ghế vô hình? Các file đang **làm khác nhau** (Bé Bi: ngồi ghế vô hình; Khánh, bạn gái Khánh: đứng) | Nhi, Khánh, bạn gái Khánh, Bé Bi, (Cô Hạnh) | Chốt một cách rồi sửa đồng loạt; Claude nghiêng về **ngồi ghế vô hình** (ảnh B khớp pose thật, lớp nhân vật dùng được luôn) |
| G4 | **Khung cho người ngồi** (toàn thân, giữa, Zoom 2) chưa thử (BG10) | Như G3 | Thử với một người ngồi trước (gợi ý Nhi hoặc Khánh) |
| G5 | **Chỗ trùng với Báo** (cùng điểm xin ghế trước băng T1-03…06): nền giống Báo là đúng thực tế; có muốn khác đi? | Quân, Cô Hạnh, (Khang) | Giữ đúng thực tế, khác ở góc máy / phần thấy được |
| G6 | **Ngày 3 thiếu dữ liệu**: chưa có lộ trình ga, sơ đồ ghế, vị trí cuối (ST-17); scene chỉ có vị trí tạm | Gia Huy, Thiên Bảo, Bé Bi, Anh Dũng | Dùng chỗ Claude đề xuất (PROPOSED), sửa khi có dữ liệu |
| G7 | **Mặt ở đồ họa B** (chân mày, mũi, miệng, nếp nhăn) không có trong nguồn (đồ họa A không có) | Hầu hết | Claude đề xuất theo tuổi + tính cách (PROPOSED), user duyệt qua ảnh |

## Chỗ lệch giữa ảnh đã duyệt và mô tả trong game (nổi bật; chi tiết ở mục 0 từng file)
- Quân: áo **tím** (Sheet) ≠ "áo xanh" (GDD, thoại).
- Nhi: tên "Đào" (Sheet) ≠ "Nhi" (thoại); Bạn gái Khánh: móc túi 1 gấu + 1 hamster (Sheet, user duyệt) ≠ "hai con gấu" (JSON).
- Khánh: hoa hồng **hồng** (Sheet) ≠ "hồng đỏ" (JSON); đứng (Sheet, GDD) ≠ ngồi T3-05 (Rev B, `SeatSetup_Day1`).
- Cô Hạnh: túi "quấn băng keo" (JSON) ≠ chỉ thắt nút (Sheet).
- Gia Huy ↔ Thiên Bảo: hình xăm "giống hệt" (JSON) nhưng Sheet Huy chỉ có mảnh nhỏ tay PHẢI, Sheet Bảo rồng trọn tay TRÁI.
- Thiên Bảo: ví ở túi quần jean (Sheet, user nhận) ≠ túi áo khoác (JSON, thoại).
- Khang: vẻ tự mãn (Sheet) ≠ "giả vờ mệt" (CHARACTERDOCS).
- Bé Bi: Sheet đứng ≠ ngồi cạnh mẹ (CHARACTERDOCS, thoại).
