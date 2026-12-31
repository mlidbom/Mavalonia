using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>The text of a diagram is measured in the fonts that it's drawn in, and each part of it that has a font of its own is drawn by itself.</summary>
public class Text_in_a_box
{
   ///<summary>The diagram of one box with <paramref name="text"/> in it, and nothing else, three times as large as it usually is, so that the spaces between letters and those between words are told apart.</summary>
   PixelsOfADiagram Draw(string text)
   {
      var description = $"flowchart TD\n    a[\"{text}\"]";
      var view = new ViewInAWindow(ADiagram.InMarkdown(description), ThemeVariant.Light) { View = { FontSize = 42 } };
      view.Window.RenderFramesUntil(() => view.IsDrawnAsDiagram(description));
      view.Window.RenderFrame().SaveForInspectionAs($"Text in a box, {string.Concat(text.Where(it => char.IsLetter(it) || it == ' ').Take(20))}");
      return PixelsOfADiagram.In(view, description);
   }

   public class is_in_the_middle_of_it_with_room_on_either_side : Text_in_a_box
   {
      void MustBe(string text) => Draw(text).RoomBesideTheText.Must().Satisfy(it => it.Left > 45 && Math.Abs(it.Left - it.Right) <= 10);

      [XFOnUIThread] public void when_it_is_English() => MustBe("Some memories were summarised");
      [XFOnUIThread] public void when_it_is_on_several_lines() => MustBe("Some memories were summarised when memory was low, and some were deleted");
      [XFOnUIThread] public void when_it_is_Swedish() => MustBe("Några minnen är på väg");
      [XFOnUIThread] public void when_it_is_Japanese() => MustBe("注文の合計金額を計算する");
      [XFOnUIThread] public void when_it_is_Korean() => MustBe("주문 합계를 계산한다");
      [XFOnUIThread] public void when_it_has_a_symbol_that_the_font_lacks() => MustBe("Some memories ✓ were kept");
      [XFOnUIThread] public void when_a_part_of_it_is_bold() => MustBe("`Some **memories** were kept`");
   }

   public class has_its_words_apart : Text_in_a_box
   {
      [XFOnUIThread] public void when_all_look_the_same() => Draw("one two three").WordsOnTheLongestLine.Must().Be(3);
      [XFOnUIThread] public void when_one_is_bold() => Draw("`one **two** three`").WordsOnTheLongestLine.Must().Be(3);
      [XFOnUIThread] public void when_one_is_italic_and_another_bold() => Draw("`_one_ two **three** four`").WordsOnTheLongestLine.Must().Be(4);
      [XFOnUIThread] public void when_there_is_a_symbol_between_them() => Draw("one ✓ two").WordsOnTheLongestLine.Must().Be(3);
   }
}
