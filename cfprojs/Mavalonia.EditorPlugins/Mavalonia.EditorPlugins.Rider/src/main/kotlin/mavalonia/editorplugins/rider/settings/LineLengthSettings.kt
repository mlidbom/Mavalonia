package mavalonia.editorplugins.rider.settings

import com.intellij.openapi.components.Service
import com.intellij.openapi.components.SettingsCategory
import com.intellij.openapi.components.State
import com.intellij.openapi.components.Storage
import com.intellij.openapi.components.service
import com.intellij.util.messages.Topic

/** The user's [LineLengthLimit]. */
@Service(Service.Level.APP)
@State(name = "MavaloniaMarkdownEditor", storages = [Storage("mavalonia-markdown-editor.xml")], category = SettingsCategory.PLUGINS)
internal class LineLengthSettings : LimitSettings<LineLengthLimit>(LineLengthLimit(), changed) {
    companion object {
        val instance: LineLengthSettings get() = service()

        @Topic.AppLevel
        private val changed = Topic("Mavalonia's line length limit has changed", Runnable::class.java)
    }
}
