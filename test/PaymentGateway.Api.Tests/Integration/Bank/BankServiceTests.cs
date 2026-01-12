using PaymentGateway.Api.Bank;

namespace PaymentGateway.Api.Tests.Integration.Bank;

public class BankServiceTests : IClassFixture<BankServiceFixture>
{
    private readonly IBankService _bankService;

    public BankServiceTests(BankServiceFixture fixture) => _bankService = fixture.BankService;

    [Theory]
    [InlineData("2222000000000001")]
    [InlineData("2222000000000003")]
    [InlineData("2222000000000005")]
    [InlineData("2222000000000007")]
    [InlineData("2222000000000009")]
    public async Task ProcessPaymentAsync_WithCardNumberEndingInOddDigit_ReturnsAuthorized(string cardNumber)
    {
        // Arrange
        ProcessPaymentRequest request = new()
        {
            CardNumber = cardNumber,
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        ProcessPaymentResponse response = await _bankService.ProcessPaymentAsync(request);

        // Assert
        response.Should().NotBeNull();
        response.Authorized.Should().BeTrue();
    }

    [Theory]
    [InlineData("2222000000000002")]
    [InlineData("2222000000000004")]
    [InlineData("2222000000000006")]
    [InlineData("2222000000000008")]
    public async Task ProcessPaymentAsync_WithCardNumberEndingInEvenDigit_ReturnsDeclined(string cardNumber)
    {
        // Arrange
        ProcessPaymentRequest request = new()
        {
            CardNumber = cardNumber,
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "USD",
            Amount = 2000,
            Cvv = "456"
        };

        // Act
        ProcessPaymentResponse response = await _bankService.ProcessPaymentAsync(request);

        // Assert
        response.Should().NotBeNull();
        response.Authorized.Should().BeFalse();
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithCardNumberEndingInZero_ThrowsBankServiceUnavailableException()
    {
        // Arrange
        ProcessPaymentRequest request = new()
        {
            CardNumber = "2222000000000000",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "EUR",
            Amount = 3000,
            Cvv = "789"
        };

        // Act & Assert
        BankServiceUnavailableException exception = await Assert.ThrowsAsync<BankServiceUnavailableException>(
            async () => await _bankService.ProcessPaymentAsync(request)
        );

        exception.Message.Should().Be("Bank service returned 503");
    }
}