# Prompt, đánh giá, sửa, hậu kỳ (dùng chung mọi `fe-*`)

> Workflow và phân vai: `Documentation/Design/FRONTEND_GUIDE.md` §1.1 (ai làm loại nào) và §4 (9 bước), DL-539.
> File này là **cách làm** từng bước Claude phụ trách: soạn gói prompt (bước 2), đánh giá (bước 4), prompt sửa, hậu kỳ (bước 6), ghi nhận (bước 9).
> **Chuẩn so sánh:** `PROMPT_EXAMPLES.md` (3 prompt đã cho kết quả đúng vibe `REF.png`: nhân vật, cận cảnh đồ vật, cảnh nền). Cập nhật 2026-12-03 theo
> các mẫu đó (DL-540). Mẫu nào **chưa thử** thì ghi rõ "chưa thử"; sau lần thử đầu sửa lại theo kết quả.
> Skill riêng (`fe-world-art`, `fe-ui`…) thêm phần đặc thù của loại mình (nội dung prompt, tiêu chí riêng, cách gắn).

## Mục lục
0. Công thức (đọc trước) · 1. Gói prompt · 2. Khối dùng lại (phong cách, định dạng, ánh sáng, cấm) · 3. Ảnh tham chiếu ·
4. Đánh giá · 5. Prompt sửa · 6. Hậu kỳ · 7. Lưu file và ghi nhận · 8. Sổ bẫy ChatGPT

---

## 0. Công thức (rút từ `PROMPT_EXAMPLES.md`)

**Mười hai nguyên tắc** (mỗi prompt phải có **đủ cả mười hai**; thứ tự trong các mẫu có xê dịch, ví dụ M1 đặt TASK sau dòng ánh sáng/cấm):
1. **Vai trò từng ảnh đính kèm**, câu đầu tiên: "Attached image 1 is …, image 2 is …". Phong cách đi **bằng ảnh**, không bằng đoạn văn tả phong cách.
2. **Nhiệm vụ một câu + dùng vào đâu** ("for an investigate screen in a 2D game", "a character reference sheet").
3. **"EXACTLY the same style as image N … copy as closely as possible"** + **danh sách thuộc tính nhìn thấy được** của phong cách đó (§2.1), bằng từ cụ thể
   (*tiny mitten hands, no nose, no mouth, thin soft outline slightly darker than the local color*). Không dùng tính từ chung ("cute", "cozy", "warm vibe").
4. **Rào hai phía** cho chỗ ChatGPT hay trôi: "NOT more realistic, NOT more detailed", "NOT a child, NOT chibi-er than them".
5. **Tách phong cách khỏi nội dung** khi ảnh tham chiếu có nội dung khác: "Do not copy their faces, hair, clothes or colors, only the drawing style".
6. **Thẻ nội dung** (lấy từ dữ liệu game): loại vật cụ thể, màu **tên + HEX** (chỉ cho màu nội dung), bên **trái/phải**, độ nổi của chi tiết điều tra,
   "No other accessories". Thẻ nhân vật có tên + "keep this design exactly the same in every image".
7. **Bố cục + định dạng giao** (§2.2): khung hình, nền, số lần vẽ, góc nhìn, cùng thang, không chồng nhau, tràn khung hay có lề.
8. **Ánh sáng trung tính** (§2.3, một dòng).
9. **Cấm**: chữ/số/logo; thứ có trong ảnh tham chiếu mà không được vẽ; nhãn, mũi tên, ô màu (§2.4).
10. **Câu ưu tiên** ở cuối khi có điều quan trọng nhất ("match image 2's body proportions first").
11. **Khối "MANDATORY RULES"** đặt ngay trước thẻ nội dung (§2.5): quy tắc đánh số R1…Rn ra lệnh cứng — vẽ ĐÚNG và ĐỦ thẻ, không thêm, không thiếu, **không đoán**;
    chặn từng lỗi đã gặp (§8); đồng bộ giữa các góc/khung; chi tiết bị che thật thì phải che; mỗi mảng màu là một nền phẳng đều. (user 2026-12-03, Báo vòng 3–5, M4)
12. **Câu tự kiểm tra** ngay trước câu ưu tiên: `Before you finish, check each point and fix the image if any fails: (a) … (b) …` — mỗi mục là một lỗi đã từng gặp ở loại asset đó.

**Viết để ChatGPT không phải đoán** (user 2026-12-03, bảng Báo vòng 2–5; mỗi dòng dưới đây là một lần ChatGPT tự đoán sai):
- Mô tả **mọi** thứ cần có bằng: hình khối cụ thể · vị trí · **hướng** · **bên TRÁI/PHẢI** · cỡ **so với thứ có sẵn trong ảnh tham chiếu** ("slightly smaller than the seated boy's eyes"). Không dùng từ mơ hồ cho hướng/hình:
  "taller than wide" làm màn hình vòng đeo tay bị dựng dọc theo cánh tay; phải viết "its long side runs HORIZONTALLY across the wrist" (GB13).
