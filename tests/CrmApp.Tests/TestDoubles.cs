using CrmApp;

namespace CrmApp.Tests;

internal class RecordingMailSender : IWelcomeMailSender
{
    public List<Customer> Sent { get; } = new();

    public void Send(Customer customer) => Sent.Add(customer);
}
