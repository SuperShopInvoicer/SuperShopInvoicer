using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

public static class CustomerService
{
    // This is just for testing, within the real application, we should require either a phone number or an email
    // address so we can confirm the identity of the customer
    public static Customer CreateCustomer(string firstName, string lastName)
    {
        using (var db = DatabaseService.CreateContext())
        {
            Customer customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            return customer;
        }
    }

    public static Customer CreateCustomer(string firstName, string lastName, string phone, string email)
    {
        using (var db = DatabaseService.CreateContext())
        {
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
        using (var db = DatabaseService.CreateContext())
        {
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
    }

    // Get Customer by ID
    public static Customer GetCustomer(int id)
    {
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.CustomerId == id);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            return customer;
        }
    }

    // Get Customer by phone
    public static Customer GetCustomerByPhone(string phone)
    {
        // TODO: We need to standardize phone numbers to make a search like this actually work, use E.164 standard
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.Phone == phone);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            return customer;
        }
    }

    // Get Customer by email
    public static Customer GetCustomerByEmail(string email)
    {
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.Email == email);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            return customer;
        }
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
        using (var db = DatabaseService.CreateContext())
        {
            // TODO: Addresses can be written in many different ways, we likely want to standardize this, fuzzy search, or
            //       find some third-party API we can use instead
            return db.Customers.Where(
                e => e.AddressLine1 == addrLine1
                    && e.AddressLine2 == addrLine2
                    && e.City == city
                    && e.State == state
                    && e.PostalCode == zipCode
            ).ToList();
        }
    }

    // Get Customer by Name (First or Last)
    // Returns a list since this information isn't unique
    // This likely shouldn't be used ever, mostly for testing
    public static List<Customer> GetCustomerByName(string firstName, string lastName)
    {
        using (var db = DatabaseService.CreateContext())
        {
            return db.Customers.Where(
                e => e.FirstName == firstName
                    && e.LastName == lastName
            ).ToList();
        }
    }

    // TODO: We may also want to be able to search for customers by their vehicle's VIN.
    //       This could be iffy considering vehicles could be resold
    public static Customer ModifyCustomerName(int id, string firstName, string lastName)
    {
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.CustomerId == id);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            customer.FirstName = firstName;
            customer.LastName = lastName;
            db.SaveChanges();

            return customer;
        }
    }

    public static Customer ModifyCustomerPhone(int id, string phone)
    {
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.CustomerId == id);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            customer.Phone = phone;
            db.SaveChanges();

            return customer;
        }
    }

    public static Customer ModifyCustomerEmail(int id, string email)
    {
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.CustomerId == id);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            customer.Email = email;
            db.SaveChanges();

            return customer;
        }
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
        using (var db = DatabaseService.CreateContext())
        {
            var customer = db.Customers.SingleOrDefault(e => e.CustomerId == id);
            if (customer == null)
                throw new ArgumentException("Customer doesn't exist");

            customer.AddressLine1 = addrLine1;
            customer.AddressLine2 = addrLine2;
            customer.City = city;
            customer.State = state;
            customer.PostalCode = zipCode;
            db.SaveChanges();

            return customer;
        }
    }

    // TODO: Remove
    //       This function likely won't be used in the actual application and is here for testing
    public static int CustomerCount()
    {
        using (var db = DatabaseService.CreateContext())
        {
            return db.Customers.Count();
        }
    }
}
