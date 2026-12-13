# Ngày 3 · Gặp Gia Huy khi đi bộ và khi ngồi

Triển khai thay đổi này trong project Unity hiện tại. Đọc hướng dẫn repo, kiểm tra scene và flow trên nhánh đang làm, sửa game rồi chạy kiểm thử. Mục tiêu là để người chơi khám phá vụ ví theo nhiều thứ tự và hiểu vì sao Huy liên quan tới Bảo.

## 1. Một lượt xin ghế, hai cách chứng kiến

- Giữ Xuân và Bi mở ngày. Đến lượt Huy, nếu NVC đang ngồi và toa kín, ưu tiên luồng xin ghế hiện tại, gồm các lựa chọn, hiệu ứng ghế và Công đức đang có.
- Nếu NVC đi bộ, tự mở cảnh khi NVC bước vào toa 2. Dùng một chị hành khách nền đã ngồi ở nửa đầu toa để NVC thấy cả hai ngay khi vào. Nếu NVC đã ở toa 2 khi đến lượt Huy, mở cảnh khi NVC tới gần dãy ghế. Xem lời thoại và bốn lựa chọn ở phần dưới.
- Nếu NVC đang ngồi trong toa còn ghế trống, giữ cơ hội gặp Huy. Khi đi khám phá tới toa 2 vẫn thấy cảnh trên. Chốt cách gặp khi một cảnh thật sự diễn ra. Đừng tiêu lượt chỉ vì đã đặt NPC ngoài màn hình.
- Một Huy, một lượt xin, một lần thưởng cho cùng phát hiện. Xử lý cả trường hợp NVC đổi tư thế hoặc qua ga lúc trigger chờ. Kiểm tra đường vào cho người đứng dậy sớm, kể cả khi họ lỡ đoạn gia đình. Tránh để điều kiện hoàn thành lượt Xuân hoặc bộ đếm thời gian ngồi khóa nhánh đi bộ. Sau khi vụ ví kết thúc, hủy lượt Huy còn chờ.

### Thoại mở cảnh và lựa chọn ở toa 2

> **Gia Huy** — Chị cho em ngồi nhờ tới ga sau được không? Tay phải em đau, nắm tay vịn không nổi.  
> **Chị khách** — Chị cũng hơi chóng mặt. Em hỏi chỗ khác giùm chị nha.  
> **Gia Huy** *(quay sang NVC)* — Bạn nói giúp mình một tiếng được không?

| Lựa chọn | Thoại và diễn biến |
| --- | --- |
| **Đồng ý** | NVC hỏi “Chị cho bạn ấy ngồi tới ga sau được không ạ?” Chị đáp “Thôi được rồi, em ngồi đi. Cho chị vịn cái thanh kia chút.” Chị đứng dậy vịn thanh, Huy ngồi vào ghế của chị. |
| **Từ chối** | NVC nói “Thôi bạn, chị ấy cũng đang mệt. Bạn hỏi chỗ khác thử đi.” Chị vẫn ngồi. Huy liếc NVC rồi đi, dùng phản ứng từ chối hiện có. |
| **Hỏi thăm** | NVC hỏi “Bạn bị sao vậy?” Huy kể chuyện té xe, nói tay phải bị trầy như luồng cũ, rồi trở về menu. |
| **Investigate** | Mở phần soi Huy rồi trở về menu. **Băng gạc...** mở theo manh mối và cho +1 Công đức khi chỉ ra nói sai tay. **Hình xăm...** mở theo manh mối. Chọn lời quy chụp thì Huy phản bác, người xung quanh trách NVC và trừ 1 Công đức. Chỉ soi hình xăm chưa trừ điểm. Điều chỉnh câu “mình không nhường ghế” ở nhánh đi bộ cho đúng với việc NVC đang đứng. |

Khi Huy ngồi, chuyển đúng ghế của người được hỏi. Dùng chung trạng thái kết thúc lượt và thưởng giữa hai cách gặp.

## 2. Gặp Ân hoặc Bảo trước vẫn có nghĩa

