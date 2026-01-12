using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Bank;

public record PaymentResponseDto
{
    [JsonPropertyName("authorized")]
    public required bool Authorized { get; init; }

    [JsonPropertyName("authorization_code")]
    public required string AuthorizationCode { get; init; }
}