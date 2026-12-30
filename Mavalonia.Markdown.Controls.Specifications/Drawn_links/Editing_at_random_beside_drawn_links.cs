using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>Edits documents with drawn links in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public class Editing_at_random_beside_drawn_links
{
   static readonly string[] Documents =
   [
      "‸a [b c](chip:i) d\n\n[e](chip:j)", "- [a](chip:i)\n- b [c](chip:j)\n  - [d](chip:i)‸", "> [a\n> b](chip:i)\n> c‸\n\n[d](chip:k)", "‸| [a](chip:i) | b |\n|---|---|\n| c | [d\\|e](chip:j) |", "**a [b](chip:i)** `c`[d](chip:j)‸*e*", "[a][b] [b]\n\n[b]: chip:i‸", "[a](b) [![c](d)](chip:i) [e](chip:‸)", "- [ ] [a](chip:i) b‸"
   ];

   static readonly string[] Typed = ["a", " ", "b", "*", "**", "`", "#", "-", ">", "|", "\\", "_", "!", "[", "](chip:i)", "[x](chip:j)", "[x](", ")", "]", "(", "chip:", "<", "<chip:l>", "1.", "g"];
   static readonly string[] Pasted = ["x", "[y](chip:i)", "x [y](chip:j)\nz", "- a\n- [b](chip:i)", "| A |\n|---|\n| [b](chip:j) |", "\\", "!", "> [q](chip:i)", "\n", "[y](missing)"];

   [XFOnUIThread] public void never_fails_and_never_writes_the_char_that_stands_for_a_link() => new EditsAtRandom(new ViewWithDrawnLinks(), Documents, Typed, Pasted).WhatGoesWrong(countOfSeeds: 500).Must().BeEmpty();
}
