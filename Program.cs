var builder = WebApplication.CreateBuilder(args);

// Unterstützung für Razor Pages hinzufügen
builder.Services.AddRazorPages();

// Singleton- Service registrieren
builder.Services.AddSingleton<Todo.Services.JsonService>();

var app = builder.Build();

// Konfigurieren von Fehlerbehandlung und HSTS außerhalb des Entwicklungsmodus
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Konfiguration der Middleware
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Razor Pages Routen verbinden
app.MapRazorPages();

app.Run();
