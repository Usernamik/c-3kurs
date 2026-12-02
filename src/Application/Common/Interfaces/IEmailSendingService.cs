using Domain.Apartments;

namespace Application.Common.Interfaces;

public interface IEmailSendingService
{
    Task SendApartmentCreatedAsync(Apartment apartment, CancellationToken cancellationToken);
}
