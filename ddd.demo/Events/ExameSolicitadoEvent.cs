using System;

namespace ddd.demo.Events;

public record ExameSolicitadoEvent(Guid AtendimentoId, Guid ExameId, string TipoExame) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OcurredAt { get; } = DateTime.Now;
}
