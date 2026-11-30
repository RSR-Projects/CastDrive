package com.example.model

enum class AppRole {
    SENDER,    // Phone broadcasting screen
    RECEIVER,  // Car stereo receiving screen
    WEB_GUIDE, // Instructions for car stereo browser
    PC_DISPLAY,// Use phone as second display for PC (spacedesk style)
    GUIDE      // Setup & troubleshooting guide
}

enum class ConnectionType(private val titleRes: Int, private val badgeRes: Int) {
    USB_TETHERING(com.example.R.string.cn_21, com.example.R.string.cn_22),
    WIFI_HOTSPOT(com.example.R.string.cn_23, com.example.R.string.cn_24),
    LOCAL_WIFI(com.example.R.string.cn_25, com.example.R.string.cn_26),
    UNKNOWN(com.example.R.string.cn_27, com.example.R.string.cn_28);
    val title: String get() = com.example.i18n.CnStrings.get(titleRes)
    val badge: String get() = com.example.i18n.CnStrings.get(badgeRes)
}

enum class QualityPreset(
    private val labelRes: Int,
    private val descriptionRes: Int,
    val targetWidth: Int,
    val targetHeight: Int,
    val frameRate: Int,
    val jpegQuality: Int
) {
    ULTRA_FAST(com.example.R.string.cn_29, com.example.R.string.cn_30, 960, 540, 60, 65),
    BALANCED(com.example.R.string.cn_31, com.example.R.string.cn_32, 1280, 720, 30, 75),
    HIGH_RES(com.example.R.string.cn_33, com.example.R.string.cn_34, 1920, 1080, 30, 85);
    val label: String get() = com.example.i18n.CnStrings.get(labelRes)
    val description: String get() = com.example.i18n.CnStrings.get(descriptionRes)
}

enum class ScaleMode(private val labelRes: Int) {
    FIT(com.example.R.string.cn_35),
    FILL(com.example.R.string.cn_36),
    ORIGINAL(com.example.R.string.cn_37);
    val label: String get() = com.example.i18n.CnStrings.get(labelRes)
}

data class StreamStats(
    val fps: Int = 0,
    val bitrateKbps: Long = 0L,
    val latencyMs: Long = 0L,
    val frameCount: Long = 0L,
    val clientCount: Int = 0,
    val resolution: String = "0x0"
)

data class DiscoveredDevice(
    val name: String,
    val ip: String,
    val port: Int = 8088,
    val webPort: Int = 8080,
    val connectionType: ConnectionType = ConnectionType.UNKNOWN,
    val role: String = "sender",
    val lastSeenMs: Long = System.currentTimeMillis()
)

data class NetworkInfo(
    val ipAddress: String,
    val interfaceName: String,
    val connectionType: ConnectionType,
    val isUsbTethering: Boolean,
    val isHotspot: Boolean
)
