package mavalonia.editorplugins.rider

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
import com.intellij.ui.components.JBLabel
import java.awt.BorderLayout
import java.beans.PropertyChangeListener
import javax.swing.JComponent
import javax.swing.JPanel
import javax.swing.SwingConstants

/** The tab in which a Markdown file is edited with Mavalonia. */
internal class MarkdownFileEditor(project: Project, private val file: VirtualFile, private val document: Document) : UserDataHolderBase(), FileEditor, DocumentReferenceProvider {
    private val editors = Editors.instance
    private val number = editors.open(this, document.text)
    private val synchronizedDocument = SynchronizedDocument(document, project, number, editors::send, this)
    val canvas = EditorCanvas(number, editors::send)

    /** Rider gives the focus only to a component of Swing's, which the canvas isn't. */
    private val panel = object : JPanel(BorderLayout()) {
        override fun requestFocus() = canvas.requestFocus()
        override fun requestFocusInWindow(): Boolean = canvas.requestFocusInWindow()
    }

    init {
        panel.add(canvas, BorderLayout.CENTER)
        SavingADocument(document).registerIn(panel, this)
    }

    fun takeIn(message: MessageFromEditorProcess) {
        when (message) {
            is MessageFromEditorProcess.Edit -> synchronizedDocument.make(message)
            is MessageFromEditorProcess.Focused -> if (!canvas.isFocusOwner) canvas.requestFocus()
            is MessageFromEditorProcess.Key -> error("Keys are for the shortcuts, not for the tab.")
        }
    }

    fun tellThatTheProcessEnded() {
        panel.removeAll()
        panel.add(JBLabel("Mavalonia's editor process has ended. Nothing you typed is lost: go on in the text tab, or close this file and open it again.", SwingConstants.CENTER))
        panel.revalidate()
        panel.repaint()
    }

    override fun dispose() = editors.close(number)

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
