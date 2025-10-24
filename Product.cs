using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticoDosTest
{
    internal class Product
    {
        public int Id { get; }
        public string Name { get; }
        public double Price { get; }
        public string Category { get; }

        public Product(int id, string name, double price, string category)
        {
            if (price < 0)
                throw new ArgumentException("El precio no puede ser negativo.");

            if (category != "Electrónica" && category != "Alimentos")
                throw new ArgumentException("Categoría inválida. Debe ser 'Electrónica' o 'Alimentos'.");

            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }
    }
}
