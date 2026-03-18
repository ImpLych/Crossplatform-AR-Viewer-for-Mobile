#AR Viewer for Mobile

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

---

#AR Viewer for Mobile (Türkçe)

Unity ve ARCore ile geliştirilmiş, çok yönlü ve kullanımı kolay bir Artırılmış Gerçeklik (AR) uygulaması. Bu proje, kullanıcıların çevrelerini taramasına, düz yüzeyleri (zemin, masa vb.) tespit etmesine ve doğrudan Android cihazlarının yerel depolama alanından özel 3D modelleri (`.glb` / `.gltf` formatında) yerleştirmesine olanak tanır.

## 🌟 Özellikler

- **Yüzey Tespiti:** ARCore kullanarak gerçek dünyadaki yatay düzlemleri (zeminler, masalar) otomatik olarak tespit eder.
- **Yerel Dosya Yükleme:** Çalışma zamanında doğrudan telefonunuzun depolama alanından 3D modelleri (`.glb`) yüklemek için özel bir Android yerel dosya seçici içerir.
- **Etkileşimli 3D Modeller:** Yerleştirilen 3D modelleri büyütmek/küçültmek için iki parmağınızla çimdikleyin ve döndürmek için sürükleyin.
- **Sezgisel Arayüz:** Kullanıcıya rehberlik eden durum göstergelerine sahip basit ve temiz bir kullanıcı arayüzü.

---

## 🚀 Başlarken

Projeyi yerel makinenizde kurmak, derlemek ve çalıştırmak için bu talimatları izleyin.

### Ön Koşullar

- **Unity Editor:** Sürüm `6000.0.25f1` veya daha yenisi.
- **Android Build Support:** Unity Hub üzerinden Android modülünün (Android SDK ve NDK dahil) yüklü olduğundan emin olun.
- **ARCore Uyumlu Cihaz:** ARCore destekleyen bir Android telefon (Android 9.0 API düzeyi 28 veya üstü).
- **USB Kablosu:** Cihazınızı bilgisayarınıza bağlamak için.

### Kurulum

1. **Depoyu klonlayın:**
   ```bash
   git clone https://github.com/ImpLych/Crossplatform-AR-Viewer-for-Mobile.git
   ```
2. **Projeyi Unity'de açın:**
   - Unity Hub'ı başlatın.
   - **Open** (Aç) butonuna tıklayın ve klonlanan depo klasörünü seçin.
   - Unity sürümünün eşleştiğinden emin olun (`6000.0.25f1`).

---

## ⚙️ Uygulamayı Derlemek

1. `Assets/Scenes/SampleScene.unity` konumunda bulunan ana sahneyi açın.
2. **File > Build Profiles** (veya Build Settings) menüsüne gidin.
3. Platformu **Android** olarak değiştirin.
4. `SampleScene`in "Scenes in Build" listesine eklendiğinden emin olun.
5. **Player Settings (Edit > Project Settings > Player)** bölümünde şunları doğrulayın:
   - **Minimum API Level:** Android 9.0 (API Level 28)
   - **Scripting Backend:** IL2CPP
   - **Target Architectures:** ARM64
   - **Graphics API:** OpenGLES3 (Eğer Vulkan varsa kaldırın)
6. Android cihazınızı USB üzerinden bağlayın ve **USB Debugging** (USB Hata Ayıklama) özelliğinin etkinleştirildiğinden emin olun.
7. `.apk` dosyasını derlemek ve doğrudan telefonunuza yüklemek için **Build And Run** (Derle ve Çalıştır) butonuna tıklayın.

Alternatif olarak, `.apk` dosyasını oluşturmak için **Build** (Derle) butonuna tıklayabilir ve dosyayı cihazınıza manuel olarak aktarabilirsiniz.

---

## 📱 Uygulama Nasıl Kullanılır

1. Uygulamayı Android cihazınızda başlatın.
2. İstendiğinde **Kamera** ve **Dosyalar/Depolama** izinlerini verin.
3. Zemini veya masayı taramak için telefonunuzu yavaşça iki yana hareket ettirin. Düz bir yüzey algılandığında yapısal bir ızgara görünecektir.
4. Dosya seçiciyi açmak için **"📂 Load Model"** (Model Yükle) butonuna dokunun.
5. Cihazınızdan bir `.glb` 3D model dosyası seçin.
6. 3D modelinizi yerleştirmek için tespit edilen yüzey ızgarasının üzerinde herhangi bir yere dokunun.
7. **Etkileşim:**
   - Modeli büyütmek veya küçültmek için iki parmağınızla *çimdik* (pinch) hareketi yapın.
   - Modeli döndürmek için (yerleştirdikten sonra) tek parmağınızla *sürükleyin* (drag).
8. Modeli kaldırmak ve baştan başlamak için **"🗑️ Reset"** (Sıfırla) butonuna dokunun.

---

## 🛠️ Proje Yapısı

- `Assets/scripts/`: Temel mantığı içerir.
  - `ARPlaneDetector.cs`: Gerçek dünya düzlem izleme ve görselleştirmesini yönetir.
  - `GLBModelLoader.cs`: Çalışma zamanında GLB/GLTF modellerini ayrıştırır ve yükler.
  - `NativeFilePicker.cs`: Yerel Android dosya tarayıcısını entegre eder.
  - `ObjectPlacer.cs`: Işın izleme (raycasting) aracılığıyla 3D model yerleştirme mantığını yönetir.
  - `GestureController.cs`: Dokunmatik girdileri (Ölçeklendirmek için çimdikleme, döndürmek için sürükleme) işler.

> **Not:** Bu projeyi sıfırdan yeniden oluşturmaya yönelik (adım adım oyun nesnesi oluşturma ve betik ekleme) daha ayrıntılı bir kurulum kılavuzu için proje kökünde bulunan [`SETUP_GUIDE.md`](SETUP_GUIDE.md) dosyasına bakabilirsiniz.
