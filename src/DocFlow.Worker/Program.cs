using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;
using Wolverine.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DocFlow.Worker.Handlers;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Infrastructure.Data;

DotNetEnv.Env.TraversePath().NoClobber().Load();

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing DefaultConnection");
var rabbitMqUri = builder.Configuration.GetConnectionString("RabbitMq")
	?? throw new InvalidOperationException("Missing RabbitMq");

builder.Services.AddDbContextWithWolverineIntegration<AppDbContext>(options =>
	options.UseNpgsql(connectionString));
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

builder.UseWolverine(opts =>
{
	opts.PersistMessagesWithPostgresql(connectionString);

	opts.UseEntityFrameworkCoreTransactions();
	opts.Policies.AutoApplyTransactions();

	opts.UseRabbitMq(new Uri(rabbitMqUri))
		.AutoProvision();

	opts.ListenToRabbitQueue("document-uploaded")
		.UseDurableInbox();

	opts.Discovery.IncludeAssembly(typeof(DocumentUploadedHandler).Assembly);
});

var host = builder.Build();
host.Run();
