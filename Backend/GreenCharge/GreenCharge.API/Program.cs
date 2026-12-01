using GreenCharge.API.Endpoints;
using GreenCharge.API.ErrorHandling;
using GreenCharge.API.Extensions;
using GreenCharge.Application.Extensions;
using GreenCharge.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);

// UseExceptionHandler() fails at startup without AddProblemDetails(), even with a custom handler.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();
app.UseFrontendCors();

app.UseSwagger();
app.UseSwaggerUI();

app.MapChargerEndpoints();
app.MapReservationEndpoints();
app.MapEnergyEndpoints();

app.Run();
