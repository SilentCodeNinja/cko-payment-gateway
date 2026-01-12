using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using PaymentGateway.Api.Bank;

using Polly;

namespace PaymentGateway.Api.Tests.Integration.Bank;

public class BankServiceFixture : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private bool _disposed;

    public BankServiceFixture()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BankService:BaseUrl"] = "http://localhost:8080",
                ["BankService:Timeout"] = "00:00:10",
                ["BankService:Retry:MaxRetryAttempts"] = "2",
                ["BankService:Retry:BaseDelaySeconds"] = "0.5"
            })
            .Build();

        ServiceCollection services = new();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<BankServiceOptions>(
            configuration.GetSection(BankServiceOptions.SectionName));
        services.AddSingleton<IBankServiceMapper, BankServiceMapper>();
        services.AddLogging(builder => builder.AddConsole());

        services.AddHttpClient<IBankService, BankService>((serviceProvider, client) =>
        {
            BankServiceOptions options = serviceProvider.GetRequiredService<IOptions<BankServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = options.Timeout;
        })
        .AddStandardResilienceHandler(configureOptions =>
        {
            BankServiceOptions bankOptions = configuration
                .GetSection(BankServiceOptions.SectionName)
                .Get<BankServiceOptions>() ?? new BankServiceOptions();

            configureOptions.Retry.MaxRetryAttempts = bankOptions.Retry.MaxRetryAttempts;
            configureOptions.Retry.Delay = TimeSpan.FromSeconds(bankOptions.Retry.BaseDelaySeconds);
            configureOptions.Retry.BackoffType = DelayBackoffType.Exponential;

            configureOptions.TotalRequestTimeout.Timeout =
                bankOptions.Timeout * (bankOptions.Retry.MaxRetryAttempts + 1);
        });

        _serviceProvider = services.BuildServiceProvider();
        BankService = _serviceProvider.GetRequiredService<IBankService>();
    }

    public IBankService BankService { get; }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _serviceProvider?.Dispose();
            }
            _disposed = true;
        }
    }
}