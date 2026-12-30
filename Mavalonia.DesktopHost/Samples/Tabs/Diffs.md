# Diffs

The total is now worked out from the lines, so that it's right after one is removed:

```diff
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
```

A few lines, as people write them:

```diff
if(order.IsPaid)
{
-   Ship(order);
+   if(order.IsInStock) Ship(order);
}
```

A file that was added:

```diff
diff --git a/shop.json b/shop.json
new file mode 100644
--- /dev/null
+++ b/shop.json
@@ -0,0 +1,3 @@
+{
+  "currency": "SEK"
+}
```

And after it, more text.
