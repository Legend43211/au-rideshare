namespace AuRideShare.Api.Services;

public interface IEmailSender
{
    Task SendEmailConfirmationAsync(
        string recipient,
        string confirmationUrl,
        CancellationToken cancellationToken = default);
}
