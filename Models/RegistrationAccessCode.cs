using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class RegistrationAccessCode
{
    public int AccessCodeId { get; set; }

    public string AccessCodeHash { get; set; } = null!;

    public bool IsUsed { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public virtual AppUser? CreatedByUser { get; set; }
}
