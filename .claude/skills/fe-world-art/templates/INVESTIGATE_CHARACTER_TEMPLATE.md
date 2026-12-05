# Template đầu vào: Investigate Character (nhân vật ở đồ họa B, màn hình investigate)

> **Dùng khi:** vẽ một nhân vật **đã có bảng thiết kế đồ họa A được duyệt** sang **đồ họa B** (ink graphic novel, semi-realistic) cho màn hình investigate.
> **Vì sao cần:** đồ họa A rất đơn giản (không cơ, không nếp vải, mặt chỉ có 2 chấm mắt), nên **không cho biết** nhân vật có cơ hay không, có gân không,
> quần áo sạch hay bẩn, da mịn hay nhăn. Đồ họa B vẽ thật hơn nên phải **ghi rõ từng điều**, nếu không ChatGPT sẽ chép theo ảnh mốc (Báo: cơ bắp, gân, đồ mới sạch)
> và nhân vật nào cũng giống Báo (user 2026-12-05).
> **Ai điền:** như bảng thiết kế nhân vật (`CHARACTER_STYLE.md` §2A.1): **Claude điền sẵn bản đề xuất** từ các nguồn dưới đây, ghi **nguồn** cho từng dòng;
> user góp ý / duyệt rồi Claude mới soạn prompt. Dòng nào nguồn không nói → ghi `Claude đề xuất` hoặc `?` và **hỏi**, không tự coi là đúng.
> **Mặc định khi nguồn không nói:** "bình thường, trung tính" (không cơ, không gân, đồ sạch vừa phải, không bẩn, không mới tinh), **không** lấy theo Báo.
> Bản đầu 2026-12-05; thêm/bớt ô khi làm thật.

**Nguồn (đọc trước khi điền), theo thứ tự ưu tiên:** quyết định của user › `ArtSource/WorldArt/Characters/<NPC_ID>_Sheet.png` + `.prompt.md` (thiết kế A đã duyệt, phần "Đầu vào user")
› `CHARACTERDOCS.docx` (hồ sơ nhân vật) › `Data/Investigate/<NPC_ID>.json` (câu `info` / `thought`) › thoại `Data/Dialogue/*` › GDD.
Nguồn mâu thuẫn nhau → báo user, không tự chọn.

Cột **Nguồn** ghi một trong: `Sheet` · `Docs` · `JSON` · `Thoại` · `User` · `Claude đề xuất`.

## A. Là ai
| Ô | Nội dung | Nguồn |
|---|---|---|
| (*) NPC ID / tên | | |
| Bảng thiết kế A đã duyệt (đường dẫn) | | |
| (*) Tuổi đọc ra được | | |
| Hoàn cảnh nhìn ra được (nghề, vừa làm gì, đang mệt/vội…) | | |

## B. Thân thể (đồ họa B lộ ra những điều A giấu)
| Ô | Nội dung | Nguồn |
|---|---|---|
| (*) Vóc dáng tổng thể (gầy / gầy khỏe / trung bình / đậm / mập / to cao…) | | |
| (*) Cơ bắp (không thấy / mềm nhẹ / săn / rõ) | | |
| (*) Gân tay / gân cổ (không / nhẹ / rõ) | | |
| Mỡ, bụng, cằm đôi (nếu có) | | |
| Vai, lưng, tư thế (thẳng, khom, ưỡn ngực, rụt vai…) | | |
| Da: tông (theo Sheet), rám nắng, khô, nhờn, mồ hôi | | |
| Dấu hiệu tuổi (nếp nhăn ở đâu, tóc bạc, đồi mồi) — **chỉ khi tuổi/hồ sơ cho phép** | | |
| Dấu vết trên da (sẹo, nốt ruồi, hình xăm, băng dán) — **chỉ khi nguồn có** | | |
| Bàn tay (mềm, chai sạn, móng cắt gọn / dài / bẩn) | | |

## C. Mặt và biểu cảm (đồ họa B có chân mày, mũi, miệng)
| Ô | Nội dung | Nguồn |
|---|---|---|
| Hình mặt, cằm, gò má | | |
| Mắt (to/nhỏ, một mí/hai mí, quầng thâm) | | |
| Chân mày (dày/mảnh, cong/thẳng; nằm dưới mũ/băng đô nếu có) | | |
| Mũi, miệng, môi | | |
| Râu (không / lún phún / rậm) | | |
| (*) Biểu cảm mặc định ở màn investigate (một câu cảm nhận) | | |

## D. Tóc
| Ô | Nội dung | Nguồn |
|---|---|---|
| Kiểu tóc (giữ đúng Sheet) | | Sheet |
| (*) Tình trạng (gọn gàng / hơi rối / rối bù / bết / khô xơ / vuốt keo) | | |

## E. Trang phục (chép một dòng cho **mỗi** món trên Sheet; không bỏ món nào)
| Món | Loại + màu (theo Sheet) | Chất liệu | Độ vừa (ôm / vừa / rộng) | (*) Tình trạng (mới tinh / sạch / cũ / bạc màu / sờn / nhăn / bẩn ở đâu / rách ở đâu) | Chi tiết cấu tạo được thêm (đường may, nút, túi…) | Nguồn |
|---|---|---|---|---|---|---|
| | | | | | | |

## F. Phụ kiện và đồ mang theo (mỗi món một dòng)
| Món | Loại + màu | Bên TRÁI / PHẢI của nhân vật | Tình trạng | Nguồn |
|---|---|---|---|---|
| | | | | |

## G. Điểm điều tra (từ `Data/Investigate/<NPC_ID>.json`; **không** ghi điểm nào là manh mối)
| id | Món / vùng | Ở màn investigate tổng thấy gì (rõ loại, hình, màu) | Để dành cho màn cận cảnh (chi tiết siêu nhỏ) | Nguồn |
|---|---|---|---|---|
| | | | | |

## H. Không được
- Những điều **không** được có (ví dụ: không gân, không cơ bắp, không trông như mới mua, không bẩn…):

## I. Ghi chú khác / ảnh bạn có (tùy chọn)
-

---
## Dành cho Claude (user không cần điền)
- **Dùng vào** (khung prompt ở `INVESTIGATE_CHARACTER_STYLE.md` §2.3): A → dòng `Person`, R8 `AGE AND BUILD`; B → khối `BODY CONDITION` + R8 + dòng cấm; C → khối `FACE` (đồ họa B) + biểu cảm;
  D → dòng `Hair` (kiểu theo Sheet, tình trạng theo D); E, F → thẻ nhân vật + khối `ITEM DETAIL` + `CLOTHING CONDITION` + danh sách kiểm kê R13; G → R14 (ngân sách chi tiết), không nêu manh mối;
  H → câu cấm ở R15 và câu tự kiểm tra.
- Mọi dòng `Claude đề xuất` phải được user duyệt trước khi vào prompt. Ô (*) trống mà nguồn cũng không có → hỏi.
- Kiểm kê R13 luôn gồm cả **bộ phận cơ thể** (hai tay, hai bàn tay, hai chân, hai bàn chân/giày) và **mọi món** ở E, F.
- Màu lấy đúng HEX ở Sheet `.prompt.md`; không đổi màu khi đổi đồ họa.
