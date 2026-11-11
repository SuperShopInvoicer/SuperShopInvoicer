using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

public static class WorkOrderService
{
    public static WorkOrder GetWorkOrder(int id)
    {
        var db = DatabaseService.CreateContext();
        return db.WorkOrders.Single(v => v.WorkOrderId == id);
    }

    // TODO: We likely want to be able to sort these by different time metrics (CreatedAt, StartedAt, UpdatedAt)
    public static List<WorkOrder> GetInProgress(bool descending = false)
    {
        var db = DatabaseService.CreateContext();
        var query = db.WorkOrders.Where(v => v.Status == "In Progress");
        return (!descending ? query.OrderBy(v => v.UpdatedAt) : query.OrderByDescending(v => v.UpdatedAt)).ToList();
    }

    public static List<WorkOrder> GetCompleted(bool descending = false)
    {
        var db = DatabaseService.CreateContext();
        var query = db.WorkOrders.Where(v => v.Status == "Completed");
        return (!descending ? query.OrderBy(v => v.CompletedAt) : query.OrderByDescending(v => v.CompletedAt)).ToList();
    }

    // TODO: These billable items should likely return their IDs so we can find them later for updates or removals
    public static void AddLabor(int workOrderId, string title, double hours, decimal rate)
    {
        var db = DatabaseService.CreateContext();

        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);

        var labor = new WorkOrderLabor
        {
            WorkOrderId = workOrderId,
            LaborTitle = title,
            LaborHours = hours,
            HourlyRate = rate,
        };

        db.WorkOrderLabors.Add(labor);
        db.SaveChanges();
    }

    public static void AddPart(
        int workOrderId,
        string name,
        string distributorName,
        string partNumber,
        double quantity,
        decimal unitPrice
    )
    {
        var db = DatabaseService.CreateContext();

        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);

        var distributor = db.Distributors.SingleOrDefault(e => e.DistributorName == distributorName);
        if (distributor == null)
        {
            distributor = new Distributor { DistributorName = distributorName };
            db.Distributors.Add(distributor);
        }

        var part = new WorkOrderPart
        {
            WorkOrderId = workOrderId,
            PartName = name,
            Distributor = distributor,
            PartNumber = partNumber,
            Quantity = quantity,
            UnitPrice = unitPrice,
        };

        db.WorkOrderParts.Add(part);
        db.SaveChanges();
    }

    // TODO: Add a method to get a technician based on their name or employee number
    public static int AddTechnician(string employeeNumber, string firstName, string lastName)
    {
        var db = DatabaseService.CreateContext();

        var technician = new Technician
        {
            EmployeeNumber = employeeNumber,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
        };

        db.Technicians.Add(technician);
        db.SaveChanges();

        return technician.TechnicianId;
    }

    public static void AddTechnicianToWorkOrder(int workOrderId, int technicianId)
    {
        var db = DatabaseService.CreateContext();

        // NOTE: Unsure if I actually need to validate the existence of the key this way, just trying to create the
        //       WorkOrderTechnician may be enough.
        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);
        var technician = db.Technicians.Single(e => e.TechnicianId == technicianId);

        var workOrderTechnician = new WorkOrderTechnician
        {
            WorkOrderId = workOrderId,
            TechnicianId = technicianId
        };

        db.WorkOrderTechnicians.Add(workOrderTechnician);
        db.SaveChanges();
    }

    public static void AddWaste(int workOrderId, string title, double quantity, decimal cost)
    {
        var db = DatabaseService.CreateContext();
        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);

        var waste = new WorkOrderWaste
        {
            WorkOrderId = workOrderId,
            WasteTitle = title,
            Quantity = quantity,
            UnitPrice = cost,
        };

        db.WorkOrderWastes.Add(waste);
        db.SaveChanges();
    }

    public static void UdatePart() { }
    public static void UpdateLabor() { }
    public static void UpdateWaste() { }
    public static void RemovePart() { }

    public static void RemoveLabor() { }
    public static void RemoveWaste() { }

    public static void MarkCompleted(int workOrderId)
    {
        var db = DatabaseService.CreateContext();

        var now = DateTime.Now;
        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);

        // TODO: Find a better exception to throw here
        if (workOrder.TotalDue != 0)
            throw new Exception("Balance is non-zero, refusing to close");

        workOrder.Status = "Completed";
        workOrder.CompletedAt = now;
        workOrder.UpdatedAt = now;

        db.SaveChanges();
    }

    public static Invoice GetInvoice(int invoiceId)
    {
        var db = DatabaseService.CreateContext();
        var invoice = db.Invoices.Single(e => e.InvoiceId == invoiceId);
        return invoice;
    }
}
