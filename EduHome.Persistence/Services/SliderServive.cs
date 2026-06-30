using EduHome.Data;
using EduHome.DTOS.Slider;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class SliderServive : ISliderService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;

        public SliderServive(AppDbContext context, IWebHostEnvironment web, IHttpContextAccessor accessor)
        {
            _context = context;
            _web = web;
            _accessor = accessor;
        }

        public async Task<bool> CreateAsync(SliderCreatDTO dto)
        {
            Slider slider = new Slider()
            {
                Title = dto.Title,
                Desc = dto.Desc,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "slider")
            };


            slider.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/slider/{slider.Image}";

            var result = await _context.AddAsync(slider);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<SliderGetDTO>> GetAllAsync()
        {
            var sliders = await _context.Sliders.ToListAsync();

            var dtos = sliders.Select(s => new SliderGetDTO
            {
                ID = s.ID,
                Title = s.Title,
                Desc = s.Desc,
                CreatedAt = s.CreatedAt,
                DeletedAt = s.DeletedAt,
                ImageURL = s.ImageURL,
                IsDeleted = s.IsDeleted,
                UpdatedAt = s.UpdatedAt
            }).ToList();

            return dtos;

        }

        public async Task<SliderGetDTO> GetByID(Guid id)
        {
            var slider = await _context.Sliders.FindAsync(id);

            if (slider == null)
            {
                throw new Exception("Slider not found");
            }

            var dtos = new SliderGetDTO
            {
                ID = slider.ID,
                Title = slider.Title,
                Desc = slider.Desc,
                CreatedAt = slider.CreatedAt,
                DeletedAt = slider.DeletedAt,
                ImageURL = slider.ImageURL,
                IsDeleted = slider.IsDeleted,
                UpdatedAt = slider.UpdatedAt
            };
            return dtos;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var slider = await _context.Sliders.FindAsync(id);

            if (slider == null) return false;


            slider.Image.DeleteFile(_web.WebRootPath, "images", "slider");


            var result = _context.Remove(slider);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var slider = await _context.Sliders.FindAsync(id);

            if (slider == null) return false;

            slider.IsDeleted = !slider.IsDeleted;

            slider.DeletedAt = DateTime.Now;

            var result = _context.Update(slider);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, SliderUpdateDTO dto)
        {
            var slider = await _context.Sliders.FindAsync(id);

            if (slider == null) return false;

            if (dto.Image != null)
            {

                slider.Image.DeleteFile(_web.WebRootPath, "images", "slider");

                slider.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "slider");

                slider.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/slider/{slider.Image}";
            }

            slider.Desc = dto.Desc != null ? dto.Desc : slider.Desc;

            slider.Title = dto.Title != null ? dto.Title : slider.Title;

            var result = _context.Update(slider);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