- **Mỗi lỗi đã từng gặp → thêm một câu phủ định đúng chỗ đó** ("NO eyebrows … no strand of hair over the forehead"). ChatGPT điền chỗ trống bằng mặc định của nó (tóc mái rủ → thành chân mày, GB14).
- **Ảnh đính kèm là vật thật/ảnh chụp** (vd. vòng đeo tay): nói trong câu đầu rằng chỉ lấy **kiểu dáng** ("used ONLY as the shape reference"); bắt vẽ lại theo phong cách ảnh 2 và nhỏ lại; **không chép chữ, số, icon, bóng, độ loá**;
  nếu ảnh chụp ở hướng khác hướng cần vẽ (ảnh dựng đứng) thì nói rõ cách xoay.
- **Nhiều góc nhìn trong một ảnh:** viết riêng từng góc thấy gì và phải che gì (§2.2-A, "VIEW VISIBILITY").
- **Vòng sau kế thừa vòng trước:** giữ nguyên văn mọi thứ không liên quan, **chỉ thêm** (một quy tắc Rn mới + một dòng mô tả + một mục tự kiểm tra) và ghi "Tóm tắt (vòng n)" ở đầu file prompt.
  Không viết lại cả prompt: prompt đang giữ được phong cách REF là tài sản. Quy tắc mới nhắc rõ "change ONLY … do not change anything else".

**Điều không làm:** không dán khối phong cách chung từ ARTGUIDE (bảng 11 màu, "welcoming atmosphere"); không nhắc Unity/sprite; không giải thích cốt truyện.
Khi ARTGUIDE (chữ) và `REF.png` (ảnh) khác nhau, prompt theo **REF** (DL-540; ví dụ tỉ lệ đầu, mặt không mũi/miệng — `fe-common` mục Phong cách).

---

## 1. Gói prompt (bước 2)

**Đầu vào:** template user đã điền (`fe-experiment\work\<asset>\INPUT.md` hoặc trả lời trong chat; mục lục template và quy tắc: `fe-common/SKILL.md`
mục "Đầu vào từ user"). Chưa có → hỏi user trước, chưa soạn.

Lưu thành file `fe-experiment\work\<asset>\PROMPT_<nn>.md` (ngoài repo; `<nn>` = số vòng, `01` là lần đầu), rồi báo user đường dẫn.

```markdown
# <Tên asset theo FRONTEND_GUIDE §3> — vòng <nn>

## Tóm tắt (tiếng Việt, 2–3 dòng)
Đang xin ChatGPT vẽ gì, để làm gì trong game; dựa trên mẫu M<n> của PROMPT_EXAMPLES.

## Từ template → prompt (tiếng Việt, ngắn)
| Ý user (template) | Claude hiểu / đưa vào prompt thành | Nguồn khác bổ sung (GDD, JSON, REF) |
|---|---|---|
| "áo cam đất, hơi cũ" | `Warm Amber #F4BE8A tee, slightly faded` | — |
Ô bỏ trống đã lấy từ đâu; điểm còn hỏi user (nếu có).

## Ảnh cần đính kèm (đúng thứ tự)
1. `<đường dẫn đầy đủ>` — vai trò (phong cách chung / ảnh cắt chủ thể cùng loại / thiết kế đã duyệt)
2. ...

## Prompt (copy nguyên khối dưới đây vào ChatGPT)
<prompt theo công thức §0>

## Tiêu chí đạt (Claude sẽ kiểm ở bước 4)
- lấy từ §4 + tiêu chí riêng của skill loại

## Sau khi vẽ
Tải PNG về `fe-experiment\work\<asset>\` đặt tên `GPT_<nn>.png` (nhiều ảnh: `GPT_<nn>a.png`, `GPT_<nn>b.png`).
```

Quy tắc soạn:
1. **Bắt đầu từ mẫu cùng loại** trong `PROMPT_EXAMPLES.md` (M1 nhân vật, M2 cận cảnh, M3 cảnh nền); giữ cấu trúc và các câu then chốt, chỉ thay nội dung.
   Loại chưa có mẫu: dựng theo §0 + khối §2 ghi "chưa thử".
2. **Prompt tiếng Anh**, mỗi ý một dòng, gạch đầu dòng cho danh sách. Tả **thứ nhìn thấy được** (hình, màu, chất liệu, dáng).
3. **Nội dung lấy từ template user điền + dữ liệu game** (GDD, `Documentation/Design/CHARACTERDOCS.docx`, JSON thoại/điều tra, `NpcIds.cs`, prefab). Không bịa; thiếu thì hỏi user **trước** khi soạn.
4. Một prompt = **một sản phẩm giao**. Những thứ phải giống nhau (các góc nhìn của một nhân vật, các khung hình, hai băng ghế) xin **trong cùng một ảnh** (GB3).
5. Màu: HEX + tên màu cho **màu nội dung**; màu không có trong bảng thì tả bằng lời cụ thể ("muted dusty rose").
6. User chê một chi tiết → sửa bằng cách thêm quy tắc/mô tả đúng chỗ đó, không đụng phần còn lại (xem "Viết để ChatGPT không phải đoán", §0). Mỗi vòng là một file `PROMPT_<nn>.md` mới, không ghi đè vòng cũ.

