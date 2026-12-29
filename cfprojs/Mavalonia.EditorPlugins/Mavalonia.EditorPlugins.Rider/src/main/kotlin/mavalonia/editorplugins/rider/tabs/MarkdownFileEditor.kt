package mavalonia.editorplugins.rider.tabs

import com.intellij.ide.BrowserUtil
import com.intellij.openapi.command.undo.DocumentReference
import com.intellij.openapi.command.undo.DocumentReferenceManager
import com.intellij.openapi.command.undo.DocumentReferenceProvider
import com.intellij.openapi.editor.Document
import com.intellij.openapi.fileEditor.FileDocumentManager
import com.intellij.openapi.fileEditor.FileEditor
import com.intellij.openapi.fileEditor.FileEditorState
import com.intellij.openapi.project.Project
import com.intellij.openapi.util.UserDataHolderBase
import com.intellij.openapi.vfs.VirtualFile
import java.beans.PropertyChangeListener
import javax.swing.JComponent
import mavalonia.editorplugins.rider.keys.Shortcuts
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.spelling.SpellingResponder
import mavalonia.editorplugins.rider.text.DocumentOfRider
import mavalonia.editorplugins.rider.text.SavingADocument
import mavalonia.editorplugins.rider.text.SynchronizedDocument

/** The tab in which a Markdown file is edited with Mavalonia. */
internal class MarkdownFileEditor(private val project: Project, private val file: VirtualFile, private val document: Document) : UserDataHolderBase(), FileEditor, DocumentReferenceProvider {
    private val editors = Editors.instance
    private val number = editors.add(this)
    private val synchronizedDocument = SynchronizedDocument(DocumentOfRider(document, project, this), number, editors::send)
    private val canvas = EditorCanvas(number, editors::send)
    private val panel = PanelAround(canvas)
    private val words = SpellingResponder(project, number, editors::send, this)

    init {
        SavingADocument(document).registerIn(panel, this)
        synchronizedDocument.open()
    }

    /** Goes on in another editor process, after the one that showed the editor has ended. */
    fun openAgain() {
        words.dropPendingQuestions()
        synchronizedDocument.open()
        panel.showTheEditor()
    }

    fun showThatTheProcessEnded() = panel.showThatTheProcessEnded(editors::startAnotherProcess)

    /** Calls [done] once Rider has done what the message is for. */
    fun takeIn(message: MessageFromEditorProcess, shortcuts: Shortcuts, done: () -> Unit) {
        when (message) {
            is MessageFromEditorProcess.Key -> return shortcuts.dispatch(message, canvas, done)
            is MessageFromEditorProcess.MouseButton -> shortcuts.dispatch(message.button, canvas)
            is MessageFromEditorProcess.Edit -> synchronizedDocument.make(message)
            is MessageFromEditorProcess.Focused -> if (!canvas.isFocusOwner) canvas.requestFocus()
            is MessageFromEditorProcess.OpenFile -> LinkedFile(file, message).openIn(project)
            is MessageFromEditorProcess.OpenWebPage -> BrowserUtil.browse(message.address)
            is MessageFromEditorProcess.FindMisspelled -> words.answer(message)
            is MessageFromEditorProcess.GetSuggestions -> words.answer(message)
            is MessageFromEditorProcess.AddToDictionary -> words.addToDictionary(message.word, panel)
        }
        done()
    }

    fun appearanceChanged() {
        canvas.background = TextEditorAppearance.background
    }

    override fun dispose() = editors.remove(number)

    override fun getComponent(): JComponent = panel
    override fun getPreferredFocusedComponent(): JComponent = panel
    override fun getName(): String = "Mavalonia"
    override fun getFile(): VirtualFile = file
    override fun isValid(): Boolean = file.isValid
    override fun isModified(): Boolean = FileDocumentManager.getInstance().isFileModified(file)
    override fun setState(state: FileEditorState) {}
    override fun addPropertyChangeListener(listener: PropertyChangeListener) {}
    override fun removePropertyChangeListener(listener: PropertyChangeListener) {}

    /** What Rider undoes when the user undoes in this tab: what was done to the document, wherever that was. */
    override fun getDocumentReferences(): Collection<DocumentReference> = listOf(DocumentReferenceManager.getInstance().create(document))
}
