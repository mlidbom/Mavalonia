namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

///<summary>A diff that some of the specifications show.</summary>
static class ADiff
{
   internal const string Code =
      """
      --- a/Shop/Order.cs
      +++ b/Shop/Order.cs
      @@ -12,13 +12,16 @@
       public sealed class Order
       {
          readonly List<OrderLine> _lines = [];
      -   decimal _total;
       
          public void Add(OrderLine line)
          {
      -      _lines.Add(line);
      -      _total += line.Price;
      +      _lines.Add(line.Checked());
          }
       
      -   public decimal Total => _total;
      +   public decimal Total => _lines.Sum(it => it.Price * it.Quantity);
      +
      +   public void Remove(OrderLine line)
      +   {
      +      _lines.Remove(line);
      +   }
       }
      @@ -58,4 +61,4 @@
          static void Print(Order order)
          {
      -      Console.WriteLine(order.Total);
      +      Console.WriteLine($"{order.Total:C}");
          }
      """;

   internal static readonly string Markdown = InMarkdown(Code);

   internal static string InMarkdown(string code) => $"```diff\n{code}\n```";
}
