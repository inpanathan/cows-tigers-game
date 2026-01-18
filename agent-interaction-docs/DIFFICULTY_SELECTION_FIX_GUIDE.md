# Difficulty Selection Not Working - Solution

## Problem
After selecting difficulty level (Easy/Medium/Hard), the game doesn't proceed to the game board.

## Diagnostic Steps

### Step 1: Run Scene Verification

A new menu item has been added to help diagnose the issue:

1. In Unity Editor (NOT in Play Mode)
2. Go to: **`Aadu Puli Attam → 3. Verify Scene Setup`**
3. Check the Console for results

This will tell us exactly what's missing from the scene.

### Step 2: Based on Verification Results

#### If All Checks Pass ✅
The scene is set up correctly, but there's a runtime issue. When you play:
1. Check Console for debug logs
2. Tell me which is the **LAST** message you see after clicking difficulty

#### If Some Checks Fail ❌
The scene wasn't set up correctly. Follow Step 3 below.

---

## Step 3: Complete Scene Re-Setup

### 3A: Stop Play Mode
If currently playing, click the **Stop** button

### 3B: Clean Up
In Unity menu bar:
```
Aadu Puli Attam → 1. Clean Up Scene
```

### 3C: Setup Scene
In Unity menu bar:
```
Aadu Puli Attam → 2. Setup Game Scene
```

### 3D: Verify Setup
In Unity menu bar:
```
Aadu Puli Attam → 3. Verify Scene Setup
```

**Expected result**: Dialog says "All checks passed!"

### 3E: Save Scene
Press **Cmd+S** (Mac) or **Ctrl+S** (Windows)

### 3F: Test
1. Press **Play**
2. Select role (Tiger/Goat)
3. **Check Console** - You should see:
   ```
   GameController.ShowDifficultySelection called
   DifficultySelectionUI found, showing selection...
   DifficultySelectionUI.ShowSelection called
   Difficulty selection panel activated
   Easy button wired up
   Medium button wired up
   Hard button wired up
   ```
4. Click difficulty button
5. **Check Console** - You should see:
   ```
   Difficulty button clicked: Easy
   Panel hidden, invoking callback...
   Callback invoked
   GameController.OnDifficultySelected: Easy
   Game initialized. Human plays: Tiger, Difficulty: Easy, Starting player: Tiger
   ```

---

## If Still Not Working After Scene Re-Setup

### Check 1: Are difficulty buttons visible?
- After role selection, do you see 3 colored buttons (Green/Yellow/Red)?
- **Yes** → Buttons exist but not clickable (see Check 2)
- **No** → Panel didn't show (see Check 3)

### Check 2: Can you click the buttons?
Try clicking multiple times, different buttons.
- Check Console after each click
- If NO logs appear → EventSystem issue or buttons not wired up

### Check 3: What do you see instead?
- Empty board?
- Still on role selection?
- Black screen?
- Something else?

---

## Common Issues & Fixes

### Issue: "difficultySelectionUI is NULL"
**Cause**: GameController not wired up
**Fix**: Re-run scene setup (Steps 3B-3E)

### Issue: Buttons visible but not clickable
**Cause**: EventSystem missing or buttons have no Image component
**Fix**: 
1. Check Hierarchy for "EventSystem" GameObject
2. Check DifficultySelectionPanel buttons have Image component

### Issue: Panel doesn't appear at all
**Cause**: Panel starts inactive or hidden
**Check**: In Hierarchy, find "DifficultySelectionPanel" - is it there?

### Issue: Buttons clickable but nothing happens
**Cause**: Callback not wired up
**Check Console**: Should see "Difficulty button clicked: ..."

---

## Manual Inspection Guide

If automated verification doesn't help:

### 1. Check Hierarchy

In Unity Hierarchy, you should see:

```
Canvas
├── UIManager (with children)
├── GameOverPanel
├── RoleSelectionPanel
└── DifficultySelectionPanel ← MUST EXIST
    ├── TitleText
    ├── DescriptionText
    ├── EasyButton ← MUST EXIST
    │   └── Text
    ├── MediumButton ← MUST EXIST
    │   └── Text
    └── HardButton ← MUST EXIST
        └── Text
```

### 2. Check GameController Inspector

Select **GameController** in Hierarchy.

In Inspector, **GameController (Script)** component should show:
- Board Renderer: ✅ (should reference itself)
- Ui Manager: ✅ (should reference UIManager GameObject)
- Role Selection UI: ✅ (should reference RoleSelectionPanel)
- **Difficulty Selection UI: ✅ (should reference DifficultySelectionPanel)**

If any show "None (Missing)", that's the problem!

### 3. Check DifficultySelectionPanel Inspector

Select **DifficultySelectionPanel** in Hierarchy.

Should have **DifficultySelectionUI (Script)** component with:
- Selection Panel: ✅ (self-reference to DifficultySelectionPanel)
- Easy Button: ✅ (reference to EasyButton)
- Medium Button: ✅ (reference to MediumButton)
- Hard Button: ✅ (reference to HardButton)
- Title Text: ✅ (reference to TitleText)

### 4. Check Button Components

Select **EasyButton** (or Medium/Hard) in Hierarchy.

Should have these components:
- ✅ Rect Transform
- ✅ Image (important for clicking!)
- ✅ Button (with onClick events)

---

## Action Items

**Please do these in order:**

1. **Run**: `Aadu Puli Attam → 3. Verify Scene Setup`
2. **Report**: Did it pass or fail? What errors in Console?
3. **If failed**: Re-run Clean + Setup + Verify
4. **Test in Play Mode**: What debug logs do you see?
5. **Report**: What's the LAST debug message before it stops?

This will tell us exactly where the issue is!

---

## Note About AudioListener Warning

The message:
```
AudioListener component deleted: Component belongs to a disabled built-in package.
```

This is harmless and unrelated to the difficulty selection issue. It's just Unity complaining about an audio package. Ignore it.

---

**Next**: Run the verification tool and let me know the results! 🔍

