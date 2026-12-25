package mavalonia.editorplugins.rider.text

import com.intellij.openapi.Disposable
import com.intellij.openapi.application.runWriteAction
import com.intellij.openapi.command.CommandProcessor
import com.intellij.openapi.command.UndoConfirmationPolicy
import com.intellij.openapi.command.undo.UndoManager
import com.intellij.openapi.editor.Document
import com.intellij.openapi.editor.event.DocumentEvent
import com.intellij.openapi.editor.event.DocumentListener
import com.intellij.openapi.fileEditor.FileDocumentManager
import com.intellij.openapi.project.Project
import com.intellij.openapi.vfs.toNioPathOrNull
import mavalonia.editorplugins.rider.process.Replacement

/** What [SynchronizedDocument] needs of the document that is edited. */
internal interface EditedDocument {
    val text: String

    /** The full path of the folder that its file is in. Null when that isn't one of the file system, such as one in an archive. */
    val folder: String?

    /** Whether what changes the document now is that the user undoes or redoes something. */
    val isUndoingOrRedoing: Boolean

    /** Calls [tell] with each change of the document, once it's made. */
    fun whenChanged(tell: (Replacement) -> Unit)

    /** Whether the document may be written. It may ask the user, such as about a file that is read-only, so the document may have changed afterwards. */
    fun requestWriting(): Boolean

    /** Makes the [replacements], each on the text that those before it have left. Those next to each other of the same [undoStep] are undone together. */
    fun replace(replacements: List<Replacement>, undoStep: Any)
}

internal class DocumentOfRider(private val document: Document, private val project: Project, private val parent: Disposable) : EditedDocument {
    override val text: String get() = document.text

    override val folder: String? get() = FileDocumentManager.getInstance().getFile(document)?.parent?.toNioPathOrNull()?.toString()

    override val isUndoingOrRedoing: Boolean get() = UndoManager.getInstance(project).isUndoOrRedoInProgress

    override fun whenChanged(tell: (Replacement) -> Unit) = document.addDocumentListener(object : DocumentListener {
        override fun documentChanged(event: DocumentEvent) = tell(Replacement(event.offset, event.oldLength, event.newFragment.toString()))
    }, parent)

    override fun requestWriting(): Boolean = FileDocumentManager.getInstance().requestWriting(document, project)

    override fun replace(replacements: List<Replacement>, undoStep: Any) = CommandProcessor.getInstance().executeCommand(
        project,
        { runWriteAction { replacements.forEach { document.replaceString(it.offset, it.offset + it.removedLength, it.inserted) } } },
        "Editing Markdown",
        undoStep,
        UndoConfirmationPolicy.DEFAULT,
        document,
    )
}
