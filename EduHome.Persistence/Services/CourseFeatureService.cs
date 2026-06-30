using EduHome.Data;
using EduHome.DTOS.CourseFeature;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class CourseFeatureService : ICourseFeatureService
    {
        private readonly AppDbContext _context;

        public CourseFeatureService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateAsync(CourseFeatureCreateDTO dto)
        {
            var course = await _context.Courses.FindAsync(dto.CourseID);
            if (course == null) return false;
            CourseFeature courseFeature = new()
            {
                Property = dto.Property,
                Value = dto.Value,
                CourseID = course.ID
            };

            var result = await _context.AddAsync(courseFeature);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<CourseFeatureGetDTO>> GetAllAsync()
        {
            var courses = await _context.CourseFeatures.ToListAsync();

            var dtos = courses.Select(c => new CourseFeatureGetDTO
            {
                ID = c.ID,
                Property = c.Property,
                Value = c.Value,
                CourseID = c.CourseID,
                DeletedAt = c.DeletedAt,
                UpdatedAt = c.UpdatedAt,
                CreatedAt = c.CreatedAt,
                IsDeleted = c.IsDeleted
            }).ToList();
            return dtos;

        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var courseFeature = await _context.CourseFeatures.FindAsync(id);

            if (courseFeature == null) return false;

            var result = _context.Remove(courseFeature);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, CourseFeatureUpdateDTO dto)
        {
            var courseFeature = await _context.CourseFeatures.FindAsync(id);

            if (courseFeature == null) return false;

            courseFeature.Property = dto.Property != null ? dto.Property : courseFeature.Property;

            courseFeature.Value = dto.Value != null ? dto.Value : courseFeature.Value;

            var result = _context.Update(courseFeature);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }


        public async Task<bool> ToggleAsync(Guid id)
        {
            var course = await _context.CourseFeatures.FindAsync(id);

            if (course == null) return false;

            course.IsDeleted = !course.IsDeleted;

            course.DeletedAt = DateTime.Now;

            var result = _context.Update(course);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }


        public async Task<CourseFeatureGetDTO> GetById(Guid id)
        {
            var courses = await _context.CourseFeatures.FindAsync(id);

            if (courses == null)
            {
                throw new Exception("Course not found");
            }

            var dtos = new CourseFeatureGetDTO
            {
                ID = courses.ID,
                CourseID = courses.CourseID,
                CreatedAt = courses.CreatedAt,
                DeletedAt = courses.DeletedAt,
                IsDeleted = courses.IsDeleted,
                Property = courses.Property,
                UpdatedAt = courses.UpdatedAt,
                Value = courses.Value,
            };

            return dtos;
        }
    }
}