- Trong lựa chọn “Khi nào” của Thiên Ân, gợi Huy qua ký ức của Ân. Thoại đề xuất “Lúc lên tàu mình còn lấy ví ra. Rồi có anh băng tay xin đi ngang, mình né qua cho ảnh. Hay rớt ở khúc đó ta?” Ân vẫn mô tả ví đen có hình mèo.
- Cho phép ghi nhận manh mối ví ở Thiên Bảo trước hoặc sau khi nghe mô tả. Chỉ mở đối chất khi đủ cả hai. Việc gặp hoặc vạch ra lời nói dối của Huy là tùy chọn. Giữ hành vi riêng của lựa chọn “Chúc may mắn” theo bản hiện tại trong thay đổi này.

## 3. Tân làm chứng, Chương xử lý

- Đặt Tân ở ghế ngoài cùng toa 2 sát chỗ giao toa 2–3. Đặt Bảo đứng gần lối nối, cách Tân khoảng một hàng ghế và trong tầm nhìn của Tân. Chiếc ví đã được Huy chuyền cho Bảo trước cảnh xin ghế. Tân thấy đúng đoạn chuyền ví và chỉ tham gia thoại khi NVC đang đối chất với Bảo.
- Lời đối chất đã sửa trong D3_THIEN_BAO.json. Bảo nói ví là của mình, Tân nhắc đã thấy anh băng tay đưa ví ở cửa nối toa. NVC đề nghị gọi người đang tìm ví qua xác nhận, rồi Bảo bỏ chạy. Dùng tiếp luồng Chương chặn Bảo và NVC trả ví cho Ân.
- Tách việc phát hiện Huy nói sai bên tay khỏi việc xác định ai chuyền ví. Điều kiện xử lý Huy là lời khai của Tân trong vụ ví. Nếu Huy còn ở đó, Tân chỉ mặt và Chương giữ cả hai. Nếu Huy đã đi hoặc chưa xuất hiện, cho Chương ghi nhận mô tả và nói sẽ nhờ người ở ga tìm. Đừng dựng cảnh bắt một NPC ngoài màn hình hoặc gọi đích danh Huy trong lời NVC khi người chơi chưa biết tên. Tân ở lại.
- Giải phóng đúng ghế Huy/Bảo đã chiếm khi họ rời đi. Giữ lời chào LC-07, hành động trả ví, thưởng hiện hành và chặn nhận lặp.

## 4. Điểm sửa và nghiệm thu

Đọc Day2SeatRequestFlow (SeatRequestSpec.Day3), LateBoardingFlow, StorySystemsHost, Day3ThiefFlow, DayRoster và scene BaoEvent_Test. Đối chiếu D3_GIA_HUY, D3_THIEN_AN, D3_THIEN_BAO, D3_CHUONG_CATCH. Ưu tiên điều chỉnh riêng cho Huy, dùng lại dữ liệu Investigate và cờ phát hiện hiện có. Đăng ký mọi thoại mới trong scene.

Mở rộng Day3MocTuiTests và chạy các bài hồi quy xin ghế. Kiểm trong Unity qua lối chơi bình thường:

1. NVC ngồi, toa kín → Huy xin chính NVC. Soi, nhường hoặc từ chối vẫn đúng. Đi sang toa 2 sau đó không có lượt thứ hai.
2. NVC đi suốt hoặc ngồi ở toa còn ghế rồi đứng dậy → vào toa 2 tự gặp Huy đang xin chị khách. Thử cả bốn lựa chọn, gồm soi rồi hỏi băng gạc hoặc quy chụp về hình xăm. Kiểm tra đúng điểm, đúng ghế, quyền điều khiển và menu mở lại sau Investigate.
3. Gặp Ân trước Huy, soi Bảo trước Ân, và hoàn tất vụ ví khi chưa gặp Huy. Với từng đường, thoại chỉ nhắc những gì nhân vật có thể biết.
4. Đối chất khi Huy đang ngồi, còn đứng, đã rời đi và chưa đến lượt. Kiểm chứng Tân lên tiếng đúng lúc, chỉ nói về cảnh chuyền ví, Tân ở lại tại ghế ngoài cùng, trả ví một lần và Huy không quay lại xin ghế sau đó.
5. Báo lại file thay đổi, test đã chạy và tình huống nào chưa kiểm được trong Editor.
