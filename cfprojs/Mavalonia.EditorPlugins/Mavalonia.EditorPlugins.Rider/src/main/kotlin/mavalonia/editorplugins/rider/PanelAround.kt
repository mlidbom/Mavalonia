package mavalonia.editorplugins.rider

import java.awt.BorderLayout
import java.awt.Component
import java.awt.Container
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

    override fun requestFocus() = canvas.requestFocus()

    override fun requestFocusInWindow(): Boolean = canvas.requestFocusInWindow()
}
