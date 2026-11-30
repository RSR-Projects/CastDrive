package com.example

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config

@RunWith(RobolectricTestRunner::class)
@Config(sdk = [24, 34], application = com.example.i18n.CastDriveApplication::class)
class LocalizationTest {
    @Test @Config(qualifiers = "zh-rCN")
    fun simplifiedChinese() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        assertEquals("com.aistudio.automirror.cxkmv.cn", context.packageName)
        val component = android.content.ComponentName(context, com.example.service.AutoMirrorAccessibilityService::class.java)
        val service = context.packageManager.getServiceInfo(component, 0)
        assertEquals("com.example.service.AutoMirrorAccessibilityService", service.name)
        assertEquals("android.permission.BIND_ACCESSIBILITY_SERVICE", service.permission)
        assertEquals("CastDrive 中文版", context.getString(R.string.app_name))
        assertEquals("开始投屏", context.getString(R.string.cn_372))
        assertEquals("适应（保持比例）", com.example.model.ScaleMode.FIT.label)
        assertEquals("USB 网络共享", com.example.model.ConnectionType.USB_TETHERING.title)
        assertEquals("已连接 2 台接收端", context.getString(R.string.cn_369, 2))
    }
    @Test @Config(qualifiers = "en")
    fun englishFallback() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        assertEquals("com.aistudio.automirror.cxkmv.cn", context.packageName)
        val component = android.content.ComponentName(context, com.example.service.AutoMirrorAccessibilityService::class.java)
        val service = context.packageManager.getServiceInfo(component, 0)
        assertEquals("com.example.service.AutoMirrorAccessibilityService", service.name)
        assertEquals("android.permission.BIND_ACCESSIBILITY_SERVICE", service.permission)
        assertEquals("Start Mirroring", context.getString(R.string.cn_372))
        assertEquals("Fit (Maintain Aspect)", com.example.model.ScaleMode.FIT.label)
        assertEquals("2 Stereo Connected", context.getString(R.string.cn_369, 2))
    }
}
