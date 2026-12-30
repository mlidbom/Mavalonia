using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

///<summary>As <see cref="SidesOfADifference.LinesBefore"/> describes it.</summary>
public class What_each_side_shows
{
   static void Shows(string code, IReadOnlyList<string> before, IReadOnlyList<string> after)
   {
      var sides = DiffInAView.Of(code).Sides;
      sides.LinesBefore.Must().SequenceEqual(before);
      sides.LinesAfter.Must().SequenceEqual(after);
   }

   [XFOnUIThread] public void of_a_diff_that_git_wrote() =>
      Shows("""
            diff --git a/Shop/Order.cs b/Shop/Order.cs
            index 3f2a1b0..9c8d7e6 100644
            --- a/Shop/Order.cs
            +++ b/Shop/Order.cs
            @@ -12,4 +12,4 @@ class Order
             {
            -   int _count;
            +   long _count;
             
             }
            """,
            ["= Shop/Order.cs", "= Lines 12–15", "= {", "-    [int] _count;", "= ", "= }"],
            ["= Shop/Order.cs", "= Lines 12–15", "= {", "+    [long] _count;", "= ", "= }"]);

   [XFOnUIThread] public void of_lines_alone_there_is_no_header() => Shows(" a\n-b\n+c\n d", ["= a", "- b", "= d"], ["= a", "+ c", "= d"]);

   [XFOnUIThread] public void lines_that_were_not_changed_may_have_no_space_before_them() => Shows("if(a)\n{\n-   b();\n+   c();\n}", ["= if(a)", "= {", "-    b();", "= }"], ["= if(a)", "= {", "+    c();", "= }"]);

   [XFOnUIThread] public void the_lines_are_counted_whatever_the_diff_says() =>
      Shows("@@ -5,99 +7,1 @@\n a\n-b\n c", ["= Lines 5–7", "= a", "- b", "= c"], ["= Lines 7–8", "= a", "= c"]);

   [XFOnUIThread] public void one_line_and_none() =>
      Shows("--- a/x\n+++ b/x\n@@ -4,0 +5 @@\n+a", ["= x", "= After line 4"], ["= x", "= Line 5", "+ a"]);

   [XFOnUIThread] public void of_a_file_that_was_added_there_is_one_side() =>
      Shows("diff --git a/new.txt b/new.txt\nnew file mode 100644\n--- /dev/null\n+++ b/new.txt\n@@ -0,0 +1,2 @@\n+a\n+b", [], ["+ new.txt", "+ Lines 1–2", "+ a", "+ b"]);

   [XFOnUIThread] public void of_a_file_that_was_deleted_there_is_one_side() =>
      Shows("--- a/old.txt\n+++ /dev/null\n@@ -1,2 +0,0 @@\n-a\n-b", ["- old.txt", "- Lines 1–2", "- a", "- b"], []);

   [XFOnUIThread] public void of_several_files() =>
      Shows("--- a/one\n+++ b/one\n@@ -1 +1 @@\n-a\n+b\n--- /dev/null\n+++ b/two\n@@ -0,0 +1 @@\n+c\n--- a/three\n+++ b/three\n@@ -8 +8 @@\n-d\n+e",
            ["= one", "= Line 1", "- a", "= three", "= Line 8", "- d"],
            ["= one", "= Line 1", "+ b", "+ two", "+ Line 1", "+ c", "= three", "= Line 8", "+ e"]);

   [XFOnUIThread] public void a_file_that_was_renamed_has_its_name_on_each_side() =>
      Shows("diff --git a/old b/new\nsimilarity index 100%\nrename from old\nrename to new\ndiff --git a/x b/x\n--- a/x\n+++ b/x\n@@ -1 +1 @@\n-a\n+b",
            ["= old", "= x", "= Line 1", "- a"],
            ["= new", "= x", "= Line 1", "+ b"]);

   [XFOnUIThread] public void names_without_the_prefixes_of_git_and_with_a_time() =>
      Shows("--- old/a.txt\t2026-12-30 17:00\n+++ new/a.txt\t2026-12-30 17:01\n@@ -1 +1 @@\n-a\n+b", ["= old/a.txt", "= Line 1", "- a"], ["= new/a.txt", "= Line 1", "+ b"]);

   [XFOnUIThread] public void a_name_is_shown_as_it_is() =>
      Shows("--- a/__init__/`x`*.py\n+++ b/__init__/`x`*.py\n@@ -1 +1 @@\n-a\n+b", ["= __init__/`x`*.py", "= Line 1", "- a"], ["= __init__/`x`*.py", "= Line 1", "+ b"]);

