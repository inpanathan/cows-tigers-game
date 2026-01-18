# Automated Scene Setup - Quick Start Guide

## ✨ One-Click Scene Setup!

I've created an automated script that sets up your entire game scene with a single click.

## How to Use

### Step 1: Open Unity Editor
```bash
# Open Unity Hub and select the project at:
/Users/vinpanathan/projects/game_project/clients/unity
```

### Step 2: Wait for Scripts to Compile
- Unity will automatically compile the new `SceneSetupUtility.cs` script
- Watch the bottom-right corner - wait until it says "Compilation Complete"
- This usually takes 10-30 seconds

### Step 3: Open the Game Scene
- In Unity, go to **Project** tab (bottom)
- Navigate to: `Assets/Scenes/`
- Double-click **GameScene.unity** to open it

### Step 4: Run the Setup Script
**Option A: Via Menu (Recommended)**
1. At the top menu bar, click: **Aadu Puli Attam** → **Setup Game Scene**
2. A dialog will appear asking for confirmation
3. Click **Yes**
4. Wait a few seconds...
5. You'll see a success message! ✅

**Option B: Via Context Menu**
1. Right-click in the Hierarchy window
2. Look for "Aadu Puli Attam" or "Setup" options
3. Click to run

### Step 5: Test the Game
1. Click the **Play** button (▶️) at the top center of Unity Editor
2. You should now see:
   - A game board with lines and positions
   - 3 red tigers at the top positions  
   - Blue dots for empty positions
   - UI showing "Current Turn: Goat" and "Goats: 0/15"
   - Instructions to place goats

3. **Try playing:**
   - Click any empty position to place a goat (blue circle)
   - Tiger (AI) will move automatically
   - Continue placing all 15 goats
   - After that, click a goat then click adjacent position to move

4. Click **Stop** (■) to exit play mode

### Step 6: Build for Mac
Once you've tested it works in the editor:
```bash
cd /Users/vinpanathan/projects/game_project
./scripts/build-mac.sh
```

The game will be built to: `clients/unity/Builds/Mac/Aadu Puli Attam.app`

---

## What the Script Creates

The automated setup creates:

### Game Objects
- ✅ **GameController** - Main game logic + BoardRenderer
- ✅ **Canvas** - UI container
- ✅ **EventSystem** - Handles input
- ✅ **UIManager** - Manages all UI elements

### UI Elements
- ✅ **TurnText** - Shows current player (top left)
- ✅ **MessageText** - Shows game messages (top center)
- ✅ **GoatCountText** - Shows goats placed (top right)
- ✅ **TigerCountText** - Shows goats captured (top right)
- ✅ **GameOverPanel** - End game screen (hidden initially)
- ✅ **GameOverText** - Victory message
- ✅ **NewGameButton** - Restart button

### All References Wired Up
- ✅ GameController → BoardRenderer
- ✅ GameController → UIManager
- ✅ UIManager → All UI text elements
- ✅ Button → RestartGame function

---

## Troubleshooting

### "Aadu Puli Attam menu doesn't appear"
**Solution**: Wait for scripts to compile. Check Console tab for any errors.

### "Setup runs but nothing appears in scene"
**Solution**: 
1. Make sure GameScene.unity is open (not a different scene)
2. Look in the Hierarchy panel - you should see GameController, Canvas, EventSystem
3. If not, check Console for error messages

### "Game shows blank screen even after setup"
**Solution**: 
1. In Unity Editor, select the Main Camera
2. Check Inspector: 
   - Clear Flags: Solid Color
   - Background: Light blue color
   - Projection: Orthographic ✓
   - Size: 3.5
   - Position: X=-2, Y=2, Z=-10

### "Can't click on board positions"
**Solution**: Make sure EventSystem exists in the scene (setup script creates it automatically)

### "Script compilation errors"
**Solution**: Check that all required files exist:
- `Assets/Scripts/UI/GameController.cs`
- `Assets/Scripts/UI/BoardRenderer.cs`
- `Assets/Scripts/UI/UIManager.cs`
- `Assets/Editor/AaduPuliAttam.Editor.asmdef`

---

## Manual Verification

After running the script, verify in Unity Editor:

1. **Hierarchy should show:**
   ```
   Main Camera
   GameController
   Canvas
     - UIManager
       - TurnText
       - MessageText
       - GoatCountText
       - TigerCountText
     - GameOverPanel (inactive)
       - GameOverText
       - NewGameButton
   EventSystem
   ```

2. **GameController Inspector should show:**
   - Board Renderer: ✓ (self-reference)
   - UI Manager: ✓ (reference to UIManager)
   - Human Plays Goat: ☑ Checked
   - Human Plays Tiger: ☐ Unchecked
   - AI Difficulty: 4

3. **UIManager Inspector should show:**
   - All text fields filled with references
   - Game Over Panel: ✓
   - New Game Button: ✓

---

## Game Controls

### Placement Phase (First 15 moves):
- **You (Goat)**: Click empty positions to place goats
- **AI (Tiger)**: Moves automatically

### Movement Phase:
- **You (Goat)**: Click your goat, then click adjacent empty position
- **AI (Tiger)**: Moves/captures automatically

### Win Conditions:
- **Tiger wins**: Captures 5 goats (game ends)
- **Goat wins**: All tigers blocked with no legal moves

---

## Next Steps

1. ✅ Run setup script in Unity
2. ✅ Test in Unity Editor (Play mode)
3. ✅ Build for Mac: `./scripts/build-mac.sh`
4. ✅ Test the Mac build
5. 🎮 Build for Windows: `./scripts/build-windows.sh`
6. 🎮 Test Windows build on your Windows laptop

Enjoy your game! 🎉

