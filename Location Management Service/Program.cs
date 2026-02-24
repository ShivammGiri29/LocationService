using Location_Management_Service.Data;
using Location_Management_Service.ExceptionMiddleware;
using Location_Management_Service.Interface;
using Location_Management_Service.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.Json.Serialization;
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithEnvironmentName()
    .WriteTo.Console(
        outputTemplate:
        "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] " +
        "[{EnvironmentName}] " +
        "[TraceId:{TraceIdentifier}] " +
        "{Message:lj}{NewLine}{Exception}"
    )
    .WriteTo.File(
        path: "Logs/api-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        rollOnFileSizeLimit: true,
        outputTemplate:
        "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] " +
        "[{EnvironmentName}] " +
        "[TraceId:{TraceIdentifier}] " +
        "{Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());

    options.JsonSerializerOptions.DefaultIgnoreCondition =
        JsonIgnoreCondition.WhenWritingNull;
});
builder.Services.AddHttpClient<IGeoApiServices, GeoApiService>(client =>
{
    client.BaseAddress = new Uri("https://api.countrystatecity.in/");
    client.DefaultRequestHeaders.Add("X-CSCAPI-KEY", "6a08d714246d38cf013acf802f6c35abcbe79ab7aed229a6de5816717b3e11ff");
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<IGeoDataService, GeoDataService>();
builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseSqlServer(
    builder.Configuration.GetConnectionString("dbconn")
    ));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptMiddleware>();


app.UseAuthorization();

app.MapControllers();

app.Run();
