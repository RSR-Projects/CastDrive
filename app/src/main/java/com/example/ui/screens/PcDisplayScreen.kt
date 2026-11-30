package com.example.ui.screens

import android.graphics.Bitmap
import androidx.compose.animation.AnimatedVisibility
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardActions
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Cable
import androidx.compose.material.icons.filled.CheckCircle
import androidx.compose.material.icons.filled.DesktopWindows
import androidx.compose.material.icons.filled.Devices
import androidx.compose.material.icons.filled.Info
import androidx.compose.material.icons.filled.Sensors
import androidx.compose.material.icons.filled.Speed
import androidx.compose.material.icons.filled.Usb
import androidx.compose.material.icons.filled.Wifi
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.Icon
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.OutlinedTextFieldDefaults
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.ImeAction
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.model.DiscoveredDevice
import com.example.model.ScaleMode
import com.example.model.StreamStats
import com.example.stream.ClientState
import com.example.ui.theme.AutoBorder
import com.example.ui.theme.AutoCarbon
import com.example.ui.theme.AutoCyanPrimary
import com.example.ui.theme.AutoGreenOk
import com.example.ui.theme.AutoRedAlert
import com.example.ui.theme.AutoSkySecondary
import com.example.ui.theme.AutoSurface
import com.example.ui.theme.AutoSurfaceElevated
import com.example.ui.theme.AutoTextMuted
import com.example.ui.theme.AutoTextPrimary
import com.example.ui.theme.AutoTextSecondary

@Composable
fun PcDisplayScreen(
    clientState: ClientState,
    latestFrame: Bitmap?,
    stats: StreamStats,
    scaleMode: ScaleMode,
    rotationAngle: Int,
    showHud: Boolean,
    discoveredDevices: List<DiscoveredDevice>,
    manualIpInput: String,
    onManualIpChange: (String) -> Unit,
    onConnectToDevice: (DiscoveredDevice) -> Unit,
    onConnectManualIp: (String) -> Unit,
    onConnectUsbTethering: () -> Unit,
    onDisconnect: () -> Unit,
    onCycleScaleMode: () -> Unit,
    onCycleRotation: () -> Unit,
    onToggleHud: () -> Unit,
    isFullscreen: Boolean = false,
    onToggleFullscreen: () -> Unit = {},
    onSendTouch: (action: String, xNorm: Float, yNorm: Float) -> Unit = { _, _, _ -> },
    onSendKey: (key: String) -> Unit = {},
    onSendScroll: (deltaY: Float) -> Unit = {},
    modifier: Modifier = Modifier
) {
    Box(
        modifier = modifier
            .fillMaxSize()
            .background(AutoCarbon)
    ) {
        when (clientState) {
            is ClientState.Connected -> {
                // Connected: Fullscreen Live PC Desktop Viewport with Touch
                LiveMirrorViewport(
                    bitmap = latestFrame,
                    scaleMode = scaleMode,
                    rotationAngle = rotationAngle,
                    stats = stats,
                    showHud = showHud,
                    isFullscreen = isFullscreen,
                    onDisconnect = onDisconnect,
                    onCycleScaleMode = onCycleScaleMode,
                    onCycleRotation = onCycleRotation,
                    onToggleHud = onToggleHud,
                    onToggleFullscreen = onToggleFullscreen,
                    onSendTouch = onSendTouch,
                    onSendKey = onSendKey,
                    onSendScroll = onSendScroll
                )
            }
            else -> {
                // Setup & PC Discovery View
                PcDisplaySetupView(
                    clientState = clientState,
                    discoveredDevices = discoveredDevices,
                    manualIpInput = manualIpInput,
                    onManualIpChange = onManualIpChange,
                    onConnectToDevice = onConnectToDevice,
                    onConnectManualIp = onConnectManualIp,
                    onConnectUsbTethering = onConnectUsbTethering
                )
            }
        }
    }
}

