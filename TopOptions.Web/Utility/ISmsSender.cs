using System;
using System.Threading.Tasks;
using Twilio;
using Twilio.Clients;
using Twilio.Rest.Api.V2010.Account;
namespace TopOptions.Web.Utility
{
    public interface ISmsSender
    {
        Task SendSmsAsync(string phoneNumber, string message);
    }

    public class TwilioSmsSender : ISmsSender
    {
        private readonly IConfiguration _configuration;
        public TwilioSmsSender(  IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendSmsAsync(string phoneNumber, string code)
        {
            var accountSid = _configuration["AppSettings:TwilioAccountSid"];
            var authToken = _configuration["AppSettings:TwilioAuthToken"];
            string FromPhone = "+19786482609";

            TwilioClient.Init(accountSid, authToken);
            var message = MessageResource.Create(
                body: code,
                from: new Twilio.Types.PhoneNumber(FromPhone),
                to: new Twilio.Types.PhoneNumber("+970595168028")
            );
        }
    }
}