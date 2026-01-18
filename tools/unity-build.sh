#!/usr/bin/env bash
set -euo pipefail

# Batch build helper. Adjust UNITY_PATH and METHOD to your project.
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/2022.3.0f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="${PROJECT_PATH:-$(cd "$(dirname "${BASH_SOURCE[0]}")/../clients/unity" && pwd)}"
BUILD_TARGET="${BUILD_TARGET:-WebGL}" # WebGL, iOS, Android
BUILD_METHOD="${BUILD_METHOD:-BuildScripts.PerformBuild}"

echo "Project: $PROJECT_PATH"
echo "Target:  $BUILD_TARGET"

"$UNITY_PATH" \
  -batchmode -nographics -quit \
  -projectPath "$PROJECT_PATH" \
  -buildTarget "$BUILD_TARGET" \
  -executeMethod "$BUILD_METHOD"

