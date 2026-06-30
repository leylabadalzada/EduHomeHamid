using EduHome.Data;
using EduHome.DTOS.Category;
using EduHome.DTOS.Responses;
using EduHome.Enums;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> CreatAsync(CategoryCreateDTO dto)
        {
            Category category = new()
            {
                CategoryName = dto.CategoryName,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _context.AddAsync(category);
            if (result.State != EntityState.Added) return new ApiResponse() { StatusCode = 500, Message = "Create failed!" };
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0 ? new ApiResponse { StatusCode = 201, Message = "Created successfully!" } :
                new ApiResponse() { StatusCode = 500, Message = "Save failed!" };
        }


        public async Task<ApiResponse> RemoveAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return new ApiResponse { StatusCode = 404, Message = "Category not found!" };

            var result = _context.Remove(category);
            if (result.State != EntityState.Deleted) return new ApiResponse { StatusCode = 500, Message = "Delete failed!" };
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0 ? new ApiResponse { StatusCode = 204, Message = "Deleted successfully!" } :
                new ApiResponse() { StatusCode = 500, Message = "Save failed!" };

        }

        public async Task<ApiResponse> GetAllAsync(ViewType type)
        {
            var categories = (type == ViewType.notdeleted) ? await _context.Categories.Where(c => !c.IsDeleted).ToListAsync() : (type == ViewType.deleted) ? await _context.Categories.Where(c => c.IsDeleted).ToListAsync() : await _context.Categories.ToListAsync();

            var dtos = categories.Select(c => new CategoryGetDTO { CategoryName = c.CategoryName, CreatedAt = c.CreatedAt, DeletedAt = c.DeletedAt, ID = c.ID, IsDeleted = c.IsDeleted, UpdatedAt = c.UpdatedAt }).ToList();

            return new ApiResponse { StatusCode = 200, Data = dtos, Message = $"Total: {dtos.Count.ToString()}" };
        }

        public async Task<ApiResponse> UpdateAsync(Guid id, CategoryUpdateDTO dto)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => !c.IsDeleted && c.ID == id);

            if (category == null) return new ApiResponse { StatusCode = 404, Message = "Category not found!" };

            category.CategoryName = dto.CategoryName != null ? dto.CategoryName : category.CategoryName;
            category.UpdatedAt = DateTime.UtcNow;
            var result = _context.Update(category);

            if (result.State != EntityState.Modified) return new ApiResponse { StatusCode = 500, Message = "Updated failed!" };
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0 ? new ApiResponse { StatusCode = 200, Message = "Updated successfully!" } :
                new ApiResponse() { StatusCode = 500, Message = "Save failed!" };
        }

        public async Task<ApiResponse> GetById(Guid id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => !c.IsDeleted && c.ID == id);

            if (category == null) return new ApiResponse { StatusCode = 404, Message = "Category not found!" };

            var dto = new CategoryGetDTO()
            {
                CategoryName = category.CategoryName,
                ID = category.ID,
                CreatedAt = category.CreatedAt,
                DeletedAt = category.DeletedAt,
                IsDeleted = category.IsDeleted,
                UpdatedAt = category.UpdatedAt
            };
            return new ApiResponse { StatusCode = 200, Data = dto };
        }

        public async Task<ApiResponse> ToggleAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return new ApiResponse { StatusCode = 404, Message = "Category not found!" };

            category.IsDeleted = !category.IsDeleted;

            category.DeletedAt = DateTime.UtcNow;

            var result = _context.Update(category);
            if (result.State != EntityState.Modified) return new ApiResponse { StatusCode = 500, Message = "Update failed!" };
            var saveCount = await _context.SaveChangesAsync();
            return (saveCount > 0 && category.IsDeleted) ?
                new ApiResponse { StatusCode = 204, Message = "Deleted temporarily!" }
                :
                (saveCount > 0 && !category.IsDeleted) ?
                new ApiResponse { StatusCode = 200, Message = "Restored successfully!" } :
                new ApiResponse { StatusCode = 500, Message = "Save failed!" };
        }
    }
}
