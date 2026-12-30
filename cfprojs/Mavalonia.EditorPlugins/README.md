# Mavalonia.EditorPlugins

Plugins that let a person edit Markdown files with Mavalonia inside an IDE, in a tab beside that of the IDE's own text
editor. For Windows only.

It's a cfproj: a candidate for a repository of its own, kept in this one for now since the plugins and Mavalonia's
controls change together. It has build settings and package versions of its own. `Mavalonia.slnx` has it in a solution folder,
but the solution that CI builds before a release of the package Mavalonia doesn't, so that a broken plugin can't stop one.

| Project | Responsibility |
| --- | --- |
| `Mavalonia.EditorPlugins.EditorProcess` | The process that shows `Controls.MarkdownEditor` in the windows of an IDE. One process serves all the tabs of an IDE. It knows nothing about any particular IDE. |
| `Mavalonia.EditorPlugins.Rider` | The plugin for Rider, in Kotlin. A Gradle build of its own. Its `.csproj` only shows the files in `Mavalonia.slnx`, and builds nothing. |
| `Mavalonia.EditorPlugins.VisualStudio` | The extension for Visual Studio 2026. The build makes a `.vsix` of it. |
| `Mavalonia.EditorPlugins.EditorProcess.Specifications` | Run without windows, against a simulated IDE |
| `Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows` | Start the editor process itself, and type and click in it, on a desktop of Windows that is never shown |
| `Mavalonia.EditorPlugins.VisualStudio.Specifications` | What can be specified of the extension without Visual Studio, such as that its end and that of the editor process keep a text the same |
| `Mavalonia.EditorPlugins.HiddenDesktops` | Runs programs with windows on such a desktop, for the specifications |

## Why a process of its own

Avalonia 12 can't run inside the IDEs: Rider's UI is Java, and Visual Studio's is .NET Framework. So the editor process
makes its window a child of a window that the plugin has in the tab. The IDE and the process tell each other what happens
over the process's standard input and output, in lines of JSON: `Protocol.MessageFromIde` and `Protocol.MessageToIde`.
`Protocol.Messages_as_lines_of_JSON` has each of them as it's written.

The process ends when the IDE does, also when the IDE crashes, since Windows then closes its standard input.

## The text

**The IDE's document is the text.** The IDE saves it, marks it as unsaved, and notices changes on disk. The editor process
has a copy, and both can change at once, such as when a person types while an aigent changes the file.

- **An edit is made in the IDE's document only when it was made on the very text that is there.** Otherwise the plugin
  ignores it: a change of the document is on its way to the editor process, which rebases the edit onto it and sends it
  again (`Synchronization.SynchronizedText`). So a plugin merges nothing, and nothing that is typed is lost.
- **What is inserted is never lost,** also when the other side removes the text around it at the same time
  (`Texts.TextChange`).
- **Undo is the IDE's.** Ctrl+Z in the Mavalonia tab goes to the IDE, so there is one history, whichever tab something was
  typed in. The editor process says which edits belong together, such as a word that is typed.

## The keys

An IDE sees no key that is pressed in a window of another process. So the editor process gives it each key that neither
the editor nor its find bar uses (`Keys.KeysForTheIde`), and the plugin has the IDE do what its keymap says.

- **Keys come in the same stream as edits,** so that Ctrl+S saves what was typed just before it.
- **A modifier key is given together with the key it's pressed with,** or when it's pressed and released alone. So Shift
  twice searches everywhere in Rider, and typing two capital letters doesn't.
- **Shortcuts of two strokes:** the plugin tells which strokes start one. After one of those, every key is for the IDE until
  the IDE says that it no longer waits.
- **Ctrl and the left Alt key are for shortcuts,** and AltGr is for characters, as in the IDEs.
- **An action of the IDE that works only in a text editor doesn't work in the Mavalonia tab.** Rider's `SaveDocument`, which
  is Ctrl+S in keymaps like Visual Studio's, is one, so the plugin has a save action of its own (`text.SavingADocument`).

## The keyboard focus

To Rider, the plugin's `tabs.EditorCanvas` has the focus while the editor has it. When it gets the focus, the plugin tells
the editor process to take it. When Java gives it to something else in Rider, Java takes it from the editor's window by
itself.

In Visual Studio, WPF doesn't know that a window of another process has the focus. So when the user leaves the menu bar or
the search with Esc, no control of Visual Studio's claims the focus, and the extension gives it back to the editor
(`Tabs.UnclaimedFocus`).

