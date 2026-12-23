namespace FoodOrdering.Contracts;

// Identity service -> Notification
public record UserRegistered(int UserId, string Name, string Email);

public record PasswordResetRequested(string Name, string Email, string Token, int ValidForMinutes);

public record PasswordChanged(string Name, string Email);
