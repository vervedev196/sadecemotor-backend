using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.LoginCodes;

namespace Identity.API.Features.CmsManagements.InsiderOTP
{
    public class InsiderOTPRequestHandler(IBus bus, IAccountRepository accountRepository, UserManager<Account> userManager) : IRequestHandler<InsiderOTPRequest>
    {
        public async Task Handle(InsiderOTPRequest request, CancellationToken cancellationToken)
        {
            foreach (var item in Emails())
            {
                await bus.Publish(new LoginCodeRequested(item, "Insider Test", "123456"), cancellationToken);
            }
        }

        private List<string> Emails()
        {
            return new List<string>
            {
            "sureyacill@hotmail.com",
            "sureyyyacil@gmail.com",
            "insiser101@outlook.com",
            "insiser102@outlook.com",
            "insiser103@outlook.com",
            "insiser104@outlook.com",
            "insiser105@outlook.com",
            "insiser101@yahoo.com",
            "insiser101@gmail.com",
            "insiser102@gmail.com",
            "insiser103@gmail.com",
            "insiser104@gmail.com",
            "insiser105@gmail.com"
            };
        }
    }
}
