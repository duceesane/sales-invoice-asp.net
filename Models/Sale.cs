using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [Display(Name = "Macmiilka")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [Display(Name = "Taariikhda")]
        public DateTime Date { get; set; } = DateTime.Now;

        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

        [NotMapped]
        public decimal Total => Items?.Sum(i => i.Quantity * i.UnitPrice) ?? 0;
    }

    public class SaleItem
    {
        public int Id { get; set; }

        public int SaleId { get; set; }
        public Sale? Sale { get; set; }

        [Display(Name = "Alaabta")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Display(Name = "Tirada")]
        [Range(1, int.MaxValue, ErrorMessage = "Tiradu waa inay ka badan tahay 0")]
        public int Quantity { get; set; }

        [Display(Name = "Qiimaha Halkii")]
        public decimal UnitPrice { get; set; }
    }
}
