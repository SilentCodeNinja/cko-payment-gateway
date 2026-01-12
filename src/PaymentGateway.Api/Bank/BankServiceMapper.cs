namespace PaymentGateway.Api.Bank;

public interface IBankServiceMapper
{
    public PaymentRequestDto MapRequestToDto(ProcessPaymentRequest request);
    public ProcessPaymentResponse MapDtoToResponse(PaymentResponseDto response);
}

public class BankServiceMapper : IBankServiceMapper
{
    public PaymentRequestDto MapRequestToDto(ProcessPaymentRequest request)
    {
        return new PaymentRequestDto()
        {
            CardNumber = request.CardNumber,
            ExpiryDate = $"{request.ExpiryMonth:D2}/{request.ExpiryYear}",
            Currency = request.Currency,
            Amount = request.Amount,
            Cvv = request.Cvv
        };
    }

    public ProcessPaymentResponse MapDtoToResponse(PaymentResponseDto response)
    {
        return new ProcessPaymentResponse()
        {
            Authorized = response.Authorized,
            AuthorizationCode = response.AuthorizationCode
        };
    }
}