using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Popups;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>Asks a person for the language of the code that they are about to write, in a <see cref="LanguageBox"/> beside it, and has its fence say what they choose.</summary>
///<remarks>It stops, without a language, once there is nothing to say it of, whoever has changed the document, and when the box is closed by a click elsewhere.</remarks>
sealed class AskingForTheLanguage
{
   readonly RenderedEditorView _view;
   readonly RenderedEditor _renderedEditor;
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
      _renderedEditor = view.Editor!;
      _code = code;
      _box = new LanguageBox
      {
         LanguagesToChooseFrom = new ListOfCodeLanguages(editor.AddedCodeLanguages),
         PasteTextGesture = editor.PasteTextGesture
      };
      _popup = new PopupBesideTheText(editor, view, () => view.CaretRectangleAt(code.StartOfTheCode), _box);
      _focus = new LentFocus(view, _box);
   }

   internal void Start()
   {
      _box.Chosen += SayTheLanguage;
      _box.LeftEmpty += Stop;
      _box.CodePasted += PasteTheCode;
      _popup.Closed += Stop;
      _focus.LeftTheBox += Stop;
      _renderedEditor.Changed += StopIfThereIsNothingToSayItOf;

      _popup.Open();
      _box.HasTheListAbove = _popup.IsAbove;
      _box.TakeTheFocus();
   }

   ///<summary>Closes the box, without a language. If it had the keyboard focus, the view gets it.</summary>
   internal void Stop()
   {
      if(_hasStopped) return;

      _hasStopped = true;
      _renderedEditor.Changed -= StopIfThereIsNothingToSayItOf;
      if(HasTheFocus) _view.Focus();
      _popup.Close();
      _focus.End();
   }

   ///<summary>Whether the box has the keyboard focus, or had it until it was closed, such as by a click elsewhere: nothing has it then.</summary>
   //review: Is GetFocusedElement() is null needed? All specifications pass without it with Avalonia 12.1.5, whether the box is a window of its own or drawn inside that of the editor.
   // As the box that has the focus is closed, Avalonia's FocusManager gives the focus back to what had it last in the editor's window, which is the view. So nothing was seen to be without the focus here.
   bool HasTheFocus => _box.IsKeyboardFocusWithin || TopLevel.GetTopLevel(_view)?.FocusManager.GetFocusedElement() is null;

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
