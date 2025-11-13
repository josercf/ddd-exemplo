using System;

namespace ddd.demo.Events;

public record MedicamentoPrescrito(Guid AtendimentoId, string Medicamento) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
