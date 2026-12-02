using System.Collections.Concurrent;
using Application.Common.Interfaces;
using Domain.Apartments;

namespace Tests.Common;

public class InMemoryEmailSendingService : IEmailSendingService
{
    public ConcurrentQueue<Apartment> SentApartments { get; } = new();

    public Task SendApartmentCreatedAsync(Apartment apartment, CancellationToken cancellationToken)
    {
        SentApartments.Enqueue(apartment);

        return Task.CompletedTask;
    }
}
