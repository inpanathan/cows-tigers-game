# Quick Start Guide

Get **Aadu Puli Attam** running in 5 minutes!

## Prerequisites Check

```bash
# Verify Unity is installed
ls /Applications/Unity/Hub/Editor/6000.3.2f1/

# Should see Unity.app
```

## 🚀 Fastest Path to Playing

### Option 1: Run Tests First (Recommended)
```bash
cd /Users/vinpanathan/projects/game_project

# Run all tests (takes ~30 seconds)
./scripts/run-tests.sh

# If tests pass, build Mac version
./scripts/build-mac.sh

# Play the game!
open build/mac/AaduPuliAttam.app
```

### Option 2: Test + Build Everything
```bash
cd /Users/vinpanathan/projects/game_project

# Run tests, then build both Mac and Windows (takes ~5 minutes)
./scripts/test-and-build.sh

# Play the game!
open build/mac/AaduPuliAttam.app
```

### Option 3: Just Build (Skip Tests)
```bash
cd /Users/vinpanathan/projects/game_project

# Build for Mac only (takes ~2-3 minutes)
./scripts/build-mac.sh

# Or build all platforms
./scripts/build-all.sh
```

## 📂 What You Get

After building, you'll have:

```
build/
├── mac/
│   └── AaduPuliAttam.app    # Mac application (double-click to play)
└── windows/
    └── AaduPuliAttam/
        ├── AaduPuliAttam.exe # Windows executable
        └── AaduPuliAttam_Data/ # Game data
```

## 🎮 How to Play

### Mac
```bash
open build/mac/AaduPuliAttam.app
```

### Windows
1. Copy `build/windows/AaduPuliAttam/` folder to Windows machine
2. Double-click `AaduPuliAttam.exe`

## 🎯 Game Controls

- **Click** to place goats (during placement phase)
- **Click** on your piece, then click destination to move
- **Restart** button to play again
- **Quit** to exit

## 📋 All Available Scripts

Located in `scripts/` folder:

| Script | Purpose | Duration |
|--------|---------|----------|
| `run-tests.sh` | Run all 50+ tests | ~30 sec |
| `build-mac.sh` | Build Mac app | ~2-3 min |
| `build-windows.sh` | Build Windows app | ~2-3 min |
| `build-all.sh` | Build both platforms | ~4-5 min |
| `test-and-build.sh` | Test then build all | ~5-6 min |
| `clean.sh` | Remove build artifacts | instant |

## 🔧 Common Issues

### "Permission denied"
```bash
chmod +x scripts/*.sh
```

### "Unity not found"
```bash
# Check your Unity version
ls /Applications/Unity/Hub/Editor/

# If different version, set UNITY_PATH:
export UNITY_PATH="/Applications/Unity/Hub/Editor/YOUR_VERSION/Unity.app/Contents/MacOS/Unity"
./scripts/build-mac.sh
```

### "Build failed"
1. Check Unity is properly installed
2. Ensure Mac Build Support is installed (in Unity Hub)
3. Try opening project in Unity Editor first to let it import packages

### Want to see detailed logs?
```bash
# All scripts show full Unity output
# Just run them and watch the console
./scripts/build-mac.sh
```

## 📖 Documentation

- **[Game Rules](docs/game-readme.md)** - How to play
- **[Scripts Documentation](scripts/README.md)** - Detailed script info
- **[Developer Guide](docs/developer-guide.md)** - Full development setup
- **[Implementation Summary](IMPLEMENTATION_COMPLETE.md)** - What was built

## 💡 Development Workflow

```bash
# 1. Make code changes in Unity or your editor

# 2. Run tests to verify
./scripts/run-tests.sh

# 3. If tests pass, build
./scripts/build-mac.sh

# 4. Test the game
open build/mac/AaduPuliAttam.app

# 5. Clean before release build
./scripts/clean.sh
./scripts/build-all.sh
```

## ✅ Next Steps

1. ✅ Run `./scripts/run-tests.sh` to verify everything works
2. ✅ Build Mac version: `./scripts/build-mac.sh`
3. ✅ Play the game and test it out!
4. 📖 Read the [game rules](docs/game-readme.md) to understand strategy
5. 🔧 Open Unity project to explore or modify the code
6. 🚀 Build Windows version and test on Windows machine

## 🎊 You're Ready!

The game is fully functional and ready to play. Enjoy **Aadu Puli Attam**! 🎮

---

**Need Help?**
- Check [scripts/README.md](scripts/README.md) for detailed script documentation
- See [docs/developer-guide.md](docs/developer-guide.md) for full developer info

