package mavalonia.editorplugins.rider.settings

import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.components.SerializablePersistentStateComponent
import com.intellij.openapi.components.Service
import com.intellij.openapi.components.SettingsCategory
import com.intellij.openapi.components.State
import com.intellij.openapi.components.Storage
import com.intellij.openapi.components.service
import com.intellij.util.messages.Topic

/** The user's [LineLengthLimit], which Rider keeps with its own settings. */
@Service(Service.Level.APP)
@State(name = "MavaloniaMarkdownEditor", storages = [Storage("mavalonia-markdown-editor.xml")], category = SettingsCategory.PLUGINS)
internal class LineLengthSettings : SerializablePersistentStateComponent<LineLengthLimit>(LineLengthLimit()) {
    var limit: LineLengthLimit
        get() = state
        set(limit) {
            if (limit == state) return
            updateState { limit }
            ApplicationManager.getApplication().messageBus.syncPublisher(changed).run()
        }

    /** Calls [tell] each time the user has changed it, until [parent] is disposed. */
    fun whenChanged(parent: Disposable, tell: () -> Unit) = ApplicationManager.getApplication().messageBus.connect(parent).subscribe(changed, Runnable { tell() })

    companion object {
        val instance: LineLengthSettings get() = service()

        @Topic.AppLevel
        private val changed = Topic("Mavalonia's line length limit has changed", Runnable::class.java)
    }
}
