namespace CloudBite.DTOs;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, UserDto User);

public record UserDto(Guid Id, string Email, string FullName, string Role);

public record RegisterTenantRequest(
    string Name, 
    string Subdomain, 
    string OwnerEmail, 
    string OwnerPassword
);

public record TenantResponse(
    Guid Id, 
    string Name, 
    string Subdomain, 
    string SubscriptionPlan,
    DateTime SubscriptionExpiry,
    bool IsActive
);
