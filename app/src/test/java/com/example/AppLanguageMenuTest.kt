package com.example

import androidx.compose.ui.test.junit4.createAndroidComposeRule
import androidx.compose.ui.test.onNodeWithContentDescription
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.onAllNodesWithText
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config

@RunWith(RobolectricTestRunner::class)
@Config(sdk = [24, 34], qualifiers = "en-w360dp-h800dp-mdpi", application = com.example.i18n.CastDriveApplication::class)
class AppLanguageMenuTest {
    @get:Rule val screen = createAndroidComposeRule<MainActivity>()

    @Test fun switchLanguagesAndKeepTheChoiceAfterRecreation() {
        screen.onNodeWithContentDescription("Language").performClick()
        assertEquals(0, screen.onAllNodesWithText("繁體中文").fetchSemanticsNodes().size)
        screen.onNodeWithText("简体中文").performClick()
        screen.onNodeWithContentDescription("语言").assertExists()
        screen.activityRule.scenario.recreate()
        screen.onNodeWithContentDescription("语言").assertExists()

        screen.onNodeWithContentDescription("语言").performClick()
        screen.onNodeWithText("English").performClick()
        screen.onNodeWithContentDescription("Language").assertExists()
        screen.activityRule.scenario.recreate()
        screen.onNodeWithContentDescription("Language").assertExists()
    }

    @Test fun systemDefaultCanBeRestored() {
        screen.onNodeWithContentDescription("Language").performClick()
        screen.onNodeWithText("简体中文").performClick()
        screen.onNodeWithContentDescription("语言").performClick()
        screen.onNodeWithText("跟随系统").performClick()
        screen.onNodeWithContentDescription("Language").assertExists()
    }
}
