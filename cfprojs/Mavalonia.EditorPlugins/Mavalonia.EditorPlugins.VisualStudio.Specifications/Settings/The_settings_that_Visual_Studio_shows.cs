extern alias Extension;
using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Settings;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Settings;

///<summary>As <c>registration.json</c> declares them. Visual Studio itself keeps a value that isn't allowed from being saved.</summary>
public class The_settings_that_Visual_Studio_shows
{
   static readonly JsonElement Properties = ReadTheRegistration().GetProperty("properties");
   static readonly JsonElement WrapLongLines = Properties.GetProperty(LineLengthObserver.WrapLongLines);
   static readonly JsonElement MaxLineLength = Properties.GetProperty(LineLengthObserver.MaxLineLength);

   static readonly JsonElement ScrollLongDiffs = Properties.GetProperty(DiffHeightObserver.ScrollLongDiffs);
   static readonly JsonElement MaxDiffLines = Properties.GetProperty(DiffHeightObserver.MaxDiffLines);

   static JsonElement ReadTheRegistration()
   {
      using var file = typeof(The_settings_that_Visual_Studio_shows).Assembly.GetManifestResourceStream("registration.json")!;
      return JsonSerializer.Deserialize<JsonElement>(file);
   }

   [XF] public void are_those_that_the_editors_follow() => Properties.EnumerateObject().Select(it => it.Name).Must().SequenceEqual([LineLengthObserver.WrapLongLines, LineLengthObserver.MaxLineLength, DiffHeightObserver.ScrollLongDiffs, DiffHeightObserver.MaxDiffLines, ..SpellingSettings.LanguagesByMoniker.Keys]);
   [XF] public void check_the_spelling_in_both_kinds_of_English_but_not_in_Swedish_unless_the_user_has_set_them() => SpellingSettings.LanguagesByMoniker.Keys.Select(it => Properties.GetProperty(it).GetProperty("default").GetBoolean()).Must().SequenceEqual([true, true, false]);
   [XF] public void say_wrap_lines_longer_than_a_number_of_characters() => $"{WrapLongLines.GetProperty("title")} [] {MaxLineLength.GetProperty("title")}".Must().Be("Wrap lines longer than [] Characters");
   [XF] public void are_on_with_80_characters_unless_the_user_has_set_them() => (WrapLongLines.GetProperty("default").GetBoolean(), MaxLineLength.GetProperty("default").GetInt32()).Must().Be((true, 80));
   [XF] public void allow_20_to_500_characters() => (MaxLineLength.GetProperty("minimum").GetInt32(), MaxLineLength.GetProperty("maximum").GetInt32()).Must().Be((20, 500));
   [XF] public void let_the_number_be_changed_only_while_lines_are_wrapped() => MaxLineLength.GetProperty("enableWhen").GetString().Must().Be($"${{config:{LineLengthObserver.WrapLongLines}}}==true");
   [XF] public void say_scroll_diffs_longer_than_a_number_of_lines() => $"{ScrollLongDiffs.GetProperty("title")} [] {MaxDiffLines.GetProperty("title")}".Must().Be("Scroll diffs longer than [] Lines");
   [XF] public void scroll_diffs_of_more_than_25_lines_unless_the_user_has_set_that() => (ScrollLongDiffs.GetProperty("default").GetBoolean(), MaxDiffLines.GetProperty("default").GetInt32()).Must().Be((true, 25));
   [XF] public void allow_5_to_500_lines_of_a_diff() => (MaxDiffLines.GetProperty("minimum").GetInt32(), MaxDiffLines.GetProperty("maximum").GetInt32()).Must().Be((5, 500));
   [XF] public void let_the_lines_of_a_diff_be_changed_only_while_long_diffs_are_scrolled() => MaxDiffLines.GetProperty("enableWhen").GetString().Must().Be($"${{config:{DiffHeightObserver.ScrollLongDiffs}}}==true");
}