## 2. Khối dùng lại

### 2.1 Thuộc tính phong cách theo nhóm (dùng ở nguyên tắc 3)

Đọc từ `REF.png` và từ kết quả các mẫu. Chọn nhóm của asset; chép danh sách vào prompt sau câu "Copy … as closely as possible:".

**Nhân vật** (đã thử, M1):
```text
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
```
Rào: `an adult/teen/child (theo hồ sơ), drawn at the same scale and with the same body template as <nhân vật mẫu>, NOT taller and more realistic, NOT chibi-er than them.`
Trẻ em / người già: đổi câu rào cho đúng độ tuổi, vẫn "same drawing style"; chưa thử → ghi chú khi đánh giá.
**Tuổi:** không chỉ ghi số tuổi. Thêm khối `AGE LOOK` (mặt, mắt, cổ, vai, thân/chân, trang phục) theo bảng tuổi `fe-world-art/CHARACTER_STYLE.md` §2A.6 và quy tắc `R-AGE` (§2.5); mốc so sánh là nhân vật có sẵn trong ảnh 2 ("clearly older than the seated boy").

**Đồ vật cận cảnh** (đã thử, M2):
```text
Keep the same drawing style as image 1: soft cel-shaded, clean rounded shapes, soft edges, thin inner lines slightly darker than the local color,
no thick black outlines. Not photorealistic and not 3D.
Slightly more detail than the full-body sprite is allowed (<liệt kê 2–3 chi tiết cụ thể>), but still the simple shapes and flat colors of image 2.
Do not make it realistic.
```

**Cảnh ngoài / phong cảnh** (đã thử, M3):
```text
- the same soft painterly cel-shaded look and brush feel, the same soft edges
- the same colors and color mood (<tả từng thành phần bằng lời, đọc từ REF>)
- the same atmospheric depth: far things pale and low contrast, near things a bit stronger
- the same level of detail and simplicity. Not more detailed, not more realistic.
```

**Môi trường trong toa: tường, cửa sổ, cửa, ghế, cột, tay nắm** (**chưa thử**, suy từ M3 + quan sát REF):
```text
Look ONLY at the <thành phần> in the attached image. Draw it copying exactly how it is drawn there:
- the same soft painterly cel-shaded look, clean rounded shapes, soft edges, gentle soft gradients inside large color areas
- the same colors and color mood (<tả bằng lời, ví dụ: soft lavender-periwinkle walls, deep indigo-violet rounded window frames,
  coral-red seat cushions with warm beige headrest pads, pale lavender-grey poles>)
- thin inner lines slightly darker than the local color, no thick black outlines
- the same level of detail and simplicity. Not more detailed, not more realistic, no photo textures.
```
Ghi chú: nhân vật **phẳng hơn** môi trường (nhân vật "flat soft cel-shading"; môi trường/cảnh nền "soft painterly", có gradient mềm trong mảng lớn) — giữ khác biệt này như REF.

### 2.2 Bố cục + định dạng giao (chọn một)

**A. Bảng thiết kế nhân vật** (đã thử, M1) — bước đầu cho mọi nhân vật mới; khoá thiết kế, chưa phải sprite game:
```text
TASK: A character reference sheet of <tên> on a plain flat light-grey background, landscape 3:2. Show the SAME character three times,
full body, same scale, side by side, not overlapping, standing relaxed with both arms hanging at their sides:
1) three-quarter view facing the viewer's <LEFT/RIGHT> (<chi tiết điều tra> visible),
2) pure side view facing the viewer's <LEFT/RIGHT>,
3) front view.
Identical hair, outfit and accessories in all three. No props, labels, arrows or swatches.
```
**Đồng bộ + thực tế (bắt buộc, user 2026-12-03, M4):** thêm vào bảng thiết kế: (1) quy tắc **SYNC**: ba góc là *một người xoay*, cùng chiều cao, cùng đường chân, cùng độ cao từng chi tiết
(đỉnh mũ/băng đô, mắt, vai, gấu áo, gấu quần, cổ tay, đế giày); (2) quy tắc **PHYSICAL REALISM**: chi tiết bị che thật ở góc đó thì **phải che**, không vẽ ra cho đủ; chi tiết quay đi chỉ thấy ở mép thật của nó;
(3) danh sách **`VIEW VISIBILITY`** từng góc: thấy gì, phải che gì (khung: `CHARACTER_STYLE.md` §2A.7). Ngoại lệ có chủ đích phải ghi thành quy tắc riêng (vd. tay ở xa lộ ra ở góc 3/4, M4 R8).
Hướng mặt: chọn sao cho **chi tiết điều tra nằm ở phía gần người xem** (chi tiết ở bên TRÁI nhân vật → quay về TRÁI người xem). Chi tiết ở cả hai bên → hỏi user.

