using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Services;

namespace StockFlowApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [Authorize]
        [HttpGet]
        public async Task<List<ProductResponseDto>> GetAll([FromQuery] string? name)
        {
            return await _productService.GetAllAsync(name);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto?>> GetById(int id)
        {
            ProductResponseDto? product = await _productService.GetByIdAsync(id);

            if(product == null)
            {
                return NotFound("Product not found.");
            }
            return Ok(product);
        }

        [Authorize(Roles = "Admin,WarehouseStaff")]
        [HttpPost]
        public async Task<ActionResult<ServiceResponse<ProductResponseDto>>> Create(ProductCreateDto dto)
        {
            ServiceResponse<ProductResponseDto> result = await _productService.CreateAsync(dto);

            if(result.IsSuccess == false)
            {
                if(result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                if(result.ErrorType == ServiceErrorType.Conflict)
                {
                    return Conflict(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin,WarehouseStaff")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceResponse<ProductResponseDto>>> Update(int id, ProductCreateDto dto)
        {
            ServiceResponse<ProductResponseDto> result = await _productService.UpdateAsync(id, dto);

            if (result.IsSuccess == false)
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

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ServiceResponse>> Delete(int id)
        {
            ServiceResponse result = await _productService.DeleteAsync(id);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("export")]
        public async Task<ActionResult<ServiceResponse>> ExportJson()
        {
            ServiceResponse result = await _productService.ExportJsonAsync();

            if(result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                if (result.ErrorType == ServiceErrorType.InternalServerError)
                {
                    return StatusCode(500, result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet("report")]
        public async Task<ActionResult<List<CategoryStockReportDto>>> StockReport()
        {
            return await _productService.StockReportAsync();
        }
    }
}
