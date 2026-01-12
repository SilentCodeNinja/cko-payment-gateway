namespace PaymentGateway.Api.Payments;

public class PaymentOptions
{
    public const string SectionName = "Payment";

    public string[] SupportedCurrencies { get; set; } = Array.Empty<string>();
}