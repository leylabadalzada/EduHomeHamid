using EduHome.Data;
using EduHome.DTOS.Category;
using EduHome.DTOS.Tags;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class TagService : ITagService
    {
        private readonly AppDbContext _context;

        public TagService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreatAsync(TagsCreateDTO dto)
        {
            Tag tag = new()
            {
                TagName = dto.TagName
            };

            var result = await _context.AddAsync(tag);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<TagGetDTO>> GetAllAsync()
        {
            var tag = await _context.Tags.ToListAsync();

            var dtos = tag.Select(t => new TagGetDTO
            {
                ID = t.ID,
                CreatedAt = t.CreatedAt,
                DeletedAt = t.DeletedAt,
                IsDeleted = t.IsDeleted,
                UpdatedAt = t.UpdatedAt,
                TagName = t.TagName
            }).ToList();
            return dtos;

        }

        public async Task<TagGetDTO> GetById(Guid id)
        {
            var category = await _context.Tags.FindAsync(id);

            if (category == null)
            {
                throw new Exception("Id not found");
            }

            var dtos = new TagGetDTO
            {
                ID = id,
                TagName = category.TagName,
                CreatedAt = category.CreatedAt,
                DeletedAt = category.DeletedAt,
                IsDeleted = category.IsDeleted,
                UpdatedAt = category.UpdatedAt,
            };
            return dtos;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var category = await _context.Tags.FindAsync(id);

            if (category == null) return false;

            var result = _context.Remove(category);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var category = await _context.Tags.FindAsync(id);

            if (category == null) return false;

            category.IsDeleted = !category.IsDeleted;

            category.DeletedAt = DateTime.Now;

            var result = _context.Update(category);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, TagUpdateDTO dto)
        {
            var tag = await _context.Tags.FindAsync(id);

            if (tag == null) return false;

            tag.TagName = dto.TagName != null ? dto.TagName : tag.TagName;


            var result = _context.Update(tag);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
