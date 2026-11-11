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

    public static void MarkCompleted(int workOrderId)
    {
        var db = DatabaseService.CreateContext();

        var now = DateTime.Now;
        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);
        workOrder.Status = "Completed";
        workOrder.CompletedAt = now;
        workOrder.UpdatedAt = now;

        db.SaveChanges();
    }
}
