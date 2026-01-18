# ✅ Role Selection UI - Automatic Setup Complete

## **What Was Added**

The `SceneSetupUtility.cs` now automatically creates a complete role selection UI when you run the scene setup!

### **New UI Elements Created:**

1. **Role Selection Panel** (full-screen overlay)
   - Dark blue semi-transparent background
   - Appears at game start and after "New Game" is clicked

2. **Title Text**
   - "Choose Your Role" - Large, bold, white text at top

3. **Description Text**
   - "You will always go first!" - Yellow text to remind user

4. **Tiger Button**
   - Orange colored button (left side)
   - Text: "Play as TIGER (Attack)"
   - Bold, white text

5. **Goat Button**
   - Cream colored button (right side)
   - Text: "Play as GOAT (Defend)"
   - Bold, black text

### **Automatic Wiring**

All references are automatically connected:
- `RoleSelectionUI` component configured with all UI elements
- `GameController` connected to `roleSelectionUI`
- Button click events wired up
- Panel starts hidden, shows when needed

## **Updated Files**

### **`Assets/Editor/SceneSetupUtility.cs`**

**Added (after Game Over Panel creation)**:
```csharp
// 9. Create Role Selection UI
- RoleSelectionPanel (full-screen overlay)
- Title text: "Choose Your Role"
- Description text: "You will always go first!"
- Tiger Button (orange, left)
- Goat Button (cream, right)
- RoleSelectionUI component
```

**Updated (wiring section)**:
```csharp
// 10. Wire up all references
- Fixed UIManager field names (currentPlayerText, phaseText, etc.)
- Added RoleSelectionUI field wiring
- Connected roleSelectionUI to GameController
```

**Updated (completion message)**:
```csharp
Success dialog now shows:
✓ Board renderer
✓ Game controller
✓ UI Manager
✓ Role selection (Tiger/Goat)
✓ Game over panel
```

## **How to Use**

### **Step 1: Run Scene Setup**

In Unity Editor:
1. Go to menu: `Aadu Puli Attam > 2. Setup Game Scene`
2. Click "Yes, Setup"
3. Wait for completion message

### **Step 2: Test the Game**

1. **Click Play** in Unity
2. **Role selection screen appears** with:
   - "Choose Your Role" title
   - Two buttons: Tiger (orange) and Goat (cream)
3. **Click your preferred role**
4. **Game starts** with you going first!
5. Play the game until someone wins
6. **Click "New Game"** button
7. **Role selection appears again** - choose a role
8. New game starts fresh!

## **Visual Design**

### **Role Selection Screen:**
```
┌─────────────────────────────────────────┐
│                                         │
│         Choose Your Role                │
│                                         │
│      You will always go first!          │
│                                         │
│   ┌──────────────┐  ┌──────────────┐   │
│   │  Play as     │  │  Play as     │   │
│   │   TIGER      │  │   GOAT       │   │
│   │  (Attack)    │  │  (Defend)    │   │
│   └──────────────┘  └──────────────┘   │
│    Orange Button      Cream Button     │
│                                         │
└─────────────────────────────────────────┘
```

### **Colors:**
- **Background**: Dark blue (semi-transparent)
- **Tiger Button**: Orange `RGB(255, 102, 0)`
- **Goat Button**: Cream `RGB(230, 230, 179)`
- **Title Text**: White, 60pt
- **Description**: Yellow, 32pt
- **Button Text**: 32pt, bold

## **Game Flow**

```
Start Game
    ↓
Role Selection UI
    ↓
User Clicks "Tiger" or "Goat"
    ↓
Panel Hides
    ↓
Game Starts (user goes first)
    ↓
Play Game
    ↓
Game Over
    ↓
User Clicks "New Game"
    ↓
Role Selection UI (appears again)
    ↓
... cycle repeats
```

## **Technical Details**

### **Component Structure:**
```
Canvas
├── UIManager
│   ├── TurnText
│   ├── MessageText
│   ├── GoatCountText
│   └── TigerCountText
├── GameOverPanel (initially hidden)
│   ├── GameOverText
│   └── NewGameButton
└── RoleSelectionPanel (RoleSelectionUI component)
    ├── TitleText
    ├── DescriptionText
    ├── TigerButton
    │   └── Text
    └── GoatButton
        └── Text
```

### **RoleSelectionUI.cs Methods:**
- `ShowSelection(callback)` - Shows panel, sets up buttons
- `HideSelection()` - Hides panel after selection
- `OnRoleSelected(Player role)` - Called when button clicked

### **GameController Integration:**
- `Start()` calls `ShowRoleSelection()`
- `OnRoleSelected(Player)` called when user clicks button
- `InitializeGame()` sets up game with chosen role
- `RestartGame()` calls `ShowRoleSelection()` again

## **✨ Status**

✅ **Compilation**: Success (no errors)
✅ **Scene Setup**: Automatically creates role selection UI
✅ **Wiring**: All references connected automatically
✅ **Testing**: Ready to test in Unity!

## **🚀 Next Steps**

1. **In Unity Editor**: Run `Aadu Puli Attam > 2. Setup Game Scene`
2. **Click Play** to test
3. **Choose your role** (Tiger or Goat)
4. **Play the game!**
5. **Test restart**: Click "New Game" and verify role selection appears again

Everything is now fully automated! Just run the scene setup and play! 🎉

