# 🎯 How to Capture Goats - Step by Step Guide

## ✅ **Prerequisites for Capturing**

Before you can capture, you MUST have:

1. ✅ **All 3 tigers placed** on the board
   - Check counter: "Tigers: 3/3"
   - Until you see "3/3", tigers CANNOT capture

2. ✅ **It's Tiger's turn**
   - Check: "Current Turn: Tiger"

3. ✅ **Valid capture setup:**
   - Tiger → Goat → Empty position (all in a straight line)

---

## 🎮 **How to Capture (2 Clicks)**

### Visual Example:

```
Before Capture:
┌─────┬─────┬─────┐
│  T  │  G  │     │  ← Tiger (T), Goat (G), Empty
└─────┴─────┴─────┘
 Pos 5  Pos 7  Pos 16

Step 1: Click the Tiger at Position 5
Step 2: Click the Empty space at Position 16

After Capture:
┌─────┬─────┬─────┐
│     │     │  T  │  ← Goat removed, Tiger moved
└─────┴─────┴─────┘
 Pos 5  Pos 7  Pos 16
```

---

## 📋 **Detailed Steps**

### Step 1: Click Your Tiger
- Click on the orange triangle (your tiger)
- The tiger should highlight (selection indication)
- Console might show: "Selected tiger at position X"

### Step 2: Click Landing Position
- Click on the EMPTY position BEYOND the goat
- **DO NOT click on the goat itself!**
- Click where you want the tiger to LAND

### Result:
- Tiger jumps over the goat
- Goat disappears (captured!)
- "Goats Captured: X/5" counter increases
- Turn switches to Goat player

---

## 🔍 **Testing Capture with Debug Logs**

**After the changes I just made, when you try to capture:**

The Console will show:
```
Trying to move from X to Y
TigersPlaced: 3, Can capture: true
CAPTURE MOVE! From X to Y
```

OR if it fails:
```
Trying to move from X to Y
TigersPlaced: 2, Can capture: false  ← Not enough tigers!
Invalid move from X to Y
```

---

## 🧪 **Test Scenario**

### Setup a Capture:

1. **Place all 3 tigers** (you and AI alternate)
   - Make sure you see "Tigers: 3/3"

2. **Wait for AI to place some goats** (or you place if you're Goat)

3. **On your Tiger turn:**
   - Look for: Tiger → Goat → Empty (in a line)
   
4. **Try to capture:**
   - Click the Tiger
   - Click the empty position beyond the goat
   - Watch the Console for debug messages

---

## ❌ **Common Issues**

### Issue 1: "Invalid move" message
**Possible causes:**
- ✋ Not all 3 tigers placed yet
- ✋ Not a straight line (Tiger-Goat-Empty)
- ✋ Landing position not empty
- ✋ Goat not adjacent to tiger

**Solution:** Check debug logs to see exact error

### Issue 2: Nothing happens when clicking
**Possible causes:**
- ✋ Clicked on goat instead of empty landing position
- ✋ Not your turn (AI's turn)

**Solution:** 
1. Click tiger first
2. Then click EMPTY position (not the goat)

### Issue 3: Tiger moves but doesn't capture
**Possible causes:**
- ✋ Regular move was legal, so it moved instead of captured
- ✋ Capture move not recognized as valid

**Solution:** Check Console for "Regular move" vs "CAPTURE MOVE" message

---

## 🎯 **Valid Capture Examples**

### Example 1: Horizontal Capture
```
Before:
17 --- 18 --- 19
 T      G      ·

Click Tiger at 17, then click Position 19
Result: Tiger at 19, Goat at 18 captured ✅
```

### Example 2: Vertical Capture
```
Before:
 7
 G
 ·

 5
 T

Click Tiger at 5, then click Position 7 (if there's an empty beyond 7)
```

### Example 3: Diagonal Capture
```
Before:
 0      1
 T      ·

 3      6
 ·      G

 4
 ·

Click Tiger at 6, then click Position 0 (if valid jump)
```

---

## 🔧 **Debugging Steps**

### Step 1: Check Console
After trying to capture, check Unity Console for:
- "CAPTURE MOVE!" → Success! ✅
- "Invalid move" → Not valid, check why
- "TigersPlaced: X" → See if you have 3 tigers

### Step 2: Check Counter
Look at top of screen:
- "Tigers: 3/3" → Can capture ✅
- "Tigers: 2/3" → CANNOT capture yet ❌

### Step 3: Check Turn
- "Current Turn: Tiger" → You can try to capture ✅
- "Current Turn: Goat" → Wait for your turn ❌

### Step 4: Check Phase
- "Phase: Placing Pieces" → Can capture if 3 tigers placed ✅
- "Phase: Moving Pieces" → Can capture normally ✅

---

## 📊 **Capture Validation Checklist**

Before attempting capture, verify:

| Requirement | Status | How to Check |
|-------------|--------|--------------|
| 3 tigers placed | ✅/❌ | Look at "Tigers: X/3" |
| Tiger's turn | ✅/❌ | Look at "Current Turn: Tiger" |
| Tiger selected | ✅/❌ | Tiger should be highlighted |
| Goat adjacent | ✅/❌ | Goat next to your tiger |
| Empty beyond | ✅/❌ | Position past goat is empty |
| Straight line | ✅/❌ | Tiger-Goat-Empty in line |

---

## 🎮 **Try This Now:**

1. **Press Play** in Unity
2. **Place 3 tigers** (alternating with AI placing goats)
3. **Check Console** at bottom - should show:
   - "Tiger placed! Count: 1/3"
   - "Tiger placed! Count: 2/3"
   - "Tiger placed! Count: 3/3"
4. **On your Tiger turn:**
   - Find a goat next to a tiger
   - **Click the tiger** (it highlights)
   - **Click the empty spot beyond the goat**
5. **Watch Console** for:
   - "CAPTURE MOVE! From X to Y" ✅

---

## 🆘 **Still Can't Capture?**

**Share with me:**
1. What do you see in Console when you click?
2. What's the "Tigers: X/3" count?
3. Whose turn is it? ("Current Turn: ___")
4. Did the tiger highlight when you clicked it?

**I'll help you debug the exact issue!** 🔍

---

## ✅ **Expected Behavior**

**When capture works correctly:**
1. Click tiger → Tiger highlights
2. Click landing position → Tiger jumps
3. Goat in between disappears
4. "Goats Captured: X/5" increases
5. Console shows: "CAPTURE MOVE!"
6. Turn switches

**Try it and let me know what happens!** 🎯

