using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class InvoiceLineItem
{
    public int InvoiceLineItemId { get; set; }

    public int InvoiceId { get; set; }

    public string LineType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? PartNumber { get; set; }

    public double Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;
}
