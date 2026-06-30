using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
