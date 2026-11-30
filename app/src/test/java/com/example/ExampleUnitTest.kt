package com.example

import com.example.model.AppRole
import com.example.model.ConnectionType
import com.example.model.QualityPreset
import com.example.model.ScaleMode
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Test

@org.junit.runner.RunWith(org.robolectric.RobolectricTestRunner::class)
@org.robolectric.annotation.Config(sdk = [24], qualifiers = "en", application = com.example.i18n.CastDriveApplication::class)
class ExampleUnitTest {
  @Test
  fun testQualityPresets() {
    val presets = QualityPreset.values()
    assertEquals(3, presets.size)

    val ultraFast = QualityPreset.ULTRA_FAST
    assertEquals(60, ultraFast.frameRate)
    assertEquals(960, ultraFast.targetWidth)
    assertEquals(540, ultraFast.targetHeight)

    val balanced = QualityPreset.BALANCED
    assertEquals(1280, balanced.targetWidth)
    assertEquals(720, balanced.targetHeight)
  }

  @Test
  fun testConnectionTypes() {
    assertEquals("USB Tethering", ConnectionType.USB_TETHERING.title)
    assertEquals("Wi-Fi Hotspot", ConnectionType.WIFI_HOTSPOT.title)
  }

  @Test
  fun testAppRoles() {
    val roles = AppRole.values()
    assertEquals(5, roles.size)
    assertNotNull(AppRole.PC_DISPLAY)
  }

  @Test
  fun testScaleModes() {
    val modes = ScaleMode.values()
    assertEquals(3, modes.size)
  }

  @Test
  fun testDiscoveredDeviceRoles() {
    val pcDevice = com.example.model.DiscoveredDevice(
      name = "DESKTOP-TEST (PC Display)",
      ip = "192.168.1.100",
      port = 8088,
      role = "pc_display_server"
    )
    assertEquals("pc_display_server", pcDevice.role)
    assertEquals("192.168.1.100", pcDevice.ip)
    assertEquals(8088, pcDevice.port)

    val phoneDevice = com.example.model.DiscoveredDevice(
      name = "Pixel Phone",
      ip = "192.168.1.105",
      port = 8088,
      role = "sender"
    )
    assertEquals("sender", phoneDevice.role)
  }

  @Test
  fun testCoordinateRotationUnrotation() {
    // Test inverse rotation math around center (500, 500)
    val centerX = 500f
    val centerY = 500f
    val touchX = 600f
    val touchY = 500f

    // At 90 degrees rotation, rotating back by -90:
    val rad90 = Math.toRadians(-90.0)
    val cos90 = Math.cos(rad90).toFloat()
    val sin90 = Math.sin(rad90).toFloat()
    val dx = touchX - centerX
    val dy = touchY - centerY
    val unrotatedX = centerX + (dx * cos90 - dy * sin90)
    val unrotatedY = centerY + (dx * sin90 + dy * cos90)

    // With dx = 100, dy = 0, at -90 deg: cos( -90 )=0, sin( -90 )=-1
    // unrotatedX = 500 + 0 = 500
    // unrotatedY = 500 + (100 * -1) = 400
    assertEquals(500f, unrotatedX, 0.01f)
    assertEquals(400f, unrotatedY, 0.01f)
  }
}
