namespace PaymentGateway.Api.Bank;

public class BankServiceUnavailableException : BankServiceException
{
    public BankServiceUnavailableException(string message) : base(message) { }
    public BankServiceUnavailableException(string message, Exception innerException) : base(message) { }
}