using Microsoft.AspNetCore.Mvc.RazorPages;
using Exercicio8.Models;

namespace Exercicio8.Pages
{
    public class ProductsModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void OnGet()
        {
            Products = new List<Product>
            {
                new Product 
                { 
                    Id = 1, 
                    Name = "Smartphone", 
                    Price = 1299.99m, 
                    Description = "Smartphone moderno",
                    Category = "Eletrônicos"
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "Notebook", 
                    Price = 2499.99m, 
                    Description = "Notebook para trabalho",
                    Category = "Informática"
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Fone Bluetooth", 
                    Price = 199.99m, 
                    Description = "Fone sem fio",
                    Category = "Áudio"
                }
            };
        }
    }
}