## The windows in front of the IDE

There are two kinds: one that a diagram is edited in, and one that code is read in by itself. Each is a window of the editor
process, in no other, which the IDE's window owns, as Windows calls it (`Embedding.EmbeddedWindow.ShowInFrontOfTheIde`). So
Windows keeps it in front of the IDE, and minimizes and destroys it together with that.

- **The IDE can be used while one is open.** To keep the user from that, the IDE's window would have to be disabled, and would
  stay so if the editor process crashed.
- **Each is as large as the user left the last one of its kind,** also after a restart, and in the other IDE
  (`WindowSizes.WindowSizeStore`). The sizes are stored in `Mavalonia\EditorPlugins` in the user's local application data.
- **One with code is closed with the tab** that it was opened from. A click with Ctrl on a link in it does what it does in the tab.

Of the window that a diagram is edited in:

- **What the user accepts in it is one edit,** also while the tab is hidden, so one undo in the IDE undoes it. Once the tab
  is closed, the window says that the diagram is gone, and the source can be copied from it.
- **The diagram editor in it is a web page,** which Microsoft Edge WebView2 Runtime shows in processes of its own. It needs
  nothing of the plugins but the `supportedOS` in `app.manifest`. The keys that are pressed in it aren't given to the IDE.

## Visual Studio

- **Which editor opens a file:** Visual Studio asks the editors that are registered for the file's extension, the one with
  the highest priority first. The extension registers for `.md`, `.markdown` and `.txt` above all others, and declines
  every `.txt` file that isn't a `.md.txt` file. Then Visual Studio goes on to the next, its text editor
  (`Tabs.MarkdownEditorFactory`). An editor that the user has made the default with Open With comes before all.
- **The text editor** opens with View Code (F7), with Open With, and by itself for a search result or anything else that
  leads to a line.
- **The line breaks and the encoding are the file's.** The text buffer keeps them, and the editor process is told which line
  break to write.
- **The keys are looked up in the user's key bindings,** by `IVsFilterKeys2`, as if they were pressed at that moment. It also
  tells which strokes start a shortcut of two (`Shortcuts.Accelerators`).
- **A linked file is opened only when it's text** (`Links.LinkedFile`). When none of Visual Studio's editors can show a file,
  Visual Studio has Windows open it, which runs a program, and also a script that has a zero character in it.
- **The messages are the editor process's own source,** compiled into the extension, since both are in C#.

## Looks and links

- **Ctrl+Shift+M switches between the text as it's rendered and its Markdown source,** and so does "Show Markdown source" in
  the menu (`EditorProcess.ViewSwitch`). Each tab switches by itself, and a file that is opened starts rendered. The key is the
  editor's, whatever the IDE has it for.
- **The editors look like the IDE's text editors:** the plugin tells the background, the text's colour, whether that's dark,
  and the font size, and tells them again when they change (`Protocol.MessageFromIde.Appearance`).
- **Ctrl and a click open a link.** Anyone may have written the document, such as an AI, so only web pages and files of this
  machine are opened, and a file is only ever shown in the IDE (`Links.LinkTarget`, `tabs.LinkedFile`). A link to a file of
  another machine isn't: it could give that machine what it takes to log in as the user.
- **A link to several lines of a file,** such as `Program.cs#L12-L16`, opens the IDE's text editor with those lines selected,
  and with what is folded in them unfolded (`LinesToSelect` in both plugins).
- **Code that a line includes from a file is shown below the line,** as in documentation written for docfx:
  `[!code-csharp[](Shop.cs#ordering)]`. Ctrl and a click on the line or on the code select the code in its file. The path goes
  on from the folder of the Markdown file, which the plugin tells when it opens an editor (`Protocol.MessageFromIde.Open`).
  The editor process reads the file itself (`CodeInclusions.LocalCodeFiles`), as it is on the disk, and again each time it's
  saved. It reads no file of another machine either, unless the Markdown file is on that machine too. A Markdown file that is
  moved while it's open keeps the folder it was in until it's opened again.

- **A diff is shown side by side,** as what the code was before the change and what it is after that: code in the language `diff`.
  The switch at it, while the pointer is there, shows it as it's written, to be edited. Each file that is opened starts with all
  of its diffs side by side. The left side is only as wide as the lines that are seen of it, and the strip between the two can be
  dragged.

