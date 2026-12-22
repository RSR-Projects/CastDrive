package com.example

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import com.example.i18n.AppLanguage
import com.example.i18n.CnStrings
import java.util.Locale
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
        assertEquals("CastDrive", context.getString(R.string.app_name))
        assertEquals("开始投屏", AppLanguage.localized(context).getString(R.string.cn_372))
        assertEquals("适应（保持比例）", com.example.model.ScaleMode.FIT.label)
        assertEquals("USB 网络共享", com.example.model.ConnectionType.USB_TETHERING.title)
        assertEquals("已连接 2 台接收端", context.getString(R.string.cn_369, 2))
    }
    @Test @Config(qualifiers = "fr-rFR")
    fun englishFallback() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        assertEquals("Start Mirroring", AppLanguage.localized(context).getString(R.string.cn_372))
        assertEquals("Fit (Maintain Aspect)", com.example.model.ScaleMode.FIT.label)
        assertEquals("2 Stereo Connected", context.getString(R.string.cn_369, 2))
    }
    @Test @Config(qualifiers = "zh-rTW")
    fun unsupportedTraditionalChineseFallsBackToEnglish() {
        assertEquals("Start Mirroring", CnStrings.get(R.string.cn_372))
        assertEquals("Fit (Maintain Aspect)", com.example.model.ScaleMode.FIT.label)
    }

    @Test
    fun supportedLanguagesAndExplicitOverrides() {
        val traditional = Locale.forLanguageTag("zh-Hant-TW")
        val simplified = Locale.forLanguageTag("zh-Hans-CN")
        assertEquals("en", AppLanguage.resolveLanguage(AppLanguage.SYSTEM, traditional))
        assertEquals("zh-CN", AppLanguage.resolveLanguage(AppLanguage.SYSTEM, simplified))
        assertEquals("en", AppLanguage.resolveLanguage(AppLanguage.SYSTEM, Locale.GERMAN))
        assertEquals("en", AppLanguage.resolveLanguage(AppLanguage.ENGLISH, simplified))
        assertEquals("zh-CN", AppLanguage.resolveLanguage(AppLanguage.SIMPLIFIED_CHINESE, Locale.GERMAN))
    }
}