**A2. Sprite trong game: một dáng** (**chưa thử**) — sau khi bảng thiết kế đã duyệt; đính bảng thiết kế làm ảnh 2:
```text
TASK: The same character as in image 2, exactly the same design, colors and proportions, drawn ONCE, full body, <dáng: standing relaxed /
sitting on a bench seen from the side>, <góc nhìn: three-quarter view facing the viewer's LEFT>, on a plain flat light-grey background,
portrait 2:3, with empty margin on all sides. Nothing cut off. No floor, no bench (draw only the character), no props, labels or swatches.
```
Góc nhìn dùng trong game: **3/4 như cô gái REF** (PROVISIONAL, user 2026-12-03, DL-541; chỉnh khi làm sprite thật). Dáng ngồi: tham khảo cậu trai ngồi trong REF.

**B. Mô-đun toa / ghế / tiền cảnh** (**chưa thử**):
```text
TASK: One <mô-đun>, flat straight-on side view (no perspective, no vanishing point), about <tỉ lệ rộng:cao>, centered on a plain flat
light-grey background with empty margin on all sides. <Window openings / glass: plain flat light-grey, nothing visible through them.>
Draw only this piece: no people, no other furniture, no scenery.
```
Mô-đun phải ghép lặp (tường, sàn, trần): thêm `The left and right edges must match so the piece can repeat side by side.` (Claude vẫn làm mép liền ở hậu kỳ.)

**C. Cảnh nền panorama** (đã thử, M3):
```text
Composition (landscape 3:2):
- Top: <…>  - Middle band: <…>, running perfectly HORIZONTAL across the ENTIRE width at one constant height (no slope, no curve).
- Bottom: <…>
- The left and right edges should look similar so the image can be cropped anywhere horizontally.
```

**D. Ảnh cận cảnh vuông** (đã thử, M2):
```text
Composition:
- The <vật> is centered and large in the frame. <phần cơ thể/quần áo xung quanh> visible.
- Background: a soft, slightly blurred continuation of <cơ thể/quần áo> in the same palette, calm and uncluttered. No objects, no floor, no room.
- Full-bleed square image, no border, no frame, no rounded corners.
```

**E. Ảnh tham chiếu (concept cảnh, mockup UI, concept ánh sáng)** — không gắn vào game (**chưa thử**):
```text
TASK: A full 16:9 game screenshot mockup in exactly the style of image 1. This is a reference image only.
UI text may be placeholder blocks instead of real words.
```

### 2.3 Ánh sáng (đã thử ở cả ba mẫu)

Ánh sáng có hướng sẽ do Unity làm (hướng user nghiêng tới, chưa chốt, FRONTEND_GUIDE §7). Dùng nguyên câu của mẫu:
- Nhân vật, đồ vật, mô-đun: `Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.`
  Đồ vật kim loại/kính: thêm `no reflection or glare on the <glass/metal>`.
- Cảnh nền: `Soft, even daylight, no strong sun, no lens flare, no light rays, no glare.`
- Ảnh tham chiếu (2.2-E): được có ánh sáng đầy đủ như REF (làm "đích" cho Unity).

Hệ quả cần biết: asset ra **phẳng hơn REF** (REF có nắng chéo ấm và bóng tím). Đó là đúng ý: vibe ánh sáng sẽ do `fe-lighting-fx` thêm lại; khi đánh giá
**không** chê asset vì "thiếu nắng như REF".

### 2.4 Cấm (luôn có)

- `No text, letters, numbers or logos anywhere.` (đồng hồ, bảng hiệu, thẻ: thêm `brand names`, `signs, billboards`).
- Thứ có trong ảnh tham chiếu mà không được vẽ: liệt kê rõ ("Do NOT draw the train, window frames, seats, poles, characters, UI or any reflections").
- Bảng thiết kế: `No props, labels, arrows or swatches.`
- Nhân vật: `No other accessories.` Cảnh nền: `No people.`
- Nhân vật (mặt): `NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO lines above the eyes` (trừ khi thẻ ghi); tóc mái không được rủ trước trán/mắt (lọn đè trán bị đọc thành chân mày, GB14).

### 2.5 Khối "MANDATORY RULES" (nhân vật; đã thử, M4)

