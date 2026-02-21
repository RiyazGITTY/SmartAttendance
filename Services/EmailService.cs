using MailKit.Net.Smtp;
using MimeKit;

public class EmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendOtp(string toEmail, string otp)
    {
        try 
        {
            _logger.LogInformation($"Attempting to send OTP to {toEmail}");
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("SmartAttendance",
                _config["EmailSettings:SenderEmail"]));

            message.To.Add(new MailboxAddress("", toEmail));

            message.Subject = "Your Login OTP";

            message.Body = new TextPart("plain")
            {
                Text = $"Your OTP is: {otp}. Valid for 5 minutes."
            };

            using var client = new SmtpClient(new MailKit.ProtocolLogger(Console.OpenStandardOutput()));

            await client.ConnectAsync(
                _config["EmailSettings:SmtpServer"],
                int.Parse(_config["EmailSettings:Port"]),
                MailKit.Security.SecureSocketOptions.StartTls);
            _logger.LogInformation("Connected to SMTP server.");

            await client.AuthenticateAsync(
                _config["EmailSettings:SenderEmail"],
                _config["EmailSettings:Password"]);
            _logger.LogInformation("Authenticated with SMTP server.");

            await client.SendAsync(message);
            _logger.LogInformation("Email sent successfully.");
            
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email");
            throw; // Rethrow to let the controller know
        }
    }
}
