using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;

namespace PaymentGateway.Api.Payments;

public interface IPaymentMapper
{
    public ProcessPaymentRequest MapToProcessPaymentRequest(PostPaymentRequest request);
    public Payment MapToPayment(PostPaymentRequest request, ProcessPaymentResponse bankResponse);
    public Payment MapToRejectedPayment(PostPaymentRequest request);
    public GetPaymentResponse MapToGetPaymentResponse(Payment payment);
    public PostPaymentResponse MapToPostPaymentResponse(Payment payment);
}

public class PaymentMapper : IPaymentMapper
{
    public GetPaymentResponse MapToGetPaymentResponse(Payment payment)
    {
        return new GetPaymentResponse
        {
            Id = payment.Id,
            Status = payment.Status,
            CardNumberLastFour = payment.CardNumberLastFour,
            ExpiryMonth = payment.ExpiryMonth,
            ExpiryYear = payment.ExpiryYear,
            Currency = payment.Currency,
            Amount = payment.Amount,
            AuthorizationCode = payment.AuthorizationCode
        };
    }

    public ProcessPaymentRequest MapToProcessPaymentRequest(PostPaymentRequest request)
    {
        return new ProcessPaymentRequest
        {
            CardNumber = request.CardNumber,
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            Currency = request.Currency,
            Amount = request.Amount,
            Cvv = request.Cvv
        };
    }

    public PostPaymentResponse MapToPostPaymentResponse(Payment payment)
    {
        return new PostPaymentResponse
        {
            Id = payment.Id,
            Status = payment.Status,
            CardNumberLastFour = payment.CardNumberLastFour,
            ExpiryMonth = payment.ExpiryMonth,
            ExpiryYear = payment.ExpiryYear,
            Currency = payment.Currency,
            Amount = payment.Amount,
            AuthorizationCode = payment.AuthorizationCode
        };
    }

    public Payment MapToPayment(PostPaymentRequest request, ProcessPaymentResponse bankResponse)
        => MapToPayment(request, bankResponse.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined, bankResponse.AuthorizationCode);

    public Payment MapToRejectedPayment(PostPaymentRequest request)
        => MapToPayment(request, PaymentStatus.Rejected);

    internal static string MaskCardNumber(string? cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber))
        {
            return "";
        }

        return cardNumber.Length >= 8 ? cardNumber[^4..] : "****";
    }

    private Payment MapToPayment(PostPaymentRequest request, PaymentStatus status, string authorizationCode = "")
    {
        return new Payment
        {
            Id = Guid.NewGuid(),
            Status = status,
            CardNumberLastFour = MaskCardNumber(request.CardNumber),
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            Currency = request.Currency,
            Amount = request.Amount,
            AuthorizationCode = authorizationCode
        };
    }
}