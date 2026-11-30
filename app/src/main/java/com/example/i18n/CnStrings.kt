package com.example.i18n

import android.app.Application
import androidx.annotation.StringRes

/** Android resources select English or Simplified Chinese from the system locale. */
class CastDriveApplication : Application() {
    override fun onCreate() {
        super.onCreate()
        CnStrings.application = this
    }
}

object CnStrings {
    internal lateinit var application: Application
    fun get(@StringRes id: Int, vararg args: Any?): String =
        if (args.isEmpty()) application.getString(id) else application.getString(id, *args)
}
