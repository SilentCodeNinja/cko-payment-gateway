using FluentValidation;

using Microsoft.Extensions.Options;

using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Validators;

public class PostPaymentRequestValidator : AbstractValidator<PostPaymentRequest>
{
    private readonly TimeProvider _timeProvider;
    private readonly string[] _validCurrencies;

    public PostPaymentRequestValidator(TimeProvider timeProvider, IOptions<PaymentOptions> paymentOptions)
    {
        _timeProvider = timeProvider;
        _validCurrencies = paymentOptions.Value.SupportedCurrencies;

        RuleFor(x => x.CardNumber)
            .NotEmpty()
                .WithMessage("Card number is required")
            .Length(14, 19)
                .WithMessage("Card number must be between 14 and 19 characters long")
            .Must(BeNumericOnly)
                .WithMessage("Card number must only contain numeric characters");

        RuleFor(x => x.ExpiryMonth)
            .InclusiveBetween(1, 12)
                .WithMessage("Expiry month must be between 1 and 12");

        RuleFor(x => x.ExpiryYear)
            .GreaterThanOrEqualTo(_timeProvider.GetUtcNow().Year)
                .WithMessage("Expiry year must be current or in the future");

        RuleFor(x => x)
            .Must(HaveValidExpiryDate)
                .WithMessage("Expiry date must be in the future")
            .OverridePropertyName(nameof(PostPaymentRequest.ExpiryMonth));

        RuleFor(x => x.Currency)
            .NotEmpty()
                .WithMessage("Currency is required")
            .Length(3)
                .WithMessage("Currency must be 3 characters")
            .Must(BeValidCurrency)
                .WithMessage($"Currency must be one of: {string.Join(", ", _validCurrencies)}");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0)
                .WithMessage("Amount must not be negative");

        RuleFor(x => x.Cvv)
            .NotEmpty()
                .WithMessage("CVV is required")
            .Length(3, 4)
                .WithMessage("CVV must be 3 or 4 characters long")
            .Must(BeNumericOnly)
                .WithMessage("CVV must only contain numeric characters");
    }

    private static bool BeNumericOnly(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        return value.All(char.IsDigit);
    }

    private bool BeValidCurrency(string currency)
    {
        if (string.IsNullOrEmpty(currency))
        {
            return false;
        }

        return _validCurrencies.Contains(currency.ToUpper());
    }

    private bool HaveValidExpiryDate(PostPaymentRequest request)
    {
        if (request.ExpiryMonth < 1 || request.ExpiryMonth > 12)
        {
            return false;
        }

        try
        {
            DateTimeOffset now = _timeProvider.GetUtcNow();
            DateTime expiryDate = new(request.ExpiryYear, request.ExpiryMonth, 1);
            DateTime expiryEndOfMonth = expiryDate.AddMonths(1).AddDays(-1);

            return expiryEndOfMonth >= now.Date;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }
}