using System.Reflection;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        x =>
        {
            x.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CarCenter Swagger Gate Way",
        Version = "V(1.0.0)"
    });
});
builder.WebHost.UseUrls("http://+:8899");
var app = builder.Build();

app.UseCors();



var microservicesPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroServices");

if (!Directory.Exists(microservicesPath))
{
    throw new DirectoryNotFoundException($"The directory {microservicesPath} does not exist.");
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(microservicesPath),
    RequestPath = "/MicroServices"
});

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Main GateWay");
    c.SwaggerEndpoint("/MicroServices/Auth.json", "[Auth] --> Micro Services");
    c.SwaggerEndpoint("/MicroServices/Product.json", "[Product] --> Micro Services");
    c.SwaggerEndpoint("/MicroServices/FileManager.json", "[FileManager] --> Micro Services");
    c.SwaggerEndpoint("/MicroServices/TaskExtraction.json", "[TaskExtraction] --> Micro Services");
    c.SwaggerEndpoint("/MicroServices/Utility.json", "[Utility] --> Micro Services");
    c.RoutePrefix = string.Empty;
    c.ConfigObject.AdditionalItems["disableCors"] = true;
});

app.Run();
