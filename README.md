# Payment Gateway Challenge

## Project Structure

The solution in the `src` folder is organised into the following main areas:

- `Bank` - Handles communication with the acquiring bank
- `Controllers` - Public API endpoints for processing payments and retrieving payment details
- `Models` - Request and response DTOs for the Public API
- `Payments` - Core payment processing logic and the in-memory payment repository
- `Validators` - FluentValidation rules for incoming payment requests to the Public API

## Test Strategy

The project uses a layered testing approach to provide comprehensive coverage:

- **Unit tests** - Standard unit tests with mocked dependencies
- **Component tests** - These test the API controller with a real application instance but mocked external dependencies
- **Integration tests** - Verify the `BankService` works correctly with the actual bank simulator HTTP endpoints
- **E2E tests** - Full end-to-end validation of the entire payment flow from API request through to bank simulation

Note: Integration and E2E tests require the bank simulator to be running via `docker-compose up`.

## Decisions and Assumptions

### Assumptions

A few things in the starting codebase and challenge description looked a bit unusual. These might have been genuine quirks or perhaps deliberate tests to see what I'd spot. Either way, here's what I noticed and how I've handled them:

- `PostPaymentRequest` originally had a `CardNumberLastFour` field, which doesn't make sense for processing a payment; you would need the full card number at this point. I've changed it to accept the complete card number instead.
- The original `PaymentsRepository` used synchronous method signatures. In reality, most repositories are async, so I've updated these to async methods to better match what a real implementation would look like when it eventually replaces this fake repository.
- Properties like `CardNumberLastFour` and `Cvv` were typed as `int`, but these are better represented as `string`. They're not numeric values you'd perform calculations on, and using strings avoids issues like losing leading zeros. I've updated these accordingly.
- The `PostPaymentResponse` didn't include the `AuthorizationCode` from the bank, which seemed like an oversight. In practice, you'd want to provide this to the merchants for their records (dispute resolution, audit trails, etc.), so I've added it to the relevant types.

### Decisions

- I've allowed payment amounts of zero as a minimum value. Whilst unusual, zero-value payments could be legitimate (e.g. card authorisation checks). Negative amounts are obviously invalid though.
- Failed validation attempts aren't stored in the repository. A production system would probably log these somewhere for fraud monitoring, but I've not implemented that here to avoid over-engineering the coding exercise.
- I've implemented retry, circuit breaker, and timeout resilience patterns using the Microsoft HTTP resilience library. I did debate whether this was over-engineering the code, but ultimately it's mostly configuration rather than complex code, and I think it demonstrates the kind of thinking you'd want from an experienced software engineer building production systems.
- For comments, I've stuck to XML documentation on public methods and entities only. Extending this to internal implementation details felt overkill.
- I've included some end-to-end tests in this project given the limited scope of this coding challenge. Normally these would be in a separate test project to properly validate the entire system as a black box.

### Production Ready Considerations

A few key points worth mentioning that would normally be considered for a live system that I deliberately haven't implemented here to keep this focused on the core challenge.

- **Authentication** - Both merchant-to-gateway and gateway-to-bank communication would need proper authentication and authorisation in a real system.
- **Idempotency** - A production implementation needs to handle retries gracefully without creating duplicate charges. This is crucial for payment systems but felt beyond the scope here.
- **Distributed tracing** - Having correlation/trace IDs flowing through the system makes debugging so much easier, but again, probably overkill for this exercise.
- **Other observability aspects** - In addition to tracing, we would also have recorded metrics and alerts. We'd also have dashboards.
- **Persistent storage** - For example, using a database. Also possibly considering caching and data warehousing.

There are many other aspects but these are just a few that I wanted to mention.