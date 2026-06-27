using EduHome.Data;
using EduHome.DTOS.Skill;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class SkillService : ISkillService
    {
        private readonly AppDbContext _context;

        public SkillService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreatAsync(SkillCreatDTO dto)
        {
            Skill skill = new()
            {
                SkillName = dto.SkillName,
                TeacherID = dto.TeacherID,
                CreatedAt = DateTime.Now
            };

            var result = await _context.AddAsync(skill);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<SkillGetDTO>> GetAllAsync()
        {
            var skill = await _context.Skills.ToListAsync();

            var dtos = skill.Select(s=>new SkillGetDTO
            {
                ID = s.ID,
                CreatedAt=s.CreatedAt,
                DeletedAt = s.DeletedAt,
                IsDeleted = s.IsDeleted,
                SkillName = s.SkillName,
                UpdatedAt=s.UpdatedAt
            }).ToList();

            return dtos;
        }

        public async Task<SkillGetDTO> GetById(Guid id)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null)
            {
                throw new Exception("Skill not found");
            }

            var dtos = new SkillGetDTO()
            {
                SkillName = skill.SkillName,
            };
            return dtos;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null) return false;

            var result = _context.Remove(skill);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null) return false;

            skill.IsDeleted = !skill.IsDeleted;

            skill.DeletedAt = DateTime.Now;

            var result = _context.Update(skill);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, SkillUpdateDTO dto)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null) return false;

            skill.SkillName = dto.SkillName != null ? dto.SkillName : skill.SkillName;

            var result = _context.Update(skill);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
