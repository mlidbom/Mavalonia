package mavalonia.editorplugins.rider.settings

import com.intellij.util.xmlb.annotations.OptionTag
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/** How long a line of text may be in the rendered view of the editors. [characters] is kept while the limit is off. */
internal data class LineLengthLimit(@field:OptionTag @JvmField val isOn: Boolean = true, @field:OptionTag @JvmField val characters: Int = 80) {
    fun toMessage() = MessageToEditorProcess.MaxLineLength(if (isOn) characters else null)

    companion object {
        /** The same as in Cloyt, which has this setting too. */
        val allowedCharacters = 20..500
    }
}
