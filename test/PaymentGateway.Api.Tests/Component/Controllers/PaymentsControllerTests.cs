using System.Net;
using System.Net.Http.Json;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.Component.Controllers;

public class PaymentsControllerTests : IClassFixture<PaymentGatewayApiFixture>
{
    private readonly PaymentGatewayApiFixture _factory;
    private readonly HttpClient _client;
    private readonly IBankService _mockBankService;

    public PaymentsControllerTests(PaymentGatewayApiFixture factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _mockBankService = factory.MockBankService;
    }

    [Fact]
    public async Task GetPayment_WithExistingId_ReturnsPayment()
    {
        // Arrange
        Payment payment = new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Status = PaymentStatus.Authorized,
            ExpiryYear = 2027,
            ExpiryMonth = 6,
            Amount = 5000,
            CardNumberLastFour = "5678",
            Currency = "GBP",
            AuthorizationCode = "abc"
        };

        await _factory.SeedPaymentAsync(payment);

        // Act
        HttpResponseMessage response = await _client.GetAsync($"/api/Payments/{payment.Id}");
        GetPaymentResponse? paymentResponse = await response.Content.ReadFromJsonAsync<GetPaymentResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        paymentResponse.Should().NotBeNull();
    }

    [Fact]
    public async Task GetPayment_WithNonExistentId_Returns404NotFound()
    {
        // Arrange: No mock configuration needed

        // Act
        HttpResponseMessage response = await _client.GetAsync("/api/Payments/99999999-9999-9999-9999-999999999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostPayment_WithValidRequest_ReturnsAuthorizedPayment()
    {
        // Arrange
        _mockBankService.ProcessPaymentAsync(Arg.Any<ProcessPaymentRequest>())
            .Returns(new ProcessPaymentResponse
            {
                Authorized = true,
                AuthorizationCode = "auth_abc123"
            });

        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);
        PostPaymentResponse? paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        paymentResponse.Should().NotBeNull();
        paymentResponse.Id.Should().NotBeEmpty();
        paymentResponse.Status.Should().Be(PaymentStatus.Authorized);
        paymentResponse.CardNumberLastFour.Should().Be("0001");
        paymentResponse.ExpiryMonth.Should().Be(12);
        paymentResponse.ExpiryYear.Should().Be(2026);
        paymentResponse.Currency.Should().Be("GBP");
        paymentResponse.Amount.Should().Be(1000);
        paymentResponse.AuthorizationCode.Should().Be("auth_abc123");
    }

    [Fact]
    public async Task PostPayment_WithValidRequest_ReturnsDeclinedPayment()
    {
        // Arrange
        _mockBankService.ProcessPaymentAsync(Arg.Any<ProcessPaymentRequest>())
            .Returns(new ProcessPaymentResponse
            {
                Authorized = false,
                AuthorizationCode = ""
            });

        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000002",
            ExpiryMonth = 6,
            ExpiryYear = 2027,
            Currency = "USD",
            Amount = 2500,
            Cvv = "456"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);
        PostPaymentResponse? paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        paymentResponse.Should().NotBeNull();
        paymentResponse.Id.Should().NotBeEmpty();
        paymentResponse.Status.Should().Be(PaymentStatus.Declined);
        paymentResponse.CardNumberLastFour.Should().Be("0002");
        paymentResponse.ExpiryMonth.Should().Be(6);
        paymentResponse.ExpiryYear.Should().Be(2027);
        paymentResponse.Currency.Should().Be("USD");
        paymentResponse.Amount.Should().Be(2500);
        paymentResponse.AuthorizationCode.Should().BeEmpty();
    }

    [Fact]
    public async Task PostPayment_WithCardEndingInZero_Returns503BankUnavailable()
    {
        // Arrange
        _mockBankService.ProcessPaymentAsync(Arg.Any<ProcessPaymentRequest>())
            .Throws(new BankServiceUnavailableException("Bank service returned 503"));

        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000000",
            ExpiryMonth = 3,
            ExpiryYear = 2028,
            Currency = "EUR",
            Amount = 5000,
            Cvv = "789"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task PostPayment_WithInvalidCardNumber_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "123", // Too short
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_WithInvalidCurrency_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "XXX", // Invalid currency
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_WithNegativeAmount_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = -100, // Negative amount
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_WithInvalidCvv_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "12" // Too short
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_WithExpiredCard_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 1,
            ExpiryYear = 2020, // Expired
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_WithInvalidExpiryMonth_Returns400BadRequest()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 13, // Invalid month
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPayment_StoresPaymentAndCanBeRetrieved()
    {
        // Arrange
        _mockBankService.ProcessPaymentAsync(Arg.Any<ProcessPaymentRequest>())
            .Returns(new ProcessPaymentResponse
            {
                Authorized = true,
                AuthorizationCode = "auth_def456"
            });

        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000007",
            ExpiryMonth = 9,
            ExpiryYear = 2029,
            Currency = "EUR",
            Amount = 7500,
            Cvv = "321"
        };

        // Act: Create payment
        HttpResponseMessage postResponse = await _client.PostAsJsonAsync("/api/Payments", request);
        PostPaymentResponse? paymentResponse = await postResponse.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Act: Retrieve payment
        HttpResponseMessage getResponse = await _client.GetAsync($"/api/Payments/{paymentResponse!.Id}");
        GetPaymentResponse? retrievedPayment = await getResponse.Content.ReadFromJsonAsync<GetPaymentResponse>();

        // Assert
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        retrievedPayment.Should().NotBeNull();
        retrievedPayment.Id.Should().Be(paymentResponse.Id);
        retrievedPayment.Status.Should().Be(PaymentStatus.Authorized);
        retrievedPayment.CardNumberLastFour.Should().Be("0007");
        retrievedPayment.ExpiryMonth.Should().Be(9);
        retrievedPayment.ExpiryYear.Should().Be(2029);
        retrievedPayment.Currency.Should().Be("EUR");
        retrievedPayment.Amount.Should().Be(7500);
        retrievedPayment.AuthorizationCode.Should().Be("auth_def456");
    }
}