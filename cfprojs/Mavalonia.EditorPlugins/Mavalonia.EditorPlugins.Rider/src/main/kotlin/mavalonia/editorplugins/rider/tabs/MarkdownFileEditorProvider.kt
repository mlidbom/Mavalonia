package mavalonia.editorplugins.rider.tabs

import com.intellij.openapi.fileEditor.FileDocumentManager
import com.intellij.openapi.fileEditor.FileEditor
import com.intellij.openapi.fileEditor.FileEditorPolicy
import com.intellij.openapi.fileEditor.FileEditorProvider
import com.intellij.openapi.project.DumbAware
import com.intellij.openapi.project.Project
import com.intellij.openapi.vfs.VirtualFile

/** Opens Markdown files with Mavalonia, in a tab before those of Rider's own editors. */
internal class MarkdownFileEditorProvider : FileEditorProvider, DumbAware {
    override fun accept(project: Project, file: VirtualFile): Boolean = file.isInLocalFileSystem && endings.any { file.name.endsWith(it, ignoreCase = true) }

    override fun acceptRequiresReadAction(): Boolean = false

    override fun createEditor(project: Project, file: VirtualFile): FileEditor = MarkdownFileEditor(project, file, FileDocumentManager.getInstance().getDocument(file)!!)

    override fun getEditorTypeId(): String = "mavalonia-markdown-editor"

    override fun getPolicy(): FileEditorPolicy = FileEditorPolicy.PLACE_BEFORE_DEFAULT_EDITOR

    private companion object {
        val endings = listOf(".md", ".markdown", ".md.txt")
    }
}
