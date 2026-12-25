package mavalonia.editorplugins.rider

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

/**
 * Rider's end of what keeps the text of an editor the same as that of the document, though both may change at once.
 *
 * It makes an edit of the editor only when the edit was made on the very text that the document has. Otherwise, it ignores the edit: the editor process has yet to take in
 * a change of the document, and sends the edit again after that, rebased onto it.
 */
internal class SynchronizedDocument(
    private val document: Document,
    private val project: Project,
    private val editor: Int,
    private val send: (MessageToEditorProcess) -> Unit,
    parent: Disposable,
) {
    /** How many changes of the document the editor was told of. */
    private var changes = 0

    /** How many edits of the editor were made in the document. */
    private var edits = 0

    private var isMakingAnEdit = false

    /** Kept here since the undo manager keeps only a weak reference to it. */
    private var undoStep: UndoStep? = null

    init {
        document.addDocumentListener(object : DocumentListener {
            override fun documentChanged(event: DocumentEvent) = tellOf(event)
        }, parent)
    }

    private fun tellOf(change: DocumentEvent) {
        if (isMakingAnEdit) return
        changes++
        val replacement = Replacement(change.offset, change.oldLength, change.newFragment.toString())
        send(MessageToEditorProcess.Change(editor, edits, listOf(replacement), UndoManager.getInstance(project).isUndoOrRedoInProgress))
    }

    fun make(edit: MessageFromEditorProcess.Edit) {
        if (edit.changesBefore != changes) return

        if (!FileDocumentManager.getInstance().requestWriting(document, project)) {
            changes++
            send(MessageToEditorProcess.Reset(editor, document.text))
            return
        }

        isMakingAnEdit = true
        try {
            CommandProcessor.getInstance().executeCommand(
                project,
                { runWriteAction { edit.replacements.forEach { document.replaceString(it.offset, it.offset + it.removedLength, it.inserted) } } },
                "Editing Markdown",
                undoStepOf(edit),
                UndoConfirmationPolicy.DEFAULT,
                document,
            )
        } finally {
            isMakingAnEdit = false
        }
        edits++
        send(MessageToEditorProcess.Confirm(editor, edits))
    }

    /** Commands next to each other with the same are undone together. */
    private fun undoStepOf(edit: MessageFromEditorProcess.Edit): UndoStep {
        val step = UndoStep(editor, edit.undoStep)
        if (step != undoStep) undoStep = step
        return undoStep!!
    }

    private data class UndoStep(val editor: Int, val step: Int)
}
