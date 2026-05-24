public interface IordersService
{
     void AddOrders(Orders orders);
     void UpdateOrders(Orders orders);
     void DelateOrders(int id);
     Customers GetOrdersById(int id);
     List<Orders> GetAllOrders();     
}