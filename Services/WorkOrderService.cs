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
}
