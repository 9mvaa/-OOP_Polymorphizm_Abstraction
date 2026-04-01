

using OOPAbstraction.Data;
using OOPAbstraction.Models;

namespace OOPAbstraction.Controllers
{
    internal class ProductControllers
    {
        private readonly AppDbContext _context;

        public ProductControllers()
        {
            _context = new AppDbContext();
        }

        public void Create(string name, string color, double price)
        {
            Product product = new()
            {
                Name = name,
                Color = color,
                Price = price
            };
            _context.Add(product);
        }

        public void ShowProducts()
        {
            var result = _context.GetAll();
            foreach (var item in result)
            {
                Console.WriteLine($"Id: {item.Id} Name {item.Name} Price: {item.Price} " +
                                  $"Color: {item.Color} Date: {item.CreatedDate} ");
            }
        }

        public void Search(string text)
        {
            var result = _context.FindProduct(text);
            foreach (var item in result)
            {
                Console.WriteLine($"Id: {item.Id} Name: {item.Name} Price: {item.Price} " +
                                  $"Color: {item.Color} Date: {item.CreatedDate} ");
            }

        }
    }
}
