namespace CrmApp;

public interface ICustomerValidator
{
    void Validate(Customer customer);
}

public class CustomerValidator : ICustomerValidator
{
    public void Validate(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name))
            throw new ValidationException("Namn saknas");

        if (string.IsNullOrWhiteSpace(customer.Email))
            throw new ValidationException("E-post saknas");

        if (!EmailAddress.IsValid(customer.Email))
            throw new ValidationException("Ogiltig e-post");
    }
}
