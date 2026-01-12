namespace PaymentGateway.Api.Bank;

public interface IBankService
{
    public Task<ProcessPaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request);
}

public class BankService : IBankService
{
    private readonly HttpClient _httpClient;
    private readonly IBankServiceMapper _mapper;
    private readonly ILogger<BankService> _logger;

    public BankService(HttpClient httpClient, IBankServiceMapper mapper, ILogger<BankService> logger)
    {
        _httpClient = httpClient;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ProcessPaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request)
    {
        try
        {
            PaymentRequestDto requestDto = _mapper.MapRequestToDto(request);
            HttpResponseMessage httpResponse = await _httpClient.PostAsJsonAsync("/payments", requestDto);

            if (!httpResponse.IsSuccessStatusCode)
            {
                if (httpResponse.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    _logger.LogWarning("Bank service returned 503 Service Unavailable");
                    throw new BankServiceUnavailableException("Bank service returned 503");
                }

                string errorContent = await httpResponse.Content.ReadAsStringAsync();
                _logger.LogWarning("Bank service returned error status {StatusCode}", httpResponse.StatusCode);
                throw new BankServiceException($"Bank service returned error: {httpResponse.StatusCode}. Content: {errorContent}");
            }

            PaymentResponseDto? responseDto = await httpResponse.Content.ReadFromJsonAsync<PaymentResponseDto>();
            if (responseDto is null)
            {
                _logger.LogError("Failed to deserialise bank service response");
                throw new BankServiceException("Failed to deserialise bank response");
            }

            return _mapper.MapDtoToResponse(responseDto);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP communication failure with bank service");
            throw new BankServiceUnavailableException("Cannot communicate with bank service", ex);
        }
    }
}