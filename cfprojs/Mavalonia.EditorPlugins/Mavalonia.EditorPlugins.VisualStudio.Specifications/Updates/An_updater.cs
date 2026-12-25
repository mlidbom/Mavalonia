extern alias Extension;
using System.Net;
using System.Security.Cryptography;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Updates;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Updates;

///<summary>Version 1.2.0 is installed. Of the web and of Visual Studio's installer, there are doubles here.</summary>
public class An_updater : IDisposable
{
   static readonly byte[] Vsix = "the extension"u8.ToArray();
   const string InReleases = $"{Updater.Releases}v1.3.0/extension.vsix";

   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-updater-");
   readonly WebDouble _web = new();
   readonly List<string> _log = [];
   readonly HttpClient _client;

   protected An_updater()
   {
      File.WriteAllText(PathOf("installer.cmd"), $"@echo %* > \"{PathOf("arguments.tmp")}\"\r\n@move \"{PathOf("arguments.tmp")}\" \"{PathOf("arguments.txt")}\" > nul");
      _client = new HttpClient(_web);
      _web.Answers[InReleases] = Vsix;
   }

   public void Dispose()
   {
      _client.Dispose();
      _web.Dispose();
      _folder.Delete(recursive: true);
      GC.SuppressFinalize(this);
   }

   string PathOf(string name) => Path.Combine(_folder.FullName, name);
   string Download => PathOf("extension.vsix");

   void Publish(string version, string? address = null, string? sha256 = null) =>
      _web.Answers[Updater.PublishedVersionAddress.AbsoluteUri] = System.Text.Encoding.UTF8.GetBytes($$"""{"version":"{{version}}","address":"{{address ?? InReleases}}","sha256":"{{sha256 ?? Convert.ToHexStringLower(SHA256.HashData(Vsix))}}"}""");

   ///<summary>Runs a Visual Studio with the extension, and closes it.</summary>
   ///<returns>What the installer was started with. Null when it wasn't started.</returns>
   async Task<string?> RunVisualStudioAsync(bool withASuffix = false)
   {
      File.Delete(PathOf("arguments.txt"));
      var updater = new Updater(_client, new Version(1, 2, 0, 0), Download, withASuffix ? null : new SilentInstaller(PathOf("installer.cmd"), "fb906655"), _log.Add);
      await updater.DownloadAsync();
      updater.InstallWhatIsDownloaded();

      for(var waited = 0; waited < 100 && !File.Exists(PathOf("arguments.txt")) && _log.Count == 0 && File.Exists(Download); waited++) await Task.Delay(50);
      if(!File.Exists(PathOf("arguments.txt"))) await Task.Delay(300); // Long enough for an installer that shouldn't have been started.
      return File.Exists(PathOf("arguments.txt")) ? (await File.ReadAllTextAsync(PathOf("arguments.txt"))).Trim() : null;
   }

   public class installs_a_newer_version_when_Visual_Studio_closes : An_updater
   {
      [XF] public async Task without_a_window_in_that_instance_only()
      {
         Publish("1.3.0");
         (await RunVisualStudioAsync()).Must().Be($"/quiet /instanceIds:fb906655 /logFile:{SilentInstaller.LogFileName} \"{Download}\"");
         (await File.ReadAllBytesAsync(Download)).SequenceEqual(Vsix).Must().BeTrue();
         _log.Must().BeEmpty();
      }

      [XF] public async Task also_when_only_the_fourth_number_is_higher()
      {
         Publish("1.2.0.1");
         (await RunVisualStudioAsync()).Must().NotBeNull();
      }
   }

   public class when_the_last_installation_failed : An_updater
   {
      [XF] public async Task tries_again_without_another_download_and_tells_where_to_look()
      {
         Publish("1.3.0");
         await RunVisualStudioAsync();
         _web.Answers.Remove(InReleases);

         (await RunVisualStudioAsync()).Must().NotBeNull();
         _log.Single().Must().Contain(SilentInstaller.LogFileName);
      }
   }

   public class installs_nothing : An_updater
   {
      [XF] public async Task when_the_installed_version_is_the_newest_and_deletes_its_download()
      {
         Publish("1.2.0");
         await File.WriteAllBytesAsync(Download, Vsix);
         (await RunVisualStudioAsync()).Must().BeNull();
         File.Exists(Download).Must().BeFalse();
         _log.Must().BeEmpty();
      }

      [XF] public async Task when_an_older_version_is_published()
      {
         Publish("1.1.9");
         (await RunVisualStudioAsync()).Must().BeNull();
      }

      [XF] public async Task in_a_Visual_Studio_that_was_started_with_a_suffix()
      {
         Publish("1.3.0");
         (await RunVisualStudioAsync(withASuffix: true)).Must().BeNull();
         _log.Single().Must().Contain("suffix");
      }
   }

   public class installs_nothing_and_tells_why : An_updater
   {
      [XF] public async Task when_nothing_is_published() => await FailsWithAsync("404");

      [XF] public async Task when_what_is_published_can_not_be_read()
      {
         _web.Answers[Updater.PublishedVersionAddress.AbsoluteUri] = "<html>"u8.ToArray();
         await FailsWithAsync("JsonException");
      }

      [XF] public async Task when_the_file_is_not_there()
      {
         Publish("1.3.0");
         _web.Answers.Remove(InReleases);
         await FailsWithAsync("404");
      }

      [XF] public async Task when_the_file_is_another_than_the_published()
      {
         Publish("1.3.0", sha256: new string('0', 64));
         await FailsWithAsync("SHA-256");
      }

      [XF] public async Task when_the_file_is_not_one_of_our_releases()
      {
         _web.Answers["https://github.com/someone/else/releases/download/v1.3.0/extension.vsix"] = Vsix;
         Publish("1.3.0", address: "https://github.com/someone/else/releases/download/v1.3.0/extension.vsix");
         await FailsWithAsync("isn't in");
      }

      async Task FailsWithAsync(string reason)
      {
         (await RunVisualStudioAsync()).Must().BeNull();
         _log.Single().Must().Contain(reason);
      }
   }

   sealed class WebDouble : HttpMessageHandler
   {
      internal Dictionary<string, byte[]> Answers { get; } = [];

      protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
         Task.FromResult(Answers.TryGetValue(request.RequestUri!.AbsoluteUri, out var answer) ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(answer) } : new HttpResponseMessage(HttpStatusCode.NotFound));
   }
}
