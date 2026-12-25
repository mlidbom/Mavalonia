package mavalonia.editorplugins.rider

import com.sun.jna.Native
import com.sun.jna.Pointer
import java.awt.Canvas
import java.awt.Color
import java.awt.event.ComponentAdapter
import java.awt.event.ComponentEvent
import java.awt.event.FocusAdapter
import java.awt.event.FocusEvent
import java.awt.event.KeyEvent
import javax.swing.SwingUtilities

/**
 * The part of a tab that the editor process shows an editor in. It has a window of its own, which the window of the editor is embedded in.
 *
 * To Java, it has the keyboard focus while the editor has. So Rider takes the tab for the one that the user works in, and has its shortcuts do what they do there.
 * When Java gives the focus to something else, it takes it from the editor by itself.
 */
internal class EditorCanvas(private val editor: Int, private val send: (MessageToEditorProcess) -> Unit) : Canvas() {
    init {
        background = Color.WHITE
        ignoreRepaint = true
        focusTraversalKeysEnabled = false
        enableEvents(KeyEvent.KEY_EVENT_MASK)
        addComponentListener(object : ComponentAdapter() {
            override fun componentResized(e: ComponentEvent) = send(MessageToEditorProcess.Fit(editor))
        })
        addFocusListener(object : FocusAdapter() {
            override fun focusGained(e: FocusEvent) = send(MessageToEditorProcess.Focus(editor))
        })
    }

    override fun addNotify() {
        super.addNotify()
        send(MessageToEditorProcess.Show(editor, Pointer.nativeValue(Native.getComponentPointer(this))))
    }

    override fun removeNotify() {
        send(MessageToEditorProcess.Hide(editor))
        super.removeNotify()
    }

    /** Swing does this by itself only for its own components, such as for Alt with a letter that opens a menu. */
    override fun processKeyEvent(e: KeyEvent) {
        super.processKeyEvent(e)
        if (!e.isConsumed && SwingUtilities.processKeyBindings(e)) e.consume()
    }
}
