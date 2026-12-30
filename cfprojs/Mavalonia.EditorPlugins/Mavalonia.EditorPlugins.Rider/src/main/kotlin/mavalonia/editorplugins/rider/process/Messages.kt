package mavalonia.editorplugins.rider.process

import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable
import kotlinx.serialization.json.Json

/*
 * What Rider and the editor process tell each other, each message as a line of JSON. The other end, which says what each message means, is
 * MessageFromIde and MessageToIde of Mavalonia.EditorPlugins.EditorProcess.Protocol.
 */

/** A stretch of a text and what is put in its place. */
@Serializable
internal data class Replacement(val offset: Int, val removedLength: Int, val inserted: String)

/** The first stroke of a shortcut. Its key is said by the number that Windows gives it, or else by the character that it types. */
@Serializable
internal data class FirstStroke(val virtualKey: Int? = null, val character: String? = null, val control: Boolean, val alt: Boolean, val shift: Boolean)

@Serializable
internal sealed interface MessageToEditorProcess {
    @Serializable @SerialName("open") data class Open(val editor: Int, val text: String, val lineBreak: String, val folder: String?) : MessageToEditorProcess
    @Serializable @SerialName("show") data class Show(val editor: Int, val window: Long) : MessageToEditorProcess
    @Serializable @SerialName("hide") data class Hide(val editor: Int) : MessageToEditorProcess
    @Serializable @SerialName("fit") data class Fit(val editor: Int) : MessageToEditorProcess
    @Serializable @SerialName("focus") data class Focus(val editor: Int) : MessageToEditorProcess
    @Serializable @SerialName("close") data class Close(val editor: Int) : MessageToEditorProcess
    @Serializable @SerialName("change") data class Change(val editor: Int, val editsBefore: Int, val replacements: List<Replacement>, val isUndo: Boolean) : MessageToEditorProcess
    @Serializable @SerialName("confirm") data class Confirm(val editor: Int, val edits: Int) : MessageToEditorProcess
    @Serializable @SerialName("reset") data class Reset(val editor: Int, val text: String) : MessageToEditorProcess
    @Serializable @SerialName("words") data class Words(val editor: Int, val question: Int, val answer: List<String>) : MessageToEditorProcess
    @Serializable @SerialName("dictionariesChanged") data class DictionariesChanged(val editor: Int) : MessageToEditorProcess
    @Serializable @SerialName("appearance") data class Appearance(val isDark: Boolean, val background: String, val foreground: String, val fontSize: Double) : MessageToEditorProcess
    @Serializable @SerialName("maxLineLength") data class MaxLineLength(val characters: Int?) : MessageToEditorProcess
    @Serializable @SerialName("maxDiffLines") data class MaxDiffLines(val lines: Int?) : MessageToEditorProcess
    @Serializable @SerialName("firstStrokes") data class FirstStrokes(val strokes: List<FirstStroke>) : MessageToEditorProcess
    @Serializable @SerialName("awaitSecondStroke") data class AwaitSecondStroke(val isAwaited: Boolean) : MessageToEditorProcess

    /** In ASCII: half a surrogate pair, which a text may have, can't be written in UTF-8. */
    fun toLine(): String = json.encodeToString(serializer(), this).replace(notAscii) { "\\u%04x".format(it.value[0].code) }
}

@Serializable
internal sealed interface MessageFromEditorProcess {
    val editor: Int

    @Serializable @SerialName("edit") data class Edit(override val editor: Int, val changesBefore: Int, val replacements: List<Replacement>, val undoStep: Int) : MessageFromEditorProcess
    @Serializable @SerialName("focused") data class Focused(override val editor: Int) : MessageFromEditorProcess

    @Serializable @SerialName("key") data class Key(
        override val editor: Int,
        val isPressed: Boolean,
        val virtualKey: Int,
        val character: String?,
        val control: Boolean,
        val alt: Boolean,
        val shift: Boolean,
        val time: Long,
    ) : MessageFromEditorProcess

    @Serializable @SerialName("mouseButton") data class MouseButton(override val editor: Int, val button: Int) : MessageFromEditorProcess
    @Serializable @SerialName("openFile") data class OpenFile(override val editor: Int, val path: String, val line: Int?, val lastLine: Int?) : MessageFromEditorProcess
    @Serializable @SerialName("openWebPage") data class OpenWebPage(override val editor: Int, val address: String) : MessageFromEditorProcess
    @Serializable @SerialName("findMisspelled") data class FindMisspelled(override val editor: Int, val question: Int, val words: List<String>) : MessageFromEditorProcess
    @Serializable @SerialName("getSuggestions") data class GetSuggestions(override val editor: Int, val question: Int, val word: String) : MessageFromEditorProcess
    @Serializable @SerialName("addToDictionary") data class AddToDictionary(override val editor: Int, val word: String) : MessageFromEditorProcess

    companion object {
        fun ofLine(line: String): MessageFromEditorProcess = json.decodeFromString(serializer(), line)
    }
}

private val json = Json { classDiscriminator = "kind"; encodeDefaults = false; explicitNulls = false }
private val notAscii = Regex("[^ -~]")
