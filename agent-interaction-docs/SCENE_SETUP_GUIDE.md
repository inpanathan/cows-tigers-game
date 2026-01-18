# Unity Scene Setup Guide - Aadu Puli Attam

## Problem
The game builds and runs but shows only a blue screen because the GameScene.unity is empty (only has a Camera).

## Solution: Set Up Scene in Unity Editor

### Open Unity Editor
1. Open Unity Hub
2. Open the project at: `/Users/vinpanathan/projects/game_project/clients/unity`
3. Wait for it to load (may take a minute)
4. Open `Assets/Scenes/GameScene.unity`

### Step-by-Step Scene Setup

#### 1. Create Game Controller
1. In Hierarchy, right-click → **Create Empty**
2. Rename it to `GameController`
3. In Inspector, click **Add Component**
4. Search for `GameController` script and add it
5. In Inspector, click **Add Component** again
6. Add `BoardRenderer` script

The GameController needs references:
- **Board Renderer**: Drag the GameController itself into this field (since BoardRenderer is on the same GameObject)
- **Human Plays Goat**: ☑ Checked (you play as Goat)
- **Human Plays Tiger**: ☐ Unchecked (AI plays Tiger)
- **AI Difficulty**: 4

#### 2. Create UI Canvas
1. Right-click in Hierarchy → **UI → Canvas**
2. A Canvas will be created (along with an EventSystem - keep it)
3. Select the Canvas
4. In Inspector, set **Canvas Scaler** → **UI Scale Mode** to "Scale With Screen Size"
5. Set Reference Resolution: Width: 1920, Height: 1080

#### 3. Create UI Manager GameObject
1. Right-click on Canvas → **Create Empty**
2. Rename to `UIManager`
3. Add Component → Search for `UIManager` script

#### 4. Create UI Elements

**A. Turn Display (Top Left):**
1. Right-click UIManager → **UI → Text**
2. Rename to `TurnText`
3. Position: X: -600, Y: 400 (or adjust to top-left)
4. Set text: "Current Turn: Goat"
5. Font Size: 32, Color: White

**B. Message Display (Top Center):**
1. Right-click UIManager → **UI → Text**
2. Rename to `MessageText`
3. Position: X: 0, Y: 400
4. Font Size: 28
5. Alignment: Center
6. Set text: "Click to place a goat"

**C. Goat Count (Top Right, left side):**
1. Right-click UIManager → **UI → Text**
2. Rename to `GoatCountText`
3. Position: X: 400, Y: 400
4. Font Size: 24
5. Set text: "Goats: 0/15"

**D. Captured Count (Top Right, right side):**
1. Right-click UIManager → **UI → Text**
2. Rename to `TigerCountText`
3. Position: X: 600, Y: 400
4. Font Size: 24
5. Set text: "Captured: 0"

**E. Game Over Panel:**
1. Right-click Canvas → **UI → Panel**
2. Rename to `GameOverPanel`
3. Stretch it to cover the whole screen (Anchor Presets → stretch-stretch)
4. Set Alpha to make it semi-transparent (Color: adjust A to ~180)
5. **Disable it** (uncheck the GameObject in Inspector)

**F. Game Over Text:**
1. Right-click GameOverPanel → **UI → Text**
2. Rename to `GameOverText`
3. Center it and make it large
4. Font Size: 72
5. Alignment: Center + Middle
6. Set text: "Game Over!"

**G. New Game Button:**
1. Right-click GameOverPanel → **UI → Button**
2. Rename to `NewGameButton`
3. Position it below the game over text
4. In the Button's Text child, set text: "New Game"
5. Click on the button, scroll down to **OnClick()**
6. Click **+** to add an event
7. Drag the **GameController** GameObject to the empty field
8. Select **GameController → RestartGame** from the dropdown

#### 5. Connect UI Manager References
1. Select the UIManager GameObject
2. In Inspector, you'll see empty fields for the UIManager script
3. Drag the corresponding UI elements to their fields:
   - **Turn Text** → Drag TurnText
   - **Message Text** → Drag MessageText
   - **Goat Count Text** → Drag GoatCountText
   - **Tiger Count Text** → Drag TigerCountText
   - **Game Over Panel** → Drag GameOverPanel
   - **Game Over Text** → Drag GameOverText
   - **New Game Button** → Drag NewGameButton

#### 6. Connect GameController to UIManager
1. Select the GameController GameObject
2. In Inspector, find the **UI Manager** field
3. Drag the UIManager GameObject to this field

#### 7. Save the Scene
- **File → Save** (or Ctrl/Cmd+S)

### Test in Editor
1. Click the **Play** button at the top
2. You should see:
   - A board with positions and lines
   - 3 tigers at the top positions
   - UI showing turn info
   - Clickable positions to place goats

### Build Again
After setting up the scene:
```bash
cd /Users/vinpanathan/projects/game_project
./scripts/build-mac.sh
```

---

## Alternative: Quick Start Scene Creation Script

If you're comfortable with Unity C# editor scripts, you could create this programmatically. Let me know if you want me to create an editor script that sets all this up automatically!

## Troubleshooting

**Issue**: Can't find GameController/BoardRenderer/UIManager scripts
- **Solution**: Make sure scripts have compiled. Check Console for errors.

**Issue**: UI elements don't show up
- **Solution**: Check Canvas Render Mode is "Screen Space - Overlay"

**Issue**: Board doesn't render
- **Solution**: Make sure Camera is orthographic and positioned at z: -10

**Issue**: Can't click on board positions
- **Solution**: Make sure EventSystem exists in the scene (created with Canvas)

---

## Game Controls (After Setup)

### Placement Phase (First 15 moves):
- **Goat (You)**: Click empty positions to place goats
- **Tiger (AI)**: Moves automatically after you place a goat

### Movement Phase (After 15 goats placed):
- **Goat**: Click a goat, then click an adjacent empty position
- **Tiger (AI)**: Moves automatically, can capture by jumping over goats

### Win Conditions:
- **Tiger wins**: Captures 5 goats
- **Goat wins**: Blocks all tigers (no legal moves)

---

## Camera Settings (Already Correct)
- Projection: **Orthographic** ✓
- Size: **3.5** ✓
- Position: **(-2, 2, -10)** ✓
- Background: **Light Blue** ✓

This positions the camera to show the entire board nicely centered.

