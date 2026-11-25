# Plan: Dev Panel + Ngày 2 (skeleton)

> **Status: PROPOSED** (Claude Opus, 2026-11-25). Branch `feature/devpanel-day2` (from `feature/hud-merit-stamina` `e9b5750`).
> Executor: a fresh Claude Code session (Sonnet). Do **Phase A**, report, wait for the user; then **Phase B** in a new session.
> Follow `CLAUDE.md` (binding rules, Unity open/closed rules, no commits). Read `DEV_NOTES.md` § Composition, Story flow recipe,
> Adding content, Tests, Tooling before coding. Do not read the large docs in full.

## Facts already checked (don't re-derive)

- **No day system exists.** Only hook: `StorySystemsHost.BeginNewDay()` (`Systems/StorySystemsHost.cs:104`), resets the
  Investigate budget; called by F9 in `DevTools/StoryDebugStatus.cs`.
- Seats: only `Data/SeatSetup_Day1.asset`. Test scene for the Day 1 slice: `Scenes/Test/BaoEvent_Test.unity`.
- **No Day 2 GDD in the repo** (`Documentation/Source/` has only "GDD - Ngày 1"). Day 2 character list must come from the user
  (section "Input from the user" below). **Never invent names, dialogue or flags.**
- DevTools already: `StoryDebugStatus` (F5 departure stub, F9 new day), test harnesses. New Input System only.

## Phase A: Dev Panel (DevTools only, low risk)

Goal: one toggleable in-game panel for testing. Proposed (confirm with the user in one question round before coding):

1. `DevTools/DevPanel.cs` — MonoBehaviour, IMGUI (`OnGUI`), toggle key **F1** via `Keyboard.current` (no `UnityEngine.Input`).
   Compiled only in Editor / Development builds (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`). Finds `StorySystemsHost` in the scene.
2. Buttons (each calls an **existing** API; add a small public method on the host only if none exists):
   - **Reload scene** (`SceneManager.LoadScene(active)`) = full reset of the day.
   - **New day** (`BeginNewDay()`), **Set day 1 / 2 / 3** (needs the day counter from Phase B; show disabled until then).
   - **Reset Investigate budget**, **Merit +1 / −1 / reset**, **Advance 1 station** (`TrainJourney`), **Trigger departure** (F5 stub).
   - Read-only: current day, station, Merit, budget, event states (`EventDirector.GetState`), set story flags.
3. Merge F9/F5 into the panel or keep them (ask). Add the panel object to `BaoEvent_Test.unity` **in the Editor (MCP)**, save scene.
4. Tests: one EditMode test for any new host method; full EditMode suite at the end. Manual test steps for the user.
5. Docs: DEV_NOTES § Tooling (one line for the panel), PROJECT_STATUS snapshot.

## Phase B: Ngày 2 skeleton (needs decisions first)

Present these to the user with a recommendation **before coding** (CLAUDE.md: architecture decisions need approval):

| # | Decision | Recommendation (PROPOSED) |
|---|---|---|
| B1 | Where is the day stored? | `int CurrentDay` (1–3) in `StoryState`/host, `BeginNewDay()` increments it; flags persist across days |
| B2 | Same scene or new scene for Day 2? | Same train scene; per-day data (`SeatSetup_Day2.asset`, day-specific NPC list) chosen by `CurrentDay` |
| B3 | Day 1 flows on Day 2? | Each `*EventFlow` `CanStart()` also checks `CurrentDay == 1`; Day 1 NPCs hidden on Day 2 unless the user says they return |
| B4 | Day 2 NPCs now | Placeholder only: GameObject + `NpcActor`, `NpcIds` const, a 1–2 line placeholder click dialogue marked `[PLACEHOLDER]`; no event flow, flags or Merit |
| B5 | Test scene | Reuse `BaoEvent_Test.unity` + Dev Panel "Set day 2" |

Then: implement B1–B5 per DEV_NOTES "Adding content"; EditMode tests (day counter, Day 1 flows don't start on Day 2, Day 2 NPC
ids/dialogue load); full suite; record decisions in DECISION_LOG and new questions in OPEN_QUESTIONS; update PROJECT_STATUS.

## Input from the user (2026-11-25, user decision; the user will rewrite flows/dialogue later)

**Scope for Phase B:** add all 7 characters as NPCs (GameObject + `NpcActor` + `NpcIds` + short `[PLACEHOLDER]` click dialogue
based only on the text below). Investigate spots, seat requests, exposure choices, the mini-game and Merit/time rewards are
**out of scope** — list them as follow-up tasks in OPEN_QUESTIONS, don't build them now. Record the list below in DECISION_LOG.

| # | NPC | Role | Content (verbatim from the user) |
|---|---|---|---|
| 8 | Nguyên | Asks for seat | Giả danh quyên góp từ thiện, trông tri thức và đáng tin, đeo đồng hồ sang. Investigate phát hiện tem hộp dán xấu và đồng hồ đắt tiền. Điều tra cả hai mở lựa chọn vạch trần. |
| 9 | Khang | Fake station staff, asks for seat | Bụng béo, giả vờ mệt vì ca làm và hứa sẽ chiếu cố người chơi. Thẻ nhân viên BL-10 (Bất Lương). |
| 10 | Chú Bảy | Asks for seat, interaction | 41 tuổi, chất phác, mặc đồ shipper, bị thương một tay. Từ chối ghế vì sắp xuống ga. Người chơi có thể giúp chú mang thùng nước xuống ga để nhận thêm Công quả. |
| 11 | Cô Hạnh | Day 2 character | Đeo khẩu trang, ăn mặc kín đáo, mang túi lớn có đồ được bọc kín. Thực ra mang hộp cơm và đồ dùng cho chồng con ở xa. Là ví dụ cho việc nhìn thấy chưa chắc đã hiểu đúng. |
| 12 | Cô Lan | Asks for seat | Tóc bạc, mang túi trái cây. Người tốt bụng bình thường, không có bí mật đặc biệt. |
| 13 | Chú Trần | Side, interaction | Người từ quê lên Sài Gòn, mang cuốn sổ và cây bút. Investigate sổ thấy chú đang tập viết tên con gái là Ánh Dương. Chú từng ép con học IT dù cô không thích. Đã lên Sài Gòn 2 ngày nhưng chưa dám gặp con vì biết cô còn giận gia đình. |
| 14 | Anh Hưng | Side, interaction | Thợ sửa đồng hồ, mang theo một chiếc đồng hồ đang sửa. Mời người chơi thử mini-game chỉnh kim giờ và kim phút có liên kết chuyển động. |

**Khang exposure (later task):** if the player talked to Chương on Day 1 (existing flag `D1_CHUONG_LC_KNOWLEDGE`,
`StoryFlags.ChuongLcKnowledge`) they know real staff codes start with "LC" → an exposure choice opens. Otherwise no such choice.
Refusing the seat because of suspicion costs **no** Merit; the player never has to prove Khang is fake.

**Anh Hưng mini-game (later task):** dragging the minute hand moves the hour hand; dragging the hour hand moves the minute hand
12× faster; goal = set the requested time. Win: Hưng gives a watch, unlocks an Achievement, +30 s play time today and for the
next day/turn. Depends on the Timer (P1-39 – P1-41, not implemented) and an Achievement system (none exists) → open questions.

**Links to Day 1:** Chú Trần's daughter is Ánh Dương (Day 1 NPC, DL-501); Khang's exposure uses Chương's Day 1 flag. So story
flags must persist across days (B1).

Still unknown (ask, don't guess): Day 2 seat layout / carriage; do Day 1 NPCs appear on Day 2.
