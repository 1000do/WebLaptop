using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging; // Thư viện Log chuẩn .NET
using Microsoft.Extensions.Options;

namespace Infrastructure.Cloudinaries
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary? _cloudinary;
        private readonly CloudinarySettings _settings;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(
            IOptions<CloudinarySettings> options,
            ILogger<CloudinaryService> logger)
        {
            _settings = options.Value;
            _logger = logger;

            if (_settings.Enabled &&
              !string.IsNullOrEmpty(_settings.CloudName) &&
              !string.IsNullOrEmpty(_settings.ApiKey) &&
              !string.IsNullOrEmpty(_settings.ApiSecret))
            {
                var acc = new Account(
                    _settings.CloudName,
                    _settings.ApiKey,
                    _settings.ApiSecret
                );
                _cloudinary = new Cloudinary(acc);
                _cloudinary.Api.Secure = true;
            }
            else
            {
                _logger.LogError("⚠️ [Cloudinary] Thiếu cấu hình trong appsettings.json!");
            }
        }

        public async Task<string?> UploadAsync(IFormFile file, string? folder = "lts232/products")
        {
            if (_cloudinary == null)
            {
                _logger.LogError("❌ [Upload Fail] Cloudinary chưa được khởi tạo.");
                return null;
            }

            if (file == null || file.Length == 0) return null;

            try
            {
                using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Overwrite = true
                };

                if (!string.IsNullOrEmpty(folder))
                {
                    uploadParams.Folder = folder;
                }

                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error != null)
                {
                    _logger.LogError($"❌ [Cloudinary API Error] {result.Error.Message}");
                    return null;
                }

                _logger.LogInformation($"✅ [Upload Success] {result.SecureUrl}");
                return result.SecureUrl?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError($"🔥 [Upload Exception] {ex.Message}");
                return null;
            }
        }

        public async Task DeleteAsync(string publicId)
        {
            if (_cloudinary == null || string.IsNullOrEmpty(publicId)) return;
            try
            {
                await _cloudinary.DestroyAsync(new DeletionParams(publicId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Lỗi xóa ảnh: {ex.Message}");
            }
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new Exception("File không hợp lệ");

            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "staffs" // folder trên cloudinary
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.Error != null)
                throw new Exception(result.Error.Message);

            return result.SecureUrl.ToString();
        }
    }
}