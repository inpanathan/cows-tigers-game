# 🔧 macOS Permissions Fix for Unity

## ❌ The Real Problem

You're seeing **"project is not valid"** error, but the actual error is:

```
Error: EPERM: operation not permitted
```

**This means:**
- ✅ Your Unity project is **100% VALID**
- ✅ All files are correct
- ❌ **macOS is blocking Unity** from accessing files due to security restrictions

---

## 🎯 SOLUTION: Grant Full Disk Access

### Step-by-Step Instructions (with Screenshots Guide)

#### 1. Open System Settings
```
Click Apple menu () → System Settings
```

#### 2. Navigate to Privacy & Security
```
In the left sidebar: Privacy & Security
(or search for "Privacy" in the search box)
```

#### 3. Find Full Disk Access
```
Scroll down the right panel
Click: "Full Disk Access"
```

#### 4. Unlock to Make Changes
```
Click the lock icon 🔒 at bottom left
Enter your Mac password
Lock should now be unlocked 🔓
```

#### 5. Add Unity Editor
```
Click the '+' button
Navigate to: /Applications/Unity/Hub/Editor/6000.3.2f1/
Select: Unity.app
Click: Open
```

**Tip:** You can press `Cmd+Shift+G` in the file picker and paste:
```
/Applications/Unity/Hub/Editor/6000.3.2f1/
```

#### 6. Add Unity Hub
```
Click '+' button again
Navigate to: /Applications/
Select: Unity Hub.app
Click: Open
```

#### 7. Verify Checkmarks
Make sure both have checkmarks ✓:
```
✓ Unity.app
✓ Unity Hub.app
```

#### 8. Lock Settings
```
Click the lock icon 🔒 again to prevent further changes
```

#### 9. Restart Unity Hub
```
Quit Unity Hub completely (Cmd+Q or right-click dock icon → Quit)
Wait 3 seconds
Reopen Unity Hub
```

---

## 🚀 Try Opening Project Now

### Method 1: Via Unity Hub (Recommended)

1. **Open Unity Hub**
2. **Click "Projects" tab** (left sidebar)
3. **Click "Open" button** (top right)
4. **Navigate to:**
   ```
   /Users/vinpanathan/projects/game_project/clients/unity
   ```
5. **Click "Open"**
6. **Wait for import** (1-2 minutes)
7. **Should open successfully!** ✅

### Method 2: Via Terminal (for testing)

```bash
cd /Users/vinpanathan/projects/game_project/clients/unity

/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -projectPath . \
  -quit
```

If permissions are correct, you should NOT see "EPERM" errors.

---

## 🔍 Why This Happens

### macOS Security Features

Starting with macOS Catalina (10.15), Apple introduced stricter security:

1. **System Integrity Protection (SIP)**
   - Prevents apps from accessing certain system files
   - Even with admin privileges

