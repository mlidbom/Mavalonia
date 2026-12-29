// Builds the plugin for Rider, with the editor process beside its jar: publishEditorProcess builds that, and prepareSandbox puts it there.

plugins {
    kotlin("jvm") version "2.4.21"
    kotlin("plugin.serialization") version "2.4.21"
    id("org.jetbrains.intellij.platform") version "2.20.1"
}

group = "mavalonia.editorplugins"
version = providers.environmentVariable("PLUGINS_VERSION").orNull.orEmpty().ifEmpty { providers.gradleProperty("pluginVersion").get() }

repositories {
    mavenCentral()
    intellijPlatform {
        defaultRepositories()
    }
}

dependencies {
    intellijPlatform {
        val localIdePath = providers.gradleProperty("localIdePath").orNull
        if (localIdePath.isNullOrBlank()) rider(providers.gradleProperty("platformVersion").get()) else local(localIdePath)
        bundledPlugin("com.intellij.modules.jna")
        bundledModule("intellij.rider.rdclient.dotnet")
        bundledModule("intellij.spellchecker")
    }
    testImplementation("junit:junit:4.13.2")
}

intellijPlatform {
    pluginConfiguration {
        ideaVersion {
            sinceBuild = providers.gradleProperty("sinceBuild")
            untilBuild = provider { null }
        }
    }
    buildSearchableOptions = false
    instrumentCode = false
}

kotlin {
    jvmToolchain(21)
    compilerOptions {
        allWarningsAsErrors = true
        // No forwarding methods for the default methods of the platform's interfaces, some of which are deprecated.
        jvmDefault = org.jetbrains.kotlin.gradle.dsl.JvmDefaultMode.NO_COMPATIBILITY
    }
}

// ---- The editor process -------------------------------------------------------------------------------------------

val editorProcess: File = rootDir.parentFile.resolve("Mavalonia.EditorPlugins.EditorProcess")
val publishedEditorProcess = layout.buildDirectory.dir("editor-process")

val publishEditorProcess = tasks.register<Exec>("publishEditorProcess") {
    val folder = publishedEditorProcess.get().asFile
    doFirst { folder.deleteRecursively() }
    commandLine("dotnet", "publish", editorProcess.path, "-c", "Release", "-r", "win-x64", "--no-self-contained", "-p:PublishReadyToRun=true", "-o", folder.path, "-v", "quiet", "-nologo")
}

tasks.prepareSandbox {
    from(publishEditorProcess.map { publishedEditorProcess }) {
        into("${rootProject.name}/editor-process")
        exclude { it.name.endsWith(".pdb") && !it.name.startsWith("Mavalonia.") } // Those of Skia and HarfBuzz are half of the download, and nobody debugs them.
    }
    // Our license, and those of the others whose code is in the plugin.
    from(listOf(editorProcess.resolveSibling("THIRD-PARTY-NOTICES.md"), editorProcess.resolve("../../../LICENSE"))) {
        into(rootProject.name)
        rename("LICENSE", "LICENSE.txt")
    }
}
