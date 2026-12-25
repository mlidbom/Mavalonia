namespace Shop;

record Order(string Customer, decimal Total);

class Shop
{
   #region ordering
   public async Task<Order> Sell(Basket basket, string customer)
   {
      var order = new Order(customer, basket.Total);
      await Pay(order);
      return order;
   }
   #endregion

   // <paying>
   Task Pay(Order order) =>
      order.Total > 0
         ? _bank.Charge(order.Customer, order.Total)
         : Task.CompletedTask;
   // </paying>
}
