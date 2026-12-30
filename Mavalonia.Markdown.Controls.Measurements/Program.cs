using System.Diagnostics;
using System.Globalization;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Measurements;
using Mavalonia.Markdown.Rendering;

MeasuredApplication.Start();
WarmUp();
foreach(var what in args.Length > 0 ? args : ["100", "1000", "links", "typing", "drawn"])
{
   if(what == "links") MeasureAViewWithManyLinks();
   else if(what == "typing") MeasureTypingInAnEditorWithManyLinks();
   else if(what == "drawn") MeasureTypingInAnEditorWithDrawnLinks();
   else Measure(int.Parse(what, CultureInfo.InvariantCulture));
}

static void WarmUp()
{
   for(var time = 0; time < 5; time++)
   {
      var chat = new Chat(Messages.Create(60));
      chat.Draw();
      chat.Close();
   }
   TimeAViewWithManyLinks(blocks: 60);
}

static void Measure(int count)
{
   var messages = Messages.Create(count);
   var memoryBefore = GC.GetTotalMemory(forceFullCollection: true);

   Chat? chat = null;
   var shown = Time(() => (chat = new Chat(messages)).ScrollTo(fromTheEnd: 0));
   var memory = GC.GetTotalMemory(forceFullCollection: true) - memoryBefore;

   var nothingNew = Enumerable.Range(1, 30).Select(_ => Time(chat!.Draw)).Order().ToList();
   var scrolling = Enumerable.Range(1, 60).Select(it => Time(() => chat!.ScrollTo(fromTheEnd: it * 300))).Order().ToList();
   chat!.ScrollTo(fromTheEnd: 0);

   var whole = string.Join("\n\n", messages.Take(4));
   var writing = Enumerable.Range(1, whole.Length / 100).Select(it => Time(() =>
   {
      chat.TextOfTheLast = whole[..(it * 100)];
      chat.Draw();
   })).Order().ToList();

   var narrower = Time(() =>
   {
      chat.Width = 700;
      chat.Draw();
   });

   Console.WriteLine($"{count} messages, {messages.Sum(it => it.Length) / 1000}k characters");
   Console.WriteLine($"   shown in {shown:0} ms, {memory / 1e6:0.0} MB");
   Console.WriteLine($"   a frame with nothing new: median {nothingNew[15]:0.0} ms");
   Console.WriteLine($"   a frame while scrolling: median {scrolling[30]:0.0} ms, longest {scrolling[^1]:0.0} ms");
   Console.WriteLine($"   a frame while the last is written: median {writing[writing.Count / 2]:0.0} ms, longest {writing[^1]:0.0} ms");
   Console.WriteLine($"   made narrower in {narrower:0} ms");
   chat.Close();
}

// One view of a long document with thousands of links, as Cloyt shows names of code: how long a frame takes, also once the links change, and a move of the pointer.
static void MeasureAViewWithManyLinks()
{
   var timed = TimeAViewWithManyLinks(blocks: 1200);
   Console.WriteLine($"One view with {timed.Blocks} blocks, {timed.Characters / 1000}k characters and {timed.Links} links");
   Console.WriteLine($"   a frame drawn anew: median {Median(timed.Drawing):0.0} ms, longest {timed.Drawing[^1]:0.0} ms");
   Console.WriteLine($"   a frame after the links change: median {Median(timed.Changing):0.0} ms, longest {timed.Changing[^1]:0.0} ms");
   Console.WriteLine($"   the same, with {timed.Labelled} of the links labelled: median {Median(timed.ChangingWithLabels):0.0} ms, longest {timed.ChangingWithLabels[^1]:0.0} ms");
   Console.WriteLine($"   a move of the pointer: median {Median(timed.Pointing):0.00} ms, longest {timed.Pointing[^1]:0.0} ms");

   static double Median(IReadOnlyList<double> times) => times[times.Count / 2];
}

