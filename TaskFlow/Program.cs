using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Components;

var builder = WebApplication.CreateBuilder(args);

// Register Blazor services and enable interactive server-side components.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the Entity Framework database context using SQLite.
builder.Services.AddDbContext<TaskFlowContext>(options => options.UseSqlite("Data Source=taskflow.db"));
builder.Services.AddScoped<UserState>();

// Build the application using the registered services.
var app = builder.Build();

// Create a service scope to access the database context.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskFlowContext>();
    // Apply pending Entity Framework Core migrations to the database.
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
