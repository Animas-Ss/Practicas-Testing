using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticoDosTest
{
    internal class ProductManager
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public Product? FindProductByName(string name)
        {
            return products.Find(p => p.Name.ToLower() == name.ToLower());
        }

        public double CalculateTotalPrice(Product product)
        {
            double tax = product.Category == "Electrónica" ? 0.10 : 0.05;
            return product.Price + (product.Price * tax);
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }
    }
}