2. **Full Disk Access Requirement**
   - Apps need explicit permission to access:
     - Other apps' data
     - System files
     - Package Manager files (like Unity's cacerts.pem)

3. **Gatekeeper**
   - Verifies app signatures
   - Can block unsigned or modified apps

### Why Unity Needs Full Disk Access

Unity needs to:
- Read/write project files
- Access Package Manager certificates
- Create/modify Library cache
- Generate solution files
- Access system frameworks

Without Full Disk Access, Unity gets **"operation not permitted"** errors.

---

## 🆘 Alternative Solutions

### Option 1: Open via Unity Hub GUI (No Permissions Needed)

Sometimes Unity Hub has better permissions than command line:

1. **Don't use terminal commands**
2. **Open Unity Hub application**
3. **Use the GUI to open project**
4. **Unity Hub handles permissions automatically**

**This often works without Full Disk Access!**

### Option 2: Disable SIP (NOT Recommended)

⚠️ **Warning:** This reduces your Mac's security!

Only do this if absolutely necessary:

1. **Restart Mac in Recovery Mode:**
   - Intel Mac: Hold `Cmd+R` during boot
   - Apple Silicon: Hold power button → Options

2. **Open Terminal from Utilities menu**

3. **Disable SIP:**
   ```bash
   csrutil disable
   ```

4. **Restart Mac**

5. **Try opening Unity project**

6. **Re-enable SIP afterward:**
   ```bash
   csrutil enable
   ```

**We don't recommend this!** Full Disk Access is safer.

### Option 3: Move Project to Different Location

Some locations have fewer restrictions:

```bash
# Move to Documents folder
mv /Users/vinpanathan/projects/game_project ~/Documents/game_project

# Then open from new location:
# ~/Documents/game_project/clients/unity
```

---

## ✅ Verify Permissions Are Working

### Test 1: Check Full Disk Access

```bash
# This should NOT show EPERM errors:
cd /Users/vinpanathan/projects/game_project/clients/unity

/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -quit -batchmode -nographics \
  -projectPath . \
  -logFile - 2>&1 | grep -i "eperm"
```

**Expected:** No output (no EPERM errors)

### Test 2: Check Unity Can Read Package Manager Files

```bash
# Unity should be able to read this file:
ls -l /Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/Resources/PackageManager/Server/app/cacerts.pem
```

**Expected:** File exists and is readable

### Test 3: Open Unity Hub and Check Projects List

```
Unity Hub → Projects tab
```

**Expected:** Your project appears in the list or can be added

---

## 📋 Checklist

Before trying to open Unity project, verify:

- [ ] Unity version is **6000.3.2f1** (Unity Hub → Installs)
- [ ] Unity.app has **Full Disk Access** (System Settings)
- [ ] Unity Hub.app has **Full Disk Access** (System Settings)
- [ ] Unity Hub is **completely quit** and reopened
- [ ] Project path is correct: `/Users/vinpanathan/projects/game_project/clients/unity`
- [ ] Using **Unity Hub GUI** to open (not command line)

---

## 🎯 Expected Result

After granting Full Disk Access and opening via Unity Hub:

```
✓ Unity Hub shows project in list
✓ Click project → Unity Editor opens
✓ "Importing Assets..." progress bar appears
✓ Takes 1-2 minutes to import
✓ Unity Editor opens with project loaded
✓ Console shows 0 errors
✓ Can see Assets folder in Project window
✓ Can open GameScene.unity
```

---

## 🐛 Still Not Working?

### Error: "Unable to parse project"

**This is different from permissions!**

Check:
```bash
cat /Users/vinpanathan/projects/game_project/clients/unity/ProjectSettings/ProjectVersion.txt
```

Should show:
```
m_EditorVersion: 6000.3.2f1
```

### Error: "Project version mismatch"

**Your Unity version doesn't match project:**

```
Unity Hub → Installs → Install Editor
→ Select: 6000.3.2f1
→ Install
```

### Error: Still seeing EPERM after granting access

**Try these:**

1. **Restart Mac** (permissions sometimes need reboot)

2. **Check System Settings again:**
   ```
   System Settings → Privacy & Security → Full Disk Access
   → Verify Unity.app and Unity Hub.app are checked ✓
   ```

3. **Remove and re-add Unity:**
   ```
   Full Disk Access → Select Unity.app → Click '-' to remove
   → Click '+' to add again
   → Restart Unity Hub
   ```

4. **Check Console.app for detailed errors:**
   ```
   Applications → Utilities → Console
   → Filter: "Unity"
   → Look for permission-related errors
   ```

---

## 📞 Get More Help

If still having issues, collect this info:

### 1. macOS Version
```bash
sw_vers
```

### 2. Unity Version
```bash
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity --version
```

### 3. Full Disk Access Status
```
System Settings → Privacy & Security → Full Disk Access
→ Screenshot showing Unity apps
```

### 4. Unity Error Log
```bash
cd /Users/vinpanathan/projects/game_project/clients/unity

/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -quit -batchmode -nographics \
  -projectPath . \
  -logFile unity-error.log

# Then check:
cat unity-error.log
```

### 5. Unity Hub Logs
```bash
# Unity Hub logs location:
cat ~/Library/Logs/Unity/Hub.log
```

---

## 🎉 Success Indicators

You'll know it worked when:

1. ✅ **Unity Hub shows project** without "invalid" error
2. ✅ **Unity Editor opens** (takes 1-2 min first time)
3. ✅ **No EPERM errors** in console
4. ✅ **Assets folder visible** in Project window
5. ✅ **Can open GameScene.unity**
6. ✅ **Menu shows "Aadu Puli Attam"**
7. ✅ **Can press Play** to test game

---

## 📝 Quick Reference

### Paths
```bash
# Unity Editor
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app

# Unity Hub
/Applications/Unity Hub.app

# Project
/Users/vinpanathan/projects/game_project/clients/unity
```

### Commands
```bash
# Check Unity version
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity --version

# Check project version
cat /Users/vinpanathan/projects/game_project/clients/unity/ProjectSettings/ProjectVersion.txt

# Check for EPERM errors
cd /Users/vinpanathan/projects/game_project/clients/unity
/Applications/Unity/Hub/Editor/6000.3.2f1/Unity.app/Contents/MacOS/Unity \
  -quit -batchmode -projectPath . -logFile - 2>&1 | grep -i eperm
```

---

## 🔧 TL;DR

**Problem:** macOS blocking Unity from accessing files

**Solution:**
1. System Settings → Privacy & Security → Full Disk Access
2. Add Unity.app and Unity Hub.app
3. Restart Unity Hub
4. Open project via Unity Hub GUI

**Your project is valid!** It's just a permissions issue. ✅

---

**Try granting Full Disk Access now and let me know if it works!** 🚀

