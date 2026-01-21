namespace Mpa201.ViewModels.EmployeeViewModels
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public int PositionId { get; set; }
        public IFormFile? ImagePath { get; set; }
    }
}
