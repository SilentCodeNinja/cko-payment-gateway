using PaymentGateway.Api.Bank;

namespace PaymentGateway.Api.Tests.Unit.Bank;

public class BankServiceMapperTests
{
    private readonly BankServiceMapper _mapper = new();

    [Fact]
    public void MapRequestToDto_WithValidRequest_MapsAllFields()
    {
        // Arrange
        ProcessPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        PaymentRequestDto result = _mapper.MapRequestToDto(request);

        // Assert
        result.Should().NotBeNull();
        result.CardNumber.Should().Be("2222405343248877");
        result.ExpiryDate.Should().Be("04/2025");
        result.Currency.Should().Be("GBP");
        result.Amount.Should().Be(100);
        result.Cvv.Should().Be("123");
    }

    [Theory]
    [InlineData(1, 2025, "01/2025")]
    [InlineData(12, 2025, "12/2025")]
    [InlineData(6, 2030, "06/2030")]
    public void MapRequestToDto_FormatsExpiryDateCorrectly(int month, int year, string expectedExpiryDate)
    {
        // Arrange
        ProcessPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = month,
            ExpiryYear = year,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        PaymentRequestDto result = _mapper.MapRequestToDto(request);

        // Assert
        result.ExpiryDate.Should().Be(expectedExpiryDate);
    }

    [Fact]
    public void MapDtoToResponse_WithAuthorizedResponse_ReturnsAuthorizedTrueAndAuthorizationCode()
    {
        // Arrange
        PaymentResponseDto responseDto = new()
        {
            Authorized = true,
            AuthorizationCode = "12345"
        };

        // Act
        ProcessPaymentResponse result = _mapper.MapDtoToResponse(responseDto);

        // Assert
        result.Should().NotBeNull();
        result.Authorized.Should().BeTrue();
        result.AuthorizationCode.Should().Be("12345");
    }

    [Fact]
    public void MapDtoToResponse_WithDeclinedResponse_ReturnsAuthorizedFalseAndEmptyAuthorizationCode()
    {
        // Arrange
        PaymentResponseDto responseDto = new()
        {
            Authorized = false,
            AuthorizationCode = ""
        };

        // Act
        ProcessPaymentResponse result = _mapper.MapDtoToResponse(responseDto);

        // Assert
        result.Should().NotBeNull();
        result.Authorized.Should().BeFalse();
        result.AuthorizationCode.Should().BeEmpty();
    }
}