# Board Not Rendering - Quick Fix Guide

## Issue
Board not showing up after the coordinate changes.

## Likely Causes & Fixes

### Fix 1: Re-run Scene Setup (MOST LIKELY)

The camera and scene need to be reconfigured for the new board coordinates.

**Steps:**
1. **Stop Play Mode**
2. Go to: `Aadu Puli Attam → 1. Clean Up Scene`
3. Go to: `Aadu Puli Attam → 2. Setup Game Scene`
4. **Press Play**

This will:
- Set camera to correct position (0, 0.75, -10)
- Set camera size to 6.0 (large enough to see apex at 3.5)
- Create all board objects fresh

---

### Fix 2: Manual Camera Adjustment (If Scene Setup Fails)

If you can't run scene setup:

1. **In Unity Hierarchy**, select **Main Camera**
2. **In Inspector**, set these values:
   - Position: X=0, Y=0.75, Z=-10
   - Projection: Orthographic
   - Size: 6.0
   - Clear Flags: Solid Color
   - Background: Light color (RGB 0.95, 0.90, 0.85)

3. **Press Play** to test

---

### Fix 3: Check GameController Exists

The board won't render without GameController:

1. Look in **Hierarchy** for "GameController"
2. If missing, run scene setup (Fix 1)

---

### Fix 4: Check Console for Errors

1. Open Unity **Console** window
2. Look for any error messages
3. If you see errors, share them and I'll fix

---

## Quick Diagnostic Checklist

When you press Play, check:

- [ ] **Hierarchy has**:
  - GameController (with BoardRenderer)
  - Main Camera
  - Canvas (with UI)
  - EventSystem

- [ ] **Console shows** (in Play Mode):
  - "Starting game scene setup..." (or similar)
  - No red error messages

- [ ] **Game View shows**:
  - Light background
  - Board lines and points
  - UI text at top

---

## What Should Be Visible

**When working, you should see:**

1. **Light warm background** (beige/cream)
2. **Black board lines** forming gopuram shape
3. **Colored point numbers** (blue/green/brown)
4. **UI text at top** (role selection or game info)
5. **23 board points** arranged in pyramid

**Apex (point 0)** at top, 4 rows below spreading outward

---

## Most Likely Solution

**90% chance this fixes it:**
```
1. Stop Play Mode
2. Aadu Puli Attam → Clean Up Scene
3. Aadu Puli Attam → Setup Game Scene
4. Press Play
```

The scene setup will configure everything correctly for the new coordinates!

---

## If Still Not Working

Try these in order:

### A. Check if Play Mode is active
- Press the **Play button** if not already playing
- Scene view won't show the game - use **Game view**

### B. Switch to Game View
- Click the **Game tab** (not Scene tab)
- Game tab shows what the camera sees

### C. Check Camera Layer
- Camera might be set to wrong culling mask
- Select Main Camera → Inspector → Culling Mask → Everything

### D. Restart Unity
- Sometimes Unity needs a restart after major changes
- Save, close Unity, reopen project

---

## Expected Board Coordinates

The board now spans:
- **Top (apex)**: Y = 3.5
- **Bottom (row 4)**: Y = -2.0
- **Left edge**: X ≈ -3.64
- **Right edge**: X ≈ 3.64

Camera at Y=0.75 with size 6.0 should see all of this!

---

## Quick Test

To verify the board exists but just isn't visible:

1. In Play Mode
2. Open **Hierarchy**
3. Expand **GameController**
4. Do you see **lots of child objects**?
   - Node_0, Node_1, ... Node_22
   - Line_X_Y objects
   - Label_0, Label_1, etc.

**If YES**: Board exists, just camera issue
**If NO**: Board not created, run scene setup

---

**Most likely fix: Re-run Scene Setup!** That should make everything visible. 🎯

