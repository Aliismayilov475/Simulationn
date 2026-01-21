using System.ComponentModel.DataAnnotations;

namespace Mpa201.ViewModels.EmployeeViewModels
{
    public class ProductCreateVM
    {
        [Required, MaxLength(256), MinLength(3)]
        public string Title { get; set; } = string.Empty;
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int PositionId { get; set; }
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
