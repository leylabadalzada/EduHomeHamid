using Microsoft.AspNetCore.Http;

namespace EduHome.DTOS.Event
{
    public class EventUpdateDTO
    {
        public IFormFile Image { get; set; }
        public string Location { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }

    }
}
