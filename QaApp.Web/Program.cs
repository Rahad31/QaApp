using Microsoft.EntityFrameworkCore;
using QaApp.Core.Interfaces;
using QaApp.Infrastructure.Data;
using QaApp.Infrastructure.Repository;
using QaApp.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration
        .GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped(typeof(IRepository<>),
    typeof(Repository<>));

builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<AnswerService>();
builder.Services.AddScoped<CommentService>();

var app = builder.Build();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern:
    "{controller=Questions}/{action=Index}/{id?}");

app.Run();