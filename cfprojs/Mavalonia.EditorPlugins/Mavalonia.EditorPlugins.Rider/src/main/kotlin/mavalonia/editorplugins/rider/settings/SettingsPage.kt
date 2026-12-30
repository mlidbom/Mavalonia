package mavalonia.editorplugins.rider.settings

import com.intellij.openapi.options.BoundConfigurable
import com.intellij.openapi.ui.DialogPanel
import com.intellij.ui.dsl.builder.RightGap
import com.intellij.ui.dsl.builder.bindIntText
import com.intellij.ui.dsl.builder.bindSelected
import com.intellij.ui.dsl.builder.columns
import com.intellij.ui.dsl.builder.panel
import com.intellij.ui.dsl.builder.selected

/** Settings > Tools > Mavalonia Markdown Editor. */
internal class SettingsPage : BoundConfigurable("Mavalonia Markdown Editor") {
    private val lineLength = LineLengthSettings.instance
    private val diffHeight = DiffHeightSettings.instance

    override fun createPanel(): DialogPanel = panel {
        row {
            val isOn = checkBox("Wrap lines longer than")
                .bindSelected({ lineLength.limit.isOn }, { lineLength.limit = lineLength.limit.copy(isOn = it) })
                .gap(RightGap.SMALL)
            intTextField(LineLengthLimit.allowedCharacters, keyboardStep = 5)
                .columns(4)
                .bindIntText({ lineLength.limit.characters }, { lineLength.limit = lineLength.limit.copy(characters = it) })
                .enabledIf(isOn.selected)
                .gap(RightGap.SMALL)
            label("characters")
        }
        row {
            val isOn = checkBox("Scroll diffs longer than")
                .bindSelected({ diffHeight.limit.isOn }, { diffHeight.limit = diffHeight.limit.copy(isOn = it) })
                .gap(RightGap.SMALL)
            intTextField(DiffHeightLimit.allowedLines, keyboardStep = 5)
                .columns(4)
                .bindIntText({ diffHeight.limit.lines }, { diffHeight.limit = diffHeight.limit.copy(lines = it) })
                .enabledIf(isOn.selected)
                .gap(RightGap.SMALL)
            label("lines")
        }
    }
}
