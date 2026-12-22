using DocFlow.Application.Common.Interfaces;
using DocFlow.Infrastructure.Data;
using Wolverine.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Messaging;

public sealed class WolverineOutbox : IOutbox
{
	private readonly IDbContextOutbox<AppDbContext> _outbox;

	public WolverineOutbox(IDbContextOutbox<AppDbContext> outbox)
	{
		_outbox = outbox;
	}

	public ValueTask PublishAsync<TMessage>(TMessage message) where TMessage : class
		=> _outbox.PublishAsync(message);

	public Task SaveChangesAndFlushAsync(CancellationToken ct = default)
		=> _outbox.SaveChangesAndFlushMessagesAsync(ct);
}
