# CÔNG QUẢ EXPRESS — ART DIRECTION GUIDE

> Chuyển từ `ARTGUIDE.docx` (2026-11-26), giữ nguyên nội dung. **Đây là bản chính** (`.docx` đã xoá); là **chuẩn phong cách** của
> Frontend (DL-531). Ảnh tham chiếu "cảnh Ánh Dương đã duyệt" = `REF1.png`. Tóm tắt quy tắc cho Claude: `.claude/skills/fe-common/SKILL.md`.

**Version:** 1.0
**Visual Direction:** Soft Cel-Shaded 2D — Stylized Realistic
**Primary Reference:** Approved Ánh Dương in-game train scene

## Mục lục
1. [Art Direction Overview](#1-art-direction-overview) · 2. [Color Palette](#2-color-palette) ·
3. [Character Art Direction](#3-character-art-direction) · 4. [Environment Art Direction](#4-environment-art-direction) ·
5. [Lighting & Shading](#5-lighting--shading) · 6. [Props and Objects](#6-props-and-objects) · 7. [UI Art Direction](#7-ui-art-direction) ·
8. [Do & Don't](#8-do--dont) · 9. [Production Guidelines](#9-production-guidelines) · 10. [Master Style Statement](#10-master-style-statement)

---

## 1. ART DIRECTION OVERVIEW

### 1.1. Visual Identity

CÔNG QUẢ EXPRESS sử dụng phong cách đồ họa 2D side-view với tạo hình cách điệu, màu sắc bán tự nhiên và ánh sáng mềm.

Phong cách kết hợp:
- **Simplified 2D shapes:** hình khối đơn giản, dễ đọc.
- **Soft cel-shading:** mảng màu rõ ràng kết hợp bóng đổ mềm.
- **Stylized proportions:** tỷ lệ nhân vật được cách điệu nhẹ, không quá hoạt hình.
- **Atmospheric lighting:** ánh sáng môi trường tạo chiều sâu và cảm xúc.
- **Natural color saturation:** màu tươi sáng nhưng không quá rực hoặc neon.

### 1.2. Desired Mood

Trò chơi cần mang lại cảm giác:
- Tươi sáng, ấm áp và gần gũi.
- Nhẹ nhàng, có chút thơ mộng.
- Đời thường nhưng giàu cảm xúc.
- Dễ thương nhưng không trẻ con.
- Có chiều sâu thị giác nhưng không quá phức tạp.

Đây là một thế giới đời thường được thể hiện bằng hình ảnh có tính nghệ thuật, không phải một thế giới hoạt hình phóng đại.

### 1.3. Style Keywords

Soft Cel-Shading · Stylized 2D Side-View Game Art · Soft Ambient Lighting · Warm Sunlight · Cool Purple Shadows ·
Muted Vibrant Colors · Clean Shapes · Atmospheric Background

---

## 2. COLOR PALETTE

Bảng màu dưới đây là bộ màu khởi đầu được đề xuất từ hình ảnh tham chiếu. Các mã HEX là giá trị định hướng, không phải giới hạn
tuyệt đối cho mọi asset.

### 2.1. Primary Palette

| Color | HEX | Main Usage |
|---|---|---|
| Deep Indigo | `#2D346C` | Vùng tối, kết cấu, bóng đổ |
| Night Blue | `#343C74` | Khung cửa, chi tiết tối, UI |
| Soft Purple | `#6C5C94` | Bóng trung gian, ánh sáng tím |
| Sky Blue | `#548CDC` | Bầu trời, cảnh bên ngoài |
| Soft Blue | `#A9C3E8` | Áo, vật liệu sáng, chi tiết |
| Burgundy Red | `#9C3C5C` | Ghế tàu, điểm nhấn môi trường |
| Warm Cream | `#F8E2D2` | Trang phục, vật liệu sáng |
| Peach Skin | `#F5C0B1` | Màu da, ánh sáng ấm |
| Soft Rose | `#D77A91` | Điểm nhấn phụ |
| Warm Amber | `#F4BE8A` | Ánh nắng, vùng sáng ấm |
| Off-white | `#FFF1E6` | Highlight, ánh sáng và UI |

### 2.2. Color Usage Rules

**Warm vs Cool**

Game sử dụng sự tương phản giữa hai nhóm màu:
- **Warm colors:** vàng kem, cam đào, hồng nhạt. Dùng cho ánh sáng, da, trang phục và các vùng thân thiện.
- **Cool colors:** xanh lam, tím, indigo. Dùng cho bóng đổ, kết cấu môi trường và vùng tối.

Không sử dụng màu đen tuyệt đối để tạo bóng cho toàn bộ vật thể. Ưu tiên các sắc xanh đậm hoặc tím đậm.

**Saturation**
- Màu nền nên có độ bão hòa vừa phải.
- Màu nhân vật cần đủ nổi bật để dễ nhận diện.
- Các màu nhấn có thể rực hơn nhưng phải được sử dụng có kiểm soát.
- Không sử dụng neon hoặc màu quá chói cho những vật thể thông thường.

**Color Hierarchy**

Một asset hoặc cảnh nên có:
- **Base Color:** màu chính của vật thể.
- **Shadow Color:** màu bóng đổ, thiên về xanh hoặc tím.
- **Highlight Color:** màu sáng hơn, có thể hơi ngả vàng hoặc cam.

Không cần tạo quá nhiều cấp màu cho một vật thể đơn giản.

---

## 3. CHARACTER ART DIRECTION

### 3.1. Overall Design

Nhân vật phải có vẻ ngoài gần với con người thật nhưng được đơn giản hóa.

Đặc điểm:
- Tỷ lệ cơ thể tự nhiên có cách điệu nhẹ.
- Đầu không quá lớn.
- Khuôn mặt đơn giản, dễ nhận diện.
- Mắt và biểu cảm rõ ràng nhưng không phóng đại.
- Tóc được tạo thành những mảng lớn, không cần vẽ từng sợi.
- Trang phục có các nếp gấp đơn giản, đủ thể hiện chất liệu.

### 3.2. Character Silhouette

Mỗi NPC cần có silhouette dễ nhận diện.

Có thể sử dụng:
- Kiểu tóc khác nhau.
- Trang phục với màu sắc đặc trưng.
- Kính, túi xách, mũ hoặc phụ kiện.
- Dáng đứng và ngôn ngữ cơ thể riêng.

Không nên phụ thuộc hoàn toàn vào chi tiết khuôn mặt để phân biệt NPC, vì nhân vật có thể hiển thị ở kích thước nhỏ.

### 3.3. Character Shading

- Sử dụng mảng sáng và tối rõ ràng.
- Bóng đổ mềm, không quá sắc cạnh.
- Ánh sáng môi trường có thể ảnh hưởng nhẹ đến tóc, da và quần áo.
- Tránh viền đen dày xung quanh toàn bộ nhân vật.
- Có thể sử dụng đường viền tối cùng tông với vật thể khi cần tăng độ rõ.

### 3.4. Character Consistency

Tất cả NPC phải tuân theo cùng một hệ thống tỷ lệ và shading.

Một NPC không nên có độ chi tiết quá cao trong khi NPC khác lại đơn giản như hình vẽ biểu tượng.

Các thiết kế cần thống nhất:
- Tỷ lệ đầu và thân.
- Độ dày đường viền.
- Mức độ chi tiết khuôn mặt.
- Cách thể hiện tóc.
- Cách xử lý bóng đổ.

---

## 4. ENVIRONMENT ART DIRECTION

### 4.1. General Environment

Môi trường sử dụng hình khối 2D rõ ràng, hình dáng hơi bo tròn và hạn chế chi tiết thừa.

Đặc biệt với bối cảnh toa tàu:
- Ghế có form rõ ràng, màu sắc nổi bật.
- Cửa sổ lớn, tạo cảm giác thoáng.
- Khung cửa và thanh vịn sử dụng các màu xanh tím đậm.
- Sàn và tường có độ tương phản vừa đủ.
- Các vật thể phải dễ phân biệt với nhân vật.

### 4.2. Layering

Môi trường nên được chia thành các lớp thị giác:
- **Background:** cảnh vật ngoài cửa sổ, nhà cửa, cây cối, bầu trời.
- **Midground:** cửa sổ, cửa tàu, ghế, nhân vật và các đạo cụ.
- **Foreground:** thanh vịn, vật thể gần camera hoặc những chi tiết tạo chiều sâu.

Không để các lớp chồng lên nhau làm mất khả năng đọc gameplay.

### 4.3. Modular Design

Các thành phần môi trường nên được thiết kế theo hướng modular để dễ tái sử dụng.

Ví dụ:
- Window Module.
- Train Door Module.
- Seat Module.
- Floor Module.
- Wall Module.
- Hanging Handle Module.

Có thể kết hợp các module để tạo ra nhiều khu vực hoặc toa tàu khác nhau mà không phải thiết kế lại tất cả từ đầu.

---

## 5. LIGHTING & SHADING

Đây là một trong những yếu tố quan trọng nhất của phong cách đã chọn.

### 5.1. Lighting Direction

Ánh sáng nên có cảm giác tự nhiên, chủ yếu đến từ cửa sổ hoặc nguồn sáng môi trường.

Ưu tiên:
- Warm sunlight.
- Soft directional shadows.
- Subtle ambient lighting.
- Cool-toned shadows.
- Gentle light falloff.

### 5.2. Shadow Treatment

Bóng đổ cần có hình dạng dễ đọc nhưng không quá cứng.
- Bóng chính có thể là mảng màu xanh tím.
- Vùng sáng có thể ngả vàng hoặc cam nhẹ.
- Không sử dụng shadow đen đặc một cách tùy tiện.
- Tránh đổ quá nhiều lớp bóng khiến hình ảnh bẩn hoặc khó đọc.

### 5.3. Bloom and Atmosphere

Có thể sử dụng:
- Bloom nhẹ tại vùng ánh sáng mạnh.
- Soft glow cho ánh nắng.
- Background blur nhẹ để tạo chiều sâu.
- Atmospheric color grading.

Không lạm dụng bloom, blur hoặc hiệu ứng phát sáng. Nhân vật và các vật thể tương tác vẫn phải rõ nét.

---

## 6. PROPS AND OBJECTS

Các vật thể nhỏ cần cùng ngôn ngữ thiết kế với môi trường.

Ví dụ:
- Điện thoại.
- Túi xách.
- Bó hoa.
- Hộp quà.
- Vali.
- Sách.
- Đồ ăn.
- Các vật dụng NPC mang theo.

Quy tắc:
- Dễ nhận diện ở kích thước nhỏ.
- Hạn chế chi tiết trang trí không cần thiết.
- Màu sắc phù hợp với palette tổng thể.
- Có base color và shadow rõ ràng.
- Không sử dụng texture ảnh chụp hoặc chất liệu photorealistic.

---

## 7. UI ART DIRECTION

UI phải hòa hợp với thế giới trong game, không nên mang phong cách hoàn toàn khác biệt.

**Visual Rules**
- Ưu tiên panel bo góc.
- Sử dụng navy hoặc indigo làm nền cho các thành phần UI cần độ tương phản cao.
- Text màu trắng ngà.
- Icon đơn giản, dễ đọc.
- Có thể dùng nền bán trong suốt.
- Highlight màu sáng vừa phải.

**Interaction Prompt**

Các prompt tương tác như "Nói chuyện", "Ngồi xuống", "Điều tra" cần:
- Dễ nhìn.
- Không che khuất nhân vật.
- Có điểm nhấn rõ ràng.
- Cùng kiểu chữ và cách bo góc.

Không nên để UI quá rực rỡ hoặc có quá nhiều hiệu ứng trang trí.

---

## 8. DO & DON'T

**DO**
- Sử dụng màu tươi sáng nhưng được kiểm soát độ bão hòa.
- Kết hợp bóng xanh tím với ánh sáng vàng ấm.
- Ưu tiên silhouette rõ ràng.
- Dùng hình khối đơn giản.
- Giữ tỷ lệ nhân vật nhất quán.
- Dùng ánh sáng mềm để tăng chiều sâu.
- Tạo asset theo hướng modular và có thể tái sử dụng.
- Kiểm tra asset ở đúng kích thước hiển thị trong game.

**DON'T**
- Không dùng màu neon cho toàn bộ môi trường.
- Không làm nhân vật chibi hoặc cartoon quá mức.
- Không sử dụng viền đen dày cho mọi vật thể.
- Không lạm dụng gradient trên từng chi tiết.
- Không sử dụng texture photorealistic.
- Không thêm quá nhiều chi tiết nhỏ khiến hình ảnh rối.
- Không để mỗi NPC có một phong cách vẽ khác nhau.
- Không hy sinh khả năng đọc gameplay chỉ để làm hình ảnh đẹp hơn.

---

## 9. PRODUCTION GUIDELINES

Team cần ưu tiên tính nhất quán và khả năng sản xuất hơn độ phức tạp của từng asset.

Thứ tự triển khai đề xuất:
1. Hoàn thiện một nhân vật mẫu.
2. Hoàn thiện một cụm ghế và cửa sổ mẫu.
3. Đưa vào Unity để kiểm tra trong gameplay.
4. Chỉnh sửa palette, tỷ lệ và shading nếu cần.
5. Chốt Visual Standard.
6. Nhân rộng cho NPC và environment còn lại.
7. Thêm animation và các hiệu ứng polish.

Không cần hoàn thiện toàn bộ asset trước khi thử nghiệm trong Unity.

Một asset chỉ được xem là đạt khi nó:
- Đúng phong cách tổng thể.
- Hiển thị tốt ở kích thước thực tế.
- Không gây khó khăn cho việc đọc gameplay.
- Có thể tích hợp vào hệ thống hiện tại mà không phá vỡ cấu trúc gameplay.

---

## 10. MASTER STYLE STATEMENT

Câu mô tả ngắn gọn dùng làm chuẩn khi thiết kế hoặc tạo asset:

> "Create a polished 2D side-view game environment with soft cel-shaded rendering, stylized but naturally proportioned characters,
> clean rounded shapes, moderately saturated colors, warm sunlight, cool blue-purple shadows, gentle atmospheric lighting, and a calm,
> welcoming everyday-life atmosphere. Keep the visuals readable, cohesive, and visually rich without becoming overly cartoonish,
> photorealistic, or excessively detailed."

**Art Direction Principle:**

> "Simple shapes, warm atmosphere, natural colors, and expressive characters."

Đây là chuẩn hình ảnh định hướng cho CÔNG QUẢ EXPRESS. Mọi asset mới cần tham chiếu theo tài liệu này và hình ảnh gameplay Ánh Dương
đã được duyệt.
