using Microsoft.AspNetCore.Mvc;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Services;

namespace StockFlowApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<List<CategoryResponseDto>> GetAll()
        {
            return await _categoryService.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResponseDto?>> GetById(int id)
        {
            CategoryResponseDto? category = await _categoryService.GetByIdAsync(id);

            if(category == null)
            {
                return NotFound("Category not found.");
            }
            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponse<CategoryResponseDto>>> Create(CategoryCreateDto dto)
        {
            ServiceResponse<CategoryResponseDto> result = await _categoryService.CreateAsync(dto);

            if (!result.IsSuccess)
            {
                if (result.ErrorType == ServiceErrorType.Conflict)
                {
                    return Conflict(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceResponse<CategoryResponseDto>>> Update(int id, CategoryCreateDto dto)
        {
            ServiceResponse<CategoryResponseDto> result = await _categoryService.UpdateAsync(id, dto);

            if (!result.IsSuccess)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                if (result.ErrorType == ServiceErrorType.Conflict)
                {
                    return Conflict(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ServiceResponse>> Delete(int id)
        {
            ServiceResponse result = await _categoryService.DeleteAsync(id);

            if (!result.IsSuccess)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
