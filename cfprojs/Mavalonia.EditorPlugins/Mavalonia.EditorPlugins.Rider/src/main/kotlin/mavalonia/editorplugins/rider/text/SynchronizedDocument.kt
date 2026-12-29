package mavalonia.editorplugins.rider.text

import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/**
 * Rider's end of what keeps the text of an editor the same as that of the document, though both may change at once.
 *
 * It makes an edit of the editor only when the edit was made on the very text that the document has. Otherwise, it ignores the edit: the editor process has yet to take in
 * a change of the document, and sends the edit again after that, rebased onto it.
 */
internal class SynchronizedDocument(private val document: EditedDocument, private val editor: Int, private val send: (MessageToEditorProcess) -> Unit) {
    /** How many changes of the document the editor was told of. */
    private var changes = 0

    /** How many edits of the editor were made in the document. */
    private var edits = 0

    private var isMakingAnEdit = false

    /** Kept here since Rider's undo manager keeps only a weak reference to it. */
    private var undoStep: UndoStep? = null

    init {
        document.whenChanged {
            if (!isMakingAnEdit) {
                changes++
                send(MessageToEditorProcess.Change(editor, edits, listOf(it), document.isUndoingOrRedoing))
            }
        }
    }

    /** Has the editor process make an editor of the text that the document has now, such as after the process has ended and another was started. */
    fun open() {
        changes = 0
        edits = 0
        send(MessageToEditorProcess.Open(editor, document.text, lineBreak = "\n", document.folder, checksSpelling = true)) // Rider's documents have no other line break, whatever their files have.
    }

    fun make(edit: MessageFromEditorProcess.Edit) {
        if (edit.changesBefore != changes) return
        val mayBeWritten = document.requestWriting()
        if (edit.changesBefore != changes) return
        if (!mayBeWritten) return reset()

        isMakingAnEdit = true
        try {
            document.replace(edit.replacements, undoStepOf(edit))
        } catch (e: Throwable) {
            reset() // Some of the edit may be made. The edits after it were made on a text that the document doesn't have.
            throw e
        } finally {
            isMakingAnEdit = false
        }
        edits++
        send(MessageToEditorProcess.Confirm(editor, edits))
    }

    /** Gives the editor the text of the document, in place of its own. */
    private fun reset() {
        changes++
        send(MessageToEditorProcess.Reset(editor, document.text))
    }

    private fun undoStepOf(edit: MessageFromEditorProcess.Edit): UndoStep {
        val step = UndoStep(editor, edit.undoStep)
        if (step != undoStep) undoStep = step
        return undoStep!!
    }

    private data class UndoStep(val editor: Int, val step: Int)
}
