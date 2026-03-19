using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Repository.Implementation
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context)
        {
            _context=context;
        }
        public async Task<Category> CreateAsync(Category category)
        {
            await _context.Categorys.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categorys.ToListAsync();
        }

        public async Task<Category?> GetById(Guid id)
        {
            return await _context.Categorys.FirstOrDefaultAsync(x=>x.Id == id);
        }

        public async Task<Category?> UpdateAsync(Category category)
        {
            var existingCategory= await _context.Categorys.FirstOrDefaultAsync(x => x.Id == category.Id);
            if (existingCategory != null)
            {
                _context.Entry(existingCategory).CurrentValues.SetValues(category);
                _context.SaveChanges();
                return category;
            }
            return null;
        }
        public async Task<Category?> DeleteAsync(Guid id)
        {
            var existingCategory = await _context.Categorys.FirstOrDefaultAsync(x => x.Id == id);
            if (existingCategory is null)
            {
                return null;
            }
            _context.Categorys.Remove(existingCategory);
            await _context.SaveChangesAsync();
            return existingCategory;
        }
    }
}
