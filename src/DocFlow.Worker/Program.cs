using DocFlow.Worker.Handlers;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

DotNetEnv.Env.TraversePath().NoClobber().Load();

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Missing DefaultConnection");
var rabbitMqUri = builder.Configuration.GetConnectionString("RabbitMq")
	?? throw new InvalidOperationException("Missing RabbitMq");

builder.UseWolverine(opts =>
{
	opts.PersistMessagesWithPostgresql(connectionString);

	opts.UseRabbitMq(new Uri(rabbitMqUri))
		.AutoProvision();

	opts.ListenToRabbitQueue("document-uploaded")
		.UseDurableInbox();

	opts.Discovery.IncludeAssembly(typeof(DocumentUploadedHandler).Assembly);
});

var host = builder.Build();
host.Run();
