using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

public static class CustomerService
{
    // This is just for testing, within the real application, we should require either a phone number or an email
    // address so we can confirm the identity of the customer
    public static Customer CreateCustomer(string firstName, string lastName)
    {
        var db = DatabaseService.CreateContext();

        Customer customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        return customer;
    }

    public static Customer CreateCustomer(string firstName, string lastName, string phone, string email)
    {
        var db = DatabaseService.CreateContext();

        // TODO: verify that this looks like a phone number
        // TODO: send a text/call the phone number to verify the customer owns it
        // TODO: verify that this looks like an email address
        // TODO: send an email verification to verify that the customer owns this email address
        Customer customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            Email = email
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        return customer;
    }

    // This is allow the user to add all the availalbe information at once.
    // Any information the user doesn't have can just be null
    public static Customer CreateCustomer(
        string firstName,
        string lastName,
        string phone,
        string email,
        string addrLine1,
        string addrLine2,
        string city,
        string state,
        string postcode
    )
    {
        var db = DatabaseService.CreateContext();

        // TODO: Validate and verify the information here
        Customer customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            Email = email,
            AddressLine1 = addrLine1,
            AddressLine2 = addrLine2,
            City = city,
            State = state,
            PostalCode = postcode
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        return customer;
    }

    // TODO: Remove
    //       This function likely won't be used in the actual application and is here for testing
    public static int CustomerCount()
    {
        var db = DatabaseService.CreateContext();
        return db.Customers.Count();
    }
}