- **Any block of code, diff or diagram opens in a window of its own,** by Open at it, while the pointer is there: see
  [The windows in front of the IDE](#the-windows-in-front-of-the-ide).

- **Images of this machine are shown in place of their markup,** such as `![A screenshot](images/shot.png)`. The path goes on
  from the folder of the Markdown file too, and the editor process reads the file itself (`Images.LocalImages`). As for code, it
  reads no file of another machine, unless the Markdown file is on that machine too, and it loads nothing from the web: the
  address of an image can carry what whoever wrote the document knows to somebody else.
  - The markup is shown for an image from the web, for a file that there isn't, and for one that isn't an image that Avalonia
    can read, such as an SVG.
  - Each file is read once, so an image that is changed, or made after its markup, is shown when the Markdown file is opened
    again.
  - Ctrl and a click on an image open its file as a link to it does: Rider shows it, and Visual Studio says that it isn't text.

## The spelling

Misspelled words are marked, and Alt+Enter in one, or its menu, corrects it or adds it to a dictionary. The editor finds the words
and shows the menus, and the plugin has a spell checker for them: each IDE its own. Where Alt+Enter isn't in a misspelled word,
it's the IDE's, as any key is that the editor doesn't use.

- **The editor process asks the IDE with messages** (`Spelling.IdeSpellChecker`): `Protocol.MessageToIde.FindMisspelled`,
  `GetSuggestions` and `AddToDictionary`. The IDE answers the first two with `Protocol.MessageFromIde.Words`, when it's ready to,
  and says with `DictionariesChanged` that the editor is to ask about its words anew.
- **In Rider, it's Rider's own** (`spelling.SpellingResponder`): with the languages and dictionaries of Settings > Editor > Natural
  Languages > Spelling. Rider adds the words that ReSharper's settings have, such as those in the `.DotSettings` file of the
  solution. They come one by one while the solution loads, so the editor is told once no more have come for 0.3 s.
- **Add to dictionary in Rider** uses the dictionary that the user has chosen for all words there, or else asks in which, as Rider's own
  fix does. The solution's team-shared one is the `.DotSettings` file beside the solution.
- **Rider's interface for that is internal to it** (`DictionaryLayersProvider`, and `SpellCheckerManager.acceptWordAsCorrect` with a
  dictionary). When a new Rider changes it, adding a word fails until the plugin follows.
