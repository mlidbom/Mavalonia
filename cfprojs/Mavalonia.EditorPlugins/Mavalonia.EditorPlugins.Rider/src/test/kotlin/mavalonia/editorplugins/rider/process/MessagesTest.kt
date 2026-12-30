package mavalonia.editorplugins.rider.process

import junit.framework.TestCase

/** Just what Messages_as_lines_of_JSON of Mavalonia.EditorPlugins.EditorProcess.Specifications has at the other end. */
class MessagesTest : TestCase() {
    private fun assertWritten(line: String, message: MessageToEditorProcess) = assertEquals(line, message.toLine())
    private fun assertRead(message: MessageFromEditorProcess, line: String) = assertEquals(message, MessageFromEditorProcess.ofLine(line))

    fun `test what is written`() {
        assertWritten("""{"kind":"open","editor":1,"text":"one\ntwo","lineBreak":"\r\n","folder":"C:\\docs"}""", MessageToEditorProcess.Open(1, "one\ntwo", "\r\n", "C:\\docs"))
        assertWritten("""{"kind":"open","editor":1,"text":"one","lineBreak":"\n"}""", MessageToEditorProcess.Open(1, "one", "\n", folder = null))
        assertWritten("""{"kind":"words","editor":1,"question":2,"answer":["the","ten"]}""", MessageToEditorProcess.Words(1, 2, listOf("the", "ten")))
        assertWritten("""{"kind":"dictionariesChanged","editor":1}""", MessageToEditorProcess.DictionariesChanged(1))
        assertWritten("""{"kind":"appearance","isDark":true,"background":"#1E1F22","foreground":"#BCBEC4","fontSize":13.5}""", MessageToEditorProcess.Appearance(true, "#1E1F22", "#BCBEC4", 13.5))
        assertWritten("""{"kind":"show","editor":1,"window":123456}""", MessageToEditorProcess.Show(1, 123456))
        assertWritten("""{"kind":"hide","editor":1}""", MessageToEditorProcess.Hide(1))
        assertWritten("""{"kind":"fit","editor":1}""", MessageToEditorProcess.Fit(1))
        assertWritten("""{"kind":"focus","editor":1}""", MessageToEditorProcess.Focus(1))
        assertWritten("""{"kind":"close","editor":1}""", MessageToEditorProcess.Close(1))
        assertWritten("""{"kind":"confirm","editor":1,"edits":5}""", MessageToEditorProcess.Confirm(1, 5))
        assertWritten("""{"kind":"reset","editor":1,"text":"one"}""", MessageToEditorProcess.Reset(1, "one"))
        assertWritten("""{"kind":"maxLineLength","characters":80}""", MessageToEditorProcess.MaxLineLength(80))
        assertWritten("""{"kind":"maxLineLength"}""", MessageToEditorProcess.MaxLineLength(null))
        assertWritten("""{"kind":"maxDiffLines","lines":25}""", MessageToEditorProcess.MaxDiffLines(25))
        assertWritten("""{"kind":"maxDiffLines"}""", MessageToEditorProcess.MaxDiffLines(null))
        assertWritten("""{"kind":"awaitSecondStroke","isAwaited":true}""", MessageToEditorProcess.AwaitSecondStroke(true))
        assertWritten(
            """{"kind":"change","editor":1,"editsBefore":2,"replacements":[{"offset":3,"removedLength":4,"inserted":"five"}],"isUndo":true}""",
            MessageToEditorProcess.Change(1, 2, listOf(Replacement(3, 4, "five")), true),
        )
        assertWritten(
            """{"kind":"firstStrokes","strokes":[{"virtualKey":75,"control":true,"alt":false,"shift":false},{"character":".","control":true,"alt":false,"shift":true}]}""",
            MessageToEditorProcess.FirstStrokes(listOf(FirstStroke(virtualKey = 75, control = true, alt = false, shift = false), FirstStroke(character = ".", control = true, alt = false, shift = true))),
        )
    }

    fun `test what is read`() {
        assertRead(
            MessageFromEditorProcess.Edit(1, 2, listOf(Replacement(3, 4, "five")), 6),
            """{"kind":"edit","changesBefore":2,"replacements":[{"offset":3,"removedLength":4,"inserted":"five"}],"undoStep":6,"editor":1}""",
        )
        assertRead(MessageFromEditorProcess.Focused(1), """{"kind":"focused","editor":1}""")
        assertRead(MessageFromEditorProcess.MouseButton(1, 4), """{"kind":"mouseButton","button":4,"editor":1}""")
        assertRead(MessageFromEditorProcess.OpenFile(1, "a.md", 12, 16), """{"kind":"openFile","path":"a.md","line":12,"lastLine":16,"editor":1}""")
        assertRead(MessageFromEditorProcess.OpenFile(1, "a.md", null, null), """{"kind":"openFile","path":"a.md","line":null,"lastLine":null,"editor":1}""")
        assertRead(MessageFromEditorProcess.OpenWebPage(1, "https://example.org/"), """{"kind":"openWebPage","address":"https://example.org/","editor":1}""")
        assertRead(MessageFromEditorProcess.FindMisspelled(1, 2, listOf("teh", "one")), """{"kind":"findMisspelled","question":2,"words":["teh","one"],"editor":1}""")
        assertRead(MessageFromEditorProcess.GetSuggestions(1, 2, "teh"), """{"kind":"getSuggestions","question":2,"word":"teh","editor":1}""")
        assertRead(MessageFromEditorProcess.AddToDictionary(1, "teh"), """{"kind":"addToDictionary","word":"teh","editor":1}""")
        assertRead(
            MessageFromEditorProcess.Key(1, true, 83, "S", control = true, alt = false, shift = false, time = 1798203600000),
            """{"kind":"key","isPressed":true,"virtualKey":83,"character":"S","control":true,"alt":false,"shift":false,"time":1798203600000,"editor":1}""",
        )
    }

    fun `test any character is written in ASCII, and half an emoji comes through`() {
        val all = (Char.MIN_VALUE..Char.MAX_VALUE).joinToString("")
        val line = MessageToEditorProcess.Open(1, all, "\n", folder = null).toLine()
        assertTrue(line.all { it in ' '..'~' })
        val half = "\uD83D\uDE00".take(1)
        assertRead(MessageFromEditorProcess.Edit(1, 0, listOf(Replacement(0, 0, half)), 1), """{"kind":"edit","changesBefore":0,"replacements":[{"offset":0,"removedLength":0,"inserted":"${'\\'}ud83d"}],"undoStep":1,"editor":1}""")
    }
}
