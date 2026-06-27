using EduHome.Data;
using EduHome.Services.Implaments;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


//Service
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IBlogService, BlogService>();

builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddScoped<ISliderService, SliderServive>();

builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICourseFeatureService, CourseFeatureService>();

builder.Services.AddScoped<ITagService, TagService>();

builder.Services.AddScoped<ITeacherService, TeacherService>();

builder.Services.AddScoped<IHobbyService, HobbyService>();

builder.Services.AddScoped<ISkillService, SkillService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
opt.UseNpgsql(builder.Configuration.GetConnectionString("Leyla")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
