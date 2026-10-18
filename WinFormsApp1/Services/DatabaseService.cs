
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Indy3ShopInvoicing.Data;

namespace Indy3ShopInvoicing.Services;

public static class DatabaseService
{
    private static readonly IConfiguration Configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

    public static Indy3ShopInvoicingContext CreateContext()
    {
        var connectionString =
            Configuration.GetConnectionString("ShopInvoicing");

        var options = new DbContextOptionsBuilder<Indy3ShopInvoicingContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new Indy3ShopInvoicingContext(options);
    }
}
