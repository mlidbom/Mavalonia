package mavalonia.editorplugins.rider.tabs

import com.intellij.ide.ui.UISettingsListener
import com.intellij.ide.ui.UISettingsUtils
import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.editor.colors.EditorColorsListener
import com.intellij.openapi.editor.colors.EditorColorsManager
import com.intellij.ui.ColorUtil
import java.awt.Color
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/** What Rider's text editors look like, by the colour scheme and the font size that the user has chosen. */
internal object TextEditorAppearance {
    val background: Color get() = EditorColorsManager.getInstance().globalScheme.defaultBackground

    val current: MessageToEditorProcess.Appearance
        get() = MessageToEditorProcess.Appearance(
            isDark = ColorUtil.isDark(background),
            background = "#" + ColorUtil.toHex(background),
            foreground = "#" + ColorUtil.toHex(EditorColorsManager.getInstance().globalScheme.defaultForeground),
            fontSize = UISettingsUtils.getInstance().scaledEditorFontSize.toDouble(),
        )

    /** Calls [tell] each time it may have changed, until [parent] is disposed. */
    fun whenChanged(parent: Disposable, tell: () -> Unit) {
        val connection = ApplicationManager.getApplication().messageBus.connect(parent)
        connection.subscribe(EditorColorsManager.TOPIC, EditorColorsListener { tell() })
        connection.subscribe(UISettingsListener.TOPIC, UISettingsListener { tell() })
    }
}
