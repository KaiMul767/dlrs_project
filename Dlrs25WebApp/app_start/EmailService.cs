using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;


namespace Dlrs25WebApp.app_start
{
    public class EmailService
    {
        private const string SmtpServer = "smtp.gmail.com";   // or your provider’s server
        private const int SmtpPort = 587;                // 465 if you prefer SSL-on-connect
        private const string FromAddress = "ahamedshakkhor@gmail.com";
        private const string FromAppPwd = "ojxo jjix ynvw cewx"; // 16‑character Gmail App Password


        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var fromAddresses = new List<(MailAddress Address, string Password)>
                {
                    (new MailAddress("dlrskhatiansales1@gmail.com", "ভূমি রেকর্ড ও জরিপ  অধিদপ্তর"), "xgyf jzrc ktkk vkfn"),
                    (new MailAddress("dlrskhatiansales2@gmail.com", "ভূমি রেকর্ড ও জরিপ  অধিদপ্তর"), "mzqd ekbw uyef frkj"),
                    (new MailAddress("dlrskhatiansales3@gmail.com", "ভূমি রেকর্ড ও জরিপ  অধিদপ্তর"), "scjf tzlu xadi jmve")
                };

                var random = new Random();
                var selected = fromAddresses[random.Next(fromAddresses.Count)];
                var toAddress = new MailAddress(toEmail);

                using (var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(selected.Address.Address, selected.Password),
                    Timeout = 20000
                })
                {
                    using (var message = new MailMessage(selected.Address, toAddress)
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    })
                    {
                        await smtp.SendMailAsync(message);
                    }
                }
            }
            catch (SmtpException)
            {
                // Optional: log or rethrow
            }
            catch (Exception)
            {
                // Optional: log or rethrow
            }
        }



        //public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)

        //{
        //    // 1️⃣  Build the MIME message
        //    var message = new MimeMessage
        //    {
        //        Subject = subject,
        //        Body = new TextPart(TextFormat.Html) { Text = htmlBody }
        //    };
        //    message.From.Add(MailboxAddress.Parse(FromAddress));
        //    message.To.Add(MailboxAddress.Parse(toEmail));

        //    // 2️⃣  Send it over SMTP (TLS upgrade on port 587)
        //    using var smtp = new SmtpClient();
        //    await smtp.ConnectAsync(SmtpServer, SmtpPort, SecureSocketOptions.StartTls);
        //    await smtp.AuthenticateAsync(FromAddress, FromAppPwd);
        //    await smtp.SendAsync(message);
        //    await smtp.DisconnectAsync(true);
        //}

        //public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        //{
        //    try
        //    {
        //        var email = new MimeMessage();
        //        email.From.Add(MailboxAddress.Parse(_config["EmailSettings:From"]));
        //        email.To.Add(MailboxAddress.Parse(toEmail));
        //        email.Subject = subject;

        //        var builder = new BodyBuilder
        //        {
        //            HtmlBody = htmlBody
        //        };

        //        email.Body = builder.ToMessageBody();

        //        using var smtp = new SmtpClient();
        //        await smtp.ConnectAsync(
        //            _config["EmailSettings:SmtpServer"],
        //            int.Parse(_config["EmailSettings:Port"]),
        //            SecureSocketOptions.StartTls);

        //        //await smtp.AuthenticateAsync(
        //            _config["EmailSettings:Username"],
        //            _config["EmailSettings:Password"]);

        //        await smtp.SendAsync(email);
        //        await smtp.DisconnectAsync(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        // 👇👇 Print the real reason here
        //        Console.WriteLine("❌ Email send error: " + ex.Message);
        //        throw; // (optional) rethrow for global error handler
        //    }
        //}


    }
}
