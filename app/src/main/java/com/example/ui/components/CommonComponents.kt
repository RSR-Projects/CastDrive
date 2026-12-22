package com.example.ui.components

import androidx.compose.animation.AnimatedVisibility
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.layout.widthIn
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Cast
import androidx.compose.material.icons.filled.DirectionsCar
import androidx.compose.material.icons.filled.HelpOutline
import androidx.compose.material.icons.filled.DesktopWindows
import androidx.compose.material.icons.filled.Language
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material.icons.filled.Speed
import androidx.compose.material.icons.filled.Usb
import androidx.compose.material.icons.filled.Wifi
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.activity.compose.LocalActivity
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.example.model.AppRole
import com.example.model.ConnectionType
import com.example.model.NetworkInfo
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
fun AppHeader(
    primaryNetwork: NetworkInfo?,
    onRefreshNetworks: () -> Unit,
    modifier: Modifier = Modifier
) {
    Surface(
        color = AutoSurface,
        modifier = modifier.fillMaxWidth()
    ) {
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 16.dp, vertical = 12.dp),
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.SpaceBetween
        ) {
            Row(
                verticalAlignment = Alignment.CenterVertically,
                modifier = Modifier
                    .weight(1f, fill = false)
                    .padding(end = 8.dp)
            ) {
                Box(
                    modifier = Modifier
                        .size(42.dp)
                        .clip(RoundedCornerShape(10.dp))
                        .background(AutoSurfaceElevated)
                        .border(1.dp, AutoCyanPrimary.copy(alpha = 0.5f), RoundedCornerShape(10.dp)),
                    contentAlignment = Alignment.Center
                ) {
                    Icon(
                        imageVector = Icons.Default.DirectionsCar,
                        contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_264),
                        tint = AutoCyanPrimary,
                        modifier = Modifier.size(26.dp)
                    )
                }

                Spacer(modifier = Modifier.width(12.dp))

                Column {
                    Row(
                        verticalAlignment = Alignment.CenterVertically,
                        horizontalArrangement = Arrangement.spacedBy(6.dp)
                    ) {
                        Text(
                            text = com.example.i18n.CnStrings.get(com.example.R.string.cn_265),
                            fontSize = 20.sp,
                            fontWeight = FontWeight.Bold,
                            color = AutoTextPrimary,
                            maxLines = 1,
                            softWrap = false
                        )
                        Box(
                            modifier = Modifier
                                .clip(RoundedCornerShape(4.dp))
                                .background(AutoCyanPrimary.copy(alpha = 0.15f))
                                .padding(horizontal = 6.dp, vertical = 2.dp)
                        ) {
                            Text(
                                text = com.example.i18n.CnStrings.get(com.example.R.string.cn_266),
                                fontSize = 9.sp,
                                fontWeight = FontWeight.ExtraBold,
                                color = AutoCyanPrimary,
                                maxLines = 1,
                                softWrap = false
                            )
                        }
                    }

                    val connText = when {
                        primaryNetwork?.isUsbTethering == true -> com.example.i18n.CnStrings.get(com.example.R.string.cn_267, primaryNetwork.ipAddress)
                        primaryNetwork?.isHotspot == true -> com.example.i18n.CnStrings.get(com.example.R.string.cn_268, primaryNetwork.ipAddress)
                        primaryNetwork != null -> com.example.i18n.CnStrings.get(com.example.R.string.cn_269, primaryNetwork.ipAddress)
                        else -> com.example.i18n.CnStrings.get(com.example.R.string.cn_270)
                    }

                    Text(
                        text = connText,
                        fontSize = 12.sp,
                        color = if (primaryNetwork?.isUsbTethering == true) AutoCyanPrimary else AutoTextSecondary,
                        maxLines = 1,
                        overflow = TextOverflow.Ellipsis
                    )
                }
            }

            val activity = LocalActivity.current
            var menuOpen by remember { mutableStateOf(false) }
            Box {
                IconButton(onClick = { menuOpen = true }) {
                    Icon(Icons.Default.Language, androidx.compose.ui.res.stringResource(com.example.R.string.ui_language), tint = AutoSkySecondary)
                }
                DropdownMenu(expanded = menuOpen, onDismissRequest = { menuOpen = false }) {
                    val system = androidx.compose.ui.res.stringResource(com.example.R.string.system_language)
                    for ((tag, label) in listOf("" to system, "en" to "English", "zh-CN" to "简体中文")) {
                        DropdownMenuItem(text = { Text(label) }, onClick = {
                            menuOpen = false
                            activity?.let { com.example.i18n.AppLanguage.select(it, tag) }
                        })
                    }
                }
            }
            IconButton(
                onClick = onRefreshNetworks,
                modifier = Modifier
                    .testTag("refresh_network_button")
                    .size(48.dp)
            ) {
                Icon(
                    imageVector = Icons.Default.Refresh,
                    contentDescription = com.example.i18n.CnStrings.get(com.example.R.string.cn_272),
                    tint = AutoSkySecondary
                )
            }
        }
    }
}

