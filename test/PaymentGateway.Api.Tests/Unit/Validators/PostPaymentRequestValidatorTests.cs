using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;
using PaymentGateway.Api.Validators;

namespace PaymentGateway.Api.Tests.Unit.Validators;

public class PostPaymentRequestValidatorTests
{
    private static readonly FakeTimeProvider FakeTimeProvider = new(new DateTimeOffset(2025, 7, 15, 0, 0, 0, TimeSpan.Zero));
    private static readonly PaymentOptions PaymentOptions = new() { SupportedCurrencies = new[] { "GBP", "USD", "EUR" } };
    private readonly PostPaymentRequestValidator _validator = new(FakeTimeProvider, Options.Create(PaymentOptions));

    [Fact]
    public void Validate_WithValidRequest_ReturnsValid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithValidRequestMinimumCardAndCvvLength_ReturnsValid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "12345678901234",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "USD",
            Amount = 1050,
            Cvv = "456"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithValidRequestMaximumCardAndCvvLength_ReturnsValid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "1234567890123456789",
            ExpiryMonth = 1,
            ExpiryYear = 2030,
            Currency = "EUR",
            Amount = 5000,
            Cvv = "9999"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }


    [Fact]
    public void Validate_WithZeroAmount_ReturnsValid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "4111111111111111",
            ExpiryMonth = 6,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 0,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(-9999)]
    public void Validate_WithNegativeAmount_ReturnsInvalid(int amount)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "4111111111111111",
            ExpiryMonth = 6,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = amount,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Amount must not be negative");
    }

    [Fact]
    public void Validate_WithMissingCardNumber_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Card number is required");
    }

    [Theory]
    [InlineData("1234567890123")] // 13 length
    [InlineData("12345678901234567890")] // 20 length
    public void Validate_WithCardNumberInvalidLength_ReturnsInvalid(string cardNumber)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = cardNumber,
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Card number must be between 14 and 19 characters long");
    }

    [Theory]
    [InlineData("1234-5678-9012-3456")] // symbols
    [InlineData("123456789012345A")] // alpha character
    public void Validate_WithCardNumberNonNumeric_ReturnsInvalid(string cardNumber)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = cardNumber,
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Card number must only contain numeric characters");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(13)]
    public void Validate_WithInvalidExpiryMonth_ReturnsInvalid(int expiryMonth)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = expiryMonth,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry month must be between 1 and 12");
    }

    [Fact]
    public void Validate_WithExpiryYearInPast_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2024,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry year must be current or in the future");
    }

    [Fact]
    public void Validate_WithExpiryDateInPast_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 6,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry date must be in the future");
    }

    [Fact]
    public void Validate_WithMissingCurrency_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency is required");
    }

    [Theory]
    [InlineData("AUS")]
    [InlineData("XXX")]
    public void Validate_WithUnsupportedCurrency_ReturnsInvalid(string currency)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = currency,
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency must be one of: GBP, USD, EUR");
    }

    [Theory]
    [InlineData("GB")]
    [InlineData("GBPP")]
    public void Validate_WithCurrencyInvalidLength_ReturnsInvalid(string currency)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = currency,
            Amount = 100,
            Cvv = "123"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency must be 3 characters");
    }

    [Fact]
    public void Validate_WithMissingCvv_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = ""
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "CVV is required");
    }

    [Theory]
    [InlineData("12")]
    [InlineData("12345")]
    public void Validate_WithCvvInvalidLength_ReturnsInvalid(string cvv)
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = cvv
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "CVV must be 3 or 4 characters long");
    }

    [Fact]
    public void Validate_WithCvvContainingNonNumericCharacters_ReturnsInvalid()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "12A"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "CVV must only contain numeric characters");
    }

    [Fact]
    public void Validate_WithMultipleErrors_ReturnsAllErrors()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "123",
            ExpiryMonth = 13,
            ExpiryYear = 2020,
            Currency = "XXX",
            Amount = -100,
            Cvv = "12"
        };

        // Act
        FluentValidation.Results.ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(7);
        result.Errors.Should().Contain(e => e.ErrorMessage == "Card number must be between 14 and 19 characters long");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry month must be between 1 and 12");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry year must be current or in the future");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Expiry date must be in the future");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Currency must be one of: GBP, USD, EUR");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Amount must not be negative");
        result.Errors.Should().Contain(e => e.ErrorMessage == "CVV must be 3 or 4 characters long");
    }
}