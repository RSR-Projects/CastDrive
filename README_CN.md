# 安卓与 Windows 中文构建说明

首先感谢 RSR-Projects 开源 CastDrive。本分支是非官方简体中文维护版，保留 MIT 许可和投屏协议。

安卓版本为 2.0.0-CN.2 独立共存版，与官方版本签名及包名不同，权限需重新授权。
同机切换版本前请强行停止另一版，避免端口占用。

安卓构建需要 JDK 21 和项目指定的 Android SDK。可使用 scripts/Build-CN.ps1，
通过 -SdkRoot、-JavaHome、-KeyStore 指定自己的环境，使用环境变量 STORE_PASSWORD、KEY_PASSWORD 传入密码。
签名私钥、密码与 local.properties 不随源码发布；请自行创建并备份自己的签名密钥。

Windows 构建需要 .NET 8 SDK 和 Windows，使用首页的自包含发布命令；必须保留全部输出文件。
ICO 和 PNG 来自上游安卓矢量图标，ICO 含 16 至 256 像素多种尺寸。

使用设备和验证范围见首页。本仓库由 pig8jchai 借助 OpenAI Codex 辅助维护。
