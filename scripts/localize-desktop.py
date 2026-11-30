"""Apply reviewed UI-only Simplified Chinese translations (idempotent)."""
from pathlib import Path
import re, html

root = Path(__file__).resolve().parents[1] / 'desktop-client'
pairs = '''CastDrive - Automotive Screen Mirroring & Second Display|CastDrive - 手机投屏与第二屏幕
LOW LATENCY|低延迟
📶 Local Network Active|📶 本地网络已连接
Ready|就绪
⟳ Refresh|⟳ 刷新
Refresh Displays & Network|刷新显示器与网络
📱 Cast Phone|📱 手机投屏
Receive Android Screen|接收安卓手机画面
🖥️ PC Display|🖥️ 电脑投屏
Second Screen (spacedesk)|手机作为第二屏幕
🌐 Browser|🌐 浏览器
Zero-Install Stream|免安装观看
❓ Setup Guide|❓ 使用指南
How-To & Spacedesk|投屏与扩展屏设置
🔊 Audio|🔊 声音
Fit / Fill|适应 / 填充
↻ Rotate|↻ 旋转
⛶ Fullscreen|⛶ 全屏
Phone IP:|手机 IP：
CONNECT|连接
DISCONNECT|断开连接
Ready to Receive Phone Mirror|等待接收手机投屏
Connect your Android phone to display the screen with real-time reverse touch control and low-latency audio.|连接安卓手机，即可显示手机画面，并使用实时反向控制与低延迟音频。
Quick Steps:|快速开始：
1. Open CastDrive on your phone and tap 'START TRANSMITTER'.|1. 在手机上打开 CastDrive，点击“开始发送”（START TRANSMITTER）。
2. Ensure Phone & PC are on the same Wi-Fi, Hotspot, or USB Cable.|2. 手机和电脑需连接同一 Wi-Fi、热点或 USB 共享网络。
3. Click CONNECT above (Phone IP is automatically filled in!).|3. 点击上方“连接”（发现手机后会自动填写 IP）。
FPS: 0|帧率：0
Bitrate: 0 kbps|码率：0 kbps
Res: 0x0|分辨率：0x0
Latency: ~0 ms|延迟：约 0 ms
PC Second Display Server|电脑第二屏幕服务
SPACEDESK / EXTENDED DESKTOP|第二屏幕 / 扩展桌面
Turns your phone or tablet into an independent secondary monitor with touchscreen feedback.|将手机或平板作为第二屏幕，并支持触摸反向控制。
Windows Multi-Monitor Status|Windows 多显示器状态
1 Physical Display Detected|检测到 1 台物理显示器
💡 How Windows Multi-Monitor & Spacedesk work:|💡 如何使用 Windows 多显示器与扩展桌面：
Windows requires a second display output device to enable 'Extend Desktop' (Win + P). To use your phone as an independent extended screen, you have 3 easy options:|Windows 需要第二个显示输出设备才能启用“扩展桌面”（Win + P）。可按需要选择以下方式：
1. ⚡ Microsoft IddCx Virtual Display Driver: The open-source driver (same technology as Spacedesk) creates a virtual 2nd monitor in Windows without any hardware!|1. ⚡ IddCx 虚拟显示驱动：使用开源驱动在 Windows 中创建虚拟第二显示器，无需额外硬件。
2. 📐 Virtual Split Workspace: Splits your wide screen so your phone displays the right half as an extra workspace!|2. 📐 分屏工作区：将宽屏拆分，让手机显示其中一半画面。
3. 🪟 App Window Projection: Stream a specific app (Browser, Code, Notes, Discord) exclusively to the phone!|3. 🪟 应用窗口投屏：仅将指定应用窗口（浏览器、编辑器或笔记等）发送到手机。
⚡ Setup Microsoft IddCx Driver (Spacedesk Method)|⚡ 设置 IddCx 虚拟显示驱动
Install or manage open-source Microsoft Indirect Display Driver (IddCx)|安装或管理开源间接显示驱动（IddCx）
⚙ Windows Display Settings|⚙ Windows 显示设置
⛶ Windows Extend (Win + P)|⛶ 扩展桌面（Win + P）
Second Display Streaming Configuration|第二屏幕投屏设置
⟳ Refresh Monitors|⟳ 刷新显示器
Detect newly connected or enabled monitors|检测新连接或启用的显示器
Screen / Workspace Target:|显示器 / 工作区：
Streaming: Display 2 (Extended 2nd Monitor)|投屏目标：显示器 2（扩展屏幕）
Performance Preset:|画质与性能：
Ultra Fast (60 FPS - Native Uncropped DPI)|极速（60 帧，原始尺寸）
Balanced (30 FPS - Crisp & Smooth)|均衡（30 帧，清晰流畅）
High Resolution (Full Native Resolution)|高清（完整原始分辨率）
⟳ Refresh Windows|⟳ 刷新窗口
▶ START SECOND DISPLAY SERVER|▶ 启动第二屏幕服务
■ STOP SERVER|■ 停止服务
Server running on port 8088 | Broadcasting UDP beacon|服务端口：8088；正在广播发现信号
Streaming 0 FPS | 0 Clients Connected|帧率：0；已连接设备：0
How to Use as an Extended Second Monitor|如何使用扩展屏幕
1. Click 'START SECOND DISPLAY SERVER' above.|1. 点击上方“启动第二屏幕服务”。
2. On your Android phone, tap the 'PC Display' tab (next to Browser).|2. 在安卓手机中打开“电脑投屏”（PC Display）选项卡。
3. Your PC will appear automatically in the list — tap CONNECT!|3. 电脑将自动出现在列表中，点击连接。
4. The full screen is captured at native resolution with zero cut-off sides, and phone touches control your mouse!|4. 以原始分辨率显示完整画面；在手机上触摸即可控制电脑鼠标。
🌐 Zero-Install In-Browser Receiver|🌐 免安装浏览器接收端
No desktop installation required. Any computer or tablet on the same network can view the stream via browser.|同一网络中的电脑或平板可通过浏览器观看，无需安装桌面客户端。
Local Web Address:|本地网页地址：
Open in Default Browser|在默认浏览器中打开
📖 CastDrive PC & Android Setup Guide|📖 CastDrive 电脑与安卓使用指南
Mode A: Phone Screen Mirror to PC|模式 A：手机投屏到电脑
• Start CastDrive on Android ➔ Tap START TRANSMITTER ➔ In CastDrive PC click CONNECT.|• 在安卓手机打开 CastDrive ➔ 点击开始发送 ➔ 在电脑端点击“连接”。
Mode B: Phone as Second Display for PC (Spacedesk Style)|模式 B：手机作为电脑第二屏幕
Zero Latency with USB Tethering|通过 USB 共享网络降低延迟
• Plug your phone into PC with a USB cable and enable 'USB Tethering' in Android network settings. This establishes a high-speed direct local link with sub-20ms latency!|• 用 USB 线连接手机与电脑，在安卓网络设置中启用“USB 网络共享”。实际延迟取决于设备和连接状况。
⌨ Shortcuts: |⌨ 快捷键：
Esc = Back | H = Home | R = Recents | F11 = Fullscreen|Esc 返回 · H 主屏幕 · R 最近任务 · F11 全屏
Send Back (Esc)|返回（Esc）
Send Home (H)|主屏幕（H）
Send Recents (R)|最近任务（R）'''
# Delimiter occurs in two English labels, so split from the right.
mapping = dict(line.rsplit('|', 1) for line in pairs.splitlines())
mapping['• In CastDrive PC switch to \'PC Display\' tab ➔ Click \'START SECOND DISPLAY SERVER\'.\n• On Android tap the \'PC Display\' tab ➔ Tap your PC to connect.\n• Full physical pixel resolution is captured without any cut-off edges!'] = '• 在电脑端切换到“电脑投屏”，点击“启动第二屏幕服务”。\n• 在安卓手机上打开“电脑投屏”，点击电脑名称连接。\n• 以完整物理分辨率显示画面，不裁切边缘。'
p = root / 'MainWindow.xaml'
s = p.read_text(encoding='utf-8-sig')
def translate(m):
    value = html.unescape(m[2])
    return m[1] + html.escape(mapping.get(value, value), quote=True).replace('\n', '&#x0a;') + m[3]
