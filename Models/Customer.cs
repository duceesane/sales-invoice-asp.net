using System.ComponentModel.DataAnnotations;

namespace SalesApp.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Magaca macmiilka waa lagama maarmaan")]
        [Display(Name = "Magaca Macmiilka")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Telefoonka")]
        public string? Phone { get; set; }

        [Display(Name = "Cinwaanka")]
        public string? Address { get; set; }

        public ICollection<Sale>? Sales { get; set; }
    }
}
