namespace CrmApp;

public interface IWelcomeMailSender
{
    void Send(Customer customer);
}

public class ConsoleWelcomeMailSender : IWelcomeMailSender
{
    public void Send(Customer customer)
    {
        Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }
}
