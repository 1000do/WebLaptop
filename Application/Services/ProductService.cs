using Application.Common.DTOs;
using Application.IServices;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Cloudinaries;
using Infrastructure.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly ICategoryRepository _cateRepo;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinary;
        private readonly IProductImageRepository _imageRepo;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IProductRepository repo,
            IMapper mapper,
            ICloudinaryService cloudinary,
            IProductImageRepository imageRepo,
            ICategoryRepository cateRepo,
            ILogger<ProductService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _cloudinary = cloudinary;
            _imageRepo = imageRepo;
            _cateRepo = cateRepo;
            _logger = logger;
        }

        // =========================
        // GET
        // =========================
        public async Task<List<ProductViewDto>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();
            return _mapper.Map<List<ProductViewDto>>(products);
        }

        public async Task<ProductViewDto?> GetByIdAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductViewDto>(product);
        }

        // =========================
        // CREATE
        // =========================
        public async Task CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            product.CreatedAt = DateTime.Now;

            await _repo.AddAsync(product);

            // 1. Tạo đường dẫn folder: lts232/products/laptop
            string folderPath = await GetFolderByCategory(dto.CategoryId);

            // 2. Upload ảnh
            await HandleImagesAsync(product, dto.NewImages, dto.MainImageKey, folderPath);

            EnsureMainImage(product);
            await _repo.SaveChangesAsync();
        }

        // =========================
        // UPDATE
        // =========================
        public async Task UpdateAsync(ProductUpdateDto dto)
        {
            var product = await _repo.GetByIdAsync(dto.ProductId);
            if (product == null) throw new Exception("Not found");

            _mapper.Map(dto, product);

            product.CategoryId = dto.CategoryId;
            product.TypeId = dto.TypeId;
            product.CpuId = dto.CpuId;
            product.ColorId = dto.ColorId;

            product.ProductImages ??= new List<ProductImage>();

            // 1. Xóa ảnh cũ
            var remove = product.ProductImages
                .Where(x => dto.RemoveImages.Contains(x.ImageUrl))
                .ToList();

            foreach (var img in remove)
            {
                var publicId = await GetPublicIdFromURL(img.ImageUrl);
                if (!string.IsNullOrEmpty(publicId))
                {
                    await _cloudinary.DeleteAsync(publicId);
                }
                product.ProductImages.Remove(img);
            }
            // 2. Reset Main
            foreach (var img in product.ProductImages) img.IsMain = false;
            // lưu tránh trùng Ismain 
            await _repo.SaveChangesAsync();
            // 3. Upload ảnh mới vào folder
            string folderPath = await GetFolderByCategory(dto.CategoryId);
            await HandleImagesAsync(product, dto.NewImages, dto.MainImageKey, folderPath);

            // 4. Set Main từ ảnh cũ
            if (!string.IsNullOrEmpty(dto.MainImageKey) && dto.MainImageKey.StartsWith("old-"))
            {
                if (int.TryParse(dto.MainImageKey.Replace("old-", ""), out int index))
                {
                    // Kiểm tra index hợp lệ
                    if (index >= 0 && index < product.ProductImages.Count)
                    {
                        product.ProductImages.ElementAt(index).IsMain = true;
                    }
                }
            }

            EnsureMainImage(product);
            await _repo.SaveChangesAsync();
        }

        // =========================
        // DELETE
        // =========================
        public async Task DeleteAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return;

            if (product != null)
            {
                foreach (var img in product.ProductImages)
                {
                    var publicId = await GetPublicIdFromURL(img.ImageUrl);
                    if (!string.IsNullOrEmpty(publicId))
                    {
                        await _cloudinary.DeleteAsync(publicId);
                    }
                    product.ProductImages.Remove(img);
                }
            }
            await _repo.DeleteAsync(product);
        }

        // ================= HELPER =================

        private async Task<string> GetPublicIdFromURL(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                // 1. tìm vị trí "/upload/"
                int uploadIndex = url.IndexOf("/upload/");
                if (uploadIndex == -1) return null;
                // 2. lấy phần sau /upload/ 
                string path = url.Substring(uploadIndex + 8);

                // 3. Bỏ phần version
                int slashIndex = path.IndexOf("/");
                if (slashIndex == -1 && path.StartsWith("v"))
                {
                    // Kiểm tra cso phải số version (v + số)
                    string versionSegment = path.Substring(0, slashIndex);
                    if (versionSegment.Length > 1 && char.IsDigit(versionSegment[1]))
                    {
                        path = path.Substring(0, slashIndex + 1);
                    }

                }
                // 4. bỏ đuôi mở rộng
                int dotIndex = path.IndexOf(".");
                if (dotIndex != -1)
                {
                    path = path.Substring(0, dotIndex);
                }
                _logger.LogInformation($"path: {path}");
                return path;

            }
            catch
            {
                return null;
            }
        }
        private async Task<string> GetFolderByCategory(int categoryId)
        {
            var category = await _cateRepo.GetCategoryByIdAsync(categoryId);
            // Chuẩn hóa tên: "Laptop Gaming" -> "laptop-gaming"
            var cateName = category != null
                ? category.Name.Trim().ToLower().Replace(" ", "-")
                : "other";

            return $"lts232/products/{cateName}";
        }

        private async Task HandleImagesAsync(
            Product product,
            List<IFormFile> files,
            string? mainKey,
            string folder)
        {
            if (files == null || files.Count == 0) return;

            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var url = await _cloudinary.UploadAsync(file, folder);

                // Kiểm tra null để tránh lỗi DB
                if (!string.IsNullOrEmpty(url))
                {
                    bool isMain = mainKey == $"new-{i}";
                    product.ProductImages.Add(new ProductImage
                    {
                        ProductId = product.ProductId,
                        ImageUrl = url,
                        IsMain = isMain
                    });
                }
            }
        }

        private void EnsureMainImage(Product product)
        {
            if (!product.ProductImages.Any()) return;
            if (!product.ProductImages.Any(x => x.IsMain))
                product.ProductImages.First().IsMain = true;
        }
    }
}