# Investigate Spot (đặc điểm điều tra + màn cận cảnh, đồ họa B): trạng thái và việc cần chốt

> Phần 3 trong 3 phần của thành phần **Investigate** (Character · Background · **Spot**): bản đồ ở `SKILL.md` §7.0. Trạng thái 2026-12-05 (DL-536):
> **mới là khung quản lý, CHƯA có quy tắc cứng cho đồ họa B, chưa có prompt cận cảnh B.** User dự kiến **gộp** phần InvestigateSpots cũ (`INVESTIGATE_STYLE.md`) vào thành phần Investigate
> (PROPOSED, chưa làm: file cũ vẫn nguyên và vẫn là nguồn dữ liệu).
> Đọc kèm: `INVESTIGATE_CHARACTER_STYLE.md` (đồ họa B), `INVESTIGATE_STYLE.md` (dữ liệu JSON, cùng độ nổi, `region`, kiểm kê), `INVESTIGATE_LOG.md` (25 điểm từ JSON).

## Spot nằm ở đâu trong luồng (user 2026-12-05)
nhân vật A → điều tra → **màn tổng B** (các đặc điểm điều tra được vẽ trên nhân vật B, **chi tiết vừa phải**) → giữ vào **1 đặc điểm** (có highlight) → **màn cận cảnh B** của đặc điểm đó (**chi tiết hơn rõ rệt**) → thoát về màn tổng → … → về A.
Ý đồ: màn tổng cố ý **để dành chi tiết siêu nhỏ** cho màn cận cảnh, để người chơi có lý do soi và có cảm giác bất ngờ khi soi; mọi đặc điểm cùng mức ở mỗi tầng (không lộ manh mối).

## Đã có
- **Ở màn tổng (Character B):** đặc điểm điều tra là một phần của nhân vật B; quy tắc R13 (đủ món), R14 (ngân sách chi tiết, danh sách chi tiết để dành), bảng đầu vào mục G: `INVESTIGATE_CHARACTER_STYLE.md` §1.5 và template.
- **Dữ liệu:** `Data/Investigate/<NPC_ID>.json` (`id`, `region`, `clue`, `info`, `thought`) vẫn là nguồn nội dung; Frontend không sửa; không nói với ChatGPT món nào là manh mối (`INVESTIGATE_STYLE.md` Nguyên tắc nền, §1.3).
- **Cận cảnh đã thử nhưng là đồ họa A:** mẫu M2 (đồng hồ Báo, vuông 1:1, `fe-common/PROMPT_EXAMPLES.md`). Khi Spot được chốt, cận cảnh B thay M2 cho luồng investigate.

## Chưa chốt
| # | Câu hỏi | Hiện trạng |
|---|---|---|
| SP1 | **Prompt cận cảnh đồ họa B** (khung hình, bố cục, mức chi tiết, nền) | Chưa soạn. Cần: chi tiết siêu nhỏ lấy từ danh sách "để dành" ở bảng đầu vào mục G (lỗ dây, khóa, nút, nội dung màn hình, vân vải…), vẫn đúng JSON, không chữ, **cùng bố cục cho mọi điểm** |
| SP2 | Cận cảnh có **cùng nhân vật/nền** (ảnh kéo gần) hay ảnh vẽ riêng? | Mở. Đề xuất: vẽ riêng nhưng đính ảnh nhân vật B đã duyệt để khớp món (như M2 đính bảng thiết kế) |
| SP3 | Highlight đặc điểm ở màn tổng | Là **UI/hiệu ứng** (`fe-ui`, `fe-lighting-fx`), không phải art vẽ sẵn (cùng độ nổi: art không được tự lộ manh mối) |
| SP4 | `region` / ô sáng trên **ảnh B** | Frontend không sửa JSON; ảnh B khác tỉ lệ sprite A nên cần tọa độ ô sáng riêng cho ảnh B: **cần user duyệt sửa code/UI** (Focus View hiện chép sprite A) |
| SP5 | Cận cảnh thuộc nhóm nào (`WorldArt/Investigate…` hay `UI/FocusView`)? Tên file? | Hiện M2 thuộc `UI/FocusView` (`FRONTEND_GUIDE.md` §1.1). Tên chưa đặt |
| SP6 | **Gộp** `INVESTIGATE_STYLE.md` + `INVESTIGATE_LOG.md` vào thành phần Investigate | PROPOSED; làm sau khi Spot B chốt, hỏi user trước |
| SP7 | Điểm điều tra không phải đồ vật trên người (trang phục, dấu vết, vật cầm/trong túi) ở B | Chưa thử; `INVESTIGATE_STYLE.md` §1.2 liệt kê nhóm |

## Việc kế tiếp
(Background đã chốt DL-537, 2026-12-05; ghi chú bàn giao: `fe-experiment\work\investigate_style\SESSION_NOTE_2026-12-05_part2.md`.) Soạn prompt cận cảnh B cho 1 điểm của Báo (đồng hồ/tracker, băng dán, trang phục, cùng bố cục) → user chốt → viết quy tắc, khung prompt, bảng chấm vào file này → quyết SP4 (code/UI) và SP6 (gộp tài liệu).
