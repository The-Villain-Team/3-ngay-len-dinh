# 3 ngày lên đỉnh

A 2D narrative exploration game for Windows PC, developed collaboratively by a student team with Unity.

## Requirements

- **Unity Editor 6000.6.9f1** (install through Unity Hub; use this exact version)
- Universal 2D / URP template (already configured in the project)
- Git, or GitHub Desktop
- Visual Studio Code (recommended IDE)

## Getting started

1. Clone the repository (GitHub Desktop: *File → Clone repository*, or):
   ```
   git clone <repository-url>
   ```
2. Open **Unity Hub → Projects → Add → Add project from disk**.
3. Select the **`Game/`** folder inside the cloned repository (not the repository root).
4. Open the project with Unity **6000.6.9f1**. The first import may take several minutes.

## Repository structure

| Path | Contents |
|---|---|
| `Game/` | Unity project |
| `Game/Assets/_Project/` | Team-created game content |
| `CLAUDE.md` | Project conventions, Unity file rules, and Git workflow |
| `PROJECT_STATUS.md` | Where the project stands now (read first) |
| `Documentation/Technical/DEV_NOTES.md` | How to change each system: APIs, hooks, gotchas, test commands |
| `Documentation/Technical/UNITY_WORKFLOW.md` | Unity/Git workflow details: layout, VS Code, folders, when Unity must be closed |

See [CLAUDE.md](CLAUDE.md) for contribution rules before making changes.
