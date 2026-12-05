using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Services;
using StockFlowApi.Models;

namespace StockFlowApi.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAll_WithNameFilter_ReturnsMatchingProducts()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            Category newC2 = new Category
            {
                Name = "Fruits"
            };

            db.Categories.Add(newC1);
            db.Categories.Add(newC2);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Laptop",
                Sku = "PRD-001",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            Product newP2 = new Product
            {
                Name = "Computer",
                Sku = "PRD-002",
                Price = 500,
                StockQuantity = 10,
                CategoryId = newC1.Id
            };

            Product newP3 = new Product
            {
                Name = "Apple",
                Sku = "APP-001",
                Price = 5,
                StockQuantity = 200,
                CategoryId = newC2.Id
            };

            db.Products.Add(newP1);
            db.Products.Add(newP2);
            db.Products.Add(newP3);
            await db.SaveChangesAsync();

            ProductService pService = new ProductService(db);

            List<ProductResponseDto> result = await pService.GetAllAsync("A");

            Assert.NotNull(result);
            Assert.True(result.Count == 2);
            Assert.Contains(result, p => p.Name == "Laptop");
            Assert.Contains(result, p => p.Name == "Apple");
            Assert.DoesNotContain(result, p => p.Name == "Computer");
        }
        [Fact]
        public async Task Create_ValidProduct_ReturnsSuccessAndNormalizesSku()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            ProductService pService = new ProductService(db);

            ProductCreateDto newP1 = new ProductCreateDto
            {
                Name = "     Laptop   ",
                Sku = "    prd-001  ",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            ServiceResponse<ProductResponseDto> result = await pService.CreateAsync(newP1);

            Assert.True(result.IsSuccess, result.Message);

            Assert.NotNull(result.Data);
            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("Laptop", result.Data.Name);
            Assert.Equal("PRD-001", result.Data.Sku);
            Assert.Equal("Electronics", result.Data.CategoryName);
        }
        [Fact]
        public async Task Create_DuplicateSku_ReturnsConflict()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Laptop",
                Sku = "PRD-001",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            db.Products.Add(newP1);
            await db.SaveChangesAsync();

            ProductService pService = new ProductService(db);

            ProductCreateDto newP2 = new ProductCreateDto
            {
                Name = "Computer",
                Sku = "  prd-001  ",
                Price = 500,
                StockQuantity = 10,
                CategoryId = newC1.Id
            };

            ServiceResponse<ProductResponseDto> result = await pService.CreateAsync(newP2);

            Assert.False(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.Conflict, result.ErrorType);
            Assert.Equal("A product with SKU 'PRD-001' already exists.", result.Message);
        }
        [Fact]
        public async Task Create_InvalidCategoryId_ReturnsNotFound()
        {
            ProductService pService = new ProductService(CreateDbContext());

            ProductCreateDto newP1 = new ProductCreateDto
            {
                Name = "Computer",
                Sku = "  prd-001  ",
                Price = 500,
                StockQuantity = 10,
                CategoryId = 1
            };

            ServiceResponse<ProductResponseDto> result = await pService.CreateAsync(newP1);

            Assert.False(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
            Assert.Equal("Product requires a valid category.", result.Message);
        }
        [Fact]
        public async Task Update_SkuTakenByAnotherProduct_ReturnsConflict()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Laptop",
                Sku = "PRD-001",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            Product newP2 = new Product
            {
                Name = "Computer",
                Sku = "PRD-002",
                Price = 500,
                StockQuantity = 10,
                CategoryId = newC1.Id
            };

            db.Products.Add(newP1);
            db.Products.Add(newP2);
            await db.SaveChangesAsync();

            ProductCreateDto newP2Update = new ProductCreateDto
            {
                Name = "Computer",
                Sku = "  prd-001  ",
                Price = 500,
                StockQuantity = 10,
                CategoryId = newC1.Id
            };

            ProductService pService = new ProductService(db);

            ServiceResponse<ProductResponseDto> result = await pService.UpdateAsync(newP2.Id, newP2Update);

            Assert.False(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.Conflict, result.ErrorType);
            Assert.Equal("Product SKU already taken.", result.Message);
        }
        [Fact]
        public async Task Update_SameProductWithOwnSku_ReturnsSuccess()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            db.Categories.Add(newC1);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Laptop",
                Sku = "PRD-001",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            db.Products.Add(newP1);
            await db.SaveChangesAsync();

            ProductCreateDto newP1Update = new ProductCreateDto
            {
                Name = "Computer",
                Sku = "PRD-001",
                Price = 1000,
                StockQuantity = 5,
                CategoryId = newC1.Id
            };

            ProductService pService = new ProductService(db);

            ServiceResponse<ProductResponseDto> result = await pService.UpdateAsync(newP1.Id, newP1Update);

            Assert.True(result.IsSuccess, result.Message);

            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("Product updated successfully.", result.Message);
            Assert.NotNull(result.Data);
            Assert.Equal("Computer", result.Data.Name);
            Assert.Equal(1000, result.Data.Price);
            Assert.Equal(5, result.Data.StockQuantity);
        }
        [Fact]
        public async Task StockReport_MultipleProducts_CalculatesCorrectTotals()
        {
            AppDbContext db = CreateDbContext();

            Category newC1 = new Category
            {
                Name = "Electronics"
            };

            Category newC2 = new Category
            {
                Name = "Fruits"
            };

            db.Categories.Add(newC1);
            db.Categories.Add(newC2);
            await db.SaveChangesAsync();

            Product newP1 = new Product
            {
                Name = "Laptop",
                Sku = "PRD-001",
                Price = 200,
                StockQuantity = 20,
                CategoryId = newC1.Id
            };

            Product newP2 = new Product
            {
                Name = "Computer",
                Sku = "PRD-002",
                Price = 500,
                StockQuantity = 10,
                CategoryId = newC1.Id
            };

            Product newP3 = new Product
            {
                Name = "Apple",
                Sku = "APP-001",
                Price = 5,
                StockQuantity = 200,
                CategoryId = newC2.Id
            };

            db.Products.Add(newP1);
            db.Products.Add(newP2);
            db.Products.Add(newP3);
            await db.SaveChangesAsync();

            ProductService pService = new ProductService(db);

            List<CategoryStockReportDto> result = await pService.StockReportAsync();

            Assert.Equal(2, result.Count);

            CategoryStockReportDto? electronicsReport = result.FirstOrDefault(r => r.CategoryId == newC1.Id);
            Assert.NotNull(electronicsReport);
            Assert.Equal("Electronics", electronicsReport.CategoryName);
            Assert.Equal(2, electronicsReport.ProductCount);
            Assert.Equal(30, electronicsReport.TotalStock);
            Assert.Equal(9000m, electronicsReport.TotalValue);

            CategoryStockReportDto? fruitsReport = result.FirstOrDefault(r => r.CategoryId == newC2.Id);
            Assert.NotNull(fruitsReport);
            Assert.Equal("Fruits", fruitsReport.CategoryName);
            Assert.Equal(1, fruitsReport.ProductCount);
            Assert.Equal(200, fruitsReport.TotalStock);
            Assert.Equal(1000m, fruitsReport.TotalValue);
        }
        [Theory]
        [InlineData("      ", "    prd-0011  ", 200, 20, "Product name is required.")]
        [InlineData("    Laptop2    ", "       ", 200, 20, "Product SKU is required.")]
        [InlineData("    Laptop3    ", "    prd-0013  ", 0, 20, "Product price cannot be 0 or negative.")]
        [InlineData("    Laptop4    ", "    prd-0014  ", 200, -5, "Product stock quantity cannot be negative.")]
        [InlineData("        ", "    prd-0015  ", 0, 20, "Product name is required. | Product price cannot be 0 or negative.")]
        public async Task Create_InvalidInput_ReturnsBadRequest(string name, string sku, double price, int stockQuantity, string expectedMessage)
        {
            ProductService pService = new ProductService(CreateDbContext());

            ProductCreateDto dto = new ProductCreateDto
            {
                Name = name,
                Sku = sku,
                Price = (decimal)price,
                StockQuantity = stockQuantity,
                CategoryId = 1
            };

            ServiceResponse<ProductResponseDto> result = await pService.CreateAsync(dto);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal(expectedMessage, result.Message);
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
