using System;

namespace ddd.demo.Events;

public record AtendimentoAberto(Guid AtendimentoId, Guid PacienteId, DateTime DataHoraAbertura) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
