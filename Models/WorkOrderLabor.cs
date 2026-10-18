using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrderLabor
{
    public int LaborId { get; set; }

    public int WorkOrderId { get; set; }

    public int? TechnicianId { get; set; }

    public string LaborTitle { get; set; } = null!;

    public double LaborHours { get; set; }

    public decimal HourlyRate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Technician? Technician { get; set; }

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
