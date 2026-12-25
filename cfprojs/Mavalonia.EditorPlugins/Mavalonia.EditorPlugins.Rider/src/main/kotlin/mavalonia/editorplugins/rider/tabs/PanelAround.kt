package mavalonia.editorplugins.rider.tabs

import com.intellij.ui.components.ActionLink
import com.intellij.ui.components.JBLabel
import com.intellij.ui.components.panels.VerticalLayout
import java.awt.BorderLayout
import java.awt.Component
import java.awt.Container
import java.awt.GridBagLayout
import javax.swing.JPanel
import javax.swing.LayoutFocusTraversalPolicy

/** What Rider has in the tab. It gives the keyboard focus only to components of Swing's, which the canvas isn't. So this is given it, and has the canvas take it. */
internal class PanelAround(private val canvas: EditorCanvas) : JPanel(BorderLayout()) {
    init {
        add(canvas, BorderLayout.CENTER)
        isFocusTraversalPolicyProvider = true
        focusTraversalPolicy = object : LayoutFocusTraversalPolicy() {
            /** Rider asks this for what to give the focus when it shows the tab, such as after closing the one that was shown. */
            override fun getDefaultComponent(container: Container): Component = this@PanelAround
        }
    }

    /** In place of the editor, which has no process that shows it. */
    fun showThatTheProcessEnded(startAnother: () -> Unit) {
        removeAll()
        add(JPanel(GridBagLayout()).apply {
            add(JPanel(VerticalLayout(8)).apply {
                add(JBLabel("Mavalonia's editor process ended soon after it was started. Rider has your text: it's in the text tab too."))
                add(ActionLink("Start it again") { startAnother() })
            })
        })
        revalidate()
        repaint()
    }

    fun showTheEditor() {
        if (canvas.parent == null) {
            removeAll()
            add(canvas, BorderLayout.CENTER)
            revalidate()
        }
        canvas.showTheEditor()
    }

    override fun requestFocus() = canvas.requestFocus()

    override fun requestFocusInWindow(): Boolean = canvas.requestFocusInWindow()
}
