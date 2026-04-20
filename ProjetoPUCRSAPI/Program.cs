
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<ProjetoPUCRSAPI.Interfaces.IImpactoAmbientalRepository, ProjetoPUCRSAPI.Services.ImpactoAmbientalRepository>();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddApiVersioning(options => {
    options.ReportApiVersions = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProjetoPUCRSAPI V1");
});

app.MapControllers();

app.Run();
