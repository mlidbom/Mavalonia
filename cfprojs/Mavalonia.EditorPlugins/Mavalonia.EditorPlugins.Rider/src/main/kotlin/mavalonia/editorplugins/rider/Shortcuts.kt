package mavalonia.editorplugins.rider

import com.intellij.ide.IdeEventQueue
import com.intellij.openapi.Disposable
import com.intellij.openapi.actionSystem.KeyboardShortcut
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.keymap.Keymap
import com.intellij.openapi.keymap.KeymapManager
import com.intellij.openapi.keymap.KeymapManagerListener
import com.intellij.openapi.keymap.impl.KeyState
import java.awt.Component
import java.awt.EventQueue
import javax.swing.Timer

/** Has Rider do what its keymap says with the keys that are pressed in an editor and that the editor doesn't use. */
internal class Shortcuts(private val send: (MessageToEditorProcess) -> Unit, parent: Disposable) {
    /** Whether Rider hasn't yet done what the last key is for. */
    var isDispatchingAKey = false
        private set

    /** Rider stops waiting for the second stroke of a shortcut after a while, and tells nobody. */
    private val waiting = Timer(100) { if (!isASecondStrokeAwaited) tell(false) }

    init {
        ApplicationManager.getApplication().messageBus.connect(parent).subscribe(KeymapManagerListener.TOPIC, object : KeymapManagerListener {
            override fun activeKeymapChanged(keymap: Keymap?) = tellTheFirstStrokes()
            override fun shortcutsChanged(keymap: Keymap, actionIds: Collection<String>, fromSettings: Boolean) = tellTheFirstStrokes()
        })
    }

    /** Has Rider treat the key as one pressed in [canvas], and calls [done] after what it does then. */
    fun dispatch(key: MessageFromEditorProcess.Key, canvas: Component, done: () -> Unit) {
        isDispatchingAKey = true
        IdeEventQueue.getInstance().postEvent(key.asEventIn(canvas))
        EventQueue.invokeLater {
            isDispatchingAKey = false
            if (key.isPressed && !key.isAModifierKey) tell(isASecondStrokeAwaited)
            done()
        }
    }

    fun tellTheFirstStrokes() {
        ApplicationManager.getApplication().executeOnPooledThread {
            val keymap = KeymapManager.getInstance().activeKeymap
            val firstStrokes = keymap.actionIdList.asSequence()
                .flatMap { keymap.getShortcuts(it).asSequence() }
                .filterIsInstance<KeyboardShortcut>()
                .filter { it.secondKeyStroke != null }
                .mapNotNull { it.firstKeyStroke.asFirstStroke }
                .distinct()
            send(MessageToEditorProcess.FirstStrokes(firstStrokes.toList()))
        }
    }

    private val isASecondStrokeAwaited: Boolean get() = IdeEventQueue.getInstance().keyEventDispatcher.state == KeyState.STATE_WAIT_FOR_SECOND_KEYSTROKE

    private fun tell(isASecondStrokeAwaited: Boolean) {
        send(MessageToEditorProcess.AwaitSecondStroke(isASecondStrokeAwaited))
        if (isASecondStrokeAwaited) waiting.start() else waiting.stop()
    }
}
