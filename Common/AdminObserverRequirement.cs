using Microsoft.AspNetCore.Authorization;
using PaperMillsInventory.Service.Account;

namespace PaperMillsInventory.Common
{
    public class AdminObserverRequirement : IAuthorizationRequirement
    {
    }

    public class AdminObserverRequirementHandler : AuthorizationHandler<AdminObserverRequirement>
    {
        private readonly IAccountService _accountService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminObserverRequirementHandler(IAccountService accountService, IHttpContextAccessor httpContextAccessor)
        {
            _accountService = accountService;
            _httpContextAccessor = httpContextAccessor;
        }


        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminObserverRequirement requirement)
        {
            var oUser = _httpContextAccessor!.HttpContext!.User!.Identity!.IsAuthenticated;

            if (!oUser) 
            {
                context.Fail();
                return;
            }
        }
    }
}
