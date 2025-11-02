using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Brand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [MinLength(3)]
        [MaxLength(20)]
        public string Name { get; set; }
        [MaxLength(250)]
        public string Description { get; set; }
        public string Img { get; set; } = "defaultImg.png";
        public bool Status { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
