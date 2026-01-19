using RegistroEstudianteJEG.Components;
using Microsoft.EntityFrameworkCore;
using RegistroEstudianteJEG.DAL;
using RegistroEstudianteJEG.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddDbContext<RegistroEstudianteContexto>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


 


var  Constructor = builder.Configuration.GetConnectionString("SqliteConStr");



builder.Services.AddDbContextFactory<RegistroEstudianteContexto>(options =>
    options.UseSqlite("ConStr"));

builder.Services.AddScoped<RegistroEstudianteService>();





var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
