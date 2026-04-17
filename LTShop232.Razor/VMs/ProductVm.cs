// Project code file locations (maintain this list at the top of each file):
// - LTShop232.Razor\VMs\ProductVm.cs

// LTShop232.Razor/VMs/ProductVm

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTShop232.Razor.VMs
{
    public class ProductViewVm
    {

        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Company { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }

        // Tính toán giá bán
        public decimal SalePrice => Price * (1 - (Discount ?? 0) / 100m);

        // ✅ THÊM CÁC ID NÀY ĐỂ MAPPING NGƯỢC LẠI FORM SỬA
        public int CategoryId { get; set; }
        public int? TypeId { get; set; }
        public int? CpuId { get; set; }
        public int? ColorId { get; set; }


        // Các trường tên hiển thị
        public string? CategoryName { get; set; }
        public string? ProductTypeName { get; set; }
        public string? CpuName { get; set; }
        public string? ColorName { get; set; }

        public string? MainImage { get; set; }
        public List<string> Images { get; set; } = new();
        public string? ProductImage { get; set; }
    }


    public class ProductFormVm
    {
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public decimal Price { get; set; }
        public int Stock { get; set; }
        public decimal? Discount { get; set; }

        // ===== FK =====
        [Required]
        public int CategoryId { get; set; }      // int → OK
        public string? CategoryName { get; set; } // for display only
        public int? TypeId { get; set; }      // string FK → NULLABLE
        public string? TypeName { get; set; }    // for display only
        public int? CpuId { get; set; }       // string FK → NULLABLE
        public string? CpuName { get; set; }     // for display only
        public int? ColorId { get; set; }        // int? FK
        public string? ColorName { get; set; }    // for display only

        // ===== TEXT =====
        public string? Description { get; set; }
        public string? Company { get; set; }

        // ===== IMAGE =====
        public string? MainImageKey { get; set; } = "";  

        public List<string> ExistingImages { get; set; } = new();
        public List<IFormFile> NewImages { get; set; } = new();
        public List<string> RemoveImages { get; set; } = new();
    }

    public class WishlistFormVm
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
    }

}