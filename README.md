# 3 Ngày lên đỉnh

Game 2D cốt truyện / khám phá cho Windows PC, làm bằng Unity bởi một nhóm sinh viên (The Villain Team).
*A 2D narrative exploration game for Windows PC, made with Unity by a student team. English below.*

**Tải game / Download:** [GitHub Releases — bản mới nhất](https://github.com/The-Villain-Team/3-ngay-len-dinh/releases/latest)

---

## Tiếng Việt

### Giới thiệu

Bạn là một sinh viên năm ba ngành CNTT đi tàu metro tuyến số 1 (TP.HCM). Trên tàu, bạn gặp hành khách, trò chuyện,
dùng kỹ năng **Investigate** để soi các chi tiết bất thường, khám phá câu chuyện của họ và đưa ra lựa chọn đạo đức để
được hoặc mất **Công đức (Merit)**. Cuối mỗi ngày, Công đức trong ngày được tổng kết.

> Đây là bản **Prototype 1 (v0.1.0)**: nội dung còn đang được phát triển, một số hình ảnh và lời thoại là bản tạm.

### Yêu cầu hệ thống

- Windows 10 / 11 bản 64-bit
- Chuột (game điều khiển hoàn toàn bằng chuột; bàn phím chỉ dùng để qua thoại)
- Khoảng 500 MB dung lượng trống (file zip ~100 MB, sau giải nén ~350 MB)

### Cài đặt

1. Vào trang [Releases](https://github.com/The-Villain-Team/3-ngay-len-dinh/releases/latest) và tải file
   `3-Ngay-Len-Dinh-v0.1.0-Windows.zip` (mục **Assets**).
2. Bấm chuột phải vào file zip → **Extract All…** (Giải nén tất cả) vào một thư mục bất kỳ.
   *Không chạy game trực tiếp bên trong file zip.*
3. Mở thư mục vừa giải nén, chạy **`3 Ngay Len Dinh.exe`**.
4. Nếu Windows hiện cảnh báo **"Windows protected your PC"** (do game chưa được ký số):
   bấm **More info → Run anyway**.

Gỡ cài đặt: chỉ cần xóa thư mục đã giải nén.

### Cách chơi

| Thao tác | Cách làm |
|---|---|
| Đi lại | Giữ chuột trái ở bên trái / bên phải nhân vật chính, nhân vật sẽ đi về phía đó cho đến khi thả chuột |
| Đứng dậy | Khi đang ngồi: giữ chuột trái lên nhân vật chính |
| Ngồi xuống | Giữ chuột trái lên một ghế trống ở gần |
| Nói chuyện / xem đồ vật | Bấm chuột trái vào hành khách hoặc đồ vật |
| Qua câu thoại | Bấm chuột trái, phím **Space** hoặc **Enter** |
| Chọn lựa chọn | Bấm chuột trái vào lựa chọn |
| Investigate | Bấm vào biểu tượng **kính lúp** khi đang nói chuyện (mở khóa sau câu thoại đầu tiên của ngày 1; giới hạn 5 lượt mỗi ngày) |

Mỗi ngày là một chuyến tàu qua 9 ga, từ Thảo Điền đến Bến xe Suối Tiên. Đến ga cuối, game tổng kết Công đức
của ngày rồi chuyển sang ngày tiếp theo.

---

## English

### About

You are a third-year IT student riding Metro Line 1 in Ho Chi Minh City. On the train you meet passengers, talk to them,
use the **Investigate** skill to spot unusual details, uncover their stories and make moral choices that earn or lose
**Merit (Công đức)**. At the end of each day your Merit is summed up. The game is in Vietnamese.

> This is **Prototype 1 (v0.1.0)**: work in progress, some art and text are placeholders.

### System requirements

- Windows 10 / 11, 64-bit
- A mouse (the game is played with the mouse; the keyboard only advances dialogue)
- About 500 MB of free disk space (zip ~100 MB, ~350 MB extracted)

### Install

1. Open [Releases](https://github.com/The-Villain-Team/3-ngay-len-dinh/releases/latest) and download
   `3-Ngay-Len-Dinh-v0.1.0-Windows.zip` (under **Assets**).
2. Right-click the zip → **Extract All…** into any folder. *Do not run the game from inside the zip.*
3. Open the extracted folder and run **`3 Ngay Len Dinh.exe`**.
4. If Windows shows **"Windows protected your PC"** (the game is not code-signed), click **More info → Run anyway**.

To uninstall, delete the extracted folder.

### How to play

| Action | Control |
|---|---|
| Walk | Hold the left mouse button to the left / right of the protagonist; release to stop |
| Stand up | While seated, hold the left mouse button on the protagonist |
| Sit down | Hold the left mouse button on a free seat nearby |
| Talk / inspect | Left-click a passenger or an object |
| Advance dialogue | Left click, **Space** or **Enter** |
| Pick a choice | Left-click it |
| Investigate | Click the **magnifier** icon during a conversation (unlocked after the first line on day 1; 5 uses per day) |

Each day is one train ride through 9 stations, from Thảo Điền to Bến xe Suối Tiên. At the last station the day's Merit
is summed up and the next day begins.

---

## Dành cho lập trình viên / For developers

### Requirements

- **Unity Editor 6000.6.9f1** (install through Unity Hub; use this exact version)
- Universal 2D / URP template (already configured in the project)
- Git, or GitHub Desktop
- Visual Studio Code (recommended IDE)

### Getting started

1. Clone the repository (GitHub Desktop: *File → Clone repository*, or):
   ```
   git clone https://github.com/The-Villain-Team/3-ngay-len-dinh.git
   ```
2. Open **Unity Hub → Projects → Add → Add project from disk**.
3. Select the **`Game/`** folder inside the cloned repository (not the repository root).
4. Open the project with Unity **6000.6.9f1**. The first import may take several minutes.
5. The playable slice is the scene `Game/Assets/_Project/Scenes/Test/BaoEvent_Test.unity`: open it and press Play.

### Build the Windows release

1. Open `BaoEvent_Test.unity`, then **File → Build Profiles → Windows**.
2. Make sure the scene list contains only `BaoEvent_Test`, leave **Development Build** off, and build into `Game/Builds/<version>/`.
3. Zip the build folder **without** the `*_BackUpThisFolder_ButDontShipItWithYourGame` folder.

### Repository structure

| Path | Contents |
|---|---|
| `Game/` | Unity project |
| `Game/Assets/_Project/` | Team-created game content |
| `CLAUDE.md` | Project conventions, Unity file rules, and Git workflow |
| `PROJECT_STATUS.md` | Where the project stands now (read first) |
| `Documentation/Technical/DEV_NOTES.md` | How to change each system: APIs, hooks, gotchas, test commands |
| `Documentation/Technical/UNITY_WORKFLOW.md` | Unity/Git workflow details: layout, VS Code, folders, when Unity must be closed |

See [CLAUDE.md](CLAUDE.md) for contribution rules before making changes.

## License

Source code: [MIT](LICENSE). Game art, audio, story and characters: © 2026 The Villain Team, all rights reserved.
Nunito font: SIL Open Font License 1.1. Details in [LICENSE](LICENSE).
