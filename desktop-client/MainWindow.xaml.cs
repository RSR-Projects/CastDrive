using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using NAudio.Wave;

namespace CastDrivePC
{
    public enum StreamTargetType
    {
        FullDisplay,
        SplitRightHalf,
        SplitLeftHalf,
        AppWindow
    }

    public class DisplayTargetOption
    {
        public StreamTargetType TargetType { get; set; }
        public Func<string> TitleForCurrentLanguage { get; init; } = () => "";
        public string Title => TitleForCurrentLanguage();
        public string DeviceName { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public int LocalX { get; set; }
        public int LocalY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool IsPrimary { get; set; }
        public IntPtr WindowHandle { get; set; } = IntPtr.Zero;

        public override string ToString() => Title;
    }

    public class WindowItem
    {
        public IntPtr HWnd { get; set; }
        public string Title { get; set; } = "";

        public override string ToString() => Title;
    }

    public partial class MainWindow : Window
    {
        private const int DEFAULT_TCP_PORT = 8088;
        private const int DEFAULT_HTTP_PORT = 8080;
        private const int UDP_DISCOVERY_PORT = 8888;

        #region Win32 P/Invoke Declarations

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);
        private static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const byte VK_ESCAPE = 0x1B;
        private const int SRCCOPY = 0x00CC0020;
        private const int WM_DISPLAYCHANGE = 0x007E;

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr CreateDC(string? lpszDriver, string lpszDevice, string? lpszOutput, IntPtr lpInitData);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hObject, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hObjectSource, int nXSrc, int nYSrc, int dwRop);

        private const int DESKTOPHORZRES = 118;
        private const int DESKTOPVERTRES = 117;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool EnumDisplaySettings(string? deviceName, int modeNum, ref DEVMODE devMode);

        private const int ENUM_CURRENT_SETTINGS = -1;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public int Width => Math.Max(0, Right - Left);
            public int Height => Math.Max(0, Bottom - Top);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        private delegate bool MonitorEnumDelegate(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumDelegate lpfnEnum, IntPtr dwData);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        private const uint MOUSEEVENTF_WHEEL = 0x0800;
        private const int CURSOR_SHOWING = 0x00000001;
        private const int DI_NORMAL = 0x0003;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CURSORINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hCursor;
            public POINT ptScreenPos;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ICONINFO
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorInfo(ref CURSORINFO pci);

        [DllImport("user32.dll")]
        private static extern bool GetIconInfo(IntPtr hIcon, out ICONINFO piconinfo);

        [DllImport("user32.dll")]
        private static extern bool DrawIconEx(IntPtr hdc, int xLeft, int yTop, IntPtr hIcon, int cxWidth, int cyWidth, int istepIfAniCur, IntPtr hbrFlickerFreeDraw, int diFlags);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        private static void DrawCursorOntoHdc(IntPtr hdcDest, int originVirtualX, int originVirtualY, int width, int height)
        {
            try
            {
                var ci = new CURSORINFO();
                ci.cbSize = Marshal.SizeOf(typeof(CURSORINFO));
                if (!GetCursorInfo(ref ci)) return;

                if ((ci.flags & CURSOR_SHOWING) == 0 || ci.hCursor == IntPtr.Zero) return;

                int cursorVirtualX = ci.ptScreenPos.x - originVirtualX;
                int cursorVirtualY = ci.ptScreenPos.y - originVirtualY;

                if (cursorVirtualX < -64 || cursorVirtualX > width + 64 ||
                    cursorVirtualY < -64 || cursorVirtualY > height + 64)
                {
                    return;
                }

                int hotspotX = 0;
                int hotspotY = 0;
                if (GetIconInfo(ci.hCursor, out ICONINFO ii))
                {
                    hotspotX = ii.xHotspot;
                    hotspotY = ii.yHotspot;
                    if (ii.hbmMask != IntPtr.Zero) DeleteObject(ii.hbmMask);
                    if (ii.hbmColor != IntPtr.Zero) DeleteObject(ii.hbmColor);
                }

                int drawX = cursorVirtualX - hotspotX;
                int drawY = cursorVirtualY - hotspotY;

                DrawIconEx(hdcDest, drawX, drawY, ci.hCursor, 0, 0, 0, IntPtr.Zero, DI_NORMAL);
            }
            catch { }
        }

        private static void DrawCursorOntoBitmap(Graphics g, int originVirtualX, int originVirtualY, int width, int height)
        {
            try
            {
                IntPtr hdcDest = g.GetHdc();
                try
                {
                    DrawCursorOntoHdc(hdcDest, originVirtualX, originVirtualY, width, height);
                }
                finally
                {
                    g.ReleaseHdc(hdcDest);
                }
            }
            catch { }
        }