Đặt ngay sau khối rào phong cách, trước thẻ nhân vật. Chép nguyên văn từ M4 (`PROMPT_EXAMPLES.md`) rồi sửa chỗ riêng của nhân vật. Khung (R1–R11):
- **R1** vẽ ĐÚNG các món trong thẻ, đúng màu, đúng bên; không thừa không thiếu (trừ chi tiết bị che tự nhiên, R11). **R2** mặt chỉ có <thứ thẻ ghi>; cấm chân mày/mi/mũi/miệng/má hồng/nét trên mắt. **R3** tóc không rủ trước băng đô/trán/mắt.
- **R4** quy tắc hướng của phụ kiện nếu có (vd. "wherever the screen is visible it is HORIZONTAL"). **R5** mỗi mảng màu là MỘT nền phẳng đều: không loang, không đốm, không điểm sáng, không cháy sáng, không gradient trong quần áo/da/tóc.
- **R6** các góc là cùng một nhân vật. **R7** không chữ/số/logo/biểu tượng/icon. **R8** (chỉ khi cần) một chi tiết phải lộ rõ + "this changes ONLY the visibility … do not redesign … do not change anything else".
- **R9 (AGE)** đọc ra đúng tuổi, chỉ bằng tỉ lệ/hình khối trong khối `AGE LOOK`; cấm nếp nhăn/râu/giải phẫu thật. **R10 (SYNC)** và **R11 (PHYSICAL REALISM)**: như §2.2-A.
- **R12 (SYNC CHECKLIST, user 2026-12-03, Quân vòng 3 đạt)** bảng liệt kê TỪNG món có chi tiết nhỏ và nói rõ nó trông thế nào ở từng góc (ví dụ đồng hồ: luôn 2 kim, góc nghiêng là elip nhưng vẫn có kim; mắt: chính diện đối xứng qua đường giữa mặt, 3/4 dịch về phía mặt quay, mắt xa hẹp hơn), rồi thêm câu tự kiểm tra "(k) mọi mục R12 đúng". Dùng khi nhân vật có phụ kiện nhỏ hoặc mũ/tóc/bụng nổi hình. Mẫu: `Quân` ở `ArtSource/WorldArt/Characters/NPC_QUAN_Sheet.prompt.md`.
Thứ tự số không quan trọng, nhưng mỗi quy tắc nên nằm riêng một dòng, bắt đầu bằng mã Rn để các vòng sau thêm/tham chiếu được.

## 3. Ảnh tham chiếu đính kèm

