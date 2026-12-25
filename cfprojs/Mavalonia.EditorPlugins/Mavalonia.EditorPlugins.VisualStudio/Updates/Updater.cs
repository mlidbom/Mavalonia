using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mavalonia.EditorPlugins.VisualStudio.Updates;

///<summary>Downloads a newer version of the extension while Visual Studio runs, and has it installed when Visual Studio closes.</summary>
///<remarks>Visual Studio itself looks for updates only when somebody opens its window Manage Extensions, and asks before it installs them.</remarks>
///<param name="web">Asked for the published version, and for its file.</param>
///<param name="installed">The version that runs.</param>
///<param name="file">Where to put the download.</param>
///<param name="startInstalling">Given the path of the download when Visual Studio closes, and returns at once. Null when nothing is to be installed.</param>
///<param name="log">Told why there is no update, on any thread.</param>
sealed class Updater(HttpClient web, Version installed, string file, Action<string>? startInstalling, Action<string> log)
{
   ///<summary>Installed extensions ask here for all time. So it must never change.</summary>
   internal static readonly Uri PublishedVersionAddress = new("https://raw.githubusercontent.com/mlidbom/Mavalonia/ide-plugin-updates/visual-studio.json");

   ///<summary>The only place that a download comes from.</summary>
   internal const string Releases = "https://github.com/mlidbom/Mavalonia/releases/download/";

   static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

   volatile bool _isDownloaded;

   internal async Task DownloadAsync()
   {
      try
      {
         _isDownloaded = await DownloadNewerVersionAsync().ConfigureAwait(false);
      }
      catch(Exception failure) when(failure is HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException or JsonException or InvalidDataException) // TaskCanceledException: no answer in time.
      {
         log($"No update of the extension: {failure}");
      }
   }

   ///<summary>To be called when Visual Studio closes. Returns at once.</summary>
   internal void InstallWhatIsDownloaded()
   {
      if(!_isDownloaded) return;

      try
      {
         if(startInstalling != null) startInstalling(file);
         else log("The update isn't installed, since this Visual Studio was started with a suffix.");
      }
      catch(Win32Exception failure)
      {
         log($"The update isn't installed: {failure}");
      }
   }

   async Task<bool> DownloadNewerVersionAsync()
   {
      var published = JsonSerializer.Deserialize<PublishedVersion>(await web.GetStringAsync(PublishedVersionAddress).ConfigureAwait(false), Json) ?? throw new InvalidDataException($"Nothing is in {PublishedVersionAddress}.");
      if(published.Version <= installed)
      {
         File.Delete(file); // That of the last update, when there was one.
         return false;
      }

      if(!published.Address.AbsoluteUri.StartsWith(Releases, StringComparison.Ordinal)) throw new InvalidDataException($"{published.Address} isn't in {Releases}.");

      if(IsFileOf(published))
      {
         log($"Version {published.Version} was downloaded before, but isn't installed. It's tried again when Visual Studio closes. If the installer has run, {SilentInstaller.LogFileName} in {Path.GetTempPath()} tells what happened.");
         return true;
      }

      using(var download = await web.GetStreamAsync(published.Address).ConfigureAwait(false))
      using(var target = File.Create(file))
         await download.CopyToAsync(target).ConfigureAwait(false);

      if(!IsFileOf(published)) throw new InvalidDataException($"What {published.Address} gave has another SHA-256 than {published.Sha256}.");
      return true;
   }

   bool IsFileOf(PublishedVersion published)
   {
      if(!File.Exists(file)) return false;

      using var content = File.OpenRead(file);
      using var sha256 = SHA256.Create();
      return string.Equals(BitConverter.ToString(sha256.ComputeHash(content)).Replace("-", ""), published.Sha256, StringComparison.OrdinalIgnoreCase);
   }
}
