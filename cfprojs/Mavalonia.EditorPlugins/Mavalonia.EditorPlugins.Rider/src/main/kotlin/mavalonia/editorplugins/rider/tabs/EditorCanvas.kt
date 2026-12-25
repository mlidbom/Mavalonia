package mavalonia.editorplugins.rider.tabs

import com.sun.jna.Native
import com.sun.jna.Pointer
import java.awt.Canvas
import java.awt.event.ComponentAdapter
import java.awt.event.ComponentEvent
import java.awt.event.FocusAdapter
import java.awt.event.FocusEvent
import java.awt.event.InputEvent
import java.awt.event.KeyEvent
import java.awt.event.WindowEvent
import javax.swing.KeyStroke
import javax.swing.SwingUtilities
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/**
 * The part of a tab that the editor process shows an editor in. It has a window of its own, which the window of the editor is embedded in.
 *
 * To Java, it has the keyboard focus while the editor has. So Rider takes the tab for the one that the user works in, and has its shortcuts do what they do there.
 * When Java gives the focus to something else, it takes it from the editor by itself.
 */
internal class EditorCanvas(private val editor: Int, private val send: (MessageToEditorProcess) -> Unit) : Canvas() {
    init {
        background = TextEditorAppearance.background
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
        showTheEditor()
    }

    /** Does nothing while the tab isn't shown: the editor is shown when it is. */
    fun showTheEditor() {
        if (!isDisplayable) return
        send(MessageToEditorProcess.Show(editor, Pointer.nativeValue(Native.getComponentPointer(this))))
        if (isFocusOwner) send(MessageToEditorProcess.Focus(editor))
    }

    override fun removeNotify() {
        send(MessageToEditorProcess.Hide(editor))
        super.removeNotify()
    }

    /** Does with a key that Rider has no action for what is done with it by itself in a component of Swing's: by Swing, such as for Alt with a letter that opens a menu, and by Windows. */
    override fun processKeyEvent(e: KeyEvent) {
        super.processKeyEvent(e)
        if (e.isConsumed) return
        if (SwingUtilities.processKeyBindings(e)) e.consume()
        else if (KeyStroke.getKeyStrokeForEvent(e) == altF4) SwingUtilities.getWindowAncestor(this).let { it.dispatchEvent(WindowEvent(it, WindowEvent.WINDOW_CLOSING)) }
    }

    private companion object {
        val altF4: KeyStroke = KeyStroke.getKeyStroke(KeyEvent.VK_F4, InputEvent.ALT_DOWN_MASK)
    }
}
