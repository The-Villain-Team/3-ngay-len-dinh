# Ngày 2 — Đối chiếu biên nhận của Nguyên

Kế hoạch giao Claude. Nội dung dưới đây cập nhật phần Investigate và vạch mặt Nguyên trong DAY2_PLAN §3.3. Các câu thoại là bản nháp để thử trong game.

**Mục tiêu** — Nguyên tuyên bố chuyển toàn bộ tiền góp cho nhóm mua áo ấm. Hai giấy tờ cho thấy cùng số 500 nhưng khác đơn vị, tạo một cú lật hài. Người chơi tự khoanh hai đơn vị rồi hỏi, và chính Nguyên thừa nhận đã giữ lại khoản chênh làm tiền công.

## Bảng triển khai

| Bước | Người chơi thấy và làm gì | Yêu cầu khi triển khai |
| --- | --- | --- |
| 1. Xin ghế | Lượt Nguyên vẫn nằm giữa Cô Hạnh và Cô Lan. Anh ôm hộp, xin ngồi một ga. Khi được hỏi tiền đi đâu, anh nói gửi hết cho nhóm và đưa kẹp giấy ra khoe đã bàn giao. | Dùng khung xin ghế hiện tại. Các lựa chọn là nhường, từ chối, hỏi về quyên góp và Investigate. |
| 2. Tìm giấy | Soi tem tổng kết và phiếu bàn giao trên kẹp giấy, theo thứ tự bất kỳ. | Thay hai điểm soi đồng hồ và nhãn cũ. Mỗi phát hiện dùng một lượt soi như hiện tại. Lưu giấy đã tìm qua lần đóng và mở lại Investigate trong cùng lượt xin ghế. |
| 3. Đối chiếu | Khi có cả hai giấy, hiện nút **Đối chiếu**. Hai giấy nằm cạnh nhau. Hướng dẫn là “Khoanh một chi tiết trên mỗi giấy tờ.” | Bấm vùng chữ để hiện vòng khoanh. Mỗi giấy giữ một lựa chọn, có thể đổi trước khi bấm **Xác nhận**. Đối chiếu, mở lại và thử lại không tốn lượt soi hay ga. Mở được cả khi giấy thứ hai dùng lượt soi cuối. |
| 4. Xác nhận | Cặp đúng là **tr** trong **500 tr** trên tem tổng kết và **k** trong **500 k** trên phiếu bàn giao, theo thứ tự bấm bất kỳ. Mã đợt chung cho thấy hai dòng nói về cùng một đợt quyên góp. | Số 500 và hậu tố là các vùng khoanh riêng. Chừa đủ vùng bấm quanh hậu tố mà không chồng lên số. Dùng cùng cỡ và nét chữ cho cả hai hậu tố. Nếu khoanh hai số 500, gợi ý “Số thì giống nhau… đọc hết dòng xem.” |
| 5. Chất vấn | Sau khi xác nhận đúng, quay lại khung xin ghế và mở câu **“Anh thu 500 triệu, sao bên nhóm chỉ nhận 500 nghìn?”** | Chỉ tìm đủ giấy, khoanh nhầm hoặc đóng bảng chưa mở câu chất vấn. |
| 6. Kết lượt | Chất vấn dẫn tới lời thừa nhận và nhánh rời đi. Nhường ghế dẫn tới đoạn Nguyên ngồi rồi mời cả dãy góp. Từ chối chạy nhánh hiện tại. | Kế hoạch dùng điểm hiện tại: chất vấn **+2** sau lời thừa nhận, nhường **−1**, từ chối **0**. Trao +2 đúng một lần. Cả ba nhánh đều cho Cô Lan tiếp tục theo điều kiện hiện tại. |

## Dữ liệu trên hai giấy

| Trường | Tem tổng kết | Phiếu bàn giao |
| --- | --- | --- |
| Mã đợt | 018 | 018 |
| Chương trình | Áo ấm | Áo ấm |
| Khoản tiền | Tổng đã nhận **500 tr** | Tổng nhóm đã nhận **500 k** |
| Ghi chú | Tổng kết đợt | Đã chốt đợt |

## Thoại mẫu

- **Xin ghế** — “Em ơi, cho anh ngồi nhờ một ga được không? Anh ôm cái hộp này từ sáng, mỏi tay quá.”
- **Khi hỏi về quyên góp** — “Anh gom tiền mua áo ấm. Mọi người góp bao nhiêu anh gửi hết cho nhóm. Đây, đợt trước có phiếu bàn giao nè.”
- **Người chơi chất vấn** — “Anh thu 500 triệu, sao bên nhóm chỉ nhận 500 nghìn?”
- **Nguyên thừa nhận** — “Thì anh chuyển năm trăm rồi. Phần còn lại anh giữ tiền công.”
- **Người chơi** — “ANH LẤY TIỀN CÔNG NỬA TỈ Á???”
- **Nếu đã nhường ghế** — “Cô chú ai muốn góp mua áo ấm thì gửi con nha. Mọi người góp bao nhiêu con gửi hết cho nhóm.”

## Chỗ nối trong game

- Cập nhật `Data/Investigate/NGUYEN.json` và vị trí điểm soi trên scene. Dựng bảng đối chiếu trong UI Investigate hiện tại bằng hai giấy trình bày dạng chữ trước khi làm art.
- Cập nhật `D2_NGUYEN_REQUEST.json`, `D2_NGUYEN.json` và `StoryFlags`. Điều kiện chất vấn dựa vào kết quả đối chiếu đúng. Đồng hồ và Anh Hưng thôi tham gia điều kiện này.
- Tái sử dụng `Day2SeatRequestFlow` cho chuyển ghế, mở lại thoại sau Investigate và nhánh rời đi. Kiểm tra việc đóng bảng hoặc mở lại Investigate không tự chốt lượt.
- Kiểm tra bản kế hoạch và bản thoại Nguyên cũ sau khi triển khai để cập nhật các mục liên quan đến hai điểm soi.

## Tiêu chí nghiệm thu

| Ca thử | Kết quả mong đợi |
| --- | --- |
| Soi một giấy, đóng, mở lại và soi giấy kia | Giấy đã tìm còn được ghi nhận. Đủ hai giấy mới hiện Đối chiếu. |
| Dùng lượt soi cuối cho giấy thứ hai | Bảng vẫn mở được. Khoanh lại và thử lại không trừ lượt soi hoặc ga. |
| Khoanh hai số 500, chọn một bên hoặc đóng bảng | Chưa mở chất vấn. Có thể tiếp tục đối chiếu khi quay lại. |
| Khoanh **tr** và **k** theo cả hai thứ tự | Xác nhận đúng và quay lại khung xin ghế với cùng một lựa chọn chất vấn. |
| Đối chiếu đúng, rồi nhường hoặc từ chối | Chạy kết quả của lựa chọn đó. Không nhận +2. |
| Chất vấn đến hết | Nguyên thừa nhận, +2 đúng một lần, nhánh rời đi hoàn tất. |
| Chơi tiếp từ cả ba kết quả | Cô Lan vẫn xuất hiện khi đủ điều kiện. Không kẹt ghế, thoại hay UI. |
