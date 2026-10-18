using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class Vehicle
{
    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public string? Vin { get; set; }

    public int? ModelYear { get; set; }

    public string? Make { get; set; }

    public string? Model { get; set; }

    public string? TrimLevel { get; set; }

    public string? LicensePlate { get; set; }

    public string? LicenseState { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
