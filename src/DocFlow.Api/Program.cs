using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Messaging;
using DocFlow.Infrastructure.Persistence;
using JasperFx;
using Microsoft.EntityFrameworkCore;
using DocFlow.Application.Documents;
using DocFlow.Api.Endpoints;
using Wolverine.EntityFrameworkCore;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Contracts.Documents.Events;

DotNetEnv.Env.NoClobber().Load();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing DefaultConnection");
var rabbitMqUri = builder.Configuration.GetConnectionString("RabbitMq")
	?? throw new InvalidOperationException("Missing RabbitMq");

// 1. Rejestracja DbContext z integracją Wolverine
builder.Services.AddDbContextWithWolverineIntegration<AppDbContext>(options =>
	options.UseNpgsql(connectionString));
	
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

// 2. Konfiguracja Wolverine + PostgreSQL Outbox + RabbitMQ
builder.Host.UseWolverine(opts =>
{
	opts.PersistMessagesWithPostgresql(connectionString);

	opts.AutoBuildMessageStorageOnStartup = builder.Environment.IsDevelopment()
		? AutoCreate.CreateOrUpdate
		: AutoCreate.None;

	opts.UseEntityFrameworkCoreTransactions();
	opts.Policies.AutoApplyTransactions();

	opts.UseRabbitMq(new Uri(rabbitMqUri))
		.AutoProvision();

	opts.ListenToRabbitQueue("document-uploaded")
		.UseDurableInbox();

	opts.PublishMessage<DocumentUploadedEvent>()
		.ToRabbitQueue("document-uploaded")
		.UseDurableOutbox();
});

builder.Services.AddScoped<DocumentService>();

builder.Services.AddScoped<IOutbox, WolverineOutbox>();

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();

var app = builder.Build();

app.MapDocumentEndpoints();

app.Run();
