using FluentValidation;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;

namespace PaymentGateway.Api.Payments;

public interface IPaymentService
{
    public Task<GetPaymentResponse?> GetPaymentAsync(Guid id);
    public Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request);
}

public class PaymentService : IPaymentService
{
    private readonly IPaymentsRepository _paymentsRepository;
    private readonly IBankService _bankService;
    private readonly IPaymentMapper _paymentMapper;
    private readonly IValidator<PostPaymentRequest> _validator;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IPaymentsRepository paymentsRepository,
        IBankService bankService,
        IPaymentMapper paymentMapper,
        IValidator<PostPaymentRequest> validator,
        ILogger<PaymentService> logger)
    {
        _paymentsRepository = paymentsRepository;
        _bankService = bankService;
        _paymentMapper = paymentMapper;
        _validator = validator;
        _logger = logger;
    }

    public async Task<GetPaymentResponse?> GetPaymentAsync(Guid id)
    {
        Payment? payment = await _paymentsRepository.GetAsync(id);

        if (payment is null)
        {
            return null;
        }

        return _paymentMapper.MapToGetPaymentResponse(payment);
    }

    public async Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request)
    {
        FluentValidation.Results.ValidationResult validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            Payment rejectedPayment = _paymentMapper.MapToRejectedPayment(request);
            _logger.LogWarning("Payment request validation failed for card ending {CardNumberLastFour}", rejectedPayment.CardNumberLastFour);
            return _paymentMapper.MapToPostPaymentResponse(rejectedPayment);
        }

        ProcessPaymentRequest bankRequest = _paymentMapper.MapToProcessPaymentRequest(request);
        ProcessPaymentResponse bankResponse = await _bankService.ProcessPaymentAsync(bankRequest);

        Payment payment = _paymentMapper.MapToPayment(request, bankResponse);
        await _paymentsRepository.AddAsync(payment);

        _logger.LogInformation("Payment {PaymentId} processed successfully with status {Status}",
            payment.Id, payment.Status);

        return _paymentMapper.MapToPostPaymentResponse(payment);
    }
}