using System;

namespace ddd.demo.Events;

public record DiagnosticoRegistrado(Guid AtendimentoId, string Diagnostico) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
