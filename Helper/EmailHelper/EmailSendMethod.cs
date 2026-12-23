using Microsoft.Extensions.Options;
using PaperMillsInventory.Models.Entity.Account;
using System.Net;
using System.Net.Mail;
using static System.Net.WebRequestMethods;

namespace PaperMillsInventory.Helper.EmailHelper
{
    public interface IEmailSendMethod
    {
        Task<string> SendPasswordResetOTP(string otp, string userName, string toeMAIL);
    }

    public class EmailSendMethod : IEmailSendMethod
    {
        private readonly EmailInformationViewModel _mailInformationVM;

        public EmailSendMethod(IOptions<EmailInformationViewModel> emailInfo)
        {
            _mailInformationVM = emailInfo.Value;
        }

        public async Task<string> SendPasswordResetOTP(string otp, string userName, string toeMAIL)
        {
            try
            {
                var smptClient = new SmtpClient();
                smptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smptClient.Host = _mailInformationVM.Host;
                smptClient.Port = 587;
                smptClient.UseDefaultCredentials = false;
                smptClient.Credentials = new NetworkCredential(_mailInformationVM.Email, _mailInformationVM.Password);
                smptClient.EnableSsl = true;

                var mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(_mailInformationVM.Email);
                mailMessage.To.Add(toeMAIL);
                mailMessage.Subject = "Password Reset OTP";
                mailMessage.Body = GetOtpEmailBody(userName, otp);
                mailMessage.IsBodyHtml = true;

                await smptClient.SendMailAsync(mailMessage);

                return "success";
            }
            catch (Exception)
            {
                return "failed";
            }
        }

        public static string GetOtpEmailBody(string userName, string otp)
        {
            string template = System.IO.File.ReadAllText("Templates/OtpEmail.html");

            template = template.Replace("{UserName}", userName);
            template = template.Replace("{OTP}", otp);

            return template;
        }
    }
}
