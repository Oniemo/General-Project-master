using System.ComponentModel.DataAnnotations;

namespace test2.Shared.Dtos
{
    public class SaveProductDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [StringLength(300)]
        public string Addres { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string Status { get; set; } = string.Empty;

        [StringLength(200)]
        public string TitleOfStatus { get; set; } = string.Empty;
    }
}
