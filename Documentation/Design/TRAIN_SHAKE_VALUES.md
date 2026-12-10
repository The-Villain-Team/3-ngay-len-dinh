# Số liệu rung lắc màn hình trên tàu (DL-560)

> **Trạng thái:** PROPOSED: chờ user duyệt (OPEN_QUESTIONS ST-25). Cập nhật: 2026-12-10.
> **Code:** `Game/Assets/_Project/Scripts/Train/TrainCameraShake.cs` (hằng số ở đầu class). Muốn đổi số thì sửa ở đó và cập nhật file này.

## Quy đổi đơn vị

Khung nhìn camera cao **6,9 đơn vị** (`CameraConfig` orthographic size 3,45), bằng 1080 px trên màn hình Full HD.
→ **1 đơn vị ≈ 156 px** (ở 1080p).

## 1. Rung nhẹ liên tục (khi tàu chạy)

| Thông số | Tên trong code | Giá trị | Trên màn hình 1080p |
|---|---|---|---|
| Biên độ dọc | `VibrationY` | 0,006 đơn vị | tối đa ~0,9 px |
| Biên độ ngang | `VibrationX` | 0,003 đơn vị | tối đa ~0,5 px |
| Kiểu dao động | — | ngẫu nhiên mượt (Perlin noise) | ngang chậm, dọc nhanh hơn khoảng 2 lần |

> **Lưu ý:** dưới 1 px nên gần như không nhìn thấy. Đề xuất nếu muốn thấy rõ: tăng `VibrationY` lên ~0,02 đơn vị (~3 px).

## 2. Cú xóc thỉnh thoảng (qua mối nối ray)

| Thông số | Tên trong code | Giá trị | Trên màn hình 1080p |
|---|---|---|---|
| Khoảng cách giữa 2 cú xóc | `JoltMinGap` – `JoltMaxGap` | ngẫu nhiên 6–12 giây (chỉ tính lúc tàu chạy) | cú đầu tiên sau 3–6 giây |
| Độ mạnh mỗi cú | — | ngẫu nhiên 60–100 % | |
| Biên độ dọc | `JoltY` | 0,05 đơn vị | thực tế cao nhất ~4–6 px |
| Biên độ ngang | `JoltX` | 0,015 đơn vị | thực tế cao nhất ~1–2 px |
| Nhịp nảy | — | dọc 8 lần/giây, ngang 5 lần/giây | |
| Độ tắt dần | — | giảm theo hàm mũ, hằng số 0,15 giây | |
| Thời gian | `JoltSeconds` | 0,6 giây | gần như tắt hẳn sau ~0,45 giây |

## 3. Quy tắc chung

- Cả hai kiểu rung **nhân với tốc độ tàu** (`OutsideViewScroller.SpeedFactor`, từ 0 đến 1): tàu chạy thì rung đủ, tàu phanh thì yếu dần, **tàu dừng ở ga thì đứng yên**.
- Dùng thời gian game (scaled time): khi game tạm dừng (pause) thì không rung.
- **Chỉ khung cảnh trong game rung** (camera); hộp thoại và giao diện không rung.
- Chỉ là hiệu ứng hình ảnh: cộng thêm vào vị trí camera (`CameraRig.ShakeOffset`), không ảnh hưởng camera bám theo nhân vật hay gameplay.
- Bật suốt game, mọi ngày (`StorySystemsHost` tự gắn vào camera lúc bắt đầu cảnh).
