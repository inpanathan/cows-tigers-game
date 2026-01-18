# Difficulty Selection Not Proceeding - Debug Guide

## Issue
After selecting difficulty level, game doesn't proceed to the actual game board.

## Changes Made

### Added Debug Logging

**Files Updated:**
1. `DifficultySelectionUI.cs` - Added detailed logging
2. `GameController.cs` - Added logging for difficulty flow

### Debug Points Added:

**In DifficultySelectionUI:**
- When `ShowSelection()` is called
- When panel is activated (or if it's NULL)
- When each button is wired up (or if NULL)
- When difficulty button is clicked
- When panel is hidden
- When callback is invoked

**In GameController:**
- When `ShowDifficultySelection()` is called
- When `difficultySelectionUI` is found or NULL
- When `OnDifficultySelected()` is called

## How to Debug

### Step 1: Re-run Scene Setup

The issue is likely that the difficulty selection UI wasn't wired up correctly.

1. **Stop Play Mode** (if running)
2. Go to: `Aadu Puli Attam → 1. Clean Up Scene`
3. Go to: `Aadu Puli Attam → 2. Setup Game Scene`
4. **Save** (Cmd+S / Ctrl+S)

### Step 2: Test and Check Console

1. **Press Play**
2. **Choose Role** (Tiger or Goat)
3. **Watch the Console** for these messages:

**Expected Console Output:**
```
GameController.ShowDifficultySelection called
DifficultySelectionUI found, showing selection...
DifficultySelectionUI.ShowSelection called
Difficulty selection panel activated
Easy button wired up
Medium button wired up
Hard button wired up
```

4. **Click a Difficulty Button** (Easy/Medium/Hard)

**Expected Console Output:**
```
Difficulty button clicked: Easy (or Medium/Hard)
Panel hidden, invoking callback...
Callback invoked
GameController.OnDifficultySelected: Easy
Game initialized. Human plays: Tiger, Difficulty: Easy, Starting player: Tiger
```

### Step 3: Diagnose Issues

#### Issue A: "difficultySelectionUI is NULL!"
**Cause**: Scene setup didn't wire up the difficulty UI
**Fix**: Re-run scene setup (Step 1)

#### Issue B: "selectionPanel is NULL!"
**Cause**: The difficulty panel wasn't created properly
**Fix**: Re-run scene setup (Step 1)

#### Issue C: "easyButton is NULL!" (or medium/hard)
**Cause**: Buttons weren't created or wired up
**Fix**: Re-run scene setup (Step 1)

#### Issue D: Button click does nothing
**Cause**: EventSystem missing or buttons not clickable
**Checks**:
- Look for "EventSystem" in Hierarchy
- Check if difficulty panel is in front (highest in Canvas)
- Check if buttons have Image component (for raycasting)

#### Issue E: Panel doesn't hide after click
**Cause**: Callback not invoked
**Check**: Console should show "Callback invoked"

## Common Causes

### 1. Scene Not Saved After Setup
- **Solution**: Save scene after running setup (Cmd+S / Ctrl+S)

### 2. Old Scene Loaded
- **Solution**: Make sure `GameScene.unity` in Assets/Scenes is the one being played

### 3. References Lost
- **Solution**: Re-run complete scene setup (Clean → Setup)

### 4. Canvas Sorting
- **Solution**: Difficulty panel should be last child of Canvas (rendered on top)

## Manual Inspection

If debug logs don't help, inspect the scene manually:

### Check Hierarchy:
```
Canvas
├── UIManager
│   ├── TurnText
│   ├── MessageText
│   ├── TigersCountText
│   ├── GoatsCountText
│   ├── CapturedText
│   ├── DifficultyText
│   ├── TigersContainer
│   └── GoatsContainer
├── GameOverPanel
├── RoleSelectionPanel (should be inactive after selection)
└── DifficultySelectionPanel ← CHECK THIS!
    ├── TitleText
    ├── DescriptionText
    ├── EasyButton
    │   └── Text
    ├── MediumButton
    │   └── Text
    └── HardButton
        └── Text
```

### Check Inspector (Select DifficultySelectionPanel):
**DifficultySelectionUI (Script) component should have:**
- ✅ Selection Panel: → DifficultySelectionPanel (self-reference)
- ✅ Easy Button: → EasyButton
- ✅ Medium Button: → MediumButton
- ✅ Hard Button: → HardButton
- ✅ Title Text: → TitleText (Text component)
- ❓ Easy/Medium/Hard Button Text: (optional, can be null)

### Check Inspector (GameController):
**GameController component should have:**
- ✅ Board Renderer: → GameController (BoardRenderer component)
- ✅ Ui Manager: → UIManager
- ✅ Role Selection UI: → RoleSelectionPanel (RoleSelectionUI component)
- ✅ Difficulty Selection UI: → DifficultySelectionPanel (DifficultySelectionUI component)

## Quick Fix Script

If you want to verify the wiring without re-running setup, add this temporary check:

1. Select `GameController` in Hierarchy
2. In Inspector, verify all 4 fields are set
3. If any are NULL, drag the correct GameObject:
   - Role Selection UI ← RoleSelectionPanel
   - Difficulty Selection UI ← DifficultySelectionPanel

## Expected Behavior

### Correct Flow:
1. Game starts → Role Selection appears
2. Click Tiger or Goat → Role Selection hides
3. Difficulty Selection appears immediately
4. Click Easy/Medium/Hard → Difficulty Selection hides
5. Game board appears with pieces to place

### Current Issue:
- Steps 1-2 work ✅
- Step 3 appears but clicking doesn't work ❌
- Step 4-5 never happen ❌

## After Fix

Once debug logs show correct flow:
1. All debug messages appear in console
2. Difficulty panel hides after click
3. Game board appears
4. Pieces can be placed

Remove debug logs if desired (optional - they don't hurt performance).

---

## Next Steps

1. **Re-run Scene Setup** (most likely fix)
2. **Press Play and check Console**
3. **Report which debug message appears last**
   - This will tell us exactly where it's failing

If scene setup doesn't fix it, share the console output and we'll diagnose further!

