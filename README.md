# Cross-Platform AR Viewer for Mobile

A versatile and user-friendly Augmented Reality (AR) application built with Unity and ARCore. This project allows users to scan their environment, detect flat surfaces, and place custom 3D models (`.glb` / `.gltf` format) directly from their Android device's local storage.

## 🌟 Features

- **Surface Detection:** Automatically detects horizontal planes (floors, tables) in the real world using ARCore.
- **Local File Loading:** Includes a custom Android native file picker to load 3D models (`.glb`) directly from your phone's storage at runtime.
- **Interactable 3D Models:** Pinch to scale and drag to rotate the placed 3D models.
- **Intuitive UI:** Simple and clean user interface with status indicators to guide the user.

---

## 🚀 Getting Started

Follow these instructions to set up, build, and run the project on your local machine.

### Prerequisites

- **Unity Editor:** Version `6000.0.25f1` or later.
- **Android Build Support:** Ensure you have the Android module installed via Unity Hub (including Android SDK and NDK).
- **ARCore Compatible Device:** An Android phone that supports ARCore (Android 9.0 API level 28 or higher).
- **USB cable:** For connecting your device to your PC.

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/ImpLych/Crossplatform-AR-Viewer-for-Mobile.git
   ```
2. **Open the project in Unity:**
   - Launch Unity Hub.
   - Click **Open** and select the cloned repository folder.
   - Ensure the Unity version matches (`6000.0.25f1`).

---

## ⚙️ Building the Application

1. Open the main scene located at `Assets/Scenes/SampleScene.unity`.
2. Go to **File > Build Profiles** (or Build Settings).
3. Switch the platform to **Android**.
4. Ensure `SampleScene` is added to the "Scenes in Build" list.
5. In **Player Settings (Edit > Project Settings > Player)**, verify the following:
   - **Minimum API Level:** Android 9.0 (API Level 28)
   - **Scripting Backend:** IL2CPP
   - **Target Architectures:** ARM64
   - **Graphics API:** OpenGLES3 (Remove Vulkan if present)
6. Connect your Android device via USB and ensure **USB Debugging** is enabled.
7. Click **Build And Run** to compile the `.apk` and install it directly to your phone. 

Alternatively, you can click **Build** to generate the `.apk` file and transfer it manually to your device.

---

## 📱 How to Use the App

1. Launch the app on your Android device. 
2. Grant the **Camera** and **Files/Storage** permissions when prompted.
3. Move your phone slowly side-to-side to scan the floor or a table. You will see a structural grid appear when a flat surface is detected.
4. Tap the **"📂 Load Model"** button to open the file picker.
5. Select a `.glb` 3D model file from your device.
6. Tap anywhere on the detected surface grid to place your 3D model.
7. **Interact:**
   - *Pinch* with two fingers to make the model larger or smaller.
   - *Drag* the model with one finger (after placing it) to rotate it.
8. Tap **"🗑️ Reset"** to remove the model and start over.

---

## 🛠️ Project Structure

- `Assets/scripts/`: Contains the core logic.
  - `ARPlaneDetector.cs`: Handles real-world plane tracking and visualization.
  - `GLBModelLoader.cs`: Parses and loads GLB/GLTF models at runtime.
  - `NativeFilePicker.cs`: Integrates the native Android file browser.
  - `ObjectPlacer.cs`: Manages 3D model placement logic via raycasting.
  - `GestureController.cs`: Handles touch inputs (Pinch to scale, drag to rotate).

> **Note:** For an even more detailed setup guide specifically aimed at recreating this project from scratch (step-by-step game object creation and script attachment), see the [`SETUP_GUIDE.md`](SETUP_GUIDE.md) included in the project root.
