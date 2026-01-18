#!/usr/bin/env bash
set -euo pipefail

# Android post-build hook for Unity exports.
# Usage: ./postbuild.sh <path-to-android-export>

EXPORT_PATH="${1:-build/android}"
GRADLE_FILE="${EXPORT_PATH}/launcher/build.gradle"
MANIFEST_FILE="${EXPORT_PATH}/src/main/AndroidManifest.xml"

echo "Post-processing Android export at: $EXPORT_PATH"

# Example: set minSdk/targetSdk
if [ -f "$GRADLE_FILE" ]; then
  perl -0pi -e 's/minSdkVersion \\d+/minSdkVersion 24/' "$GRADLE_FILE"
  perl -0pi -e 's/targetSdkVersion \\d+/targetSdkVersion 34/' "$GRADLE_FILE"
fi

# Example: add intent-filters for deep links
if [ -f "$MANIFEST_FILE" ]; then
  if ! grep -q "android.intent.action.VIEW" "$MANIFEST_FILE"; then
    perl -0pi -e 's|(</activity>)|<intent-filter>\n        <action android:name=\"android.intent.action.VIEW\" />\n        <category android:name=\"android.intent.category.DEFAULT\" />\n        <category android:name=\"android.intent.category.BROWSABLE\" />\n        <data android:scheme=\"your-scheme\" />\n      </intent-filter>\n    \\1|g' "$MANIFEST_FILE"
  fi
fi

echo "Android post-build completed. Review signing/keystore before shipping."

