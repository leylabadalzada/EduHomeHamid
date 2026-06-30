using EduHome.Data;
using EduHome.DTOS.Blog;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;

        public BlogService(AppDbContext context, IWebHostEnvironment web, IHttpContextAccessor accessor)
        {
            _context = context;
            _web = web;
            _accessor = accessor;
        }

        public async Task<bool> CreateAsync(BlogCreatDTO dto)
        {
            Blog blog = new Blog()
            {
                Title = dto.Title,
                Desc = dto.Desc,
                CategoryID = dto.CategoryID,
                TeacherID = dto.TeacherID,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "blog")
            };

            blog.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/blog/{blog.Image}";

            var result = await _context.AddAsync(blog);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<BlogGetDTO>> GetAllAsync()
        {
            var blogs = await _context.Blogs.ToListAsync();

            var dtos = blogs.Select(b => new BlogGetDTO()
            {
                ID = b.ID,
                Title = b.Title,
                Desc = b.Desc,
                CreatedAt = b.CreatedAt,
                ImageURL = b.ImageURL,
                DeletedAt = b.DeletedAt,
                IsDeleted = b.IsDeleted,
                UpdatedAt = b.UpdatedAt,
            }).ToList();

            return dtos;
        }

        public async Task<BlogGetDTO> GetByID(Guid id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null)
            {
                throw new Exception("Blog not found");
            }

            var dtos = new BlogGetDTO
            {
                ID = blog.ID,
                Title = blog.Title,
                UpdatedAt = blog.CreatedAt,
                ImageURL = blog.ImageURL,
                DeletedAt = blog.DeletedAt,
                IsDeleted = blog.IsDeleted,
                CreatedAt = blog.CreatedAt,
                Desc = blog.Desc,
            };
            return dtos;

        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null) return false;


            blog.Image.DeleteFile(_web.WebRootPath, "images", "blog");


            var result = _context.Remove(blog);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null) return false;

            blog.IsDeleted = !blog.IsDeleted;

            blog.DeletedAt = DateTime.Now;

            var result = _context.Update(blog);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, BlogUpdateDTO dto)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null) return false;

            if (dto.Image != null)
            {

                blog.Image.DeleteFile(_web.WebRootPath, "images", "blog");

                blog.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "blog");

                blog.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/blog/{blog.Image}";
            }

            blog.Title = dto.Title != null ? dto.Title : blog.Title;

            blog.Desc = dto.Desc != null ? dto.Desc : blog.Desc;

            var result = _context.Update(blog);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
