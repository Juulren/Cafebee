using Cafebee.Api.Localization;
using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class CategoryService(ICategoryRepository categories) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var rows = await categories.GetAllWithItemCountAsync(ct);
        return rows.Select(r => r.Category.ToDto(r.ItemCount)).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var all = await GetAllAsync(ct);
        return all.FirstOrDefault(c => c.Id == id) ?? throw new NotFoundException("Category", id);
    }

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct = default)
    {
        await EnsureUniqueNameAsync(request.Name, null, ct);

        var category = new Category();
        category.Apply(request);
        await categories.AddAsync(category, ct);
        await categories.SaveChangesAsync(ct);
        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct) ?? throw new NotFoundException("Category", id);
        await EnsureUniqueNameAsync(request.Name, id, ct);

        category.Apply(request);
        await categories.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct) ?? throw new NotFoundException("Category", id);
        if (await categories.HasMenuItemsAsync(id, ct))
            throw new ConflictException(Messages.Get("'{0}' still has menu items. Move or delete them first.", category.Name));

        categories.Remove(category);
        await categories.SaveChangesAsync(ct);
    }

    private async Task EnsureUniqueNameAsync(string name, int? excludeId, CancellationToken ct)
    {
        if (await categories.NameExistsAsync(name.Trim(), excludeId, ct))
            throw new ConflictException(Messages.Get("A category called '{0}' already exists.", name.Trim()));
    }
}
