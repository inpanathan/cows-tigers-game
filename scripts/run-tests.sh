#!/usr/bin/env bash
set -euo pipefail

# Run Unity tests for Aadu Puli Attam
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)/clients/unity"
TEST_RESULTS_PATH="$(cd "$(dirname "$0")/.." && pwd)/test-results.xml"

echo "==> Running Aadu Puli Attam Tests..."
echo "Unity: $UNITY_PATH"
echo "Project: $PROJECT_PATH"
echo "Results: $TEST_RESULTS_PATH"
echo ""

"$UNITY_PATH" -runTests -batchmode -nographics \
  -projectPath "$PROJECT_PATH" \
  -testResults "$TEST_RESULTS_PATH" \
  -testPlatform EditMode \
  -logFile - || {
    echo ""
    echo "ERROR: Tests failed!"
    if [ -f "$TEST_RESULTS_PATH" ]; then
      echo "Test results saved to: $TEST_RESULTS_PATH"
    fi
    exit 1
  }

echo ""
echo "==> All tests passed! ✓"

if [ -f "$TEST_RESULTS_PATH" ]; then
  echo "Test results: $TEST_RESULTS_PATH"
  
  # Parse and display test summary if possible
  if command -v xmllint &> /dev/null; then
    TOTAL=$(xmllint --xpath "string(//test-run/@total)" "$TEST_RESULTS_PATH" 2>/dev/null || echo "?")
    PASSED=$(xmllint --xpath "string(//test-run/@passed)" "$TEST_RESULTS_PATH" 2>/dev/null || echo "?")
    FAILED=$(xmllint --xpath "string(//test-run/@failed)" "$TEST_RESULTS_PATH" 2>/dev/null || echo "?")
    
    echo ""
    echo "Test Summary:"
    echo "  Total:  $TOTAL"
    echo "  Passed: $PASSED"
    echo "  Failed: $FAILED"
  fi
fi

