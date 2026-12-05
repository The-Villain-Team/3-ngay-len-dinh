# Template đầu vào: Cảnh ngoài cửa sổ (phong cảnh, thành phố, sân ga, giờ trong ngày)

> **Dùng khi:** vẽ cảnh nhìn thấy qua cửa sổ tàu (một đoạn đường, một ga, một giờ trong ngày).
> **Cách điền:** tả bằng lời thường, theo cảm nhận — như kể lại điều bạn thấy khi nhìn ra cửa sổ. Độ rộng, độ phân giải, cách ghép: Claude lo.
> Ô trống → Claude bám ảnh REF hoặc GDD, hoặc hỏi lại. **Cảnh ga không có mô tả → Claude sẽ dừng và hỏi.** Ô có **(*)** là cần thiết. Bản đầu 2026-12-03.

## A. Cảnh nào
- **(*) Cảnh gì** (đoạn đường qua sông, khu phố, ngoại ô, sân ga X…):
- Thuộc ga / đoạn nào trong hành trình (nếu biết):
- **(*) Giờ trong ngày** (sáng sớm, trưa, chiều, hoàng hôn, đêm) và thời tiết (nắng, mây, mưa…):

## B. Cảm giác
- Nhìn ra cửa sổ thấy thế nào? (bình yên, nhộn nhịp, mênh mông, ngột ngạt, hoài niệm…):
- Tông màu (ấm, mát, tươi, nhạt, vàng chiều…):
- Mức chi tiết: đơn giản nhẹ nhàng hay nhiều thứ để ngắm?

## C. Thấy gì (xa → gần)
- Trời (mây, chim, máy bay…):
- Xa (núi, toà nhà cao, đường chân trời…):
- Giữa (sông, cầu, nhà, cây…):
- Gần (hàng rào, cột điện, sân ga…):
- Có người / xe cộ không? (mặc định: không người):

## D. Cảnh này khác cảnh đã duyệt thế nào (nếu là cảnh thứ hai trở đi)
- Giữ gì, đổi gì (ví dụ "cùng cảnh nhưng hoàng hôn"):

## E. Không muốn
-

## F. Ảnh bạn có (tùy chọn)
- Ảnh chụp thật / tham khảo + điều bạn thích:

---
## Dành cho Claude (user không cần điền)
- **Dùng vào:** prompt theo M3 (`BACKGROUND_STYLE.md` §2.0): C → dòng bố cục trên/giữa/dưới; B → màu tả bằng lời + độ chi tiết (vẫn giữ rào "not more detailed"); A giờ/thời tiết → ánh sáng và màu trời (giờ khác ngày: đổi trời và màu, giữ cấu trúc — §2.0 bước 6, chưa thử; Q4 chưa chốt → hỏi user nếu khác ban ngày); D → đính panorama đã duyệt làm ảnh 2; E → dòng cấm.
- **Claude tự lo:** vật dài nằm ngang, hai mép giống nhau, không người/chữ/biển, dải cửa sổ, độ phân giải (báo user nếu phải phóng to), tách lớp parallax (chỉ khi chốt Q2).
- Ga có tên / chi tiết nhận diện mà template + GDD không có → hỏi user, không bịa (Q5).
