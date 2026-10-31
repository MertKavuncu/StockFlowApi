using StockFlowApi.Common;
using StockFlowApi.DTOs;

namespace StockFlowApi.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryResponseDto>> GetAllAsync();
        Task<CategoryResponseDto?> GetByIdAsync(int id);
        Task<ServiceResponse<CategoryResponseDto>> CreateAsync(CategoryCreateDto dto);
        Task<ServiceResponse<CategoryResponseDto>> UpdateAsync(int id, CategoryCreateDto dto);
        Task<ServiceResponse> DeleteAsync(int id);
    }
}
