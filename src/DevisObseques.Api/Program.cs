using System.Text.Json.Serialization;
using DevisObseques.Api.Donnees;
using DevisObseques.Api.Endpoints;
using DevisObseques.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<CataloguePrestations>();
builder.Services.AddSingleton<CalculateurDevis>();
builder.Services.AddSingleton<IDevisRepository, DevisRepositoryMemoire>();
builder.Services.AddSingleton<DevisService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

DonneesFictives.Charger(
    app.Services.GetRequiredService<IDevisRepository>(),
    app.Services.GetRequiredService<CataloguePrestations>(),
    DateOnly.FromDateTime(app.Services.GetRequiredService<TimeProvider>().GetLocalNow().DateTime));

app.MapGet("/", () => Results.Ok(new { application = "API Devis Obsèques (formation, données fictives)" }));
app.MapDevisEndpoints();

app.Run();
