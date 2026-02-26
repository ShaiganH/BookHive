using BookHive.Data;
using BookHive.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddDbContext<BookHiveContext>(options =>
{
   options.UseNpgsql(@"Host=localhost; Port=5432; Username=postgres; Database=postgres");
});

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService,MemberService>();

var app = builder.Build();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}





app.Run();
