using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Models;
using FluentValidation.Results;
using StockFlowApi.Validators;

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
            CategoryCreateDtoValidator validator = new CategoryCreateDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<CategoryResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            string trimmedName = dto.Name.Trim();

            if (await _db.Categories.AnyAsync(c=> c.Name.ToLower() == trimmedName.ToLower()))
            {
                return new ServiceResponse<CategoryResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = $"A category named '{trimmedName}' already exists."
                };
            }

            Category newCategory = new Category
            {
                Name = trimmedName
            };

            _db.Categories.Add(newCategory);
            await _db.SaveChangesAsync();

            return new ServiceResponse<CategoryResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = $"Category '{trimmedName}' created successfully.",
                Data = new CategoryResponseDto
                {
                    Id = newCategory.Id,
                    Name = newCategory.Name,
                    TotalProducts = 0
                }
            };
        }
        public async Task<ServiceResponse<CategoryResponseDto>> UpdateAsync(int id, CategoryCreateDto dto)
        {
            CategoryCreateDtoValidator validator = new CategoryCreateDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<CategoryResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            string trimmedName = dto.Name.Trim();

            Category? theCategory = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (theCategory == null)
            {
                return new ServiceResponse<CategoryResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = $"Category with ID {id} was not found."
                };
            }

            bool isNameTaken = await _db.Categories.AnyAsync(c => c.Id != id && c.Name.ToLower() == trimmedName.ToLower());
            if (isNameTaken)
            {
                return new ServiceResponse<CategoryResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = $"A category named '{trimmedName}' already exists."
                };
            }

            theCategory.Name = trimmedName;
            await _db.SaveChangesAsync();

            int productCount = await _db.Products.CountAsync(p => p.CategoryId == id);

            return new ServiceResponse<CategoryResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = $"Category '{trimmedName}' updated successfully.",
                Data = new CategoryResponseDto
                {
                    Id = theCategory.Id,
                    Name = theCategory.Name,
                    TotalProducts = productCount
                }
            };
        }
        public async Task<ServiceResponse> DeleteAsync(int id)
        {
            Category? theCategory = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (theCategory == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = $"Category with ID {id} was not found."
                };
            }

            bool hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);

            if(hasProducts)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "Cannot delete category because it contains products."
                };
            }

            _db.Categories.Remove(theCategory);
            await _db.SaveChangesAsync();

            return new ServiceResponse
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = $"Category '{theCategory.Name}' deleted successfully."
            };
        }
    }
}
