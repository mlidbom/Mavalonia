package mavalonia.editorplugins.rider.tabs

import com.intellij.openapi.editor.Editor
import com.intellij.openapi.editor.ScrollType
import com.intellij.openapi.util.TextRange

/** The lines of a file that a link leads to, to be selected in its text editor, with what is folded in them unfolded. The number of the first line of a file is 1. */
internal class LinesToSelect(private val first: Int, private val last: Int) {
    /** The caret goes to the start, so that that is what is seen of lines that are more than fit in the window. */
    fun selectIn(editor: Editor) {
        val lines = linesIn(editor) ?: return
        unfoldWhatIsFoldedIn(lines, editor)
        editor.caretModel.moveToOffset(lines.startOffset)
        editor.selectionModel.setSelection(lines.startOffset, lines.endOffset)
        editor.scrollingModel.scrollToCaret(ScrollType.CENTER_UP)
    }

    /** The file may be shorter than when the link was written. Null when it's empty. */
    private fun linesIn(editor: Editor): TextRange? {
        val document = editor.document
        val lastOfTheFile = document.lineCount - 1
        if (lastOfTheFile < 0) return null
        return TextRange(document.getLineStartOffset((first - 1).coerceAtMost(lastOfTheFile)), document.getLineEndOffset((last - 1).coerceAtMost(lastOfTheFile)))
    }

    private fun unfoldWhatIsFoldedIn(lines: TextRange, editor: Editor) = editor.foldingModel.runBatchFoldingOperation {
        editor.foldingModel.allFoldRegions.filter { !it.isExpanded && it.textRange.intersectsStrict(lines) }.forEach { it.isExpanded = true }
    }
}
