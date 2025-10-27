using AdessoWorldLeague.API.Middleware;
using AdessoWorldLeague.Application;
using AdessoWorldLeague.Infrastructure;
using AdessoWorldLeague.Infrastructure.Data;
using Elastic.Apm.NetCoreAll;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .CreateLogger();

try
{
    Log.Information("Uygulama başlatılıyor...");

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Adesso World League API",
        Version = "v1",
        Description = "Adesso World League Kura Çekme Sistemi API",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Adesso",
            Email = "info@adesso.com.tr"
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddMemoryCache();

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Elastic APM - Tüm .NET Core entegrasyonlarını otomatik aktifleştirir
// Konfigürasyon appsettings.json'daki "ElasticApm" bölümünden otomatik okunur
builder.Services.AddAllElasticApm();

var app = builder.Build();

// Database Migration - Otomatik migrate et
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
        app.Logger.LogInformation("Database migration başarıyla tamamlandı.");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Database migration sırasında bir hata oluştu.");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Adesso World League API v1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

Log.Information("Uygulama başarıyla başlatıldı.");
app.Run();

}
catch (Exception ex)
{
    Log.Fatal(ex, "Uygulama başlatılamadı!");
    throw;
}
finally
{
    Log.Information("Uygulama kapatılıyor...");
    Log.CloseAndFlush();
}
