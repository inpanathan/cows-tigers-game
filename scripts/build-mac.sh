#!/usr/bin/env bash
set -euo pipefail

# Build Aadu Puli Attam for Mac
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)/clients/unity"
BUILD_PATH="$(cd "$(dirname "$0")/.." && pwd)/build/mac"

echo "==> Building Aadu Puli Attam for Mac..."
echo "Unity: $UNITY_PATH"
echo "Project: $PROJECT_PATH"
echo "Output: $BUILD_PATH"
echo ""

# Create build directory
mkdir -p "$BUILD_PATH"

# Run Unity build
"$UNITY_PATH" -quit -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AaduPuliAttam.Editor.BuildScript.BuildMacFromCommandLine \
  -logFile - || {
    echo ""
    echo "ERROR: Build failed!"
    exit 1
  }

# Check if build succeeded
if [ -d "$BUILD_PATH/AaduPuliAttam.app" ]; then
  echo ""
  echo "==> Build succeeded! ✓"
  echo "Output: $BUILD_PATH/AaduPuliAttam.app"
  echo ""
  echo "Build contents:"
  ls -lh "$BUILD_PATH/"
  echo ""
  echo "To run the game:"
  echo "  open \"$BUILD_PATH/AaduPuliAttam.app\""
else
  echo ""
  echo "ERROR: Build output not found at $BUILD_PATH/AaduPuliAttam.app"
  exit 1
fi

