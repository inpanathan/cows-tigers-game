# Build and Test Scripts

Convenience scripts for testing and building **Aadu Puli Attam**.

## Prerequisites

- Unity 6000.3.2f1 (or compatible version) installed
- Unity path: `/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity`
- Or set `UNITY_PATH` environment variable to your Unity installation

## Scripts

### 🧪 Testing

#### `run-tests.sh`
Run all Unity tests (EditMode).

```bash
./scripts/run-tests.sh
```

**Output:**
- Test results printed to console
- XML test report saved to `test-results.xml`
- Exit code 0 if all tests pass, 1 if any fail

**Features:**
- Runs 50+ automated tests
- Displays test summary (if `xmllint` is available)
- Saves detailed XML results

---

### 🏗️ Building

#### `build-mac.sh`
Build Mac standalone application.

```bash
./scripts/build-mac.sh
```

**Output:** `build/mac/AaduPuliAttam.app`

**Duration:** 2-5 minutes (first build), 1-2 minutes (subsequent)

#### `build-windows.sh`
Build Windows standalone application.

```bash
./scripts/build-windows.sh
```

**Output:** `build/windows/AaduPuliAttam/AaduPuliAttam.exe` + data files

**Duration:** 2-5 minutes (first build), 1-2 minutes (subsequent)

#### `build-all.sh`
Build for all platforms (Mac and Windows).

```bash
./scripts/build-all.sh
```

**Duration:** 4-10 minutes total

---

### 🚀 Combined Workflows

#### `test-and-build.sh`
Run tests, then build all platforms if tests pass.

```bash
./scripts/test-and-build.sh
```

**Workflow:**
1. Run all tests
2. If tests pass → build Mac
3. If Mac succeeds → build Windows
4. Report final status

**Use case:** Pre-release validation

---

### 🧹 Maintenance

#### `clean.sh`
Remove build artifacts and test results.

```bash
./scripts/clean.sh
```

**Removes:**
- `build/` directory
- `test-results.xml`
- (Optionally) Unity Library cache (commented out)

**Use case:** Fresh start, reclaim disk space

---

## Environment Variables

### `UNITY_PATH`
Override default Unity installation path.

```bash
export UNITY_PATH="/path/to/Unity.app/Contents/MacOS/Unity"
./scripts/build-mac.sh
```

**Default:** `/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity`

---

## Usage Examples

### Standard Development Workflow

```bash
# Run tests
./scripts/run-tests.sh

# Build for testing on Mac
./scripts/build-mac.sh

# Build for Windows testing
./scripts/build-windows.sh
```

### Pre-Release Workflow

```bash
# Test and build everything
./scripts/test-and-build.sh

# If successful, test the builds
open build/mac/AaduPuliAttam.app  # Mac
# Copy build/windows/AaduPuliAttam/ to Windows machine for testing
```

### Clean Build

```bash
# Clean old builds
./scripts/clean.sh

# Build fresh
./scripts/build-all.sh
```

---

## Troubleshooting

### "Permission denied"
Make scripts executable:
```bash
chmod +x scripts/*.sh
```

### "Unity not found"
Set correct Unity path:
```bash
export UNITY_PATH="/Applications/Unity/Hub/Editor/YOUR_VERSION/Unity.app/Contents/MacOS/Unity"
```

Or find your Unity installation:
```bash
ls /Applications/Unity/Hub/Editor/
```

### "Build failed"
Check Unity console output in the script logs for specific errors.

Common issues:
- Missing build target modules (Mac/Windows Build Support)
- Compilation errors in project
- Insufficient disk space

### Tests fail
1. Open project in Unity Editor
2. Run tests in Unity: `Window > General > Test Runner`
3. Fix any failing tests
4. Re-run `./scripts/run-tests.sh`

---

## Performance

### First Build
- Mac: ~3-5 minutes
- Windows: ~3-5 minutes
- Unity imports packages and creates caches

### Subsequent Builds
- Mac: ~1-2 minutes
- Windows: ~1-2 minutes
- Uses cached assets

### Tests
- ~10-30 seconds (50+ tests)
- AI tests at depth 5 may take longer

---

## CI/CD Integration

These scripts are designed for local use but can be adapted for CI:

```yaml
# Example GitHub Actions
jobs:
  test-and-build:
    runs-on: macos-latest
    steps:
      - uses: actions/checkout@v4
      - name: Run tests
        run: ./scripts/run-tests.sh
      - name: Build all
        run: ./scripts/build-all.sh
      - uses: actions/upload-artifact@v4
        with:
          name: builds
          path: build/
```

---

## Related Documentation

- [Developer Guide](../docs/developer-guide.md) - Complete development setup
- [User Guide](../docs/game-readme.md) - Game rules and how to play
- [Architecture](../docs/architecture.md) - System design

---

## Script Maintenance

All scripts use:
- `set -euo pipefail` for safety
- Relative path resolution (`cd "$(dirname "$0")/.."`)
- Consistent error handling
- Descriptive output messages

