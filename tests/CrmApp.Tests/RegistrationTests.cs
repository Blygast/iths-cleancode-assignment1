using CrmApp;
using CrmApp.Data;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class RegistrationTests
{
    [Fact]
    public void The_container_starts_with_the_seeded_repositories()
    {
        var services = new ServiceCollection();
        services.AddCrmServices();
        using var provider = services.BuildServiceProvider();

        var customers = provider.GetRequiredService<ICustomerRepository>().GetAll();
        var notes = provider.GetRequiredService<INoteRepository>().GetAll();

        Assert.Equal(11, customers.Count);
        Assert.Equal(4, notes.Count);
    }
}
