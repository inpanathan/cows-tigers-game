#!/bin/bash

# Fix Unity Project - Complete Cleanup Script
# This script removes corrupted Unity cache files and allows Unity to regenerate them

set -e

PROJECT_DIR="/Users/vinpanathan/projects/game_project/clients/unity"

echo "🔧 Unity Project Fix Script"
echo "============================"
echo ""

cd "$PROJECT_DIR"

echo "1. Removing Unity Library folder (will be regenerated)..."
if [ -d "Library" ]; then
    rm -rf Library/
    echo "   ✓ Removed Library/"
else
    echo "   ℹ Library/ not found (OK)"
fi

echo ""
echo "2. Removing Temp folder..."
if [ -d "Temp" ]; then
    rm -rf Temp/
    echo "   ✓ Removed Temp/"
else
    echo "   ℹ Temp/ not found (OK)"
fi

echo ""
echo "3. Removing obj folder..."
if [ -d "obj" ]; then
    rm -rf obj/
    echo "   ✓ Removed obj/"
else
    echo "   ℹ obj/ not found (OK)"
fi

echo ""
echo "4. Removing .vs folder (Visual Studio cache)..."
if [ -d ".vs" ]; then
    rm -rf .vs/
    echo "   ✓ Removed .vs/"
else
    echo "   ℹ .vs/ not found (OK)"
fi

echo ""
echo "5. Removing .vscode folder (VSCode cache)..."
if [ -d ".vscode" ]; then
    rm -rf .vscode/
    echo "   ✓ Removed .vscode/"
else
    echo "   ℹ .vscode/ not found (OK)"
fi

echo ""
echo "6. Removing solution files..."
rm -f *.sln
rm -f *.csproj
echo "   ✓ Removed solution files"

echo ""
echo "7. Removing user-specific files..."
rm -f *.suo
rm -f *.user
echo "   ✓ Removed user files"

echo ""
echo "✅ Cleanup complete!"
echo ""
echo "📋 Next Steps:"
echo "1. Open Unity Hub"
echo "2. Click 'Open' and select: $PROJECT_DIR"
echo "3. Unity will import/regenerate all files (takes 1-2 minutes)"
echo "4. Wait for 'Compilation Complete' at bottom-right"
echo "5. Check Console for zero errors"
echo ""
echo "🎯 If it still doesn't work, try:"
echo "   - Restart Unity Hub"
echo "   - Restart your Mac"
echo "   - Check Unity version is 6000.3.2f1"
echo ""

