using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem.Models
{
    public class Event
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Título é obrigatório")]
        [Display(Name = "Título do Evento")]
        [StringLength(100, ErrorMessage = "Título deve ter no máximo 100 caracteres")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Data é obrigatória")]
        [Display(Name = "Data do Evento")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; } = DateTime.Now.AddDays(1);
        
        [Required(ErrorMessage = "Local é obrigatório")]
        [Display(Name = "Local do Evento")]
        [StringLength(200, ErrorMessage = "Local deve ter no máximo 200 caracteres")]
        public string Location { get; set; } = string.Empty;
        
        [Display(Name = "Descrição")]
        [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}