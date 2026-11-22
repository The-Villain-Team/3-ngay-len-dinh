# Prototype 1: Task Reference (P1-01 → P1-52)

> **What this file is.** A searchable Markdown copy of the detailed task definitions in the original handoff
> [`Documentation/Source/Prototype1_Notion_Handoff.docx`](../../Source/Prototype1_Notion_Handoff.docx)
> ("CÔNG QUẢ EXPRESS – Prototype 1 Notion Handoff", Vietnamese edition).
>
> **How it was produced.** The sections below were converted programmatically from the `.docx` XML,
> without retyping or summarizing. Every task keeps its ID, Vietnamese/English names, metadata table and the
> six source sections (Objective, Detailed Description, Deliverables, Acceptance Criteria, Dependencies / Notes,
> Responsibility Boundary) plus the source "Comments" line. Only Markdown escaping was added (e.g. `T\<toa>`).
>
> **Rules for editing this file.**
> - Do **not** edit the source text below. If the source changes, regenerate from the new `.docx`.
> - Any clarification added later must be placed in a clearly marked block:
>   `> **[Added note – STATUS, date]** …` where STATUS is CONFIRMED / PROVISIONAL / BASELINE FOR TESTING /
>   PROPOSED / TBD / INFERRED (definitions in [CLAUDE_WORKFLOW.md](../../Technical/CLAUDE_WORKFLOW.md#documentation-rules)).
> - **Added notes override the source text for Prototype 1 only where they say so** (user decisions,
>   [DECISION_LOG.md](../../Design/DECISION_LOG.md)). The verbatim text is kept so the original requirement stays traceable.
> - The metadata tables show the **original** owner, status, label and deadline from the handoff.
>   They are not live status. Live task status is tracked in Notion (see [TASK_INDEX.md](TASK_INDEX.md)).
> - Original ownership (Member A / Member B) is preserved as source information. Under the current temporary
>   arrangement the user executes all tasks (see [EXECUTION_ROADMAP.md](EXECUTION_ROADMAP.md)).
>
> **Not reproduced here:** source §2 (Master Task Board: reproduced in [TASK_INDEX.md](TASK_INDEX.md)),
> §4 (prompt for importing into Notion) and §5 (handoff checklist). Read the `.docx` for those.
>
> **Referenced sources (available since 2026-11-18):** "GDD …" references point to
> [`Documentation/Source/GDD - Ngày 1.docx`](<../../Source/GDD - Ngày 1.docx>) (Draft v0.95); "Map Rev B" references point to
> [`Documentation/Source/CarriageLayouts/index.html`](../../Source/CarriageLayouts/index.html). The Q1 decision list cited by P1-01
> is not available ([SRC-03](../../Design/OPEN_QUESTIONS.md#src-03)).
>
> **Naming:** the source calls the game "CÔNG QUẢ EXPRESS"; the official title is **"3 Ngày lên đỉnh"** (DL-012).
> Source text is not renamed.

**Quick jump:**
[01](#p1-01) · [02](#p1-02) · [03](#p1-03) · [04](#p1-04) · [05](#p1-05) · [06](#p1-06) · [07](#p1-07) · [08](#p1-08) · [09](#p1-09) · [10](#p1-10) ·
[11](#p1-11) · [12](#p1-12) · [13](#p1-13) · [14](#p1-14) · [15](#p1-15) · [16](#p1-16) · [17](#p1-17) · [18](#p1-18) · [19](#p1-19) · [20](#p1-20) ·
[21](#p1-21) · [22](#p1-22) · [23](#p1-23) · [24](#p1-24) · [25](#p1-25) · [26](#p1-26) · [27](#p1-27) · [28](#p1-28) · [29](#p1-29) · [30](#p1-30) ·
[31](#p1-31) · [32](#p1-32) · [33](#p1-33) · [34](#p1-34) · [35](#p1-35) · [36](#p1-36) · [37](#p1-37) · [38](#p1-38) · [39](#p1-39) · [40](#p1-40) ·
[41](#p1-41) · [42](#p1-42) · [43](#p1-43) · [44](#p1-44) · [45](#p1-45) · [46](#p1-46) · [47](#p1-47) · [48](#p1-48) · [49](#p1-49) · [50](#p1-50) ·
[51](#p1-51) · [52](#p1-52)

---

## Source §1: Phạm vi và quy tắc sử dụng (verbatim)

Nguồn thiết kế (verbatim from the source front matter): GDD – Ngày 1, Draft v0.95; Train Map Layout Rev B (đang chờ Game Designer duyệt); Master Task Board Prototype 1 do GD/PM cung cấp trong cuộc trao đổi.

Lưu ý quan trọng (verbatim): Engine và project hiện tại chưa được xác minh. Các giá trị PROPOSED/TBD phải giữ nguyên trạng thái cho tới khi được GD/PM xác nhận. Tài liệu không tự quyết định các điểm còn mở.

> **[Added note – INFERRED, 2026-11-18]** The "engine not verified" statement predates the repository.
> The repository now contains a Unity 6000.6.9f1 project. Formal confirmation for P1-01 is still tracked in
> [OPEN_QUESTIONS.md](../../Design/OPEN_QUESTIONS.md) (CFG-02).

Mục tiêu Prototype 1: Một Greybox Playable Slice trên PC: bốn toa tàu kết nối, Player/Camera/Seat/Interaction, Dialogue/StoryState/Merit, sự kiện Báo, câu chuyện Khánh và bạn gái với hai Ending, Timer/Train Journey/Stamina/HUD/Day Result, Integration và QA.

Ngoài phạm vi Prototype 1: Quân và cô gái bị theo dõi, Chương, anh công nhân, cameo tương tác bổ sung và NPC Event Schedule đầy đủ. Tân và Ánh Dương có thể chỉ xuất hiện dưới dạng marker tĩnh; P1-11 là tùy chọn.

Phân công: Member A: Environment, Player, phần hiển thị/UI, NPC presentation, tích hợp scene và build. Member B: gameplay systems, logic câu chuyện, StoryState/Merit, điều kiện sự kiện và QA logic.

Không chia theo tiến độ ngày: Tài liệu chỉ là danh sách nhiệm vụ và mô tả. Không có timeline, giờ công, workload theo ngày hoặc hạn chót. Hạn chót mặc định để trống/Chưa đặt.

Tính toàn vẹn nguồn: 52 trang mô tả bên dưới là phần hướng dẫn chi tiết cho từng task. Khi task đề cập giá trị hoặc nội dung chưa chốt, phải giữ nhãn PROPOSED/TBD và hỏi GD/PM; không tự suy diễn.

---

## Source §3: Mô tả chi tiết 52 task (verbatim)

Mỗi task dưới đây có thể được đưa vào một trang Notion riêng. Giữ nguyên ID để liên kết với Master Task Board. Phần Ranh giới trách nhiệm đặc biệt quan trọng khi hai task giao tiếp hoặc có nguy cơ cùng sửa một trạng thái.

---

<a id="p1-01"></a>

## P1-01 · Xác nhận engine & Project Audit

_Confirm engine & perform project audit_

> **[Added note – 2026-11-19, P1-01 audit]** Not part of the source text.
>
> - CONFIRMED: the user formally confirmed **Unity 6000.6.9f1** and **Windows PC** (DL-401). The working branch is `feature/prototype1-foundation` (DL-402).
>   *[Update 2026-11-19: P1-05 was implemented on `feature/p1-05-project-setup` instead (DL-424).]*
> - The audit report deliverable is recorded in [ARCHITECTURE_HISTORY §1.3](../../Archive/ARCHITECTURE_HISTORY.md#13-p1-01-audit-record). "Project mở được" is supported by
>   Editor log evidence only (last session 2026-11-18). The "Q1" decision list is not available ([SRC-03](../../Design/OPEN_QUESTIONS.md#src-03)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Decision | Not set | P1-01 | Mô tả triển khai |

### Objective – Mục tiêu

Chốt công nghệ và xác minh tình trạng project trước khi bắt đầu triển khai.

### Detailed Description – Mô tả chi tiết

- Trao đổi với GD/PM để xác nhận engine, phiên bản cụ thể, nền tảng build PC, repository, branch làm việc và vị trí thư mục project.
- Mở project thực tế và kiểm tra cấu trúc thư mục, scene hiện có, script, package/plugin, input system, cấu hình build và version control.
- Ghi nhận những thành phần có thể tái sử dụng, những phần còn thiếu, lỗi đang tồn tại và rủi ro khi tích hợp hai người.
- Không suy đoán engine từ dấu vết công cụ trên máy. Nếu chưa có project, ghi rõ đây là project mới và xin xác nhận trước khi khởi tạo.

### Deliverables – Kết quả bàn giao

- Biên bản xác nhận engine, phiên bản, repo, branch và đường dẫn project.
- Báo cáo Project Audit gồm cấu trúc hiện tại, tài nguyên tái sử dụng, vấn đề/rủi ro và các bước chuẩn bị cần thiết.

### Acceptance Criteria – Điều kiện nghiệm thu

- Engine và phiên bản được GD/PM xác nhận rõ ràng.
- Project mở được; các scene/script/package/input/build settings đã được kiểm tra hoặc được đánh dấu rõ là chưa thể kiểm tra.
- Không tự ý thay đổi project trong lúc audit.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Cần quyết định Q1 của GD/PM và quyền truy cập repo/project.
- Kết quả là đầu vào cho P1-05, P1-06 và việc đặt tên module theo engine.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A phụ trách kiểm tra project và tổng hợp kết quả. Không quyết định thay GD/PM về engine hoặc kiến trúc chưa được duyệt.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-02"></a>

## P1-02 · Xác nhận layout & kích thước toa

_Confirm train-car layout & dimensions_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: only one seat row is part of the gameplay Seat System; the opposite row is decorative only ([DL-201](../../Design/DECISION_LOG.md#3-prototype-1-design-decisions-clarification-round-user-2026-11-18)).
> - CONFIRMED: no depth movement; Rev B's three depth lanes are not movement lanes (DL-202).
> - BASELINE FOR TESTING: Rev B dimensions and seat positions for the first greybox (DL-204, DL-205). Rev B is now in `Documentation/Source/CarriageLayouts/`.
> - TBD: decorative row presentation ([GD-14](../../Design/OPEN_QUESTIONS.md#gd-14)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Decision | Not set | P1-02 | Mô tả triển khai |

### Objective – Mục tiêu

Chốt cơ sở layout và kích thước Greybox của bốn toa dựa trên GDD và Train Map Rev B.

### Detailed Description – Mô tả chi tiết

- Đối chiếu các yêu cầu GDD: bốn toa kết nối; mỗi toa có 12 ghế (2 + 4 + 4 + 2) và 3 vị trí cửa; có hành lang, cửa sổ, Seat Anchor và Door Anchor.
- Đối chiếu Map Rev B: góc nhìn ngang 2D, 12 ghế xếp dọc một bên, ba cửa, ba làn chiều sâu và ống nối giữa các toa. Các thông số Rev B đang là cơ sở tham khảo/đề xuất gồm 1u xấp xỉ 0,5m; toa dài 32u, trần cao 4,4u; cửa rộng 3u; bước ghế 1u; mặt ghế 0,9u; dải cửa sổ khoảng 2,0–3,8u; khung camera tham chiếu 10,4 × 5,85u.
- Lập danh sách điểm khác nhau cần quyết định, đặc biệt cách xếp ghế hai bên lối đi theo cách đọc GDD hay một bên theo Rev B; ý nghĩa W/S và vùng di chuyển; kích thước/đơn vị; kết nối toa.
- Đề xuất phương án tạm để dựng Greybox nhưng giữ trạng thái PROPOSED/TBD cho tới khi GD/PM xác nhận.

### Deliverables – Kết quả bàn giao

- Bản ghi quyết định layout được duyệt hoặc danh sách điểm còn TBD.
- Bộ thông số hình học/anchor dùng thống nhất cho P1-08 đến P1-10.

### Acceptance Criteria – Điều kiện nghiệm thu

- Có xác nhận rõ phương án xếp ghế và góc nhìn được dùng cho prototype.
- Đủ cơ sở để dựng một toa mẫu và nhân thành bốn toa.
- Không biến kích thước trong Rev B thành thông số chính thức nếu chưa duyệt.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc GDD Part 3 và Train Map Layout Rev B.
- Cần xác nhận GD/PM; các thông số chưa duyệt phải lưu ở dạng có thể thay đổi.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A chuẩn bị so sánh và triển khai layout sau khi duyệt. GD/PM là người quyết định phương án thiết kế.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-03"></a>

## P1-03 · Xác nhận quy tắc gameplay

_Confirm gameplay rules_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: start at Bến Thành, already seated at T1-04 (DL-206). Báo boards at the next station and starts the event automatically (DL-209).
> - CONFIRMED: A/D move left/right, W hold-to-stand, S sit, stand before moving, no depth movement (DL-202, DL-203). This replaces the "W/S trong không gian side-view" question.
> - CONFIRMED: when giving up a seat the protagonist stands first, then the NPC sits (DL-208).
> - TBD: Timer start with a seated start ([GD-09](../../Design/OPEN_QUESTIONS.md#gd-09)), control details ([GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)), Báo edge cases ([GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11)), seat-click and range edge cases ([GD-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Decision | Not set | P1-03 | Mô tả triển khai |

### Objective – Mục tiêu

Tập hợp và xác nhận các quy tắc gameplay còn mơ hồ trước khi cài đặt.

### Detailed Description – Mô tả chi tiết

- Làm rõ trạng thái ban đầu của nhân vật chính: đứng hay đã ngồi; ghế bắt đầu và các ghế khác ở Toa 1 là Free hay Reserved.
- Làm rõ điều kiện kích hoạt sự kiện Báo: sau lần ngồi đầu tiên hay gắn với ghế ban đầu; ghi chú riêng điều kiện Quân trong GDD nhưng Quân nằm ngoài Prototype 1.
- Làm rõ thao tác đứng dậy: giữ mọi phím hướng hay chỉ phím được nêu trong GDD; cách diễn giải W/S trong không gian side-view 2D.
- Làm rõ click ghế ở ngoài tầm, xử lý khi ghế đã bị chiếm và các trường hợp tương tác khi đang ngồi. Giữ nguyên quy tắc không dùng phím E và không tự chọn NPC gần nhất.

### Deliverables – Kết quả bàn giao

- Danh sách gameplay decisions có trạng thái Confirmed / Proposed / TBD.
- Các quyết định được xác nhận được chuyển thành yêu cầu kiểm thử cho Player, Seat và Interaction.

### Acceptance Criteria – Điều kiện nghiệm thu

- Mỗi điểm mơ hồ có kết luận của GD/PM hoặc được giữ TBD rõ ràng.
- Không có quy tắc tạm nào được ghi nhầm thành quyết định chính thức.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Tham chiếu GDD Part 4–6 và các khác biệt layout tại P1-02.
- Đầu vào cho P1-12 đến P1-20 và P1-33.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B tổng hợp và cập nhật quy tắc hệ thống; không tự quyết định thay GD/PM.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-04"></a>

## P1-04 · Thông số tuning tạm

_Define temporary tuning parameters_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - BASELINE FOR TESTING: Rev B carriage dimensions (DL-204), Merit values (DL-213), hold-to-stand 0.45 s (DL-203).
> - CONFIRMED: Timer duration stays configurable; 3 vs 5 min is not finalized (DL-210).
> - PROVISIONAL: configuration as ScriptableObjects (DL-303).
> - TBD: base movement speed has no source value; other values remain PROPOSED ([GD-07](../../Design/OPEN_QUESTIONS.md#gd-07)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Decision | Not set | P1-04 | Mô tả triển khai |

### Objective – Mục tiêu

Tập trung các thông số có thể tinh chỉnh vào một cấu hình chung và gắn nhãn trạng thái thiết kế.

### Detailed Description – Mô tả chi tiết

- Tạo danh sách tham số cần dùng cho prototype: tốc độ di chuyển; ngưỡng Hold to Stand 0,45 giây; thời gian đứng dậy 0,5 giây; Interaction Range; thời gian giữ Spot 0,4 giây; thời lượng Timer thử nghiệm 3 phút (có thể thử 5 phút); thông số Stamina; Too Far toast 1,2 giây; khung camera; giá trị Merit.
- Ghi rõ nguồn và trạng thái từng giá trị: CONFIRMED, PROPOSED hoặc TBD. Không hard-code các giá trị còn chờ kiểm thử/duyệt trong nhiều script.
- Đặt tên có ý nghĩa, đơn vị rõ ràng và giá trị mặc định có thể chỉnh khi playtest. Nếu một thông số chưa có giá trị trong GDD, để chờ xác nhận hoặc dùng giá trị thử nghiệm được đánh dấu tạm.

### Deliverables – Kết quả bàn giao

- TuningConfig hoặc cấu trúc cấu hình tương đương, phù hợp engine đã xác nhận.
- Danh mục tham số, đơn vị, trạng thái và nguồn tham chiếu.

### Acceptance Criteria – Điều kiện nghiệm thu

- Các module liên quan đọc chung một nguồn cấu hình.
- Không có giá trị PROPOSED/TBD quan trọng bị nhân bản hoặc hard-code không kiểm soát.
- Có thể thay đổi thông số mà không phải sửa logic ở nhiều nơi.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-01, P1-02 và P1-03.
- Được sử dụng bởi Player, Camera, Interaction, Investigate, Stamina, Timer, Merit và UI.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B quản lý thông số gameplay dùng chung; Member A có thể sở hữu file con cho thông số Player/Environment nếu hai bên thống nhất, nhưng không tạo hai nguồn giá trị mâu thuẫn.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-05"></a>

## P1-05 · Project & Scene setup

_Project & scene setup_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED input meaning: A/D horizontal movement, W hold-to-stand, S sit, left mouse, Space/Enter, ESC, no E (DL-202, DL-203, DL-105). The text "WASD/mũi tên" below predates this decision.
> - TBD: arrow keys and seat selection for S ([GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)); input-action layout ([CFG-03](../../Archive/OPEN_QUESTIONS_RESOLVED.md#cfg-03)).
>
> **[Added note – 2026-11-19, P1-05 working baseline, finalized]** Supersedes the input bullets above where they differ. Approved for implementation, revisable (DECISION_LOG §5–6).
>
> - PROVISIONAL: input per DL-406 – DL-409, DL-417, DL-419:
>   - A/D + Left/Right arrows: horizontal movement.
>   - Hold W + Up arrow: stand. Same hold rule for both, timed in code from the tuning config.
>   - S + Down arrow: sit.
>   - **Space and Enter both advance dialogue**, as the text below says ("Space/Enter").
>   - UI Submit has no Enter binding. UI Cancel = Escape. Mouse position + left click.
>   - No E. Only the Keyboard&Mouse scheme (Gamepad, Touch, XR, Joystick and Pen removed). `InputActionReference` wiring.
> - PROVISIONAL: scenes `Assets/_Project/Scenes/Main/Main.unity` and `Assets/_Project/Scenes/Test/Prototype1_Test.unity`. Build list: Main first,
>   SampleScene removed but its asset kept (DL-403, DL-415).
> - PROVISIONAL: namespace/assemblies `CongQuaExpress`, `CongQuaExpress.Game`, `CongQuaExpress.Tests.EditMode`. Script folders Core, Player, Train,
>   NPC, Interaction, Dialogue, Systems, UI, with their responsibilities (DL-420). EditMode tests in `Assets/_Project/Tests/EditMode/` (DL-421).
>   LF line endings for new scripts (DL-404, DL-405, DL-413). This is the "cấu trúc tương đương" for the folder groups named below *(INFERRED)*.
> - PROVISIONAL: layers Player/NPC/World/Interactable/Decorative with the assignment rules in DL-418. Sorting order back to front:
>   Default, Background, Environment, DecorativeSeats, Characters, Foreground (DL-410, DL-411, DL-422).
> - BASELINE FOR TESTING: 1 Rev B unit = 1 Unity unit; orthographic size 2.925 for the seated interaction view (Rev B F1), at 16:9.
>   Not a follow-camera spec (DL-412, DL-423).
> - CONFIRMED: engine Unity 6000.6.9f1 / Windows PC (DL-401); work on `feature/prototype1-foundation` (DL-402); global gravity unchanged (DL-416);
>   product name unchanged until P1-52 (DL-414).
> - Minor remainder: keep the UI `Navigate` action empty or delete it ([TA-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-11)). Seat selection for S remains [GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10) (needed by P1-14, not P1-05).
> - Solo arrangement (DL-001): the source's "hai thành viên" checks become "the user's machine plus a fresh clone" *(INFERRED adaptation; the source text is unchanged)*.
>
> **[Added note – 2026-11-19, P1-05 implementation and verification]** Not part of the source text. Full record:
> [ARCHITECTURE_HISTORY §1.4](../../Archive/ARCHITECTURE_HISTORY.md#14-p1-05-implementation-record). Decisions made during implementation: DL-424 – DL-430.
>
> - Branch: implemented on `feature/p1-05-project-setup` (DL-424). The branch named in the note above (DL-402) was not used. Not committed yet.
> - Applied: folders and assemblies, input actions, layers and sorting layers, Editor settings, `Main.unity` and `Prototype1_Test.unity`
>   (Lit 2D URP template; Main Camera orthographic 2.925 + Global Light 2D only), build list = Main only. Unity Pipeline package added for
>   Editor automation (DL-425).
> - Acceptance status *(user's machine only)*:
>   - "Build thử hoặc run target thành công": **met (verified).** Windows build succeeded (0 errors) and the executable launched and ran;
>     the Main scene also ran in Play Mode without errors.
>   - "Không có binding E cho tương tác NPC/ghế": **met (verified).** No `<Keyboard>/e` binding and no `Interact` action.
>   - "Cả hai thành viên có thể pull project và mở/chạy scene khởi động": **not verified.** It works on the user's machine. The
>     fresh-clone check (DL-001 adaptation) needs the work committed and pushed first.
> - Deliverables: the folder/scene structure, input mapping and project configuration exist. "Quy tắc cộng tác" is covered by CLAUDE.md
>   (Git and Unity rules, scene ownership); the branch/commit convention is still open ([CFG-06](../../Design/OPEN_QUESTIONS.md#cfg-06)).
> - Deferred: post-processing shader warnings in the player log ([TA-13](../../Design/OPEN_QUESTIONS.md#ta-13), DL-430). Test assembly
>   configured, no test scripts yet. UI `Navigate` kept without bindings, confirmed by the user (DL-431, [TA-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-11)).
> - **P1-05 status: partially open** until the fresh-clone check passes. Local results (user's machine, 2026-11-19):
>
>   | Check | Result |
>   |---|---|
>   | Main scene in Play Mode | Passed |
>   | Test scene | Passed |
>   | Test assembly configuration | Passed; no test scripts exist yet |
>   | Windows build | Passed |
>   | Executable launch | Passed |
>   | Fresh clone (pull, open, run the start scene) | **Pending**, after the work is pushed |
>   | Branch/commit naming convention ([CFG-06](../../Design/OPEN_QUESTIONS.md#cfg-06)) | **Open** |
>
>   Not all original acceptance criteria are complete.
>
> **[Added note – CONFIRMED, 2026-11-20, P1-05 fresh-clone acceptance]** Not part of the source text. Full record:
> [ARCHITECTURE_HISTORY §1.4](../../Archive/ARCHITECTURE_HISTORY.md#14-p1-05-implementation-record). Supersedes the "Pending" fresh-clone row above.
>
> - P1-05 was committed as `6f2689f` and pushed to `origin/feature/p1-05-project-setup`.
> - Fresh clone `C:\Users\Admin\Desktop\3ndl` (from GitHub, on the user's machine), commit `6f2689f`, Unity 6000.6.9f1, checked through Unity MCP:
>   - Import had no import or path-length errors, Unity Pipeline 1.0.0 resolved, and the Console showed 0 errors and 0 warnings.
>   - Main opened (camera orthographic 2.925 + Global Light 2D) and passed Play Mode. The Test scene opened.
>   - The Windows scene list contains Main only.
> - "Cả hai thành viên có thể pull project và mở/chạy scene khởi động": **met (verified)** under the DL-001 adaptation.
> - One expected diff after import: Unity normalized `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` to its
>   Editor-canonical state (`m_RuntimeSettings.m_List: []`; all settings and references intact). Accepted as canonical by DL-432,
>   which supersedes that part of DL-426. Not committed yet.
> - **P1-05 status (2026-11-20):**
>
>   | Item | Status |
>   |---|---|
>   | Functional / project setup acceptance | **PASS** |
>   | Fresh-clone functional acceptance | **PASS** |
>   | Branch/commit naming convention ([CFG-06](../../Design/OPEN_QUESTIONS.md#cfg-06)) | **OPEN** (partly resolved), tracked separately. Named in the task description ("cách đặt branch/commit") and the "quy tắc cộng tác" deliverable; not one of the three acceptance criteria. Does not block the completed technical setup |
>   | DL-432 normalization follow-up commit | **Pending** |
>   | Notion status update | **Pending** (the user) |

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Integration | Not set | P1-05 | Mô tả triển khai |

### Objective – Mục tiêu

Chuẩn bị project, cấu trúc thư mục, scene và quy tắc version control để hai thành viên cùng phát triển.

### Detailed Description – Mô tả chi tiết

- Dựa trên engine đã xác nhận tại P1-01 để tạo hoặc mở project; không tự chọn engine khi Q1 chưa được chốt.
- Tạo cấu trúc thư mục theo nhóm: Scenes/Levels, Player, Environment, Gameplay/Systems, UI, Data/Dialogue, Tests và Builds hoặc cấu trúc tương đương của engine.
- Chuẩn bị scene Greybox chính, scene tích hợp/hệ thống và scene test riêng khi phù hợp. Thiết lập input actions cơ bản: WASD/mũi tên, chuột trái, Space/Enter và ESC; không gán tương tác vào E.
- Thiết lập repository, ignore rules, cách đặt branch/commit và quy tắc ai sở hữu scene/file chính. Tạo project sample build để xác minh pipeline.

### Deliverables – Kết quả bàn giao

- Project mở và chạy được trên máy hai thành viên.
- Cấu trúc thư mục/scene ban đầu, input mapping, cấu hình project và quy tắc cộng tác.

### Acceptance Criteria – Điều kiện nghiệm thu

- Cả hai thành viên có thể pull project và mở/chạy scene khởi động.
- Build thử hoặc run target thành công theo engine.
- Không có binding E cho tương tác NPC/ghế.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-01 và các quyết định cơ bản P1-02 đến P1-04.
- P1-06 cần biết cấu trúc project để đặt interface đúng nơi.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu project và scene chính. Member B phối hợp kiểm tra khả năng mở/chạy và đề xuất cấu trúc hệ thống; không tự sửa scene chính.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-06"></a>

## P1-06 · Shared Interfaces

_Shared interfaces_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - PROVISIONAL: GameState is the central owner of modes; C# events with Inspector wiring (DL-301, DL-302). The contract draft is in [SHARED_INTERFACES.md](../../Technical/SHARED_INTERFACES.md) (not frozen).
> - CONFIRMED: Báo is triggered by the station after Bến Thành, not by `PlayerFirstSit` (DL-209). Meaning of `PlayerFirstSit` with a seated start: TBD ([GD-09](../../Design/OPEN_QUESTIONS.md#gd-09)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Integration | Not set | P1-06 | Mô tả triển khai |

### Objective – Mục tiêu

Định nghĩa hợp đồng giao tiếp giữa các module để hai thành viên có thể làm độc lập mà không chồng lấn.

### Detailed Description – Mô tả chi tiết

- Chốt chữ ký/interface giữa Player và Seat; Player và Interaction; GameState và hệ thống điều khiển; Interaction và Dialogue; Dialogue và StoryState/Merit; Dialogue và EventDirector; Investigate và Camera; Timer và GameState.
- Định nghĩa dữ liệu trao đổi tối thiểu: Player interaction origin/current seat; Seat ID/state/occupant; interaction target; dialogue ID/NPC context; condition/effect/command; Story Flag ID; Merit award ID; event payload.
- Định nghĩa sự kiện dùng chung như ModeChanged, PlayerFirstSit, SeatChanged, InteractionRequested/Rejected và DialogueEnded nếu cần.
- Ghi rõ module nào là nguồn sự thật cho từng dữ liệu; tránh hai hệ thống cùng sở hữu một trạng thái. Chốt interface bằng tài liệu ngắn trước khi hai bên triển khai song song.

### Deliverables – Kết quả bàn giao

- Tài liệu Shared Interfaces/API ngắn, phiên bản đầu.
- Các interface/type/event contract đã thống nhất trong project.

### Acceptance Criteria – Điều kiện nghiệm thu

- Hai thành viên có thể triển khai module dựa trên contract mà không phải đoán tên hàm hoặc payload.
- SeatSystem là nguồn sự thật về occupant; Player giữ tham chiếu CurrentSeat.
- Mọi thay đổi contract sau khi thống nhất đều được trao đổi và ghi nhận.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-01 và P1-05; cần tham chiếu P1-07, P1-12, P1-18–P1-20, P1-24–P1-30.
- Là nền tảng để module tích hợp mà không phụ thuộc trực tiếp vào scene object name.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B chủ trì contract gameplay; Member A review phần Player/Environment và chỉ triển khai theo API đã thống nhất.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-07"></a>

## P1-07 · GameState & InputLock

_GameState & InputLock_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-07 | Mô tả triển khai |

### Objective – Mục tiêu

Quản lý trạng thái tổng thể của game và cơ chế khóa/mở input nhất quán.

### Detailed Description – Mô tả chi tiết

- Định nghĩa các mode cần thiết cho prototype: Gameplay, Dialogue, FocusView, Cutscene/Ending và các trạng thái chuyển tiếp cần thiết.
- Cung cấp API khóa input theo lý do (ví dụ Dialogue, FocusView, StandingUp, Ending), cho phép nhiều hệ thống cùng khóa mà không ghi đè lẫn nhau.
- Phát sự kiện khi mode thay đổi để Timer, Stamina và Player phản ứng đúng; khi đóng một giao diện phải khôi phục mode gameplay trước đó.
- Không chứa nội dung riêng của Báo/Khánh và không quyết định điều kiện Story Flag.

### Deliverables – Kết quả bàn giao

- Module GameState và InputLock.
- Danh sách mode, quy tắc Acquire/Release hoặc API tương đương và sự kiện ModeChanged.

### Acceptance Criteria – Điều kiện nghiệm thu

- Dialogue/FocusView/Ending khóa input theo đúng lý do.
- Khi một khóa được giải phóng, các khóa khác vẫn còn hiệu lực nếu đang tồn tại.
- Đóng giao diện trả người chơi về trạng thái trước đó và không để input bị khóa vĩnh viễn.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06.
- Được dùng bởi P1-12, P1-13, P1-19, P1-20, P1-25, P1-30, P1-39 và P1-44–P1-46.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu mode/lock logic; Player chỉ đọc trạng thái khóa và yêu cầu khóa theo API, không tự triển khai một InputLock thứ hai.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-08"></a>

## P1-08 · Greybox toa chuẩn

_Build a standard carriage greybox_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: build 12 gameplay seats in one row (2 + 4 + 4 + 2, Rev B arrangement) plus a decorative opposite row without seat logic (DL-201). No walkable depth lanes (DL-202).
> - BASELINE FOR TESTING: Rev B dimensions (DL-204), kept configurable.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Environment | Not set | P1-08 | Mô tả triển khai |

### Objective – Mục tiêu

Dựng một toa tàu Greybox chuẩn có thể tái sử dụng cho cả bốn toa.

### Detailed Description – Mô tả chi tiết

- Dựng hình học cơ sở theo layout đã được duyệt: sàn, tường xa, trần, cửa sổ, cửa lên tàu, ghế và hai đầu kết nối toa. Nếu Rev B được duyệt, dùng các kích thước theo ô lưới của Rev B; nếu chưa, giữ các kích thước ở dạng config/anchor dễ thay đổi.
- Tạo đúng 12 Seat Anchor có ID, 3 Door Anchor và các điểm cửa sổ/connector cần thiết; kích thước theo đơn vị và thông số đã xác nhận ở P1-02.
- Thiết lập collider cho sàn/tường/ghế/vật cản nhưng giữ hành lang đủ rộng; nếu dùng ba làn chiều sâu theo Map Rev B, thể hiện rõ bằng mặt sàn/đường đi chứ không cần polish.
- Dùng vật liệu/màu trung tính, shape đơn giản; không làm final art hoặc chi tiết trang trí.

### Deliverables – Kết quả bàn giao

- Một prefab/template/scene toa chuẩn có cấu trúc anchor ổn định.
- Danh sách ID Seat Anchor, Door Anchor, connector và window marker.

### Acceptance Criteria – Điều kiện nghiệm thu

- Có đủ 12 ghế, 3 cửa và các thành phần môi trường theo layout đã duyệt.
- Collider không chặn lối đi hoặc gây kẹt nhân vật.
- Có thể nhân bản toa mà không phải dựng lại từng ghế/cửa.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc quyết định layout P1-02, thông số P1-04 và project P1-05.
- P1-09 nhân bản template; P1-18 dùng Seat Anchor để quản lý ghế.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu hình học, collider và anchor của toa. Member B không sửa trực tiếp scene/template mà gửi yêu cầu thay đổi qua A.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-09"></a>

## P1-09 · Lắp đoàn tàu 4 toa

_Assemble the four-car train_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - BASELINE FOR TESTING: seats numbered 01–12 left to right per Rev B, so IDs are `T1-01` … `T4-12` (DL-205). Closed outer ends of T1/T4 per Rev B *(INFERRED as part of the baseline)*.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Environment | Not set | P1-09 | Mô tả triển khai |

### Objective – Mục tiêu

Lắp ghép bốn toa thành một đoàn tàu liền mạch có thể khám phá liên tục.

### Detailed Description – Mô tả chi tiết

- Nhân bản toa chuẩn P1-08 thành T1, T2, T3 và T4; giữ cấu trúc cơ sở thống nhất.
- Nối các toa bằng connector/hành lang được map quy định; xử lý biên ngoài cùng của T1/T4 theo layout đã duyệt.
- Gán ID ghế ổn định theo dạng T\<toa>-\<số ghế>, ví dụ T1-04; bảo đảm ID không trùng giữa các toa.
- Kiểm tra sàn và collider ở vị trí tiếp giáp để người chơi đi qua các toa mà không bị kẹt hoặc lọt khỏi môi trường.

### Deliverables – Kết quả bàn giao

- Scene hoặc level chứa đủ bốn toa đã nối.
- Danh mục ID ghế theo từng toa và vị trí connector.

### Acceptance Criteria – Điều kiện nghiệm thu

- Đi liên tục từ T1 đến T4 và quay lại được.
- Các toa không chồng lấn, không có khe hở gây rơi/kẹt.
- Mỗi toa có đúng số lượng ghế/cửa theo layout đã duyệt.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-08.
- Cung cấp không gian thực cho P1-10, P1-12, P1-16 và các task Integration.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu scene đoàn tàu. Member B chỉ cung cấp yêu cầu vị trí logic/anchor, không sửa trực tiếp scene chính.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-10"></a>

## P1-10 · Marker NPC & điểm gameplay

_Place NPC markers & gameplay points_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: protagonist start marker = seat T1-04 (DL-206). Seat occupancy rule: DL-207 (counts TBD, [GD-13](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-13)).
> - TBD: "điểm người chơi đứng sau khi nhường ghế": Rev B's front-lane point no longer applies ([GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11)).
> - CONFIRMED approach / TBD location: the Ending 2 window viewpoint is one fixed scripted location (DL-216, [GD-12](../../Design/OPEN_QUESTIONS.md#gd-12)).
> - Chương's marker appears in this task although Chương is outside Prototype 1 scope (DL-102). A static marker only *(INFERRED)*.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Environment | Not set | P1-10 | Mô tả triển khai |

### Objective – Mục tiêu

Đặt các marker cho NPC quan trọng và các điểm gameplay theo GDD/Map đã duyệt.

### Detailed Description – Mô tả chi tiết

- Đặt marker cho protagonist spawn/ghế ban đầu, cô gái kẹp tóc hồng ở Toa 1, vị trí Chương, vị trí xuất hiện và dừng của Báo, điểm người chơi đứng sau khi nhường ghế.
- Đặt marker cho Tân ở Toa 2, Khánh ở Toa 3, bạn gái Khánh ở Toa 4 và các Window/Ending viewpoints cần thiết.
- Dùng ID rõ ràng, gắn nhãn tên/loại marker và phân biệt marker CONFIRMED với PROPOSED/TBD bằng màu hoặc thuộc tính.
- Với vị trí cụ thể chưa chốt trong GDD/Map, chỉ đặt placeholder có thể di chuyển; không tự coi tọa độ Map Rev B là duyệt cuối.

### Deliverables – Kết quả bàn giao

- Bảng marker ID và vị trí.
- Scene bốn toa có đầy đủ marker cần thiết cho prototype.

### Acceptance Criteria – Điều kiện nghiệm thu

- Marker quan trọng tồn tại, có ID duy nhất và đúng toa theo GDD.
- Các marker TBD/PROPOSED nhận diện được và dễ thay đổi.
- NPC/điểm tương tác quan trọng có thể quan sát được trong camera dự kiến.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-02, P1-08, P1-09.
- Được dùng bởi P1-29, P1-33–P1-38 và P1-40.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu vị trí marker trong scene; Member B định nghĩa marker ID logic cần hệ thống gọi.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-11"></a>

## P1-11 · Marker tĩnh Tân & Ánh Dương (tùy chọn)

_Place static markers for Tan & Anh Duong (optional)_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - PROPOSED (Rev B): Ánh Dương at T2-12 (alternatives T3-11, T4-03). Not approved ([ST-04](../../Design/OPEN_QUESTIONS.md#st-04)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Environment | Not set | P1-11 | Mô tả triển khai |

### Objective – Mục tiêu

Đặt marker tĩnh tùy chọn cho hai cameo Tân và Ánh Dương để kiểm tra bố cục hành khách.

### Detailed Description – Mô tả chi tiết

- Đặt placeholder Tân tại Toa 2 theo vị trí được đề xuất trong Map.
- Đặt placeholder Ánh Dương tại vị trí được GD/PM chọn; nếu chưa chốt thì marker phải được gắn nhãn TBD và không coi là vị trí chính thức.
- Hai marker chỉ phục vụ hiện diện nền trong Prototype 1; không triển khai tương tác, hội thoại, animation ambient hoặc phần thưởng.
- Bảo đảm marker không chặn lối đi và không nhận hover/click tương tác.

### Deliverables – Kết quả bàn giao

- Hai marker tĩnh tùy chọn trong scene.
- Ghi chú trạng thái vị trí đã xác nhận hoặc TBD.

### Acceptance Criteria – Điều kiện nghiệm thu

- Marker không chặn đường và không bị nhận diện là NPC tương tác.
- Nếu chưa chốt vị trí Ánh Dương, marker được đánh dấu rõ ràng là tạm.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-09 và quyết định vị trí tại P1-02/P1-10.
- Task tùy chọn, có thể bỏ qua mà không ảnh hưởng core playable slice.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A phụ trách marker môi trường. Không phát triển logic cameo thuộc phạm vi backlog MVP ngoài Prototype 1.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-12"></a>

## P1-12 · Player movement & collision

_Player movement & collision_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: movement is horizontal only. A = left, D = right, no depth movement; the player must be standing to move (DL-202, DL-203). This supersedes "WASD và phím mũi tên để di chuyển theo bốn hướng" and the W/S depth handling described below.
> - TBD: arrow-key mapping ([GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)).
>
> **[Added note – 2026-11-19, P1-05 working baseline]** PROVISIONAL: Left/Right arrows are alternative horizontal movement keys (DL-406). This resolves the arrow-key TBD above.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Player | Not set | P1-12 | Mô tả triển khai |

### Objective – Mục tiêu

Xây dựng khả năng di chuyển 2D của nhân vật chính và va chạm với môi trường.

### Detailed Description – Mô tả chi tiết

- Đọc input WASD và phím mũi tên để di chuyển theo bốn hướng theo quy tắc đã được duyệt.
- Trong layout side-view, xử lý W/S theo vùng di chuyển/làn chiều sâu đã chốt; không tự giả định nếu GD/PM chưa quyết định.
- Thiết lập tốc độ di chuyển tạm trong TuningConfig và hỗ trợ thay đổi sau playtest.
- Thiết lập collision với sàn, tường, ghế, đầu toa và các vật cản; xử lý đi chéo để không xuyên vật thể hoặc tăng tốc ngoài ý muốn.
- Tôn trọng GameState/InputLock để không di chuyển khi đang Dialogue, FocusView, StandingUp hoặc Ending.

### Deliverables – Kết quả bàn giao

- Player controller/prefab/actor có thể điều khiển.
- Thiết lập collision và tham số tốc độ có thể tinh chỉnh.

### Acceptance Criteria – Điều kiện nghiệm thu

- WASD và mũi tên hoạt động đúng hướng đã chốt.
- Nhân vật không xuyên tường/ghế và không rơi khỏi sàn.
- Có thể đi qua bốn toa sau khi scene được tích hợp.
- Không di chuyển khi input bị khóa.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-03, P1-04, P1-05, P1-06 và môi trường P1-08/P1-09.
- Liên kết với P1-13 và P1-14 để hoàn thiện state/seat behavior.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu movement và collision. Không tự quản lý seat occupancy; mọi thao tác ngồi/nhả ghế đi qua P1-18.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-13"></a>

## P1-13 · State Machine & Hold to Stand

_Player state machine & hold-to-stand_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: hold-to-stand uses **W** (configurable duration; BASELINE 0.45 s). **S** sits. The player must stand before moving (DL-203).
> - TBD: whether movement continues automatically after standing (the source sentence "Nếu vẫn giữ hướng sau khi đứng xong…" assumed direction keys) ([GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)).
> - PROVISIONAL: GameState owns global modes; the Player states Dialogue/FocusView/Ending follow GameState (DL-301).
>
> **[Added note – 2026-11-19, P1-05 working baseline]**
>
> - PROVISIONAL: the Up arrow is an alternative Stand input and Down arrow an alternative Sit input (DL-406).
> - PROVISIONAL: the hold is measured **in code** against the configurable value. The Input System Hold interaction is not used (DL-407).
> - PROVISIONAL: the Up arrow uses exactly the same hold-duration behaviour as W (DL-419).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Player | Not set | P1-13 | Mô tả triển khai |

### Objective – Mục tiêu

Quản lý state của nhân vật và quy tắc giữ phím để đứng dậy khi đang ngồi.

### Detailed Description – Mô tả chi tiết

- Triển khai các state cần dùng: Sitting, Standing, StandingUp, Moving, Interacting, Dialogue, FocusView và Ending; các state chưa có hành vi có thể được hỗ trợ ở mức chuyển trạng thái tối thiểu.
- Quản lý chuyển trạng thái hợp lệ, tránh trường hợp di chuyển và ngồi/đứng xảy ra đồng thời không mong muốn.
- Khi đang ngồi, bắt đầu bộ đếm Hold to Stand; nhả trước ngưỡng thì hủy, đạt ngưỡng thì yêu cầu đứng dậy.
- Dùng ngưỡng 0,45 giây và thời gian đứng dậy 0,5 giây dưới dạng PROPOSED/configurable. Nếu vẫn giữ hướng sau khi đứng xong, tiếp tục di chuyển theo hướng đó.
- Không kích hoạt Hold to Stand khi Dialogue, FocusView hoặc hệ thống khác đang khóa input.

### Deliverables – Kết quả bàn giao

- Player state machine và sơ đồ/chú thích chuyển trạng thái.
- Tham số HoldThreshold/StandUpDuration trong cấu hình.

### Acceptance Criteria – Điều kiện nghiệm thu

- Nhả trước ngưỡng không làm nhân vật đứng dậy.
- Giữ qua ngưỡng kích hoạt đúng một lần quá trình đứng dậy.
- Không có trạng thái xung đột hoặc input lọt qua khi bị khóa.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-03, P1-04, P1-06 và P1-12.
- Phối hợp P1-14 để xử lý pose/seat lifecycle.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu state và tư thế Player. P1-18 mới là nguồn sự thật của trạng thái ghế/occupant; Player không tự sửa SeatRegistry.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-14"></a>

## P1-14 · Player ngồi / đứng trên ghế

_Player sitting / standing on seats_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: the protagonist starts seated at T1-04 (DL-206). When giving up a seat the protagonist stands first, then the NPC sits (DL-208).
> - TBD: which seat S selects and whether click-to-sit remains ([GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Player | Not set | P1-14 | Mô tả triển khai |

### Objective – Mục tiêu

Điều khiển tư thế ngồi/đứng của nhân vật chính khi tương tác với ghế.

### Detailed Description – Mô tả chi tiết

- Khi SeatSystem xác nhận chiếm ghế thành công, đưa nhân vật tới Seat Anchor và chuyển pose/state sang Sitting.
- Khi được yêu cầu đứng dậy, phát/giả lập chuyển động đứng lên theo cấu hình và thông báo cho SeatSystem khi hoàn tất.
- Player chỉ phát tín hiệu “đã đứng dậy xong”; P1-18 chịu trách nhiệm Release/Transfer và cập nhật occupant. Player không tự nhả ghế hoặc tự đánh dấu ghế Free.
- Khi đang ngồi, Dialogue/Investigate không làm nhân vật tự đứng lên; khi đóng giao diện, nhân vật trở lại Sitting đúng ghế.
- Trong Greybox có thể dùng snap/pose placeholder thay vì animation hoàn chỉnh.

### Deliverables – Kết quả bàn giao

- Logic/pose ngồi và đứng của Player.
- Callback/event báo hoàn tất đứng dậy cho SeatSystem.

### Acceptance Criteria – Điều kiện nghiệm thu

- Player ngồi đúng Seat Anchor khi được SeatSystem chấp nhận.
- Kết thúc đứng dậy thì gửi tín hiệu hoàn tất; SeatSystem là nơi cập nhật ghế.
- Sau hội thoại khi đang ngồi, Player vẫn ở đúng ghế.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-13 và interface P1-06; tích hợp với P1-18.
- Tham chiếu GDD 5.4–5.8.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A phụ trách pose/state của Player. Member B/P1-18 quản lý occupancy, Release và Transfer. Hai task không được cùng thay đổi occupant.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-15"></a>

## P1-15 · Stamina System

_Stamina system_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Player | Not set | P1-15 | Mô tả triển khai |

### Objective – Mục tiêu

Triển khai Stamina và ảnh hưởng của Stamina đến tốc độ di chuyển/hồi phục.

### Detailed Description – Mô tả chi tiết

- Khởi tạo Stamina tối đa và ban đầu 100 theo giá trị PROPOSED trong GDD.
- Tiêu hao khi di chuyển (-0,8 điểm/giây) và khi đứng yên (-0,2 điểm/giây); hồi phục khi ngồi (+1 điểm/giây), các giá trị phải cấu hình được.
- Áp dụng các ngưỡng tốc độ: 31–100 là 100%, 11–30 là 80%, 0–10 là 60%; vẫn cho phép di chuyển khi Stamina thấp.
- Không tiêu hao/hồi phục trong Dialogue, FocusView và Ending theo GDD. Không cho phép giá trị vượt 0–100.
- Phát dữ liệu/sự kiện thay đổi để HUD đọc được.

### Deliverables – Kết quả bàn giao

- Stamina component/system.
- Các thông số configurable và event/property để HUD quan sát.

### Acceptance Criteria – Điều kiện nghiệm thu

- Stamina thay đổi đúng theo trạng thái di chuyển/đứng/ngồi.
- Giới hạn giá trị trong 0–100.
- Tốc độ thay đổi theo ba ngưỡng.
- Tạm dừng cập nhật khi mode yêu cầu.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-04, P1-07, P1-12, P1-13 và P1-14.
- Tích hợp cùng Player ở P1-44; HUD hiển thị ở P1-42.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu cơ chế Stamina gắn với Player. Member B không triển khai một bản Stamina độc lập trong hệ thống gameplay.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-16"></a>

## P1-16 · Camera Follow & Bounds

_Camera follow & bounds_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: horizontal follow only (no depth movement, DL-202). Dialogue Camera View is deferred (DL-217).
> - PROPOSED: camera frame 10.4 × 5.85u (Rev B).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Camera | Not set | P1-16 | Mô tả triển khai |

### Objective – Mục tiêu

Tạo camera gameplay cơ bản theo dõi Player và giới hạn trong đoàn tàu.

### Detailed Description – Mô tả chi tiết

- Thiết lập camera follow theo nhân vật chính, ưu tiên giữ Player và khu vực gameplay quan trọng trong khung nhìn.
- Giới hạn camera trong biên T1–T4 để không lộ vùng ngoài đoàn tàu.
- Điều chỉnh framing cho góc nhìn ngang; dùng kích thước khung theo Map Rev B chỉ khi được chấp thuận hoặc đánh dấu là PROPOSED.
- Kiểm tra camera khi nhân vật ngồi, đứng, đi qua connector và ở gần hai đầu đoàn tàu.
- Không triển khai chuyển camera cho FocusView/Ending trong task này; phần đó thuộc P1-17.

### Deliverables – Kết quả bàn giao

- Camera follow rig và giới hạn camera.
- Thông số framing/bounds có thể tinh chỉnh.

### Acceptance Criteria – Điều kiện nghiệm thu

- Camera theo dõi Player ổn định.
- Không lộ ra ngoài biên đoàn tàu.
- Không giật hoặc nhảy bất thường khi qua connector.
- Framing đủ để thấy nhân vật/khu vực cần tương tác.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-02, P1-04, P1-09 và Player P1-12.
- P1-17 mở rộng camera bằng override.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu logic camera. Member A cung cấp scene bounds/marker và gắn camera vào scene chính trong P1-44.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-17"></a>

## P1-17 · Camera Override

_Camera override_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED approach: the Ending 2 view is a fixed scripted window-view location; exact location TBD (DL-216, [GD-12](../../Design/OPEN_QUESTIONS.md#gd-12)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Camera | Not set | P1-17 | Mô tả triển khai |

### Objective – Mục tiêu

Cung cấp cơ chế chuyển camera tạm thời cho FocusView và các cảnh Ending rồi khôi phục góc nhìn trước đó.

### Detailed Description – Mô tả chi tiết

- Thiết kế API PushOverride/PopOverride hoặc cơ chế tương đương để một hệ thống yêu cầu camera nhìn vào mục tiêu/cảnh đặc biệt.
- Lưu trạng thái camera trước override và khôi phục đúng khi kết thúc FocusView/Ending, kể cả khi có nhiều override lồng nhau nếu thiết kế cần.
- Hỗ trợ điểm nhìn FocusView cho NPC/Spot và điểm nhìn qua cửa sổ cho Ending 2; góc camera Ending 1 theo dàn cảnh P1-37.
- Không tự quyết định khi nào Ending được kích hoạt; chỉ nhận yêu cầu trình bày từ logic gameplay.

### Deliverables – Kết quả bàn giao

- Camera override API và cấu hình target/transition.
- Tài liệu cách gọi/đóng override từ FocusView và Ending.

### Acceptance Criteria – Điều kiện nghiệm thu

- Mở override chuyển đúng target/camera view.
- Đóng override khôi phục camera trước đó.
- Không để camera mắc ở góc Focus/Ending sau khi cảnh kết thúc.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-16, P1-06 và các marker P1-10.
- Được dùng bởi P1-31, P1-37 và P1-38.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu điều khiển camera. Member A cung cấp vị trí target và nội dung hình ảnh; các task Story không tự sửa camera trực tiếp.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-18"></a>

## P1-18 · Seat System core

_Core seat system_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: only the gameplay row (12 seats per car) is in the SeatRegistry; the decorative row is not (DL-201).
> - CONFIRMED: initial state: protagonist on T1-04; most seats NPC-occupied, a few free per car (DL-206, DL-207; counts TBD, [GD-13](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-13)).
> - CONFIRMED: transfer order: protagonist stands first, then the NPC sits (DL-208).
> - TBD: whether `PlayerFirstSit` fires for the initial seat ([GD-09](../../Design/OPEN_QUESTIONS.md#gd-09)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-18 | Mô tả triển khai |

### Objective – Mục tiêu

Quản lý trạng thái và quyền chiếm dụng của toàn bộ ghế trên tàu.

### Detailed Description – Mô tả chi tiết

- Mỗi ghế có ID, Seat Anchor, toa, trạng thái và occupant; hỗ trợ các state Free, Occupied by Player, Occupied by NPC và Reserved.
- Tạo SeatRegistry để tra cứu ghế theo ID và cung cấp thao tác TryOccupy, Release và Transfer có kiểm tra hợp lệ.
- Bảo đảm việc chiếm ghế là nguyên tử: tại một thời điểm chỉ có một occupant; Transfer chỉ hoàn tất khi quy trình Player đứng dậy đã báo thành công theo P1-14.
- Phát SeatChanged và PlayerFirstSit; PlayerFirstSit chỉ phát một lần trong lượt chơi khi người chơi ngồi lần đầu.
- SeatSystem là nguồn sự thật về occupant; không giao quyền này cho Player hoặc Dialogue.

### Deliverables – Kết quả bàn giao

- SeatSystem/Seat component và SeatRegistry.
- API TryOccupy, Release, Transfer cùng sự kiện SeatChanged, PlayerFirstSit.
- Công cụ debug đơn giản để xem state/occupant nếu cần kiểm thử.

### Acceptance Criteria – Điều kiện nghiệm thu

- Ghế Free có thể được chiếm khi đủ điều kiện.
- Ghế Occupied/Reserved từ chối yêu cầu không hợp lệ.
- Không bao giờ có hai occupant trên cùng ghế hoặc một occupant chiếm đồng thời nhiều ghế trái phép.
- PlayerFirstSit chỉ phát đúng một lần.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-02, P1-06, P1-08/P1-09 và phối hợp P1-14.
- Dùng bởi P1-19/P1-20, P1-33 và các task tích hợp.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu trạng thái ghế và occupant. Member A sở hữu pose Player; khi Player đứng dậy xong, SeatSystem mới Release/Transfer.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-19"></a>

## P1-19 · Pointer Picking & Hover

_Pointer picking & hover_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: the decorative seat row is not interactive (DL-201). Background/cameo NPCs show no hover (GDD §5.2).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Interaction | Not set | P1-19 | Mô tả triển khai |

### Objective – Mục tiêu

Nhận diện chính xác đối tượng ngay dưới con trỏ chuột và hiển thị phản hồi Hover.

### Detailed Description – Mô tả chi tiết

- Triển khai pointer picking/raycast phù hợp engine 2D để xác định target dưới con trỏ: NPC tương tác, ghế và các target tương tác khác.
- Trả về đúng target được click; không tự chọn NPC gần nhất và không mở nội dung hội thoại trong task này.
- Hiển thị hover highlight đơn giản cho NPC có thể tương tác; Cameo và Background NPC không hiển thị highlight.
- Định nghĩa thứ tự ưu tiên khi vùng NPC và collider ghế chồng nhau để click cô gái đang ngồi không bị hiểu nhầm thành click ghế.
- Chỉ phát sự kiện/target selection sang P1-20.

### Deliverables – Kết quả bàn giao

- Pointer Picking/Interactable target component hoặc module.
- Hover feedback đơn giản và sự kiện target được trỏ/chọn.

### Acceptance Criteria – Điều kiện nghiệm thu

- Hover đúng NPC tương tác sẽ đổi màu/hiển thị highlight.
- Cameo không highlight.
- Khi hai target gần/chồng vùng, hệ thống nhận diện đúng target theo quy tắc ưu tiên.
- Không có nút E hoặc prompt E.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06, P1-09/P1-10 và có thể dùng ghế test từ P1-18.
- P1-20 xử lý range và dispatch.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu nhận diện target và hover event. P1-19 không kiểm tra range, không mở Dialogue và không hiển thị nội dung Too Far.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-20"></a>

## P1-20 · Range, Too Far & Click

_Interaction range, too-far feedback & click dispatch_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - TBD: interaction range conflict, 1.5× character width (GDD/handoff) vs r ≈ 3.4u (Rev B), and seat-click edge cases ([GD-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Interaction | Not set | P1-20 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm tra phạm vi tương tác và quyết định dispatch click tới đúng handler hoặc hiển thị thông báo quá xa.

### Detailed Description – Mô tả chi tiết

- Nhận target đã được P1-19 xác định, kiểm tra target có tương tác được và game có đang cho phép input hay không.
- Tính khoảng cách từ Player hoặc InteractionOrigin/Seat Anchor khi đang ngồi; giá trị ban đầu 1,5 lần chiều rộng nhân vật là PROPOSED và cần kiểm thử sau Greybox.
- Không cho tương tác xuyên qua vật cản lớn nếu có kiểm tra line-of-sight phù hợp.
- Nếu đủ gần, gửi yêu cầu tới handler đúng của target (NPC hoặc ghế). Nếu quá xa, yêu cầu UI hiển thị chính xác “Nhân vật đang ở quá xa.”; không tự di chuyển nhân vật tới target.
- Không tự chọn NPC khác khi target đã click không hợp lệ.

### Deliverables – Kết quả bàn giao

- Interaction range/dispatch logic.
- Kết nối tới Seat handler, NPC handler và Notification UI.

### Acceptance Criteria – Điều kiện nghiệm thu

- Click đúng NPC trong tầm mở handler của NPC đó.
- Click ngoài tầm không mở tương tác và gọi thông báo Too Far.
- Không tự chọn NPC gần nhất hoặc target khác.
- Input bị khóa thì click không kích hoạt tương tác mới.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06, P1-07, P1-18, P1-19 và P1-21.
- Range cuối cùng cần được điều chỉnh sau khi có Greybox.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu quyết định tương tác/range/dispatch. P1-19 chỉ chọn target; P1-21 chỉ trình bày thông báo, không quyết định logic.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-21"></a>

## P1-21 · UI Foundation & Notification

_UI foundation & notifications_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Prototype 1 UI is a functional prototype/mockup; readability and interaction come before polish (DL-218). Applies to P1-21 – P1-23, P1-31, P1-42, P1-43.
> - PROVISIONAL: uGUI + TextMeshPro (DL-304). Vietnamese font still to be chosen ([TA-06](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-06)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-21 | Mô tả triển khai |

### Objective – Mục tiêu

Tạo nền tảng UI tối thiểu và hệ thống thông báo dùng chung cho Prototype 1.

### Detailed Description – Mô tả chi tiết

- Thiết lập UI root/canvas và quy tắc hiển thị phù hợp độ phân giải PC; bảo đảm khu vực UI không che mất vùng click gameplay ngoài ý muốn.
- Chọn font hỗ trợ đầy đủ tiếng Việt có dấu; kiểm tra chữ, dấu câu và dấu ba chấm trong các đoạn hội thoại.
- Tạo component Notification/Toast dùng chung cho thông báo Too Far, mở khóa thông tin và kết quả hành động.
- Too Far hiển thị đúng câu “Nhân vật đang ở quá xa.”; thời gian khoảng 1,2 giây là PROPOSED/configurable.
- UI không tự quyết định điều kiện gameplay; chỉ nhận event/data từ hệ thống logic.

### Deliverables – Kết quả bàn giao

- UI root/layout nền tảng.
- Notification/Toast component và style Greybox.
- Font test tiếng Việt.

### Acceptance Criteria – Điều kiện nghiệm thu

- UI hiển thị đúng trong game window/build.
- Tiếng Việt không lỗi font/mất dấu.
- Toast xuất hiện và tự ẩn theo cấu hình.
- Click vào UI không xuyên xuống NPC/ghế bên dưới.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-05, P1-04 và kết nối với P1-20, P1-22, P1-23, P1-42/P1-43.
- Không cần final art.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu trình bày UI. Member B gửi mã thông báo và dữ liệu; UI không tự tính range, flag hoặc Merit.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-22"></a>

## P1-22 · Dialogue Box & Choice UI

_Dialogue box & choice UI_

> **[Added note – 2026-11-19, P1-05 working baseline]** Not part of the source text.
>
> - The source requirement below applies unchanged: dialogue advances with **click, Space or Enter** (DL-112, DL-417). An earlier same-day
>   proposal (DL-406, Enter as UI Submit only) was withdrawn. Choices remain left-click. UI Submit has no Enter binding, so Enter is not handled twice.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-22 | Mô tả triển khai |

### Objective – Mục tiêu

Xây dựng hộp thoại và danh sách lựa chọn để người chơi đọc và phản hồi.

### Detailed Description – Mô tả chi tiết

- Hiển thị tên người nói, nội dung thoại, chỉ báo tiếp tục và khu vực lựa chọn.
- Hỗ trợ nhiều hộp thoại liên tiếp; không tự động chuyển hộp khi chưa có input.
- Cho phép chuyển hộp thoại bằng click, Space hoặc Enter; lựa chọn được chọn bằng click chuột trái.
- Ẩn/hiện danh sách lựa chọn theo dữ liệu DialogueRunner cung cấp; không tự đánh giá condition/flag trong UI.
- Khi Dialogue đang mở, UI phải nhận input trước và ngăn click xuyên xuống gameplay.

### Deliverables – Kết quả bàn giao

- Dialogue Box view, Choice list view và các binding/event cần thiết.
- Giao diện Greybox hỗ trợ tiếng Việt.

### Acceptance Criteria – Điều kiện nghiệm thu

- Hiện đúng speaker/text và nhiều hộp liên tiếp.
- Không tự chuyển hộp.
- Choice hiển thị theo dữ liệu, click chọn đúng option.
- Không có input leakage xuống scene.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-21, P1-24 và P1-25; phối hợp P1-07 để khóa input.
- Lời thoại lấy từ data, không hard-code lại trong UI.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu hiển thị và tương tác UI. Member B sở hữu luồng hội thoại, node và điều kiện lựa chọn.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-23"></a>

## P1-23 · Thought UI

_Thought UI_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-23 | Mô tả triển khai |

### Objective – Mục tiêu

Hiển thị suy nghĩ nội tâm của nhân vật chính sau các hành động hoặc phát hiện.

### Detailed Description – Mô tả chi tiết

- Tạo Thought UI riêng hoặc component tái sử dụng để hiển thị câu suy nghĩ do dữ liệu hội thoại/Spot gửi tới.
- Hiển thị nội dung tiếng Việt chính xác, phân biệt với lời nói của NPC và không biến suy nghĩ thành lựa chọn của người chơi.
- Cung cấp cách đóng/tiếp tục theo luồng UI đã thống nhất; nếu GDD chưa chốt thời lượng/kiểu đóng thì để config hoặc hỏi GD/PM.
- Có thể dùng cho suy nghĩ sau khi nhường ghế, phát hiện manh mối hoặc kết quả hành động.

### Deliverables – Kết quả bàn giao

- Thought UI component và API nhận nội dung.
- Tích hợp event để mở/đóng từ Dialogue/Investigate/EventDirector.

### Acceptance Criteria – Điều kiện nghiệm thu

- Hiển thị đúng text do nguồn gửi tới.
- Không nhầm tên người nói và không tự sửa nội dung.
- Đóng xong trả người chơi về mode/state trước đó.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-21, P1-24/P1-25 và P1-30/P1-32.
- Không tự đặt câu thoại mới nếu chưa được duyệt.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu presentation. Member B cung cấp text và quyết định thời điểm hiển thị; UI không tự ghi Story Flag/Merit.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-24"></a>

## P1-24 · Dữ liệu hội thoại & Loader

_Dialogue data & loader_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - The approved dialogue text is now available in `Documentation/Source/GDD - Ngày 1.docx` (§8.1 Báo, §8.8 Khánh, §8.9 girlfriend, §9.1 Ending 1).
> - PROVISIONAL: ScriptableObjects for configurable gameplay data (DL-303). Dialogue file format TBD ([TA-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-05)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-24 | Mô tả triển khai |

### Objective – Mục tiêu

Định nghĩa định dạng dữ liệu hội thoại và cơ chế tải dữ liệu để có thể nhập nội dung cho nhiều NPC.

### Detailed Description – Mô tả chi tiết

- Thiết kế schema cho dialogue node: ID, speaker, text, next node, choices; mỗi choice có điều kiện (condition) và hiệu ứng (effects/commands) khi được chọn.
- Hỗ trợ các hiệu ứng cần thiết như set Story Flag, award Merit qua award ID và gọi command đã đăng ký; không chứa logic thế giới phức tạp trong text data.
- Tạo loader đọc dữ liệu, kiểm tra trường bắt buộc, ID trùng, node đích không tồn tại và lỗi cấu trúc.
- Tách nội dung khỏi code để thêm Báo và Khánh mà không viết lại DialogueRunner; giữ nguyên chính xác tiếng Việt, dấu câu và dấu ba chấm đã duyệt.

### Deliverables – Kết quả bàn giao

- Schema/tài liệu format dialogue.
- Dialogue data loader và bộ dữ liệu mẫu kiểm tra.
- Quy tắc validation/error reporting.

### Acceptance Criteria – Điều kiện nghiệm thu

- Loader đọc được node và choice hợp lệ.
- Báo lỗi rõ ràng với ID/field sai.
- Không thay đổi nội dung thoại đã duyệt.
- Cấu trúc có thể tái sử dụng cho Báo và Khánh.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06 và P1-05; phối hợp P1-25/P1-26/P1-27/P1-28.
- Dữ liệu Báo cụ thể nằm tại P1-32; dữ liệu Khánh tại P1-34.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu schema và loader. Member A chỉ tiêu thụ event/data để hiển thị, không tự định nghĩa một định dạng dialogue riêng.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-25"></a>

## P1-25 · Dialogue Runner

_Dialogue runner_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-25 | Mô tả triển khai |

### Objective – Mục tiêu

Chạy hội thoại theo dữ liệu, điều khiển chuyển node và xử lý lựa chọn của người chơi.

### Detailed Description – Mô tả chi tiết

- Cung cấp các thao tác Start, Advance, Choose và End hoặc tương đương.
- Khi bắt đầu, lưu context NPC và state gameplay trước đó, khóa input qua GameState và yêu cầu UI hiển thị node hiện tại.
- Khi tiếp tục, chuyển tới node tiếp theo; khi hiển thị choices, lọc theo condition lấy từ StoryState.
- Khi người chơi chọn option, thực thi effects/command qua các hệ thống sở hữu tương ứng (StoryState, Merit, EventDirector), sau đó tiếp tục hoặc kết thúc hội thoại.
- Khi kết thúc, giải phóng input lock và khôi phục state trước đó, gồm trường hợp người chơi đang ngồi.

### Deliverables – Kết quả bàn giao

- DialogueRunner module.
- Event/API kết nối Dialogue UI, StoryState, Merit và EventDirector.
- Test dialogue nhỏ dùng dữ liệu giả.

### Acceptance Criteria – Điều kiện nghiệm thu

- Có thể chạy nhiều node liên tiếp.
- Choice có condition sai không hiển thị.
- Effect chỉ chạy khi option được chọn.
- Kết thúc hội thoại không làm mất ghế hoặc kẹt InputLock.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06, P1-07, P1-22, P1-24 và interface P1-26/P1-27/P1-28.
- Không chứa nội dung cụ thể của Báo/Khánh trong code lõi.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu logic luồng hội thoại. Member A sở hữu view; EventDirector xử lý hành động thế giới chứ không sở hữu lời thoại.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-26"></a>

## P1-26 · StoryState & Flags

_StoryState & flags_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-26 | Mô tả triển khai |

### Objective – Mục tiêu

Tạo nguồn dữ liệu duy nhất cho Story Flags và đánh giá điều kiện phân nhánh.

### Detailed Description – Mô tả chi tiết

- Quản lý danh sách Flag ID đã được xác định trong GDD, gồm các flag của Báo và Khánh/bạn gái có liên quan Prototype 1.
- Cung cấp Get/Set, sự kiện Changed và bộ đánh giá biểu thức điều kiện AND/OR/NOT để DialogueRunner lọc lựa chọn.
- Phân biệt flag đã khám phá thông tin với flag kết quả ending; không suy diễn một flag từ việc người chơi mở hội thoại nếu chưa có rule.
- Không tự thêm flag mới cho nội dung TBD (ví dụ biết bạn gái đang ở toa khác) trước khi GD/PM xác nhận; ghi lại vấn đề cần quyết định.
- Dữ liệu có thể lưu trong phiên chơi; lưu tiến trình dài hạn không thuộc yêu cầu Prototype 1 nếu chưa được chỉ định.

### Deliverables – Kết quả bàn giao

- StoryState module và danh mục Flag ID.
- Condition evaluator và event khi flag thay đổi.

### Acceptance Criteria – Điều kiện nghiệm thu

- Set/Get flag hoạt động ổn định.
- Điều kiện AND/OR/NOT trả kết quả đúng.
- Chỉ dùng flag có nguồn/duyệt; các flag TBD được ghi chú chứ không tự tạo.
- Có thể debug trạng thái flag.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06 và danh sách flag GDD; tích hợp P1-24/P1-25/P1-34/P1-35/P1-36.
- Flag chi tiết dùng trong từng tuyến phải do task story cung cấp.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu dữ liệu và điều kiện StoryState. DialogueRunner đọc/ra lệnh thay đổi qua API; UI không tự sửa flag.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-27"></a>

## P1-27 · Merit Ledger

_Merit ledger_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - BASELINE FOR TESTING: all Merit values are initial testing baselines, not final balance (DL-213).
> - CONFIRMED: Ending 2's +1 is awarded when "Thôi, đừng buồn" is chosen, even if the scene never plays (DL-214). This overrides the acceptance criterion "Ending 2 +1 chỉ ghi một lần khi thực sự kích hoạt" below. Edge cases: [ST-06](../../Design/OPEN_QUESTIONS.md#st-06).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-27 | Mô tả triển khai |

### Objective – Mục tiêu

Ghi nhận Công đức theo từng hành động, ngăn tính điểm lặp và cung cấp tổng điểm cho Day Result.

### Detailed Description – Mô tả chi tiết

- Tạo Merit Ledger lưu các award theo award ID, số điểm và trạng thái đã ghi nhận.
- Tính Daily Merit = Total Merit Earned - Total Merit Lost; lấy giá trị hành động từ cấu hình/bảng Merit đã được duyệt.
- Mỗi award ID chỉ được cộng/trừ một lần; mở lại hội thoại, xem lại cảnh hoặc điều tra lại không được tính thêm.
- Prototype 1 gồm các điểm chính: nhường ghế Báo +1, Ending 1 +3, Ending 2 +1 theo quyết định GD/PM. Các giá trị khác nằm ngoài tuyến prototype hiện tại.
- Investigate không tự cộng điểm; không xử lý phần thưởng cụ thể trong Merit Ledger.

### Deliverables – Kết quả bàn giao

- Merit Ledger module.
- API AwardOnce/Total/Breakdown hoặc tương đương.
- Bảng award ID/value cho nội dung Prototype 1.

### Acceptance Criteria – Điều kiện nghiệm thu

- Một award ID chỉ được ghi nhận một lần.
- Tổng earned/lost và Daily Merit đúng.
- Ending 2 +1 chỉ ghi một lần khi thực sự kích hoạt theo quyết định đã chốt.
- Không tự cộng điểm cho Spot hoặc mở lại thoại.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-04/P1-06 và P1-26; được gọi bởi P1-33, P1-36 và P1-41.
- Ngưỡng thưởng 7 là luật Reward Eligibility, không thuộc Merit Ledger.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu ledger và logic cộng điểm. Story tasks chỉ gọi award ID; không tự tăng biến điểm trực tiếp.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-28"></a>

## P1-28 · EventDirector

_EventDirector_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: the Báo event is triggered when Báo boards at the station after Bến Thành; he then approaches T1-04 and starts the event automatically (DL-209). This replaces "Lắng nghe các sự kiện hệ thống như PlayerFirstSit để kích hoạt sự kiện Báo".
> - TBD: edge cases and Báo's entry point ([GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11)).
>
> **[Added note – CONFIRMED / PROVISIONAL, 2026-11-21]** Not part of the source text.
>
> - CONFIRMED (DL-473): choice effects that start a transition (seat transfer, NPC leaving, opening Investigate, showing a thought) run after `DialogueEnded`; the command handler only records the request.
> - PROVISIONAL (DL-474): until P1-40 exists, a temporary station-arrival stub reports station index 1; P1-40 later replaces it with its `StationArrived(int)` event, without changing the Báo condition.
> - ~~PROPOSED: `EventRunState` (NotRun / Running / Done) in the v1.4 draft (SHARED_INTERFACES §12); command IDs in [TA-19](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-19) item 4.~~ *Superseded 2026-11-21:* CONFIRMED: `EventRunState` in v1.4, frozen (DL-480); command IDs `BAO_GIVE_SEAT`, `BAO_LEAVE`, `OPEN_INVESTIGATE`, `SHOW_THOUGHT` (DL-481); safety steps and configurable timeouts (DL-484).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-28 | Mô tả triển khai |

### Objective – Mục tiêu

Điều phối sự kiện gameplay/NPC theo trigger và quản lý trạng thái đã kích hoạt.

### Detailed Description – Mô tả chi tiết

- Tạo nơi đăng ký event ID, trigger, điều kiện, trạng thái chưa chạy/đang chạy/đã hoàn thành và command handler.
- Lắng nghe các sự kiện hệ thống như PlayerFirstSit để kích hoạt sự kiện Báo đúng một lần.
- Gửi yêu cầu NPC mover di chuyển, DialogueRunner mở hội thoại, SeatSystem chuyển ghế hoặc StoryState cập nhật theo command.
- Tách câu hỏi “khi nào sự kiện xảy ra” khỏi “NPC di chuyển thế nào” và khỏi “nội dung thoại là gì”.
- Không tự đặt timestamp cho NPC Event Schedule chưa chốt; các sự kiện Quân/anh công nhân đầy đủ nằm ngoài Prototype 1.

### Deliverables – Kết quả bàn giao

- EventDirector module.
- Đăng ký event/trigger/command mẫu cho Báo.
- Debug log trạng thái event.

### Acceptance Criteria – Điều kiện nghiệm thu

- Sự kiện Báo kích hoạt theo điều kiện đã duyệt và không chạy lặp.
- Command gọi đúng hệ thống phụ trách.
- Không tự kích hoạt nội dung ngoài phạm vi Prototype 1.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06, P1-07, P1-18, P1-25, P1-26/P1-27 và P1-29.
- P1-33 định nghĩa flow cụ thể của Báo.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu điều kiện/kích hoạt event. Member A sở hữu chuyển động NPC placeholder tại P1-29; EventDirector không chứa animation/path movement.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-29"></a>

## P1-29 · NPC Mover

_NPC movement_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Gameplay | Not set | P1-29 | Mô tả triển khai |

### Objective – Mục tiêu

Tạo khả năng di chuyển placeholder cho NPC giữa các marker/Seat Anchor.

### Detailed Description – Mô tả chi tiết

- Cho phép NPC di chuyển từ marker xuất phát tới điểm dừng/Seat Anchor hoặc rời khỏi khu vực theo lệnh.
- Trong Greybox có thể dùng di chuyển thẳng, nội suy vị trí hoặc bước đi đơn giản; không yêu cầu pathfinding/animation hoàn chỉnh.
- Có trạng thái di chuyển, đến đích và dừng; tránh NPC bị kẹt ở collider hoặc đứng chắn toàn bộ lối đi.
- Khi NPC nhận ghế, đặt đúng vào Seat Anchor và thông báo hoàn tất cho logic tương ứng.
- Không tự quyết định thời điểm NPC xuất hiện hay đi; thời điểm do EventDirector quản lý.

### Deliverables – Kết quả bàn giao

- NPC Mover component/module.
- API MoveTo/Stop/OnArrived hoặc tương đương.
- Placeholder NPC có thể di chuyển giữa marker.

### Acceptance Criteria – Điều kiện nghiệm thu

- NPC tới đúng marker đích và dừng.
- Không xuyên qua vật cản lớn hoặc chặn hành lang ngoài chủ đích.
- Có sự kiện hoàn tất để EventDirector/SeatSystem tiếp tục luồng.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-09/P1-10 và P1-06; được gọi bởi P1-28/P1-33.
- Không cần final animation.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu chuyển động/hiển thị NPC. Member B sở hữu điều kiện sự kiện và phát lệnh; NPC Mover không tự quyết định event.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-30"></a>

## P1-30 · Investigate Logic

_Investigate logic_

> **[Added note – CONFIRMED, 2026-11-21]** Not part of the source text.
>
> - CONFIRMED (DL-471, user rule; no source defines attempts): an incorrect investigation consumes one investigation attempt, gives no clue, does not change Merit, and its result is neutral and factual; a correct investigation reveals its intended clue. No large turn system.
> - ~~PROPOSED / TBD: what counts as incorrect for Báo, the attempt budget, the counter's scope and the behaviour at zero ([GD-16](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-16)).~~ *Superseded by DL-478 (2026-11-21):* CONFIRMED: incorrect = 1 attempt, correct = 0; an investigated spot cannot be investigated again; at zero only non-clue spots are blocked (the clue stays investigable). Báo, verified against GDD §8.1: Trang phục and Băng keo trên mặt are not clues, Đồng hồ is the clue. Budget 2: BASELINE FOR TESTING, configurable. The early-release rule below is unchanged (cancel, no effect, no attempt used).
> - ~~PROPOSED: API `IInvestigateSession` / `SpotState` / `SpotResult` in the v1.4 draft (SHARED_INTERFACES §12).~~ *Superseded 2026-11-21:* CONFIRMED: the API is in v1.4, frozen (DL-480); `SpotState` has `Unseen`, `Available`, `Investigated` only (Connected out of scope).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-30 | Mô tả triển khai |

### Objective – Mục tiêu

Xử lý logic Investigate độc lập với phần trình bày Focus View.

### Detailed Description – Mô tả chi tiết

- Quản lý phiên Investigate bắt đầu từ NPC/context, danh sách Spot có thể điều tra và trạng thái Unseen, Available, Investigated, Connected.
- Nhận thao tác giữ Spot, đo thời gian thực tế; mốc 0,4 giây theo GDD phải để cấu hình. Nhả trước ngưỡng thì hủy, không áp dụng effect.
- Khi hoàn thành, phát kết quả Spot, thought text và effects/flags tương ứng qua StoryState/Dialogue; không tự cộng Merit.
- Quản lý đóng Focus View/ESC và yêu cầu khôi phục state gameplay trước đó, kể cả khi người chơi đang ngồi.
- Không sở hữu UI tiến trình hoặc dữ liệu cụ thể của Báo.

### Deliverables – Kết quả bàn giao

- Investigate logic module.
- API Start/BeginHold/Cancel/Complete/Exit hoặc tương đương.
- Quy tắc trạng thái Spot.

### Acceptance Criteria – Điều kiện nghiệm thu

- Giữ đủ thời gian thì Spot hoàn thành một lần.
- Nhả sớm thì hủy và không ghi flag.
- Khi hoàn thành, effects đúng và không cộng Merit tự động.
- Thoát điều tra trả người chơi về state trước đó.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-06, P1-07, P1-23, P1-26 và P1-31.
- P1-32 cung cấp dữ liệu Spot Báo.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu quy tắc, timer và kết quả Investigate. Member A sở hữu Focus View/Spot presentation. Dữ liệu cụ thể của Báo do P1-32 cung cấp.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-31"></a>

## P1-31 · Focus View & Spot

_Focus view & investigate spots_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-31 | Mô tả triển khai |

### Objective – Mục tiêu

Dựng giao diện và trình bày Focus View để người chơi nhận biết và chọn các Spot điều tra.

### Detailed Description – Mô tả chi tiết

- Tạo layout Focus View làm nổi NPC/đối tượng đang được xem; có thể làm mờ/giảm độ nổi background ở mức Greybox.
- Hiển thị các vùng Spot có thể chọn, highlight Spot đang được trỏ tới và thanh tiến trình khi người chơi giữ chuột.
- Nhận trạng thái/tiến trình từ P1-30 và render; không tự đo thời gian giữ, tự đánh dấu Spot hoàn thành hoặc tự ghi Story Flag.
- Hiển thị tutorial lần đầu nếu được cung cấp từ dữ liệu; cung cấp hiển thị thoát bằng ESC và khôi phục UI/game view.
- Dùng vị trí Spot do data cung cấp, không hard-code tọa độ riêng cho mọi nhân vật.

### Deliverables – Kết quả bàn giao

- Focus View UI/presentation.
- Spot highlight, hold progress bar và trạng thái hiển thị.
- Kết nối với Camera Override khi cần.

### Acceptance Criteria – Điều kiện nghiệm thu

- Spot có thể nhận diện và chọn được bằng chuột.
- Thanh tiến trình phản ánh trạng thái P1-30.
- Đóng Focus View không làm UI/camera bị kẹt.
- Không tự ghi StoryState/Merit.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-17, P1-21, P1-23 và P1-30.
- P1-32 cung cấp dữ liệu/định vị Spot của Báo.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu presentation. Member B sở hữu logic giữ Spot và kết quả; P1-31 chỉ hiển thị trạng thái được gửi tới.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-32"></a>

## P1-32 · Báo: dữ liệu & Spot

_Bao: dialogue data & investigate spots_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - The GDD §8.1 text referenced below is now in `Documentation/Source/GDD - Ngày 1.docx`. Lines about Quân in §8.1 are out of Prototype 1 scope (DL-102).
>
> **[Added note – CONFIRMED / PROVISIONAL, 2026-11-21]** Not part of the source text.
>
> - CONFIRMED: two dialogue files `D1_BAO_INTRO` / `D1_BAO_REQUEST`, speaker `NVC` (DL-475); option A carries **no** SetFlag / AwardMerit effect, only the `BAO_GIVE_SEAT` command (DL-481, DL-483); spot classification verified against GDD §8.1 (Trang phục, Băng keo trên mặt: not clues; Đồng hồ: the clue) (DL-478).
> - PROVISIONAL (DL-477): spot data as JSON in `Data/Investigate/`, dialogue in `Data/Dialogue/`; tutorial banner and the "300m trong ngày hôm nay." info line shown by Focus View.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Story | Not set | P1-32 | Mô tả triển khai |

### Objective – Mục tiêu

Chuẩn bị toàn bộ dữ liệu hội thoại và ba Spot Investigate của Báo theo GDD.

### Detailed Description – Mô tả chi tiết

- Nhập dữ liệu hội thoại Báo và các lựa chọn nhường ghế, từ chối, Investigate theo nguyên văn GDD 8.1; không sửa câu chữ đã duyệt.
- Tạo ba Spot theo GDD: Spot 1 – Trang phục, thought “Quần áo của anh ta khá đẹp đấy chứ.”; Spot 2 – Băng keo trên mặt, thought “Có vẻ anh ta vừa bị thương.”; Spot 3 – Đồng hồ, hiển thị “300m trong ngày hôm nay” và thought “Oh sh... Chưa được 1/10 những gì anh ta kể.”
- Khi Spot đồng hồ hoàn tất, yêu cầu đặt D1_BAO_WATCH_FOUND = TRUE; hai Spot còn lại chỉ hiện suy nghĩ, không mở lựa chọn mới. Lần đầu vào Investigate cần hiển thị tutorial đúng câu trong GDD: “Bạn có thể chọn Investigate để quan sát kĩ hơn về nhân vật này.”
- Gắn điều kiện để lựa chọn vạch trần chỉ xuất hiện sau khi tìm thấy đồng hồ; dữ liệu chỉ mô tả nội dung/hiệu ứng, không tự điều phối NPC nhận ghế.
- Dùng ID Spot riêng, tránh trùng giữa các NPC sau này.

### Deliverables – Kết quả bàn giao

- File dữ liệu dialogue Báo.
- Dữ liệu ba Spot với ID, vùng tương tác, thời gian giữ, thought text và effects.
- Danh sách câu thoại/hiệu ứng được đối chiếu với GDD.

### Acceptance Criteria – Điều kiện nghiệm thu

- Ba Spot được tải và hiển thị đúng.
- Spot đồng hồ hiện thông tin 300m và mở lựa chọn vạch trần bằng flag.
- Spot trang phục/băng keo không mở option mới.
- Lời thoại/suy nghĩ khớp nội dung đã duyệt.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-24, P1-26, P1-30 và P1-31.
- P1-33 sử dụng dữ liệu này trong event flow.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu dữ liệu nội dung/flag của Báo. Member A chỉ trình bày Spot theo data; P1-32 không tự quyết định seat transfer/movement.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-33"></a>

## P1-33 · Báo: Event Flow

_Bao: event flow_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: start condition: Báo boards at the station after Bến Thành and starts the event automatically at T1-04 (DL-209); this answers "điều kiện ngồi đầu tiên đã được GD/PM chốt".
> - CONFIRMED: Branch A order: protagonist stands first, then Báo sits (DL-208). Merit +1 is BASELINE FOR TESTING (DL-213).
> - TBD: edge cases and staging ([GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11)). *→ Resolved 2026-11-21 by DL-482 (see the note below).*
>
> **[Added note – CONFIRMED / PROVISIONAL, 2026-11-21]** Not part of the source text.
>
> - CONFIRMED (DL-483): for Branch A, `D1_BAO_SEAT_GIVEN` and Merit +1 (`D1_MERIT_BAO_SEAT_GIVEN`) are recorded **only after `CompleteTransfer` returns `Accepted`**, not when option A is selected. A failed transfer or an abort before that records neither. No StoryState/Merit rollback system; premature writes are prevented. This specifies *when* "flag D1_BAO_SEAT_GIVEN và Merit +1" below happen.
> - PROVISIONAL (DL-482): Báo goes to the seat the player currently occupies (waits while the player stands), enters at the nearest door of the player's car, the approach and transfer run in Cutscene mode, the player stays where the stand-up ended, Báo leaves to a connector and is hidden. Recovery and safety steps: DL-476, DL-479, DL-484.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Story | Not set | P1-33 | Mô tả triển khai |

### Objective – Mục tiêu

Triển khai trọn luồng sự kiện xin ghế đầu tiên của Báo và các nhánh được GDD quy định.

### Detailed Description – Mô tả chi tiết

- Kích hoạt Báo sau điều kiện ngồi đầu tiên đã được GD/PM chốt; Báo luôn là NPC xin ghế đầu tiên trong prototype.
- Báo di chuyển tới điểm xin ghế và mở dialogue. Nhánh A: người chơi nhường ghế, NPC nhận ghế, Player đứng dậy, flag D1_BAO_SEAT_GIVEN và Merit +1.
- Nhánh B: người chơi từ chối, Player tiếp tục ngồi, Báo rời đi, flag D1_BAO_SEAT_REFUSED và Merit 0.
- Nhánh C: mở Investigate; sau khi điều tra đồng hồ và có D1_BAO_WATCH_FOUND thì mới hiện lựa chọn vạch trần. Khi vạch trần, Báo rời đi, Player giữ ghế, đặt D1_BAO_EXPOSED và Merit không đổi.
- Bảo đảm mỗi nhánh/event chỉ chạy một lần và SeatSystem là nơi quyết định occupant. Không triển khai đầy đủ sự kiện Quân trong task này.

### Deliverables – Kết quả bàn giao

- Event flow Báo nối với EventDirector, DialogueRunner, SeatSystem, NPC Mover, Investigate và Merit.
- Test path cho nhánh A/B/C/Expose.

### Acceptance Criteria – Điều kiện nghiệm thu

- Báo là event xin ghế đầu tiên và không kích hoạt lặp.
- Nhánh A/B cập nhật ghế, state, flag, Merit đúng.
- Nhánh C chỉ mở Investigate; Expose chỉ có sau flag đồng hồ.
- Expose không nhường ghế và không cộng/trừ Merit.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-18–P1-20, P1-24–P1-30, P1-32 và P1-29.
- Điều kiện khởi đầu cần P1-03 xác nhận.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu event rules/branches và command. Member A sở hữu NPC movement, Player pose và scene marker; không để EventFlow tự thay đổi occupant.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-34"></a>

## P1-34 · Khánh & bạn gái: dữ liệu

_Khanh & girlfriend: dialogue data_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - The GDD §8.8 – §8.9 text is now in `Documentation/Source/GDD - Ngày 1.docx`.
> - CONFIRMED: composite flags per GDD §9.2/§10.4 (DL-123): `D1_KHANH_STORY_DISCOVERED` = PROPOSAL_INFO OR MEETING_INFO; `D1_GF_STORY_DISCOVERED` = GF_MEETING_INFO OR GF_STUDY_ABROAD OR GF_BREAKUP_INTENT.
> - CONFIRMED: `D1_KHANH_CONNECTED` (GDD §10.4) is the intended connection flag; what sets it is TBD (DL-215, [ST-01](../../Design/OPEN_QUESTIONS.md#st-01)). This addresses the TBD "người chơi biết bạn gái đang ở toa khác" below without inventing a new flag ID.
> - TBD: [ST-07](../../Design/OPEN_QUESTIONS.md#st-07) (proposal-plan knowledge vs flag), [ST-08](../../Design/OPEN_QUESTIONS.md#st-08) (dismissive branch).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Story | Not set | P1-34 | Mô tả triển khai |

### Objective – Mục tiêu

Chuẩn bị dữ liệu hội thoại cho Khánh và bạn gái Khánh, cùng các Story Flag được phát sinh khi khám phá.

### Detailed Description – Mô tả chi tiết

- Nhập các lựa chọn/hội thoại Khánh theo GDD: hỏi về bó hoa/kế hoạch cầu hôn, thời gian và địa điểm; giữ nguyên text đã duyệt.
- Sau lựa chọn “Thời gian...”, đặt D1_KHANH_PROPOSAL_INFO = TRUE. Sau lựa chọn “Địa điểm...”, đặt D1_KHANH_MEETING_INFO = TRUE.
- Nhập tương tác bạn gái Khánh: chào hỏi, hỏi cuộc hẹn An Phú, hỏi tâm trạng; ghi D1_GF_MEETING_INFO, D1_GF_STUDY_ABROAD và D1_GF_BREAKUP_INTENT đúng theo từng đoạn hội thoại.
- Xác định điều kiện tạo các flag tổng hợp D1_KHANH_STORY_DISCOVERED và D1_GF_STORY_DISCOVERED theo dữ liệu đã có trong GDD/được GD xác nhận.
- Ghi rõ câu hỏi TBD về flag “người chơi biết bạn gái đang ở toa khác”; không tự tạo ID flag chưa được duyệt.

### Deliverables – Kết quả bàn giao

- Dialogue data cho Khánh và bạn gái.
- Bảng ánh xạ dialogue choice → Story Flag.
- Danh sách câu hỏi TBD liên quan flag kết nối hai nhân vật.

### Acceptance Criteria – Điều kiện nghiệm thu

- Các lựa chọn thoại chạy đúng và không bị đổi nội dung.
- Hai flag của Khánh được bật đúng lựa chọn.
- Các flag của bạn gái được bật đúng đoạn khám phá.
- Không tự thêm flag mới cho thông tin chưa được xác nhận.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-24/P1-25/P1-26 và GDD 8.8–8.9, 10.4.
- P1-35 dùng các flag để mở lựa chọn kết nối.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu dữ liệu/flag story. Member A sở hữu marker và presentation nhân vật; P1-34 không tự quyết định scene Ending hoặc camera.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-35"></a>

## P1-35 · Khánh: kết nối & ending

_Khanh: story connection & choices_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: the connection condition uses `D1_KHANH_CONNECTED`; its trigger is TBD (DL-215, [ST-01](../../Design/OPEN_QUESTIONS.md#st-01)).
> - CONFIRMED: the choice "Thôi, đừng buồn" (the Ending 2 direction) itself awards Ending 2's +1 Merit (DL-214).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Story | Not set | P1-35 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm tra người chơi đã thu thập đủ thông tin từ hai phía để mở lựa chọn kết nối và tư vấn cho Khánh.

### Detailed Description – Mô tả chi tiết

- Đánh giá các điều kiện GDD: biết kế hoạch cầu hôn; biết bạn gái ở toa khác; biết cô ấy sắp đi du học; biết cô ấy đang cân nhắc chia tay.
- Khi đủ điều kiện, mở lựa chọn “Tôi nghĩ anh nên biết một chuyện...” và phát đoạn thông báo cho Khánh về tình hình của bạn gái.
- Sau đoạn kết nối, mở hai lựa chọn: động viên Khánh nói chuyện với bạn gái (hướng Ending 2) hoặc khuyên Khánh cầu hôn (hướng Ending 1).
- Đọc các Story Flag do P1-34/P1-26 quản lý. Ghi nhận rằng flag thể hiện “biết bạn gái ở toa khác” hiện chưa được xác định; cần GD/PM chốt nguồn điều kiện, không tự tạo flag ID.
- Chỉ xác định narrative choice/command kết quả; logic thời điểm phát ending và Merit thuộc P1-36.

### Deliverables – Kết quả bàn giao

- Logic kiểm tra điều kiện kết nối hai nhân vật.
- Choice data/command cho hai hướng tư vấn.
- Danh sách điều kiện đã xác nhận và điều kiện còn TBD.

### Acceptance Criteria – Điều kiện nghiệm thu

- Lựa chọn kết nối chỉ xuất hiện khi tất cả điều kiện được chốt đều thỏa mãn.
- Thiếu một điều kiện thì lựa chọn không xuất hiện.
- Hai lựa chọn sau kết nối gửi đúng kết quả/command cho P1-36.
- Không tự tạo flag TBD.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-26, P1-34 và P1-25.
- P1-36 nhận kết quả để quyết định Ending Trigger.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu điều kiện kết nối và logic choices. P1-36 sở hữu điều kiện/thời điểm trigger; P1-37/P1-38 sở hữu dàn cảnh.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-36"></a>

## P1-36 · Ending Trigger Logic

_Ending trigger logic_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Ending 2's +1 is awarded at the choice "Thôi, đừng buồn", not "khi thực sự kích hoạt" as written below (DL-214). Merit values are BASELINE FOR TESTING (DL-213).
> - TBD: Ending 2 Merit when the scene plays without that choice, and other edge cases ([ST-06](../../Design/OPEN_QUESTIONS.md#st-06)); interplay with the Timer/journey ([GD-06](../../Design/OPEN_QUESTIONS.md#gd-06)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Story | Not set | P1-36 | Mô tả triển khai |

### Objective – Mục tiêu

Quản lý điều kiện, trạng thái, thời điểm kích hoạt và Merit của hai Ending Khánh.

### Detailed Description – Mô tả chi tiết

- Xử lý kết quả lựa chọn từ P1-35. Nhánh cầu hôn kích hoạt Ending 1 và đặt flag D1_KHANH_PROPOSAL_ENDING; ghi +3 Merit đúng một lần theo GDD.
- Ending 2 đủ điều kiện khi Ending 1 chưa kích hoạt và người chơi đã khám phá ít nhất một phía: phía Khánh (kế hoạch cầu hôn hoặc cuộc hẹn An Phú) hoặc phía bạn gái (cuộc hẹn, du học hoặc ý định chia tay).
- Ending 2 được phát tại mốc An Phú theo Train Journey; khi thực sự kích hoạt, đặt D1_KHANH_OPEN_ENDING và cộng +1 Merit đúng một lần theo quyết định GD/PM.
- Không phát Ending 2 nếu người chơi bỏ qua cả hai phía; không phát cả hai ending cho cùng một lượt chơi.
- Phân biệt Ending câu chuyện Khánh với Day Ending tại Bến xe Suối Tiên. Không tự quyết định hành vi xuống tàu sau An Phú.

### Deliverables – Kết quả bàn giao

- Ending state/trigger logic và liên kết Event/Train Journey.
- Award ID cho Ending 1/2 và flag tương ứng.
- Bộ test điều kiện một phía, hai phía, không khám phá và Ending 1 đã kích hoạt.

### Acceptance Criteria – Điều kiện nghiệm thu

- Ending 1 chỉ kích hoạt khi lựa chọn cầu hôn được chọn.
- Ending 2 chỉ trigger nếu Ending 1 false và có ít nhất một phía được khám phá.
- Mỗi Ending và Merit award chỉ thực hiện một lần.
- Story ending không kết thúc hành trình tàu.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-26, P1-27, P1-35, P1-39 và P1-40.
- P1-37/P1-38 chỉ trình bày cảnh sau khi nhận trigger.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu điều kiện, flag, thời điểm và điểm Ending. Member A sở hữu nội dung trình bày; scene không tự đánh giá điều kiện hoặc cộng điểm.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-37"></a>

## P1-37 · Dàn cảnh Ending 1

_Stage Ending 1_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Story | Not set | P1-37 | Mô tả triển khai |

### Objective – Mục tiêu

Dàn dựng cảnh Ending 1 – Khánh cầu hôn thành công theo hướng Greybox.

### Detailed Description – Mô tả chi tiết

- Chuẩn bị vị trí/camera và placeholder cho Khánh và bạn gái ở các toa liên quan.
- Khi nhận trigger Ending 1, thể hiện Khánh chạy/di chuyển sang toa bạn gái; chuyển sang cảnh hội thoại theo trình tự GDD.
- Dàn các hành động chính: Khánh lấy bó hoa, quỳ xuống cầu hôn; bạn gái phản hồi và đồng ý. Greybox có thể dùng chuyển vị trí, pose hoặc animation placeholder để người chơi nhận ra hành động.
- Bảo đảm người chơi nhìn thấy rõ hành động lấy hoa/quỳ xuống và câu trả lời đồng ý; kết thúc cảnh trả quyền điều khiển/chuyến tàu về đúng luồng.
- Không tự kiểm tra Story Flag, điều kiện trigger hoặc cộng Merit.

### Deliverables – Kết quả bàn giao

- Scene/sequence Ending 1 placeholder.
- Vị trí NPC, camera cue và các action/pose cần thiết.
- Hướng dẫn kết thúc cảnh và trả quyền điều khiển.

### Acceptance Criteria – Điều kiện nghiệm thu

- Cảnh chỉ phát khi P1-36 gửi trigger.
- Người chơi quan sát được proposal và phản hồi đồng ý.
- Không kết thúc Day 1; train journey tiếp tục.
- Không tự cộng điểm hoặc ghi flag.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-10, P1-17, P1-29, P1-36 và P1-46.
- Nội dung hành động/dialogue theo GDD Part 9.1.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu staging, camera presentation và placeholder movement. Member B sở hữu trigger/flag/Merit và cung cấp tín hiệu bắt đầu/kết thúc.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-38"></a>

## P1-38 · Dàn cảnh Ending 2

_Stage Ending 2_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED approach: fixed scripted window-view location, not the player's current carriage; the player is not auto-moved (DL-216). Exact carriage/point TBD ([GD-12](../../Design/OPEN_QUESTIONS.md#gd-12)). Rev B proposes the WE point at door 2, Toa 4 (PROPOSED).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Story | Not set | P1-38 | Mô tả triển khai |

### Objective – Mục tiêu

Dàn dựng cảnh Ending 2 – kết mở qua cửa sổ tàu tại ga An Phú.

### Detailed Description – Mô tả chi tiết

- Khi nhận trigger Ending 2 ở ga An Phú, chuyển camera sang góc nhìn từ bên trong toa nhìn qua cửa sổ.
- Đặt placeholder Khánh và bạn gái đối diện nhau ở khu vực nhà ga; chỉ thể hiện hai người gặp nhau.
- Không có lời thoại, subtitle, hành động cầu hôn, chia tay, ôm hoặc hành động tiết lộ kết quả quan hệ.
- Sau cảnh, trả camera về hành trình tàu để tiếp tục đến Bến xe Suối Tiên.
- Không tự mô tả/triển khai việc hai nhân vật lên hoặc xuống tàu vì GDD chưa xác định.

### Deliverables – Kết quả bàn giao

- Scene/sequence Ending 2 placeholder.
- Window viewpoint/camera cue và vị trí hai NPC.
- Luồng trả camera về Train Journey.

### Acceptance Criteria – Điều kiện nghiệm thu

- Cảnh chỉ phát khi P1-36 gửi trigger hợp lệ.
- Chỉ thấy hai nhân vật đứng đối diện nhau, không hé lộ kết quả.
- Không có thoại/subtitle/hành động bị cấm.
- Hành trình tiếp tục sau cảnh.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-10, P1-17, P1-36, P1-40 và P1-46.
- GDD Part 9.2 xác nhận nội dung hình ảnh; hành vi sau đó vẫn TBD.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu trình bày/camera/staging. Member B sở hữu điều kiện trigger, flag và Merit; không đưa thêm hành vi ngoài GDD.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-39"></a>

## P1-39 · Timer

_Timer_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Timer and journey run in parallel; duration configurable, 3 vs 5 min not finalized (DL-210). Day End sequence per GDD kept (DL-212).
> - TBD: when the Timer starts given the seated start ([GD-09](../../Design/OPEN_QUESTIONS.md#gd-09)); parallel Timer vs final-station interplay ([GD-06](../../Design/OPEN_QUESTIONS.md#gd-06)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-39 | Mô tả triển khai |

### Objective – Mục tiêu

Tạo bộ đếm thời gian cho chuyến đi, khởi chạy, tạm dừng và kết thúc theo GameState.

### Detailed Description – Mô tả chi tiết

- Timer bắt đầu đúng lúc Player ngồi xuống lần đầu tiên trong ngày, theo event PlayerFirstSit.
- Tạm dừng Timer khi Dialogue, FocusView, Ending hoặc cảnh chuyển tiếp bắt buộc đang chạy; tiếp tục khi Player di chuyển/đứng yên và NPC chạy ambient.
- Dùng 3 phút làm giá trị thử nghiệm ban đầu; thời lượng 3 hay 5 phút vẫn là PROPOSED và cần playtest/GD xác nhận.
- Khi Timer về 0, phát sự kiện hết giờ cho Train Journey/Day End; không tự hiển thị Day Result trước khi các chuyển tiếp bắt buộc hoàn tất.
- Cung cấp thời gian còn lại và event để HUD hiển thị.

### Deliverables – Kết quả bàn giao

- Timer system và cấu hình thời lượng.
- Event TimerStarted, TimerPaused/Resumed, TimerExpired hoặc tương đương.
- API cung cấp remaining time cho HUD.

### Acceptance Criteria – Điều kiện nghiệm thu

- Timer không bắt đầu trước lần ngồi đầu tiên.
- Pause/resume chính xác theo GameState.
- Timer không âm và chỉ hết giờ một lần.
- TimerExpired gọi Train Journey/Day End đúng luồng.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-07, P1-18 và P1-40/P1-41.
- P1-42 hiển thị giá trị; thời lượng chính thức chưa khóa.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu logic thời gian. Member A chỉ hiển thị thời gian trong HUD; không tự đếm một timer riêng trong UI.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-40"></a>

## P1-40 · Train Journey

_Train journey_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: the journey runs in parallel with the Timer (DL-210) and continues after story endings (DL-211). Arrival at the station after Bến Thành triggers Báo (DL-209).
> - TBD: station timing and the An Phú time (GDD TBD-02/03), and timer/arrival mismatch handling ([GD-06](../../Design/OPEN_QUESTIONS.md#gd-06)).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-40 | Mô tả triển khai |

### Objective – Mục tiêu

Mô phỏng tiến trình chuyến tàu qua các ga và cung cấp mốc An Phú/ga cuối cho Story và Day End.

### Detailed Description – Mô tả chi tiết

- Tạo danh sách 14 ga tham chiếu theo đúng thứ tự GDD: Bến Thành, Nhà hát Thành phố, Ba Son, Công viên Văn Thánh, Tân Cảng, Thảo Điền, An Phú, Rạch Chiếc, Phước Long, Bình Thái, Thủ Đức, Khu Công nghệ cao, Đại học Quốc gia và Bến xe Suối Tiên. An Phú là ga trung gian, không phải ga kết thúc.
- Quản lý ga hiện tại, chuyển ga theo timeline/tốc độ được cấu hình và phát sự kiện StationChanged/ArrivedAtAnPhu/ArrivedAtFinalStation.
- Tại An Phú, cho P1-36 kiểm tra và phát Ending 2 nếu đủ điều kiện; sau Ending 1 hoặc Ending 2, hành trình vẫn tiếp tục.
- Khi đến Bến xe Suối Tiên, phát sự kiện ga cuối để P1-41 thực hiện Day End.
- Timestamp qua từng ga và thời điểm An Phú đang TBD; sử dụng dữ liệu tạm để thử nghiệm, không tự khóa lịch chính thức.

### Deliverables – Kết quả bàn giao

- Train Journey system, danh sách ga và dữ liệu timeline configurable.
- Các event tới ga, đặc biệt An Phú và Bến xe Suối Tiên.

### Acceptance Criteria – Điều kiện nghiệm thu

- Thứ tự 14 ga đúng GDD.
- An Phú được xử lý như ga trung gian.
- Ending Khánh không dừng chuyến tàu.
- Ga cuối phát tín hiệu cho Day End.
- Timestamp chưa duyệt vẫn có thể tinh chỉnh.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-04, P1-36 và P1-39.
- P1-42 hiển thị ga; P1-41 xử lý kết thúc ngày.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu logic tiến trình và sự kiện ga. Member A sở hữu phần hiển thị tên ga trong HUD, không tự quản lý lịch ga.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-41"></a>

## P1-41 · Day End & Reward Eligibility

_Day end & reward eligibility_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Day End sequence per GDD: Timer 0 → ongoing transitions finish → train reaches Bến xe Suối Tiên → Day End (DL-212). Merit values are BASELINE FOR TESTING; threshold 7 unchanged (DL-213, DL-116).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | Gameplay | Not set | P1-41 | Mô tả triển khai |

### Objective – Mục tiêu

Kết thúc Story Day 1, tính Daily Merit và xác định người chơi đủ điều kiện nhận thưởng hay không.

### Detailed Description – Mô tả chi tiết

- Khi Timer hết và Train Journey xác nhận đến Bến xe Suối Tiên, ngừng khởi tạo sự kiện gameplay mới; hoàn tất chuyển tiếp bắt buộc đang chạy.
- Lấy Daily Merit từ Merit Ledger theo công thức Total Merit Earned - Total Merit Lost.
- So sánh với ngưỡng thưởng CONFIRMED là 7 Công đức. Nếu đạt, báo đủ điều kiện; nếu không đạt, báo chưa đủ điều kiện.
- Trong phạm vi Prototype 1, các tuyến có thể chơi chỉ đạt tối đa 4 điểm theo gameplay bình thường (Báo +1 và Ending 1 +3; Ending 2 là nhánh thay thế +1). Vì vậy cần debug/test mode để kiểm tra cả trường hợp đạt và không đạt 7, không hạ ngưỡng.
- Phần thưởng cụ thể chưa xác định; chỉ kiểm tra reward eligibility và bảo đảm kết quả/trao thưởng không bị lặp nếu hệ thống thưởng được thêm sau.

### Deliverables – Kết quả bàn giao

- Day End controller/logic.
- Reward eligibility result (Eligible/NotEligible) và dữ liệu kết quả cuối.
- Debug test case cho điểm thấp hơn 7 và từ 7 trở lên.

### Acceptance Criteria – Điều kiện nghiệm thu

- Day End chỉ chạy sau ga cuối và chuyển tiếp cần thiết.
- Daily Merit được tính chính xác.
- Ngưỡng giữ nguyên 7.
- Debug test chứng minh cả hai trường hợp.
- Không tạo phần thưởng cụ thể khi chưa được duyệt.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-27, P1-39, P1-40 và P1-43.
- GDD Part 11.1/11.4 và quyết định Prototype 1 về max 4 Merit.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu điều kiện kết thúc và eligibility. Member A hiển thị kết quả ở P1-43; không tự tính lại Merit hoặc thay ngưỡng.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-42"></a>

## P1-42 · HUD

_HUD_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-42 | Mô tả triển khai |

### Objective – Mục tiêu

Hiển thị HUD tối thiểu để người chơi theo dõi thời gian, Công đức, Stamina và ga hiện tại.

### Detailed Description – Mô tả chi tiết

- Tạo HUD Greybox gồm Timer còn lại, Daily Merit và Stamina hiện tại; bổ sung tên ga hiện tại nếu journey data có sẵn.
- Kết nối tới Timer, Merit Ledger, Stamina và Train Journey thông qua event/property; UI không giữ bản sao logic có thể lệch dữ liệu.
- Cập nhật khi giá trị thay đổi; bảo đảm chữ số/tiếng Việt dễ đọc ở cửa sổ game.
- Không hiển thị thông tin chưa có nguồn; không tự suy ra reward/ending từ HUD.

### Deliverables – Kết quả bàn giao

- HUD view và binding tới Timer/Merit/Stamina/Station.
- Layout Greybox đọc được trong gameplay.

### Acceptance Criteria – Điều kiện nghiệm thu

- Các giá trị hiển thị khớp nguồn dữ liệu.
- HUD cập nhật khi timer/merit/stamina/ga thay đổi.
- Không chặn thao tác chuột lên NPC/ghế.
- Không chứa logic tính toán gameplay.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-15, P1-21, P1-27, P1-39 và P1-40.
- Tích hợp thực tế ở P1-46; kết quả cuối ở P1-43.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu HUD presentation. Member B cung cấp dữ liệu hệ thống và event; UI không tự chạy timer hoặc tính Merit.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-43"></a>

## P1-43 · Day Result Screen

_Day result screen_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | UI | Not set | P1-43 | Mô tả triển khai |

### Objective – Mục tiêu

Hiển thị màn hình kết quả khi Day 1 kết thúc.

### Detailed Description – Mô tả chi tiết

- Nhận Daily Merit cuối cùng và trạng thái Reward Eligibility từ P1-41.
- Hiển thị tổng Công đức, ngưỡng 7 và trạng thái đủ/chưa đủ điều kiện nhận thưởng.
- Nếu đủ điều kiện, chỉ hiển thị thông báo eligibility; phần thưởng cụ thể vẫn TBD, không tự đặt vật phẩm/tiền thưởng.
- Chặn thao tác gameplay không cần thiết sau Day End và trình bày kết quả rõ ràng ở mức Greybox.
- Không tự tính lại điểm hoặc quyết định eligibility trong UI.

### Deliverables – Kết quả bàn giao

- Day Result Screen view.
- Binding tới Daily Merit và Reward Eligibility.
- Trạng thái UI sau khi kết thúc ngày.

### Acceptance Criteria – Điều kiện nghiệm thu

- Màn hình chỉ hiện sau Day End.
- Số Merit/ngưỡng/trạng thái khớp P1-41.
- Không tạo phần thưởng chưa được duyệt.
- Không thể cộng điểm/trigger ending từ màn hình kết quả.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-21, P1-27, P1-41 và P1-42.
- Được đưa vào bản build cuối qua P1-46 và P1-50.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu trình bày. Member B cung cấp result data; P1-43 không chứa reward business logic.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-44"></a>

## P1-44 · Tích hợp Env + Player + Camera

_Integrate environment, player, camera & stamina_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Integration | Not set | P1-44 | Mô tả triển khai |

### Objective – Mục tiêu

Tích hợp Environment, Player, Camera và Stamina vào scene/build chung để xác nhận nền tảng di chuyển hoạt động.

### Detailed Description – Mô tả chi tiết

- Đưa bốn toa Greybox từ P1-08/P1-09 vào scene chính và gắn Player Controller, collision, state machine, sitting/standing đã sẵn sàng.
- Gắn Camera Follow/Bounds vào Player và xác minh biên đoàn tàu, connector và framing.
- Nối Stamina với trạng thái movement/idle/sitting và cung cấp dữ liệu cho HUD khi HUD được tích hợp.
- Kiểm tra scene chính thay vì chỉ test riêng từng module; xử lý các vấn đề collider/anchor/scale phát sinh khi ghép.
- Không sửa trực tiếp module do Member B sở hữu nếu chưa trao đổi; báo lỗi và phối hợp chủ module.

### Deliverables – Kết quả bàn giao

- Scene tích hợp Environment + Player + Camera + Stamina.
- Build/scene chạy được và checklist kiểm thử di chuyển bốn toa.

### Acceptance Criteria – Điều kiện nghiệm thu

- Player đi liên tục qua 4 toa và quay lại.
- Collision và camera hoạt động trên scene chính.
- Ngồi/đứng không làm hỏng movement.
- Stamina cập nhật đúng theo hành vi Player.
- Không có lỗi integration nghiêm trọng.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-05, P1-08–P1-16 và P1-18 khi cần anchor ghế.
- Member B hỗ trợ Camera; Member A sở hữu scene chính.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu scene và việc ghép Environment/Player. Member B bàn giao Camera và hỗ trợ tích hợp, không chỉnh sửa scene chính độc lập.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-45"></a>

## P1-45 · Tích hợp Seat, Interaction, Dialogue & Báo

_Integrate seats, interaction, dialogue, Bao, StoryState & Merit_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Integration | Not set | P1-45 | Mô tả triển khai |

### Objective – Mục tiêu

Tích hợp Seat, Interaction, Dialogue, Báo, StoryState và Merit thành luồng gameplay mở đầu trên scene chính.

### Detailed Description – Mô tả chi tiết

- Gắn SeatSystem với các Seat Anchor thật; kết nối Player sitting/standing và Transfer giữa Player/NPC.
- Gắn Pointer Picking, Hover, Range, Too Far và click dispatch vào NPC/ghế thật; kiểm tra seated interaction với NPC gần.
- Nối DialogueRunner, Dialogue/Choice UI và Thought UI với dữ liệu Báo; nối EventDirector kích hoạt Báo và NPC Mover.
- Kết nối StoryState/Flags và Merit Ledger; xác minh nhánh Báo cập nhật đúng flag và điểm sau mỗi hành động.
- Chạy các nhánh A/B và phần C/Expose khi Investigate đã tích hợp; nếu chưa, ghi rõ phần chưa sẵn sàng và không báo hoàn thành.

### Deliverables – Kết quả bàn giao

- Build tích hợp Seat + Interaction + Dialogue + Báo + StoryState + Merit.
- Biên bản test luồng ghế và Báo, danh sách lỗi tích hợp.

### Acceptance Criteria – Điều kiện nghiệm thu

- Click đúng target và range đúng.
- Nhường ghế không tạo hai occupant; từ chối giữ Player ngồi.
- Hội thoại không kẹt InputLock.
- Báo nhánh A/B ghi điểm/flag đúng; C/Expose chỉ nghiệm thu khi P1-30–P1-32 đã hoạt động.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-07, P1-14, P1-18–P1-20, P1-22–P1-29, P1-32/P1-33 và P1-27.
- Member B sở hữu logic gameplay; Member A sở hữu scene/integration.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A chịu trách nhiệm ghép vào scene và build; Member B chịu trách nhiệm sửa logic các module Seat/Interaction/Dialogue/Story. Không chuyển trách nhiệm sở hữu module qua task integration.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-46"></a>

## P1-46 · Tích hợp Investigate, Khánh, Journey & Ending

_Integrate investigate, Khanh, journey, endings, timer & day end_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Integration | Not set | P1-46 | Mô tả triển khai |

### Objective – Mục tiêu

Tích hợp Investigate, câu chuyện Khánh, Journey/Timer, hai Ending và Day End vào bản Prototype chung.

### Detailed Description – Mô tả chi tiết

- Gắn Focus View/Spot presentation với Investigate logic và dữ liệu Báo; xác minh camera override/restore.
- Đưa marker/placeholder Khánh và bạn gái vào scene; nối dữ liệu thoại, StoryState và logic kết nối/ending.
- Kết nối Train Journey với Timer, mốc An Phú và ga cuối; đảm bảo Ending 2 được đánh giá tại An Phú và hành trình tiếp tục sau Ending.
- Gắn cảnh Ending 1/2 vào trigger đúng; kết nối Day End với Merit/Reward Eligibility và Day Result.
- Tích hợp HUD Timer/Merit/Stamina/tên ga. Kiểm tra toàn bộ trên build chung, không chỉ test scene riêng.

### Deliverables – Kết quả bàn giao

- Build Playable Slice tích hợp đầy đủ các hệ thống/Story trong Prototype 1.
- Danh sách kết nối scene/event và các lỗi tích hợp cần sửa.

### Acceptance Criteria – Điều kiện nghiệm thu

- Có thể đi từ Toa 1 tới Toa 4, chơi tuyến Báo và Khánh, tới An Phú, phát Ending hợp lệ và tiếp tục đến ga cuối.
- HUD/Timer/Day Result nhận dữ liệu chính xác.
- Ending không làm kết thúc Day 1 sớm.
- Không còn module chỉ hoạt động trong test scene riêng.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-17, P1-30–P1-43 và P1-44/P1-45.
- Member A sở hữu scene tích hợp; Member B bàn giao và hỗ trợ logic hệ thống.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A chịu trách nhiệm ghép scene/presentation. Member B chịu trách nhiệm tính đúng của trigger, StoryState, Timer, Journey và Merit.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-47"></a>

## P1-47 · QA: Core Systems

_QA: core systems_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - GDD Part 14 test IDs are now available (INT-xx, SEAT-xx, INV-xx, MER-xx, END-xx, scenarios A–G). Expected results that involve Quân, the girl, the worker or Chương (e.g. SEAT-02/03/04/06–08, INV-05–11, MER-03–06, scenarios A–D) are outside Prototype 1 scope (DL-102) *(INFERRED applicability)*.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | QA | Not set | P1-47 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm thử các hệ thống nền tảng: Player, Camera, Seat, GameState và Interaction.

### Detailed Description – Mô tả chi tiết

- Chạy kiểm thử movement, collision, đi qua 4 toa và camera bounds/follow.
- Kiểm tra ngồi/đứng, Hold to Stand, Seat states, Reserved/Occupied, Transfer và PlayerFirstSit.
- Kiểm tra pointer picking, hover, target priority, interaction range, Too Far và click khi InputLock đang bật.
- Kiểm tra hội thoại stub/Dialogue integration không làm nhân vật tự đứng lên khi đang ngồi; đóng UI phải khôi phục state.
- Ghi bug với bước tái hiện, kết quả thực tế, kết quả mong đợi, mức độ và task/module liên quan.

### Deliverables – Kết quả bàn giao

- Checklist QA Core Systems.
- Danh sách bug có bước tái hiện và kết quả pass/fail.

### Acceptance Criteria – Điều kiện nghiệm thu

- Các test chính chạy trên build tích hợp.
- Không có bug chặn movement, seat occupancy, camera hoặc click interaction.
- Bug không được ghi chung chung; phải tái hiện được.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-44/P1-45 và P1-12–P1-20.
- Dùng ID test tương ứng trong GDD Part 14 khi phù hợp.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B phụ trách QA logic core. Member A sửa lỗi thuộc Environment/Player/Scene; Member B sửa lỗi module Gameplay/Camera/Interaction do mình sở hữu.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-48"></a>

## P1-48 · QA: Báo

_QA: Bao_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Báo trigger and transfer order changed (DL-209, DL-208). In Prototype 1 nobody follows Báo (Quân is out of scope), so GDD expectations "Quân xuất hiện tiếp theo" do not apply *(INFERRED)*.

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | QA | Not set | P1-48 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm thử toàn bộ luồng Báo, các lựa chọn, Investigate và Merit/Story Flags liên quan.

### Detailed Description – Mô tả chi tiết

- Kiểm tra Báo kích hoạt đúng sau điều kiện ngồi đầu tiên và chỉ chạy một lần.
- Kiểm tra nhánh nhường ghế: Báo nhận ghế, Player đứng dậy, D1_BAO_SEAT_GIVEN bật và +1 Merit đúng một lần.
- Kiểm tra nhánh từ chối: Player giữ ghế, Báo rời đi, D1_BAO_SEAT_REFUSED bật và Merit không đổi.
- Kiểm tra Investigate ba Spot: trang phục, băng keo, đồng hồ 300m; nhả trước 0,4 giây hủy, hoàn tất đúng thì cập nhật flag.
- Kiểm tra Expose chỉ xuất hiện sau D1_BAO_WATCH_FOUND; khi chọn thì Báo rời đi, Player giữ ghế, D1_BAO_EXPOSED bật, Merit không đổi.

### Deliverables – Kết quả bàn giao

- Báo QA checklist/test report.
- Bug log và bằng chứng cho các nhánh pass/fail.

### Acceptance Criteria – Điều kiện nghiệm thu

- Nhánh A, B và C/Expose được xác minh riêng.
- Không cộng điểm lặp khi mở lại/đi lại nhánh.
- Điều tra không tự động cộng Merit.
- Không có lỗi seat occupancy/InputLock sau từng nhánh.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-32/P1-33, P1-30/P1-31, P1-26/P1-27 và P1-45.
- Nếu một nhánh chưa được tích hợp, ghi rõ chưa nghiệm thu.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu test logic Báo. Member A hỗ trợ kiểm tra pose/scene/visual; không thay đổi nội dung thoại trong quá trình QA.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-49"></a>

## P1-49 · QA: Khánh & Ending

_QA: Khanh & endings_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Ending 2 +1 awarded at "Thôi, đừng buồn" (DL-214); connection flag `D1_KHANH_CONNECTED` with TBD trigger (DL-215). Edge cases: [ST-06](../../Design/OPEN_QUESTIONS.md#st-06).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | QA | Not set | P1-49 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm thử câu chuyện Khánh và bạn gái, điều kiện kết nối cùng hai Ending.

### Detailed Description – Mô tả chi tiết

- Kiểm tra riêng từng nhánh hội thoại Khánh và bạn gái; xác minh các flag proposal, meeting, study abroad và breakup intent bật đúng lựa chọn.
- Kiểm tra lựa chọn kết nối chỉ mở khi mọi điều kiện đã được GD/PM xác nhận thỏa mãn; ghi nhận phần điều kiện “biết bạn gái ở toa khác” nếu vẫn chưa có flag/định nghĩa.
- Kiểm tra Ending 1: chọn khuyên cầu hôn, trigger đúng, cảnh trình bày có proposal và đồng ý, +3 Merit một lần.
- Kiểm tra Ending 2: không có Ending 1 và đã khám phá ít nhất một phía; cảnh chỉ có hai người đối diện qua cửa sổ, +1 Merit một lần.
- Kiểm tra bỏ qua cả hai phía thì không tự phát Ending 2; hai story endings không kết thúc chuyến tàu.

### Deliverables – Kết quả bàn giao

- Khánh & Ending QA checklist.
- Bảng kết quả flag/condition/ending/Merit theo từng kịch bản.
- Bug log.

### Acceptance Criteria – Điều kiện nghiệm thu

- Các kịch bản khám phá hai phía, một phía và không khám phá cho kết quả đúng.
- Không phát cả hai Ending trong cùng luồng.
- Merit không bị tính lặp.
- Journey tiếp tục sau Ending.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-34–P1-38, P1-26/P1-27, P1-36 và P1-40.
- Tất cả TBD được ghi lại, không tự đưa thành expected result.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B sở hữu kiểm thử condition/flag/Merit; Member A hỗ trợ camera/staging. Lỗi được giao lại theo module owner.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-50"></a>

## P1-50 · QA: Journey, HUD & Day Result

_QA: journey, HUD & day result_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: Day End sequence (DL-212); Timer/journey parallel (DL-210); Merit values are baselines (DL-213). Timer start: [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | QA | Not set | P1-50 | Mô tả triển khai |

### Objective – Mục tiêu

Kiểm thử Timer, Train Journey, HUD và màn hình Day Result trên build chung.

### Detailed Description – Mô tả chi tiết

- Xác minh Timer bắt đầu ở lần ngồi đầu tiên, pause trong Dialogue/FocusView/Ending và resume đúng khi gameplay tiếp tục.
- Kiểm tra thứ tự ga, mốc An Phú và Bến xe Suối Tiên; Ending 2 có thể chạy ở An Phú nhưng journey vẫn tiếp tục.
- Kiểm tra HUD phản ánh đúng Timer, Merit, Stamina và tên ga; không có giá trị hiển thị bị lệch với system.
- Kiểm tra Timer hết giờ → hoàn tất chuyển tiếp → tới ga cuối → Day End → tính Merit/eligibility → Day Result.
- Kiểm tra ngưỡng 7 bằng test/debug data ở cả dưới ngưỡng và bằng/trên ngưỡng; không hạ ngưỡng vì prototype có tối đa 4 điểm gameplay bình thường.

### Deliverables – Kết quả bàn giao

- QA report cho Journey/HUD/Day Result.
- Kết quả test timer pause/resume và reward eligibility.
- Danh sách bug.

### Acceptance Criteria – Điều kiện nghiệm thu

- Day End chỉ xảy ra tại ga cuối sau các chuyển tiếp bắt buộc.
- HUD và Result đồng nhất với system data.
- Reward eligibility đúng với ngưỡng 7.
- Không tạo reward item chưa được duyệt.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-39–P1-43 và P1-46.
- Phần timestamp ga còn PROPOSED/TBD được kiểm tra theo cấu hình hiện hành, không coi là lịch chính thức.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A phụ trách QA hiển thị/scene và build flow; Member B hỗ trợ kiểm tra logic Timer/Journey/Merit/Eligibility.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-51"></a>

## P1-51 · Bug Triage & Regression

_Bug triage & regression testing_

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member B | Not started | QA | Not set | P1-51 | Mô tả triển khai |

### Objective – Mục tiêu

Tổng hợp, phân loại, giao xử lý và kiểm tra hồi quy các lỗi của Prototype 1.

### Detailed Description – Mô tả chi tiết

- Gom bug từ P1-47 đến P1-50; loại bỏ bản trùng và nhóm lỗi theo module/luồng.
- Phân loại mức độ ảnh hưởng: blocker, major, minor/cosmetic; ưu tiên lỗi làm không thể hoàn thành luồng, sai flag/merit, kẹt input hoặc phá scene.
- Giao bug cho đúng module owner; mô tả bước tái hiện, expected/actual, build/commit và bằng chứng.
- Sau khi sửa, chạy lại test gốc và các test liên quan để tránh regression; không sửa nội dung thiết kế hoặc lời thoại chưa được duyệt.
- Ghi nhận lỗi đã sửa, còn tồn tại, workaround và rủi ro chấp nhận được trước build.

### Deliverables – Kết quả bàn giao

- Bug backlog đã được phân loại và có trạng thái.
- Regression checklist và báo cáo lỗi còn tồn tại.
- Xác nhận các bug blocker đã được giải quyết hoặc được GD/PM chấp nhận rõ ràng.

### Acceptance Criteria – Điều kiện nghiệm thu

- Mọi bug blocker có kết quả xử lý rõ.
- Các test liên quan được chạy lại sau sửa.
- Không có thay đổi ngoài scope hoặc đổi thiết kế âm thầm.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc kết quả P1-47 đến P1-50 và các module liên quan.
- Phối hợp cả Member A và Member B theo quyền sở hữu module.

### Responsibility Boundary – Ranh giới trách nhiệm

Member B điều phối bug triage/regression. Người sở hữu module thực hiện sửa; không để người triage tự ý sửa file của người khác.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.

---

<a id="p1-52"></a>

## P1-52 · Build Prototype

_Build Prototype 1_

> **[Added note – 2026-11-18, design clarification round]** Not part of the source text. Status labels per CLAUDE.md.
>
> - CONFIRMED: official title "3 Ngày lên đỉnh" (DL-012); Player Settings follow-up [CFG-01](../../Design/OPEN_QUESTIONS.md#cfg-01). Audio deferred (DL-217).

| NGƯỜI PHỤ TRÁCH | TÌNH TRẠNG | NHÃN | HẠN CHÓT | TASK ID | LOẠI NỘI DUNG |
|---|---|---|---|---|---|
| Member A | Not started | Integration | Not set | P1-52 | Mô tả triển khai |

### Objective – Mục tiêu

Đóng gói một bản Prototype 1 có thể chạy thử và bàn giao cho người kiểm thử.

### Detailed Description – Mô tả chi tiết

- Cấu hình build theo engine/platform PC đã xác nhận ở P1-01; kiểm tra scene khởi động và danh sách scene/content cần đóng gói.
- Tạo build sạch từ trạng thái source đã tích hợp; không phụ thuộc đường dẫn asset hoặc file chỉ có trên máy một thành viên.
- Chạy smoke test trên bản build độc lập, tốt nhất trên máy không dùng để phát triển hoặc trên cả hai máy thành viên.
- Đính kèm thông tin phiên bản/commit, hướng dẫn chạy, điều khiển cơ bản và known issues; không đưa asset/debug tool không cần thiết nếu có thể loại an toàn.
- Giữ placeholder/Greybox theo mục tiêu Prototype 1; không trì hoãn build để làm final art/polish.

### Deliverables – Kết quả bàn giao

- Build Prototype 1 cho PC.
- Ghi chú phiên bản/commit, hướng dẫn chạy và known issues.
- Thư mục bàn giao sạch.

### Acceptance Criteria – Điều kiện nghiệm thu

- Build chạy được ngoài Editor/IDE theo engine.
- Luồng core có thể khởi chạy và test trên build.
- Không thiếu asset/scene phụ thuộc.
- Các lỗi còn tồn tại được ghi trong handoff.

### Dependencies / Notes – Phụ thuộc và lưu ý

- Phụ thuộc P1-44–P1-51 và P1-01.
- Nếu chưa đạt đầy đủ nội dung Prototype, ghi rõ phạm vi build và các task chưa hoàn thành.

### Responsibility Boundary – Ranh giới trách nhiệm

Member A sở hữu cấu hình/đóng gói build và scene. Member B xác nhận logic gameplay trong smoke test; build không được tuyên bố hoàn chỉnh nếu còn task trọng yếu chưa nghiệm thu.

Comments: Để trống – cập nhật trao đổi trong Notion sau khi import.
