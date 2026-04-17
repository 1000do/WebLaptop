// Project code file locations (maintain this list at the top of each file):
// - Domain\Entities\ProductImage.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ProductImage
    {
        [Key]
        public int ProductImageId { get; set; }
        public int ProductId { get; set; }

        public string ImageUrl { get; set; } = null!;
        public bool IsMain { get; set; }

        public Product Product { get; set; } = null!;


    }
}
