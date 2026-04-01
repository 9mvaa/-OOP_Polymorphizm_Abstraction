
using OOPAbstraction.Models;

namespace OOPAbstraction.Data
{
    internal class AppDbContext
    {
        private Product[] products = new Product[3];
        private int _count = 0;

        public void Add(Product product)
        {
            product.Id = _count + 1;
            products[_count] = product;
            _count++;
        }
        public Product[] GetAll()
        {
            return products;
        }   

        public Product[] FindProduct(string text)
        {
            Product[] datas = products.Where(m => m.Name.Trim().ToLower().Contains(text.Trim().ToLower())).ToArray();
            return datas;
        }
    }
}
