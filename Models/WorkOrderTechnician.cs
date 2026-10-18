using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrderTechnician
{
    public int WorkOrderTechnicianId { get; set; }

    public int WorkOrderId { get; set; }

    public int TechnicianId { get; set; }

    public virtual Technician Technician { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