- **Mỗi ảnh một vai trò**, nói ở câu đầu prompt. Tối đa 2–3 ảnh.
- **Ảnh 1 = `REF.png`** (vibe chung) — gần như luôn có. Repo: `ArtSource/_Reference/REF.png` (giống hệt `chatgpt\REF.png`; tài liệu cũ gọi `REF1.png`).
- **Ảnh 2 = ảnh cắt chủ thể cùng loại** từ REF (nhân vật → `Character_REF.png`), hoặc **thiết kế đã duyệt** của chính chủ thể (bảng thiết kế nhân vật cho dáng mới, cận cảnh).
  Ảnh cắt: Claude tự cắt từ REF (PowerShell/System.Drawing), phóng to cho chủ thể chiếm phần lớn khung. Bản nháp ở `fe-experiment\work\<asset>\`;
  ảnh cắt đã dùng trong prompt đạt → `ArtSource/_Reference/WorldArt/` (dòng dưới).
- **Ảnh 3 (tuỳ chọn) = ảnh vật thật cần đúng kiểu dáng** (vd. vòng đeo tay, M4): câu đầu prompt nói "used ONLY as the shape reference"; xem "Viết để ChatGPT không phải đoán" (§0).
- **Chuỗi tham chiếu:** REF → bảng thiết kế nhân vật đã duyệt → sprite các dáng, ảnh cận cảnh đồ vật của nhân vật đó. Không bỏ qua mắt xích đã duyệt.
- Ảnh tham chiếu trong repo (DL-541): `ArtSource/_Reference/REF.png`; ảnh cắt từ REF để ở **`ArtSource/_Reference/WorldArt/`** (hiện có `Character_REF.png`:
  2 nhân vật cắt từ REF, nền tối). Ảnh cắt mới (toa, ghế…) đã dùng trong prompt đạt cũng lưu vào đây.
- Kết quả thử (`fe-experiment\result\scene_d1_bao\chatgpt\Character_Result.png`, bảng Báo…) **chỉ là thử nghiệm, không phải bản chính thức** (DL-541); chỉ dùng
  để học cách viết prompt, không dùng làm ảnh 2 cho asset thật.

## 4. Đánh giá (bước 4)

Ghi kết quả vào `fe-experiment\work\<asset>\EVAL_<nn>.md`: bảng tiêu chí → Đạt / Không đạt / Không áp dụng, kết luận **ĐẠT / SỬA / LOẠI**,
và (nếu SỬA) prompt sửa §5. Báo user ngắn: kết luận + 1–3 lỗi chính + đường dẫn. **Luôn đặt ảnh kết quả cạnh ảnh mẫu tương ứng** (REF cắt, ảnh đã duyệt,
kết quả mẫu M1–M3) khi chấm.

### 4.1 Kỹ thuật (đo bằng script trên PNG khi được, không đoán)
| # | Kiểm | Cách |
|---|---|---|
| KT1 | Nền đúng yêu cầu | Ảnh ChatGPT ra **RGB không alpha** (cả 3 mẫu). Nền phải **một màu phẳng** (xám nhạt): đo các góc và mép, độ lệch màu nhỏ; không gradient, không bóng đổ trên nền, không ô caro giả. Ảnh tràn khung (C, D): không áp dụng |
| KT2 | Không cắt mép | Chủ thể không chạm mép ảnh (trừ ảnh tràn khung) |
| KT3 | Kích thước đủ | Chiều cao/rộng chủ thể (px) so với kích thước cần trong game (= unit × PPU 370); thiếu ≤ 15% thì chấp nhận phóng to; thiếu hơn → báo user (xem §6 về độ phân giải) |
| KT4 | Không chữ, số, logo | Xem ở 100% (mặt đồng hồ, biển, áo) |
| KT5 | Góc nhìn, hướng mặt | Đúng góc nhìn và hướng yêu cầu; chi tiết điều tra nằm ở phía thấy được |
| KT6 | Viền sạch sau tách nền | Sau hậu kỳ: không quầng xám/trắng quanh chủ thể (soi trên nền tối và nền sáng) |
| KT7 | Ghép/lặp | Mô-đun lặp, cảnh nền: đặt hai bản cạnh nhau, mép khớp; đường chân trời/cầu/sàn cùng độ cao |
| KT8 | Không ánh sáng có hướng | Không nắng chéo, bóng đổ, bóng chân, viền sáng, loá kính |

### 4.2 Phong cách và nội dung (Claude chấm, user quyết)
| # | Kiểm |
|---|---|
| PC1 | **Khớp ảnh mẫu** của nhóm (§2.1): đặt cạnh REF cắt / kết quả mẫu cùng loại — cùng tỉ lệ người, mặt, mức đơn giản, viền, độ mềm |
| PC2 | **Không trôi** theo các hướng đã rào: không thật hơn/chi tiết hơn/3D hơn; nhân vật không chibi hơn, không cao gầy thật hơn; đúng nhóm tuổi |
| PC3 | Đúng **thẻ nội dung**: từng món, màu (gần HEX), bên trái/phải; không có món thêm; không bịa chi tiết ngoài dữ liệu |
| PC4 | Đọc được ở kích thước thật trong game (thu nhỏ đúng tỉ lệ rồi xem); chi tiết điều tra **không nổi hơn** chi tiết quần áo |
| PC5 | Tiêu chí riêng của skill loại (silhouette NPC khác nhau, độ nổi đồ vật điều tra, cùng thiết kế giữa bảng và cận cảnh…) |
| PC6 | Nhất quán nội bộ: các góc nhìn/khung trong cùng ảnh giống nhau (tóc, áo, phụ kiện) |
| PC7 | **Tuổi đọc ra đúng** nhóm tuổi trong thẻ: đặt cạnh nhân vật REF/đã duyệt cùng chiều cao đầu, so mặt, mắt, cổ, vai, thân/chân (bảng `CHARACTER_STYLE.md` §2A.6); bẫy GB6 |
| PC8 | **Đồng bộ và thực tế giữa các góc** (R10, R11): cùng chiều cao và cùng độ cao chi tiết; chi tiết bị che thật không bị vẽ ra; chi tiết phải lộ (ngoại lệ trong prompt) lộ đủ |
| PC10 | **Bảng đồng bộ R12:** soát từng món (đồng hồ có đủ kim ở mọi mặt thấy được, mắt đúng vị trí từng góc: chính diện đối xứng qua đường giữa mặt, mũ/tai/tóc/bụng/thẻ/túi/huy hiệu cùng cỡ cùng độ cao) |
| PC9 | **Màu phẳng đều:** phóng to 200–300%, không có đốm sáng, loang, cháy sáng trong mảng màu (GB17) |

Kết luận: **ĐẠT** = mọi KT và PC đạt (KT3 thiếu nhẹ được) · **SỬA** = lỗi sửa được trên ảnh này · **LOẠI** = sai hướng cơ bản (phong cách trôi, góc nhìn, nội dung)
→ soạn lại prompt mới (bám mẫu sát hơn). Quá 3 vòng chưa ĐẠT → dừng, báo user các lỗi lặp lại, đề xuất đổi cách (ảnh cắt rõ hơn, tách nhỏ asset, đổi câu rào).

## 5. Prompt sửa

Ưu tiên **sửa trên ảnh cũ** (gửi tiếp trong cùng cuộc trò chuyện ChatGPT, hoặc dùng chức năng chọn vùng để sửa).
```text
Edit the image you just made. Keep everything else exactly the same: same character/object, pose, colors, proportions, style, size and framing.
Change only:
1. <chỗ sai cụ thể, vị trí> → <muốn thành gì>
2. ...
```
Quy tắc:
- Tối đa ~3 thay đổi mỗi lần; nói vị trí cụ thể ("his left sleeve", "the top-right cloud").
- Lỗi **phong cách/tỉ lệ** (PC1, PC2): không sửa vặt; gửi lại prompt gốc + câu ưu tiên ở cuối: `The proportions still differ from image 2. Redo it and match
  image 2's body proportions first.` (cách M1 đã dùng).
- Lỗi nền (KT1) hoặc cắt mép (KT2): **tạo lại** nhanh hơn sửa.

## 6. Hậu kỳ (bước 6, sau khi user duyệt mắt)

