using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Repositories;
using Cafebee.Api.Services;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Services;

public class CatalogServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    [Fact]
    public async Task MenuItem_InMissingCategory_IsRejected()
    {
        var service = new MenuItemService(new MenuItemRepository(_db.Context), new CategoryRepository(_db.Context), new StockNotifier());

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(new MenuItemRequest
        {
            Name = "Latte", Price = 4m, ImageUrl = "https://example.com/latte.jpg", CategoryId = 42
        }));
    }

    [Fact]
    public async Task Category_WithDuplicateName_IsRejected_IgnoringCase()
    {
        var service = new CategoryService(new CategoryRepository(_db.Context));
        await service.CreateAsync(new CategoryRequest { Name = "Coffee" });

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(new CategoryRequest { Name = "coffee" }));
    }

    [Fact]
    public async Task Category_WithItems_CannotBeDeleted()
    {
        var service = new CategoryService(new CategoryRepository(_db.Context));
        var coffee = await _db.AddCategoryAsync();
        await _db.AddMenuItemAsync(coffee, "Latte", 4m);

        await Assert.ThrowsAsync<ConflictException>(() => service.DeleteAsync(coffee.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Review_RatingOutOfRange_IsRejected(int rating)
    {
        var service = new ReviewService(new ReviewRepository(_db.Context));

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(new CreateReviewRequest
        {
            AuthorName = "Ana", Rating = rating, Comment = "Lovely coffee and cake."
        }));
    }

    [Fact]
    public async Task Review_New_WaitsForApproval()
    {
        var service = new ReviewService(new ReviewRepository(_db.Context));

        var review = await service.CreateAsync(new CreateReviewRequest { AuthorName = "Ana", Rating = 5, Comment = "Lovely coffee and cake." });

        Assert.False(review.IsApproved);
        Assert.Empty(await service.GetApprovedAsync());
    }

    public void Dispose() => _db.Dispose();
}
