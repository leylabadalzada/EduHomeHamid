using EduHome.Data;
using EduHome.DTOS.Hobby;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class HobbyService : IHobbyService
    {
        private readonly AppDbContext _context;

        public HobbyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreatAsync(HobbyCreatDTO dto)
        {
            Hobby hobby = new()
            {
                HobbyName = dto.HobbyName,
                CreatedAt = DateTime.Now
            };


            var result = await _context.AddAsync(hobby);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<HobbyGetDTO>> GetAllAsync()
        {
            var categories = await _context.Hobbies.ToListAsync();

            var dtos = categories.Select(c=> new HobbyGetDTO
            {
                ID = c.ID,
                CreatedAt= c.CreatedAt,
                DeletedAt= c.DeletedAt,
                HobbyName= c.HobbyName,
                IsDeleted= c.IsDeleted,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            return dtos;
        }

        public async Task<HobbyGetDTO> GetById(Guid id)
        {
            var courses = await _context.Hobbies.FindAsync(id);

            if (courses == null)
            {
                throw new Exception("Hobby not found");
            }

            var dtos = new HobbyGetDTO
            {
                HobbyName = courses.HobbyName,
            };
            return dtos;

        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null) return false;

            var result = _context.Remove(hobby);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null) return false;

            hobby.IsDeleted = !hobby.IsDeleted;

            hobby.DeletedAt = DateTime.Now;

            var result = _context.Update(hobby);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, HobbyUpdateDTO dto)
        {
            var hobby  = await _context.Hobbies.FindAsync(id);

            if (hobby == null) return false;

            hobby.HobbyName = dto.HobbyName != null ? dto.HobbyName : hobby.HobbyName                     ;

            var result = _context.Update(hobby);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
