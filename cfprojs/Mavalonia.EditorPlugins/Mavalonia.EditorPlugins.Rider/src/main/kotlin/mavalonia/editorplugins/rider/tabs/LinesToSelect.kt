package mavalonia.editorplugins.rider.tabs

import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.editor.Editor
import com.intellij.openapi.editor.FoldRegion
import com.intellij.openapi.editor.ScrollType
import com.intellij.openapi.editor.event.SelectionEvent
import com.intellij.openapi.editor.event.SelectionListener
import com.intellij.openapi.editor.ex.FoldingListener
import com.intellij.openapi.editor.ex.FoldingModelEx
import com.intellij.openapi.editor.ex.util.EditorUtil
import com.intellij.openapi.util.Disposer
import com.intellij.openapi.util.TextRange

/** The lines of a file that a link leads to, to be selected in its text editor, with what is folded in them unfolded. The number of the first line of a file is 1. */
internal class LinesToSelect(private val first: Int, private val last: Int) {
    /** The caret goes to the start, so that that is what is seen of lines that are more than fit in the window. */
    fun selectIn(editor: Editor) {
        val lines = linesIn(editor) ?: return
        editor.unfold(editor.foldingModel.allFoldRegions.filter { it.isIn(lines) })
        editor.caretModel.moveToOffset(lines.startOffset)
        editor.selectionModel.setSelection(lines.startOffset, lines.endOffset)
        editor.scrollingModel.scrollToCaret(ScrollType.CENTER_UP)
        unfoldWhatIsFoundLaterIn(lines, editor)
    }

    /** The file may be shorter than when the link was written. Null when it's empty. */
    private fun linesIn(editor: Editor): TextRange? {
        val document = editor.document
        val lastOfTheFile = document.lineCount - 1
        if (lastOfTheFile < 0) return null
        return TextRange(document.getLineStartOffset((first - 1).coerceAtMost(lastOfTheFile)), document.getLineEndOffset((last - 1).coerceAtMost(lastOfTheFile)))
    }

    /**
     * Rider finds what can be folded only a while after it has opened a file, and folds some of it at once, such as regions. So what it finds is unfolded too, as long as
     * the lines stay selected. What the user folds stays folded, since it was found before that.
     */
    private fun unfoldWhatIsFoundLaterIn(lines: TextRange, editor: Editor) {
        val foldingModel = editor.foldingModel as? FoldingModelEx ?: return
        val found = foldingModel.allFoldRegions.toHashSet()
        val whileTheLinesAreSelected = Disposer.newDisposable("Mavalonia: the lines of a link are selected")
        EditorUtil.disposeWithEditor(editor, whileTheLinesAreSelected)

        editor.selectionModel.addSelectionListener(object : SelectionListener {
            override fun selectionChanged(e: SelectionEvent) {
                if (e.newRange != lines) Disposer.dispose(whileTheLinesAreSelected)
            }
        }, whileTheLinesAreSelected)

        foldingModel.addListener(object : FoldingListener {
            override fun onFoldProcessingEnd() {
                val foundNow = foldingModel.allFoldRegions.filter { found.add(it) && it.isIn(lines) }
                if (foundNow.any { !it.isExpanded }) ApplicationManager.getApplication().invokeLater { if (!editor.isDisposed) editor.unfold(foundNow) } // Rider is still folding now.
            }
        }, whileTheLinesAreSelected)
    }

    private fun FoldRegion.isIn(lines: TextRange) = textRange.intersectsStrict(lines)

    private fun Editor.unfold(regions: List<FoldRegion>) = foldingModel.runBatchFoldingOperation { regions.filter { it.isValid }.forEach { it.isExpanded = true } }
}
