using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AuRideShare.Api.Services;

public class ResendEmailSender : IEmailSender
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ResendEmailSender(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task SendEmailConfirmationAsync(
        string recipient,
        string confirmationUrl,
        CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["RESEND_API_KEY"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "RESEND_API_KEY mangler i serverkonfigurationen.");
        }

        var from = _configuration["MAIL_FROM"]
            ?? "AU RideShare <onboarding@resend.dev>";

        var payload = new
        {
            from,
            to = new[] { recipient },
            subject = "Bekræft din AU RideShare-konto",
            html = $$"""
                <h2>Bekræft din AU RideShare-konto</h2>
                <p>Klik på linket nedenfor for at aktivere din konto:</p>
                <p><a href="{{confirmationUrl}}">Bekræft email</a></p>
                <p>Linket udløber efter 24 timer.</p>
                """
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.resend.com/emails");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var client = _httpClientFactory.CreateClient();
        using var response = await client.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"Resend kunne ikke sende email. Status: {(int)response.StatusCode}. {responseBody}");
        }
    }
}
