using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Models;
using System.Text.Json;
using System.IO;

namespace StockFlowApi.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        public ProductService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            List<ProductResponseDto> list = await _db.Products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToListAsync();

            return list;
        }
        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            return await _db.Products.Where(p => p.Id == id).Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).FirstOrDefaultAsync();
        }
        public async Task<ServiceResponse<ProductResponseDto>> CreateAsync(ProductCreateDto dto)
        {
            //null, same sku, price control, stock control, category id not found

            if(dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Sku))
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "Product name and SKU are required."
                };
            }
            if (dto.Price <= 0)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = $"Product price cannot be 0 or negative."
                };
            }
            if (dto.StockQuantity < 0)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = $"Product stock quantity cannot be negative."
                };
            }

            string trimmedName = dto.Name.Trim();
            string cleanSku = dto.Sku.Trim().ToUpper();

            if (await _db.Products.AnyAsync(p => p.Sku == cleanSku))
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = $"A product with SKU '{cleanSku}' already exists."
                };
            }

            Category? category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if(category == null)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = $"Product requires a valid category."
                };
            }

            Product newProduct = new Product
            {
                Name = trimmedName,
                Sku = cleanSku,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            _db.Products.Add(newProduct);
            await _db.SaveChangesAsync();

            return new ServiceResponse<ProductResponseDto>
            {
                IsSuccess = true,
                Message = $"Product {newProduct.Name} created successfully.",
                Data = new ProductResponseDto
                {
                    Id = newProduct.Id,
                    Name = newProduct.Name,
                    Sku = newProduct.Sku,
                    Price = newProduct.Price,
                    StockQuantity = newProduct.StockQuantity,
                    CategoryId = category.Id,
                    CategoryName = category.Name
                }
            };
        }
        public async Task<ServiceResponse<ProductResponseDto>> UpdateAsync(int id, ProductCreateDto dto)
        {
            //id check, null-name-sku(self) check, price and stock check, category check, detail sku check

            if(dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Sku))
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = $"Product name and SKU are required."
                };
            }
            if (dto.Price <= 0)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = $"Product price cannot be 0 or negative."
                };
            }
            if(dto.StockQuantity < 0)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = $"Product stock quantity cannot be negative."
                };
            }

            Product? oldProduct = await _db.Products.FirstOrDefaultAsync(p => p.Id == id); 

            if(oldProduct == null)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = $"Product not found."
                };
            }

            string trimmedName = dto.Name.Trim();
            string cleanSku = dto.Sku.Trim().ToUpper();

            if(await _db.Products.AnyAsync(p => p.Id != id && p.Sku == cleanSku))
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = $"Product SKU already taken."
                };
            }

            Category? category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if(category == null)
            {
                return new ServiceResponse<ProductResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = $"Category id {dto.CategoryId} not found."
                };
            }

            oldProduct.Name = trimmedName;
            oldProduct.Sku = cleanSku;
            oldProduct.Price = dto.Price;
            oldProduct.StockQuantity = dto.StockQuantity;
            oldProduct.CategoryId = dto.CategoryId;
            await _db.SaveChangesAsync();

            return new ServiceResponse<ProductResponseDto>
            {
                IsSuccess = true,
                Message = $"Product updated successfully.",
                Data = new ProductResponseDto
                {
                    Id = oldProduct.Id,
                    Name = trimmedName,
                    Sku = cleanSku,
                    Price = dto.Price,
                    StockQuantity = dto.StockQuantity,
                    CategoryId = category.Id,
                    CategoryName = category.Name
                }
            };
        }
        public async Task<ServiceResponse> DeleteAsync(int id)
        {
            Product? product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if(product == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "Product not found."
                };
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return new ServiceResponse
            {
                IsSuccess = true,
                Message = "Product deleted successfully."
            };
        }
        public async Task<ServiceResponse> ExportJsonAsync()
        {
            List<ProductResponseDto> list = await GetAllAsync();

            if(list.Count == 0)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "No products found to export."
                };
            }

            try
            {
                string jsonText = JsonSerializer.Serialize(list);
                await File.WriteAllTextAsync("products_backup.json", jsonText);

                return new ServiceResponse
                {
                    IsSuccess = true,
                    Message = "Products exported to JSON successfully."
                };
            }
            catch(Exception ex)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.InternalServerError,
                    Message = $"Failed to export products: {ex.Message}"
                };
            }
        }
        public async Task<List<CategoryStockReportDto>> StockReportAsync()
        {
            List<CategoryStockReportDto> report = await _db.Products.GroupBy(p => p.Category).Select(g => new CategoryStockReportDto
            {
                CategoryId = g.Key.Id,
                CategoryName = g.Key.Name,
                ProductCount = g.Count(),
                TotalStock = g.Sum(p=> p.StockQuantity),
                TotalValue = g.Sum(p=> p.Price * p.StockQuantity)
            }).ToListAsync();

            return report;
        }
    }
}
