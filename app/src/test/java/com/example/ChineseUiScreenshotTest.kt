package com.example

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.ui.Modifier
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onRoot
import com.example.model.*
import com.example.ui.components.AppHeader

import com.example.ui.screens.SenderScreen
import com.example.ui.theme.MyApplicationTheme
import com.github.takahirom.roborazzi.captureRoboImage
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config
import org.robolectric.annotation.GraphicsMode

@RunWith(RobolectricTestRunner::class)
@GraphicsMode(GraphicsMode.Mode.NATIVE)
@Config(sdk = [34], qualifiers = "zh-rCN-w360dp-h800dp-mdpi", application = com.example.i18n.CastDriveApplication::class)
class ChineseUiScreenshotTest {
    @get:Rule val rule = createComposeRule()
    private fun capture(name: String) {
        rule.setContent {
            MyApplicationTheme {
                Column(Modifier.fillMaxSize()) {
                    AppHeader(null, {})
                    SenderScreen(false, null, emptyList(), QualityPreset.ULTRA_FAST, StreamStats(), {}, {}, {}, { _, _ -> })
                }
            }
        }
        rule.onRoot().captureRoboImage(filePath = "build/cn-screenshots/$name.png")
    }
    @Test fun portrait() { capture("sender-portrait") }
    @Test @Config(qualifiers = "zh-rCN-w800dp-h480dp-land-mdpi")
    fun landscape() { capture("sender-landscape") }
}


