namespace ModularAsyncApp.Contracts;

public record OrderSubmitted(Guid OrderId, decimal Amount, DateTime SubmittedAtUtc);