namespace module3hw;

public interface IEmailSender
{
    void SendEmail(string message);
}

public interface ISMSender
{
    void SendSsm(string message);
}

public class EmailSender : IEmailSender
{
    public void SendEmail(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}

public class SmsSender : ISMSender
{
    public void SendSsm(string message)
    {
        Console.WriteLine("SMS sent: " + message);
    }
}

public class NotificationService(IEmailSender email, ISMSender sms)
{
    private IEmailSender EmailSender { get; set; } = email;
    private ISMSender SmsSender { get; set; } = sms;

    public void SendNotification(string message)
    {
        EmailSender.SendEmail(message);
        SmsSender.SendSsm(message);
    }
}
