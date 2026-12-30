using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>Edits documents with images in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public class Editing_at_random_beside_images
{
   static readonly string[] Documents =
   [
      "‸a ![b c](i.png) d\n\n![e](j.png)", "- ![a](i.png)\n- b ![c](j.png)\n  - ![d](i.png)‸", "> ![a\n> b](i.png)\n> c‸\n\n![d](k.png)", "‸| ![a](i.png) | b |\n|---|---|\n| c | ![d\\|e](j.png) |", "**a ![b](i.png)** `c`![d](j.png)‸*e*", "![a][b] ![b]\n\n[b]: i.png‸", "[![a](i.png)](b) ![c](i.pn‸)"
   ];

   static readonly string[] Typed = ["a", " ", "b", "*", "**", "`", "#", "-", ">", "|", "\\", "_", "!", "![", "](i.png)", "![x](j.png)", "![x](", ")", "[", "]", "(", ".png", "1.", "g"];
   static readonly string[] Pasted = ["x", "![y](i.png)", "x ![y](j.png)\nz", "- a\n- ![b](i.png)", "| A |\n|---|\n| ![b](j.png) |", "\\", "> ![q](i.png)", "\n", "![y](missing.png)"];

   [XFOnUIThread] public void never_fails_and_never_writes_the_char_that_stands_for_an_image() => new EditsAtRandom(new ViewWithLoadedImages(), Documents, Typed, Pasted).WhatGoesWrong(countOfSeeds: 500).Must().BeEmpty();

   ///<summary>As an application would, it reads the text by itself after each thing that is done, and has to see what the editor shows.</summary>
   [XFOnUIThread] public void with_the_keyboard_and_the_pointer_always_has_an_application_read_what_is_shown()
   {
      PhysicalKey[] keys = [PhysicalKey.Enter, PhysicalKey.Backspace, PhysicalKey.Delete, PhysicalKey.ArrowUp, PhysicalKey.ArrowDown, PhysicalKey.ArrowLeft, PhysicalKey.ArrowRight, PhysicalKey.Home, PhysicalKey.End, PhysicalKey.B, PhysicalKey.Z];
      RawInputModifiers[] modifiers = [RawInputModifiers.None, RawInputModifiers.None, RawInputModifiers.Shift, RawInputModifiers.Control];
      var wrong = new List<string>();

      for(var seed = 0; seed < 6; seed++)
      {
         var random = new Random(seed);
         var editor = new EditorWithImages(Documents[seed]);
         for(var time = 0; time < 50; time++)
         {
            var before = editor.Markdown;
            switch(random.Next(7))
            {
               case 0 or 1: editor.Type(Typed[random.Next(Typed.Length)]); break;
               case 2 or 3 or 4: editor.Press(keys[random.Next(keys.Length)], modifiers[random.Next(modifiers.Length)]); break;
               case 5: editor.After(() => editor.Window.Click(new Point(random.Next(400), random.Next(200)), modifiers[random.Next(modifiers.Length)])); break;
               case 6: editor.After(() => editor.Editor.ShowsSource = !editor.Editor.ShowsSource); break;
            }

            if(editor.Shown != editor.ReadByTheApplication) wrong.Add($"{before} => {editor.Markdown}: {editor.Shown} is read as {editor.ReadByTheApplication}");
         }
      }

      wrong.Must().BeEmpty();
   }
}
