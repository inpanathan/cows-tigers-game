#!/usr/bin/env bash
set -euo pipefail

# Build Aadu Puli Attam for all platforms
SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

echo "========================================"
echo "Building Aadu Puli Attam for All Platforms"
echo "========================================"
echo ""

# Build Mac
echo "Step 1/2: Building for Mac..."
echo "----------------------------------------"
if "$SCRIPT_DIR/build-mac.sh"; then
  echo "✓ Mac build complete"
else
  echo "✗ Mac build failed"
  exit 1
fi

echo ""
echo ""

# Build Windows
echo "Step 2/2: Building for Windows..."
echo "----------------------------------------"
if "$SCRIPT_DIR/build-windows.sh"; then
  echo "✓ Windows build complete"
else
  echo "✗ Windows build failed"
  exit 1
fi

echo ""
echo "========================================"
echo "All builds complete! ✓"
echo "========================================"
echo ""
echo "Build outputs:"
echo "  Mac:     $(cd "$SCRIPT_DIR/.." && pwd)/build/mac/AaduPuliAttam.app"
echo "  Windows: $(cd "$SCRIPT_DIR/.." && pwd)/build/windows/AaduPuliAttam/"

