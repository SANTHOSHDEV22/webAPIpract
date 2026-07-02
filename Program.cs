using Microsoft.EntityFrameworkCore;
using webAPIpract.Model;
using webAPIpract.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "UserDb API";
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("EmpDb"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("EmpDb"))
    )
);

builder.Services.AddScoped<IEmployeeService, employeeService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();