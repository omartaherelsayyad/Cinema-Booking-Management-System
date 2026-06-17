using Microsoft.EntityFrameworkCore;
using SMS;
using SMS.IRepos;
using SMS.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var con = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<DbContextttttttttttttttttttt>(x => x.UseSqlServer(con));
builder.Services.AddScoped<ISubjectRepo, SubjectRepo>();
builder.Services.AddScoped<ITeacherRepo,TeacherRepo>();
builder.Services.AddScoped<IStudentRepo,StudentRepo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