   [XFOnUIThread] public void a_name_that_git_writes_in_quotes_is_shown_without_them_and_with_its_letters() =>
      Shows("""
            diff --git "a/Caf\303\251.md" "b/Caf\303\251.md"
            index 7898192..6178079 100644
            --- "a/Caf\303\251.md"
            +++ "b/Caf\303\251.md"
            @@ -1 +1 @@
            -a
            +b
            diff --git "a/\344\273\212\346\227\245 \360\237\230\200.cs" "b/\344\273\212\346\227\245 \360\237\230\200.cs"
            index 7898192..6178079 100644
            --- "a/\344\273\212\346\227\245 \360\237\230\200.cs"	
            +++ "b/\344\273\212\346\227\245 \360\237\230\200.cs"	
            @@ -1 +1 @@
            -a
            +b
            """,
            ["= Café.md", "= Line 1", "- a", "= 今日 😀.cs", "= Line 1", "- a"],
            ["= Café.md", "= Line 1", "+ b", "= 今日 😀.cs", "= Line 1", "+ b"]);

   [XFOnUIThread] public void a_file_that_was_renamed_can_have_one_of_its_names_in_quotes() =>
      Shows("""
            diff --git a/plain.txt "b/\303\251 \303\274.txt"
            similarity index 100%
            rename from plain.txt
            rename to "\303\251 \303\274.txt"
            diff --git a/x b/x
            --- a/x
            +++ b/x
            @@ -1 +1 @@
            -a
            +b
            """,
            ["= plain.txt", "= x", "= Line 1", "- a"],
            ["= é ü.txt", "= x", "= Line 1", "+ b"]);

   [XFOnUIThread] public void of_a_name_in_quotes_what_is_no_letter_stays_as_it_is_written() =>
      Shows("""
            --- "a/\"one\" \\303 a\tb\033\342\200\250"
            +++ "b/\303(\251\303\251"
            @@ -1 +1 @@
            -a
            +b
            """,
            ["""= "one" \303 a\tb\033\342\200\250""", "= Line 1", "- a"],
            [@"= \303(\251é", "= Line 1", "+ b"]);

   [XFOnUIThread] public void where_the_names_are_left_out_there_is_none() => Shows("--- a/\n+++ b/\n@@ -1 +1 @@\n-a\n+b", ["= Line 1", "- a"], ["= Line 1", "+ b"]);

   [XFOnUIThread] public void removed_and_added_lines_that_look_like_names_are_lines() =>
      Shows("@@ -1,2 +1,2 @@\n a\n--- a comment in SQL\n+++ i;", ["= Lines 1–2", "= a", "- -- a comment in SQL"], ["= Lines 1–2", "= a", "+ ++ i;"]);

   [XFOnUIThread] public void that_a_file_has_no_line_break_at_its_end_is_not_shown() =>
      Shows(" a\n-b\n\\ No newline at end of file\n+b", ["= a", "- b"], ["= a", "+ b"]);

   [XFOnUIThread] public void code_with_fences_in_it_is_shown_as_it_is() =>
      DiffInAView.Of(" # A\n-```cs\n+````cs").Sides.LinesAfter.Must().SequenceEqual(["= # A", "+ ```[`]cs"]);

   [XFOnUIThread] public void of_a_file_that_is_a_diff_itself_the_code_is_shown_as_it_is_written() =>
      Shows("--- a/a.diff\n+++ b/a.diff\n@@ -1,3 +1,3 @@\n  x\n--old\n+-new\n +y",
            ["= a.diff", "= Lines 1–3", "=  x", "- -old", "= +y"],
            ["= a.diff", "= Lines 1–3", "=  x", "+ -new", "= +y"]);

   [XFOnUIThread] public void of_a_file_that_is_a_diff_itself_lines_that_were_not_changed_are_on_neither_red_nor_green()
   {
      var view = DiffInAView.Of("  x\n--old\n+-new\n +y");
      var (side, frame) = (view.Sides.InTheWindow(view.Sides.After, "+y"), view.Window.RenderFrame());
      frame.ColorAt(PixelPoint.FromPoint(new Point(side.Left - 3, side.Center.Y), scale: 1)).Must().Be(frame.ColorAt(PixelPoint.FromPoint(new Point(side.Left - 12, side.Center.Y), scale: 1)));
   }

   [XFOnUIThread] public void a_line_with_a_form_feed_is_one_line() => Shows(" a\n-b\fc\n d", ["= a", "- b c", "= d"], ["= a", "= d"]);

   [XFOnUIThread] public void each_line_that_replaces_a_similar_one_has_its_changed_words_marked_and_those_beside_it_have_not() =>
      Shows("-int total = Sum(a);\n+int total = Sum(a, b);\n+\n+Print(total);", ["- int total = Sum(a);"], ["+ int total = Sum(a[, b]);", "+ ", "+ Print(total);"]);
}
