using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class Distributor
{
    public int DistributorId { get; set; }

    public string DistributorName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? AccountNumber { get; set; }

    public string? DistributorNotes { get; set; }

    public virtual ICollection<WorkOrderPart> WorkOrderParts { get; set; } = new List<WorkOrderPart>();
}
