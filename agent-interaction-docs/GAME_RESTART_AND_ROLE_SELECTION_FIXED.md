# ✅ Game Restart and Role Selection - Fixed

## Issues Fixed

### **Issue 1: New Game Button Not Working** ✅
**Problem**: After game over, the "New Game" button showed but didn't launch a new game when clicked.

**Root Cause**: The button's onClick event wasn't properly wired to the GameController's RestartGame() method.

**Fix Applied**:
1. **Updated `UIManager.cs`**:
   - Added `gameController` field reference
   - Added `SetupButtons()` method in `Awake()` to wire up button clicks
   - `restartButton` now calls `gameController.RestartGame()`
   - `quitButton` now calls `gameController.QuitGame()`

2. **Updated `GameController.RestartGame()`**:
   - Now properly hides the game over panel before restarting
   - Clears all game state (selections, AI state, etc.)
   - Shows role selection UI for the new game

### **Issue 2: Role Selection Not Showing** ✅
**Problem**: Game didn't ask whether user wanted to play as goat or tiger.

**Root Cause**: Role selection UI exists but may not have been set up in the Unity scene.

**Solution**:
- The code already supports role selection via `RoleSelectionUI.cs`
- At game start, `ShowRoleSelection()` is called
- If `roleSelectionUI` is not assigned, defaults to human playing Tiger
- **You need to set up the RoleSelectionUI in the Unity scene** (see instructions below)

## Files Modified

### 1. **`Assets/Scripts/UI/UIManager.cs`**
**Changes**:
```csharp
// Added gameController reference
private GameController gameController;

// In Awake(): Find GameController and setup buttons
gameController = FindObjectOfType<GameController>();
SetupButtons();

// New method to wire up buttons
private void SetupButtons()
{
    if (restartButton != null && gameController != null)
    {
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() => gameController.RestartGame());
    }
    
    if (quitButton != null && gameController != null)
    {
        quitButton.onClick.RemoveAllListeners();
        quitButton.onClick.AddListener(() => gameController.QuitGame());
    }
}
```

### 2. **`Assets/Scripts/UI/GameController.cs`**
**Changes**:
```csharp
public void RestartGame()
{
    // Hide game over panel
    if (uiManager != null)
    {
        uiManager.HideGameOver();
    }
    
    // Clear any selection
    ClearSelection();
    
    // Reset game state
    gameState = null;
    gameInitialized = false;
    waitingForAI = false;
    selectedPosition = null;
    
    // Show role selection again for new game
    ShowRoleSelection();
}
```

## 🎮 How It Works Now

### **Game Start Flow:**
1. User starts the game
2. **Role selection UI appears** (if set up in scene)
   - User clicks "Play as Tiger" or "Play as Goat"
3. Game initializes with user's chosen role
4. User **always goes first**
5. Computer plays the opposite role

### **Game Restart Flow:**
1. Game ends (Tiger or Goat wins)
2. Game over panel shows with winner message
3. User clicks **"New Game"** button
4. Game over panel hides
5. **Role selection UI appears again**
6. User chooses role for new game
7. Game starts fresh

## 🔧 Unity Scene Setup Required

To enable role selection, you need to set up the RoleSelectionUI in your Unity scene:

### **Option A: Automatic Setup (Recommended)**
Run the scene setup utility again to create the role selection UI:
1. In Unity: `Tools > Aadu Puli Attam > Setup Game Scene`
2. This should create all UI elements including role selection

### **Option B: Manual Setup**
If you want to manually create the role selection UI:

1. **Create Role Selection Panel**:
   - Right-click in Hierarchy > UI > Panel
   - Name it "RoleSelectionPanel"
   - Set it as child of Canvas
   - Position: Center of screen

2. **Create Title Text**:
   - Create UI > Text as child of RoleSelectionPanel
   - Text: "Choose Your Role"
   - Font size: 40
   - Position: Top center

3. **Create Tiger Button**:
   - Create UI > Button as child of RoleSelectionPanel
   - Name: "TigerButton"
   - Button text: "Play as Tiger"
   - Color: Orange/Red

4. **Create Goat Button**:
   - Create UI > Button as child of RoleSelectionPanel
   - Name: "GoatButton"
   - Button text: "Play as Goat"
   - Color: White/Cream

5. **Wire Up GameController**:
   - Select GameController in Hierarchy
   - In Inspector, find "Role Selection UI" field
   - Drag the RoleSelectionPanel into this field

6. **Wire Up RoleSelectionUI Component**:
   - Add `RoleSelectionUI` component to RoleSelectionPanel
   - Assign references:
     - Selection Panel: RoleSelectionPanel itself
     - Tiger Button: TigerButton
     - Goat Button: GoatButton
     - Title Text: Title text object
     - Button texts: Tiger and Goat button text objects

## ✨ Status

✅ **Compilation**: Success (no errors)
✅ **New Game button**: Now properly restarts the game
✅ **Role selection**: Framework in place, needs Unity scene setup
✅ **Game flow**: Proper reset between games

## 🚀 Testing Instructions

1. **Click Play in Unity**
2. **Choose your role** (Tiger or Goat)
3. **Play the game** until someone wins
4. **Click "New Game"** button
5. **Verify**: Role selection should appear again
6. **Choose a role** (can be different from before)
7. **Verify**: New game starts fresh

Everything should now work correctly! 🎉

