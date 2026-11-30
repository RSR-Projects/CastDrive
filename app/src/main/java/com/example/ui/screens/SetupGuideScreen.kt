package com.example.ui.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.border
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
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Check
import androidx.compose.material.icons.filled.Info
import androidx.compose.material.icons.filled.Speed
import androidx.compose.material.icons.filled.Star
import androidx.compose.material.icons.filled.Usb
import androidx.compose.material.icons.filled.VolumeUp
import androidx.compose.material.icons.filled.Wifi
import androidx.compose.material.icons.filled.WifiTethering
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.Icon
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.ui.theme.AutoAmber
import com.example.ui.theme.AutoBorder
import com.example.ui.theme.AutoCyanPrimary
import com.example.ui.theme.AutoGreenOk
import com.example.ui.theme.AutoSkySecondary
import com.example.ui.theme.AutoSurface
import com.example.ui.theme.AutoSurfaceElevated
import com.example.ui.theme.AutoTextMuted
import com.example.ui.theme.AutoTextPrimary
import com.example.ui.theme.AutoTextSecondary

@Composable
fun SetupGuideScreen(modifier: Modifier = Modifier) {
    val scrollState = rememberScrollState()

    Column(
        modifier = modifier
            .fillMaxSize()
            .verticalScroll(scrollState)
            .padding(16.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {
        // Option 1: USB Tethering (Ranked #1)
        MethodCard(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_453),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_454),
            icon = Icons.Default.Usb,
            accentColor = AutoCyanPrimary,
            pros = listOf(
                com.example.i18n.CnStrings.get(com.example.R.string.cn_455),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_456),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_457),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_458)
            ),
            steps = listOf(
                com.example.i18n.CnStrings.get(com.example.R.string.cn_459),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_460),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_461)
            )
        )

        // Option 2: Wi-Fi Hotspot (Ranked #2)
        MethodCard(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_462),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_463),
            icon = Icons.Default.WifiTethering,
            accentColor = AutoSkySecondary,
            pros = listOf(
                com.example.i18n.CnStrings.get(com.example.R.string.cn_464),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_465),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_466)
            ),
            steps = listOf(
                com.example.i18n.CnStrings.get(com.example.R.string.cn_467),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_468),
                com.example.i18n.CnStrings.get(com.example.R.string.cn_469)
            )
        )

        // Audio & Android 7/8 Compatibility FAQ
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.VolumeUp,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_470),
                        tint = AutoSkySecondary,
                        modifier = Modifier.size(22.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_471),
                        fontSize = 14.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextPrimary
                    )
                }

                Spacer(modifier = Modifier.height(8.dp))

                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_472),
                    fontSize = 12.sp,
                    color = AutoTextSecondary,
                    lineHeight = 17.sp
                )
            }
        }

        // Android Auto Launcher Troubleshooting
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.5.dp, AutoCyanPrimary),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.Info,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_473),
                        tint = AutoAmber,
                        modifier = Modifier.size(24.dp)
                    )
                    Spacer(modifier = Modifier.width(10.dp))
                    Column {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_474),
                            fontSize = 15.sp,
                            fontWeight = FontWeight.Bold,
                            color = AutoTextPrimary
                        )
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_475),
                            fontSize = 11.sp,
                            color = AutoCyanPrimary,
                            fontWeight = FontWeight.SemiBold
                        )
                    }
                }

                Spacer(modifier = Modifier.height(12.dp))

                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_476),
                    fontSize = 12.sp,
                    color = AutoTextSecondary,
                    lineHeight = 17.sp
                )

                Spacer(modifier = Modifier.height(10.dp))

                Surface(
                    color = AutoSurfaceElevated,
                    shape = RoundedCornerShape(10.dp),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Column(
                        modifier = Modifier.padding(12.dp),
                        verticalArrangement = Arrangement.spacedBy(8.dp)
                    ) {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_477),
                            fontSize = 13.sp,
                            fontWeight = FontWeight.Bold,
                            color = AutoGreenOk
                        )

                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_478),
                            fontSize = 11.sp,
                            color = AutoTextPrimary,
                            lineHeight = 16.sp
                        )

                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_479),
                            fontSize = 11.sp,
                            color = AutoTextPrimary,
                            lineHeight = 16.sp
                        )

                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_480),
                            fontSize = 11.sp,
                            color = AutoTextPrimary,
                            lineHeight = 16.sp
                        )
                    }
                }
            }
        }

        // Android 7 & 8 Car Stereo Installation Guide
        Card(
            colors = CardDefaults.cardColors(containerColor = AutoSurface),
            shape = RoundedCornerShape(16.dp),
            border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Icon(
                        imageVector = Icons.Default.Info,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_481),
                        tint = AutoAmber,
                        modifier = Modifier.size(22.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_482),
                        fontSize = 14.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextPrimary
                    )
                }

                Spacer(modifier = Modifier.height(10.dp))

                Text(
                    text = com.example.i18n.CnStrings.get(com.example.R.string.cn_483),
                    fontSize = 12.sp,
                    color = AutoTextSecondary,
                    lineHeight = 18.sp
                )
            }
        }
    }
}

@Composable
private fun MethodCard(
    title: String,
    subtitle: String,
    icon: ImageVector,
    accentColor: Color,
    pros: List<String>,
    steps: List<String>
) {
    Card(
        colors = CardDefaults.cardColors(containerColor = AutoSurface),
        shape = RoundedCornerShape(16.dp),
        border = androidx.compose.foundation.BorderStroke(1.5.dp, accentColor),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(modifier = Modifier.padding(16.dp)) {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Box(
                    modifier = Modifier
                        .size(40.dp)
                        .clip(RoundedCornerShape(10.dp))
                        .background(accentColor.copy(alpha = 0.15f)),
                    contentAlignment = Alignment.Center
                ) {
                    Icon(
                        imageVector = icon,
                        contentDescription = title,
                        tint = accentColor,
                        modifier = Modifier.size(24.dp)
                    )
                }
                Spacer(modifier = Modifier.width(12.dp))
                Column {
                    Text(
                        text = title,
                        fontSize = 14.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextPrimary
                    )
                    Text(
                        text = subtitle,
                        fontSize = 11.sp,
                        color = accentColor,
                        fontWeight = FontWeight.SemiBold
                    )
                }
            }

            Spacer(modifier = Modifier.height(12.dp))

            // Pros
            pros.forEach { pro ->
                Row(
                    modifier = Modifier.padding(vertical = 2.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Icon(
                        imageVector = Icons.Default.Check,
                        contentDescription = null,
                        tint = AutoGreenOk,
                        modifier = Modifier.size(14.dp)
                    )
                    Spacer(modifier = Modifier.width(6.dp))
                    Text(
                        text = pro,
                        fontSize = 11.sp,
                        color = AutoTextSecondary
                    )
                }
            }

            Spacer(modifier = Modifier.height(12.dp))

            // Steps
            Surface(
                color = AutoSurfaceElevated,
                shape = RoundedCornerShape(10.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(modifier = Modifier.padding(10.dp)) {
                    Text(
                        text = com.example.i18n.CnStrings.get(com.example.R.string.cn_484),
                        fontSize = 10.sp,
                        fontWeight = FontWeight.Bold,
                        color = AutoTextMuted
                    )
                    Spacer(modifier = Modifier.height(4.dp))
                    steps.forEachIndexed { index, step ->
                        Text(
                            text = "${index + 1}. $step",
                            fontSize = 11.sp,
                            color = AutoTextPrimary,
                            lineHeight = 16.sp,
                            modifier = Modifier.padding(vertical = 2.dp)
                        )
                    }
                }
            }
        }
    }
}
