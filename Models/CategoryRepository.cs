using Microsoft.EntityFrameworkCore;

namespace pluralsight_empty_temp.Models
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _appDbContext;

        public CategoryRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<Category>> GetAll()
        {
            return await _appDbContext.Categories.AsNoTracking().OrderBy(p => p.CategoryId).ToListAsync();
        }


    }
}
