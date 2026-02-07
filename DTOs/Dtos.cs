namespace ApiNet.DTOs;

public record RegisterRequest(string Email, string Username, string Password);
public record LoginRequest(string Identifier, string Password);
public record AuthResponse(string Token, UserInfo User);
public record UserInfo(Guid Id, string Email, string Username, int Credits, DateTime RegisteredAt);
public record TaskResponse(Guid Id, string Status, int? Cost, int? Duration, DateTime CreatedAt, DateTime? ExecutedAt, string? FailureReason);
public record CreditBalanceResponse(int Balance);
public record TransactionResponse(Guid Id, int Amount, string Type, Guid? TaskId, DateTime CreatedAt);
