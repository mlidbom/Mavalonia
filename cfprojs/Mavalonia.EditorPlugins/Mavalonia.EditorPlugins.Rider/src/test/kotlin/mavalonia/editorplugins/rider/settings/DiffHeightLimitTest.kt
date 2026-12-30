package mavalonia.editorplugins.rider.settings

import com.intellij.configurationStore.deserialize
import com.intellij.configurationStore.serialize
import junit.framework.TestCase
import mavalonia.editorplugins.rider.process.MessageToEditorProcess.MaxDiffLines

class DiffHeightLimitTest : TestCase() {
    /** As Rider does it. It writes only what isn't the default. */
    private fun savedAndRead(limit: DiffHeightLimit): DiffHeightLimit = serialize(limit)?.deserialize(DiffHeightLimit::class.java) ?: DiffHeightLimit()

    fun `test it is on with 25 lines unless the user has set it`() = assertEquals(DiffHeightLimit(isOn = true, lines = 25), DiffHeightLimit())

    fun `test the editor process is told the lines while it is on`() = assertEquals(MaxDiffLines(40), DiffHeightLimit(isOn = true, lines = 40).toMessage())
    fun `test the editor process is told that there is no limit while it is off`() = assertEquals(MaxDiffLines(null), DiffHeightLimit(isOn = false, lines = 40).toMessage())

    fun `test it comes back as it was saved, its lines too while it is off`() {
        for (limit in listOf(DiffHeightLimit(), DiffHeightLimit(isOn = true, lines = 60), DiffHeightLimit(isOn = false, lines = 10))) assertEquals(limit, savedAndRead(limit))
    }
}
