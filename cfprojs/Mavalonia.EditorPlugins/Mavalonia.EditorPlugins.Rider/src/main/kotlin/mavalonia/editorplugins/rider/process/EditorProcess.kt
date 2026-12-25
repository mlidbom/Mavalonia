package mavalonia.editorplugins.rider.process

import com.intellij.openapi.diagnostic.logger
import com.intellij.openapi.diagnostic.trace
import com.intellij.util.concurrency.AppExecutorUtil
import java.nio.file.Path
import java.time.Duration
import java.util.concurrent.TimeUnit
import kotlin.concurrent.thread

/** The process that shows the editors. It ends by itself when Rider does, however Rider ends. */
internal class EditorProcess(program: Path, receive: (MessageFromEditorProcess) -> Unit, ended: (EditorProcess) -> Unit) {
    private val process: Process = ProcessBuilder(program.toString()).start()
    private val input = process.outputStream.writer(Charsets.US_ASCII)
    private val started = System.nanoTime()
    private val sending = AppExecutorUtil.createBoundedApplicationPoolExecutor("Sending to Mavalonia's editor process", 1)

    init {
        thread(name = "Receiving from Mavalonia's editor process", isDaemon = true) {
            process.inputStream.bufferedReader(Charsets.US_ASCII).forEachLine {
                log.trace { "from the editor process: $it" }
                receive(MessageFromEditorProcess.ofLine(it))
            }
            log.info("Mavalonia's editor process ended with exit code ${process.waitFor()}.")
            ended(this)
        }
        thread(name = "Reading the errors of Mavalonia's editor process", isDaemon = true) {
            val errors = process.errorStream.bufferedReader().readText()
            if (errors.isNotBlank()) log.error("Mavalonia's editor process wrote:\n$errors")
        }
    }

    /** For how long it has run. */
    val age: Duration get() = Duration.ofNanos(System.nanoTime() - started)

    /** Never waits for the process. */
    fun send(message: MessageToEditorProcess) = sending.execute {
        if (!process.isAlive) return@execute
        val line = message.toLine()
        log.trace { "to the editor process: $line" }
        input.write(line + "\n")
        input.flush()
    }

    /** Lets what was sent arrive, and has the process end. */
    fun end() {
        sending.execute { input.close() }
        sending.shutdown()
        if (!process.waitFor(2, TimeUnit.SECONDS)) process.destroyForcibly()
    }
}

private val log = logger<EditorProcess>()
