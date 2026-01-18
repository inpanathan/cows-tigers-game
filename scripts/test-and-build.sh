#!/usr/bin/env bash
set -euo pipefail

# Run tests, then build all platforms if tests pass
SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

echo "========================================"
echo "Aadu Puli Attam - Test and Build"
echo "========================================"
echo ""

# Run tests first
echo "Step 1: Running Tests..."
echo "----------------------------------------"
if "$SCRIPT_DIR/run-tests.sh"; then
  echo "✓ All tests passed"
else
  echo "✗ Tests failed - aborting build"
  exit 1
fi

echo ""
echo ""

# If tests pass, build all platforms
echo "Step 2: Building All Platforms..."
echo "----------------------------------------"
if "$SCRIPT_DIR/build-all.sh"; then
  echo ""
  echo "========================================"
  echo "Success! Tests passed and builds complete ✓"
  echo "========================================"
else
  echo "✗ Build failed"
  exit 1
fi

