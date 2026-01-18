# Apply UI Improvements - Quick Guide

## ✅ All Changes Complete!

All 8 UI improvements have been implemented:

1. ✅ Difficulty selection now appears
2. ✅ Board moved below top text
3. ✅ 3 tigers shown on left side
4. ✅ 15 goats shown on right side
5. ✅ Counters update as pieces placed
6. ✅ Font sizes increased (32-42pt)
7. ✅ Three color codes: Orange (Tigers), Cream (Goats), Red (Captured)
8. ✅ Captured goats on separate line

## To Apply in Unity:

### Step 1: Stop Play Mode
If the game is running, click the **Stop** button (or press Cmd+P on Mac)

### Step 2: Clean Up Scene
In Unity menu bar:
```
Aadu Puli Attam → 1. Clean Up Scene
```

### Step 3: Setup Scene
In Unity menu bar:
```
Aadu Puli Attam → 2. Setup Game Scene
```

### Step 4: Save
Press **Cmd+S** (Mac) or **Ctrl+S** (Windows) to save the scene

### Step 5: Play!
Press the **Play** button (or press Cmd+P)

---

## What You'll Experience:

### 🎮 Game Start Sequence:

**1. Role Selection**
```
┌─────────────────────────────────┐
│     Choose Your Role            │
│  You will always go first!      │
│                                  │
│  [Play as TIGER]  [Play as GOAT]│
│     (Attack)         (Defend)   │
└─────────────────────────────────┘
```

**2. Difficulty Selection** ← **NOW APPEARS!**
```
┌─────────────────────────────────────────┐
│     Select Difficulty Level             │
│  Choose how challenging you want the    │
│       AI opponent to be                 │
│                                          │
│  [EASY]     [MEDIUM]      [HARD]        │
│ Beginner     Normal       Expert        │
│ Depth: 2    Depth: 5     Depth: 8      │
└─────────────────────────────────────────┘
```

**3. Game Board**
```
Top Bar (Larger Fonts):
Current Turn: Tiger (orange)    Phase: Placing Tigers    Tigers: 0/3 (orange)
AI Difficulty: Medium                                     Goats: 0/15 (cream)
                                                          Goats Captured: 0/5 (red)

Left Side:          CENTER:              Right Side:
  Tigers            ───────                Goats
   🟧                  ◯                   🟨🟨🟨
   🟧                 ◯ ◯                  🟨🟨🟨
   🟧                ◯ ◯ ◯                 🟨🟨🟨
                   ◯ ◯ ◯ ◯                🟨🟨🟨
(3 orange         [GAME BOARD]           🟨🟨🟨
  icons)         (moved down)           (15 cream
                                          icons)
```

### 📝 As You Play:

- **Place Tigers**: Left side icons decrease (3 → 2 → 1 → 0)
- **Place Goats**: Right side icons decrease (15 → 14 → ... → 0)
- **Capture Goats**: Red "Goats Captured" counter increases (0 → 1 → 2 ...)
- **Text Updates**: All counters update in real-time with color coding

---

## 🎨 Color Legend:

| Element | Color | RGB Value |
|---------|-------|-----------|
| **Tigers** | 🟧 Orange | (255, 128, 0) |
| **Goats** | 🟨 Cream | (230, 217, 179) |
| **Captured** | 🟥 Red | (255, 77, 77) |
| **Difficulty Easy** | 🟩 Light Green | (128, 230, 128) |
| **Difficulty Medium** | 🟨 Yellow | (255, 230, 102) |
| **Difficulty Hard** | 🟥 Light Red | (255, 128, 128) |

---

## 🐛 Troubleshooting:

**Issue**: Difficulty selection doesn't appear
- **Solution**: Make sure you ran "Clean Up Scene" before "Setup Game Scene"

**Issue**: Icons not showing on sides
- **Solution**: Check that TigersContainer and GoatsContainer were created during setup

**Issue**: Text too small or wrong color
- **Solution**: Re-run "Setup Game Scene" - font sizes are now 32-42pt with proper colors

**Issue**: Board overlaps with text
- **Solution**: Board has been moved down - re-run setup if it still overlaps

---

## 📊 Technical Details:

**Files Modified**: 3
- `BoardVisualizer.cs` - Board coordinates
- `UIManager.cs` - Text display and colors
- `SceneSetupUtility.cs` - Scene setup with new layout

**Font Size Increases**:
- Turn text: +10pt (32→42)
- Phase text: +10pt (28→38)
- All counters: +8pt (24→32)

**Camera Adjustments**:
- Position: Y=2 → Y=0
- Orthographic size: 4.0 → 4.5
- Now shows full board + side panels

---

**Ready to play with improved UI and difficulty selection!** 🎉

