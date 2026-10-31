using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Models;

namespace StockFlowApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;
        public CategoryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            return await _db.Categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                TotalProducts = c.Products.Count
            }).ToListAsync();
        }
        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            return await _db.Categories.Where(c=> c.Id == id).Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                TotalProducts = c.Products.Count
            }).FirstOrDefaultAsync();
        }
        public async Task<ServiceResponse<CategoryResponseDto>> CreateAsync(CategoryCreateDto dto)
        {
            ServiceResponse<CategoryResponseDto> response = new ServiceResponse<CategoryResponseDto>();

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.BadRequest;
                response.Message = "Category name cannot be empty.";
                return response;
            }
            string trimmedName = dto.Name.Trim();

            if (await _db.Categories.AnyAsync(c=> c.Name.ToLower() == trimmedName.ToLower()))
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.Conflict;
                response.Message = $"A category named '{trimmedName}' already exists.";
                return response;
            }

            Category newCategory = new Category
            {
                Name = trimmedName
            };

            _db.Categories.Add(newCategory);
            await _db.SaveChangesAsync();

            response.IsSuccess = true;
            response.Message = $"Category '{trimmedName}' created successfully.";
            response.Data = new CategoryResponseDto
            {
                Id = newCategory.Id,
                Name = newCategory.Name,
                TotalProducts = 0
            };
            return response;
        }
        public async Task<ServiceResponse<CategoryResponseDto>> UpdateAsync(int id, CategoryCreateDto dto)
        {
            ServiceResponse<CategoryResponseDto> response = new ServiceResponse<CategoryResponseDto>();

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.BadRequest;
                response.Message = "Category name cannot be empty.";
                return response;
            }

            string trimmedName = dto.Name.Trim();

            Category? theCategory = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (theCategory == null)
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.NotFound;
                response.Message = $"Category with ID {id} was not found.";
                return response;
            }

            bool isNameTaken = await _db.Categories.AnyAsync(c => c.Id != id && c.Name.ToLower() == trimmedName.ToLower());
            if (isNameTaken)
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.Conflict;
                response.Message = $"A category named '{trimmedName}' already exists.";
                return response;
            }

            theCategory.Name = trimmedName;
            await _db.SaveChangesAsync();

            int productCount = await _db.Products.CountAsync(p => p.CategoryId == id);

            response.IsSuccess = true;
            response.Message = $"Category '{trimmedName}' updated successfully.";
            response.Data = new CategoryResponseDto
            {
                Id = theCategory.Id,
                Name = theCategory.Name,
                TotalProducts = productCount
            };

            return response;
        }
        public async Task<ServiceResponse> DeleteAsync(int id)
        {
            ServiceResponse response = new ServiceResponse();

            Category? theCategory = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (theCategory == null)
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.NotFound;
                response.Message = $"Category with ID {id} was not found.";
                return response;
            }

            bool hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);

            if(hasProducts)
            {
                response.IsSuccess = false;
                response.ErrorType = ServiceErrorType.BadRequest;
                response.Message = "Cannot delete category because it contains products.";
                return response;
            }

            _db.Categories.Remove(theCategory);
            await _db.SaveChangesAsync();

            response.IsSuccess = true;
            response.Message = $"Category '{theCategory.Name}' deleted successfully.";
            return response;
        }
    }
}
