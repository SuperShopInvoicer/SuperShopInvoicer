using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class Technician
{
    public int TechnicianId { get; set; }

    public string EmployeeNumber { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<WorkOrderLabor> WorkOrderLabors { get; set; } = new List<WorkOrderLabor>();

    public virtual ICollection<WorkOrderTechnician> WorkOrderTechnicians { get; set; } = new List<WorkOrderTechnician>();
}
