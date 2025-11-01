using System;
using System.Linq;

namespace ConsoleApp9
{
    public class ProductService
    {
        public Product[] Products { get; }
        public int ProductLimit { get; }
        public decimal TotalIncome { get; private set; }

        public ProductService(int limit)
        {
            ProductLimit = limit;
            Products = new Product[limit];
        }

        public bool AddProduct(Product product)
        {
            if (product == null) return false;
            if (Products.Count(p => p != null) >= ProductLimit) return false;
            if (Products.Any(p => p != null && p.Name == product.Name)) return false;
            for (int i = 0; i < Products.Length; i++)
            {
                if (Products[i] == null)
                {
                    Products[i] = product;
                    return true;
                }
            }
            return false;
        }

        public bool SellProduct(string name)
        {
            var p = Products.FirstOrDefault(x => x != null && x.Name == name);
            if (p == null || p.Count <= 0) return false;
            p.Count -= 1;
            TotalIncome += p.Price;
            return true;
        }
    }
}