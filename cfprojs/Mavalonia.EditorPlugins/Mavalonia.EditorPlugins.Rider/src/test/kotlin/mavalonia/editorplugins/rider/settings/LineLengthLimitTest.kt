package mavalonia.editorplugins.rider.settings

import com.intellij.configurationStore.deserialize
import com.intellij.configurationStore.serialize
import junit.framework.TestCase
import mavalonia.editorplugins.rider.process.MessageToEditorProcess.MaxLineLength

class LineLengthLimitTest : TestCase() {
    /** As Rider does it. It writes only what isn't the default. */
    private fun savedAndRead(limit: LineLengthLimit): LineLengthLimit = serialize(limit)?.deserialize(LineLengthLimit::class.java) ?: LineLengthLimit()

    fun `test it is on with 80 characters unless the user has set it`() = assertEquals(LineLengthLimit(isOn = true, characters = 80), LineLengthLimit())

    fun `test the editor process is told the characters while it is on`() = assertEquals(MaxLineLength(60), LineLengthLimit(isOn = true, characters = 60).toMessage())
    fun `test the editor process is told that there is no limit while it is off`() = assertEquals(MaxLineLength(null), LineLengthLimit(isOn = false, characters = 60).toMessage())

    fun `test it comes back as it was saved, its characters too while it is off`() {
        for (limit in listOf(LineLengthLimit(), LineLengthLimit(isOn = true, characters = 120), LineLengthLimit(isOn = false, characters = 60))) assertEquals(limit, savedAndRead(limit))
    }
}
