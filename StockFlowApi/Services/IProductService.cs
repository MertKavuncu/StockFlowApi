using StockFlowApi.Common;
using StockFlowApi.DTOs;

namespace StockFlowApi.Services
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAllAsync(string? name = null);
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<ServiceResponse<ProductResponseDto>> CreateAsync(ProductCreateDto dto);
        Task<ServiceResponse<ProductResponseDto>> UpdateAsync(int id, ProductCreateDto dto);
        Task<ServiceResponse> DeleteAsync(int id);
        Task<ServiceResponse> ExportJsonAsync();
        Task<List<CategoryStockReportDto>> StockReportAsync();
    }
}
