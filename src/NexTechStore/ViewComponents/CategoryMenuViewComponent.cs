using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;

namespace NexTechStore.ViewComponents;

public class CategoryMenuViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    public CategoryMenuViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var categories = await _db.Categories.Include(c => c.Children)
            .Where(c => c.IsActive && c.ParentId == null)
            .OrderBy(c => c.SortOrder).ToListAsync();
        return View(categories);
    }
}
