using StoreOn.Domain.Entities;

namespace StoreOn.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user);
    Guid? ValidateToken(string token);
}
