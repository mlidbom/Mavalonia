package mavalonia.editorplugins.rider.updates

import com.intellij.openapi.updateSettings.impl.UpdateSettingsProvider

/**
 * Tells Rider where updates of this plugin are, so that nobody has to add that to its settings. The workflow that publishes the plugin, editor-plugins.yml, writes what is there.
 *
 * Rider remembers the address as the only source of this plugin's updates. So an installed plugin gets no more updates once the address changes.
 */
internal class UpdateRepository : UpdateSettingsProvider {
    override fun getPluginRepositories(): List<String> = listOf("https://raw.githubusercontent.com/mlidbom/Mavalonia/ide-plugin-updates/updatePlugins.xml")
}
