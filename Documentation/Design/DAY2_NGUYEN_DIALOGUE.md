# Thoại Nguyên (ngày 2) — bản để chỉnh sửa

> Xuất từ dữ liệu game ngày 2026-12-13 (DL-598). Sửa trực tiếp cột **Câu thoại** / **Lựa chọn** rồi gửi lại cho Claude;
> Claude sẽ chép vào file JSON. Cột **ID** và **→ Đi tới** giữ nguyên để Claude biết câu nào là câu nào.
> "NVC" = nhân vật chính; "NVC (nghĩ)" = suy nghĩ. Lựa chọn có **[Điều kiện]** chỉ hiện khi đủ điều kiện.

## 1. Nguyên đi tới xin ghế  (`D2_NGUYEN_INTRO.json`)

| ID | Người nói | Câu thoại | Lựa chọn → Đi tới |
|---|---|---|---|
| `think` | NVC (nghĩ) | Một anh sơ mi phẳng phiu, tay ôm hộp quyên góp. | → `line1` |
| `line1` | Nguyên | Chào em. Anh cũng nghèo lắm em, đi bộ từ sáng xin cho mấy đứa nhỏ vùng cao có cái áo ấm, giờ chân mỏi rã rời. Em cho anh ngồi nhờ chút nha? | (kết thúc) |

## 2. Khung xin ghế (lựa chọn, vạch mặt, sau khi ngồi)  (`D2_NGUYEN_REQUEST.json`)

- Mở đầu bằng `seated_1` khi: đã nhường ghế

