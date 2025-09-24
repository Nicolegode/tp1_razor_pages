using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalog.Models;

namespace ProductCatalog.Pages
{
    public class AddProductModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; } = new Product();
        
        public bool ShowSuccess { get; set; } = false;

        public void OnGet()
        {
            // Inicializa a página
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Aqui você salvaria no banco de dados
            // Por enquanto, apenas exibe os dados
            ShowSuccess = true;
            
            return Page();
        }
    }
}