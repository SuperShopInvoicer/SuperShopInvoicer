using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class PaymentType
{
    public int PaymentTypeId { get; set; }

    public string PaymentTypeName { get; set; } = null!;

    public double DefaultCardFeeRate { get; set; }

    public bool RequiresFeeDecision { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
