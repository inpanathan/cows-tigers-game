#!/usr/bin/env bash
set -euo pipefail

# Windows standalone build script for Unity
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)/clients/unity"
BUILD_PATH="$(cd "$(dirname "$0")/.." && pwd)/build/windows"

echo "==> Building Aadu Puli Attam for Windows..."
echo "Unity: $UNITY_PATH"
echo "Project: $PROJECT_PATH"
echo "Output: $BUILD_PATH"

mkdir -p "$BUILD_PATH"

"$UNITY_PATH" -quit -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AaduPuliAttam.Editor.BuildScript.BuildWindowsFromCommandLine \
  -logFile - || {
    echo "ERROR: Build failed!"
    exit 1
  }

if [ -f "$BUILD_PATH/AaduPuliAttam/AaduPuliAttam.exe" ]; then
  echo "==> Build succeeded: $BUILD_PATH/AaduPuliAttam/"
  ls -lh "$BUILD_PATH/AaduPuliAttam/"
else
  echo "ERROR: Build output not found!"
  exit 1
fi

