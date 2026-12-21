using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Application.Documents;
using DocFlow.Api.Endpoints;

DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// For services asking for IAppDbContext, its resolving AppDbContext instance already created for this HTTP req
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());


builder.Services.AddScoped<DocumentService>();


var app = builder.Build();

app.MapDocumentEndpoints();

app.Run();
