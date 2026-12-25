using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>The connection to the IDE that started the process. Each message is a line of JSON.</summary>
sealed class IdeConnection : IDisposable
{
   readonly StreamReader _fromTheIde;
   readonly StreamWriter _toTheIde;
   readonly Channel<MessageToIde> _toSend = Channel.CreateUnbounded<MessageToIde>(new UnboundedChannelOptions { SingleReader = true });

   internal IdeConnection(Stream fromTheIde, Stream toTheIde)
   {
      _fromTheIde = new StreamReader(fromTheIde, Encoding.UTF8);
      _toTheIde = new StreamWriter(toTheIde, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true, NewLine = "\n" };
   }

   public void Dispose()
   {
      _fromTheIde.Dispose();
      _toTheIde.Dispose();
   }

   ///<summary>Never waits for the IDE.</summary>
   internal void Send(MessageToIde message)
   {
      if(!_toSend.Writer.TryWrite(message)) throw new InvalidOperationException("The connection to the IDE no longer takes messages.");
   }

   ///<summary>Gives <paramref name="handle"/> each message from the IDE, and sends those to it, until the IDE closes the connection, which it does by ending too, however it ends.</summary>
   internal async Task Run(Action<MessageFromIde> handle)
   {
      var endsFirst = await Task.WhenAny(ReceiveAll(handle), SendAll()).ConfigureAwait(false);
      await endsFirst.ConfigureAwait(false);
   }

   async Task ReceiveAll(Action<MessageFromIde> handle)
   {
      while(await _fromTheIde.ReadLineAsync().ConfigureAwait(false) is {} line) handle(JsonSerializer.Deserialize(line, Messages.Default.MessageFromIde)!);
   }

   async Task SendAll()
   {
      await foreach(var message in _toSend.Reader.ReadAllAsync().ConfigureAwait(false))
         await _toTheIde.WriteLineAsync(JsonSerializer.Serialize(message, Messages.Default.MessageToIde)).ConfigureAwait(false);
   }
}
