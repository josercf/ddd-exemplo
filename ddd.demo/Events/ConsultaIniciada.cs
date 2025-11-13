using System;

namespace ddd.demo.Events;

public record ConsultaIniciada(Guid AtendimentoId, Guid MedicoId, DateTime DataHoraInicio) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
