using Microsoft.IdentityModel.Tokens;
using PaperMillsInventory.Models.ViewModels.Account;
using System.Security.Claims;

namespace PaperMillsInventory.Helper.Claims
{
    public static class ClaimsExtension
    {
        public static List<Claim> ToClaims(this SignUpViewModel user)
        {
            return new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Email),
            new Claim("Department", user.ForgotOTP!=null? user.ForgotOTP:"Empty"),
            new Claim("IsActive",  user !.Isactive !.ToString()),
        };
        }
    }
}
