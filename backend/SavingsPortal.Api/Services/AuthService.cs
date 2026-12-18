using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;

namespace SavingsPortal.Api.Services;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, DateTime ExpiresAt, string FullName, string Role);

public class AuthService(BankDbContext db, IPasswordHasher<Customer> hasher, TokenService tokens)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Customers.SingleOrDefaultAsync(c => c.Email == email);
        if (user is null)
            return null;

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return null;

        var token = tokens.CreateToken(user);
        return new LoginResponse(token.Token, token.ExpiresAt, user.FullName, user.Role.ToString());
    }
}