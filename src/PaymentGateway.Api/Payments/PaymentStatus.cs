namespace PaymentGateway.Api.Payments;

/// <summary>The outcome of a payment processing attempt.</summary>
public enum PaymentStatus
{
    /// <summary>Payment was authorised.</summary>
    Authorized,

    /// <summary>Payment was declined.</summary>
    Declined,

    /// <summary>Payment failed validation.</summary>
    Rejected
}