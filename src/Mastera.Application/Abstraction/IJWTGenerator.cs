namespace Mastera.Application.Abstraction
{
    public interface IJWTGenerator
    {
        string CreateToken(Guid userId, int? expirationInMinutes = null);
    }
}