#!/usr/bin/env bash
set -euo pipefail

# iOS post-build hook for Unity exports.
# Usage: ./postbuild.sh <path-to-ios-export>

EXPORT_PATH="${1:-build/ios}"
INFO_PLIST="${EXPORT_PATH}/Info.plist"
ENTITLEMENTS="${EXPORT_PATH}/Unity-iPhone/Unity-iPhone.entitlements"

echo "Post-processing iOS export at: $EXPORT_PATH"

# Example: ensure minimum iOS version
/usr/libexec/PlistBuddy -c "Set :MinimumOSVersion 13.0" "$INFO_PLIST" || true

# Example: add deep link schemes (replace with your URL scheme)
/usr/libexec/PlistBuddy -c "Add :CFBundleURLTypes array" "$INFO_PLIST" 2>/dev/null || true
/usr/libexec/PlistBuddy -c "Add :CFBundleURLTypes:0 dict" "$INFO_PLIST" 2>/dev/null || true
/usr/libexec/PlistBuddy -c "Add :CFBundleURLTypes:0:CFBundleURLSchemes array" "$INFO_PLIST" 2>/dev/null || true
/usr/libexec/PlistBuddy -c "Add :CFBundleURLTypes:0:CFBundleURLSchemes:0 string your-scheme" "$INFO_PLIST" 2>/dev/null || true

# Example: toggle push/background modes
/usr/libexec/PlistBuddy -c "Add :UIBackgroundModes array" "$INFO_PLIST" 2>/dev/null || true
/usr/libexec/PlistBuddy -c "Add :UIBackgroundModes:0 string remote-notification" "$INFO_PLIST" 2>/dev/null || true

# Ensure entitlements file exists
if [ ! -f "$ENTITLEMENTS" ]; then
  mkdir -p "$(dirname "$ENTITLEMENTS")"
  cat > "$ENTITLEMENTS" <<'EOF'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>aps-environment</key>
  <string>development</string>
</dict>
</plist>
EOF
fi

echo "iOS post-build completed. Review entitlements/signing before shipping."

