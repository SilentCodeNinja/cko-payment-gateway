using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Tests.Component.Controllers;

public class PaymentGatewayApiFixture : WebApplicationFactory<Program>
{
    public PaymentGatewayApiFixture() => MockBankService = Substitute.For<IBankService>();

    public IBankService MockBankService { get; }

    public async Task<Payment> SeedPaymentAsync(Payment payment)
    {
        using IServiceScope scope = Services.CreateScope();
        IPaymentsRepository repository = scope.ServiceProvider.GetRequiredService<IPaymentsRepository>();
        await repository.AddAsync(payment);
        return payment;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            ServiceDescriptor? bankServiceDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IBankService));

            if (bankServiceDescriptor is not null)
            {
                services.Remove(bankServiceDescriptor);
            }

            services.AddSingleton(MockBankService);
        });
    }
}