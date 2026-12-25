package mavalonia.editorplugins.rider

import com.intellij.ide.plugins.PluginManagerCore
import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.application.ModalityState
import com.intellij.openapi.components.Service
import com.intellij.openapi.components.service
import com.intellij.openapi.extensions.PluginId
import java.awt.EventQueue
import java.nio.file.Path
import java.util.concurrent.ConcurrentLinkedQueue

/** The editors in all the tabs of Rider, which one process shows. */
@Service(Service.Level.APP)
internal class Editors : Disposable {
    private val editors = HashMap<Int, MarkdownFileEditor>()
    private val received = ConcurrentLinkedQueue<MessageFromEditorProcess>()
    private val shortcuts = Shortcuts(::send, this)
    private var process: EditorProcess? = null
    private var lastNumber = 0

    /** @return the number of the editor, by which it and the process tell each other of it. */
    fun open(editor: MarkdownFileEditor, text: String): Int {
        if (process == null) start()
        val number = ++lastNumber
        editors[number] = editor
        send(MessageToEditorProcess.Open(number, text))
        return number
    }

    fun close(number: Int) {
        if (editors.remove(number) != null) send(MessageToEditorProcess.Close(number))
    }

    fun send(message: MessageToEditorProcess) {
        process?.send(message)
    }

    override fun dispose() {
        process?.end()
        process = null
    }

    private fun start() {
        process = EditorProcess(program, ::receive, ::ended)
        shortcuts.tellTheFirstStrokes()
    }

    private fun receive(message: MessageFromEditorProcess) {
        received.add(message)
        takeInWhatIsReceived()
    }

    private fun takeInWhatIsReceived() = ApplicationManager.getApplication().invokeLater(::takeInUpToTheNextKey, ModalityState.nonModal())

    /**
     * Takes in what the process has told, in order. After a key, the rest waits until Rider has done what the key is for: Ctrl+S is to save what was typed before it,
     * and Ctrl+Z not to undo what was typed after it.
     */
    private fun takeInUpToTheNextKey() {
        while (!shortcuts.isDispatchingAKey) {
            val message = received.poll() ?: return
            val editor = editors[message.editor] ?: continue
            if (message is MessageFromEditorProcess.Key) {
                shortcuts.dispatch(message, editor.canvas) { takeInWhatIsReceived() }
            } else {
                editor.takeIn(message)
            }
        }
    }

    private fun ended() = EventQueue.invokeLater {
        if (process == null) return@invokeLater
        process = null
        editors.values.toList().forEach { it.tellThatTheProcessEnded() }
        editors.clear()
    }

    companion object {
        val instance: Editors get() = service()

        private val program: Path
            get() = PluginManagerCore.getPlugin(PluginId.getId("mavalonia.editorplugins.rider"))!!.pluginPath.resolve("editor-process/Mavalonia.EditorPlugins.EditorProcess.exe")
    }
}
