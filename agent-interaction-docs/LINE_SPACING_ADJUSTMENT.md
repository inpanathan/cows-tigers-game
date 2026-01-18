# Board Line Spacing Adjustment

## Change Made

### Increased Distance Between Left Edge Lines (1 and 2)

The left outer edge line (1-7-13) has been moved further left to increase the spacing from the inner apex line (2-8-14-19).

The right outer edge line (6-12-18) remains at the same distance from its adjacent inner line (5-11-17-22).

---

## Coordinate Changes

### Row 1 (Y = 1.7):

**Point 1 (Left edge):**
- Old: X = -1.27
- **New: X = -1.55** (moved 0.28 units further left)
- Distance from Point 2: was 0.478, now **0.758**

**Point 6 (Right edge):**
- X = 1.27 (UNCHANGED)
- Distance from Point 5: **0.478** (unchanged)

### Row 2 (Y = 0.6):

**Point 7 (Left edge):**
- Old: X = -1.754
- **New: X = -2.034** (moved to maintain parallel line with slope 0.44)
- Calculation: X = -1.55 + 0.44 × (0.6 - 1.7) = -1.55 + 0.44 × (-1.1) = -1.55 - 0.484 = **-2.034**

**Point 12 (Right edge):**
- X = 1.754 (UNCHANGED)

### Row 3 (Y = -0.6):

**Point 13 (Left edge):**
- Old: X = -2.282
- **New: X = -2.562** (moved to maintain parallel line with slope 0.44)
- Calculation: X = -2.034 + 0.44 × (-0.6 - 0.6) = -2.034 + 0.44 × (-1.2) = -2.034 - 0.528 = **-2.562**

**Point 18 (Right edge):**
- X = 2.282 (UNCHANGED)

---

## Parallelism Verification

### Left Edge Line (1-7-13):

**Point 1 to Point 7:**
- ΔX = -2.034 - (-1.55) = -0.484
- ΔY = 0.6 - 1.7 = -1.1
- Slope (ΔX/ΔY) = -0.484 / -1.1 = **0.44** ✓

**Point 7 to Point 13:**
- ΔX = -2.562 - (-2.034) = -0.528
- ΔY = -0.6 - 0.6 = -1.2
- Slope (ΔX/ΔY) = -0.528 / -1.2 = **0.44** ✓

**Parallel to inner line 2-8-14-19!** ✓

### Right Edge Line (6-12-18):
- Unchanged (still parallel to line 5-11-17-22) ✓

---

## Visual Representation

### Before (Top View):
```
        ●           (Apex)
       /|\
      / | \
     /  |  \
    ●   ●   ●   ●  (Row 1)
   Small gap  Small gap
```

### After (Top View):
```
        ●           (Apex)
       /|\
      / | \
     /  |  \
   ●    ●   ●   ●  (Row 1)
  Larger gap Small gap
```

---

## Spacing Summary

### Left Side Spacing (Row 1):
- **Old distance** (Point 1 to 2): 0.478 units
- **New distance** (Point 1 to 2): **0.758 units**
- **Increase**: 0.28 units (~58% larger)

### Right Side Spacing (Row 1):
- **Distance** (Point 5 to 6): **0.478 units** (UNCHANGED)

### Asymmetric Design:
- Left side now has **wider spacing** between outer and inner diagonal lines
- Right side maintains **original spacing**
- Creates a slightly asymmetric gopuram (intentional design choice)

---

## Line Structure

**6 Diagonal Lines:**

**Left Side (asymmetric spacing):**
1. **Line 1-7-13** (outer) - Wider gap from line 2
2. **Line 0-2-8-14-19** (from apex)
3. **Line 0-3-9-15-20** (from apex)

**Right Side (symmetric spacing):**
4. **Line 0-4-10-16-21** (from apex)
5. **Line 0-5-11-17-22** (from apex)
6. **Line 6-12-18** (outer) - Same gap as before

All lines still perfectly straight and parallel where intended!

---

## Files Modified

1. **`BoardVisualizer.cs`**
   - Point 1: X = -1.27 → **-1.55**
   - Point 7: X = -1.754 → **-2.034**
   - Point 13: X = -2.282 → **-2.562**
   - Points 6, 12, 18 unchanged

---

## Next Steps

**To see the changes:**
1. Stop Play Mode
2. Menu: `Aadu Puli Attam → 1. Clean Up Scene`
3. Menu: `Aadu Puli Attam → 2. Setup Game Scene`
4. Press Play

---

## Expected Visual Result

- ✅ Left outer diagonal (1-7-13) moved further left
- ✅ More space between left outer and inner apex lines
- ✅ Right side spacing unchanged (symmetric with inner line)
- ✅ All lines still perfectly straight
- ✅ Asymmetric gopuram with wider left edge

**Wider left edge for better visual balance!** 🏛️✨

