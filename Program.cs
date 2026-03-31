// TODO: Add Student Name
// TODO: Add Student ID
//Name: Anamika Rawat
//Student ID - 9087089
using MoviesApp.Repository;
using Microsoft.EntityFrameworkCore;
using MoviesApp.data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// TODO: Register DbContext here (MoviesDbContext)
builder.Services.AddDbContext<MoviesDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MoviesConnection")));

// TODO: Register Repository here (IRepository → MovieRepository)
builder.Services.AddScoped<IMovieRepository, MovieRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
