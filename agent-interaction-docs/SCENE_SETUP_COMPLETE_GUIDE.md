# Scene Setup - Complete Guide

## 🎯 Two-Step Process (Recommended)

If your manual setup failed or you have artifacts in the scene, follow this **clean** two-step process:

### Step 1: Clean Up Scene
This removes ALL game-related objects, leaving only the Main Camera.

### Step 2: Setup Game Scene  
This creates everything fresh from scratch.

---

## 📋 Instructions

### 1. Open Unity Editor
```bash
# Open Unity Hub and select:
/Users/vinpanathan/projects/game_project/clients/unity
```

### 2. Wait for Compilation
- Watch the bottom-right corner of Unity
- Wait until it says "Compilation Complete" or the spinning circle stops
- Usually takes 10-30 seconds

### 3. Open GameScene
- In **Project** tab (bottom), navigate to: `Assets/Scenes/`
- Double-click **GameScene.unity**

### 4. Clean Up (Remove Old Artifacts)
At the top menu bar:

**Option A: Clean Up Scene (Recommended)**
- Click: `Aadu Puli Attam` → `1. Clean Up Scene (Reset)`
- Click **"Yes, Clean Up"**
- You'll see a confirmation showing how many objects were removed

**Option B: Nuclear Reset (If Cleanup Doesn't Work)**
- Click: `Aadu Puli Attam` → `Reset Scene to Empty`
- Click **"Yes, Reset Everything"**
- This deletes EVERYTHING except Main Camera

### 5. Setup Game Scene
- Click: `Aadu Puli Attam` → `2. Setup Game Scene`
- Click **"Yes, Setup"**
- Wait a few seconds...
- Success dialog appears! ✅

### 6. Verify Setup
Look at the **Hierarchy** panel (left side). You should see:
```
Main Camera
GameController
Canvas
  UIManager
    TurnText
    MessageText
    GoatCountText
    TigerCountText
  GameOverPanel (inactive)
    GameOverText
    NewGameButton
      Text
EventSystem
```

### 7. Test in Unity Editor
1. Click the **Play** button (▶️) at the top center
2. You should see:
   - Game board with grid lines and dots
   - 3 red circles (tigers) at top positions
   - Blue dots for empty positions
   - UI text showing "Current Turn: Goat", "Goats: 0/15", etc.
   - Message: "Click to place a goat"

3. **Play the game:**
   - Click any blue dot to place a goat (it turns into a blue circle)
   - AI (Tiger) moves automatically
   - Continue placing goats
   - After 15 goats, you enter movement phase
   - Click a goat, then click adjacent position to move

4. Click **Stop** (■) to exit play mode

### 8. Build for Mac
```bash
cd /Users/vinpanathan/projects/game_project
./scripts/build-mac.sh
```

The game will be at: `clients/unity/Builds/Mac/Aadu Puli Attam.app`

---

## 🔧 What Each Menu Item Does

### `Aadu Puli Attam` → `1. Clean Up Scene (Reset)`
**Purpose**: Remove all game-related objects from the scene
**Removes:**
- GameController, Canvas, EventSystem, UIManager
- Any UI elements (Text, Images, Buttons)
- Any objects with AaduPuliAttam scripts
**Keeps:**
- Main Camera (essential for viewing)

**Use this when:**
- Manual setup failed
- You want to start over
- Setup script isn't working due to conflicts

### `Aadu Puli Attam` → `Reset Scene to Empty`
**Purpose**: Nuclear option - delete everything except Main Camera
**Use this when:**
- Clean Up didn't work
- Scene is corrupted
- You're getting strange errors

### `Aadu Puli Attam` → `2. Setup Game Scene`
**Purpose**: Create all game objects and UI from scratch
**Creates:**
- GameController with BoardRenderer
- Complete UI system
- All references automatically connected

**Use this after:**
- Running Clean Up first
- Opening a fresh GameScene.unity

---

## 🚨 Troubleshooting

### Issue: Menu doesn't show "Aadu Puli Attam"
**Cause**: Scripts haven't compiled yet
**Solution**: 
1. Wait for bottom-right corner to say "Compilation Complete"
2. If it shows errors, check the Console tab (bottom)
3. Look for any red error messages

### Issue: Setup runs but nothing appears
**Cause**: Wrong scene is open
**Solution**:
1. Make sure you have `Assets/Scenes/GameScene.unity` open
2. Check the Scene tab title - should say "GameScene"
3. Re-open the scene: `Assets/Scenes/GameScene.unity`

### Issue: Some objects missing after setup
**Cause**: Partial cleanup or conflicts
**Solution**:
1. Run `Reset Scene to Empty` (nuclear option)
2. Then run `2. Setup Game Scene` again

### Issue: Can't click on board positions in Play mode
**Cause**: Missing EventSystem
**Solution**:
1. Check Hierarchy for "EventSystem" object
2. If missing, run setup again
3. Verify EventSystem has components: EventSystem + StandaloneInputModule

### Issue: UI text doesn't show
**Cause**: Canvas not set up correctly
**Solution**:
1. Select Canvas in Hierarchy
2. Check Inspector:
   - Canvas → Render Mode: Screen Space - Overlay
   - Canvas Scaler → UI Scale Mode: Scale With Screen Size
3. If wrong, run setup again

### Issue: Board not visible
**Cause**: Camera settings wrong
**Solution**:
1. Select Main Camera
2. In Inspector set:
   - Projection: Orthographic ✓
   - Size: 3.5
   - Position: X=-2, Y=2, Z=-10
   - Clear Flags: Solid Color
   - Background: Light blue

### Issue: Script compilation errors
**Possible causes:**
1. Missing files - check that these exist:
   - `Assets/Scripts/UI/GameController.cs`
   - `Assets/Scripts/UI/BoardRenderer.cs`
   - `Assets/Scripts/UI/UIManager.cs`
   - `Assets/Scripts/GameState.cs`
   - `Assets/Scripts/Board.cs`

2. Wrong assembly references - check:
   - `Assets/Editor/AaduPuliAttam.Editor.asmdef` exists
   - It references: `AaduPuliAttam` and `UnityEditor`

---

## 📊 Expected Console Output

When you run **Clean Up Scene**, you should see:
```
Starting scene cleanup...
Removing: GameController
Removing: Canvas
Removing: EventSystem
✓✓✓ Cleanup complete! Removed 5 objects. ✓✓✓
```

When you run **Setup Game Scene**, you should see:
```
Starting game scene setup...
Cleaning up existing objects...
✓ Created GameController with BoardRenderer
✓ Created Canvas
✓ Created EventSystem
✓ Created UIManager
✓ Created UI text elements
✓ Created Game Over Panel
✓ Created New Game Button
✓ Wired up all references
✓✓✓ Game scene setup complete! ✓✓✓
```

---

## 🎮 Game Controls (After Setup)

### Placement Phase (Goats 1-15):
- **You**: Click empty positions (blue dots) to place goats
- **AI**: Moves tigers automatically after your turn
- **Goal**: Place all 15 goats strategically

### Movement Phase (After 15 goats):
- **You**: 
  1. Click one of your goats (blue circles)
  2. It highlights/selects
  3. Click an adjacent empty position
  4. Goat moves there
- **AI**: Automatically moves/captures
- **Goal**: Block all tigers OR avoid losing 5 goats

### Win Conditions:
- **Tiger Wins**: Captures 5 goats → Game Over
- **Goat Wins**: All tigers blocked → Game Over
- **New Game**: Click "New Game" button to restart

---

## ✅ Success Checklist

Before building, verify:
- [ ] Unity Editor shows game board with 3 tigers
- [ ] Can place goats by clicking
- [ ] AI moves tigers automatically
- [ ] UI shows turn, goat count, captured count
- [ ] Can complete a full game (15 goat placements)
- [ ] Game Over screen appears with New Game button
- [ ] New Game button restarts properly

---

## 🚀 Next Steps

1. ✅ Clean up scene: `Aadu Puli Attam → 1. Clean Up Scene`
2. ✅ Setup scene: `Aadu Puli Attam → 2. Setup Game Scene`
3. ✅ Test in Editor: Press Play ▶️
4. ✅ Build Mac: `./scripts/build-mac.sh`
5. ✅ Test Mac build
6. 🎯 Build Windows: `./scripts/build-windows.sh`
7. 🎯 Test on Windows laptop

Good luck! 🎉