@Composable
private fun PcDisplaySetupView(
    clientState: ClientState,
    discoveredDevices: List<DiscoveredDevice>,
    manualIpInput: String,
    onManualIpChange: (String) -> Unit,
    onConnectToDevice: (DiscoveredDevice) -> Unit,
    onConnectManualIp: (String) -> Unit,
    onConnectUsbTethering: () -> Unit
) {
    val scrollState = rememberScrollState()

    Column(
        modifier = Modifier
            .fillMaxSize()
            .verticalScroll(scrollState)
            .padding(16.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {
        // Mode Banner
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurfaceElevated),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Row(
                modifier = Modifier.padding(16.dp),
                verticalAlignment = Alignment.CenterVertically
            ) {
                Box(
                    modifier = Modifier
                        .size(48.dp)
                        .clip(RoundedCornerShape(12.dp))
                        .background(AutoCyanPrimary.copy(alpha = 0.15f))
                        .border(1.dp, AutoCyanPrimary.copy(alpha = 0.5f), RoundedCornerShape(12.dp)),
                    contentAlignment = Alignment.Center
                ) {
                    Icon(
                        imageVector = Icons.Default.DesktopWindows,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_288),
                        tint = AutoCyanPrimary,
                        modifier = Modifier.size(28.dp)
                    )
                }
                Spacer(modifier = Modifier.width(14.dp))
                Column {
                    Row(verticalAlignment = Alignment.CenterVertically) {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_289),
                            fontSize = 17.sp,
                            fontWeight = FontWeight.Bold,
                            color = AutoTextPrimary
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Box(
                            modifier = Modifier
                                .clip(RoundedCornerShape(4.dp))
                                .background(AutoCyanPrimary.copy(alpha = 0.2f))
                                .padding(horizontal = 6.dp, vertical = 2.dp)
                        ) {
                            Text(
                                text = com.example.i18n.CnStrings.get(com.example.R.string.cn_290),
                                fontSize = 9.sp,
                                fontWeight = FontWeight.Bold,
                                color = AutoCyanPrimary
                            )
                        }
                    }
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_291),
                        fontSize = 11.sp,
                        color = AutoTextSecondary
                    )
                }
            }
        }

        // Connecting Indicator
        if (clientState is ClientState.Connecting) {
            Surface(
                color = AutoSurfaceElevated,
                shape = RoundedCornerShape(14.dp),
                border = androidx.compose.foundation.BorderStroke(1.dp, AutoCyanPrimary),
                modifier = Modifier.fillMaxWidth()
            ) {
                Row(
                    modifier = Modifier.padding(16.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    CircularProgressIndicator(
                        modifier = Modifier.size(24.dp),
                        color = AutoCyanPrimary,
                        strokeWidth = 2.5.dp
                    )
                    Spacer(modifier = Modifier.width(14.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_292, clientState.ip, clientState.port),
                        fontSize = 14.sp,
                        fontWeight = FontWeight.SemiBold,
                        color = AutoCyanPrimary
                    )
                }
            }
        }

        // Error message
        if (clientState is ClientState.Error) {
            Surface(
                color = AutoRedAlert.copy(alpha = 0.15f),
                shape = RoundedCornerShape(14.dp),
                border = androidx.compose.foundation.BorderStroke(1.dp, AutoRedAlert),
                modifier = Modifier.fillMaxWidth()
            ) {
                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_293, clientState.message),
                    color = AutoRedAlert,
                    fontSize = 13.sp,
                    modifier = Modifier.padding(14.dp)
                )
            }
        }

        // 1. Detected Windows PCs
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.SpaceBetween,
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Row(verticalAlignment = Alignment.CenterVertically) {
                        Icon(
                            imageVector = Icons.Default.Sensors,
                            contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_294),
                            tint = AutoCyanPrimary,
                            modifier = Modifier.size(20.dp)
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_295),
                            fontSize = 15.sp,
                            fontWeight = FontWeight.Bold,
                            color = AutoTextPrimary
                        )
                    }

                    Box(
                        modifier = Modifier
                            .clip(RoundedCornerShape(20.dp))
                            .background(AutoCyanPrimary.copy(alpha = 0.1f))
                            .padding(horizontal = 8.dp, vertical = 3.dp)
                    ) {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_296, discoveredDevices.size),
                            fontSize = 11.sp,
                            color = AutoCyanPrimary,
                            fontWeight = FontWeight.Bold
                        )
                    }
                }

                Spacer(modifier = Modifier.height(12.dp))

                if (discoveredDevices.isEmpty()) {
                    Box(
                        modifier = Modifier
                            .fillMaxWidth()
                            .clip(RoundedCornerShape(12.dp))
                            .background(AutoSurfaceElevated)
                            .padding(20.dp),
                        contentAlignment = Alignment.Center
                    ) {
                        Column(horizontalAlignment = Alignment.CenterHorizontally) {
                            Icon(
                                imageVector = Icons.Default.DesktopWindows,
                                contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_297),
                                tint = AutoTextMuted,
                                modifier = Modifier.size(36.dp)
                            )
                            Spacer(modifier = Modifier.height(8.dp))
                            Text(
                                text = com.example.i18n.CnStrings.get(com.example.R.string.cn_298),
                                fontSize = 13.sp,
                                color = AutoTextSecondary
                            )
                            Text(
                                text = com.example.i18n.CnStrings.get(com.example.R.string.cn_299),
                                fontSize = 11.sp,
                                color = AutoTextMuted
                            )
                        }
                    }
                } else {
                    Column(verticalArrangement = Arrangement.spacedBy(8.dp)) {
                        discoveredDevices.forEach { device ->
                            Surface(
                                color = AutoSurfaceElevated,
                                shape = RoundedCornerShape(12.dp),
                                border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
                                modifier = Modifier.fillMaxWidth()
                            ) {
                                Row(
                                    modifier = Modifier.padding(12.dp),
                                    verticalAlignment = Alignment.CenterVertically,
                                    horizontalArrangement = Arrangement.SpaceBetween
                                ) {
                                    Row(
                                        verticalAlignment = Alignment.CenterVertically,
                                        modifier = Modifier.weight(1f)
                                    ) {
                                        Icon(
                                            imageVector = Icons.Default.DesktopWindows,
                                            contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_300),
                                            tint = AutoCyanPrimary,
                                            modifier = Modifier.size(24.dp)
                                        )
                                        Spacer(modifier = Modifier.width(12.dp))
                                        Column {
                                            Text(
                                                text = device.name,
                                                fontSize = 14.sp,
                                                fontWeight = FontWeight.Bold,
                                                color = AutoTextPrimary
                                            )
                                            Text(
                                                text = com.example.i18n.CnStrings.get(com.example.R.string.cn_301, device.ip, device.port),
                                                fontSize = 12.sp,
                                                color = AutoSkySecondary
                                            )
                                        }
                                    }

                                    Button(
                                        onClick = { onConnectToDevice(device) },
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = AutoCyanPrimary,
                                            contentColor = Color(0xFF080D1A)
                                        ),
                                        shape = RoundedCornerShape(8.dp),
                                        modifier = Modifier.height(36.dp)
                                    ) {
                                        Text(
                                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_302),
                                            fontSize = 12.sp,
                                            fontWeight = FontWeight.Bold
                                        )
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // 2. Fast USB Tethering Option
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.Usb,
                        contentDescription = "USB",
                        tint = AutoGreenOk,
                        modifier = Modifier.size(20.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_304),
                        fontSize = 14.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextPrimary
                    )
                }

                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_305),
                    fontSize = 11.sp,
                    color = AutoTextSecondary
                )
                Spacer(modifier = Modifier.height(12.dp))

                Button(
                    onClick = onConnectUsbTethering,
                    colors = ButtonDefaults.buttonColors(
                        containerColor = AutoSurfaceElevated,
                        contentColor = AutoGreenOk
                    ),
                    shape = RoundedCornerShape(10.dp),
                    border = androidx.compose.foundation.BorderStroke(1.dp, AutoGreenOk.copy(alpha = 0.5f)),
                    modifier = Modifier.fillMaxWidth().height(44.dp)
                ) {
                    Icon(
                        imageVector = Icons.Default.Speed,
                        contentDescription = null,
                        modifier = Modifier.size(18.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_306),
                        fontSize = 13.sp,
                        fontWeight = FontWeight.Bold
                    )
                }
            }
        }

        // 3. Manual IP Connect
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_307),
                    fontSize = 14.sp,
                    fontWeight = FontWeight.Bold,
                    color = AutoTextPrimary
                )
                Spacer(modifier = Modifier.height(10.dp))

                Row(
                    modifier = Modifier.fillMaxWidth(),
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    OutlinedTextField(
                        value = manualIpInput,
                        onValueChange = onManualIpChange,
                        placeholder = { Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_308), color = AutoTextMuted, fontSize = 13.sp) },
                        singleLine = true,
                        keyboardOptions = KeyboardOptions(
                            keyboardType = KeyboardType.Number,
                            imeAction = ImeAction.Done
                        ),
                        keyboardActions = KeyboardActions(
                            onDone = { onConnectManualIp(manualIpInput) }
                        ),
                        colors = OutlinedTextFieldDefaults.colors(
                            focusedBorderColor = AutoCyanPrimary,
                            unfocusedBorderColor = AutoBorder,
                            focusedTextColor = AutoTextPrimary,
                            unfocusedTextColor = AutoTextPrimary,
                            cursorColor = AutoCyanPrimary
                        ),
                        shape = RoundedCornerShape(10.dp),
                        modifier = Modifier.weight(1f).height(50.dp)
                    )

                    Button(
                        onClick = { onConnectManualIp(manualIpInput) },
                        colors = ButtonDefaults.buttonColors(
                            containerColor = AutoCyanPrimary,
                            contentColor = Color(0xFF080D1A)
                        ),
                        shape = RoundedCornerShape(10.dp),
                        modifier = Modifier.height(50.dp)
                    ) {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_302),
                            fontSize = 12.sp,
                            fontWeight = FontWeight.Bold
                        )
                    }
                }
            }
        }

        // 4. Instructions
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurfaceElevated),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.Info,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_310),
                        tint = AutoSkySecondary,
                        modifier = Modifier.size(18.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_311),
                        fontSize = 13.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextPrimary
                    )
                }

                Spacer(modifier = Modifier.height(10.dp))
                Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_312), fontSize = 12.sp, color = AutoTextSecondary)
                Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_313), fontSize = 12.sp, color = AutoTextSecondary)
                Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_314), fontSize = 12.sp, color = AutoTextSecondary)
                Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_315), fontSize = 12.sp, color = AutoCyanPrimary, fontWeight = FontWeight.SemiBold)
                Spacer(modifier = Modifier.height(6.dp))
                Text(com.example.i18n.CnStrings.get(com.example.R.string.cn_316), fontSize = 11.sp, color = AutoTextMuted)
            }
        }
    }
}
