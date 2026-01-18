# Aadu Puli Attam - Developer Guide

## Project Overview

This is a Unity-based implementation of the traditional South Indian board game **Aadu Puli Attam** (Goats and Tigers), designed for multi-platform deployment starting with Mac and Windows desktop.

## Architecture

### Project Structure

```
game_project/
├── clients/
│   └── unity/                    # Unity project
│       ├── Assets/
│       │   ├── Scenes/           # Game scenes
│       │   ├── Scripts/          # C# game logic
│       │   │   ├── Board.cs      # Board representation
│       │   │   ├── GameState.cs  # Game state management
│       │   │   ├── Move.cs       # Move representation
│       │   │   ├── AI/           # Minimax AI
│       │   │   └── UI/           # UI components
│       │   ├── Tests/            # Unit & integration tests
│       │   └── Editor/           # Unity Editor scripts
│       ├── Packages/             # Unity package dependencies
│       └── ProjectSettings/      # Unity project config
├── build/                        # Build outputs (gitignored)
│   ├── mac/                      # Mac .app bundle
│   └── windows/                  # Windows .exe + data
├── tools/                        # Build scripts
│   ├── build-mac.sh              # Mac build script
│   └── build-windows.sh          # Windows build script
└── docs/                         # Documentation
```

### Core Components

#### Game Logic Layer
- **Board**: 23-position graph with adjacency relationships
- **GameState**: Manages turns, phases, win conditions
- **Move**: Represents placement, regular, and capture moves
- **Player/PieceType**: Enums for game entities

#### AI Layer
- **GameAI**: Minimax with alpha-beta pruning
- Evaluation function considers:
  - Material (captured goats)
  - Mobility (legal moves)
  - Positioning (center control)
  - Formation (blocking effectiveness)

#### UI Layer
- **BoardRenderer**: Visualizes board and pieces
- **BoardVisualizer**: Converts board positions to world coordinates
- **GameController**: Main game loop, input handling
- **UIManager**: Displays game info and UI elements

### Data Flow

```mermaid
flowchart TD
    Input[User Input] --> GC[GameController]
    GC --> GS[GameState]
    GS --> Board[Board Logic]
    Board --> Move[Move Validation]
    Move --> GS
    GS --> Win[Win Check]
    GS --> BR[BoardRenderer]
    BR --> Display[Visual Display]
    GC --> AI[GameAI]
    AI --> Minimax[Minimax Search]
    Minimax --> Eval[Position Evaluation]
    Eval --> BestMove[Best Move]
    BestMove --> GC
```

## Prerequisites

### Unity Installation
- Unity 6000.3.2f1 (or Unity LTS 2022.3.x+)
- Mac Build Support module
- Windows Build Support module

### Development Tools
- macOS or Windows development machine
- Code editor (Visual Studio, VS Code, or Rider)
- Git

## Setup Instructions

### 1. Clone the Repository
```bash
git clone <repository-url>
cd game_project
```

### 2. Open in Unity
```bash
# From Unity Hub, open project at:
/path/to/game_project/clients/unity
```

Or from command line:
```bash
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -projectPath /path/to/game_project/clients/unity
```

### 3. Verify Project Loads
- Unity should import all packages
- No compilation errors should appear
- Test Runner should show 50+ tests passing

## Running Tests

### In Unity Editor
1. Open Unity Test Runner: `Window > General > Test Runner`
2. Click "Run All" in EditMode tab
3. All tests should pass

### From Command Line
```bash
cd clients/unity
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -runTests -batchmode -projectPath . \
  -testResults ../../test-results.xml \
  -logFile -
```

## Building

### Mac Build
```bash
cd game_project
./tools/build-mac.sh
```

Output: `build/mac/AaduPuliAttam.app`

### Windows Build
```bash
cd game_project
./tools/build-windows.sh
```

Output: `build/windows/AaduPuliAttam/AaduPuliAttam.exe`

### From Unity Editor
1. Open `File > Build Settings`
2. Select target platform (Mac or Windows)
3. Click "Build" and choose output location

Or use menu: `Build > Build Mac` or `Build > Build Windows`

## Testing the Build

### Mac
```bash
open build/mac/AaduPuliAttam.app
```

### Windows
Transfer `build/windows/AaduPuliAttam/` folder to Windows machine and run `AaduPuliAttam.exe`

## Extending the Game

### Adding a New Board Layout
1. Modify `Board.cs` adjacency list
2. Update `BoardVisualizer.cs` position coordinates
3. Add unit tests for new adjacencies
4. Update board rendering if needed

### Adjusting AI Difficulty
In `GameController.cs`:
```csharp
[SerializeField] private int aiDifficulty = 4;  // Change this (1-6)
```

Or modify at runtime:
```csharp
gameController.aiDifficulty = 5;  // Harder
gameController.InitializeGame();
```

### Adding UI Features
1. Create new UI components in `Assets/Scripts/UI/`
2. Add to `UIManager.cs` or create new manager
3. Wire up in Unity Inspector
4. Add integration tests in `Assets/Tests/Integration/`

## Code Style

- Use C# naming conventions (PascalCase for public, camelCase for private)
- Add XML documentation comments for public APIs
- Keep classes focused (Single Responsibility Principle)
- Write tests for all new game logic
- Use readonly/const where appropriate

## Performance Considerations

### AI Performance
- Depth 3: < 1 second per move
- Depth 4: < 2 seconds per move
- Depth 5: < 5 seconds per move
- Depth 6: May take 10+ seconds in complex positions

### Optimization Tips
- AI uses alpha-beta pruning to reduce search space
- Move ordering could be improved for better pruning
- Consider iterative deepening for consistent response times
- Cache evaluations if game tree becomes too large

## Troubleshooting

### Unity Won't Open Project
- Ensure Unity version matches (6000.3.2f1 or compatible)
- Delete `Library/` folder and let Unity reimport
- Check for compilation errors in Console

### Build Fails
- Verify build scripts have execute permission: `chmod +x tools/*.sh`
- Check Unity path in build scripts matches your installation
- Ensure build output directories exist and are writable

### Tests Fail
- Check Unity Test Framework package is installed
- Verify assembly definitions are correct
- Look for compilation errors in Console
- Some tests may need Unity in Play Mode

## CI/CD

See `/infra/ci/unity-build.yml` for GitHub Actions workflow (placeholder for future automation).

## Future Development

### Phase 2: Online Multiplayer
- Add Photon or Unity Gaming Services
- Implement matchmaking
- Add replay/spectator mode

### Phase 3: Mobile
- Touch input handling
- UI scaling for phones/tablets
- Platform-specific optimizations

### Phase 4: Steam
- Steamworks integration
- Achievements and leaderboards
- Steam Input support

### Phase 5: WebGL
- Browser build via web-host wrapper
- CDN deployment
- Progressive loading

## Contributing

1. Create a feature branch
2. Write tests for new functionality
3. Ensure all tests pass
4. Submit pull request with clear description

## License

[To be determined]

## Contact

[Project maintainer contact information]

