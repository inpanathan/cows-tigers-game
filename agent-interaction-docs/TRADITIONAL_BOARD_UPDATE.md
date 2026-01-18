# Traditional Aadu Puli Attam Board - Changes Summary

## 🎯 What Was Changed

The game board has been updated to match the **traditional Aadu Puli Attam** layout as seen in [authentic references](https://www.scribd.com/document/344983387/Aadu-Puli-Attam).

### Previous Board
- **Shape**: Side-view "gopuram" (temple tower)  
- **Layout**: Vertical columns expanding from top to bottom
- **Appearance**: Modern/abstract geometric shape

### New Board  
- **Shape**: Traditional triangular gopuram viewed from above
- **Layout**: Triangular outer boundary with inner triangle for tigers
- **Appearance**: Authentic South Indian traditional board game layout

---

## 📐 Board Structure (22 Positions, 0-21)

```
Traditional Aadu Puli Attam Board Layout:

           1 (apex)
          /|\
         / | \
        0  8  2     ← Inner Triangle (3 Tigers start here)
       /|\ | /|\
      3 6 \|/ 11 13 
      | |  9  | | 
      4 7  |  12 14
      | |  10 | |
      5--16-17-18-19-20-21  ← Bottom row
```

### Key Features:
1. **Inner Triangle** (positions 0, 1, 2): Where the 3 tigers start
2. **Outer Perimeter**: Forms the large triangle boundary
3. **Internal Grid**: Connecting lines for movement and captures
4. **23 Total Positions**: All intersection points where pieces can be placed

---

## 🐯 Visual Changes

### Tigers (3 pieces)
**OLD**: Simple red spheres
**NEW**: Distinctive tiger pieces with:
- **Orange body** (main color)
- **Dark stripes** (3 radiating marks for authentic look)
- **Pointed top** (aggressive/predator appearance)
- **Layered 3D model** with multiple components

### Goats (15 pieces)  
**OLD**: White/blue spheres
**NEW**: Distinctive goat pieces with:
- **Cream/white body** (main sphere)
- **Small horns/ears** on top (2 rounded protrusions)
- **Soft, prey-like appearance**
- **Simpler design** compared to tigers

### Board Colors
**OLD**: Light blue background (modern)
**NEW**: Warm sand/beige background (traditional South Indian board color)

---

## 🎨 Files Modified

### 1. `BoardVisualizer.cs`
- **Changed**: Position coordinates for all 23 board positions
- **New Layout**: Traditional triangular "gopuram" shape
- **View**: Top-down perspective (not side view)

### 2. `Board.cs`  
- **Changed**: Adjacency list (which positions connect to which)
- **Changed**: ValidJumps dictionary (capture paths)
- **Updated**: To match traditional board connections

### 3. `BoardRenderer.cs`
- **Added**: `CreateTigerShape()` - Multi-component 3D tiger piece
- **Added**: `CreateGoatShape()` - Goat with horns/ears
- **Updated**: `HighlightPosition()` - Works with new multi-component pieces
- **Colors**: Tiger = orange with stripes, Goat = cream with darker horns

### 4. `SceneSetupUtility.cs`
- **Added**: Camera configuration for triangular board
- **Camera Position**: (0, 2, -10) - centered on triangle
- **Camera Size**: 4.0 orthographic (wider view)
- **Background**: Warm sand/beige color

---

## 🚀 How to Apply Changes

### Step 1: Clean Up Old Scene
```
Unity Menu: Aadu Puli Attam → 1. Clean Up Scene (Reset)
```
This removes all objects from your old board layout.

### Step 2: Setup New Traditional Board
```
Unity Menu: Aadu Puli Attam → 2. Setup Game Scene
```
This creates the new triangular board with traditional piece designs.

### Step 3: Test in Unity Editor
1. Press **Play** (▶️)
2. You should see:
   - **Triangular board** with inner triangle visible
   - **3 orange tiger pieces** (with stripes) at positions 0, 1, 2
   - **Board lines** connecting all positions
   - **Warm beige background** (traditional color)

### Step 4: Place Goats and Play
- Click empty positions to place **cream-colored goat pieces**
- Each goat has small horns/ears on top
- Tigers move automatically (AI)
- Game plays according to traditional rules

### Step 5: Build for Mac
```bash
cd /Users/vinpanathan/projects/game_project
./scripts/build-mac.sh
```

---

## 🎮 Game Rules (Unchanged)

The game rules remain authentic to traditional Aadu Puli Attam:

### Setup
- **3 Tigers** start in the inner triangle (positions 0, 1, 2)
- **15 Goats** start off the board

### Placement Phase
- Goat player places one goat per turn (first 15 turns)
- After each goat placement, Tiger moves

### Movement Phase  
- Once all 15 goats are placed, goats can move
- Both move one step along connecting lines

### Capture
- Tigers jump over adjacent goats to capture them
- Jumped goat is removed from the board

### Winning
- **Tigers win**: Capture 5 or more goats
- **Goats win**: Block all 3 tigers (no legal moves)

---

## 🔍 Technical Details

### Position Numbering (0-21)
```
Inner Triangle:
  0, 1, 2  = Tiger starting positions

Outer edges:
  3, 4, 5  = Left edge (top to bottom)
  13, 14, 15 = Right edge (top to bottom)

Internal grid:
  6, 7     = Left-center vertical
  8, 9, 10 = Center vertical
  11, 12   = Right-center vertical

Bottom row:
  16, 17, 18, 19, 20, 21 = Left to right
```

### Adjacency Examples
- Position 0 connects to: 1, 2, 6, 8
- Position 1 connects to: 0, 2, 8 (inner triangle)
- Position 8 connects to: 0, 1, 2, 6, 11, 9 (hub position)

### Valid Captures (Examples)
- Position 0 → 2 (jump over 1)
- Position 8 → 10 (jump over 9 down the center)
- Position 16 → 18 (jump over 17 along bottom row)

---

## 🐛 Troubleshooting

### Issue: Board looks wrong in Unity Editor
**Solution**: 
1. Run cleanup: `Aadu Puli Attam → 1. Clean Up Scene`
2. Run setup again: `Aadu Puli Attam → 2. Setup Game Scene`
3. Press Play to test

### Issue: Pieces overlap or positioned incorrectly
**Cause**: Camera or coordinates issue
**Solution**:
1. Select Main Camera in Hierarchy
2. Check position: (0, 2, -10)
3. Check orthographic size: 4.0

### Issue: Tigers/Goats look like simple spheres
**Cause**: Prefabs being used instead of procedural shapes
**Solution**: Script creates shapes procedurally - this is expected!

### Issue: Can't see some board lines
**Cause**: Lines might be behind pieces
**Solution**: Lines render at z=0.1, pieces at z=-0.5 (pieces in front is correct)

---

## 📚 References

Traditional Aadu Puli Attam board reference:
- https://www.scribd.com/document/344983387/Aadu-Puli-Attam
- http://classic-board-games.com/game/aadupuli/content/help.html

Traditional board game characteristics:
- Triangular gopuram (temple tower) shape
- Inner triangle for tigers
- Multiple intersection points (23)
- Lines represent allowed movements
- Played on drawn diagrams in South Indian villages

---

## ✅ Verification Checklist

After setup, verify:
- [ ] Board is triangular (not vertical/columnar)
- [ ] 3 tigers visible at top (orange with stripes)
- [ ] Inner triangle visible (positions 0, 1, 2)
- [ ] Board lines connect all 23 positions
- [ ] Background is warm beige (not blue)
- [ ] Can place cream-colored goats
- [ ] Goats have small horns/ears
- [ ] Tigers move automatically after goat placement
- [ ] Captures work (tiger jumps over goat)

---

## 🎉 Result

You now have an **authentic traditional Aadu Puli Attam** board game with:
- ✅ Correct triangular gopuram shape
- ✅ Distinctive tiger pieces (orange with stripes)
- ✅ Distinctive goat pieces (cream with horns)
- ✅ Traditional board colors (sand/beige)
- ✅ Proper position layout and connectivity
- ✅ Authentic South Indian village game appearance

Enjoy your traditional Aadu Puli Attam game! 🐯🐐

