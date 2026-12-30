package mavalonia.editorplugins.rider.settings

import com.intellij.openapi.components.Service
import com.intellij.openapi.components.SettingsCategory
import com.intellij.openapi.components.State
import com.intellij.openapi.components.Storage
import com.intellij.openapi.components.service
import com.intellij.util.messages.Topic

/** The user's [DiffHeightLimit]. */
@Service(Service.Level.APP)
@State(name = "MavaloniaMarkdownEditorDiffs", storages = [Storage("mavalonia-markdown-editor.xml")], category = SettingsCategory.PLUGINS)
internal class DiffHeightSettings : LimitSettings<DiffHeightLimit>(DiffHeightLimit(), changed) {
    companion object {
        val instance: DiffHeightSettings get() = service()

        @Topic.AppLevel
        private val changed = Topic("Mavalonia's limit for how high a diff is has changed", Runnable::class.java)
    }
}
