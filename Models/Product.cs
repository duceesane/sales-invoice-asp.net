using System.ComponentModel.DataAnnotations;

namespace SalesApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Magaca alaabta waa lagama maarmaan")]
        [Display(Name = "Magaca Alaabta")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Qiimaha")]
        [Range(0, double.MaxValue, ErrorMessage = "Qiimuhu waa inuu noqdaa nambar wanaagsan")]
        public decimal Price { get; set; }

        [Display(Name = "Tirada Stock-ga")]
        public int Stock { get; set; }

        public ICollection<SaleItem>? SaleItems { get; set; }
    }
}
