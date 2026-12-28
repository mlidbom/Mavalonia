using System.Drawing;
using System.Windows.Forms;
using Mavalonia.EditorPlugins.HiddenDesktops;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>A window of an IDE, on a hidden desktop, with a part in it for an editor.</summary>
sealed class WindowOfAnIde : IDisposable
{
   readonly Form _form;
   Panel _partForTheEditor;
   readonly Thread _thread;

   internal WindowOfAnIde(HiddenDesktop desktop)
   {
      using var isShown = new ManualResetEventSlim();
      Form? form = null;
      Panel? part = null;
      _thread = desktop.StartThread(() =>
      {
         form = new Form { Size = new Size(900, 700) };
         part = AddAPart(form, new Size(600, 400));
         form.Shown += (_, _) => isShown.Set();
         Application.Run(form);
      });
      if(!isShown.Wait(TimeSpan.FromSeconds(8))) throw new TimeoutException("The window wasn't shown.");
      _form = form!;
      _partForTheEditor = part!;
   }

   public void Dispose()
   {
      _form.Invoke(_form.Close);
      _thread.Join();
   }

   static Panel AddAPart(Form form, Size size)
   {
      var part = new Panel { Location = new Point(50, 50), Size = size };
      form.Controls.Add(part);
      part.CreateControl();
      return part;
   }

   internal T Do<T>(Func<T> action) => _form.Invoke(action);

   internal nint Handle => Do(() => _form.Handle);

   ///<summary>The part for the editor, by the number that Windows has given it.</summary>
   internal long PartForTheEditor => Do(() => _partForTheEditor.Handle);

   internal Size PartSize
   {
      get => Do(() => _partForTheEditor.ClientSize);
      set => Do(() => _partForTheEditor.Size = value);
   }

   ///<summary>Destroys the part for the editor, as an IDE does when another of its tabs is chosen, and makes another.</summary>
   internal void ReplaceThePartForTheEditor() => Do(() =>
   {
      var size = _partForTheEditor.Size;
      _partForTheEditor.Dispose();
      _partForTheEditor = AddAPart(_form, size);
      return true;
   });
}
