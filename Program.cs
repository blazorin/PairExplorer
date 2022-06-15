using Model.Extensions;
using System.Text.Json;
using Model.Data;
using PairServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSwaggerGen();

// enable IConfiguration
IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddSingleton<IConfiguration>(configuration);

// Establecer config
Constants.IP = configuration.GetValue<string>("Ip");
Constants.WebPort = configuration.GetValue<string>("WebPort");
Constants.SocketPort = configuration.GetValue<string>("SocketPort");
Constants.ReservesThreads = configuration.GetValue<int>("HardThreads");
Constants.SwapSignatureFilter = configuration.GetValue<string>("SwapSignatureFilter");


ModelServices.AddMauiPModelServices(builder.Services);
Flow.ConnectServiceProvider(builder.Services);

// CORS (before SignalR)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder => policyBuilder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Comprobar si no está creada, crearla.
using (var db = new ExplorerContext())
{
    db.Database.EnsureCreated();
}


if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        await next.Invoke();
        Console.WriteLine(
            $"{DateTime.Now.Hour} : {DateTime.Now.Minute} : {DateTime.Now.Second} - response: {context.Response.StatusCode}");
    });
}

// Handles exceptions and generates a custom response body
app.UseExceptionHandler("/errors/500");


// Handles non-success status codes with empty body
app.UseStatusCodePagesWithReExecute("/errors/{0}");

app.UseHttpsRedirection();

app.UseRouting();

// CORS
app.UseCors();


app.MapControllers();

// Start Flow
Task.Run(Flow.StartupStart);
Task.Run(HeartbeatHandler.HeartStatusThread);

app.Run();