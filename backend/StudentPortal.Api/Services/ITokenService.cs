using StudentPortal.Api.Models;

namespace StudentPortal.Api.Services;

public interface ITokenService
{
    string CreateToken(User user);
}
