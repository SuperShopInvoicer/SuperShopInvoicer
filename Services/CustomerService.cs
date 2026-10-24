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
        string zipCode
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
            PostalCode = zipCode
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        return customer;
    }

    // Get Customer by ID
    public static Customer GetCustomer(int id)
    {
        var db = DatabaseService.CreateContext();
        return db.Customers.Single(v => v.CustomerId == id);
    }

    // Get Customer by phone
    public static Customer GetCustomerByPhone(string phone)
    {
        // TODO: We need to standardize phone numbers to make a search like this actually work, use E.164 standard
        var db = DatabaseService.CreateContext();
        return db.Customers.Single(v => v.Phone == phone);
    }

    // Get Customer by email
    public static Customer GetCustomerByEmail(string email)
    {
        var db = DatabaseService.CreateContext();
        return db.Customers.Single(v => v.Email == email);
    }

    // Get Customer by address
    // Returns a list since multiple people may live at one address
    public static List<Customer> GetCustomerByAddress(
        string addrLine1,
        string addrLine2,
        string city,
        string state,
        string zipCode
    )
    {
        Indy3ShopInvoicingContext db = DatabaseService.CreateContext();

        // TODO: Addresses can be written in many different ways, we likely want to standardize this, fuzzy search, or
        //       find some third-party API we can use instead
        return db.Customers.Where(
            v => v.AddressLine1 == addrLine1
                && v.AddressLine2 == addrLine2
                && v.City == city
                && v.State == state
                && v.PostalCode == zipCode
        ).ToList();
    }

    // Get Customer by Name (First or Last)
    // Returns a list since this information isn't unique
    // This likely shouldn't be used ever, mostly for testing
    public static List<Customer> GetCustomerByName(string firstName, string lastName)
    {
        Indy3ShopInvoicingContext db = DatabaseService.CreateContext();
        return db.Customers.Where(v => v.FirstName == firstName && v.LastName == lastName).ToList();
    }

    // TODO: We may also want to be able to search for customers by their vehicle's VIN.
    //       This could be iffy considering vehicles could be resold

    public static Customer ModifyCustomerName(int id, string firstName, string lastName)
    {
        var db = DatabaseService.CreateContext();

        var customer = db.Customers.Single(v => v.CustomerId == id);
        customer.FirstName = firstName;
        customer.LastName = lastName;

        db.SaveChanges();
        return customer;
    }

    public static Customer ModifyCustomerPhone(int id, string phone)
    {
        var db = DatabaseService.CreateContext();

        var customer = db.Customers.Single(v => v.CustomerId == id);
        customer.Phone = phone;

        db.SaveChanges();
        return customer;
    }

    public static Customer ModifyCustomerEmail(int id, string email)
    {
        var db = DatabaseService.CreateContext();

        var customer = db.Customers.Single(v => v.CustomerId == id);
        customer.Email = email;

        db.SaveChanges();
        return customer;
    }

    public static Customer ModifyCustomerAddress(
        int id,
        string addrLine1,
        string addrLine2,
        string city,
        string state,
        string zipCode
    )
    {
        var db = DatabaseService.CreateContext();

        var customer = db.Customers.Single(v => v.CustomerId == id);
        customer.AddressLine1 = addrLine1;
        customer.AddressLine2 = addrLine2;
        customer.City = city;
        customer.State = state;
        customer.PostalCode = zipCode;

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