Làm trên bản sao; ảnh gốc tải về giữ nguyên. Công cụ: PowerShell + System.Drawing (có sẵn trên Windows; đã dùng để đọc kích thước ảnh mẫu, các bước dưới **chưa thử**;
lần đầu làm thì ghi lại script dùng được vào đây).
1. **Chọn phần dùng:** bảng thiết kế → cắt góc nhìn dùng trong game (hoặc dùng sprite A2); cảnh nền → cắt dải cần dùng.
2. **Tách nền xám phẳng:** màu nền = trung vị các góc; pixel gần màu nền và **nối với mép ảnh** → alpha 0; làm mềm 1–2 px ở biên; khử quầng xám (KT6).
   Không xoá màu gần nền **bên trong** chủ thể (giày trắng ngà, áo sáng).
3. **Cắt sát** theo alpha, chừa lề đều (mặc định 8 px ở kích thước cuối) — trừ mô-đun lặp, cảnh nền và **nhân vật** (nhân vật chừa đáy riêng, `fe-world-art` §2.3).
4. **Đổi kích thước** theo thang game: px cuối = kích thước unit × **370** (PPU, FRONTEND_GUIDE §4). Kích thước unit lấy từ skill loại.
   **Độ phân giải:** ảnh ChatGPT ~1024–1536 px. Nhân vật (cao ~900–1200 px ở PPU 370) đủ; cảnh nền một màn hình (~10.4 unit ≈ 3850 px) **thiếu ~2.5 lần** ở @2x,
   nhưng đủ cho 1080p (~1.25 lần). Phóng to > 115% → báo user trước (FRONTEND_GUIDE §7).
5. **Mô-đun/nền lặp:** làm mép liền (dời nửa ảnh, xoá đường nối, dời lại) — kiểm lại KT7.
6. **Đặt tên** theo FRONTEND_GUIDE §3, xuất PNG vào `Game/Assets/_Project/Frontend/<Nhóm>/<Loại>/` (Unity tự tạo `.meta`).
7. **Import settings** và pivot theo FRONTEND_GUIDE §4 + skill loại; đọc lại giá trị.

## 7. Lưu file và ghi nhận (bước 8–9)

