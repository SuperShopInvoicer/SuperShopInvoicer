using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class WorkOrderNote
{
    public int NoteId { get; set; }

    public int WorkOrderId { get; set; }

    public int UserId { get; set; }

    public string NoteType { get; set; } = null!;

    public string NoteText { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
