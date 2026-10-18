using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrderPart
{
    public int WorkOrderPartId { get; set; }

    public int WorkOrderId { get; set; }

    public int? DistributorId { get; set; }

    public string PartName { get; set; } = null!;

    public string? PartNumber { get; set; }

    public double Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Distributor? Distributor { get; set; }

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
