#!/usr/bin/env bash
set -euo pipefail

# Clean build artifacts and test results
PROJECT_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
BUILD_DIR="$PROJECT_ROOT/build"
TEST_RESULTS="$PROJECT_ROOT/test-results.xml"

echo "==> Cleaning Aadu Puli Attam build artifacts..."
echo ""

# Remove build directory
if [ -d "$BUILD_DIR" ]; then
  echo "Removing build directory: $BUILD_DIR"
  rm -rf "$BUILD_DIR"
  echo "✓ Build directory removed"
else
  echo "Build directory does not exist: $BUILD_DIR"
fi

# Remove test results
if [ -f "$TEST_RESULTS" ]; then
  echo "Removing test results: $TEST_RESULTS"
  rm -f "$TEST_RESULTS"
  echo "✓ Test results removed"
else
  echo "Test results file does not exist: $TEST_RESULTS"
fi

# Optionally clean Unity Library (commented out - takes time to regenerate)
# UNITY_LIBRARY="$PROJECT_ROOT/clients/unity/Library"
# if [ -d "$UNITY_LIBRARY" ]; then
#   echo "Removing Unity Library: $UNITY_LIBRARY"
#   rm -rf "$UNITY_LIBRARY"
#   echo "✓ Unity Library removed"
# fi

echo ""
echo "==> Clean complete! ✓"

