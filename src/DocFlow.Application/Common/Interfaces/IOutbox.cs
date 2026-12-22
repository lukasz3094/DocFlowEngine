namespace DocFlow.Application.Common.Interfaces;

public interface IOutbox
{
	ValueTask PublishAsync<TMessage>(TMessage message) where TMessage : class;
	Task SaveChangesAndFlushAsync(CancellationToken ct = default);
}
