using System.ComponentModel.DataAnnotations;

namespace CRUDwithWebAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        public string ProductName { get; set; }

        [Required]
        public Decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
