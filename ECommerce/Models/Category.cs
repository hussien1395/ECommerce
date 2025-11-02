using ECommerce.Validations;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ECommerce.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="هذا الحقل مطلوب")]
        //[MinLength(3)]
        //[MaxLength(20)]
        //[DeniedValues("Umdorman","Khartom")]
        //[AllowedValues("Umdorman","Khartom")]
        [CustomLength(2,20)]
        public string Name { get; set; }
        //[MaxLength(250)]
        [CustomLength(2, 20)]
        public string Description { get; set; }
        public bool Status { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
