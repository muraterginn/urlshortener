using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Configuration.AddJsonFile("Config/yarp.routes.json", optional: false, reloadOnChange: true);

var app = builder.Build();

app.MapReverseProxy();
app.Run();
