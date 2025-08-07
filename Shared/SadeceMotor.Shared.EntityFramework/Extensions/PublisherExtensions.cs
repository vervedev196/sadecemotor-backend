using MediatR;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace SadeceMotor.Shared.EntityFramework.Extensions;

public static class PublisherExtensions
{
    public static Task DispatchDomainEvents(this IPublisher publisher, DbContext context)
    {
        var entities = context.ChangeTracker
            .Entries<Entity>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        entities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            publisher.Publish(domainEvent);
        }

        return Task.CompletedTask;
    }
}