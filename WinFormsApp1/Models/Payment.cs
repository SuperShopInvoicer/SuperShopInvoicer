using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int WorkOrderId { get; set; }

    public int PaymentTypeId { get; set; }

    public int RecordedByUserId { get; set; }

    public DateTime PaymentDate { get; set; }

    public decimal PaymentAmount { get; set; }

    public double CardFeeRate { get; set; }

    public decimal CardFeeAmount { get; set; }

    public decimal TotalCharged { get; set; }

    public string? Remarks { get; set; }

    public virtual PaymentType PaymentType { get; set; } = null!;

    public virtual AppUser RecordedByUser { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
