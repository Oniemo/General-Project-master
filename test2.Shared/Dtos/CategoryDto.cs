using System.ComponentModel.DataAnnotations;

namespace test2.Shared.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}