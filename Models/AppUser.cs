using System;
using System.Collections.Generic;

namespace Indy3ShopInvoicing.Models;

public partial class AppUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    // Delete line 12 when adding PasswordHashing
    public string Password { get; set; } = string.Empty;

    // public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<RegistrationAccessCode> RegistrationAccessCodes { get; set; } = new List<RegistrationAccessCode>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<WorkOrderNote> WorkOrderNotes { get; set; } = new List<WorkOrderNote>();

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
