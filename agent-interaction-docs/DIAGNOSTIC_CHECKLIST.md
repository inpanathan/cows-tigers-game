# Quick Diagnostic Steps

## What debug logs do you see in the Console?

After you:
1. Press Play
2. Select a role (Tiger or Goat)
3. Click a difficulty button (Easy/Medium/Hard)

**Do you see ANY of these messages?**
- [ ] "GameController.ShowDifficultySelection called"
- [ ] "DifficultySelectionUI found, showing selection..."
- [ ] "DifficultySelectionUI.ShowSelection called"
- [ ] "Difficulty selection panel activated"
- [ ] "Easy button wired up"
- [ ] "Medium button wired up"
- [ ] "Hard button wired up"
- [ ] "Difficulty button clicked: ..."
- [ ] "Panel hidden, invoking callback..."
- [ ] "Callback invoked"
- [ ] "GameController.OnDifficultySelected: ..."

## If you see NONE of these logs:

This means the scene setup didn't work properly. Let me create a verification script.

