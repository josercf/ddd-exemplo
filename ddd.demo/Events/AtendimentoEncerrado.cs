using System;

namespace ddd.demo.Events;

public record AtendimentoEncerrado(Guid AtendimentoId, DateTime DataHoraEncerramento, TimeSpan TempoTotal) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
