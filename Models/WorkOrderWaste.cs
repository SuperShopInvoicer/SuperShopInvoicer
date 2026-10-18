using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrderWaste
{
    public int WasteId { get; set; }

    public int WorkOrderId { get; set; }

    public string WasteTitle { get; set; } = null!;

    public double Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
