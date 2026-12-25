package mavalonia.editorplugins.rider.tabs

import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.fileEditor.FileEditorManager
import com.intellij.openapi.fileEditor.OpenFileDescriptor
import com.intellij.openapi.fileEditor.TextEditor
import com.intellij.openapi.fileTypes.INativeFileType
import com.intellij.openapi.fileTypes.UnknownFileType
import com.intellij.openapi.project.Project
import com.intellij.openapi.vfs.LocalFileSystem
import com.intellij.openapi.vfs.VirtualFile
import com.intellij.openapi.wm.StatusBar
import java.nio.file.InvalidPathException
import java.nio.file.Path
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess

/** The file that a link in [document] leads to. Anyone may have written the document, so the file is only ever shown in Rider. */
internal class LinkedFile(private val document: VirtualFile, private val link: MessageFromEditorProcess.OpenFile) {
    private val path: Path? = try {
        document.parent.toNioPath().resolve(link.path).normalize()
    } catch (_: InvalidPathException) { // Anyone may have written it, so it needn't be a path.
        null
    }

    fun openIn(project: Project) = ApplicationManager.getApplication().executeOnPooledThread {
        val file = path?.let { LocalFileSystem.getInstance().refreshAndFindFileByNioFile(it) }
        ApplicationManager.getApplication().invokeLater({ show(file, project) }, project.disposed)
    }

    private fun show(file: VirtualFile?, project: Project) {
        when {
            file == null || file.isDirectory -> StatusBar.Info.set("There is no file ${path ?: link.path}", project)
            !file.canBeShownByRider -> StatusBar.Info.set("Rider can't show $path itself, so the link wasn't opened", project)
            link.line == null -> FileEditorManager.getInstance(project).requestOpenFile(file)
            else -> goTo(link.line, file, project)
        }
    }

    private fun goTo(line: Int, file: VirtualFile, project: Project) {
        OpenFileDescriptor(project, file, line - 1, 0).navigateInEditor(project, true) // Its other ways of navigating may open the file in another program.
        val textEditor = (FileEditorManager.getInstance(project).getSelectedEditor(file) as? TextEditor)?.editor
        if (link.lastLine != null && textEditor != null) LinesToSelect(line, link.lastLine).selectIn(textEditor)
    }

    /** Files of other types Rider opens in another program, which may run them, or it asks the user whether to. */
    private val VirtualFile.canBeShownByRider: Boolean get() = fileType !is INativeFileType && fileType !is UnknownFileType
}
