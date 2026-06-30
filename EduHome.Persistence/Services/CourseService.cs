using EduHome.Data;
using EduHome.DTOS.Course;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;


namespace EduHome.Services.Implaments
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;

        public CourseService(AppDbContext context, IWebHostEnvironment web, IHttpContextAccessor accessor)
        {
            _context = context;
            _web = web;
            _accessor = accessor;
        }

        public async Task<bool> CreateAsync(CourseCreatDTO dto)
        {
            var tags = dto.Tags.Select(t => new Tag
            {
                TagName = t,
                CreatedAt = DateTime.UtcNow
            }).ToList();
            var category = await _context.Categories.FindAsync(dto.CategoryID);
            if (category == null) return false;
            Course course = new()
            {
                Desc = dto.Desc,
                CategoryID = category.ID,
                Info = dto.Info,
                CreatedAt = DateTime.UtcNow,
                Price = dto.Price,
                Title = dto.Title,
                Tags = tags,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "course"),

            };
            course.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/course/{course.Image}";

            var result = await _context.AddAsync(course);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<CourseGetDTO>> GetAllAsync()
        {
            var courses = await _context.Courses.Include(c => c.Tags).ToListAsync();
            var dtos = courses.Select(c => new CourseGetDTO
            {
                CategoryID = c.CategoryID,
                Title = c.Title,
                ImageURL = c.ImageURL,
                Desc = c.Desc,
                Image = c.Image,
                Info = c.Info,
                Price = c.Price,
                ID = c.ID,
                CreatedAt = c.CreatedAt,
                IsDeleted = c.IsDeleted,
                UpdatedAt = c.UpdatedAt,
                DeletedAt = c.DeletedAt,
                Tags = c.Tags.Select(t => t.TagName).ToList()
            }).ToList();
            return dtos;
        }

        public async Task<CourseGetDTO> GetByID(Guid id)
        {
            var course = await _context.Courses.Include(c => c.Tags).FirstOrDefaultAsync(c => !c.IsDeleted && c.ID == id);

            if (course == null)
            {
                throw new Exception("Course not found");
            }

            var dto = new CourseGetDTO()
            {
                ID = course.ID,
                Title = course.Title,
                ImageURL = course.ImageURL,
                Desc = course.Desc,
                CategoryID = course.CategoryID,
                CreatedAt = course.CreatedAt,
                IsDeleted = course.IsDeleted,
                UpdatedAt = course.UpdatedAt,
                DeletedAt = course.DeletedAt,
                Info = course.Info,
                Price = course.Price,
                Tags = course.Tags.Select(t => t.TagName).ToList()
            };

            return dto;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;


            course.Image.DeleteFile(_web.WebRootPath, "images", "course");


            var result = _context.Remove(course);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;

            course.IsDeleted = !course.IsDeleted;

            course.DeletedAt = DateTime.UtcNow;

            var result = _context.Update(course);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }

        public async Task<bool> UpdateAsync(Guid id, CourseUpdateDTO dto)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;

            if (dto.Tags.Any())
            {
                course.Tags = dto.Tags.Select(t => new Tag
                {
                    TagName = t,
                    CreatedAt = DateTime.UtcNow
                }).ToList();
            }

            if (dto.Image != null)
            {

                //kohneni silirik 
                course.Image.DeleteFile(_web.WebRootPath, "images", "course");
                //yenisini elave edirik

                course.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "course");

                course.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/course/{course.Image}";
            }

            course.Info = dto.Info != null ? dto.Info : course.Info;

            course.Desc = dto.Desc != null ? dto.Desc : course.Desc;

            course.Title = dto.Title != null ? dto.Title : course.Title;

            course.Price = dto.Price != null ? (decimal)dto.Price : course.Price;

            course.UpdatedAt = DateTime.UtcNow;

            //if (dto.Info != null)
            //{
            //    course.Info=dto.Info;
            //}
            //else
            //{
            //    course.Info = course.Info;
            //}

            var result = _context.Update(course);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }
    }
}
