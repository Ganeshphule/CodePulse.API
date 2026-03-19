using Microsoft.AspNetCore.Identity;

namespace CodePulse.API.Repository.Interface
{
    public interface ITokenRepository
    {
        string CreateJwtToken(IdentityUser identityUser,List<string> strings);
    }
}
