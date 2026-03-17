# AR Viewer — Setup & Build Guide

Step-by-step instructions to configure the Unity scene and build the AR Viewer for Android.

---

## Prerequisites

| Requirement | Details |
|---|---|
| **Unity** | 6000.0.25f1 (already installed) |
| **Android Build Support** | Install via Unity Hub → Installs → Add Modules |
| **Android SDK/NDK** | Installed with Android Build Support module |
| **ARCore-compatible device** | [Supported devices list](https://developers.google.com/ar/devices) |
| **USB Debugging** | Enabled on your Android device |

---

## Step 1 — Open the Project

1. Open **Unity Hub**
2. Click **Open** → navigate to `c:\UnityProjects\AR`
3. Open the project with Unity 6000.0.25f1

---

## Step 2 — Configure the Scene

Open **Assets/Scenes/SampleScene.unity** in the Unity Editor.

### 2.1 — Delete the Default Camera

1. In the **Hierarchy**, select `Main Camera`
2. Press **Delete** — we will use the XR Origin's camera instead

### 2.2 — Add AR Session

1. **Right-click** in the Hierarchy → **XR** → **AR Session**
2. This creates an `AR Session` GameObject

### 2.3 — Add XR Origin (Mobile AR)

1. **Right-click** in the Hierarchy → **XR** → **XR Origin (Mobile AR)**
2. This creates an `XR Origin` with a child `Camera Offset > Main Camera` configured for AR

### 2.4 — Configure AR Managers on XR Origin

Select the **XR Origin** GameObject and add these components via **Add Component**:

| Component | Purpose |
|---|---|
| `AR Plane Manager` | Detects horizontal planes |
| `AR Raycast Manager` | Enables raycasts against planes |
| `AR Anchor Manager` | Manages spatial anchors |

**Configure AR Plane Manager:**
- Set **Detection Mode** → `Horizontal`
- Set **Plane Prefab** → You can leave it as None (a default visualization is used), or assign a custom prefab

### 2.5 — Add Script GameObjects

Create the following **empty GameObjects** in the Hierarchy and attach scripts:

#### GameObject: `ARPlaneDetector`
1. Right-click Hierarchy → **Create Empty** → rename to `ARPlaneDetector`
2. **Drag it as a child of `XR Origin`** (it needs to find ARPlaneManager)
3. Actually, it's better to **attach `ARPlaneDetector.cs` directly to the `XR Origin` GameObject** since it uses `[RequireComponent(typeof(ARPlaneManager))]`

> **Recommended:** Attach `ARPlaneDetector.cs` to the **XR Origin** GameObject directly.

#### GameObject: `ObjectPlacer`
- Attach `ObjectPlacer.cs` to the **XR Origin** GameObject (it requires `ARRaycastManager`)
- In the Inspector, assign:
  - **Model Loader** → drag the `AppManager` object (see below)
  - **Anchor Manager** → drag the `XR Origin` (which has `ARAnchorManager`)

#### GameObject: `AppManager`
1. Right-click Hierarchy → **Create Empty** → rename to `AppManager`
2. Add Component → `GLBModelLoader`
3. Add Component → `NativeFilePicker`
4. Add Component → `GestureController`
   - In Inspector, assign **Object Placer** → the `XR Origin`
5. Add Component → `UIManager`
   - Wire up references in the Inspector (see Step 2.6)

### 2.6 — Create the UI Canvas

1. Right-click Hierarchy → **UI** → **Canvas**
2. Select the `Canvas` and set:
   - **Render Mode** → `Screen Space - Overlay`
   - Add Component → `Canvas Scaler`
     - **UI Scale Mode** → `Scale With Screen Size`
     - **Reference Resolution** → `1080 x 1920`
     - **Match** → `0.5`

#### Status Text
1. Right-click `Canvas` → **UI** → **Text (Legacy)**
2. Rename to `StatusText`
3. Configure:
   - **Rect Transform**: Anchor to **top-center**, Width `800`, Height `100`, Pos Y `-120`
   - **Font Size**: `32`
   - **Alignment**: Center
   - **Color**: White
   - **Text**: "Move your phone to scan surfaces..."
   - Enable **Best Fit** with Min `20`, Max `36`

#### Load Model Button
1. Right-click `Canvas` → **UI** → **Button (Legacy)**
2. Rename to `LoadModelButton`
3. Configure:
   - **Rect Transform**: Anchor to **bottom-left**, Width `300`, Height `100`, Pos X `200`, Pos Y `120`
   - Child `Text`: "📂 Load Model", Font Size `28`, Bold

#### Reset Button
1. Right-click `Canvas` → **UI** → **Button (Legacy)**
2. Rename to `ResetButton`
3. Configure:
   - **Rect Transform**: Anchor to **bottom-right**, Width `300`, Height `100`, Pos X `-200`, Pos Y `120`
   - Child `Text`: "🗑️ Reset", Font Size `28`, Bold

### 2.7 — Wire Up UIManager References

Select the **AppManager** object → **UIManager** component in the Inspector:

| Field | Assign To |
|---|---|
| Load Model Button | `LoadModelButton` (in Canvas) |
| Reset Button | `ResetButton` (in Canvas) |
| Status Text | `StatusText` (in Canvas) |
| Plane Detector | `XR Origin` (has ARPlaneDetector) |
| Model Loader | `AppManager` (has GLBModelLoader) |
| Object Placer | `XR Origin` (has ObjectPlacer) |
| File Picker | `AppManager` (has NativeFilePicker) |

---

## Step 3 — Configure Player Settings for Android

Go to **Edit → Project Settings → Player**:

### 3.1 — Other Settings

| Setting | Value |
|---|---|
| **Color Space** | `Linear` |
| **Auto Graphics API** | ❌ Uncheck, then remove Vulkan, keep **OpenGLES3** |
| **Minimum API Level** | `Android 9.0 (API level 28)` |
| **Target API Level** | `Automatic (highest installed)` |
| **Scripting Backend** | `IL2CPP` |
| **Target Architectures** | ✅ `ARM64` (uncheck `ARMv7`) |

### 3.2 — XR Plug-in Management

1. Go to **Edit → Project Settings → XR Plug-in Management**
2. Click the **Android** tab
3. ✅ Check **ARCore**

### 3.3 — Package Name

1. In **Player Settings → Other Settings**
2. Set **Package Name** to something like: `com.yourname.arviewer`

---

## Step 4 — Build and Deploy

### 4.1 — Add Scene to Build

1. Go to **File → Build Profiles**
2. Switch platform to **Android** if not already
3. Click **Add Open Scenes** to include `SampleScene`

### 4.2 — Build APK

1. Click **Build** (or **Build And Run** if your device is connected)
2. Choose an output folder
3. Wait for the build to complete

### 4.3 — Install on Device

- If you used **Build And Run**, Unity installs automatically
- Otherwise, transfer the `.apk` to your phone and install it manually
- You may need to allow "Install from unknown sources"

---

## Step 5 — Test on Device

1. **Launch the app** on your ARCore-compatible Android device
2. **Grant camera permission** when prompted
3. **Move your phone slowly** — point at floors, tables, or flat surfaces
4. Wait for plane detection indicators to appear (grid/mesh on detected surfaces)
5. Tap **"📂 Load Model"** → select a `.glb` file from your device storage
6. Status text should update: "Model loaded! Tap on a surface to place it."
7. **Tap on a detected surface** → the 3D model appears anchored at that position
8. **Pinch with two fingers** → model scales up/down
9. **Drag with one finger** (after placement) → model rotates
10. Tap **"🗑️ Reset"** → model is removed, ready to start over

---

## Troubleshooting

| Issue | Solution |
|---|---|
| Planes not detected | Ensure good lighting, point at textured flat surfaces |
| Model doesn't appear | Check Debug.Log in `adb logcat` — filter by `GLBModelLoader` |
| File picker doesn't open | Verify Android permissions in `AndroidManifest.xml` |
| Build fails with IL2CPP | Install NDK via Unity Hub → Add Modules |
| Black camera feed | Ensure ARCore is enabled in XR Plug-in Management |

### Viewing Logs

```bash
adb logcat -s Unity
```

Filter for specific scripts:
```bash
adb logcat | findstr /i "ARPlaneDetector GLBModelLoader ObjectPlacer UIManager NativeFilePicker"
```

---

## Project Structure

```
Assets/
├── Scenes/
│   └── SampleScene.unity          ← Main AR scene
├── scripts/
│   ├── ARPlaneDetector.cs         ← Plane detection
│   ├── GLBModelLoader.cs          ← GLB/GLTF runtime loading
│   ├── NativeFilePicker.cs        ← Android file picker
│   ├── ObjectPlacer.cs            ← Tap-to-place on planes
│   ├── GestureController.cs       ← Pinch & rotate gestures
│   └── UIManager.cs               ← UI wiring & status
├── StreamingAssets/                ← (Optional) test GLB files
└── XR/                            ← XR settings (auto-generated)
```
