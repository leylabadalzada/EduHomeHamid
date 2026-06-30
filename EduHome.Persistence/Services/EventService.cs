using EduHome.Data;
using EduHome.DTOS.Event;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;

        public EventService(AppDbContext context, IWebHostEnvironment web, IHttpContextAccessor accessor)
        {
            _context = context;
            _web = web;
            _accessor = accessor;
        }


        public async Task<bool> CreateAsync(EventCreatDTO dto)
        {
            Event @event = new Event()
            {
                Location = dto.Location,
                Title = dto.Title,
                Desc = dto.Desc,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "event")
            };

            @event.ImageUrl = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/event/{@event.Image}";

            var result = await _context.AddAsync(@event);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<EventGetDTO>> GetAllAsync()
        {
            var events = await _context.Events.ToListAsync();

            var dtos = events.Select(e => new EventGetDTO
            {
                ID = e.ID,
                CreatedAt = e.CreatedAt,
                DeletedAt = e.DeletedAt,
                Desc = e.Desc,
                EndTime = e.EndTime,
                ImageUrl = e.ImageUrl,
                IsDeleted = e.IsDeleted,
                Image = e.Image,
                Location = e.Location,
                Title = e.Title,
                StartTime = e.StartTime,
                UpdatedAt = e.UpdatedAt
            }).ToList();

            return dtos;
        }

        public async Task<EventGetDTO> GetByID(Guid id)
        {
            var @event = await _context.Events.FindAsync(id);

            if (@event == null)
            {
                throw new Exception("Blog not found");
            }

            var dtos = new EventGetDTO()
            {
                ID = @event.ID,
                CreatedAt = @event.CreatedAt,
                DeletedAt = @event.DeletedAt,
                Desc = @event.Desc,
                EndTime = @event.EndTime,
                ImageUrl = @event.ImageUrl,
                IsDeleted = @event.IsDeleted,
                Image = @event.Image,
                Location = @event.Location,
                Title = @event.Title,
                StartTime = @event.StartTime,
                UpdatedAt = @event.UpdatedAt
            };
            return dtos;

        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var @event = await _context.Events.FindAsync(id);

            if (@event == null) return false;


            @event.Image.DeleteFile(_web.WebRootPath, "images", "event");


            var result = _context.Remove(@event);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var @event = await _context.Events.FindAsync(id);

            if (@event == null) return false;

            @event.IsDeleted = !@event.IsDeleted;

            @event.DeletedAt = DateTime.Now;

            var result = _context.Update(@event);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> UpdateAsync(Guid id, EventUpdateDTO dto)
        {
            var @event = await _context.Events.FindAsync(id);

            if (@event == null) return false;

            if (dto.Image != null)
            {

                @event.Image.DeleteFile(_web.WebRootPath, "images", "event");

                @event.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "event");

                @event.ImageUrl = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/event/{@event.Image}";
            }

            @event.Desc = dto.Desc != null ? dto.Desc : @event.Desc;
            @event.Title = dto.Title != null ? dto.Title : @event.Title;
            @event.Location = dto.Location != null ? dto.Location : @event.Location;

            var result = _context.Update(@event);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }
    }
}
