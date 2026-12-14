using Api.Contracts;
using Api.Endpoints;
using Api.Infrastructure;
using Api.Validation;
using Core;
using Core.Abstractions;
using Core.Storage;
using FluentValidation;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<IValidator<SaveGameRequest>, SaveGameRequestValidator>();
builder.Services.AddSingleton<IGameStore>(_ => new InMemoryGameStore(SampleData.CreateGames()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGames();

app.Run();

public partial class Program { }