| ID | Người nói | Câu thoại | Lựa chọn → Đi tới |
|---|---|---|---|
| `request` | Nguyên | (Anh mỉm cười lịch sự, chìa hộp quyên góp về phía bạn một chút.) | "Được" → `give_nvc` (nhường ghế (−1 Công đức))<br>"Không" → `refuse_nvc` (Nguyên bỏ đi)<br>"Quyên góp gì?" → `box_nvc`<br>"Nghèo mà đeo đồng hồ xịn..." [đã soi đồng hồ và CHƯA đã nói chuyện đồng hồ và CHƯA đã nói chuyện nhãn hộp và CHƯA đã sửa đồng hồ cho Anh Hưng] → `watch_nvc`<br>"Nghèo mà đeo đồng hồ xịn..." [đã soi đồng hồ và CHƯA đã nói chuyện đồng hồ và CHƯA đã nói chuyện nhãn hộp và đã sửa đồng hồ cho Anh Hưng] → `watch_nvc_hung`<br>"Nghèo mà đeo đồng hồ xịn..." [đã soi đồng hồ và CHƯA đã nói chuyện đồng hồ và đã nói chuyện nhãn hộp và CHƯA đã sửa đồng hồ cho Anh Hưng] → `watch_final_nvc` (+2 Công đức, Nguyên xuống tàu)<br>"Nghèo mà đeo đồng hồ xịn..." [đã soi đồng hồ và CHƯA đã nói chuyện đồng hồ và đã nói chuyện nhãn hộp và đã sửa đồng hồ cho Anh Hưng] → `watch_final_nvc_hung` (+2 Công đức, Nguyên xuống tàu)<br>"Nhãn hộp bị dán đè..." [đã soi nhãn hộp và CHƯA đã nói chuyện nhãn hộp và CHƯA đã nói chuyện đồng hồ] → `label_nvc`<br>"Nhãn hộp bị dán đè..." [đã soi nhãn hộp và CHƯA đã nói chuyện nhãn hộp và đã nói chuyện đồng hồ] → `label_final_nvc` (+2 Công đức, Nguyên xuống tàu)<br>"Investigate" → `(kết thúc)` (mở Investigate) |
| `give_nvc` | NVC | Dạ, anh ngồi đi. | → `give_nguyen` |
| `give_nguyen` | Nguyên | Cảm ơn em. Người tốt như em giờ hiếm lắm. | (kết thúc) |
| `seated_1` | Nguyên | Mọi người ơi, góp chút ít cho các em nhỏ vùng cao có áo ấm nha. Ai góp bao nhiêu cũng quý ạ. | → `seated_2` |
| `seated_2` | NVC (nghĩ) | (Vừa ngồi xuống đã chìa hộp sang cả dãy ghế... Hình như mình vừa cho anh ta chỗ ngồi để đi xin tiền.) | (kết thúc) |
| `refuse_nvc` | NVC | Em cũng đang mỏi chân, anh thông cảm nha. | → `refuse_nguyen` |
| `refuse_nguyen` | Nguyên | À... không sao, không sao. | (kết thúc) |
| `box_nvc` | NVC | Anh quyên góp cho tổ chức nào vậy ạ? | → `box_nguyen` |
| `box_nguyen` | Nguyên | Quỹ áo ấm cho các em vùng cao đó em. Ai góp bao nhiêu cũng quý. | → `request` |
| `watch_nvc` | NVC | Anh nói anh nghèo mà đeo đồng hồ xịn vậy anh? | → `watch_nguyen` |
| `watch_nvc_hung` | NVC | Anh nói anh nghèo mà đeo đồng hồ xịn vậy? Loại này cả trăm triệu đó anh. | → `watch_nguyen` |
| `watch_nguyen` | Nguyên | À... cái này người ta cho anh thôi. Chừng đó chưa đủ bằng chứng nói lên gì đâu nhé. | → `request` |
| `label_nvc` | NVC | Quỹ áo ấm mà nhãn lại dán đè lên tên quỹ xây trường là sao anh? | → `label_nguyen` |
| `label_nguyen` | Nguyên | Thì quỹ mới đổi tên thôi em. Chừng đó chưa đủ bằng chứng nói lên gì đâu nhé. | → `request` |
| `watch_final_nvc` | NVC | Anh nói anh nghèo mà đeo đồng hồ xịn vậy anh? | → `expose_nvc` |
| `watch_final_nvc_hung` | NVC | Anh nói anh nghèo mà đeo đồng hồ xịn vậy? Loại này cả trăm triệu đó anh. | → `expose_nvc` |
| `label_final_nvc` | NVC | Quỹ áo ấm mà nhãn lại dán đè lên tên quỹ xây trường là sao anh? | → `expose_nvc` |
| `expose_nvc` | NVC | Nghèo mà đeo đồng hồ xịn, quỹ áo ấm mà nhãn dán đè lên quỹ xây trường. Anh giải thích sao đây? | → `expose_nguyen_1` |
| `expose_nguyen_1` | Nguyên | Ơ... thì... cái đó... | → `expose_nguyen_2` |
| `expose_nguyen_2` | Nguyên | Thôi, tới ga anh xuống rồi. Em cứ ngồi đi. | → `expose_think` |
| `expose_think` | NVC (nghĩ) | (Đi nhanh thật. Mong là chưa ai kịp bỏ tiền vào cái hộp đó.) | (kết thúc) |

## 3. Bấm vào Nguyên khi không có lượt xin ghế  (`D2_NGUYEN.json`)

| ID | Người nói | Câu thoại | Lựa chọn → Đi tới |
|---|---|---|---|
| `start` | Nguyên | Em có muốn góp chút gì cho các em nhỏ không? Không bắt buộc đâu. | "Để em suy nghĩ đã." → `bye` |
| `bye` | Nguyên | Ừ, em cứ từ từ. | (kết thúc) |

## 4. Investigate (`NGUYEN.json`)

| Điểm soi | Dòng ghi chú (info) | Suy nghĩ khi soi |
|---|---|---|
| `NGUYEN_WATCH` | Đồng hồ hiệu, mặt vàng sáng loáng. | Đồng hồ hiệu đắt tiền. Nghèo mà đeo cái này à? |
| `NGUYEN_BOX_LABEL` | Nhãn hộp dán đè lên nhãn "Quỹ xây trường...", không có dấu đỏ. | Nhãn dán đè lên tên một quỹ khác, bên dưới ghi "Quỹ xây trường...". |
