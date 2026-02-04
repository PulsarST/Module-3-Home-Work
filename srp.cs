namespace module3hw;

public class Order(string productName, int quanity, int price)
{
    public string ProductName { get; set; } = productName;
    public int Quantity { get; set; } = quanity;
    public double Price { get; set; } = price;
}

public class TotalPriceCalculator
{
    public decimal CalculateTotalPrice(decimal quanity, decimal price)
    {
        return quanity * price * 0.9m;
    }
}

public class PaymentProccesor
{
    public void ProcessPayment(string paymentDetails)
    {
        // Логика обработки платежа
        Console.WriteLine("Payment processed using: " + paymentDetails);
    }
}

public class EmailNotification
{
    public void SendConfirmationEmail(string email)
    {
        // Логика отправки уведомления
        Console.WriteLine("Confirmation email sent to: " + email);
    }
}
