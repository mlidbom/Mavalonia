package mavalonia.editorplugins.rider.tabs

import com.intellij.ide.plugins.PluginManagerCore
import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.application.ModalityState
import com.intellij.openapi.components.Service
import com.intellij.openapi.components.service
import com.intellij.openapi.extensions.PluginId
import java.nio.file.Path
import java.time.Duration
import java.util.concurrent.ConcurrentLinkedQueue
import mavalonia.editorplugins.rider.keys.Shortcuts
import mavalonia.editorplugins.rider.process.EditorProcess
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.process.MessageToEditorProcess
import mavalonia.editorplugins.rider.settings.DiffHeightSettings
import mavalonia.editorplugins.rider.settings.LineLengthSettings

/** The editors in all the tabs of Rider, which one process shows. */
@Service(Service.Level.APP)
internal class Editors : Disposable {
    private val editors = LinkedHashMap<Int, MarkdownFileEditor>()
    private val received = ConcurrentLinkedQueue<MessageFromEditorProcess>()
    private val shortcuts = Shortcuts(::send, this)
    private val lineLength = LineLengthSettings.instance
    private val diffHeight = DiffHeightSettings.instance
    private var process: EditorProcess? = null
    private var lastNumber = 0
    private var isWaitingForRider = false

    init {
        TextEditorAppearance.whenChanged(this) {
            send(TextEditorAppearance.current)
            editors.values.forEach { it.appearanceChanged() }
        }
        lineLength.whenChanged(this) { send(lineLength.limit.toMessage()) }
        diffHeight.whenChanged(this) { send(diffHeight.limit.toMessage()) }
    }

    /** @return the number of the editor, by which it and the process tell each other of it. */
    fun add(editor: MarkdownFileEditor): Int {
        if (process == null) startAProcess()
        val number = ++lastNumber
        editors[number] = editor
        return number
    }

    fun remove(number: Int) {
        if (editors.remove(number) != null) send(MessageToEditorProcess.Close(number))
    }

    fun send(message: MessageToEditorProcess) {
        process?.send(message)
    }

    /** Has another process show the editors, after the one that did has ended. */
    fun startAnotherProcess() {
        if (process != null) return
        startAProcess()
        editors.values.toList().forEach { it.openAgain() }
    }

    override fun dispose() {
        process?.end()
        process = null
    }

    private fun startAProcess() {
        process = EditorProcess(program, ::receive) { inRider { ended(it) } }
        send(TextEditorAppearance.current)
        send(lineLength.limit.toMessage())
        send(diffHeight.limit.toMessage())
        shortcuts.tellTheFirstStrokes()
    }

    /** The text is Rider's, so all that is lost is what was typed in the last moment, and where the caret was. A process that ended soon may do so again, so then the user decides. */
    private fun ended(process: EditorProcess) {
        if (process !== this.process) return
        this.process = null
        received.clear()
        if (process.age > longEnoughToTryAgain) startAnotherProcess() else editors.values.toList().forEach { it.showThatTheProcessEnded() }
    }

    private fun receive(message: MessageFromEditorProcess) {
        received.add(message)
        inRider(::takeInWhatIsReceived)
    }

    /**
     * Takes in what the process has told, in order. After a key, the rest waits until Rider has done what the key is for: Ctrl+S is to save what was typed before it,
     * and Ctrl+Z not to undo what was typed after it.
     */
    private fun takeInWhatIsReceived() {
        while (!isWaitingForRider) {
            val message = received.poll() ?: return
            val editor = editors[message.editor] ?: continue
            isWaitingForRider = true
            try {
                editor.takeIn(message, shortcuts, ::goOn)
            } catch (e: Throwable) {
                goOn()
                throw e // Rider tells the user of it.
            }
        }
    }

    private fun goOn() {
        isWaitingForRider = false
        if (received.isNotEmpty()) inRider(::takeInWhatIsReceived)
    }

    /** Where Rider lets documents be written: on its UI thread, and not while a dialog is open that has to be closed first. */
    private fun inRider(action: () -> Unit) = ApplicationManager.getApplication().invokeLater(action, ModalityState.nonModal())

    companion object {
        val instance: Editors get() = service()

        private val longEnoughToTryAgain = Duration.ofSeconds(10)

        private val program: Path
            get() = PluginManagerCore.getPlugin(PluginId.getId("mavalonia.editorplugins.rider"))!!.pluginPath.resolve("editor-process/Mavalonia.EditorPlugins.EditorProcess.exe")
    }
}
