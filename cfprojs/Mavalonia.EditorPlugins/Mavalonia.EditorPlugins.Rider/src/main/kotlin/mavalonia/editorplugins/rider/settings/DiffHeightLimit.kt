package mavalonia.editorplugins.rider.settings

import com.intellij.util.xmlb.annotations.OptionTag
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/** How high a diff that is shown side by side may be before it's scrolled. [lines] is stored while the limit is off too. */
internal data class DiffHeightLimit(@field:OptionTag @JvmField val isOn: Boolean = true, @field:OptionTag @JvmField val lines: Int = 25) {
    fun toMessage() = MessageToEditorProcess.MaxDiffLines(if (isOn) lines else null)

    companion object {
        /** The same as in Cloyt, which has this setting too. */
        val allowedLines = 5..500
    }
}
