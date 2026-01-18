#!/usr/bin/env bash
set -euo pipefail

# Mac standalone build script for Unity
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)/clients/unity"
BUILD_PATH="$(cd "$(dirname "$0")/.." && pwd)/build/mac"

echo "==> Building Aadu Puli Attam for Mac..."
echo "Unity: $UNITY_PATH"
echo "Project: $PROJECT_PATH"
echo "Output: $BUILD_PATH"

mkdir -p "$BUILD_PATH"

"$UNITY_PATH" -quit -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -executeMethod AaduPuliAttam.Editor.BuildScript.BuildMacFromCommandLine \
  -logFile - || {
    echo "ERROR: Build failed!"
    exit 1
  }

if [ -d "$BUILD_PATH/AaduPuliAttam.app" ]; then
  echo "==> Build succeeded: $BUILD_PATH/AaduPuliAttam.app"
  ls -lh "$BUILD_PATH/"
else
  echo "ERROR: Build output not found!"
  exit 1
fi

