using Indy3ShopInvoicing.Data;
using Indy3ShopInvoicing.Services;

public static class CustomerService
{
    // TODO: Remove
    //       This function likely won't be used in the actual application and is here for testing
    public static int CustomerCount()
    {
        var db = DatabaseService.CreateContext();
        return db.Customers.Count();
    }
}