        private static List<IPAddress> GetBroadcastAddresses()
        {
            var list = new List<IPAddress> { IPAddress.Broadcast };
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    var ipProps = ni.GetIPProperties();
                    foreach (var unicast in ipProps.UnicastAddresses)
                    {
                        if (unicast.Address.AddressFamily == AddressFamily.InterNetwork && unicast.IPv4Mask != null)
                        {
                            byte[] ipBytes = unicast.Address.GetAddressBytes();
                            byte[] maskBytes = unicast.IPv4Mask.GetAddressBytes();
                            byte[] broadcastBytes = new byte[4];
                            for (int i = 0; i < 4; i++)
                            {
                                broadcastBytes[i] = (byte)(ipBytes[i] | ~maskBytes[i]);
                            }
                            var bCast = new IPAddress(broadcastBytes);
                            if (!list.Contains(bCast))
                            {
                                list.Add(bCast);
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        #endregion

        // Receiver state (Phone -> PC)
        private TcpClient? _tcpClient;
        private NetworkStream? _networkStream;
        private CancellationTokenSource? _streamCts;
        private CancellationTokenSource? _audioCts;
        private CancellationTokenSource? _discoveryCts;
        private WaveOutEvent? _waveOut;
        private BufferedWaveProvider? _waveProvider;

        private bool _isMouseDown = false;
        private int _currentRotationAngle = 0;
        private bool _isFillMode = false;
        private bool _isFullscreen = false;
        private WindowStyle _previousStyle = WindowStyle.SingleBorderWindow;
        private WindowState _previousState = WindowState.Normal;

        // Receiver stats
        private long _frameCount = 0;
        private long _byteCount = 0;
        private long _lastFpsTime = 0;
        private long _lastFrameCount = 0;
        private long _lastByteCount = 0;
        private readonly System.Windows.Threading.DispatcherTimer _statsTimer = new();

        // PC Display Server state (Spacedesk Second Screen Mode: PC -> Phone)
        private TcpListener? _serverTcpListener;
        private TcpListener? _serverHttpListener;
        private CancellationTokenSource? _serverCts;
        private readonly ConcurrentDictionary<TcpClient, NetworkStream> _serverClients = new();
        private readonly ConcurrentDictionary<TcpClient, NetworkStream> _serverHttpClients = new();
        private long _serverFramesSent = 0;

        private readonly List<DisplayTargetOption> _targetOptions = new();
        private DisplayTargetOption? _selectedTarget;
        private readonly List<WindowItem> _openWindows = new();

        public MainWindow()
        {
            // Ensure PerMonitorV2 DPI context is active so physical coordinates are unclipped
            try { SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2); } catch { }

            InitializeComponent();
            UiLanguage.SelectedValuePath = "Tag";
            UiLanguage.SelectedValue = UiText.LanguagePreference;
            UiLanguage.SelectionChanged += (_, _) =>
            {
                if (UiLanguage.SelectedValue is string language)
                    ChangeLanguage(language);
            };
            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;

            _statsTimer.Interval = TimeSpan.FromSeconds(1);
            _statsTimer.Tick += StatsTimer_Tick;
        }

        private readonly Dictionary<FrameworkElement, Action> _localizedState = new();

        private void SetLocalizedText(FrameworkElement control, string key, params object?[] args)
        {
            void Render()
            {
                var text = UiText.Get(key, args);
                if (control is TextBlock label) label.Text = text;
                else if (control is ContentControl button) button.Content = text;
            }
            _localizedState[control] = Render;
            Render();
        }

        private void ChangeLanguage(string preference, bool remember = true)
        {
            if (remember && UiText.SaveLanguage(preference) is string error)
                MessageBox.Show(this, error, "CastDrive", MessageBoxButton.OK, MessageBoxImage.Warning);

            string next = UiText.ResolveLanguage(preference, CultureInfo.CurrentUICulture);
            if (next == UiText.Language) return;

            UiText.ApplyLanguage(next);
            foreach (var render in _localizedState.Values) render();

            int selection = CmbTargetMode.SelectedIndex;
            for (int i = 0; i < _targetOptions.Count; i++)
                CmbTargetMode.Items[i] = _targetOptions[i].Title;
            if (selection >= 0 && selection < CmbTargetMode.Items.Count)
                CmbTargetMode.SelectedIndex = selection;
            UpdateSelectedTargetInfo();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var source = PresentationSource.FromVisual(this) as System.Windows.Interop.HwndSource;
            source?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_DISPLAYCHANGE)
            {
                Dispatcher.Invoke(() => RefreshDisplayTargets());
            }
            return IntPtr.Zero;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshNetworkDisplay();
            RefreshDisplayTargets();
            RefreshOpenWindows();
            StartUdpDiscovery();
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            StopAll();
            StopPcDisplayServer();
        }

        #region Display Enumeration (Physical Resolution & True DPI)

        private void RefreshDisplayTargets()
        {
            CmbTargetMode.Items.Clear();
            _targetOptions.Clear();

            // 1. Enumerate Physical Monitors using Win32 EnumDisplayMonitors
            var rawMonitors = new List<MONITORINFOEX>();
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMon, IntPtr hdcMon, ref RECT rect, IntPtr d) =>
            {
                var mi = new MONITORINFOEX();
                mi.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (GetMonitorInfo(hMon, ref mi))
                {
                    rawMonitors.Add(mi);
                }
                return true;
            }, IntPtr.Zero);

            // Double check primary physical dimensions using GetDeviceCaps
            IntPtr screenDC = GetDC(IntPtr.Zero);
            int primaryPhysicalW = GetDeviceCaps(screenDC, DESKTOPHORZRES);
            int primaryPhysicalH = GetDeviceCaps(screenDC, DESKTOPVERTRES);
            ReleaseDC(IntPtr.Zero, screenDC);

            if (primaryPhysicalW <= 0) primaryPhysicalW = 1920;
            if (primaryPhysicalH <= 0) primaryPhysicalH = 1080;

            int monitorIndex = 1;
            int extendedIndexToSelect = -1;

            foreach (var mi in rawMonitors)
            {
                bool isPrimary = (mi.dwFlags & 1) != 0;
                string devName = mi.szDevice ?? "";
                int w = mi.rcMonitor.Width > 0 ? mi.rcMonitor.Width : primaryPhysicalW;
                int h = mi.rcMonitor.Height > 0 ? mi.rcMonitor.Height : primaryPhysicalH;

                // Query exact physical DEVMODE settings if possible
                var dm = new DEVMODE();
                dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                if (!string.IsNullOrEmpty(devName) && EnumDisplaySettings(devName, ENUM_CURRENT_SETTINGS, ref dm))
                {
                    if (dm.dmPelsWidth > 0) w = dm.dmPelsWidth;
                    if (dm.dmPelsHeight > 0) h = dm.dmPelsHeight;
                }
                else if (isPrimary)
                {
                    w = Math.Max(w, primaryPhysicalW);
                    h = Math.Max(h, primaryPhysicalH);
                }

                int displayIndex = monitorIndex;

                var opt = new DisplayTargetOption
                {
                    TargetType = StreamTargetType.FullDisplay,
                    TitleForCurrentLanguage = () => isPrimary
                        ? UiText.Get("StatusDisplaymonitorIndexPrimarywxhdevName", displayIndex, w, h, devName)
                        : UiText.Get("StatusDisplaymonitorIndexExtended2ndMonitorwxhdevNameRECOMMENDED", displayIndex, w, h, devName),
                    DeviceName = devName,
                    X = mi.rcMonitor.Left,
                    Y = mi.rcMonitor.Top,
                    LocalX = 0,
                    LocalY = 0,
                    Width = w,
                    Height = h,
                    IsPrimary = isPrimary
                };

                _targetOptions.Add(opt);
                CmbTargetMode.Items.Add(opt.Title);

                if (!isPrimary && extendedIndexToSelect == -1)
                {
                    extendedIndexToSelect = _targetOptions.Count - 1;
                }

                monitorIndex++;
            }

            // Fallback if no monitors returned
            if (_targetOptions.Count == 0)
            {
                var opt = new DisplayTargetOption
                {
                    TargetType = StreamTargetType.FullDisplay,
                    TitleForCurrentLanguage = () => UiText.Get("StatusPrimaryDisplayprimaryPhysicalWxprimaryPhysicalHFullScreenNoCrop", primaryPhysicalW, primaryPhysicalH),
                    DeviceName = @"\\.\DISPLAY1",
                    X = 0,
                    Y = 0,
                    LocalX = 0,
                    LocalY = 0,
                    Width = primaryPhysicalW,
                    Height = primaryPhysicalH,
                    IsPrimary = true
                };
                _targetOptions.Add(opt);
                CmbTargetMode.Items.Add(opt.Title);
            }

            // 2. Add Virtual Extended Workspace Options (Side-by-side split for single screen users)
            var baseScreen = _targetOptions.FirstOrDefault(o => o.IsPrimary) ?? _targetOptions.First();
            int halfW = baseScreen.Width / 2;

            var rightHalf = new DisplayTargetOption
            {
                TargetType = StreamTargetType.SplitRightHalf,
                TitleForCurrentLanguage = () => UiText.Get("StatusVirtualSplitWorkspaceRightHalfhalfWxbaseScreenHeightSidebySide", halfW, baseScreen.Height),
                DeviceName = baseScreen.DeviceName,
                X = baseScreen.X + halfW,
                Y = baseScreen.Y,
                LocalX = halfW,
                LocalY = 0,
                Width = halfW,
                Height = baseScreen.Height,
                IsPrimary = false
            };
            _targetOptions.Add(rightHalf);
            CmbTargetMode.Items.Add(rightHalf.Title);

            var leftHalf = new DisplayTargetOption
            {
                TargetType = StreamTargetType.SplitLeftHalf,
                TitleForCurrentLanguage = () => UiText.Get("StatusVirtualSplitWorkspaceLeftHalfhalfWxbaseScreenHeightSidebySide", halfW, baseScreen.Height),
                DeviceName = baseScreen.DeviceName,
                X = baseScreen.X,
                Y = baseScreen.Y,
                LocalX = 0,
                LocalY = 0,
                Width = halfW,
                Height = baseScreen.Height,
                IsPrimary = false
            };
            _targetOptions.Add(leftHalf);
            CmbTargetMode.Items.Add(leftHalf.Title);

            // 3. Add Dedicated App Window Projection Mode
            var appWindowOpt = new DisplayTargetOption
            {
                TargetType = StreamTargetType.AppWindow,
                TitleForCurrentLanguage = () => UiText.Get("StatusDedicatedAppWindowProjectionSelectspecificappwindowbelow"),
                DeviceName = "",
                X = 0,
                Y = 0,
                LocalX = 0,
                LocalY = 0,
                Width = 1280,
                Height = 720,
                IsPrimary = false
            };
            _targetOptions.Add(appWindowOpt);
            CmbTargetMode.Items.Add(appWindowOpt.Title);

            // Update UI status badges
            int physCount = rawMonitors.Count;
            if (physCount > 1)
            {
                SetLocalizedText(TxtMonitorsCount, "StatusphysCountDisplaysDetectedExtended2ndMonitorReady", physCount);
                BadgeMonitorsCount.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x33, 0x10, 0xB9, 0x81));
                TxtMonitorsCount.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x10, 0xB9, 0x81));
                NoticeSingleDisplay.Visibility = Visibility.Collapsed;
            }
            else
            {
                SetLocalizedText(TxtMonitorsCount, "Status1PhysicalDisplayExtendedmodesavailablebelow");
                BadgeMonitorsCount.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x33, 0xF5, 0x9E, 0x0B));
                TxtMonitorsCount.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF5, 0x9E, 0x0B));
                NoticeSingleDisplay.Visibility = Visibility.Visible;
            }

            if (_targetOptions.Count > 0)
            {
                // If secondary monitor exists, preselect it automatically!
                if (extendedIndexToSelect >= 0 && extendedIndexToSelect < _targetOptions.Count)
                {
                    CmbTargetMode.SelectedIndex = extendedIndexToSelect;
                }
                else
                {
                    CmbTargetMode.SelectedIndex = 0;
                }

                _selectedTarget = _targetOptions[CmbTargetMode.SelectedIndex];
                UpdateSelectedTargetInfo();
            }
        }

        private void CmbTargetMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = CmbTargetMode.SelectedIndex;
            if (idx >= 0 && idx < _targetOptions.Count)
            {
                _selectedTarget = _targetOptions[idx];
                PanelWindowSelector.Visibility = _selectedTarget.TargetType == StreamTargetType.AppWindow
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                UpdateSelectedTargetInfo();
            }
        }

        private void UpdateSelectedTargetInfo()
        {
            if (_selectedTarget != null && TxtSelectedTargetInfo != null)
            {
                string desc = _selectedTarget.TargetType switch
                {
                    StreamTargetType.FullDisplay => _selectedTarget.IsPrimary
                        ? UiText.Get("StatusStreamingPrimaryDisplay1selectedTargetWidthxselectedTargetHeightM", _selectedTarget.Width, _selectedTarget.Height)
                        : UiText.Get("StatusStreamingExtended2ndMonitorselectedTargetWidthxselectedTargetHeig", _selectedTarget.Width, _selectedTarget.Height, _selectedTarget.DeviceName),
                    StreamTargetType.SplitRightHalf => UiText.Get("StatusStreamingVirtualSplitWorkspaceRightHalfselectedTargetWidthxselect", _selectedTarget.Width, _selectedTarget.Height),
                    StreamTargetType.SplitLeftHalf => UiText.Get("StatusStreamingVirtualSplitWorkspaceLeftHalfselectedTargetWidthxselecte", _selectedTarget.Width, _selectedTarget.Height),
                    StreamTargetType.AppWindow => UiText.Get("StatusStreamingDedicatedAppWindow"),
                    _ => UiText.Get("StatusStreamingselectedTargetTitle", _selectedTarget.Title)
                };
                TxtSelectedTargetInfo.Text = desc;
            }
        }

        private void BtnRefreshMonitors_Click(object sender, RoutedEventArgs e)
        {
            RefreshDisplayTargets();
        }

        private void RefreshOpenWindows()
        {
            _openWindows.Clear();
            CmbWindowsList.Items.Clear();

            IntPtr shellWindow = Process.GetCurrentProcess().MainWindowHandle;

            EnumWindows((hWnd, lParam) =>
            {
                if (!IsWindowVisible(hWnd)) return true;

                int length = GetWindowTextLength(hWnd);
                if (length == 0) return true;

                var builder = new StringBuilder(length + 1);
                GetWindowText(hWnd, builder, builder.Capacity);
                string title = builder.ToString().Trim();

                if (!string.IsNullOrEmpty(title) &&
                    title != "Program Manager" &&
                    title != "Windows Input Experience" &&
                    !title.Contains("CastDrive"))
                {
                    if (GetWindowRect(hWnd, out RECT rect) && rect.Width > 100 && rect.Height > 100)
                    {
                        var item = new WindowItem { HWnd = hWnd, Title = title };
                        _openWindows.Add(item);
                        CmbWindowsList.Items.Add($"{item.Title} ({rect.Width}x{rect.Height})");
                    }
                }
                return true;
            }, IntPtr.Zero);

            if (CmbWindowsList.Items.Count > 0)
            {
                CmbWindowsList.SelectedIndex = 0;
            }
        }

        private void BtnRefreshWindows_Click(object sender, RoutedEventArgs e)
        {
            RefreshOpenWindows();
        }

        #endregion

        #region Network Display & Refresh

        private sealed record PcNetwork(string Id, string Name, IPAddress Address, IPAddress? Broadcast, int Priority)
        {
            public string Label => $"{Name} · {Address}";
        }

        private volatile PcNetwork? _pcNetwork;
        private string _pcNetworkPreference = "auto";
        private bool _populatingPcNetworks;
        private bool _pcNetworkServerRunning;

        private static bool IsCandidateAddress(IPAddress address)
        {
            if (address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address))
                return false;
            byte[] b = address.GetAddressBytes();
            return b[0] != 0 && b[0] < 224
                && !(b[0] == 169 && b[1] == 254)
                && !(b[0] == 198 && b[1] is 18 or 19);
        }

        private static IPAddress? GetSubnetBroadcast(IPAddress address, int prefixLength)
        {
            if (prefixLength <= 0 || prefixLength > 30) return null;
            var bytes = address.GetAddressBytes();
            for (int i = 0; i < 4; i++)
            {
                int bits = Math.Clamp(prefixLength - i * 8, 0, 8);
                bytes[i] |= (byte)(255 >> bits);
            }
            return new IPAddress(bytes);
        }

        private static List<PcNetwork> ListPcNetworks()
        {
            var networks = new List<PcNetwork>();
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up ||
                    nic.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                    continue;

                var name = $"{nic.Name} {nic.Description}";
                if (new[] { "Mihomo", "Meta Tunnel", "Clash", "Wintun", "WireGuard", "Tailscale" }
                    .Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase)))
                    continue;

                try
                {
                    var properties = nic.GetIPProperties();
                    bool gateway = properties.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork
                                                                        && !g.Address.Equals(IPAddress.Any));
                    bool virtualAdapter = new[] { "virtual", "vEthernet", "Hyper-V", "VMware", "VirtualBox" }
                        .Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase));
                    foreach (var unicast in properties.UnicastAddresses)
                    {
                        var ip = unicast.Address;
                        if (!IsCandidateAddress(ip)) continue;
                        bool tethered = !virtualAdapter && ip.ToString().StartsWith("192.168.42.", StringComparison.Ordinal);
                        int priority = tethered ? 0 : virtualAdapter ? 4 : gateway ? 1 : 2;
                        networks.Add(new PcNetwork($"{nic.Id}/{ip}", nic.Name, ip,
                            GetSubnetBroadcast(ip, unicast.PrefixLength), priority));
                    }
                }
                catch (NetworkInformationException) { }
            }
            return networks.OrderBy(n => n.Priority).ThenBy(n => n.Name, StringComparer.OrdinalIgnoreCase).ThenBy(n => n.Id).ToList();
        }

        private void RefreshPcNetworks()
        {
            var networks = ListPcNetworks();
            var manual = networks.FirstOrDefault(n => n.Id == _pcNetworkPreference);
            if (manual == null) _pcNetworkPreference = "auto";
            _pcNetwork = manual ?? networks.FirstOrDefault();
            _populatingPcNetworks = true;
            try
            {
                PcNetworkPicker.Items.Clear();
                var auto = new ComboBoxItem { Tag = "auto" };
                auto.SetResourceReference(ContentControl.ContentProperty, "UiPcNetworkAuto");
                PcNetworkPicker.Items.Add(auto);
                foreach (var n in networks)
                    PcNetworkPicker.Items.Add(new ComboBoxItem { Tag = n, Content = n.Label });
                PcNetworkPicker.SelectedIndex = manual == null ? 0 : networks.IndexOf(manual) + 1;
            }
            finally { _populatingPcNetworks = false; }
        }

        private void PcNetworkPicker_DropDownOpened(object sender, EventArgs e)
        {
            RefreshNetworkDisplay();
        }

        private void PcNetworkPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_populatingPcNetworks || PcNetworkPicker.SelectedItem is not ComboBoxItem item) return;
            var manual = item.Tag as PcNetwork;
            _pcNetworkPreference = manual?.Id ?? "auto";
            _pcNetwork = manual ?? ListPcNetworks().FirstOrDefault();
            RenderNetworkDisplay();
        }

        private string GetLocalIpAddress() => _pcNetwork?.Address.ToString() ?? "127.0.0.1";

        private void RefreshNetworkDisplay()
        {
            RefreshPcNetworks();
            RenderNetworkDisplay();
        }

        private void RenderNetworkDisplay()
        {
            string ip = GetLocalIpAddress();
            bool isUsb = ip.StartsWith("192.168.42.", StringComparison.Ordinal);
            SetLocalizedText(TxtHeaderNetwork, isUsb ? "StatusUSBTetheringActiveip" : "StatusWiFiip", ip);
            TxtWebUrlPreview.Text = $"http://{ip}:{DEFAULT_HTTP_PORT}";
            if (_pcNetwork == null)
                SetLocalizedText(TxtServerStatus, "UiPcNetworkUnavailable");
            else if (_pcNetworkServerRunning)
                SetLocalizedText(TxtServerStatus, "StatusSecondDisplayServerRunningonlocalIpDEFAULTTCPPORT", ip, DEFAULT_TCP_PORT);
            else
                SetLocalizedText(TxtServerStatus, "UiPcNetworkSelected", _pcNetwork.Name, ip);
        }

        private void BtnRefreshNet_Click(object sender, RoutedEventArgs e)
        {
            RefreshNetworkDisplay();
            RefreshDisplayTargets();
            RefreshOpenWindows();
        }

        #endregion

        #region Tab Navigation (Cockpit Style)

        private void ResetTabs()
        {
            TabBorderReceiver.Background = System.Windows.Media.Brushes.Transparent;
            TabBorderReceiver.BorderBrush = System.Windows.Media.Brushes.Transparent;
            TabBorderPcDisplay.Background = System.Windows.Media.Brushes.Transparent;
            TabBorderPcDisplay.BorderBrush = System.Windows.Media.Brushes.Transparent;
            TabBorderBrowser.Background = System.Windows.Media.Brushes.Transparent;
            TabBorderBrowser.BorderBrush = System.Windows.Media.Brushes.Transparent;
            TabBorderGuide.Background = System.Windows.Media.Brushes.Transparent;
            TabBorderGuide.BorderBrush = System.Windows.Media.Brushes.Transparent;

            ViewReceiver.Visibility = Visibility.Collapsed;
            ViewPcDisplay.Visibility = Visibility.Collapsed;
            ViewBrowser.Visibility = Visibility.Collapsed;
            ViewGuide.Visibility = Visibility.Collapsed;
        }

        private void SelectTab(Border tabBorder, FrameworkElement view)
        {
            ResetTabs();
            tabBorder.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0x26, 0x00, 0xF5, 0xD4));
            tabBorder.BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x00, 0xF5, 0xD4));
            view.Visibility = Visibility.Visible;
        }

        private void TabReceiver_Click(object sender, MouseButtonEventArgs e) => SelectTab(TabBorderReceiver, ViewReceiver);
        private void TabPcDisplay_Click(object sender, MouseButtonEventArgs e)
        {
            RefreshDisplayTargets();
            SelectTab(TabBorderPcDisplay, ViewPcDisplay);
        }
        private void TabBrowser_Click(object sender, MouseButtonEventArgs e) => SelectTab(TabBorderBrowser, ViewBrowser);
        private void TabGuide_Click(object sender, MouseButtonEventArgs e) => SelectTab(TabBorderGuide, ViewGuide);

        #endregion

        #region Phone Receiver Mode (Phone -> PC)

        private sealed record DiscoveredPhone(string Name, string Ip, long SeenAt);
        private readonly Dictionary<string, DiscoveredPhone> _discoveredPhones = new();
        private bool _settingPhoneIp;
        private bool _userPickedPhone;

        private void ForgetExpiredPhones()
        {
            long cutoff = Environment.TickCount64 - 10000; // Android advertises every 1.5 s.
            foreach (string key in _discoveredPhones.Where(pair => pair.Value.SeenAt < cutoff).Select(pair => pair.Key).ToArray())
                _discoveredPhones.Remove(key);
        }

        private void OnPhoneDiscovered(string name, string ip)
        {
            ForgetExpiredPhones();
            _discoveredPhones[ip] = new DiscoveredPhone(name, ip, Environment.TickCount64);
            if (_tcpClient != null || _userPickedPhone || _discoveredPhones.Count != 1) return;
            SetPhoneIp(ip, false);
            SetLocalizedText(TxtStatusBadge, "StatusDetectedsenderName", name);
            DotStatus.Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x00, 0xF5, 0xD4));
        }

        private void SetPhoneIp(string ip, bool userChoice)
        {
            _settingPhoneIp = true;
            TxtIpAddress.Text = ip;
            _settingPhoneIp = false;
            _userPickedPhone = userChoice;
        }

        private void TxtIpAddress_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_settingPhoneIp) _userPickedPhone = !string.IsNullOrWhiteSpace(TxtIpAddress.Text);
        }

        private void BtnPhonePicker_Click(object sender, RoutedEventArgs e)
        {
            var menu = BtnPhonePicker.ContextMenu;
            ForgetExpiredPhones();
            menu.Items.Clear();
            var rowStyle = (Style)menu.Resources["PhoneMenuRow"];
            foreach (var phone in _discoveredPhones.Values.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(p => p.Ip))
            {
                string label = phone.Name + "  ·  " + phone.Ip;
                var row = new StackPanel { Orientation = Orientation.Horizontal };
                row.Children.Add(new TextBlock
                {
                    Width = 22,
                    Text = phone.Ip == TxtIpAddress.Text.Trim() ? "✓" : "",
                    Foreground = (System.Windows.Media.Brush)FindResource("AutoCyanPrimary")
                });
                row.Children.Add(new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap, MaxWidth = 430 });
                var item = new MenuItem { Header = row, Style = rowStyle, ToolTip = label };
                System.Windows.Automation.AutomationProperties.SetName(item, label);
                item.Click += (_, _) =>
                {
                    if (_tcpClient != null) return;
                    SetPhoneIp(phone.Ip, true);
                    SetLocalizedText(TxtStatusBadge, "StatusDetectedsenderName", phone.Name);
                };
                menu.Items.Add(item);
            }
            if (menu.Items.Count == 0)
                menu.Items.Add(new MenuItem { Header = new TextBlock { Text = UiText.Get("UiNoPhonesDiscovered"), TextWrapping = TextWrapping.Wrap, MaxWidth = 430 }, Style = rowStyle, IsEnabled = false });
            menu.PlacementTarget = PhoneIpFrame;
            menu.IsOpen = true;
        }

        private void StartUdpDiscovery()
        {
            _discoveryCts = new CancellationTokenSource();
            var token = _discoveryCts.Token;

            Task.Run(async () =>
            {
                UdpClient? udpClient = null;
                try
                {
                    udpClient = new UdpClient();
                    udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                    udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, UDP_DISCOVERY_PORT));

                    while (!token.IsCancellationRequested)
                    {
                        var result = await udpClient.ReceiveAsync(token);
                        string payload = Encoding.UTF8.GetString(result.Buffer);

                        try
                        {
                            using var doc = JsonDocument.Parse(payload);
                            var root = doc.RootElement;
                            if (root.TryGetProperty("type", out var typeEl) &&
                                (typeEl.GetString() == "castdrive_beacon" || typeEl.GetString() == "automirror_beacon"))
                            {
                                string senderName = root.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? "Phone" : "Phone";
                                string ip = root.TryGetProperty("ip", out var ipProp) ? ipProp.GetString() ?? result.RemoteEndPoint.Address.ToString() : result.RemoteEndPoint.Address.ToString();

                                if (root.TryGetProperty("role", out var role) && role.GetString() != "sender") continue;
                                if (!IPAddress.TryParse(ip, out var parsed) || parsed.AddressFamily != AddressFamily.InterNetwork ||
                                    IPAddress.IsLoopback(parsed) || parsed.Equals(IPAddress.Any) || parsed.Equals(IPAddress.Broadcast)) continue;
                                string phoneIp = parsed.ToString();
                                Dispatcher.Invoke(() => OnPhoneDiscovered(senderName, phoneIp));
                            }
                        }
                        catch { }
                    }
                }
                catch { }
                finally
                {
                    udpClient?.Close();
                }
            }, token);
        }

        private async void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            string ip = TxtIpAddress.Text.Trim();
            if (_tcpClient != null) return;
            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show(UiText.Get("StatusPleaseenteryourphonesIPaddress"), "CastDrive", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnConnect.IsEnabled = false;
            BtnPhonePicker.IsEnabled = false;
            TxtIpAddress.IsReadOnly = true;
            BtnPhonePicker.ContextMenu.IsOpen = false;
            SetLocalizedText(BtnConnect, "StatusCONNECTING");

            try
            {
                _streamCts = new CancellationTokenSource();
                _tcpClient = new TcpClient
                {
                    NoDelay = true,
                    ReceiveBufferSize = 512 * 1024
                };

                await _tcpClient.ConnectAsync(ip, DEFAULT_TCP_PORT, _streamCts.Token);
                _networkStream = _tcpClient.GetStream();

                BtnConnect.Visibility = Visibility.Collapsed;
                BtnDisconnect.Visibility = Visibility.Visible;
                BtnConnect.IsEnabled = true;
                SetLocalizedText(BtnConnect, "StatusCONNECT");

                PlaceholderPanel.Visibility = Visibility.Collapsed;
                VideoContainer.Visibility = Visibility.Visible;
                StatsBadge.Visibility = Visibility.Visible;

                SetLocalizedText(TxtStatusBadge, "StatusStreamingip", ip);
                DotStatus.Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x00, 0xF5, 0xD4));

                _lastFpsTime = Stopwatch.GetTimestamp();
                _frameCount = 0;
                _byteCount = 0;
                _statsTimer.Start();

                _ = Task.Run(() => ReceiveFramesLoop(ip, _networkStream, _streamCts.Token));

                if (ChkAudio.IsChecked == true)
                {
                    StartAudio(ip);
                }
            }
            catch (Exception ex)
            {
                BtnConnect.IsEnabled = true;
                SetLocalizedText(BtnConnect, "StatusCONNECT");
                MessageBox.Show(UiText.Get("StatusCouldnotconnecttoipDEFAULTTCPPORTnnEnsuren1STARTTRANSMITTERisacti", ip, DEFAULT_TCP_PORT, ex.Message), UiText.Get("StatusConnectionFailed"), MessageBoxButton.OK, MessageBoxImage.Error);
                Disconnect();
            }
        }

        private void BtnDisconnect_Click(object sender, RoutedEventArgs e) => Disconnect();

        private void Disconnect()
        {
            _statsTimer.Stop();
            _streamCts?.Cancel();
            _streamCts = null;
            StopAudio();

            try { _networkStream?.Close(); } catch { }
            try { _tcpClient?.Close(); } catch { }
            _networkStream = null;
            _tcpClient = null;

            Dispatcher.Invoke(() =>
            {
                BtnConnect.Visibility = Visibility.Visible;
                BtnDisconnect.Visibility = Visibility.Collapsed;
                BtnConnect.IsEnabled = true;
                BtnPhonePicker.IsEnabled = true;
                TxtIpAddress.IsReadOnly = false;
                SetLocalizedText(BtnConnect, "StatusCONNECT");

                PlaceholderPanel.Visibility = Visibility.Visible;
                VideoContainer.Visibility = Visibility.Collapsed;
                StatsBadge.Visibility = Visibility.Collapsed;
                ScreenImage.Source = null;

                SetLocalizedText(TxtStatusBadge, "StatusReady");
                DotStatus.Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x10, 0xB9, 0x81));
            });
        }

        private void StopAll()
        {
            _discoveryCts?.Cancel();
            Disconnect();
        }

        private async Task ReceiveFramesLoop(string ip, NetworkStream stream, CancellationToken token)
        {
            byte[] lengthBuffer = new byte[4];
            long lastFrameTime = Stopwatch.GetTimestamp();

            try
            {
                while (!token.IsCancellationRequested && stream.CanRead)
                {
                    int bytesRead = await ReadExactAsync(stream, lengthBuffer, 0, 4, token);
                    if (bytesRead != 4) break;

                    int frameLength = (lengthBuffer[0] << 24) |
                                      (lengthBuffer[1] << 16) |
                                      (lengthBuffer[2] << 8) |
                                       lengthBuffer[3];

                    if (frameLength <= 0 || frameLength > 10 * 1024 * 1024) break;

                    byte[] frameBytes = new byte[frameLength];
                    bytesRead = await ReadExactAsync(stream, frameBytes, 0, frameLength, token);
                    if (bytesRead != frameLength) break;

                    Interlocked.Increment(ref _frameCount);
                    Interlocked.Add(ref _byteCount, frameLength + 4);

                    long now = Stopwatch.GetTimestamp();
                    double latencyMs = (now - lastFrameTime) * 1000.0 / Stopwatch.Frequency;
                    lastFrameTime = now;

                    try
                    {
                        var bitmap = new BitmapImage();
                        using (var ms = new MemoryStream(frameBytes))
                        {
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.StreamSource = ms;
                            bitmap.EndInit();
                        }
                        bitmap.Freeze();

                        _ = Dispatcher.InvokeAsync(() =>
                        {
                            ScreenImage.Source = bitmap;
                            SetLocalizedText(TxtResolution, "StatusResbitmapPixelWidthxbitmapPixelHeight", bitmap.PixelWidth, bitmap.PixelHeight);
                            SetLocalizedText(TxtLatency, "StatusLatencyintMathMax5latencyMsms", (int)Math.Max(5, latencyMs));
                        }, System.Windows.Threading.DispatcherPriority.Render);
                    }
                    catch { }
                }
            }
            catch { }
            finally
            {
                Dispatcher.Invoke(Disconnect);
            }
        }

        private static async Task<int> ReadExactAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken token)
        {
            int total = 0;
            while (total < count)
            {
                int read = await stream.ReadAsync(buffer.AsMemory(offset + total, count - total), token);
                if (read <= 0) return total;
                total += read;
            }
            return total;
        }

        private void StatsTimer_Tick(object? sender, EventArgs e)
        {
            long now = Stopwatch.GetTimestamp();
            double elapsedSec = (now - _lastFpsTime) / (double)Stopwatch.Frequency;
            if (elapsedSec <= 0) return;

            long currentFrames = Interlocked.Read(ref _frameCount);
            long currentBytes = Interlocked.Read(ref _byteCount);

            int fps = (int)((currentFrames - _lastFrameCount) / elapsedSec);
            long kbps = (long)(((currentBytes - _lastByteCount) * 8) / (elapsedSec * 1000));

            SetLocalizedText(TxtFps, "StatusFPSfps", fps);
            SetLocalizedText(TxtBitrate, "StatusBitratekbpskbps", kbps);

            _lastFrameCount = currentFrames;
            _lastByteCount = currentBytes;
            _lastFpsTime = now;
        }

        #endregion

        #region Audio Streaming (NAudio)

        private void ChkAudio_Changed(object sender, RoutedEventArgs e)
        {
            if (_tcpClient != null && _tcpClient.Connected)
            {
                if (ChkAudio.IsChecked == true) StartAudio(TxtIpAddress.Text.Trim());
                else StopAudio();
            }
        }

        private void StartAudio(string ip)
        {
            StopAudio();
            _audioCts = new CancellationTokenSource();
            var token = _audioCts.Token;

            Task.Run(async () =>
            {
                TcpClient? audioClient = null;
                try
                {
                    audioClient = new TcpClient { NoDelay = true };
                    await audioClient.ConnectAsync(ip, DEFAULT_HTTP_PORT, token);
                    var stream = audioClient.GetStream();

                    string request = $"GET /audio HTTP/1.1\r\nHost: {ip}:{DEFAULT_HTTP_PORT}\r\nConnection: close\r\n\r\n";
                    byte[] reqBytes = Encoding.ASCII.GetBytes(request);
                    await stream.WriteAsync(reqBytes, token);
                    await stream.FlushAsync(token);

                    int match = 0;
                    while (match < 4 && !token.IsCancellationRequested)
                    {
                        int b = stream.ReadByte();
                        if (b == -1) return;
                        if ((match == 0 || match == 2) && b == '\r') match++;
                        else if ((match == 1 || match == 3) && b == '\n') match++;
                        else match = (b == '\r') ? 1 : 0;
                    }

                    byte[] wavHeader = new byte[44];
                    await ReadExactAsync(stream, wavHeader, 0, 44, token);

                    var format = new WaveFormat(44100, 16, 2);
                    _waveProvider = new BufferedWaveProvider(format)
                    {
                        DiscardOnBufferOverflow = true,
                        BufferDuration = TimeSpan.FromSeconds(2)
                    };

                    _waveOut = new WaveOutEvent { DesiredLatency = 60 };
                    _waveOut.Init(_waveProvider);
                    _waveOut.Play();

                    byte[] buffer = new byte[4096];
                    while (!token.IsCancellationRequested && stream.CanRead)
                    {
                        int read = await stream.ReadAsync(buffer, token);
                        if (read <= 0) break;
                        _waveProvider.AddSamples(buffer, 0, read);
                    }
                }
                catch { }
                finally
                {
                    try { audioClient?.Close(); } catch { }
                    try { _waveOut?.Stop(); } catch { }
                    try { _waveOut?.Dispose(); } catch { }
                    _waveOut = null;
                    _waveProvider = null;
                }
            }, token);
        }

        private void StopAudio()
        {
            _audioCts?.Cancel();
            _audioCts = null;
            try { _waveOut?.Stop(); } catch { }
            try { _waveOut?.Dispose(); } catch { }
            _waveOut = null;
            _waveProvider = null;
        }

        #endregion

        #region Reverse Touch & Mouse Injection (Phone -> PC)

        private void ScreenImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _isMouseDown = true;
                SendNormalizedTouch("DOWN", e.GetPosition(ScreenImage));
            }
            else if (e.RightButton == MouseButtonState.Pressed)
            {
                SendKey("back");
            }
            else if (e.MiddleButton == MouseButtonState.Pressed)
            {
                SendKey("home");
            }
        }

        private void ScreenImage_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (_isMouseDown && e.LeftButton == MouseButtonState.Pressed)
            {
                SendNormalizedTouch("MOVE", e.GetPosition(ScreenImage));
            }
        }

        private void ScreenImage_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_isMouseDown)
            {
                _isMouseDown = false;
                SendNormalizedTouch("UP", e.GetPosition(ScreenImage));
            }
        }

        private void ScreenImage_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (_isMouseDown)
            {
                _isMouseDown = false;
                SendNormalizedTouch("UP", e.GetPosition(ScreenImage));
            }
        }

        private void SendNormalizedTouch(string action, System.Windows.Point mousePos)
        {
            if (_networkStream == null || !_networkStream.CanWrite || ScreenImage.Source is not BitmapSource bmp) return;

            double imgWidth = ScreenImage.ActualWidth;
            double imgHeight = ScreenImage.ActualHeight;
            if (imgWidth <= 0 || imgHeight <= 0) return;

            double normX = Math.Clamp(mousePos.X / imgWidth, 0.0, 1.0);
            double normY = Math.Clamp(mousePos.Y / imgHeight, 0.0, 1.0);

            double targetX = normX;
            double targetY = normY;

            switch (_currentRotationAngle % 360)
            {
                case 90:
                    targetX = normY;
                    targetY = 1.0 - normX;
                    break;
                case 180:
                    targetX = 1.0 - normX;
                    targetY = 1.0 - normY;
                    break;
                case 270:
                    targetX = 1.0 - normY;
                    targetY = normX;
                    break;
            }

            string command = string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOUCH {0} {1:0.0000} {2:0.0000}\n", action, targetX, targetY);
            SendSocketMessage(command);
        }

        private void SendKey(string key) => SendSocketMessage($"KEY {key}\n");

        private void SendSocketMessage(string message)
        {
            var stream = _networkStream;
            if (stream == null || !stream.CanWrite) return;

            Task.Run(async () =>
            {
                try
                {
                    byte[] bytes = Encoding.ASCII.GetBytes(message);
                    await stream.WriteAsync(bytes);
                    await stream.FlushAsync();
                }
                catch { }
            });
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => SendKey("back");
        private void BtnHome_Click(object sender, RoutedEventArgs e) => SendKey("home");
        private void BtnRecents_Click(object sender, RoutedEventArgs e) => SendKey("recents");

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Escape:
                    SendKey("back");
                    e.Handled = true;
                    break;
                case Key.H:
                    SendKey("home");
                    e.Handled = true;
                    break;
                case Key.R:
                    SendKey("recents");
                    e.Handled = true;
                    break;
                case Key.F11:
                    ToggleFullscreen();
                    e.Handled = true;
                    break;
            }
        }

        private void BtnRotate_Click(object sender, RoutedEventArgs e)
        {
            _currentRotationAngle = (_currentRotationAngle + 90) % 360;
            ScreenRotateTransform.Angle = _currentRotationAngle;
            SetLocalizedText(BtnRotate, "StatusRotatecurrentRotationAngle", _currentRotationAngle);
        }

        private void BtnAspect_Click(object sender, RoutedEventArgs e)
        {
            _isFillMode = !_isFillMode;
            VideoViewbox.Stretch = _isFillMode ? System.Windows.Media.Stretch.Fill : System.Windows.Media.Stretch.Uniform;
            SetLocalizedText(BtnAspect, _isFillMode ? "StatusAspectFill" : "StatusAspectFit");
        }

        private void BtnFullscreen_Click(object sender, RoutedEventArgs e) => ToggleFullscreen();

        private void ToggleFullscreen()
        {
            _isFullscreen = !_isFullscreen;
            if (_isFullscreen)
            {
                _previousStyle = WindowStyle;
                _previousState = WindowState;
                WindowStyle = WindowStyle.None;
                WindowState = WindowState.Maximized;
                SetLocalizedText(BtnFullscreen, "StatusExitFullscreen");
            }
            else
            {
                WindowStyle = _previousStyle;
                WindowState = _previousState;
                SetLocalizedText(BtnFullscreen, "StatusFullscreen");
            }
        }

        #endregion

        #region PC Display Server (Spacedesk Mode: PC -> Phone)

        private void BtnStartServer_Click(object sender, RoutedEventArgs e)
        {
            StartPcDisplayServer();
        }

        private void BtnStopServer_Click(object sender, RoutedEventArgs e)
        {
            StopPcDisplayServer();
        }

        private void StartPcDisplayServer()
        {
            StopPcDisplayServer();
            RefreshDisplayTargets();

            _serverCts = new CancellationTokenSource();
            var token = _serverCts.Token;
            RefreshNetworkDisplay();

            try
            {
                _serverTcpListener = new TcpListener(IPAddress.Any, DEFAULT_TCP_PORT);
                _serverTcpListener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _serverTcpListener.Start(20);

                _serverHttpListener = new TcpListener(IPAddress.Any, DEFAULT_HTTP_PORT);
                _serverHttpListener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _serverHttpListener.Start(20);

                BtnStartServer.Visibility = Visibility.Collapsed;
                BtnStopServer.Visibility = Visibility.Visible;
                _pcNetworkServerRunning = true;
                TxtServerStats.Visibility = Visibility.Visible;
                RenderNetworkDisplay();
                SetLocalizedText(TxtStatusBadge, "StatusServerActive");
                DotStatus.Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x00, 0xF5, 0xD4));

                // 1. Accept TCP clients (Android CastDrive app)
                Task.Run(() => AcceptTcpClientsLoop(_serverTcpListener, token), token);

                // 2. Accept HTTP MJPEG clients (Web Browser)
                Task.Run(() => AcceptHttpClientsLoop(_serverHttpListener, token), token);

                // 3. UDP Beacon Broadcast (every 1.5s) so Phone detects this PC automatically!
                Task.Run(() => BroadcastServerBeaconsLoop(token), token);

                // 4. Ultra-low latency uncropped screen capture loop
                int fps = CmbQuality.SelectedIndex == 0 ? 60 : (CmbQuality.SelectedIndex == 1 ? 30 : 25);
                int quality = CmbQuality.SelectedIndex == 2 ? 88 : 75;
                Task.Run(() => ScreenCaptureLoop(fps, quality, token), token);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UiText.Get("StatusFailedtostartPCDisplayServerexMessage", ex.Message), UiText.Get("StatusServerError"), MessageBoxButton.OK, MessageBoxImage.Error);
                StopPcDisplayServer();
            }
        }

        private void StopPcDisplayServer()
        {
            _serverCts?.Cancel();
            _serverCts = null;

            try { _serverTcpListener?.Stop(); } catch { }
            try { _serverHttpListener?.Stop(); } catch { }
            _serverTcpListener = null;
            _serverHttpListener = null;

            foreach (var kv in _serverClients)
            {
                try { kv.Value.Close(); } catch { }
                try { kv.Key.Close(); } catch { }
            }
            _serverClients.Clear();

            foreach (var kv in _serverHttpClients)
            {
                try { kv.Value.Close(); } catch { }
                try { kv.Key.Close(); } catch { }
            }
            _serverHttpClients.Clear();

            Dispatcher.Invoke(() =>
            {
                BtnStartServer.Visibility = Visibility.Visible;
                BtnStopServer.Visibility = Visibility.Collapsed;
                _pcNetworkServerRunning = false;
                TxtServerStats.Visibility = Visibility.Collapsed;
                RenderNetworkDisplay();
                SetLocalizedText(TxtStatusBadge, "StatusReady");
                DotStatus.Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x10, 0xB9, 0x81));
            });
        }

        private async Task AcceptTcpClientsLoop(TcpListener listener, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var client = await listener.AcceptTcpClientAsync(token);
                    client.NoDelay = true;
                    var stream = client.GetStream();
                    _serverClients[client] = stream;

                    // Listen for touch & keys sent from phone
                    _ = Task.Run(() => HandlePhoneTouchInput(client, stream, token), token);
                }
                catch { break; }
            }
        }

        private async Task AcceptHttpClientsLoop(TcpListener listener, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var client = await listener.AcceptTcpClientAsync(token);
                    client.NoDelay = true;
                    var stream = client.GetStream();

                    var reader = new StreamReader(stream, Encoding.ASCII);
                    string? line = await reader.ReadLineAsync(token);
                    // Legacy Android clients ask for audio even on the video-only PC display.
                    // Never send MJPEG bytes to their PCM audio player.
                    var request = line?.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                    if (request is { Length: 3 } && request[0] == "GET"
                        && request[1].Split('?', 2)[0].Equals("/audio", StringComparison.OrdinalIgnoreCase))
                    {
                        using (client)
                        {
                            var empty = Encoding.ASCII.GetBytes("HTTP/1.1 204 No Content\r\nConnection: close\r\n\r\n");
                            await stream.WriteAsync(empty, token);
                        }
                        continue;
                    }
                    if (line != null && line.StartsWith("GET"))
                    {
                        string header = "HTTP/1.1 200 OK\r\n" +
                                        "Content-Type: multipart/x-mixed-replace; boundary=automirror_frame\r\n" +
                                        "Access-Control-Allow-Origin: *\r\n" +
                                        "Connection: close\r\n\r\n";
                        byte[] hdrBytes = Encoding.ASCII.GetBytes(header);
                        await stream.WriteAsync(hdrBytes, token);
                        await stream.FlushAsync(token);
                        _serverHttpClients[client] = stream;
                    }
                    else
                    {
                        client.Close();
                    }
                }
                catch { break; }
            }
        }

        private async Task HandlePhoneTouchInput(TcpClient client, NetworkStream stream, CancellationToken token)
        {
            var reader = new StreamReader(stream, Encoding.ASCII);
            try
            {
                while (!token.IsCancellationRequested && client.Connected)
                {
                    string? line = await reader.ReadLineAsync(token);
                    if (line == null) break;

                    string[] parts = line.Trim().Split(' ');
                    if (parts.Length >= 4 && parts[0] == "TOUCH")
                    {
                        string action = parts[1].ToUpperInvariant();
                        if (float.TryParse(parts[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float xNorm) &&
                            float.TryParse(parts[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float yNorm))
                        {
                            InjectMouseInput(action, xNorm, yNorm);
                        }
                    }
                    else if (parts.Length >= 2 && parts[0] == "SCROLL")
                    {
                        if (float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float deltaY))
                        {
                            // In Windows, wheel delta is 120 units per notch. Negative scroll delta -> scroll down
                            int wheelDelta = (int)(-deltaY * 120);
                            mouse_event(MOUSEEVENTF_WHEEL, 0, 0, (uint)wheelDelta, 0);
                        }
                    }
                    else if (parts.Length >= 2 && parts[0] == "KEY")
                    {
                        string key = parts[1].ToLowerInvariant();
                        if (key == "back")
                        {
                            keybd_event(VK_ESCAPE, 0, 0, 0);
                            keybd_event(VK_ESCAPE, 0, 2, 0);
                        }
                    }
                }
            }
            catch { }
            finally
            {
                _serverClients.TryRemove(client, out _);
                try { client.Close(); } catch { }
            }
        }

        private void InjectMouseInput(string action, float xNorm, float yNorm)
        {
            var target = _selectedTarget ?? _targetOptions.FirstOrDefault();
            if (target == null) return;

            int targetX = 0;
            int targetY = 0;

            if (target.TargetType == StreamTargetType.AppWindow)
            {
                int windowIdx = -1;
                Dispatcher.Invoke(() => windowIdx = CmbWindowsList.SelectedIndex);
                if (windowIdx >= 0 && windowIdx < _openWindows.Count)
                {
                    var win = _openWindows[windowIdx];
                    if (GetWindowRect(win.HWnd, out RECT r) && r.Width > 0 && r.Height > 0)
                    {
                        targetX = r.Left + (int)(xNorm * r.Width);
                        targetY = r.Top + (int)(yNorm * r.Height);
                    }
                }
            }
            else
            {
                targetX = target.X + (int)(xNorm * target.Width);
                targetY = target.Y + (int)(yNorm * target.Height);
            }

            SetCursorPos(targetX, targetY);

            switch (action)
            {
                case "DOWN":
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                    break;
                case "UP":
                    mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    break;
                case "RIGHTDOWN":
                    mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
                    break;
                case "RIGHTUP":
                    mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
                    break;
                case "RIGHT_CLICK":
                    mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
                    mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
                    break;
                case "MOVE":
                case "HOVER":
                    // SetCursorPos above updates the Windows cursor position cleanly
                    break;
            }
        }

        private async Task BroadcastServerBeaconsLoop(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var network = _pcNetwork;
                    if (network?.Broadcast is IPAddress destination)
                    {
                        try
                        {
                            using var udp = new UdpClient(new IPEndPoint(network.Address, 0));
                            udp.EnableBroadcast = true;
                            var data = JsonSerializer.SerializeToUtf8Bytes(new
                            {
                                type = "castdrive_beacon",
                                role = "pc_display_server",
                                name = $"{Environment.MachineName} (PC Display)",
                                ip = network.Address.ToString(),
                                port = DEFAULT_TCP_PORT,
                                tcpPort = DEFAULT_TCP_PORT,
                                webPort = DEFAULT_HTTP_PORT,
                                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                            });
                            await udp.SendAsync(data, data.Length, new IPEndPoint(destination, UDP_DISCOVERY_PORT));
                        }
                        catch (SocketException) { }
                    }
                    await Task.Delay(1500, token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        }

        private async Task ScreenCaptureLoop(int targetFps, int jpegQuality, CancellationToken token)
        {
            var encoder = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
            if (encoder == null) return;

            var encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)jpegQuality);

            int intervalMs = Math.Max(10, 1000 / targetFps);

            while (!token.IsCancellationRequested)
            {
                long start = Stopwatch.GetTimestamp();

                if (!_serverClients.IsEmpty || !_serverHttpClients.IsEmpty)
                {
                    try
                    {
                        var target = _selectedTarget ?? _targetOptions.FirstOrDefault();
                        if (target != null)
                        {
                            Bitmap? bmp = null;
                            int captureW = 1920;
                            int captureH = 1080;

                            if (target.TargetType == StreamTargetType.AppWindow)
                            {
                                int windowIdx = -1;
                                Dispatcher.Invoke(() => windowIdx = CmbWindowsList.SelectedIndex);
                                if (windowIdx >= 0 && windowIdx < _openWindows.Count)
                                {
                                    var win = _openWindows[windowIdx];
                                    if (GetWindowRect(win.HWnd, out RECT r) && r.Width > 0 && r.Height > 0)
                                    {
                                        captureW = r.Width;
                                        captureH = r.Height;
                                        bmp = new Bitmap(captureW, captureH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                                        using var g = Graphics.FromImage(bmp);
                                        IntPtr hdcDest = g.GetHdc();
                                        IntPtr hdcScreen = GetDC(IntPtr.Zero);
                                        BitBlt(hdcDest, 0, 0, captureW, captureH, hdcScreen, r.Left, r.Top, SRCCOPY);
                                        ReleaseDC(IntPtr.Zero, hdcScreen);

                                        // Draw visible mouse cursor aligned with captured window
                                        DrawCursorOntoHdc(hdcDest, r.Left, r.Top, captureW, captureH);
                                        g.ReleaseHdc(hdcDest);
                                    }
                                }
                            }
                            else
                            {
                                captureW = Math.Max(100, target.Width);
                                captureH = Math.Max(100, target.Height);
                                bmp = new Bitmap(captureW, captureH, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                                using var g = Graphics.FromImage(bmp);
                                IntPtr hdcDest = g.GetHdc();
                                IntPtr hdcSrc = IntPtr.Zero;
                                bool isDeviceDc = false;

                                if (!string.IsNullOrEmpty(target.DeviceName))
                                {
                                    hdcSrc = CreateDC(null, target.DeviceName, null, IntPtr.Zero);
                                    if (hdcSrc != IntPtr.Zero) isDeviceDc = true;
                                }

                                if (hdcSrc == IntPtr.Zero)
                                {
                                    hdcSrc = GetDC(IntPtr.Zero);
                                }

                                int srcX = isDeviceDc ? target.LocalX : target.X;
                                int srcY = isDeviceDc ? target.LocalY : target.Y;

                                bool bltOk = BitBlt(hdcDest, 0, 0, captureW, captureH, hdcSrc, srcX, srcY, SRCCOPY);

                                if (isDeviceDc)
                                {
                                    DeleteDC(hdcSrc);
                                }
                                else
                                {
                                    ReleaseDC(IntPtr.Zero, hdcSrc);
                                }

                                if (bltOk)
                                {
                                    // Draw visible mouse cursor aligned with physical monitor coordinates
                                    DrawCursorOntoHdc(hdcDest, target.X, target.Y, captureW, captureH);
                                    g.ReleaseHdc(hdcDest);
                                }
                                else
                                {
                                    g.ReleaseHdc(hdcDest);
                                    try
                                    {
                                        g.CopyFromScreen(target.X, target.Y, 0, 0, new System.Drawing.Size(captureW, captureH), CopyPixelOperation.SourceCopy);
                                        DrawCursorOntoBitmap(g, target.X, target.Y, captureW, captureH);
                                    }
                                    catch { }
                                }
                            }

                            if (bmp != null)
                            {
                                using (bmp)
                                {
                                    using var ms = new MemoryStream();
                                    bmp.Save(ms, encoder, encoderParams);
                                    byte[] jpegBytes = ms.ToArray();

                                    // Send to TCP clients (4-byte length prefix + JPEG)
                                    byte[] lengthBuffer = new byte[4];
                                    lengthBuffer[0] = (byte)(jpegBytes.Length >> 24);
                                    lengthBuffer[1] = (byte)(jpegBytes.Length >> 16);
                                    lengthBuffer[2] = (byte)(jpegBytes.Length >> 8);
                                    lengthBuffer[3] = (byte)(jpegBytes.Length);

                                    foreach (var kv in _serverClients)
                                    {
                                        try
                                        {
                                            await kv.Value.WriteAsync(lengthBuffer, token);
                                            await kv.Value.WriteAsync(jpegBytes, token);
                                            await kv.Value.FlushAsync(token);
                                        }
                                        catch
                                        {
                                            _serverClients.TryRemove(kv.Key, out _);
                                        }
                                    }

                                    // Send to HTTP MJPEG clients
                                    if (!_serverHttpClients.IsEmpty)
                                    {
                                        string partHdr = $"--automirror_frame\r\nContent-Type: image/jpeg\r\nContent-Length: {jpegBytes.Length}\r\n\r\n";
                                        byte[] partHdrBytes = Encoding.ASCII.GetBytes(partHdr);
                                        byte[] endBytes = Encoding.ASCII.GetBytes("\r\n");

                                        foreach (var kv in _serverHttpClients)
                                        {
                                            try
                                            {
                                                await kv.Value.WriteAsync(partHdrBytes, token);
                                                await kv.Value.WriteAsync(jpegBytes, token);
                                                await kv.Value.WriteAsync(endBytes, token);
                                                await kv.Value.FlushAsync(token);
                                            }
                                            catch
                                            {
                                                _serverHttpClients.TryRemove(kv.Key, out _);
                                            }
                                        }
                                    }

                                    Interlocked.Increment(ref _serverFramesSent);

                                    if (_serverFramesSent % 15 == 0)
                                    {
                                        Dispatcher.Invoke(() =>
                                        {
                                            string shortTitle = target.Title.Split('[')[0].Trim();
                                            SetLocalizedText(TxtServerStats, "StatusStreamingcaptureWxcaptureHshortTitleConnectedserverClientsCountph", captureW, captureH, shortTitle, _serverClients.Count);
                                        });
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }

                long elapsedMs = (Stopwatch.GetTimestamp() - start) * 1000 / Stopwatch.Frequency;
                int sleepMs = (int)Math.Max(1, intervalMs - elapsedMs);
                await Task.Delay(sleepMs, token);
            }
        }

        private void BtnSetupIddCx_Click(object sender, RoutedEventArgs e)
        {
            var msg = UiText.Get("StatusTouseyourphoneasagenuineextendedsecondarymonitorkbdWinkbdkbdPkbdE") +
                      UiText.Get("Status1WindowsneedsanIndirectDisplayDriverIddCxtocreateavirtual2ndscree") +
                      UiText.Get("Status2Therecommended100opensourcetoolisVirtualDisplayDriverbyVirtualDr") +
                      UiText.Get("StatusWouldyouliketoopentheofficialopensourceGitHubreleasepagetodownloa");

            var res = MessageBox.Show(msg, UiText.Get("StatusMicrosoftIddCxVirtualDisplayDriver"), MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "https://github.com/VirtualDrivers/Virtual-Display-Driver/releases",
                        UseShellExecute = true
                    });
                }
                catch { }
            }
        }

        private void BtnDisplaySettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "ms-settings:display",
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private void BtnWinP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "DisplaySwitch.exe",
                    Arguments = "/extend",
                    UseShellExecute = true
                });
            }
            catch
            {
                try
                {
                    Process.Start(new ProcessStartInfo("DisplaySwitch.exe") { UseShellExecute = true });
                }
                catch { }
            }
        }

        private void BtnOpenBrowser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ip = GetLocalIpAddress();
                Process.Start(new ProcessStartInfo($"http://{ip}:{DEFAULT_HTTP_PORT}") { UseShellExecute = true });
            }
            catch { }
        }

        #endregion
    }
}