using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.Unit.Payments;

public class PaymentsRepositoryTests
{
    private readonly PaymentsRepository _repository = new();

    [Fact]
    public async Task AddAsync_ShouldStorePayment()
    {
        // Arrange
        Payment payment = new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "1234",
            ExpiryMonth = 12,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 1000,
            AuthorizationCode = "auth_123"
        };

        // Act
        await _repository.AddAsync(payment);
        Payment? result = await _repository.GetAsync(payment.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(payment);
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenPaymentDoesNotExist()
    {
        // Arrange
        Guid nonExistentId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        // Act
        Payment? result = await _repository.GetAsync(nonExistentId);

        // Assert
        result.Should().BeNull();
    }
}