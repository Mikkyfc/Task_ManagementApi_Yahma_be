using log4net;
using log4net.Config;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManagementCore.DbSet;
using TaskManagementLogic.Helper;
using TaskManagementLogic.IHelper;
using TaskManagementLogic.Service;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase; // Optional
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddDbContext<TaskContext>(options =>
    options.UseInMemoryDatabase("TaskDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();
builder.Services.AddHttpClient();
builder.Services.AddScoped<LogServices>();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddScoped<ITaskManagementHelper, TaskManagementHelper>();




#region Log4Net Config

string logPath;

if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
{
    logPath = Path.Combine(Environment.GetEnvironmentVariable("SystemDrive") ?? "C:", "logs");
}
else
{
    logPath = Path.Combine(AppContext.BaseDirectory, "logs");
}

Directory.CreateDirectory(logPath);

GlobalContext.Properties["appPid"] = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid()}";
GlobalContext.Properties["LogFileName"] = Path.Combine(logPath, "TaskManagementApi.txt");

var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

#endregion
#region Cors Policy
string Cors = "Cors";
builder.Services.AddCors(c =>
{
    c.AddPolicy(Cors, cors =>
    {
        cors.WithOrigins("*")
             .AllowAnyHeader()
             .AllowAnyMethod()
             .AllowAnyOrigin();
    });
});
#endregion



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();

        logger.LogInformation("Location: Program File, Initiating task data seeding");
        await SeedData.Initialize(services);
        logger.LogInformation("Location: Program File, Task data seeding completed");
    }
    catch (Exception ex)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Location: Program File, Error during task data seeding");
        throw; // Optional: rethrow or handle as needed
    }
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors(Cors);
app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
