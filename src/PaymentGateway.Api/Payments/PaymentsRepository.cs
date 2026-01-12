using System.Collections.Concurrent;

namespace PaymentGateway.Api.Payments;

public interface IPaymentsRepository
{
    public Task AddAsync(Payment payment);
    public Task<Payment?> GetAsync(Guid id);
}

public class PaymentsRepository : IPaymentsRepository
{
    private readonly ConcurrentDictionary<Guid, Payment> _paymentStore = new();

    public Task AddAsync(Payment payment)
    {
        _paymentStore.TryAdd(payment.Id, payment);
        return Task.CompletedTask;
    }

    public Task<Payment?> GetAsync(Guid id)
    {
        _paymentStore.TryGetValue(id, out Payment? payment);
        return Task.FromResult(payment);
    }
}