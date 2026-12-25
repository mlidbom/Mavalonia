package mavalonia.editorplugins.rider.keys

import java.awt.Component
import java.awt.event.InputEvent
import java.awt.event.KeyEvent
import javax.swing.KeyStroke
import mavalonia.editorplugins.rider.process.FirstStroke
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess

/* The keys as the editor process tells them, by the number that Windows gives them, and as Java and Rider's keymap do. */

/** The event that Java itself would have made of the key, had it been pressed or released in [component]. */
internal fun MessageFromEditorProcess.Key.asEventIn(component: Component): KeyEvent = KeyEvent(
    component,
    if (isPressed) KeyEvent.KEY_PRESSED else KeyEvent.KEY_RELEASED,
    time,
    modifiers(control, alt, shift),
    javaKeyCode,
    if (!control && !alt && character != null) character[0].let { if (shift) it else it.lowercaseChar() } else KeyEvent.CHAR_UNDEFINED,
    location,
)

internal val MessageFromEditorProcess.Key.isAModifierKey: Boolean get() = virtualKey in modifierKeys

/** Null for a stroke of a key that Windows has no number for, which can't be pressed. */
internal val KeyStroke.asFirstStroke: FirstStroke?
    get() {
        val (control, alt, shift) = listOf(InputEvent.CTRL_DOWN_MASK, InputEvent.ALT_DOWN_MASK, InputEvent.SHIFT_DOWN_MASK).map { modifiers and it != 0 }
        val virtualKey = if (keyCode in sameInBoth) keyCode else differentInBoth.entries.firstOrNull { it.value == keyCode }?.key
        if (virtualKey != null) return FirstStroke(virtualKey = virtualKey, control = control, alt = alt, shift = shift)
        val character = (' '..'\u00ff').firstOrNull { KeyEvent.getExtendedKeyCodeForChar(it.code) == keyCode } ?: return null
        return FirstStroke(character = character.toString(), control = control, alt = alt, shift = shift)
    }

/** The keys whose number depends on the keyboard layout are known by the character that they type, as Java knows them. */
private val MessageFromEditorProcess.Key.javaKeyCode: Int
    get() = when {
        virtualKey in sameInBoth -> virtualKey
        virtualKey in modifierKeys -> modifierKeys.getValue(virtualKey).first
        virtualKey in differentInBoth -> differentInBoth.getValue(virtualKey)
        character != null -> KeyEvent.getExtendedKeyCodeForChar(character[0].code)
        else -> KeyEvent.VK_UNDEFINED
    }

private val MessageFromEditorProcess.Key.location: Int
    get() = when (virtualKey) {
        in modifierKeys -> modifierKeys.getValue(virtualKey).second
        in KeyEvent.VK_NUMPAD0..KeyEvent.VK_DIVIDE -> KeyEvent.KEY_LOCATION_NUMPAD
        else -> KeyEvent.KEY_LOCATION_STANDARD
    }

private fun modifiers(control: Boolean, alt: Boolean, shift: Boolean): Int =
    (if (control) InputEvent.CTRL_DOWN_MASK else 0) or (if (alt) InputEvent.ALT_DOWN_MASK else 0) or (if (shift) InputEvent.SHIFT_DOWN_MASK else 0)

private val sameInBoth: Set<Int> = listOf(
    KeyEvent.VK_0..KeyEvent.VK_9,
    KeyEvent.VK_A..KeyEvent.VK_Z,
    KeyEvent.VK_NUMPAD0..KeyEvent.VK_DIVIDE,
    KeyEvent.VK_F1..KeyEvent.VK_F12,
    KeyEvent.VK_SPACE..KeyEvent.VK_DOWN, // Space, Page Up, Page Down, End, Home and the arrows.
    listOf(KeyEvent.VK_BACK_SPACE, KeyEvent.VK_TAB, KeyEvent.VK_ESCAPE, KeyEvent.VK_PAUSE),
).flatten().toSet()

private val differentInBoth: Map<Int, Int> = mapOf(
    0x0D to KeyEvent.VK_ENTER,
    0x2D to KeyEvent.VK_INSERT,
    0x2E to KeyEvent.VK_DELETE,
    0x5D to KeyEvent.VK_CONTEXT_MENU,
)

/** Java numbers the left and the right one the same, and tells them apart by their location. */
private val modifierKeys: Map<Int, Pair<Int, Int>> = mapOf(
    0xA0 to (KeyEvent.VK_SHIFT to KeyEvent.KEY_LOCATION_LEFT),
    0xA1 to (KeyEvent.VK_SHIFT to KeyEvent.KEY_LOCATION_RIGHT),
    0xA2 to (KeyEvent.VK_CONTROL to KeyEvent.KEY_LOCATION_LEFT),
    0xA3 to (KeyEvent.VK_CONTROL to KeyEvent.KEY_LOCATION_RIGHT),
    0xA4 to (KeyEvent.VK_ALT to KeyEvent.KEY_LOCATION_LEFT),
    0xA5 to (KeyEvent.VK_ALT to KeyEvent.KEY_LOCATION_RIGHT),
)
