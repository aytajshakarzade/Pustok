using Pustok.Models.Base;

namespace Pustok.Models
{
    public class Product: BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }


    }
}