- **In Visual Studio, it's the extension's own** (`Spelling.SpellChecker`), as neither Visual Studio's nor ReSharper's can be asked by
  others. It's [WeCantSpell.Hunspell](https://github.com/aarondandy/WeCantSpell.Hunspell) with the dictionaries of LibreOffice for
  American English, British English and Swedish. A word is right when it is in any of the languages that are on in
  [the settings](#the-settings). American English alone would mark "colour".
- **The words that the user has added are ReSharper's in Visual Studio too** (`ReSharperSettings.SettingsFile`), with or without ReSharper
  installed: those in the `.DotSettings` and `.DotSettings.user` files beside the solution, in those that these include, and in ReSharper's
  settings for all solutions. The extension follows the files, so a word that is added in Rider is soon right in Visual Studio.
  In a folder that Windows can't watch, as may be on a share, that takes until the solution is opened again.
- **Add to dictionary in Visual Studio** writes the word in the `.DotSettings` file beside the solution, and makes that when there is none.
  The rest of the file stays as it is. For a file that is opened without a solution, the word goes to a file of the extension's own.

## The settings

**"Wrap lines longer than 80 characters"** is about the text in the rendered view, in all the tabs. It's on with 80 characters
until the user changes it, and takes 20 to 500, as the same setting in Cloyt does. Off, a line is as long as the tab is wide. The
lines of the source always are.

**"Scroll diffs longer than 25 lines"** is about the diffs that are shown side by side, in all the tabs. It's on with 25 lines until the
user changes it, and takes 5 to 500, as the same setting in Cloyt does. Off, a diff is as high as it's long.

**"Check spelling in American English", "… British English" and "… Swedish"** are in Visual Studio only, as Rider has languages of its own.
Both kinds of English are on until the user changes that, and Swedish is off, as it takes 35 MB of memory. With all three off, the
spelling isn't checked. A change shows at once in the files that are open.

- **In Rider:** Settings > Tools > Mavalonia Markdown Editor (`settings.SettingsPage`). Rider keeps the settings in
  `mavalonia-markdown-editor.xml`, among its own.
- **In Visual Studio:** Tools > Options > Mavalonia Markdown Editor. `Settings/registration.json` declares the settings, and Visual
  Studio shows them, checks them and keeps them in its `settings.json`. There, each setting has a row of its own, so the number is
  below the checkbox.
- **The editor process has no settings.** The plugin tells it how long a line may be and how high a diff when it starts, and at each
  change (`Protocol.MessageFromIde.MaxLineLength` and `Protocol.MessageFromIde.MaxDiffLines`).

## When something goes wrong

- **The editor process crashes:** the plugin starts another, which goes on with the text of the IDE's document. What was typed
  in the last moment is lost, and the caret is at the start. When a process ends within 10 s of its start, the tab says so
  and asks before it starts another.
- **The editor process hangs:** it ends itself after 10 s (`UIThreadWatch`). It has to, since Windows handles the keyboard and
  the mouse for its windows and the IDE's together, so the IDE would hang too.
- **An edit can't be made in the IDE's document,** such as in a file that is read-only: the editor gets the text of the document.

## Installing the plugin in Rider

1. Download the zip from the page of [the latest release](https://github.com/mlidbom/Mavalonia/releases/latest), or build it,
   as below. It's then in `Mavalonia.EditorPlugins.Rider/build/distributions`.
2. In Rider: Settings > Plugins > the gear > Install Plugin from Disk, and choose the zip.
3. Restart Rider.

It needs the .NET 11 runtime on the machine. To be rid of it, uninstall "Mavalonia Markdown Editor" in Settings > Plugins:
Markdown files then open as before.

## Installing the extension in Visual Studio

1. Download the `.vsix` from the page of [the latest release](https://github.com/mlidbom/Mavalonia/releases/latest), or build
   it, as below.
2. Close Visual Studio, and double-click the `.vsix`. Visual Studio's installer then has it rebuild its configuration, as it
   does for every extension, so the next start takes a little longer.

It needs the .NET 11 runtime on the machine. To be rid of it, uninstall "Mavalonia Markdown Editor" in Extensions > Manage
Extensions: Markdown files then open as before.

## Updates

Both plugins update by themselves once they're installed. Each one brings the address where it looks, so nothing has to be set in
the IDE. How they're published is in [Releasing](../../dev_docs/releasing.md#the-plugins-for-rider-and-visual-studio).

**In Rider,** the plugin tells Rider the address (`updates.UpdateRepository`), and Rider does the rest:

- **It looks once a day,** and at a start when the last time was more than a day ago. It downloads a newer version in the
  background when "Update plugins automatically" is on in Settings > Appearance & Behavior > System Settings > Updates. The
  next start of Rider installs it, and doesn't ask.
- **The plugin isn't signed.** Rider doesn't check that for plugins from such an address, unless
  `custom-repository.certificate.signature.check` is turned on in its registry.
- **Rider remembers the address as the plugin's only source,** when a solution is opened for the first time after the
  plugin was installed and the address answers. That's why it must never change.
- **To see that it works:** Help > Check for Updates looks at once. `idea.log` says "updates for plugins Mavalonia Markdown
  Editor were downloaded", and at the next start that it "has been successfully updated".

**In Visual Studio,** the extension updates itself (`Updates.Updater`). Visual Studio looks for updates only when somebody
opens Extensions > Manage Extensions, and asks before it installs them.

- **It looks once after each start of Visual Studio,** when the first file is opened that the extension may be for: a Markdown
  file or a `.txt` file. A newer version is downloaded in the background, from this repository's releases only, and its
  SHA-256 has to be the published one.
- **When Visual Studio closes,** the extension starts Visual Studio's own installer without a window
  (`Updates.SilentInstaller`). It waits for Visual Studio to end, installs the update, which takes about 15 s, and has Visual
  Studio rebuild its configuration.
- **When another Visual Studio is open,** or one is opened again at once, the installer gives up after a minute, and
  nothing changes. It's tried again when the next Visual Studio that has opened such a file closes.
- **In a Visual Studio with a suffix** (`/rootSuffix`), nothing is installed: the installer would also change the one without.
- **To see that it works:** Extensions > Manage Extensions shows the version. When there's no update, `ActivityLog.xml` says why
  under "Mavalonia's updates", if Visual Studio was started with `/log`. What the installer did is in `mavalonia-update.log` in
  the folder for temporary files.

**A build of your own is replaced** by the published version at the next update, since its version is 0.1.0.

## Working with it

- **Build the .NET part and run its specifications:** `dotnet test --solution ci/Mavalonia.CI.EditorPlugins.slnx`, in the
  repository's folder. No window shows up.
- **Add a new sproj** to both `Mavalonia.slnx` and `ci/Mavalonia.CI.EditorPlugins.slnx`: CI builds only the latter.
- **Build the plugin for Rider:** `./gradlew test buildPlugin` in `Mavalonia.EditorPlugins.Rider`, with a JDK 21 in
  `JAVA_HOME`. The zip is in `build/distributions`. It builds against an installed Rider when `localIdePath` is set in
  `~/.gradle/gradle.properties`, and otherwise downloads one.
- **Build the extension for Visual Studio:** `dotnet build` in `Mavalonia.EditorPlugins.VisualStudio`, with `-c Release` for
  one to install. The `.vsix` is in its `bin` folder. It needs no Visual Studio, and never installs anything.
- **Try the extension in a Visual Studio of its own:** `devenv /rootSuffix <name>` has settings and extensions apart from
  those of the ordinary one. Don't use `VSIXInstaller.exe` for it: it installs into that one, but then rebuilds the
  configuration of the ordinary one. Copy the content of the `.vsix` into a folder of its own in
  `%LOCALAPPDATA%\Microsoft\VisualStudio\18.0_<instance><name>\Extensions` instead. Then enable it: with that Visual Studio closed,
  load its `privateregistry.bin` with `RegLoadAppKey`, and in
  `Software\Microsoft\VisualStudio\18.0_<instance><name>\ExtensionManager\EnabledExtensions`, give the value
  `Mavalonia.EditorPlugins.VisualStudio,0.1.0` the path of the folder, with a `\` at its end. Last, run
  `devenv /rootSuffix <name> /updateconfiguration`.
- **When the editor process fails,** what it wrote is in Visual Studio's `ActivityLog.xml`, if Visual Studio was started
  with `/log`.
- **CI:** `.github/workflows/editor-plugins.yml` does all of this when the plugins or the controls change. The zip and the
  `.vsix` are among its artifacts. It also publishes them, with every release of the package Mavalonia.
- **Build another version than 0.1.0:** set the environment variable `PLUGINS_VERSION`. All of the builds take it.
- **See what the plugin for Rider and the process tell each other:** in Rider, Help > Diagnostic Tools > Debug Log Settings, add
  `#mavalonia.editorplugins.rider:trace`. It's in `idea.log` then, with all that is typed.

### Trying it in a real Rider

No specification runs a real Rider. After a change to the plugin's keys, focus or text, and for a new release of Rider, try
by hand:

- **Text:** type, Ctrl+S, Ctrl+Z, Ctrl+Y, a change of the file on disk, and typing in the text tab. The file keeps its line
  breaks.
- **Keys:** Ctrl+Tab, Shift twice, a shortcut of two strokes whose second is a letter alone, Alt and a letter, Alt+F4.
- **The focus:** it's back in the editor after Escape in a popup, in a tool window and in a dialog, and after another tab is
  closed.
- **The spelling:** a misspelled word is marked, and one that's in the `.DotSettings` file of the solution isn't, also when the file is
  open as Rider starts. Alt+Enter and 1 corrects a word, and Alt+Enter and A asks for a dictionary. The editor has the focus after both.
- **Links:** one to a file, one to a program, which isn't opened, and Ctrl and a click on code that a line includes from a file
  that isn't open yet, with a region inside the code: Rider folds regions a while after it has opened a file.
- **The rest:** a split, and the task manager's End task on
  `Mavalonia.EditorPlugins.EditorProcess`.

A second Rider with settings of its own leaves the one you work in alone. Set the environment variable `RIDER_VM_OPTIONS` to
a file with these lines, unzip the plugin into the folder `plugins`, and start `rider64.exe`:

```
-Didea.config.path=C:/some/folder/config
-Didea.system.path=C:/some/folder/system
-Didea.plugins.path=C:/some/folder/plugins
-Didea.log.path=C:/some/folder/log
-Dea.auto.report.allowed=false
```

The last line keeps it from sending error reports to JetBrains, which Rider does by itself in new settings.

`HiddenDesktops.HiddenDesktop.Start` starts it where nobody sees it. There, keys and clicks can be posted to its windows, but
Rider's own UI takes the place of a click from the real mouse pointer, so clicks work only in the editor.
