using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot(builder.Configuration);

// Swagger for Gateway
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "ShopEZ API Gateway", Version = "v1" });
});

// CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

/
// Automatic browser launch for Swagger UI
app.Lifetime.ApplicationStarted.Register(() =>
{
    var url = "http://localhost:5000/swagger";
    try
    {
        Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
    }
    catch {  }
});
/

app.UseCors("AngularPolicy");

// 1. Swagger MUST be before Ocelot
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ShopEZ Gateway v1");
});

// 2. Redirect root MUST be before Ocelot
app.MapGet("/", () => Results.Redirect("/swagger"));

// 3. Ocelot MUST be last
await app.UseOcelot();

app.Run();
