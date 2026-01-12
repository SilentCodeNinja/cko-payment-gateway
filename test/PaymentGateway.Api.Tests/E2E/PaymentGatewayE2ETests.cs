using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.E2E;

public class PaymentGatewayE2ETests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PaymentGatewayE2ETests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task PostPayment_WithCardEndingInOddDigit_CreatesAuthorizedPaymentAndCanBeRetrieved()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000001",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act: Create payment
        HttpResponseMessage postResponse = await _client.PostAsJsonAsync("/api/Payments", request);
        PostPaymentResponse? paymentResponse = await postResponse.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Act: Retrieve payment
        HttpResponseMessage getResponse = await _client.GetAsync($"/api/Payments/{paymentResponse!.Id}");
        PostPaymentResponse? retrievedPayment = await getResponse.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        paymentResponse.Status.Should().Be(PaymentStatus.Authorized);
        paymentResponse.AuthorizationCode.Should().NotBeNullOrEmpty();
        paymentResponse.CardNumberLastFour.Should().Be("0001");

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        retrievedPayment.Should().NotBeNull();
        retrievedPayment!.Id.Should().Be(paymentResponse.Id);
        retrievedPayment.Status.Should().Be(PaymentStatus.Authorized);
    }

    [Fact]
    public async Task PostPayment_WithCardEndingInEvenDigit_CreatesDeclinedPaymentAndAndCanBeRetrieved()
    {
        // Arrange
        PostPaymentRequest request = new()
        {
            CardNumber = "2222000000000002",
            ExpiryMonth = 12,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };

        // Act: Create payment
        HttpResponseMessage postResponse = await _client.PostAsJsonAsync("/api/Payments", request);
        PostPaymentResponse? paymentResponse = await postResponse.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Act: Retrieve payment
        HttpResponseMessage getResponse = await _client.GetAsync($"/api/Payments/{paymentResponse!.Id}");
        PostPaymentResponse? retrievedPayment = await getResponse.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        paymentResponse.Status.Should().Be(PaymentStatus.Declined);
        paymentResponse.AuthorizationCode.Should().BeEmpty();
        paymentResponse.CardNumberLastFour.Should().Be("0002");

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        retrievedPayment.Should().NotBeNull();
        retrievedPayment!.Id.Should().Be(paymentResponse.Id);
        retrievedPayment.Status.Should().Be(PaymentStatus.Declined);
    }

    [Fact]
    public async Task PostPayment_WithCardEndingInZero_Returns503WhenBankUnavailable()
    {
        // Arrange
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
}