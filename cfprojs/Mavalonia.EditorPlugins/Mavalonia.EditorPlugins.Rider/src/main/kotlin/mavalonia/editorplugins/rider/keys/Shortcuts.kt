package mavalonia.editorplugins.rider.keys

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
import java.awt.event.InputEvent
import java.awt.event.MouseEvent
import javax.swing.Timer
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/** Has Rider do what its keymap says with the keys that are pressed in an editor and that the editor doesn't use. */
internal class Shortcuts(private val send: (MessageToEditorProcess) -> Unit, parent: Disposable) {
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
        IdeEventQueue.getInstance().postEvent(key.asEventIn(canvas))
        EventQueue.invokeLater {
            if (key.isPressed && !key.isAModifierKey) tell(isASecondStrokeAwaited)
            done()
        }
    }

    /** Has Rider treat a click with [button] in an editor as one in [canvas]: by its keymap, 4 goes back and 5 forward. */
    fun dispatch(button: Int, canvas: Component) {
        val down = InputEvent.getMaskForButton(button)
        fun event(id: Int, modifiers: Int) = MouseEvent(canvas, id, System.currentTimeMillis(), modifiers, 1, 1, 1, false, button)
        listOf(event(MouseEvent.MOUSE_PRESSED, down), event(MouseEvent.MOUSE_RELEASED, 0), event(MouseEvent.MOUSE_CLICKED, 0)).forEach(IdeEventQueue.getInstance()::postEvent)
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
