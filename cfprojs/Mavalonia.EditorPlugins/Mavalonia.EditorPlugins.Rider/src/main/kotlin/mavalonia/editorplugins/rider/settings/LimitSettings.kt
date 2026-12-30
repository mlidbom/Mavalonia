package mavalonia.editorplugins.rider.settings

import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.components.SerializablePersistentStateComponent
import com.intellij.util.messages.Topic

/** A limit that the user can set, which Rider stores with its own settings. [changed] is published when they set another. */
internal abstract class LimitSettings<TLimit : Any>(default: TLimit, private val changed: Topic<Runnable>) : SerializablePersistentStateComponent<TLimit>(default) {
    var limit: TLimit
        get() = state
        set(limit) {
            if (limit == state) return
            updateState { limit }
            ApplicationManager.getApplication().messageBus.syncPublisher(changed).run()
        }

    /** Calls [tell] each time the user has changed it, until [parent] is disposed. */
    fun whenChanged(parent: Disposable, tell: () -> Unit) = ApplicationManager.getApplication().messageBus.connect(parent).subscribe(changed, Runnable { tell() })
}
