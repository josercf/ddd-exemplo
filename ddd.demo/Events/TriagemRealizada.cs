using System;
using ddd.demo.ValueObjects;

namespace ddd.demo.Events;

public record TriagemRealizada(Guid AtendimentoId, Prioridade Prioridade, bool SinaisEstaveis) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
