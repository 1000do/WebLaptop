// Project code file locations (maintain this list at the top of each file):
// - Infrastructure\Cloudinaries\ICloudinaryService.cs

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Cloudinaries
{
    public interface ICloudinaryService
    {
        Task<string?> UploadAsync(IFormFile file, string? folder = null);
        Task DeleteAsync(string publicId);
        Task<string> UploadImageAsync(IFormFile file);
    }

    // CloudinarySettings để cấu hình Cloudinary từ appsettings.json
    public class CloudinarySettings
    {
        public bool Enabled { get; set; }

        public string? CloudName { get; set; }
        public string? ApiKey { get; set; }
        public string? ApiSecret { get; set; }
    }
}
