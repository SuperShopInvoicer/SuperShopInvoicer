using System;
using System.Collections.Generic;
using System.Text;

namespace Indy3ShopInvoicing.Services
{
    public static class AppSession
    {
        public static int? CurrentUserId { get; set; }

        public static string? CurrentUsername { get; set; }
    }
}