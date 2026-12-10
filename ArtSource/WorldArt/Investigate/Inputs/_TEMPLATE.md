# Template: đầu vào Investigate của một nhân vật (nhân vật B + nền B + 3 prompt)

> **Một file cho mỗi nhân vật điều tra được** (có `Game/Assets/_Project/Data/Investigate/<ID>.json`): `ArtSource/WorldArt/Investigate/Inputs/<NPC_ID>.md`.
> Cấu trúc do user chọn 2026-12-05: đầu vào nhân vật + pose, đầu vào nền quanh nhân vật, và **3 prompt**: (1) nhân vật B có pose · (2) nền B quanh nhân vật (không người) · (3) ảnh ghép cả hai.
> Quy tắc vẽ: `.claude/skills/fe-world-art/INVESTIGATE_CHARACTER_STYLE.md` (nhân vật), `INVESTIGATE_BACKGROUND_STYLE.md` (nền). Danh sách, trạng thái: `INDEX.md` cùng thư mục.
> **Hai nguồn chính (user):** (1) **ảnh đã duyệt** của nhân vật (`ArtSource/WorldArt/Characters/<NPC_ID>_Sheet.png` + `.prompt.md`; ảnh B nếu đã có);
> (2) **mô tả trong game** (`Documentation/Design/CHARACTERDOCS.docx`, `Data/Investigate/<ID>.json`, `Data/Dialogue/*`, GDD `Documentation/Source/`, scene/code về vị trí NPC).
> **Hai nguồn xung đột → KHÔNG tự chọn**: ghi vào mục 0 "CHƯA CHỐT" để AI dùng file này **hỏi lại user** trước khi chạy prompt. Quyết định user đã ghi ở `.prompt.md` của Sheet thì coi là đã chốt.
> Nhãn: CONFIRMED (user) · PROPOSED (Claude đề xuất, chờ duyệt) · CHƯA CHỐT (xung đột / thiếu, phải hỏi).
> Ảnh mốc chỉ dạy **cách vẽ**; nội dung nền, pose lấy từ bối cảnh riêng của nhân vật (DL-544).

```markdown
# <NPC_ID> (<tên trong game>): đầu vào Investigate

- **Trạng thái:** <Claude điền đề xuất ngày ...; chờ user duyệt> · Ảnh A: <đường dẫn Sheet, ngày duyệt> · Ảnh B nhân vật: <chưa có / đường dẫn> · Nền B: <chưa có / đường dẫn>
- **Xuất hiện:** Ngày <n>, <vai trò> · **Điểm điều tra:** <các id trong JSON>

## 0. CHƯA CHỐT (hỏi user trước khi chạy prompt)
| # | Điểm | Ảnh đã duyệt nói | Mô tả trong game nói | Đề xuất của Claude |
|---|---|---|---|---|
(Không có → ghi "Không có xung đột". Kèm cả điểm **thiếu thông tin** mà prompt cần.)

## 1. Nguồn đã đọc
- <đường dẫn + mục; ghi rõ câu nào lấy từ đâu khi cần>

## 2. Đầu vào nhân vật (theo `fe-world-art/templates/INVESTIGATE_CHARACTER_TEMPLATE.md`, mục A–H)
| Mục | Nội dung | Nguồn |
|---|---|---|
| A. Tuổi, hoàn cảnh | | |
| B. Vóc dáng (cơ, gân, mỡ, tư thế) | | |
| B. Da, dấu vết | | |
| C. Mặt, biểu cảm | | |
| D. Tóc (kiểu + tình trạng) | | |
| E. <mỗi món quần áo một dòng: loại, màu + HEX, độ vừa, tình trạng> | | |
| F. <mỗi phụ kiện / đồ mang một dòng, bên TRÁI/PHẢI> | | |
| G. Điểm điều tra: màn tổng thấy gì · để dành cận cảnh | | JSON |
| H. Không được | | |

## 3. Pose ở màn investigate
| Mục | Nội dung | Nguồn / nhãn |
|---|---|---|
| Đứng / ngồi / khác | | |
| Tay trái, tay phải (làm gì, cầm gì) | | |
| Hướng người, đầu, mắt | 3/4 quay về TRÁI người xem (mặc định) | |
| Vật cầm / chạm (thuộc pose) | | |

## 4. Đầu vào nền (bối cảnh thật lúc bị điều tra)
| Mục | Nội dung | Nguồn / nhãn |
|---|---|---|
| Ngày, đoạn đường / ga | | |
| Toa, vị trí trong toa | | |
| Quanh nhân vật có gì (R4: từng phần, vị trí) | | |
| Người khác quanh đó (thực tế) và cách xử lý trong nền | | |
| Ngoài cửa sổ | | |
| Góc máy (R7), hướng toa chạy sâu | | |

## 5. Prompt 1: nhân vật B có pose
Đính kèm: 1. `<Sheet>.png` · 2. `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png` (chỉ cách vẽ). Lưu: `GPT_CHAR_<nn>.png`.
(Khung: `INVESTIGATE_CHARACTER_STYLE.md` §2.3; đổi R9/TASK theo pose mục 3.)

## 6. Prompt 2: nền B quanh nhân vật (không người)
Đính kèm: 1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/InvestigateBackground_Empty_REF.png` (chỉ cách vẽ). Lưu: `GPT_BG_<nn>.png`.
(Khung: §6 của `NPC_BAO.md`; **chưa thử**.)

## 7. Prompt 3: ảnh ghép nhân vật + nền
Đính kèm: 1. `ArtSource/_Reference/REF.png` · 2. ảnh B đã duyệt của nhân vật (kết quả Prompt 1). Lưu: `GPT_COMP_<nn>.png`. Sau đó cắt Zoom 2 và (nếu cần lớp nền) xóa nhân vật (`INVESTIGATE_BACKGROUND_STYLE.md` §2.4).
(Khung: `INVESTIGATE_BACKGROUND_STYLE.md` §2.3.)
```

## Quy tắc điền (cho AI)
- Đọc **ảnh** Sheet (nhìn bằng mắt) **và** `.prompt.md` (thẻ nhân vật + "Đầu vào user" + quyết định user). HEX lấy từ `.prompt.md`.
- Đọc CHARACTERDOCS, JSON, thoại có nhân vật, GDD (Ngày 1), và nơi game đặt nhân vật (scene `BaoEvent_Test.unity`, `DayRoster.cs`, các `*EventFlow.cs`, `Documentation/Source/CarriageLayouts/`).
- Mỗi dòng ghi **nguồn**. Không bịa chi tiết mang thông tin cốt truyện. Chi tiết cấu tạo/tình trạng Claude thêm → nhãn PROPOSED.
- Mục 0 gồm: mọi chỗ ảnh duyệt ≠ mô tả game; mọi ô (*) của template nhân vật mà nguồn không có; pose, chỗ đứng/ngồi khi không rõ; người khác quanh đó; ngoài cửa sổ (BG3).
- Prompt viết **đầy đủ, copy được** (không để `<...>`), giọng văn và khối luật kế thừa nguyên văn prompt đã đạt (`InvestigateCharacter_REF.prompt.md`, `InvestigateBackground_REF.prompt.md`); chỉ đổi phần riêng của nhân vật.
  Chỗ phụ thuộc điểm CHƯA CHỐT: viết theo đề xuất của Claude và đánh dấu `[CHƯA CHỐT #n]` ngay trước khối prompt.
