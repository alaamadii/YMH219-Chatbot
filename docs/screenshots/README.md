# Application screenshot evidence

This directory is intentionally awaiting authentic Windows application screenshots. A diagram, mockup, generated picture, terminal output or manually constructed transcript does not satisfy the instructor's screenshot requirement.

## Required captures
1. `01-chat-response.png` — running WinForms window after one actual Ollama response.
2. `02-context-follow-up.png` — same application showing an actual context-dependent follow-up. An additional `03-offline-recovery.png` may show genuine recoverable error feedback.

Use a downloaded local model with cloud disabled, synthetic course-related text and the actual app. Keep the window/title and question/reply readable; do not expose personal data, API credentials or other windows. Save the PNG files only after capture. No fake answers.

After files exist, edit the reserved Screenshots section in the root README:
```markdown
### Actual model response
![Actual Ollama chat response](docs/screenshots/01-chat-response.png)

### Context follow-up
![Actual conversation follow-up](docs/screenshots/02-context-follow-up.png)
```

Only link files actually captured. Record date, tested commit, Windows/.NET/Ollama versions, model and observations in [manual acceptance](../MANUAL_ACCEPTANCE.md) and update [submission checklist](../SUBMISSION_CHECKLIST.md). Review images before pushing to the public repository. Do not commit private chat archives, raw local logs or generated build directories.