@Composable
fun RoleSelectorTabs(
    selectedRole: AppRole,
    onRoleSelected: (AppRole) -> Unit,
    modifier: Modifier = Modifier
) {
    val scrollState = rememberScrollState()

    Row(
        modifier = modifier
            .fillMaxWidth()
            .padding(horizontal = 16.dp, vertical = 8.dp)
            .clip(RoundedCornerShape(14.dp))
            .background(AutoSurfaceElevated)
            .border(1.dp, AutoBorder, RoundedCornerShape(14.dp))
            .padding(4.dp)
            .horizontalScroll(scrollState),
        horizontalArrangement = Arrangement.spacedBy(4.dp)
    ) {
        RoleTabItem(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_273),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_274),
            icon = Icons.Default.Cast,
            isSelected = selectedRole == AppRole.SENDER,
            testTag = "tab_sender",
            onClick = { onRoleSelected(AppRole.SENDER) },
            modifier = Modifier.widthIn(min = 82.dp)
        )

        RoleTabItem(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_276),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_277),
            icon = Icons.Default.DirectionsCar,
            isSelected = selectedRole == AppRole.RECEIVER,
            testTag = "tab_receiver",
            onClick = { onRoleSelected(AppRole.RECEIVER) },
            modifier = Modifier.widthIn(min = 82.dp)
        )

        RoleTabItem(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_279),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_280),
            icon = Icons.Default.Language,
            isSelected = selectedRole == AppRole.WEB_GUIDE,
            testTag = "tab_web_guide",
            onClick = { onRoleSelected(AppRole.WEB_GUIDE) },
            modifier = Modifier.widthIn(min = 82.dp)
        )

        RoleTabItem(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_282),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_283),
            icon = Icons.Default.DesktopWindows,
            isSelected = selectedRole == AppRole.PC_DISPLAY,
            testTag = "tab_pc_display",
            onClick = { onRoleSelected(AppRole.PC_DISPLAY) },
            modifier = Modifier.widthIn(min = 82.dp)
        )

        RoleTabItem(
            title = com.example.i18n.CnStrings.get(com.example.R.string.cn_285),
            subtitle = com.example.i18n.CnStrings.get(com.example.R.string.cn_286),
            icon = Icons.Default.HelpOutline,
            isSelected = selectedRole == AppRole.GUIDE,
            testTag = "tab_guide",
            onClick = { onRoleSelected(AppRole.GUIDE) },
            modifier = Modifier.widthIn(min = 82.dp)
        )
    }
}

@Composable
private fun RoleTabItem(
    title: String,
    subtitle: String,
    icon: ImageVector,
    isSelected: Boolean,
    testTag: String,
    onClick: () -> Unit,
    modifier: Modifier = Modifier
) {
    val bg = if (isSelected) AutoCyanPrimary.copy(alpha = 0.15f) else Color.Transparent
    val border = if (isSelected) AutoCyanPrimary else Color.Transparent
    val textColor = if (isSelected) AutoCyanPrimary else AutoTextSecondary

    Column(
        modifier = modifier
            .testTag(testTag)
            .clip(RoundedCornerShape(10.dp))
            .background(bg)
            .border(1.dp, border, RoundedCornerShape(10.dp))
            .clickable { onClick() }
            .padding(vertical = 8.dp, horizontal = 6.dp),
        horizontalAlignment = Alignment.CenterHorizontally
    ) {
        Icon(
            imageVector = icon,
            contentDescription = title,
            tint = textColor,
            modifier = Modifier.size(20.dp)
        )
        Spacer(modifier = Modifier.height(3.dp))
        Text(
            text = title,
            fontSize = 11.sp,
            fontWeight = if (isSelected) FontWeight.Bold else FontWeight.Medium,
            color = textColor,
            maxLines = 1,
            softWrap = false,
            overflow = TextOverflow.Ellipsis
        )
        Text(
            text = subtitle,
            fontSize = 9.sp,
            color = if (isSelected) AutoCyanPrimary.copy(alpha = 0.8f) else AutoTextMuted,
            maxLines = 1,
            softWrap = false,
            overflow = TextOverflow.Ellipsis
        )
    }
}

@Composable
fun MetricBadge(
    label: String,
    value: String,
    icon: ImageVector,
    color: Color = AutoCyanPrimary,
    modifier: Modifier = Modifier
) {
    Surface(
        color = AutoSurfaceElevated,
        shape = RoundedCornerShape(10.dp),
        border = androidx.compose.foundation.BorderStroke(1.dp, AutoBorder),
        modifier = modifier
    ) {
        Row(
            modifier = Modifier.padding(horizontal = 10.dp, vertical = 6.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            Icon(
                imageVector = icon,
                contentDescription = label,
                tint = color,
                modifier = Modifier.size(16.dp)
            )
            Spacer(modifier = Modifier.width(6.dp))
            Column {
                Text(
                    text = label,
                    fontSize = 9.sp,
                    color = AutoTextMuted,
                    fontWeight = FontWeight.Medium,
                    maxLines = 1,
                    softWrap = false
                )
                Text(
                    text = value,
                    fontSize = 13.sp,
                    color = AutoTextPrimary,
                    fontWeight = FontWeight.Bold,
                    maxLines = 1,
                    softWrap = false
                )
            }
        }
    }
}
