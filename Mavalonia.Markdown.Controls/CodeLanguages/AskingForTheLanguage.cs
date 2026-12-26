using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>Asks a person for the language of the code that they are about to write, in a <see cref="LanguageBox"/> beside it, and has its fence say what they choose.</summary>
///<remarks>It stops, without a language, once there is nothing to say it of, whoever has changed the document, and when the box is closed by a click elsewhere.</remarks>
sealed class AskingForTheLanguage
{
   readonly RenderedEditorView _view;
   readonly RenderedEditor _editor;
   readonly TypedCodeBlock _code;
   readonly LanguageBox _box;
   readonly PopupBesideTheText _popup;
   readonly LentFocus _focus;
   bool _hasStopped;

   ///<param name="editor">The editor that the code is written in.</param>
   ///<param name="view">Its rendered view.</param>
   ///<param name="code">The code.</param>
   internal AskingForTheLanguage(MarkdownEditor editor, RenderedEditorView view, TypedCodeBlock code)
   {
      _view = view;
      _editor = view.Editor!;
      _code = code;
      _box = new LanguageBox
      {
         LanguagesToChooseFrom = new ListOfCodeLanguages(editor.AddedCodeLanguages),
         PasteTextGesture = editor.PasteTextGesture,
         [!TemplatedControl.FontFamilyProperty] = editor[!TemplatedControl.FontFamilyProperty], // The theme has a font of its own for popups.
         [!TemplatedControl.FontSizeProperty] = editor[!TemplatedControl.FontSizeProperty]
      };
      _popup = new PopupBesideTheText(editor, view, () => view.CaretRectangleAt(code.StartOfTheCode), _box);
      _focus = new LentFocus(view, _box);
   }

   internal void Start()
   {
      _popup.Open();
      _box.HasTheListAbove = _popup.IsAbove;
      _box.TakeTheFocus();

      _box.Chosen += SayTheLanguage;
      _box.LeftEmpty += Stop;
      _box.CodePasted += PasteTheCode;
      _popup.Closed += Stop;
      _focus.LeftTheBox += Stop;
      _editor.Changed += StopIfThereIsNothingToSayItOf;
   }

   ///<summary>Closes the box, without a language. If it had the keyboard focus, the view gets it.</summary>
   internal void Stop()
   {
      if(_hasStopped) return;

      _hasStopped = true;
      _editor.Changed -= StopIfThereIsNothingToSayItOf;
      if(_box.IsKeyboardFocusWithin || TopLevel.GetTopLevel(_view)?.FocusManager.GetFocusedElement() is null) _view.Focus();
      _popup.Close();
      _focus.End();
   }

   void StopIfThereIsNothingToSayItOf(object? sender, EventArgs e)
   {
      if(!_code.HasNoLanguage) Stop();
   }

   void SayTheLanguage(string language)
   {
      Stop();
      _code.SayTheLanguage(language);
      _view.BringTheCaretIntoView();
   }

   void PasteTheCode()
   {
      Stop();
      _view.ClipboardInput.Paste().SurfaceExceptions();
   }
}
