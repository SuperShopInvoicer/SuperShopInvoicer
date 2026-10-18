using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrder
{
    public int WorkOrderId { get; set; }

    public int CustomerId { get; set; }

    public int VehicleId { get; set; }

    public int CreatedByUserId { get; set; }

    public string Status { get; set; } = null!;

    public string? StatusPin { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? CustomerNotes { get; set; }

    public string? EmployeeNotes { get; set; }

    public decimal Subtotal { get; set; }

    public decimal CardFees { get; set; }

    public decimal TotalDue { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual AppUser CreatedByUser { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual Invoice? Invoice { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Vehicle Vehicle { get; set; } = null!;

    public virtual ICollection<WorkOrderLabor> WorkOrderLabors { get; set; } = new List<WorkOrderLabor>();

    public virtual ICollection<WorkOrderNote> WorkOrderNotes { get; set; } = new List<WorkOrderNote>();

    public virtual ICollection<WorkOrderPart> WorkOrderParts { get; set; } = new List<WorkOrderPart>();

    public virtual ICollection<WorkOrderTechnician> WorkOrderTechnicians { get; set; } = new List<WorkOrderTechnician>();

    public virtual ICollection<WorkOrderWaste> WorkOrderWastes { get; set; } = new List<WorkOrderWaste>();
}
