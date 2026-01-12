namespace PaymentGateway.Api.Bank;

public class BankServiceException : Exception
{
    public BankServiceException(string message) : base(message) { }
    public BankServiceException(string message, Exception innerException) : base(message, innerException) { }
}