s = re.sub(r'((?:Text|Content|ToolTip|Title)=")([^"\n]*)(")', translate, s)
def wrap_long_label(m):
    tag = m[0]
    label = re.search(r'\bText="([^"]*)"', tag)
    if label and len(html.unescape(label[1])) > 45 and 'TextWrapping=' not in tag:
        tag = tag.replace('<TextBlock ', '<TextBlock TextWrapping="Wrap" ')
    return tag
s = re.sub(r'<TextBlock\b[^>]*>', wrap_long_label, s)
# The native Windows ComboBox template renders a light selection surface.
# Use dark text so translated target and quality labels remain legible.
s = re.sub(r'<ComboBox\b[^>]*>', lambda m: m[0].replace('Foreground="{StaticResource AutoTextPrimary}"', 'Foreground="#10192A"'), s)
p.write_text(s, encoding='utf-8')

p = root / 'MainWindow.xaml.cs'
s = p.read_text(encoding='utf-8-sig')
# Only display strings: never replace wire commands, identifiers, URLs or JSON.
replacements = {
'🖥️ Display {monitorIndex} (Primary - {w}x{h}) [{devName}]':'🖥️ 显示器 {monitorIndex}（主屏幕 - {w}x{h}）[{devName}]',
'🖥️ Display {monitorIndex} (Extended 2nd Monitor - {w}x{h}) [{devName}] ⭐ RECOMMENDED':'🖥️ 显示器 {monitorIndex}（扩展屏幕 - {w}x{h}）[{devName}] ⭐ 推荐',
'🖥️ Primary Display ({primaryPhysicalW}x{primaryPhysicalH}) [Full Screen / No Crop]':'🖥️ 主显示器（{primaryPhysicalW}x{primaryPhysicalH}）[完整画面]',
'📐 Virtual Split Workspace: Right Half ({halfW}x{baseScreen.Height}) [Side-by-Side]':'📐 分屏工作区：右半屏（{halfW}x{baseScreen.Height}）',
'📐 Virtual Split Workspace: Left Half ({halfW}x{baseScreen.Height}) [Side-by-Side]':'📐 分屏工作区：左半屏（{halfW}x{baseScreen.Height}）',
'🪟 Dedicated App Window Projection (Select specific app window below)':'🪟 应用窗口投屏（请在下方选择窗口）',
'{physCount} Displays Detected (Extended 2nd Monitor Ready!)':'检测到 {physCount} 台显示器（扩展屏幕已就绪）',
'1 Physical Display (Extended modes available below)':'1 台物理显示器（可使用下方其他模式）',
'Streaming: Primary Display 1 ({_selectedTarget.Width}x{_selectedTarget.Height}) [Mirroring]':'投屏目标：主显示器（{_selectedTarget.Width}x{_selectedTarget.Height}）[镜像]',
'Streaming: Extended 2nd Monitor ({_selectedTarget.Width}x{_selectedTarget.Height} - {_selectedTarget.DeviceName}) [True 2nd Display]':'投屏目标：扩展显示器（{_selectedTarget.Width}x{_selectedTarget.Height} - {_selectedTarget.DeviceName}）',
'Streaming: Virtual Split Workspace (Right Half - {_selectedTarget.Width}x{_selectedTarget.Height})':'投屏目标：右半屏（{_selectedTarget.Width}x{_selectedTarget.Height}）',
'Streaming: Virtual Split Workspace (Left Half - {_selectedTarget.Width}x{_selectedTarget.Height})':'投屏目标：左半屏（{_selectedTarget.Width}x{_selectedTarget.Height}）',
'Streaming: Dedicated App Window':'投屏目标：应用窗口',
'Streaming: {_selectedTarget.Title}':'投屏目标：{_selectedTarget.Title}',
'⚡ USB Tethering Active ({ip})':'⚡ USB 网络共享（{ip}）',
'📶 Wi-Fi ({ip})':'📶 无线网络（{ip}）',
'Detected: {senderName}':'发现设备：{senderName}',
"Please enter your phone's IP address.":'请输入手机的 IP 地址。',
'CONNECTING...':'正在连接…', 'CONNECT':'连接', 'Ready':'就绪',
'Streaming {ip}':'正在接收：{ip}',
'Connection Failed':'连接失败',
'Res: {bitmap.PixelWidth}x{bitmap.PixelHeight}':'分辨率：{bitmap.PixelWidth}x{bitmap.PixelHeight}',
'Latency: ~{(int)Math.Max(5, latencyMs)} ms':'延迟：约 {(int)Math.Max(5, latencyMs)} ms',
'FPS: {fps}':'帧率：{fps}', 'Bitrate: {kbps} kbps':'码率：{kbps} kbps',
'↻ Rotate ({_currentRotationAngle}°)':'↻ 旋转（{_currentRotationAngle}°）',
'Aspect: Fill':'画面：填充', 'Aspect: Fit':'画面：适应',
'Exit Fullscreen':'退出全屏', '⛶ Fullscreen':'⛶ 全屏',
'Second Display Server Running on {localIp}:{DEFAULT_TCP_PORT}':'第二屏幕服务运行于 {localIp}:{DEFAULT_TCP_PORT}',
'Server Active':'服务已启动',
'Failed to start PC Display Server: {ex.Message}':'无法启动电脑投屏服务：{ex.Message}',
'Server Error':'服务错误',
'Streaming {captureW}x{captureH} ({shortTitle}) | Connected: {_serverClients.Count} phone(s)':'正在发送 {captureW}x{captureH}（{shortTitle}）| 已连接手机：{_serverClients.Count}',
'Microsoft IddCx Virtual Display Driver':'IddCx 虚拟显示驱动',
}
replacements[r"Could not connect to {ip}:{DEFAULT_TCP_PORT}.\n\nEnsure:\n1. 'START TRANSMITTER' is active on your phone.\n2. PC & Phone are connected to same Wi-Fi or USB tether.\n\nError: {ex.Message}"] = r'无法连接到 {ip}:{DEFAULT_TCP_PORT}。\n\n请检查：\n1. 手机已开启发送端（START TRANSMITTER）。\n2. 电脑和手机处于同一 Wi-Fi 或 USB 共享网络。\n\n错误：{ex.Message}'
replacements[r'To use your phone as a genuine extended secondary monitor (<kbd>Win</kbd> + <kbd>P</kbd> Extend):\n\n'] = r'将手机用作独立扩展屏幕（Win + P → 扩展）：\n\n'
replacements[r'1. Windows needs an Indirect Display Driver (IddCx) to create a virtual 2nd screen.\n'] = r'1. Windows 需要间接显示驱动（IddCx）来创建虚拟第二屏幕。\n'
replacements[r'2. The recommended 100% open-source tool is Virtual-Display-Driver (by VirtualDrivers / MikeTheTech - MIT License).\n\n'] = r'2. 可使用开源 Virtual-Display-Driver（VirtualDrivers / MikeTheTech，MIT 许可）。\n\n'
replacements['Would you like to open the official open-source GitHub release page to download the 1-click installer?'] = '是否打开该项目的 GitHub 官方发布页，查看并下载安装程序？'
for old, new in replacements.items():
    s = s.replace('"' + old + '"', '"' + new + '"')
p.write_text(s, encoding='utf-8')
print('Localized XAML and display-only C# strings.')
