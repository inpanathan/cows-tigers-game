# Aadu Puli Attam (Goats and Tigers)

A multi-platform implementation of the traditional South Indian strategy board game, built with Unity.

## 🎮 About the Game

**Aadu Puli Attam** is an asymmetric two-player strategy game:
- **3 Tigers** try to capture goats
- **15 Goats** try to block all tigers

**Win Conditions:**
- Tigers win by capturing 5+ goats
- Goats win by blocking all tiger movements

## 📦 Current Status

**Phase 1: Desktop Complete** ✅
- Mac and Windows standalone builds
- Human vs AI gameplay
- **Traditional triangular board layout** with authentic gopuram shape
- **Distinctive pieces**: Orange tigers with stripes, cream goats with horns
- Minimax AI with alpha-beta pruning
- 50+ automated tests
- Full game rules implementation

> **🆕 Latest Update**: Board updated to match traditional South Indian Aadu Puli Attam design!  
> See [TRADITIONAL_BOARD_UPDATE.md](TRADITIONAL_BOARD_UPDATE.md) for details.

## 🚀 Quick Start

### For Players

#### Running the Game
```bash
# Mac
open build/mac/AaduPuliAttam.app

# Windows
# Transfer build/windows/AaduPuliAttam/ folder to Windows machine
# Run AaduPuliAttam.exe
```

See [Game Guide](docs/game-readme.md) for complete rules and how to play.

### For Developers

#### Prerequisites
- Unity 6000.3.2f1 (or Unity LTS 2022.3.x+)
- Mac Build Support module
- Windows Build Support module

#### Setup
```bash
# Clone repository
git clone <repository-url>
cd game_project

# Open in Unity Hub
# Project path: clients/unity
```

#### First-Time Scene Setup (Automated)
```
After opening the project in Unity:
1. Wait for compilation to complete
2. Open Assets/Scenes/GameScene.unity
3. Menu: Aadu Puli Attam → 1. Clean Up Scene (Reset)
4. Menu: Aadu Puli Attam → 2. Setup Game Scene
5. Press Play to test!
```

See [SCENE_SETUP_COMPLETE_GUIDE.md](SCENE_SETUP_COMPLETE_GUIDE.md) for detailed instructions.

#### Build
```bash
# Mac build
./scripts/build-mac.sh

# Windows build
./scripts/build-windows.sh

# Or build all platforms
./scripts/build-all.sh
```

See [Developer Guide](docs/developer-guide.md) for complete setup and architecture.

## 🏗️ Project Structure

```
game_project/
├── clients/
│   ├── unity/              # Unity game project
│   │   ├── Assets/
│   │   │   ├── Scenes/     # Game scenes
│   │   │   ├── Scripts/    # Game logic (C#)
│   │   │   │   ├── Board.cs, GameState.cs, Move.cs
│   │   │   │   ├── AI/     # Minimax AI implementation
│   │   │   │   └── UI/     # UI components and rendering
│   │   │   ├── Tests/      # 50+ unit & integration tests
│   │   │   └── Editor/     # Build scripts
│   │   ├── Packages/       # Unity dependencies
│   │   └── ProjectSettings/
│   └── web-host/          # Web host for future WebGL (Phase 5)
├── build/                 # Build outputs (gitignored)
│   ├── mac/              # AaduPuliAttam.app
│   └── windows/          # AaduPuliAttam.exe + data
├── scripts/              # Build and test scripts
│   ├── run-tests.sh      # Run all tests
│   ├── build-mac.sh      # Build Mac app
│   ├── build-windows.sh  # Build Windows app
│   ├── build-all.sh      # Build all platforms
│   ├── test-and-build.sh # Test then build
│   ├── clean.sh          # Clean build artifacts
│   └── README.md         # Script documentation
├── tools/                # Legacy build scripts
├── docs/                 # Documentation
│   ├── game-readme.md           # User guide
│   ├── developer-guide.md       # Developer docs
│   ├── architecture.md          # System design
│   └── Goats and Tigers Game.md # Research
├── platforms/            # Platform-specific (future phases)
│   ├── ios/             # iOS configs (Phase 3)
│   └── android/         # Android configs (Phase 3)
└── infra/               # CI/CD and config
    ├── ci/              # Build workflows
    └── config/          # Environment configs
```

## 🧪 Testing

Comprehensive test coverage:

- **Board Logic**: 15+ tests for adjacency, moves, captures
- **Game State**: 20+ tests for rules, turns, win conditions  
- **AI**: 10+ tests for move validity, performance, edge cases
- **Integration**: 10+ tests for complete game flows

```bash
# Run tests using convenience script
./scripts/run-tests.sh

# Or run in Unity Editor
# Window > General > Test Runner > Run All

# Or test and build if all tests pass
./scripts/test-and-build.sh
```

## 🤖 AI Implementation

**Minimax with Alpha-Beta Pruning**
- Configurable depth (1-6, default 4)
- Evaluation: material, mobility, positioning, formation
- Performance: ~2 seconds/move at depth 4
- Legally moves only, strategic play

## 📋 Roadmap

### ✅ Phase 1: Desktop (Complete)
- Mac and Windows standalone builds
- Human vs AI gameplay
- Full rule implementation
- Comprehensive automated testing

### 🔜 Phase 2: Online Multiplayer
- Human vs human (remote)
- Matchmaking and lobbies
- Backend integration (Photon/UGS)

### 🔜 Phase 3: Mobile
- iOS and Android builds
- Touch controls and responsive UI
- Cross-platform multiplayer

### 🔜 Phase 4: Steam
- Steam release with Steamworks
- Achievements and leaderboards
- Steam Input support

### 🔜 Phase 5: WebGL
- Browser play
- Web host deployment
- CDN integration

## 🛠️ Technology Stack

- **Engine**: Unity 6000.3.2f1 (Unity 6)
- **Language**: C# with .NET
- **Testing**: NUnit (Unity Test Framework)
- **Platforms**: Mac, Windows (Phase 1)
- **AI**: Custom minimax with alpha-beta pruning
- **Architecture**: Test-driven development (TDD)

## 📚 Documentation

- **[Game Rules & How to Play](docs/game-readme.md)** - User guide
- **[Developer Guide](docs/developer-guide.md)** - Setup and architecture
- **[Architecture Overview](docs/architecture.md)** - System design
- **[Game Research](docs/Goats%20and%20Tigers%20Game.md)** - Background

## 🎯 Key Features

- **Authentic Rules**: Based on traditional South Indian game
- **Smart AI**: Competitive minimax opponent
- **Full Test Coverage**: 50+ automated tests
- **Clean Architecture**: Modular, extensible codebase
- **Cross-Platform Ready**: Foundation for mobile and web

## 🤝 Contributing

Contributions welcome! Please:
1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Ensure all tests pass
5. Submit a pull request with clear description

## 📝 License

[To be determined]

## 🙏 Credits

Based on **Aadu Puli Attam**, a traditional South Indian board game.

Game rules adapted from: https://www.scribd.com/document/344983387/Aadu-Puli-Attam

## 📧 Contact

[Project maintainer information]

---

**Development Notes**

This Phase 1 implementation was developed using:
- Test-driven development (TDD) methodology
- Autonomous AI-assisted coding
- Comprehensive test coverage from the start
- Clean architecture principles

**Build Times**: Mac and Windows builds complete in ~2-5 minutes depending on hardware.

**Next Steps for Users**:
1. Open Unity project in Unity 6000.3.2f1
2. Run tests to verify setup
3. Build for your platform
4. Play and enjoy!
