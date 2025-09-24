using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalog.Models;

namespace ProductCatalog.Pages
{
    public class ProductsModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void OnGet()
        {
            // Dados de exemplo (em uma aplicação real, viria do banco de dados)
            Products = new List<Product>
            {
                new Product { Id = 1, Name = "Smartphone Samsung", Price = 1299.99m },
                new Product { Id = 2, Name = "Notebook Dell", Price = 2499.99m },
                new Product { Id = 3, Name = "Fone Bluetooth", Price = 199.99m },
                new Product { Id = 4, Name = "Mouse Gamer", Price = 89.99m },
                new Product { Id = 5, Name = "Teclado Mecânico", Price = 299.99m }
            };
        }
    }
}