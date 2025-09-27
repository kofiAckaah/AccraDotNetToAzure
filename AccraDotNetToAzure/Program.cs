using AccraDotNetToAzure.Components;
using AccraDotNetToAzure.Entities;
using AccraDotNetToAzure.Services;
using AccraDotNetToAzure.Services.Interfaces;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var config = builder.Configuration;

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(config.GetConnectionString("NeonDb")));

builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using var scope = app.Services.CreateScope();
var context = scope.ServiceProvider
    .GetRequiredService<AppDbContext>();
if(context != null)
{
    context.Database.Migrate();
    if (!context.TodoItems.Any())
    {
        context.TodoItems.Add(new TodoItem
        {
            Title = "Sample",
            Description = "Seeded.",
            IsCompleted = true
        });

        context.SaveChanges();
    }
}

app.Run();
