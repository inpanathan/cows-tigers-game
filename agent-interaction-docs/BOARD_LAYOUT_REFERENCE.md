# Traditional Aadu Puli Attam Board Layout

## Visual Reference

```
                    1 (Tiger)
                   /|\
                  / | \
                 /  |  \
                /   8   \
               /  / | \  \
           0(T)  /  |  \  2(T)
             |\ /   |   \ /|
             | X    |    X |
             |/ \   |   / \|
            3   6   9  11  13
            |   |\  |  /|  |
            |   | \ | / |  |
            4   7  10  12  14
            |   |   |   |  |
            |   |   |   |  |
            5---16-17-18-19-20-21


Legend:
  (T) = Tiger starting position (0, 1, 2)
  Numbers = Position indices (0-21, total 22 positions)
  Lines = Valid movement paths
  X = Intersection/crossing points
```

## Position Map (0-21)

### Inner Triangle (Tiger Starts)
- **Position 0**: Top-left of inner triangle (Tiger)
- **Position 1**: Top apex of inner triangle (Tiger)  
- **Position 2**: Top-right of inner triangle (Tiger)

### Center Hub
- **Position 8**: Central upper hub (connects inner triangle to grid)
- **Position 9**: Central middle hub
- **Position 10**: Central bottom hub

### Left Side
- **Position 3**: Left edge, upper
- **Position 4**: Left edge, middle
- **Position 5**: Left corner, bottom
- **Position 6**: Left-center column, upper
- **Position 7**: Left-center column, lower

### Right Side
- **Position 11**: Right-center column, upper
- **Position 12**: Right-center column, lower
- **Position 13**: Right edge, upper
- **Position 14**: Right edge, middle
- **Position 15**: Right corner, bottom

### Bottom Row (Left to Right)
- **Position 16**: Bottom, far left
- **Position 17**: Bottom, center-left
- **Position 18**: Bottom, center-left-middle
- **Position 19**: Bottom, center-right-middle
- **Position 20**: Bottom, center-right
- **Position 21**: Bottom, far right

## Coordinate System

### World Positions (Unity coordinates)
```
Position 1 (apex):    (0.0, 4.5, -10)
Position 0:          (-1.0, 3.0, -10)
Position 2:           (1.0, 3.0, -10)
Position 8:           (0.0, 3.0, -10)
Position 9:           (0.0, 1.5, -10)
Position 10:          (0.0, 0.0, -10)

... and so on for all 22 positions
```

### Camera Settings
- **Position**: (0, 2, -10)
- **Type**: Orthographic
- **Size**: 4.0
- **Background**: RGB(217, 191, 166) - warm beige

## Adjacency (Connection Rules)

### Inner Triangle (Tigers)
```
0 connects to: 1, 2, 6, 8
1 connects to: 0, 2, 8
2 connects to: 0, 1, 8, 11
```

### Center Vertical Line
```
8 connects to: 0, 1, 2, 6, 11, 9
9 connects to: 6, 7, 8, 11, 12, 10, 17, 18
10 connects to: 9, 12, 18, 19
```

### Left Side
```
3 connects to: 6, 4
4 connects to: 3, 6, 7, 5
5 connects to: 4, 7, 16
6 connects to: 0, 3, 4, 8, 7
7 connects to: 4, 6, 9, 5, 16, 17
```

### Right Side
```
11 connects to: 2, 8, 9, 13, 14, 12
12 connects to: 9, 11, 14, 10, 19, 20
13 connects to: 11, 14
14 connects to: 11, 12, 13, 15
15 connects to: 12, 14, 21
```

### Bottom Row
```
16 connects to: 5, 7, 17
17 connects to: 7, 9, 16, 18
18 connects to: 9, 10, 17, 19
19 connects to: 10, 12, 18, 20
20 connects to: 12, 19, 21
21 connects to: 15, 20
```

## Valid Capture Paths (Jump Over)

### Examples
```
0 → 2 (jump over 1)    [Inner triangle horizontal]
8 → 10 (jump over 9)   [Center vertical down]
16 → 18 (jump over 17) [Bottom row]
6 → 9 (jump over 8)    [Left-center to center]
... (40+ total valid jump paths)
```

See `Board.cs` ValidJumps dictionary for complete list.

## Piece Visual Design

### Tiger (3 pieces)
```
     ●  ← pointed top (dark orange)
    ╱│╲
   ╱ │ ╲  ← 3 dark stripes
  ═══════ ← main body (orange, flattened cylinder)
    
Color: #FF8000 (orange)
Stripes: #331100 (dark brown/black)
```

### Goat (15 pieces)
```
   ●   ●  ← horns/ears (small spheres)
    ╲ ╱
     ●    ← main body (cream sphere)
    
Color: #F2F2D9 (cream/white)
Horns: #CCC0A6 (darker cream)
```

## Visual Style Notes

### Traditional Aesthetics
- **Board Color**: Sand/beige (like traditional village boards drawn on ground)
- **Lines**: Black (like charcoal drawings)
- **Pieces**: Natural colors (tigers = predator orange, goats = prey cream)
- **Layout**: Triangular gopuram (South Indian temple tower) shape

### Gameplay Visual Feedback
- **Empty positions**: Small gray dots/spheres
- **Selected piece**: Highlighted with yellow tint
- **Legal moves**: Green semi-transparent indicators (brief flash)

## Traditional Game Significance

The triangular "gopuram" shape represents:
- **South Indian temple architecture** (stepped temple towers)
- **Sacred geometry** in traditional Tamil culture
- **Mountain/hierarchy** symbolism (apex = power/tigers)
- **Village courtyard drawings** (drawn with rice flour or chalk)

## References

Based on authentic traditional Aadu Puli Attam boards from:
- Tamil Nadu villages
- Karnataka traditional games
- Kerala folk games

Sources:
- https://www.scribd.com/document/344983387/Aadu-Puli-Attam
- http://classic-board-games.com/game/aadupuli/content/help.html
- Traditional village game diagrams

---

**Note**: This layout represents the authentic traditional board used in South Indian villages for generations. The triangular gopuram shape and inner triangle for tigers are distinctive features that make this game unique among hunt games worldwide.