static (int Blocks, int Characters, int Links, int Labelled, List<double> Drawing, List<double> Changing, List<double> ChangingWithLabels, List<double> Pointing) TimeAViewWithManyLinks(int blocks)
{
   const int Labelled = 3;
   var markdown = ADocumentWithManyLinks.Create(blocks);
   var view = new AViewWithManyLinks(markdown);
   var all = ADocumentWithManyLinks.LinksIn(view.View.PlainText);
   var allButSome = ButSome(all);
   view.Links = all;

   var drawing = Enumerable.Range(1, 30).Select(_ => Time(view.DrawAnew)).Order().ToList();
   var changing = Enumerable.Range(1, 30).Select(it => Time(() => view.Links = it % 2 == 0 ? all : allButSome)).Order().ToList();

   IReadOnlyList<TextLink> labelled = [..all.Select((it, number) => number is > 0 and <= Labelled ? it with { Label = "label" } : it)];
   var labelledButSome = ButSome(labelled);
   var changingWithLabels = Enumerable.Range(1, 30).Select(it => Time(() => view.Links = it % 2 == 0 ? labelled : labelledButSome)).Order().ToList();

   view.Links = all;
   var pointing = AViewWithManyLinks.PointsAllOver().Select(it => Time(() => view.MoveThePointerTo(it))).Order().ToList();

   view.Close();
   return (RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Blocks.Count, view.View.PlainText.Value.Length, all.Count, Labelled, drawing, changing, changingWithLabels, pointing);

   // All but every tenth, which keeps the labelled ones, as when the application learns of more names.
   static IReadOnlyList<TextLink> ButSome(IReadOnlyList<TextLink> links) => [..links.Where((_, number) => number % 10 != 0)];
}

// Typing in the middle of a document with links that the application has found, which move with each char: how much longer a char takes than without any, and with the spelling checked too.
static void MeasureTypingInAnEditorWithManyLinks()
{
   foreach(var blocks in new[] { 100, 1200 })
      foreach(var showsSource in new[] { false, true })
      {
         var editor = new AnEditorWithManyLinks(ADocumentWithManyLinks.Create(blocks), showsSource);
         TimeTyping(editor); // Warms up.
         var without = TimeTyping(editor);
         editor.LinkTheNamesOfCode();
         var count = editor.CountOfLinks;
         TimeTyping(editor);
         var with = TimeTyping(editor);
         editor.CheckTheSpelling();
         TimeTyping(editor);
         var withSpelling = TimeTyping(editor);
         Console.WriteLine($"Typing in the {(showsSource ? "source" : "rendered")} view of an editor of {blocks} blocks: median {without[15]:0.0} ms a char, longest {without[^1]:0.0} ms; with {count} links {with[15]:0.0} ms, longest {with[^1]:0.0} ms; with the spelling checked too {withSpelling[15]:0.0} ms, longest {withSpelling[^1]:0.0} ms");
         editor.Close();
      }
}

// Typing in the middle of a document with links that are written in the markdown: how much longer a char takes when the application draws them.
static void MeasureTypingInAnEditorWithDrawnLinks()
{
   foreach(var blocks in new[] { 100, 1200 })
   {
      var editor = new AnEditorWithManyLinks(ADocumentWithManyLinks.WithTheLinksWritten(ADocumentWithManyLinks.Create(blocks)), showsSource: false);
      TimeTyping(editor); // Warms up.
      var asText = TimeTyping(editor);
      var drawing = Time(editor.DrawTheLinks);
      TimeTyping(editor);
      var drawn = TimeTyping(editor);
      Console.WriteLine($"Typing in an editor of {blocks} blocks with {editor.CountOfLinksWritten} links in the markdown: median {asText[15]:0.0} ms a char, longest {asText[^1]:0.0} ms; with the links drawn, which took {drawing:0} ms, {drawn[15]:0.0} ms, longest {drawn[^1]:0.0} ms");
      editor.Close();
   }
}

static List<double> TimeTyping(AnEditorWithManyLinks editor) => [..Enumerable.Range(1, 30).Select(_ => Time(editor.TypeAChar)).Order()];

static double Time(Action action)
{
   var watch = Stopwatch.StartNew();
   action();
   return watch.Elapsed.TotalMilliseconds;
}
