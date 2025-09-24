using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Nome é obrigatório")]
        [Display(Name = "Nome do Produto")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Preço é obrigatório")]
        [Display(Name = "Preço")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal Price { get; set; }
    }
}