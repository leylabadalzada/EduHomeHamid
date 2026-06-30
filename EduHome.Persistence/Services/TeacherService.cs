using EduHome.Data;
using EduHome.DTOS.Teacher;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;
        public TeacherService(AppDbContext context, IHttpContextAccessor accessor, IWebHostEnvironment web)
        {
            _context = context;
            _accessor = accessor;
            _web = web;
        }

        public async Task<bool> CreatAsync(TeacherCreatDTO dto)
        {
            Teacher teacher = new()
            {
                Name = dto.Name,
                Degree = dto.Degree,
                Desc = dto.Desc,
                EduLevel = dto.EduLevel,
                Faculty = dto.Faculty,
                Experience = dto.Experience,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "teacher"),
            };

            teacher.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/teacher/{teacher.Image}";

            var result = await _context.AddAsync(teacher);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<TeacherGetDTO>> GetAllAsync()
        {
            var teachers = await _context.Teachers.ToListAsync();

            var dtos = teachers.Select(t => new TeacherGetDTO
            {
                ID = t.ID,
                Name = t.Name,
                CreatedAt = t.CreatedAt,
                Degree = t.Degree,
                Desc = t.Desc,
                EduLevel = t.EduLevel,
                DeletedAt = t.DeletedAt,
                Experience = t.Experience,
                Faculty = t.Faculty,
                ImageURL = t.ImageURL,
                IsDeleted = t.IsDeleted,
                UpdatedAt = t.UpdatedAt,
            }).ToList();
            return dtos;
        }

        public async Task<TeacherGetDTO> GetByID(Guid id)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null)
            {
                throw new Exception("Course not found");
            }

            var dtos = new TeacherGetDTO()
            {
                ID = teacher.ID,
                Name = teacher.Name,
                CreatedAt = teacher.CreatedAt,
                Degree = teacher.Degree,
                Desc = teacher.Desc,
                EduLevel = teacher.EduLevel,
                DeletedAt = teacher.DeletedAt,
                Experience = teacher.Experience,
                Faculty = teacher.Faculty,
                ImageURL = teacher.ImageURL,
                IsDeleted = teacher.IsDeleted,
                UpdatedAt = teacher.UpdatedAt
            };
            return dtos;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null) return false;


            teacher.Image.DeleteFile(_web.WebRootPath, "images", "teacher");


            var result = _context.Remove(teacher);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null) return false;

            teacher.IsDeleted = !teacher.IsDeleted;

            teacher.DeletedAt = DateTime.Now;

            var result = _context.Update(teacher);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, TeacherUpdateDTO dto)
        {
            var teacher = await _context.Teachers.FindAsync(id);

            if (teacher == null) return false;

            if (dto.Image != null)
            {

                teacher.Image.DeleteFile(_web.WebRootPath, "images", "teacher");

                teacher.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "teacher");

                teacher.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/teacher/{teacher.Image}";
            }

            teacher.Name = dto.Name != null ? dto.Name : teacher.Name;

            teacher.EduLevel = dto.EduLevel != null ? dto.EduLevel : teacher.EduLevel;

            teacher.Desc = dto.Desc != null ? dto.Desc : teacher.Desc;

            teacher.Desc = dto.Desc != null ? dto.Desc : teacher.Desc;

            teacher.Faculty = dto.Faculty != null ? dto.Faculty : teacher.Faculty;


            var result = _context.Update(teacher);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }
    }
}
