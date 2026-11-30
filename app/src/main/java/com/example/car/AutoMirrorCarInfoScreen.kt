package com.example.car

import androidx.car.app.CarContext
import androidx.car.app.Screen
import androidx.car.app.model.Action
import androidx.car.app.model.Pane
import androidx.car.app.model.PaneTemplate
import androidx.car.app.model.Row
import androidx.car.app.model.Template
import com.example.network.NetworkManager
import com.example.service.StreamServiceHub

/**
 * Android Auto screen showing stream status, network URLs, and display options.
 */
class AutoMirrorCarInfoScreen(carContext: CarContext) : Screen(carContext) {

    override fun onGetTemplate(): Template {
        val paneBuilder = Pane.Builder()

        val isStreaming = StreamServiceHub.isServiceRunning
        val statusText = if (isStreaming) {
            com.example.i18n.CnStrings.get(com.example.R.string.cn_2, StreamServiceHub.currentPreset.label)
        } else {
            com.example.i18n.CnStrings.get(com.example.R.string.cn_3)
        }

        paneBuilder.addRow(
            Row.Builder()
                .setTitle(com.example.i18n.CnStrings.get(com.example.R.string.cn_4))
                .addText(statusText)
                .build()
        )

        val networkManager = NetworkManager(carContext)
        val networks = networkManager.refreshNetworkInterfaces()
        val streamUrl = if (networks.isNotEmpty()) {
            networks.joinToString(" • ") { "http://${it.ipAddress}:8080/stream" }
        } else {
            com.example.i18n.CnStrings.get(com.example.R.string.cn_6)
        }

        paneBuilder.addRow(
            Row.Builder()
                .setTitle(com.example.i18n.CnStrings.get(com.example.R.string.cn_7))
                .addText(streamUrl)
                .build()
        )

        paneBuilder.addRow(
            Row.Builder()
                .setTitle(com.example.i18n.CnStrings.get(com.example.R.string.cn_8))
                .addText(com.example.i18n.CnStrings.get(com.example.R.string.cn_9))
                .build()
        )

        paneBuilder.addRow(
            Row.Builder()
                .setTitle(com.example.i18n.CnStrings.get(com.example.R.string.cn_10))
                .addText(com.example.i18n.CnStrings.get(com.example.R.string.cn_11))
                .build()
        )

        return PaneTemplate.Builder(paneBuilder.build())
            .setTitle(com.example.i18n.CnStrings.get(com.example.R.string.cn_12))
            .setHeaderAction(Action.BACK)
            .build()
    }
}
