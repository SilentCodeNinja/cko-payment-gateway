using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.Unit.Payments;

public class PaymentMapperTests
{
    private readonly PaymentMapper _mapper = new();

    [Fact]
    public void MapToGetPaymentResponse_MapsAllFieldsCorrectly()
    {
        // Arrange
        Payment payment = new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "1234",
            ExpiryMonth = 8,
            ExpiryYear = 2029,
            Currency = "GBP",
            Amount = 5000,
            AuthorizationCode = "auth_test123"
        };

        // Act
        GetPaymentResponse result = _mapper.MapToGetPaymentResponse(payment);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(Guid.Parse("11111111-1111-1111-1111-111111111111"));
        result.Status.Should().Be(PaymentStatus.Authorized);
        result.CardNumberLastFour.Should().Be("1234");
        result.ExpiryMonth.Should().Be(8);
        result.ExpiryYear.Should().Be(2029);
        result.Currency.Should().Be("GBP");
        result.Amount.Should().Be(5000);
        result.AuthorizationCode.Should().Be("auth_test123");
    }

    [Fact]
    public void MapToProcessPaymentRequest_MapsAllFieldsCorrectly()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        ProcessPaymentRequest result = _mapper.MapToProcessPaymentRequest(request);

        // Assert
        result.Should().NotBeNull();
        result.CardNumber.Should().Be("2222405343248877");
        result.ExpiryMonth.Should().Be(4);
        result.ExpiryYear.Should().Be(2025);
        result.Currency.Should().Be("GBP");
        result.Amount.Should().Be(100);
        result.Cvv.Should().Be("123");
    }

    [Fact]
    public void MapToPostPaymentResponse_MapsAllFieldsCorrectly()
    {
        // Arrange
        Payment payment = new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "5678",
            ExpiryMonth = 9,
            ExpiryYear = 2028,
            Currency = "EUR",
            Amount = 8000,
            AuthorizationCode = "auth_post456"
        };

        // Act
        PostPaymentResponse result = _mapper.MapToPostPaymentResponse(payment);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(Guid.Parse("22222222-2222-2222-2222-222222222222"));
        result.Status.Should().Be(PaymentStatus.Authorized);
        result.CardNumberLastFour.Should().Be("5678");
        result.ExpiryMonth.Should().Be(9);
        result.ExpiryYear.Should().Be(2028);
        result.Currency.Should().Be("EUR");
        result.Amount.Should().Be(8000);
        result.AuthorizationCode.Should().Be("auth_post456");
    }

    [Fact]
    public void MapToPayment_WithAuthorizedResponse_MapsAllFieldsCorrectly()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 6,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 1500,
            Cvv = "123"
        };

        ProcessPaymentResponse bankResponse = new()
        {
            Authorized = true,
            AuthorizationCode = "auth_xyz789"
        };

        // Act
        Payment result = _mapper.MapToPayment(request, bankResponse);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Status.Should().Be(PaymentStatus.Authorized);
        result.CardNumberLastFour.Should().Be("8877");
        result.ExpiryMonth.Should().Be(6);
        result.ExpiryYear.Should().Be(2027);
        result.Currency.Should().Be("GBP");
        result.Amount.Should().Be(1500);
        result.AuthorizationCode.Should().Be("auth_xyz789");
    }

    [Fact]
    public void MapToPayment_WithDeclinedResponse_MapsAllFieldsCorrectly()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "1111222233334444",
            ExpiryMonth = 3,
            ExpiryYear = 2028,
            Currency = "USD",
            Amount = 2500,
            Cvv = "456"
        };

        ProcessPaymentResponse bankResponse = new()
        {
            Authorized = false,
            AuthorizationCode = ""
        };

        // Act
        Payment result = _mapper.MapToPayment(request, bankResponse);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Status.Should().Be(PaymentStatus.Declined);
        result.CardNumberLastFour.Should().Be("4444");
        result.ExpiryMonth.Should().Be(3);
        result.ExpiryYear.Should().Be(2028);
        result.Currency.Should().Be("USD");
        result.Amount.Should().Be(2500);
        result.AuthorizationCode.Should().BeEmpty();
    }

    [Fact]
    public void MapToPayment_GeneratesUniqueIds()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        ProcessPaymentResponse bankResponse = new()
        {
            Authorized = true,
            AuthorizationCode = "abc"
        };

        // Act
        Payment payment1 = _mapper.MapToPayment(request, bankResponse);
        Payment payment2 = _mapper.MapToPayment(request, bankResponse);

        // Assert
        payment1.Id.Should().NotBe(payment2.Id);
    }

    [Fact]
    public void MapToRejectedPayment_CreatesRejectedPayment()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "43248877",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "EUR",
            Amount = 3000,
            Cvv = "789"
        };

        // Act
        Payment result = _mapper.MapToRejectedPayment(request);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Status.Should().Be(PaymentStatus.Rejected);
        result.CardNumberLastFour.Should().Be("8877");
        result.ExpiryMonth.Should().Be(12);
        result.ExpiryYear.Should().Be(2026);
        result.Currency.Should().Be("EUR");
        result.Amount.Should().Be(3000);
        result.AuthorizationCode.Should().BeEmpty();
    }

    [Fact]
    public void MapToRejectedPayment_GeneratesUniqueIds()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        Payment payment1 = _mapper.MapToRejectedPayment(request);
        Payment payment2 = _mapper.MapToRejectedPayment(request);

        // Assert
        payment1.Id.Should().NotBe(payment2.Id);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("1", "****")]
    [InlineData("1234567", "****")]
    [InlineData("12345678", "5678")]
    [InlineData("1234567890123456", "3456")]
    public void MaskCardNumber_MasksCardNumberCorrectly(string? cardNumber, string expected)
    {
        // Act
        string result = PaymentMapper.MaskCardNumber(cardNumber);

        // Assert
        result.Should().Be(expected);
    }
}