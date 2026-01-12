namespace PaymentGateway.Api.Bank;

public class BankServiceOptions
{
    public const string SectionName = "BankService";

    public string BaseUrl { get; set; } = string.Empty;
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
    public RetryPolicyOptions Retry { get; set; } = new();
    public CircuitBreakerPolicyOptions CircuitBreaker { get; set; } = new();
}

public class RetryPolicyOptions
{
    public int MaxRetryAttempts { get; set; } = 3;
    public double BaseDelaySeconds { get; set; } = 1.0;
}

public class CircuitBreakerPolicyOptions
{
    public int FailureThreshold { get; set; } = 5;
    public double BreakDurationSeconds { get; set; } = 30.0;
    public int MinimumThroughput { get; set; } = 10;
}