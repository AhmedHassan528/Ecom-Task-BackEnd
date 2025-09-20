using Authentication_With_JWT.Models.Auth;
using Authentication_With_JWT.Models.EcomModels;
using Microsoft.EntityFrameworkCore;

namespace Authentication_With_JWT.Services.EcomServices
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment hosting;

        public ProductService(ApplicationDbContext context, IWebHostEnvironment hosting)
        {
            _context = context;
            this.hosting = hosting;
        }

        public async Task<Product> CreateAsync(Product product)
        {

            try
            {
                if (product.ImageCoverFile != null)
                {
                    var coverFilePath = await SaveFileAsync(product.ImageCoverFile, "ProductImages");
                    product.ImagePath = coverFilePath;
                }
                else
                {
                    throw new Exception("Must add cover Image");
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                product.ProductCode = $"P{product.Id}";

                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return product;
            }
            catch (Exception)
            {
                return null!;
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                return await _context.Products.AsNoTracking().ToListAsync();
            }
            catch (Exception)
            {
                return null!;
            }
        }

        public async Task<Product?> GetByCodeAsync(string productCode)
        {
            try
            {
                return await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == productCode);
            }
            catch (Exception)
            {
                return null!;
            }
        }



        public async Task<Product?> UpdateAsync(string productCode, Product updatedProduct)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductCode == productCode);
            if (product == null) return null;

            product.Name = updatedProduct.Name;
            product.Category = updatedProduct.Category;
            product.Price = updatedProduct.Price;
            product.MinimumQuantity = updatedProduct.MinimumQuantity;
            product.DiscountRate = updatedProduct.DiscountRate;

            if (updatedProduct.ImageCoverFile != null)
            {
                // delete old file if exists
                DeleteFile(product.ImagePath);

                // save new one
                var coverFilePath = await SaveFileAsync(updatedProduct.ImageCoverFile, "ProductImages");
                product.ImagePath = coverFilePath;
            }

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(string productCode)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductCode == productCode);
            if (product == null) return false;

            // delete image if exists
            DeleteFile(product.ImagePath);

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }




        private async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            var uploadPath = Path.Combine(hosting.WebRootPath, folderName);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"https://localhost:7241/{folderName}/{fileName}";
        }

        private void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var fullPath = Path.Combine(hosting.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
