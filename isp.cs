namespace module3hw;

public interface IFax
{
    void Fax(string content);
}

public interface IScanner
{
    void Scan(string content);
}

public interface IPrinter
{
    void Print(string content);
}

public class AllInOnePrinter : IPrinter, IFax, IScanner
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }

    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }

    public void Fax(string content)
    {
        Console.WriteLine("Faxing: " + content);
    }
}

public class BasicPrinter : IPrinter
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
}
