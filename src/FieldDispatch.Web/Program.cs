using FieldDispatch.Infrastructure.Data;
using FieldDispatch.Infrastructure.Seed;
using FieldDispatch.Infrastructure.Services;
using FieldDispatch.Web.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("FieldDispatchDb")
    ?? throw new InvalidOperationException("Connection string 'FieldDispatchDb' não configurada.");

builder.Services.AddDbContextFactory<FieldDispatchDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<TecnicoService>();
builder.Services.AddScoped<OrdemServicoService>();

var app = builder.Build();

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

using (var scope = app.Services.CreateScope())
{
    var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FieldDispatchDbContext>>();
    await using var dbContext = await dbContextFactory.CreateDbContextAsync();
    await dbContext.Database.MigrateAsync();
    await DataSeeder.SeedAsync(dbContext);
}

app.Run();
