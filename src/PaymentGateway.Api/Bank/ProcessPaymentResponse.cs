namespace PaymentGateway.Api.Bank;

public record ProcessPaymentResponse
{
    public required bool Authorized { get; init; }
    public required string AuthorizationCode { get; init; }
}