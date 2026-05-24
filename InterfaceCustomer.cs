public interface IcustomersService
{
     void AddCustomers(Customers customers);
     void UpdateCustomers(Customers customers);
     void DelateCustomers(int id);
     Customers GetCustomersById(int id);
     List<Customers> GetAllCustomers();     
}