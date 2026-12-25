package mavalonia.editorplugins.rider.keys

import java.awt.event.InputEvent
import java.awt.event.KeyEvent
import javax.swing.JPanel
import javax.swing.KeyStroke
import junit.framework.TestCase
import mavalonia.editorplugins.rider.process.FirstStroke
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess

class JavaKeysTest : TestCase() {
    private fun eventOf(virtualKey: Int, character: String?, isPressed: Boolean = true, control: Boolean = false, alt: Boolean = false, shift: Boolean = false) =
        MessageFromEditorProcess.Key(1, isPressed, virtualKey, character, control, alt, shift, 1000).asEventIn(JPanel())

    private fun strokeOf(virtualKey: Int, character: String?, control: Boolean = false, alt: Boolean = false, shift: Boolean = false) = KeyStroke.getKeyStrokeForEvent(eventOf(virtualKey, character, control = control, alt = alt, shift = shift))

    fun `test keys are those of Java, with their modifier keys`() {
        assertEquals(KeyStroke.getKeyStroke("ctrl pressed S"), strokeOf('S'.code, "S", control = true))
        assertEquals(KeyStroke.getKeyStroke("ctrl shift pressed TAB"), strokeOf(0x09, "\t", control = true, shift = true))
        assertEquals(KeyStroke.getKeyStroke("alt pressed F4"), strokeOf(0x73, null, alt = true))
        assertEquals(KeyStroke.getKeyStroke("ctrl pressed ENTER"), strokeOf(0x0D, "\r", control = true))
        assertEquals(KeyStroke.getKeyStroke("shift pressed DELETE"), strokeOf(0x2E, null, shift = true))
        assertEquals(KeyStroke.getKeyStroke("ctrl pressed INSERT"), strokeOf(0x2D, null, control = true))
        assertEquals(KeyStroke.getKeyStroke("pressed ESCAPE"), strokeOf(0x1B, null))
    }

    /** Its number depends on the keyboard layout: in one of Magnus's, the key with the number of the period types ö. */
    fun `test a key of a character other than a letter or a digit is known by the character`() {
        assertEquals(KeyStroke.getKeyStroke("ctrl pressed PERIOD"), strokeOf(0xBA, ".", control = true))
        assertEquals(KeyStroke.getKeyStroke("ctrl pressed MINUS"), strokeOf(0xBD, "-", control = true))
        assertEquals(KeyEvent.getExtendedKeyCodeForChar('ö'.code), eventOf(0xBE, "ö", control = true).keyCode)
    }

    fun `test the left and the right modifier key are the same key in another place`() {
        assertEquals(listOf(KeyEvent.VK_CONTROL, KeyEvent.VK_CONTROL), listOf(0xA2, 0xA3).map { eventOf(it, null, control = true).keyCode })
        assertEquals(listOf(KeyEvent.KEY_LOCATION_LEFT, KeyEvent.KEY_LOCATION_RIGHT), listOf(0xA2, 0xA3).map { eventOf(it, null, control = true).keyLocation })
    }

    fun `test a release is one`() = assertEquals(KeyEvent.KEY_RELEASED, eventOf('S'.code, "S", isPressed = false).id)

    fun `test a first stroke is said by the number of its key, or else by its character`() {
        assertEquals(FirstStroke(virtualKey = 'K'.code, control = true, alt = false, shift = false), KeyStroke.getKeyStroke('K'.code, InputEvent.CTRL_DOWN_MASK).asFirstStroke)
        assertEquals(FirstStroke(virtualKey = 0x2E, control = false, alt = true, shift = false), KeyStroke.getKeyStroke(KeyEvent.VK_DELETE, InputEvent.ALT_DOWN_MASK).asFirstStroke)
        assertEquals(FirstStroke(character = ".", control = true, alt = false, shift = true), KeyStroke.getKeyStroke(KeyEvent.VK_PERIOD, InputEvent.CTRL_DOWN_MASK or InputEvent.SHIFT_DOWN_MASK).asFirstStroke)
        assertEquals(FirstStroke(character = "-", control = true, alt = false, shift = false), KeyStroke.getKeyStroke(KeyEvent.VK_MINUS, InputEvent.CTRL_DOWN_MASK).asFirstStroke)
    }
}
