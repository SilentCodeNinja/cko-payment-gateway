using FluentValidation;
using FluentValidation.Results;

using Microsoft.Extensions.Logging;

using NSubstitute;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.Unit.Payments;

public class PaymentServiceTests
{
    private readonly IPaymentsRepository _repository;
    private readonly IBankService _bankService;
    private readonly IPaymentMapper _mapper;
    private readonly IValidator<PostPaymentRequest> _validator;
    private readonly ILogger<PaymentService> _logger;
    private readonly PaymentService _service;

    public PaymentServiceTests()
    {
        _repository = Substitute.For<IPaymentsRepository>();
        _bankService = Substitute.For<IBankService>();
        _mapper = Substitute.For<IPaymentMapper>();
        _validator = Substitute.For<IValidator<PostPaymentRequest>>();
        _logger = Substitute.For<ILogger<PaymentService>>();

        _service = new PaymentService(
            _repository,
            _bankService,
            _mapper,
            _validator,
            _logger
        );
    }

    [Fact]
    public async Task GetPaymentAsync_WithExistingPayment_ReturnsMappedResponse()
    {
        // Arrange
        Guid paymentId = Guid.NewGuid();
        Payment payment = new()
        {
            Id = paymentId,
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "1234",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = "auth123"
        };

        GetPaymentResponse expectedResponse = new()
        {
            Id = paymentId,
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "1234",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = "auth123"
        };

        _repository.GetAsync(paymentId).Returns(payment);
        _mapper.MapToGetPaymentResponse(payment).Returns(expectedResponse);

        // Act
        GetPaymentResponse? result = await _service.GetPaymentAsync(paymentId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);
        await _repository.Received(1).GetAsync(paymentId);
        _mapper.Received(1).MapToGetPaymentResponse(payment);
    }

    [Fact]
    public async Task GetPaymentAsync_WithNonExistentPayment_ReturnsNull()
    {
        // Arrange
        Guid paymentId = Guid.NewGuid();

        _repository.GetAsync(paymentId).Returns((Payment?)null);

        // Act
        GetPaymentResponse? result = await _service.GetPaymentAsync(paymentId);

        // Assert
        result.Should().BeNull();
        await _repository.Received(1).GetAsync(paymentId);
        _mapper.DidNotReceive().MapToGetPaymentResponse(Arg.Any<Payment>());
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithInvalidRequest_ReturnsRejectedPayment()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 13,
            ExpiryYear = 2020,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        ValidationResult validationResult = new(new[] {
            new ValidationFailure("ExpiryMonth", "Invalid expiry month")
        });

        Payment rejectedPayment = new()
        {
            Id = Guid.NewGuid(),
            Status = PaymentStatus.Rejected,
            CardNumberLastFour = "8877",
            ExpiryMonth = 13,
            ExpiryYear = 2020,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = ""
        };

        PostPaymentResponse expectedResponse = new()
        {
            Id = rejectedPayment.Id,
            Status = PaymentStatus.Rejected,
            CardNumberLastFour = "8877",
            ExpiryMonth = 13,
            ExpiryYear = 2020,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = ""
        };

        _validator.ValidateAsync(request, default).Returns(validationResult);
        _mapper.MapToRejectedPayment(request).Returns(rejectedPayment);
        _mapper.MapToPostPaymentResponse(rejectedPayment).Returns(expectedResponse);

        // Act
        PostPaymentResponse result = await _service.ProcessPaymentAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(PaymentStatus.Rejected);
        await _validator.Received(1).ValidateAsync(request, default);
        _mapper.Received(1).MapToRejectedPayment(request);
        _mapper.Received(1).MapToPostPaymentResponse(rejectedPayment);
        await _bankService.DidNotReceive().ProcessPaymentAsync(Arg.Any<ProcessPaymentRequest>());
        await _repository.DidNotReceive().AddAsync(Arg.Any<Payment>());
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithValidRequest_ProcessesThroughBankAndStoresPayment()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        ValidationResult validationResult = new();

        ProcessPaymentRequest bankRequest = new()
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        ProcessPaymentResponse bankResponse = new()
        {
            Authorized = true,
            AuthorizationCode = "auth123"
        };

        Payment payment = new()
        {
            Id = Guid.NewGuid(),
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "8877",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = "auth123"
        };

        PostPaymentResponse expectedResponse = new()
        {
            Id = payment.Id,
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "8877",
            ExpiryMonth = 12,
            ExpiryYear = 2025,
            Currency = "GBP",
            Amount = 100,
            AuthorizationCode = "auth123"
        };

        _validator.ValidateAsync(request, default).Returns(validationResult);
        _mapper.MapToProcessPaymentRequest(request).Returns(bankRequest);
        _bankService.ProcessPaymentAsync(bankRequest).Returns(bankResponse);
        _mapper.MapToPayment(request, bankResponse).Returns(payment);
        _mapper.MapToPostPaymentResponse(payment).Returns(expectedResponse);

        // Act
        PostPaymentResponse result = await _service.ProcessPaymentAsync(request);

        // Assert
        result.Should().NotBeNull();
        await _validator.Received(1).ValidateAsync(request, default);
        _mapper.Received(1).MapToProcessPaymentRequest(request);
        await _bankService.Received(1).ProcessPaymentAsync(bankRequest);
        _mapper.Received(1).MapToPayment(request, bankResponse);
        await _repository.Received(1).AddAsync(payment);
        _mapper.Received(1).MapToPostPaymentResponse(payment);
    }
}