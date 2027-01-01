using System.Globalization;
using System.Net.WebSockets;
using System.Text.Json;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>The page of the diagram editor as the engine shows it. A person's hands are the engine's own input: <see href="https://chromedevtools.github.io/devtools-protocol/"/>.</summary>
sealed class DiagramEditorPage : IDisposable
{
   readonly ClientWebSocket _connection = new();
   readonly CancellationTokenSource _timeout = new(TimeSpan.FromMinutes(1)); // For all that a specification does here.
   int _commands;

   DiagramEditorPage() {}

   internal static async Task<DiagramEditorPage> Connect(Uri address)
   {
      var page = new DiagramEditorPage();
      await page._connection.ConnectAsync(address, page._timeout.Token);
      return page;
   }

   public void Dispose()
   {
      _connection.Dispose();
      _timeout.Dispose();
   }

   ///<summary>Has the page load an image from <paramref name="address"/>.</summary>
   ///<returns>The part of the page's own policy that keeps it from that.</returns>
   internal async Task<string> FindBlockingPolicy(Uri address) =>
      (await Evaluate($"new Promise(done => {{ addEventListener('securitypolicyviolation', it => done(it.effectiveDirective)); new Image().src = {JsonSerializer.Serialize(address)} }})")).GetString()!;

   ///<summary>Waits until <paramref name="label"/> is drawn in the diagram.</summary>
   internal Task WaitForLabel(string label) => FindCenter(label);

   ///<summary>Waits until the page says why the source can't be drawn, and returns that.</summary>
   internal async Task<string> WaitForError() => (await WaitFor("document.querySelector('#error:not([hidden])')?.textContent")).GetString()!;

   ///<summary>Double-clicks <paramref name="label"/> in the diagram, and types <paramref name="text"/> in place of it.</summary>
   internal async Task ReplaceLabel(string label, string text)
   {
      var center = await FindCenter(label);
      foreach(var clicks in new[] { 1, 2 }) await Click(center, clicks);

      await WaitFor("document.activeElement.isContentEditable");
      await Evaluate("document.execCommand('selectAll')");
      await Type(text);
   }

   ///<summary>Opens the dialog that asks for the name of a new property, of the only object in a diagram of JSON.</summary>
   internal async Task OpenDialogForNewProperty()
   {
      await Click(await FindPoint("document.querySelector('#canvas .json-box-outline')", heightFraction: 1)); // The rest of the box is its properties.
      await Click(await FindPoint("document.querySelector('#canvas button[title=\"Add property\"]')"));
      await WaitFor("document.activeElement.matches('dialog input')");
   }

   ///<summary>Waits until the dialog says why the name in it can't be used, and returns that.</summary>
   internal async Task<string> WaitForRefusalInDialog() => (await WaitFor("document.querySelector('dialog[open] [role=alert]')?.textContent")).GetString()!;

   internal Task WaitUntilDialogIsClosed() => WaitFor("!document.querySelector('dialog[open]')");

   ///<summary>Waits until the page's button for undo is enabled: the source has been changed then.</summary>
   internal Task WaitUntilUndoIsEnabled() => WaitFor("document.querySelector('#bar button[title=\"Undo (Ctrl+Z)\"]')?.disabled === false");

   ///<summary>Types <paramref name="text"/> where the caret is in the page.</summary>
   internal Task Type(string text) => Do("Input.insertText", new { text });

   internal Task PressCtrlAndEnter() => Press("Enter", virtualKey: 13, modifiers: 2);
   internal Task PressEscape() => Press("Escape", virtualKey: 27);

   Task Press(string key, int virtualKey, int modifiers = 0) => Do("Input.dispatchKeyEvent", new { type = "rawKeyDown", key, code = key, windowsVirtualKeyCode = virtualKey, modifiers });

   async Task Click((double X, double Y) point, int clickCount = 1)
   {
      foreach(var type in new[] { "mousePressed", "mouseReleased" })
         await Do("Input.dispatchMouseEvent", new { type, x = point.X, y = point.Y, button = "left", clickCount });
   }

   Task<(double X, double Y)> FindCenter(string label) => FindPoint($"[...document.querySelectorAll('#canvas svg *')].filter(it => !it.children.length && it.textContent.trim() === {JsonSerializer.Serialize(label)}).at(-1)");

   ///<summary>Waits until the page shows <paramref name="element"/>, an expression in JavaScript, and returns the point in the middle of its width, at <paramref name="heightFraction"/> of its height.</summary>
   async Task<(double X, double Y)> FindPoint(string element, double heightFraction = 0.5)
   {
      var point = await WaitFor($$"""
                                  (() => {
                                    const found = {{element}}?.getBoundingClientRect()
                                    return found?.width && [found.x + found.width / 2, found.y + found.height * {{heightFraction.ToString(CultureInfo.InvariantCulture)}}]
                                  })()
                                  """);
      return (point[0].GetDouble(), point[1].GetDouble());
   }

   ///<summary>Waits until JavaScript takes the value of <paramref name="expression"/> as true, and returns it.</summary>
   Task<JsonElement> WaitFor(string expression) => Evaluate($$"""
                                                              new Promise(done => {
                                                                const look = () => {
                                                                  const value = {{expression}}
                                                                  value ? done(value) : setTimeout(look, 10)
                                                                }
                                                                look()
                                                              })
                                                              """);

   ///<summary>The value of <paramref name="expression"/>, or what it promises.</summary>
   async Task<JsonElement> Evaluate(string expression)
   {
      var outcome = await Do("Runtime.evaluate", new { expression, returnByValue = true, awaitPromise = true });
      return outcome.TryGetProperty("exceptionDetails", out var exception) ? throw new InvalidOperationException(exception.ToString()) : outcome.GetProperty("result").GetProperty("value");
   }

   async Task<JsonElement> Do(string method, object parameters)
   {
      var id = ++_commands;
      await _connection.SendAsync(JsonSerializer.SerializeToUtf8Bytes(new { id, method, @params = parameters }), WebSocketMessageType.Text, endOfMessage: true, _timeout.Token);
      while(true)
      {
         var message = await Receive();
         if(message.TryGetProperty("id", out var answered) && answered.GetInt32() == id) return message.TryGetProperty("error", out var error) ? throw new InvalidOperationException($"{method}: {error}") : message.GetProperty("result");
      }
   }

   async Task<JsonElement> Receive()
   {
      using var message = new MemoryStream();
      var buffer = new byte[16 * 1024];
      while(true)
      {
         var part = await _connection.ReceiveAsync(buffer, _timeout.Token);
         await message.WriteAsync(buffer.AsMemory(0, part.Count), _timeout.Token);
         if(part.EndOfMessage) return JsonElement.Parse(message.ToArray());
      }
   }
}
