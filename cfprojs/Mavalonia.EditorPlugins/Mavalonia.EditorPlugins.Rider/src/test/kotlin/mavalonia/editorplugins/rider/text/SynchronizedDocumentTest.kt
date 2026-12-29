package mavalonia.editorplugins.rider.text

import junit.framework.TestCase
import mavalonia.editorplugins.rider.process.EditorProcess
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.process.MessageToEditorProcess
import mavalonia.editorplugins.rider.process.Replacement

/** Rider's end of keeping the two texts the same. The other end is specified in Mavalonia.EditorPlugins.EditorProcess.Specifications. */
class SynchronizedDocumentTest : TestCase() {
    private class DocumentInMemory(override var text: String) : EditedDocument {
        private var tell: (Replacement) -> Unit = {}
        val undoSteps = mutableListOf<Any>()
        var whenWritingIsRequested: () -> Boolean = { true }
        override var isUndoingOrRedoing = false
        override val folder = "C:\\docs"

        override fun whenChanged(tell: (Replacement) -> Unit) {
            this.tell = tell
        }

        override fun requestWriting() = whenWritingIsRequested()

        /** As Rider's, it refuses a text with a carriage return. */
        override fun replace(replacements: List<Replacement>, undoStep: Any) = replacements.forEach {
            require('\r' !in it.inserted) { "Wrong line separators" }
            change(it)
            undoSteps += undoStep
        }

        fun change(replacement: Replacement) {
            text = text.replaceRange(replacement.offset, replacement.offset + replacement.removedLength, replacement.inserted)
            tell(replacement)
        }
    }

    private val sent = mutableListOf<MessageToEditorProcess>()
    private val document = DocumentInMemory("one two")
    private val synchronized = SynchronizedDocument(document, 1, sent::add)

    private fun edit(changesBefore: Int, vararg replacements: Replacement, undoStep: Int = 1) = synchronized.make(MessageFromEditorProcess.Edit(1, changesBefore, replacements.toList(), undoStep))

    fun `test it's opened with the text, whose line breaks are line feeds, and with the folder of its file`() {
        synchronized.open()
        assertEquals(listOf(MessageToEditorProcess.Open(1, "one two", "\n", "C:\\docs", checksSpelling = true)), sent)
    }

    fun `test an edit is made in the document and confirmed, and is not told of as a change`() {
        edit(0, Replacement(0, 3, "1"), Replacement(2, 3, "2"))
        assertEquals("1 2", document.text)
        assertEquals(listOf(MessageToEditorProcess.Confirm(1, 1)), sent)
    }

    fun `test a change made elsewhere is told of, with how many edits were made before it`() {
        edit(0, Replacement(0, 0, "x"))
        document.change(Replacement(1, 3, "1"))
        assertEquals(MessageToEditorProcess.Change(1, 1, listOf(Replacement(1, 3, "1")), isUndo = false), sent.last())
    }

    fun `test a change made by undoing is told of as one`() {
        document.isUndoingOrRedoing = true
        document.change(Replacement(0, 3, "1"))
        assertEquals(MessageToEditorProcess.Change(1, 0, listOf(Replacement(0, 3, "1")), isUndo = true), sent.last())
    }

    fun `test an edit of a text that has changed since is ignored, until it comes again made on the change`() {
        document.change(Replacement(0, 0, "zero "))
        sent.clear()
        edit(0, Replacement(3, 0, "!"))
        assertEquals("zero one two", document.text)
        assertEquals(emptyList<MessageToEditorProcess>(), sent)
        edit(1, Replacement(8, 0, "!"))
        assertEquals("zero one! two", document.text)
    }

    fun `test edits of the same undo step are undone together, and others not`() {
        edit(0, Replacement(0, 0, "a"), undoStep = 1)
        edit(0, Replacement(1, 0, "b"), undoStep = 1)
        edit(0, Replacement(2, 0, "c"), undoStep = 2)
        assertSame("Rider keeps only a weak reference to it.", document.undoSteps[0], document.undoSteps[1])
        assertFalse(document.undoSteps[1] == document.undoSteps[2])
    }

    fun `test an edit of a document that can't be written gives the editor the text of the document, and those made before it knew are ignored`() {
        document.whenWritingIsRequested = { false }
        edit(0, Replacement(0, 0, "a"))
        assertEquals(listOf(MessageToEditorProcess.Reset(1, "one two")), sent)
        document.whenWritingIsRequested = { true }
        edit(0, Replacement(1, 0, "b"))
        assertEquals("one two", document.text)
        edit(1, Replacement(0, 0, "c"))
        assertEquals("cone two", document.text)
    }

    fun `test an edit is ignored when the document changes while the user is asked whether to write it`() {
        document.whenWritingIsRequested = { document.change(Replacement(0, 3, "1")); true }
        edit(0, Replacement(3, 0, "!"))
        assertEquals("1 two", document.text)
    }

    fun `test an edit that fails gives the editor the text that the document has then, and those made before it knew are ignored`() {
        try {
            edit(0, Replacement(0, 0, "a"), Replacement(1, 0, "\r\n"))
            fail("It's to be seen that it failed.")
        } catch (_: IllegalArgumentException) {
        }
        assertEquals(listOf(MessageToEditorProcess.Reset(1, "aone two")), sent)
        edit(0, Replacement(5, 0, "b"))
        assertEquals("aone two", document.text)
        edit(1, Replacement(8, 0, "c"))
        assertEquals("aone twoc", document.text)
    }
}
