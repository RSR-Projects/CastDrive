package com.example.i18n

import android.app.Activity
import android.app.Application
import android.content.Context
import android.content.res.Configuration
import android.os.LocaleList
import androidx.annotation.StringRes
import java.util.Locale

object AppLanguage {
    const val SYSTEM = ""
    const val ENGLISH = "en"
    const val SIMPLIFIED_CHINESE = "zh-CN"
    private const val PREFS = "ui_language"
    private const val LANGUAGE_TAG = "tag"

    internal fun resolveLanguage(selectedTag: String, systemLocale: Locale): String = when (selectedTag) {
        ENGLISH, SIMPLIFIED_CHINESE -> selectedTag
        else -> when {
            systemLocale.language != "zh" || systemLocale.script == "Hant" -> ENGLISH
            systemLocale.script == "Hans" || systemLocale.country in setOf("", "CN", "SG") -> SIMPLIFIED_CHINESE
            else -> ENGLISH
        }
    }

    private fun preferences(context: Context) = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)

    fun localized(context: Context): Context {
        val systemConfiguration = context.resources.configuration
        val systemLocale = systemConfiguration.locales[0] ?: Locale.ENGLISH
        val selectedTag = preferences(context).getString(LANGUAGE_TAG, SYSTEM) ?: SYSTEM
        val locale = Locale.forLanguageTag(resolveLanguage(selectedTag, systemLocale))
        // Override only language so rotation and other live settings remain inherited.
        val configuration = Configuration().apply { setLocales(LocaleList(locale)) }
        return context.createConfigurationContext(configuration)
    }

    fun select(activity: Activity, tag: String) {
        require(tag == SYSTEM || tag == ENGLISH || tag == SIMPLIFIED_CHINESE)
        val preferences = preferences(activity)
        if (preferences.getString(LANGUAGE_TAG, SYSTEM) == tag) return
        preferences.edit().putString(LANGUAGE_TAG, tag).apply()
        CnStrings.refresh()
        activity.recreate()
    }
}

class CastDriveApplication : Application() {
    override fun onCreate() {
        super.onCreate()
        CnStrings.application = this
        CnStrings.refresh()
    }

    override fun onConfigurationChanged(newConfig: Configuration) {
        super.onConfigurationChanged(newConfig)
        CnStrings.refresh()
    }
}

object CnStrings {
    internal lateinit var application: Application
    @Volatile private lateinit var context: Context
    internal fun refresh() { context = AppLanguage.localized(application) }
    fun get(@StringRes id: Int, vararg args: Any?): String =
        if (args.isEmpty()) context.getString(id) else context.getString(id, *args)
}
