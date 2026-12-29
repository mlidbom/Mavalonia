package mavalonia.editorplugins.rider.spelling

import com.intellij.openapi.Disposable
import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.application.ModalityState
import com.intellij.openapi.project.Project
import com.intellij.openapi.rd.createLifetime
import com.intellij.openapi.ui.popup.JBPopupFactory
import com.intellij.openapi.util.Disposer
import com.intellij.spellchecker.DictionaryLayer
import com.intellij.spellchecker.DictionaryLayersProvider
import com.intellij.spellchecker.SpellCheckerManager
import com.intellij.spellchecker.engine.SpellCheckerEngineListener
import com.intellij.spellchecker.settings.SpellCheckerSettings
import com.intellij.spellchecker.util.SpellCheckerBundle
import com.intellij.util.concurrency.AppExecutorUtil
import com.jetbrains.rider.model.spellCheckerModel
import com.jetbrains.rider.projectView.hasSolution
import com.jetbrains.rider.projectView.solution
import java.util.concurrent.Future
import java.util.concurrent.TimeUnit
import javax.swing.JComponent
import mavalonia.editorplugins.rider.process.MessageFromEditorProcess
import mavalonia.editorplugins.rider.process.MessageToEditorProcess

/**
 * Answers what the editor process asks about the words of a document, with the spell checker that Rider has for the project: with the languages and the dictionaries that the user has configured there.
 * Rider adds the words that ReSharper's settings have to it, such as those in the `.DotSettings` file of the solution.
 *
 * To be used on Rider's UI thread, where it sends the answers too: once the editor is closed, or another process has it, none may follow.
 */
internal class SpellingResponder(private val project: Project, private val editor: Int, private val send: (MessageToEditorProcess) -> Unit, parent: Disposable) {
    /** One question at a time, off the UI thread: the first may have to wait until the dictionaries are loaded. */
    private val answering = AppExecutorUtil.createBoundedApplicationPoolExecutor("Checking the spelling for Mavalonia's editor", 1)

    /** Whoever waits for the answers now: another object once nobody waits for those to the questions before. */
    private var asker = Any()

    private var tellingOfAChange: Future<*>? = null

    init {
        project.messageBus.connect(parent).subscribe(SpellCheckerEngineListener.TOPIC, SpellCheckerEngineListener { onTheUIThread(::tellOfAChangeSoon) })
        if (project.hasSolution) project.solution.spellCheckerModel.engineUpdated.advise(parent.createLifetime()) { onTheUIThread(::tellOfAChangeSoon) }
        Disposer.register(parent) {
            tellingOfAChange?.cancel(false)
            dropPendingQuestions()
        }
    }

    /** To be done when the editor is closed, or is shown by another process than the one that has asked. */
    fun dropPendingQuestions() {
        asker = Any()
    }

    fun answer(question: MessageFromEditorProcess.FindMisspelled) = answer(question.question) { question.words.filter(it::hasProblem) }

    fun answer(question: MessageFromEditorProcess.GetSuggestions) = answer(question.question) { it.getSuggestions(question.word) }

    private fun answer(question: Int, find: (SpellCheckerManager) -> List<String>) {
        val askedBy = asker
        answering.execute {
            if (project.isDisposed) return@execute
            val answer = find(SpellCheckerManager.getInstance(project))
            onTheUIThread { if (asker === askedBy) send(MessageToEditorProcess.Words(editor, question, answer)) }
        }
    }

    /** Puts [word] in the dictionary that the user has configured for all words, or else asks in which, over [component], as Rider's own fix does. */
    fun addToDictionary(word: String, component: JComponent) {
        val dictionaries = DictionaryLayersProvider.getAllLayers(project)
        val settings = SpellCheckerSettings.getInstance(project)
        val configured = dictionaries.firstOrNull { settings.isUseSingleDictionaryToSave && it.name == settings.dictionaryToSave }
        if (configured != null) add(word, configured) else askInWhich(dictionaries) { add(word, it) }.showInCenterOf(component)
    }

    private fun askInWhich(dictionaries: Collection<DictionaryLayer>, chosen: (DictionaryLayer) -> Unit) = JBPopupFactory.getInstance()
        .createPopupChooserBuilder(dictionaries.map { it.name })
        .setTitle(SpellCheckerBundle.message("select.dictionary.title"))
        .setItemChosenCallback { name -> chosen(dictionaries.first { it.name == name }) }
        .createPopup()

    private fun add(word: String, dictionary: DictionaryLayer) {
        SpellCheckerManager.getInstance(project).acceptWordAsCorrect(word, null, project, dictionary)
        tellOfAChangeSoon()
    }

    /** Rider tells of each word of a dictionary by itself as it loads them, so the editor is told once no more have come for a moment. */
    private fun tellOfAChangeSoon() {
        val toldTo = asker
        tellingOfAChange?.cancel(false)
        tellingOfAChange = AppExecutorUtil.getAppScheduledExecutorService().schedule({
            onTheUIThread { if (asker === toldTo) send(MessageToEditorProcess.DictionariesChanged(editor)) }
        }, 300, TimeUnit.MILLISECONDS)
    }

    /** Also while a dialog is open: nothing of Rider's is changed. */
    private fun onTheUIThread(action: () -> Unit) = ApplicationManager.getApplication().invokeLater(action, ModalityState.any())
}
