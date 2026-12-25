package mavalonia.editorplugins.rider.text

import com.intellij.openapi.Disposable
import com.intellij.openapi.actionSystem.ActionManager
import com.intellij.openapi.actionSystem.ActionUpdateThread
import com.intellij.openapi.actionSystem.AnActionEvent
import com.intellij.openapi.editor.Document
import com.intellij.openapi.fileEditor.FileDocumentManager
import com.intellij.openapi.project.DumbAwareAction
import javax.swing.JComponent

/**
 * Saves the document of a tab, by the shortcuts of Rider's action "Save Document". That action itself works only in a text editor. It has Ctrl+S in the keymaps that are like Visual Studio's,
 * where others have "Save All" there.
 */
internal class SavingADocument(private val document: Document) : DumbAwareAction() {
    fun registerIn(tab: JComponent, parent: Disposable) = registerCustomShortcutSet(ActionManager.getInstance().getAction("SaveDocument").shortcutSet, tab, parent)

    override fun actionPerformed(e: AnActionEvent) = FileDocumentManager.getInstance().saveDocument(document)

    override fun getActionUpdateThread(): ActionUpdateThread = ActionUpdateThread.BGT
}
