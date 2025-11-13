using System;

namespace ddd.demo.Events;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OcurredAt { get; }
}
