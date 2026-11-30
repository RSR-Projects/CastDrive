# Windows EXE 启动问题说明 / Windows EXE startup report

## 中文说明

首先感谢 RSR-Projects 开源 CastDrive。本说明记录维护者在自己 Windows 11 电脑上遇到的官方 v2.0.0 EXE 启动问题，以及已验证的解决方法。

### 已向原作者汇报

- [官方问题 #1：Windows EXE 无界面退出与便携目录构建解决方法](https://github.com/RSR-Projects/CastDrive/issues/1)
- [官方草稿 PR #2：安卓与 Windows 简体中文维护源码](https://github.com/RSR-Projects/CastDrive/pull/2)
- [本仓库已发布的完整 Windows 中文便携包](https://github.com/pig8jchai/CastDrive/releases/download/v2.0.0-CN.2/CastDrive-Windows-x64-zh-CN.zip)

### 问题现象与环境

官方发布的 `CastDrivePC.exe` 在维护者的 Windows 11 中文专业版 x64（构建 26300）双击后没有界面，进程退出。该电脑已经安装 Microsoft.WindowsDesktop.App 8.0.34，不能简单将故障归结为电脑没有安装 .NET。

官方文件大小为 154,135,763 字节，SHA-256 为：

```text
848795E4EAF1E2F9CF1348D55F6BBE90712E4B8C4EA55DBA57B58B4D954CC492
```

Windows 应用日志显示，官方包运行于 .NET 8.0.32，在 WPF 创建窗口的 `SetWindowLongPtrWndProc / HwndSubclass` 调用中发生 `System.DllNotFoundException`。

### 已验证的解决方法

使用 .NET SDK 8.0.428 从源码重新构建，并采用自带运行时的完整目录发布：

```powershell
dotnet publish desktop-client/CastDrivePC.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishTrimmed=false -o CastDrive-Windows-x64-Portable
```

重新构建的普通目录版与自包含目录版均已在同一台电脑上打开窗口。本仓库提供的 Windows 中文 ZIP 已包含 EXE、配套 DLL 和 .NET 运行时，无需另外安装 .NET。

**下载完整 ZIP，完整解压，再运行目录中的 `CastDrivePC.exe`。移动软件时也必须复制整个目录，不能只复制 EXE。**

### 两种“不能运行”需要区分

| 情况 | 已确认的结论 |
| --- | --- |
| 官方 v2.0.0 大体积 EXE 在维护者电脑上无界面退出 | 已复现 WPF DLL 加载异常；具体缺失哪个 DLL、是否由打包形式或运行时版本单独引起，尚未完全确认。 |
| 从本仓库便携包中仅复制小体积 EXE 到其他目录后无法启动 | 确定遗漏配套 DLL 与运行时文件；复制完整目录后已正常启动。 |

因此，不能把官方问题写成“所有电脑都必须另装环境”或“已确定官方漏了某个 DLL”。当前已确认的是官方发布包在维护者设备上存在启动异常，完整自包含目录构建可以解决该设备上的启动问题。本次重建同时改变运行时版本和打包形式，两者尚未分别隔离验证；核心投屏协议未重构。

### 后续实测补充（2026-11-30）

维护者随后反馈：Windows 11 中文专业版与荣耀 400 Pro（MagicOS 11.0、Android 17）互联互通，以及通过电脑屏幕反向操作手机屏幕，均已在其设备环境中通过。音频、USB、车机与 Android Auto 等项目未在这次反馈中确认。

下面英文部分为官方 Issue #1 的已提交正文原文快照，按本说明同步时的内容保留。其末尾“未验证手机投屏”的表述对应最初启动排查阶段；上面的后续实测补充及 PR #2 已说明后来新增的结果。

---

## English — report submitted to the original author

Original issue: [v2.0.0 Windows EXE exits without UI on Windows 11 (WPF DllNotFoundException); portable directory rebuild works](https://github.com/RSR-Projects/CastDrive/issues/1)

The following is the submitted issue body, reproduced verbatim as a snapshot. The Chinese follow-up above and PR #2 record later maintainer-reported Windows/phone connectivity and reverse-control validation; the original issue describes the earlier startup investigation.

## Summary
The official v2.0.0 Windows release asset `CastDrivePC.exe` exits without showing a window on Windows 11. A rebuild of `desktop-client` using a self-contained directory deployment starts successfully on the same machine.

## Environment and reproduction
- Windows 11 Pro x64, build 26300
- Official asset: https://github.com/RSR-Projects/CastDrive/releases/download/v2.0.0/CastDrivePC.exe
- Downloaded asset size: 154,135,763 bytes
- SHA256: `848795E4EAF1E2F9CF1348D55F6BBE90712E4B8C4EA55DBA57B58B4D954CC492`
- Microsoft.WindowsDesktop.App 8.0.34 is already installed locally.

Download the official EXE and double-click it. Expected: the WPF main window opens. Actual: no window appears and the process exits.

## Windows Application event log
The downloaded asset was renamed locally for diagnosis. Relevant exception (local paths omitted):

```text
CoreCLR Version: 8.0.3226.50405
.NET Version: 8.0.32
Description: The process was terminated due to an unhandled exception.
Exception Info: System.DllNotFoundException: Dll was not found.
   at MS.Internal.WindowsBase.NativeMethodsSetLastError.SetWindowLongPtrWndProc(HandleRef hWnd, Int32 nIndex, WndProc dwNewLong)
   at MS.Win32.UnsafeNativeMethods.CriticalSetWindowLong(HandleRef hWnd, Int32 nIndex, WndProc dwNewLong)
   at MS.Win32.HwndSubclass.HookWindowProc(IntPtr hwnd, WndProc newWndProc, IntPtr oldWndProc)
   at MS.Win32.HwndSubclass.SubclassWndProc(IntPtr hwnd, Int32 msg, IntPtr wParam, IntPtr lParam)
```

## Verified workaround
Using .NET SDK 8.0.428 on Windows, rebuild the desktop-client source (checkout `453d4d90b8b435a76e1bc51856de9c8073a8d8b7`):

```powershell
dotnet publish desktop-client/CastDrivePC.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishTrimmed=false -o CastDrive-Windows-x64-Portable
```

Distribute the **entire publish directory as a ZIP**, not just its EXE. Extract the complete ZIP before running `CastDrivePC.exe`; preserve all adjacent DLLs, runtime files and subdirectories.

Both a framework-dependent baseline build and this self-contained directory build displayed the main window on the same machine. The startup workaround was verified before any later local UI translation/icon changes. No changes to the core streaming protocol were needed. The complete portable directory also starts after copying it to a different location. Copying only the small EXE from a directory deployment fails because it omits its dependencies; that is a separate case from the original official release failure.

## Suggested release improvement and limits
Please consider providing a self-contained portable ZIP alongside the single-file EXE and documenting the difference between a single-file bundle and a directory-deployed apphost.

This is a verified workaround, not a confirmed identification of the exact upstream root cause: the exception does not name the missing DLL, and the rebuild changes both runtime version and deployment format. Those factors have not been isolated individually. Phone video/audio/reverse-control behavior was not validated as part of the startup investigation.
