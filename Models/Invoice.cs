using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public int WorkOrderId { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public bool IsFinalized { get; set; }

    public string? CustomerNameSnapshot { get; set; }

    public string? CustomerPhoneSnapshot { get; set; }

    public string? VehicleDescriptionSnapshot { get; set; }

    public string? Vinsnapshot { get; set; }

    public decimal Subtotal { get; set; }

    public decimal CardFees { get; set; }

    public decimal TotalDue { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal RemainingBalance { get; set; }

    public string? InvoiceNotes { get; set; }

    public virtual AppUser CreatedByUser { get; set; } = null!;

    public virtual ICollection<InvoiceLineItem> InvoiceLineItems { get; set; } = new List<InvoiceLineItem>();

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
