#!/usr/bin/env bash
set -euo pipefail

# Build Aadu Puli Attam for Windows
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)/clients/unity"
BUILD_PATH="$(cd "$(dirname "$0")/.." && pwd)/build/windows"

echo "==> Building Aadu Puli Attam for Windows..."
echo "Unity: $UNITY_PATH"
echo "Project: $PROJECT_PATH"
echo "Output: $BUILD_PATH"
echo ""

# Create build directory
mkdir -p "$BUILD_PATH"

# Run Unity build
"$UNITY_PATH" -quit -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AaduPuliAttam.Editor.BuildScript.BuildWindowsFromCommandLine \
  -logFile - || {
    echo ""
    echo "ERROR: Build failed!"
    exit 1
  }

# Check if build succeeded
if [ -f "$BUILD_PATH/AaduPuliAttam/AaduPuliAttam.exe" ]; then
  echo ""
  echo "==> Build succeeded! ✓"
  echo "Output: $BUILD_PATH/AaduPuliAttam/"
  echo ""
  echo "Build contents:"
  ls -lh "$BUILD_PATH/AaduPuliAttam/" | head -20
  echo ""
  echo "To test on Windows:"
  echo "  1. Copy '$BUILD_PATH/AaduPuliAttam/' folder to Windows machine"
  echo "  2. Run AaduPuliAttam.exe"
else
  echo ""
  echo "ERROR: Build output not found at $BUILD_PATH/AaduPuliAttam/AaduPuliAttam.exe"
  exit 1
fi

