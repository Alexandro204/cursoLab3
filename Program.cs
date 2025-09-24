var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
 
var region = Environment.GetEnvironmentVariable("REGION") ?? "desconocida";
 
app.MapGet("/", () => $"Hola desde la region: {region}");
 
app.Run();
