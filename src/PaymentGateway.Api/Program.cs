using FluentValidation;

using Microsoft.Extensions.Options;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;
using PaymentGateway.Api.Validators;

using Polly;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<BankServiceOptions>(
    builder.Configuration.GetSection(BankServiceOptions.SectionName));
builder.Services.Configure<PaymentOptions>(
    builder.Configuration.GetSection(PaymentOptions.SectionName));

builder.Services.AddControllers()
    .AddApplicationPart(typeof(Program).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IValidator<PostPaymentRequest>, PostPaymentRequestValidator>();

builder.Services.AddSingleton<IPaymentsRepository, PaymentsRepository>();
builder.Services.AddSingleton<IPaymentMapper, PaymentMapper>();
builder.Services.AddSingleton<IPaymentService, PaymentService>();
builder.Services.AddSingleton<IBankServiceMapper, BankServiceMapper>();

builder.Services.AddHttpClient<IBankService, BankService>((serviceProvider, client) =>
{
    BankServiceOptions options = serviceProvider.GetRequiredService<IOptions<BankServiceOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = options.Timeout;
})
.AddStandardResilienceHandler(configureOptions =>
{
    BankServiceOptions bankOptions = builder.Configuration
        .GetSection(BankServiceOptions.SectionName)
        .Get<BankServiceOptions>() ?? new BankServiceOptions();

    configureOptions.Retry.MaxRetryAttempts = bankOptions.Retry.MaxRetryAttempts;
    configureOptions.Retry.Delay = TimeSpan.FromSeconds(bankOptions.Retry.BaseDelaySeconds);
    configureOptions.Retry.BackoffType = DelayBackoffType.Exponential;

    configureOptions.CircuitBreaker.BreakDuration =
        TimeSpan.FromSeconds(bankOptions.CircuitBreaker.BreakDurationSeconds);

    configureOptions.TotalRequestTimeout.Timeout =
        bankOptions.Timeout * (bankOptions.Retry.MaxRetryAttempts + 1);
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Make the Program class available for testing
public partial class Program { }