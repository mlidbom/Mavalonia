namespace Mavalonia.EditorPlugins.VisualStudio.Updates;

///<summary>The newest version of the extension that is published, as the workflow that publishes it, <c>editor-plugins.yml</c>, writes it for the extension to read.</summary>
sealed record PublishedVersion(Version Version, Uri Address, string Sha256);
