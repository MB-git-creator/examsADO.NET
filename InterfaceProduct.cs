public interface IproductService
{
     void AddProduct(Products products);
     void UpdateProduct(Products products);
     void DelateProduct(int id);
     Customers GetProductById(int id);
     List<Products> GetAllProducts();     
}