- Ảnh gốc đã duyệt → `ArtSource/<Nhóm>/<Loại>/<Tên>.png` (bản tải về, chưa hậu kỳ). Bảng thiết kế nhân vật: `<NPC_ID>_Sheet.png` (đề xuất, chỉ ở `ArtSource/`).
- Prompt đạt → `ArtSource/<Nhóm>/<Loại>/<Tên>.prompt.md`: **đầu vào user (template đã điền)**, prompt cuối cùng (kèm các prompt sửa đã dùng, theo thứ tự), ảnh đã đính kèm, ngày, ghi chú hậu kỳ.
- Template thiếu/thừa ô khi làm thật → sửa file template của loại đó (`fe-common/SKILL.md` mục "Đầu vào từ user", quy tắc 5).
- Prompt mới cho loại chưa có mẫu mà ra kết quả tốt → thêm thành mẫu mới trong `PROMPT_EXAMPLES.md` (nguyên văn + kết quả + vì sao đạt).
- Bẫy mới → §8 nếu dùng chung, hoặc Sổ bẫy của file phụ trợ skill loại. Nháp (`work\<asset>\`) không đưa vào repo.

## 8. Sổ bẫy ChatGPT (dùng chung; thêm dòng khi gặp)

Mã **GB** (bẫy GPT) để không trùng mã B1–B18 trong `fe-world-art/CHARACTER_STYLE.md`.

| # | Bẫy | Cách tránh | Nguồn |
|---|---|---|---|
| GB1 | Ảnh ra **không có alpha**; xin "transparent background" có thể ra ô caro vẽ giả | Xin **nền xám nhạt phẳng** (đã chứng minh), Claude tách nền (§6). **Tách nền nhân vật đã duyệt (2026-12-07, Đào đạt):** gửi hình cắt từ bảng trên khung 2:3, xin PNG trong suốt; ChatGPT từ chối "giữ từng pixel" → **gộp sẵn vào prompt đầu** "best effort, chỉ dùng alpha làm mặt nạ, đừng từ chối" và bỏ câu "không làm được thì báo" (mẫu 1 lần gửi: `fe-experiment\work\char_alpha\PROMPT_02.md`). **Từ 2026-12-07 (user chọn): dùng thẳng PNG của ChatGPT** → `pack_sprite.py` (nét hơn, nền sạch trong game; màu lệch nhẹ: soát màu so bảng, phóng 3×). `align_alpha.py` (màu gốc + mặt nạ ChatGPT) chỉ dùng khi màu lệch quá rõ | Mẫu M1–M3 đều RGB; `fe-experiment\work\char_alpha\PROMPT_01.md` |
| GB2 | Tự thêm chữ, số (mặt đồng hồ), biển hiệu, logo | Dòng cấm §2.4; kiểm KT4 | M2, M3 chặn sẵn |
| GB3 | Nhiều lần vẽ cùng một nhân vật/vật ra khác nhau | Bảng thiết kế trước; đính ảnh đã duyệt; thứ cần giống nhau xin **trong cùng một ảnh** | M1 (3 góc nhìn một ảnh) |
| GB4 | Tự vẽ nắng, bóng đổ, viền sáng, loá kính | Câu ánh sáng §2.3; kiểm KT8 | M1–M3 |
| GB5 | Nhân vật trôi về **thật hơn/cao hơn** hoặc **chibi hơn** khuôn REF | Ảnh cắt chủ thể + danh sách thuộc tính + rào hai phía + câu ưu tiên | M1 (đã phải nhắc "if the proportions still differ") |
| GB6 | Người lớn trông như trẻ con trong phong cách này (mặt tròn đầy, mắt thấp, cổ ngắn, vai hẹp, khối tóc to) | **Khối `AGE LOOK`** (mặt thon + hàm mềm, mắt nhỏ ở giữa mặt, cổ rõ, vai rộng, thân/chân dài) + quy tắc R9; mốc so sánh là nhân vật trẻ trong ảnh 2; bảng tuổi `CHARACTER_STYLE.md` §2A.6 | M1, Báo vòng 4: trông 15–18 tuổi → vòng 5 dùng AGE LOOK, user duyệt |
| GB7 | Cận cảnh trôi sang ảnh thật/3D | "Not photorealistic and not 3D … still the simple shapes and flat colors … Do not make it realistic" | M2 |
| GB8 | Chép luôn thứ không cần từ ảnh tham chiếu (khung cửa sổ, nhân vật, UI, nắng) | "Look ONLY at …" + liệt kê thứ không được vẽ | M3 |
| GB9 | Đường dài (cầu, chân trời, sàn) bị nghiêng/cong nên không ghép được | "perfectly HORIZONTAL across the ENTIRE width at one constant height (no slope, no curve)" | M3 |
| GB10 | Character sheet bị thêm nhãn, mũi tên, ô màu | "No props, labels, arrows or swatches" | M1 |
| GB11 | Sửa một chỗ làm đổi cả ảnh | Khung prompt sửa §5; ít thay đổi mỗi lần | Dự phòng |
| GB12 | Dán khối mô tả phong cách chung (ARTGUIDE) làm ảnh lệch REF | Phong cách bằng ảnh + thuộc tính quan sát (§0) | Bài học thử nghiệm (user, 2026-12-03) |
| GB13 | Hướng/hình bị hiểu sai khi mô tả mơ hồ; ảnh vật thật chụp dựng đứng kéo lệch hướng | Viết hướng cụ thể ("long side HORIZONTAL across the wrist"), nói cách xoay, quy tắc R4, "used ONLY as the shape reference" | Báo vòng 2→3: màn hình vòng đeo tay bị dựng dọc |
| GB14 | Lọn tóc mái rủ trước trán bị đọc thành **chân mày**; ChatGPT còn tự thêm chân mày | R2 + R3 + "no strand of hair over the forehead"; phủ định ghi đúng chỗ (§2.4) | Báo vòng 2→3 |
| GB15 | Tay ở xa bị thân che ở góc 3/4, chỉ lòi nắm tay → trông như cụt tay | Quy tắc riêng (R8): tay thả hơi tách thân, bàn tay + đường lằn lộ đủ; "this changes ONLY the visibility" | Báo vòng 3→4 |
| GB16 | Chi tiết bị che thật vẫn bị vẽ ra, hoặc ba góc lệch chiều cao/độ cao chi tiết | R10 SYNC + R11 PHYSICAL REALISM + `VIEW VISIBILITY` từng góc (§2.2-A); chấm PC8 | Báo vòng 5 |
| GB17 | Mảng màu loang, đốm sáng, "cháy sáng" nhỏ (ChatGPT hay vẽ) | R5 (màu phẳng đều) + chấm PC9 ở 200–300%; còn thì làm sạch ở hậu kỳ (§6). **Chưa chắc chặn hẳn bằng prompt** | user báo 2026-12-03 (`Fix.png`); từ R5 (vòng 3) chưa thấy lặp lại |
| GB18 | Chi tiết nhỏ lệch giữa các góc: đồng hồ mất kim ở góc nghiêng, mắt chính diện lệch khỏi đường giữa mặt, thẻ/huy hiệu đổi cỡ | R12 (bảng đồng bộ theo từng món, kể cả chi tiết nhỏ có số kim/vị trí cố định); câu tự kiểm tra (k); đừng bắt "liếc nghiêng" bằng cách dịch mắt, chỉ dùng hình dạng + khoảng cách mắt | Quân vòng 2 (user 2026-12-03); vòng 3 hết |
| GB19 | **Sửa ảnh trong cùng chat** chỉ đổi chi tiết bề mặt: muốn đổi **dáng/bố cục** (vd. cách cầm điện thoại) thì ảnh ra gần như y cũ | Đổi dáng/bố cục → **chat mới**, đính ảnh cũ chỉ để lấy style + vị trí, ghi rõ "phần X trong ảnh là SAI, đừng chép, vẽ lại từ đầu" + tả dáng mới cụ thể | `fe-experiment\work\end_screen` GPT_02_B → PROMPT_04_B (2026-12-13) |
