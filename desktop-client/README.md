# CastDrive PC Desktop Client & Second Display Server (.exe)

A native Windows desktop client for **CastDrive** built with C# and .NET 8 (WPF). It supports two-way streaming:
1. **Receiver Mode (Phone ➔ PC)**: Mirror your Android smartphone, tablet, or car stereo screen to Windows with internal audio playback and reverse mouse/touch control.
2. **PC Display Server Mode (PC ➔ Phone)**: Turn your Android device into a high-performance second monitor (spacedesk style) with hardware mouse cursor rendering, touch input, and multi-monitor support.

---

## ✨ Features

### 🖥️ Spacedesk-Style Second Display Server (PC ➔ Phone)
- **Turn Android Into a Second Monitor**: Stream your extended desktop, primary monitor, split screen, or specific app window to Android.
- **Hardware Cursor Capture**: Direct Win32 pointer capture with hotspot alignment renders your mouse cursor smoothly into the stream without duplicate cursors.
- **Reverse Touch & Mouse Interaction**:
  - Touch directly on your phone screen to tap, drag, click, and interact with Windows applications.
  - Mouse hover and scroll wheel support for attached mice/styluses.
  - Multi-monitor coordinate transformation with Per-Monitor V2 DPI awareness.
- **Auto-Discovery Subnet Broadcast**: Sends UDP beacons across all active Wi-Fi, Ethernet, Hotspot, and USB Tethering subnets so your phone discovers the PC automatically.
- **Low-Latency Streaming**: Hardware-assisted GDI BitBlt capture with adaptive JPEG compression and configurable frame rates (25, 30, 60 FPS).
- **Web Browser Fallback**: Built-in HTTP MJPEG server allows viewing the PC screen from any browser at `http://<pc-ip>:8080`.

### 📱 Receiver Mode (Phone ➔ PC)
- **Real-Time Video Streaming**: Connects directly to the CastDrive Android transmitter over low-overhead TCP (port 8088).
- **Internal Audio Playback**: Live 44.1kHz 16-bit stereo PCM audio playback via NAudio (port 8080) without Bluetooth requirements.
- **Reverse Mouse & Keyboard Control**:
  - Left click / drag = Android touch / swipe.
  - Right click = Android **Back** button.
  - Middle click = Android **Home** button.
- **Hotkeys & Window Controls**:
  - `Esc`: Back
  - `H`: Home
  - `R`: Recents
  - `F11`: Toggle Borderless Fullscreen
- **Display Adjustments**: Fit (aspect-ratio preservation) vs Fill (stretch), rotation (0°, 90°, 180°, 270°).

---

## 🚀 Running the Executable

Two builds are provided in the repository:

1. **Standalone Version (Recommended, No prerequisites needed):**
   - Path: `CastDrive.exe` (root) or `bin-release-standalone/CastDrivePC.exe`
   - Self-contained single-file executable for Windows 10/11 (64-bit).
2. **Lightweight Framework-Dependent Version:**
   - Path: `bin-release/CastDrivePC.exe` (~750 KB, requires [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)).

---

## 📖 How to Use

### Mode A: Use Phone as a Second Display for PC (Spacedesk Style)
1. Launch `CastDrive.exe` on your Windows PC.
2. Under **Second Display Server (PC -> Phone)**:
   - Select your target: **Extended Monitor**, **Primary Monitor**, **Half-Screen**, or a specific **App Window**.
   - Choose your performance preset (Ultra Fast 60fps, Balanced 30fps, High Definition).
   - Click **▶️ START PC DISPLAY SERVER**.
3. Open **CastDrive** on your Android phone and select the **PC Display** tab.
4. Your PC will appear automatically in the discovered device list! Tap **CONNECT**.
   - *Manual Fallback*: If automatic discovery is blocked by your network, enter the PC's IP address and tap **CONNECT TO IP**.
5. Your PC desktop now appears on your phone with full touch and cursor interaction!

### Mode B: Mirror Android Phone Screen to PC
1. Open **CastDrive** on your Android phone and tap **START SCREEN MIRROR**.
2. Launch `CastDrive.exe` on your PC.
3. The PC receiver will auto-detect your phone via UDP discovery, or you can enter the phone's IP manually.
4. Click **Connect** to view your phone screen and hear system audio on your PC.

---

## 🛠️ Network & Firewall Configuration

- **Automatic Discovery**: UDP port `8888`.
- **Video Stream**: TCP port `8088`.
- **Audio / Web Stream**: TCP port `8080`.
- **Windows Firewall**: If Windows Firewall prompts when starting CastDrive, allow access on **Private networks**.
- **USB Tethering**: For zero latency (<30ms), enable USB Tethering on Android. Windows will assign an IP in the `192.168.42.x` range. CastDrive automatically detects and prioritizes tethered connections.

---

## 🔧 Building from Source

Requirements: .NET 8 SDK on Windows.

```powershell
# Build Debug
dotnet build desktop-client\CastDrivePC.csproj

# Publish Standalone Release Executable
dotnet publish desktop-client\CastDrivePC.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o bin-release-standalone
```
