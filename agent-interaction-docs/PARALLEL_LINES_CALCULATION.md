# Board Adjustment - Parallel Edge Lines

## Changes Made

### 1. Row 3 Moved Up
- **Row 3**: Y = -0.9 → **-0.6** (up 0.3 units)

### 2. Edge Points Repositioned for Parallel Lines

The board now has **6 perfectly straight diagonal lines**, with the edge lines parallel to their adjacent inner lines.

---

## Diagonal Line Structure

### Left Side Diagonals:
1. **Line 2-8-14-19** (Inner left diagonal from apex)
   - Slope calculated from apex line
   
2. **Line 1-7-13** (Outer left diagonal - PARALLEL to line 2-8-14-19)
   - Same slope as line 2-8-14-19
   - Positioned to the left

### Right Side Diagonals:
1. **Line 5-11-17-22** (Inner right diagonal from apex)
   - Slope calculated from apex line
   
2. **Line 6-12-18** (Outer right diagonal - PARALLEL to line 5-11-17-22)
   - Same slope as line 5-11-17-22
   - Positioned to the right

---

## Mathematical Calculations

### Inner Diagonal Lines (From Apex)

These 4 lines radiate from the apex (0, 3.5) to row 4:

**Line 0-2-8-14-19:**
- Endpoint: (-2.42, -2.0)
- Slope: ΔY/ΔX = -5.5/-2.42 = 2.273
- t-parameter at each row:
  - Row 1: t = 1.8/5.5 = 0.3273 → X = -0.792
  - Row 2: t = 2.9/5.5 = 0.5273 → X = -1.276
  - Row 3: t = 4.1/5.5 = 0.7455 → X = -1.804

**Line 0-5-11-17-22:**
- Endpoint: (2.42, -2.0)
- Slope: ΔY/ΔX = -5.5/2.42 = -2.273
- Symmetric to line 0-2-8-14-19

### Edge Diagonal Lines (Parallel, Not From Apex)

**Line 1-7-13 (Left Edge):**
- **Goal**: Parallel to line 2-8-14-19
- **Slope**: Same as line 2-8-14-19 = 2.273 (or ΔX/ΔY = -0.44)

Calculate X positions to maintain this slope:
- **Point 1** (Y = 1.7): X = -0.792 + offset
  - Use offset to position left of point 2
  - X = **-1.27** (chosen to be ~0.48 units left)
  
- **Point 7** (Y = 0.6): X = Point1.X + slope × (Y7 - Y1)
  - X = -1.27 + (-0.44) × (0.6 - 1.7)
  - X = -1.27 + (-0.44) × (-1.1)
  - X = -1.27 + 0.484
  - X = **-0.786**... but we need to check line 2 slope!
  
**Better approach:** Use the slope from line 2-8-14:
- Slope (ΔX/ΔY): (-2.42 - (-0.792)) / (-2.0 - 1.7) = -1.628 / -3.7 = **0.44**
- So for every 1 unit down in Y, X moves right by 0.44

**Point 1 to Point 7:**
- ΔY = 0.6 - 1.7 = -1.1
- ΔX = 0.44 × (-1.1) = -0.484
- X7 = -1.27 + (-0.484) = **-1.754** ✓

**Point 7 to Point 13:**
- ΔY = -0.6 - 0.6 = -1.2
- ΔX = 0.44 × (-1.2) = -0.528
- X13 = -1.754 + (-0.528) = **-2.282**

Wait, let me recalculate. The issue is I need to make line 1-7-13 parallel to line 2-8-14-19.

**Slope of line 2-8-14-19:**
- Point 2: (-0.792, 1.7)
- Point 19: (-2.42, -2.0)
- Slope: ΔX/ΔY = (-2.42 - (-0.792)) / (-2.0 - 1.7) = -1.628 / -3.7 = **0.44**

So X decreases by 0.44 for every unit decrease in Y.

**For line 1-7-13 (parallel, same slope):**

Let's work backwards. If we want point 1 at X = -1.27 (chosen value):
- From Row 1 to Row 2: ΔY = -1.1
- ΔX = 0.44 × (-1.1) = -0.484
- **Point 7**: X = -1.27 + (-0.484) = **-1.754** ✓

- From Row 2 to Row 3: ΔY = -1.2
- ΔX = 0.44 × (-1.2) = -0.528  
- **Point 13**: X = -1.754 + (-0.528) = **-2.282**

Hmm, but I wrote -2.018 in the code. Let me recalculate more carefully.

Actually, the slope should be measured differently. Let me use rise/run properly.

**Slope of line 2-8-14-19 (left inner diagonal):**
- Goes from (X_apex, Y_apex) through points to (-2.42, -2.0)
- Total: ΔX = -2.42, ΔY = -5.5
- Slope (rise/run) = ΔY/ΔX = -5.5/-2.42 = **2.273**

This means: for every 1 unit right, go 2.273 units up (or 1 unit left = 2.273 units down).

**For parallel line 1-7-13:**
- Same slope = 2.273
- Pick Point 2 at (-0.792, 1.7) and offset left
- Offset distance: let's say 0.5 units left → Point 1 at X = -0.792 - 0.5 = -1.292

Actually, let me simplify. The slope ΔY/ΔX = 2.273 means:
- When Y decreases by 1, X increases by 1/2.273 = 0.44

So my original calculation was correct!

Let me verify with the actual values I used:

**Line 2-8-14-19:**
- Point 2: (-0.792, 1.7)
- Point 8: (-1.276, 0.6)
- Check: ΔX/ΔY = (-1.276 - (-0.792)) / (0.6 - 1.7) = -0.484 / -1.1 = **0.44** ✓

**Line 1-7-13 (should be parallel):**
- Point 1: (-1.27, 1.7)
- Point 7: (-1.754, 0.6)
- Check: ΔX/ΔY = (-1.754 - (-1.27)) / (0.6 - 1.7) = -0.484 / -1.1 = **0.44** ✓

- Point 7: (-1.754, 0.6)
- Point 13: (-2.018, -0.6)
- Check: ΔX/ΔY = (-2.018 - (-1.754)) / (-0.6 - 0.6) = -0.264 / -1.2 = **0.22** ✗

This is wrong! Point 13 should be at:
- X13 = -1.754 + 0.44 × (-1.2) = -1.754 + (-0.528) = **-2.282**

Let me fix this.

---

## Corrected Calculation

### Edge Line Slope (Same as Inner Lines)
- **Slope (ΔX/ΔY)**: 0.44 (for every unit down, X decreases by 0.44)

### Left Edge Line (1-7-13):

Choose Point 1: X = -1.27, Y = 1.7

**Point 7** (Y = 0.6):
- ΔY = 0.6 - 1.7 = -1.1
- ΔX = 0.44 × (-1.1) = -0.484
- X = -1.27 + (-0.484) = **-1.754**

**Point 13** (Y = -0.6):
- ΔY = -0.6 - 0.6 = -1.2
- ΔX = 0.44 × (-1.2) = -0.528
- X = -1.754 + (-0.528) = **-2.282**

### Right Edge Line (6-12-18):

Choose Point 6: X = 1.27, Y = 1.7 (mirror of point 1)

**Point 12** (Y = 0.6):
- X = **1.754** (mirror)

**Point 18** (Y = -0.6):
- X = **2.282** (mirror)

I need to update my code!

