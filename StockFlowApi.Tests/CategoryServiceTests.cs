using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Services;
using StockFlowApi.Models;

namespace StockFlowApi.Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task Create_ValidName_ReturnsSuccessAndTrimsName()
        {
            CategoryService cService = new CategoryService(CreateDbContext());

            CategoryCreateDto newC1 = new CategoryCreateDto
            {
                Name = "  ElectroNics     "
            };

            ServiceResponse<CategoryResponseDto> result = await cService.CreateAsync(newC1);

            Assert.True(result.IsSuccess, result.Message);
            Assert.NotNull(result.Data);
            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("ElectroNics", result.Data.Name);
        }
        [Fact]
        public async Task Create_DuplicateName_ReturnsConflict()
        {
            CategoryService cService = new CategoryService(CreateDbContext());

            CategoryCreateDto newC1 = new CategoryCreateDto
            {
                Name = "Electronics"
            };

            CategoryCreateDto newC2 = new CategoryCreateDto
            {
                Name = "  electronics     "
            };

            ServiceResponse<CategoryResponseDto> result1 = await cService.CreateAsync(newC1);
            ServiceResponse<CategoryResponseDto> result2 = await cService.CreateAsync(newC2);

            Assert.True(result1.IsSuccess, result1.Message);
            Assert.False(result2.IsSuccess, result2.Message);

            Assert.Equal(ServiceErrorType.Conflict, result2.ErrorType);
            Assert.Equal("A category named 'electronics' already exists.", result2.Message);
        }
        [Fact]
        public async Task Update_NameTakenByAnotherCategory_ReturnsConflict()
        {
            CategoryService cService = new CategoryService(CreateDbContext());

            CategoryCreateDto newC1 = new CategoryCreateDto
            {
                Name = "Electronics"
            };

            CategoryCreateDto newC2 = new CategoryCreateDto
            {
                Name = "Clothing"
            };

            ServiceResponse<CategoryResponseDto> result1 = await cService.CreateAsync(newC1);
            ServiceResponse<CategoryResponseDto> result2 = await cService.CreateAsync(newC2);

            ServiceResponse<CategoryResponseDto> result3 = await cService.UpdateAsync(result1.Data!.Id, newC2);

            Assert.True(result1.IsSuccess, result1.Message);
            Assert.True(result2.IsSuccess, result2.Message);
            Assert.False(result3.IsSuccess, result3.Message);

            Assert.Equal(ServiceErrorType.Conflict, result3.ErrorType);
            Assert.Equal("A category named 'Clothing' already exists.", result3.Message);
        }
        [Fact]
        public async Task Delete_CategoryWithProducts_ReturnsBadRequest()
        {
            AppDbContext db = CreateDbContext();

            CategoryService cService = new CategoryService(db);

            Category newC1 = new Category
            {
                Name = "Fruits"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Apple",
                Sku = "87s87da6sf",
                Price = 10,
                StockQuantity = 50,
                CategoryId = newC1.Id
            };

            db.Products.Add(newP1);
            await db.SaveChangesAsync();

            ServiceResponse result = await cService.DeleteAsync(newC1.Id);

            Assert.False(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal("Cannot delete category because it contains products.", result.Message);
            Assert.True(await db.Categories.AnyAsync(c => c.Id == newC1.Id));
        }
        [Fact]
        public async Task Delete_EmptyCategory_ReturnsSuccess()
        {
            AppDbContext db = CreateDbContext();

            CategoryService cService = new CategoryService(db);

            Category newC1 = new Category
            {
                Name = "Fruits"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            ServiceResponse result = await cService.DeleteAsync(newC1.Id);

            Assert.True(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("Category 'Fruits' deleted successfully.", result.Message);
            Assert.False(await db.Categories.AnyAsync(c => c.Id == newC1.Id));
        }
        [Fact]
        public async Task Create_EmptyName_ReturnsBadRequest()
        {
            CategoryService cService = new CategoryService(CreateDbContext());

            CategoryCreateDto newC1 = new CategoryCreateDto
            {
                Name = "     "
            };

            ServiceResponse<CategoryResponseDto> result = await cService.CreateAsync(newC1);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Null(result.Data);
            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal("Category name cannot be empty.", result.Message);
        }


        //helper
        private AppDbContext CreateDbContext()
        {
            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}
