using System.Text.RegularExpressions;

using Microsoft.EntityFrameworkCore;

using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

// TODO: Turn common code between methods into their own private functions
// TODO: Add using blocks to properly scope db queries
// TODO: AddPayment Method
public static class WorkOrderService
{
    public static WorkOrder GetWorkOrder(int id)
    {
        var db = DatabaseService.CreateContext();

        var workOrder = db.WorkOrders
            .Include(e => e.Customer)
            .Include(e => e.Invoice)
            .ThenInclude(e => e!.InvoiceLineItems)
            .Include(e => e.Payments)
            .ThenInclude(e => e.PaymentType)
            .Include(e => e.Vehicle)
            .Include(e => e.WorkOrderLabors)
            .Include(e => e.WorkOrderNotes)
            .Include(e => e.WorkOrderParts)
            .ThenInclude(e => e.Distributor)
            .Include(e => e.WorkOrderTechnicians)
            .ThenInclude(e => e.Technician)
            .Include(e => e.WorkOrderWastes)
            .SingleOrDefault(v => v.WorkOrderId == id);

        if (workOrder == null)
            throw new ArgumentException("Work Order doesn't exist");

        return workOrder;
    }

    // TODO: We likely want to be able to sort these by different time metrics (CreatedAt, StartedAt, UpdatedAt)
    public static List<WorkOrder> GetInProgress(bool descending = false)
    {
        var db = DatabaseService.CreateContext();
        var query = db.WorkOrders
            .Include(e => e.Customer)
            .Include(e => e.Vehicle)
            .Where(e => e.Status != "Completed" && e.Status != "Cancelled");
        return (!descending ? query.OrderBy(e => e.StartedAt) : query.OrderByDescending(e => e.StartedAt)).ToList();
    }

    public static List<WorkOrder> GetCompleted(bool descending = false)
    {
        var db = DatabaseService.CreateContext();

        var workOrders = db.WorkOrders
            .Include(e => e.Customer)
            .Include(e => e.Vehicle)
            .Where(e => e.Status == "Completed");

        return (!descending
            ? workOrders.OrderBy(e => e.CompletedAt)
            : workOrders.OrderByDescending(e => e.CompletedAt)).ToList();
    }

    public static int AddLabor(int workOrderId, int? technicianId, string title, double hours, decimal rate)
    {
        if (hours <= 0)
            throw new ArgumentOutOfRangeException("Hours must be greater than 0");

        if (rate <= 0)
            throw new ArgumentOutOfRangeException("Rate must be greater than 0");

        var db = DatabaseService.CreateContext();

        // TODO: Make custom exceptions
        var workOrder = db.WorkOrders.SingleOrDefault(e => e.WorkOrderId == workOrderId);
        if (workOrder == null)
            throw new ArgumentException("Work Order Not Found");

        var labor = new WorkOrderLabor
        {
            WorkOrderId = workOrderId,
            LaborTitle = title,
            LaborHours = hours,
            HourlyRate = rate,
        };

        // The database allows the technician id to be null, so only add it if it isn't null
        if (technicianId != null)
            labor.TechnicianId = technicianId;

        db.WorkOrderLabors.Add(labor);
        db.SaveChanges();

        return labor.LaborId;
    }

    // TODO: Make a separate AddDistributor method and then take in the distributor's id here
    public static int AddPart(
        int workOrderId,
        string name,
        string distributorName,
        string partNumber,
        double quantity,
        decimal unitPrice
    )
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException("Quantity must be greater 0");

        if (unitPrice <= 0)
            throw new ArgumentOutOfRangeException("Unit Price must be greater than 0");

        var db = DatabaseService.CreateContext();

        var workOrder = db.WorkOrders.SingleOrDefault(e => e.WorkOrderId == workOrderId);
        if (workOrder == null)
            throw new ArgumentException("Work Order Not Found");

        // TODO: Remove the functionality to add a distributor here and just throw an error once the AddDistributor
        //       method is added and a UI Form is available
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

        return part.WorkOrderPartId;
    }

    // TODO: Add a method to get a technician based on their name or employee number
    public static int AddTechnician(string employeeNumber, string firstName, string lastName)
    {
        // Validate that the employeeNumber follows a specific shape
        var regex = new Regex(@"^TECH-[0-9]+$");
        if (!regex.Match(employeeNumber).Success)
            throw new ArgumentException("Invalid Employee Number, should look like'TECH-XXX'");

        var db = DatabaseService.CreateContext();

        var checkDuplicateTechnician = db.Technicians.Any(e => e.EmployeeNumber == employeeNumber);
        if (checkDuplicateTechnician)
            throw new ArgumentException("Technician with this EmployeeNumber already exists");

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

    public static int AddTechnicianToWorkOrder(int workOrderId, int technicianId)
    {
        var db = DatabaseService.CreateContext();

        var checkWorkOrderExists = db.WorkOrders.Any(e => e.WorkOrderId == workOrderId);
        if (!checkWorkOrderExists)
            throw new ArgumentException("Work Order doesn't exist");

        var checkTechnicianExists = db.Technicians.Any(e => e.TechnicianId == technicianId);
        if (!checkTechnicianExists)
            throw new ArgumentException("Technician  doesn't exist");


        var checkWorkOrderTechnicianExists = db.WorkOrderTechnicians.Any(
            e => e.WorkOrderId == workOrderId
            && e.TechnicianId == technicianId
        );

        if (checkWorkOrderTechnicianExists)
            throw new ArgumentException("Association Already Exists");

        var workOrderTechnician = new WorkOrderTechnician
        {
            WorkOrderId = workOrderId,
            TechnicianId = technicianId
        };

        db.WorkOrderTechnicians.Add(workOrderTechnician);
        db.SaveChanges();

        return workOrderTechnician.WorkOrderTechnicianId;
    }

    public static int AddWaste(int workOrderId, string title, double quantity, decimal cost)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException("Quantity must be greater than 0");

        if (cost <= 0)
            throw new ArgumentOutOfRangeException("Unit Price must be greater than 0");

        var db = DatabaseService.CreateContext();

        var checkWorkOrderExists = db.WorkOrders.Any(e => e.WorkOrderId == workOrderId);
        if (!checkWorkOrderExists)
            throw new ArgumentException("Work Order does not exist");

        var waste = new WorkOrderWaste
        {
            WorkOrderId = workOrderId,
            WasteTitle = title,
            Quantity = quantity,
            UnitPrice = cost,
        };

        db.WorkOrderWastes.Add(waste);
        db.SaveChanges();

        return waste.WasteId;
    }

    // NOTE: We don't allow associating these with a new work order, maybe we want to allow this in the future?
    public static void UpdateLabor(int laborId, int? technicianId, string title, double hours, decimal rate)
    {
        var db = DatabaseService.CreateContext();

        var labor = db.WorkOrderLabors.Single(e => e.LaborId == laborId);
        labor.LaborTitle = title;
        labor.LaborHours = hours;
        labor.HourlyRate = rate;

        // Only update the technicianId if it isn't null
        if (technicianId != null)
            labor.TechnicianId = technicianId;

        db.SaveChanges();
    }

    public static void UpdatePart(
        int workOrderPartId,
        int? distributorId,
        string name,
        string? partNumber,
        double quantity,
        decimal unitPrice
    )
    {
        var db = DatabaseService.CreateContext();

        var part = db.WorkOrderParts.Single(e => e.WorkOrderPartId == workOrderPartId);
        part.PartName = name;
        part.Quantity = quantity;
        part.UnitPrice = unitPrice;

        if (distributorId != null)
            part.DistributorId = distributorId;

        if (partNumber != null)
            part.PartNumber = partNumber;

        db.SaveChanges();
    }

    public static void UpdateTechnician(
        int technicianId,
        string employeeNumber,
        string firstName,
        string lastName,
        bool active
    )
    {
        var db = DatabaseService.CreateContext();

        var technician = db.Technicians.Single(e => e.TechnicianId == technicianId);
        technician.EmployeeNumber = employeeNumber;
        technician.FirstName = firstName;
        technician.LastName = lastName;
        technician.IsActive = active;

        db.SaveChanges();
    }

    public static void UpdateWorkOrderTechnician(int workOrderTechnicianId, int technicianId)
    {
        var db = DatabaseService.CreateContext();

        var workOrderTechnician = db.WorkOrderTechnicians.Single(e => e.WorkOrderTechnicianId == workOrderTechnicianId);
        workOrderTechnician.TechnicianId = technicianId;

        db.SaveChanges();
    }

    public static void UpdateWaste(int wasteId, string title, double quantity, decimal price)
    {
        var db = DatabaseService.CreateContext();

        var waste = db.WorkOrderWastes.Single(e => e.WasteId == wasteId);
        waste.WasteTitle = title;
        waste.Quantity = quantity;
        waste.UnitPrice = price;

        db.SaveChanges();
    }

    public static void RemoveLabor(int id)
    {
        var db = DatabaseService.CreateContext();

        var labor = db.WorkOrderLabors.Single(e => e.LaborId == id);
        db.Remove(labor);

        db.SaveChanges();
    }

    public static void RemovePart(int id)
    {
        var db = DatabaseService.CreateContext();

        var part = db.WorkOrderParts.Single(e => e.WorkOrderPartId == id);
        db.Remove(part);

        db.SaveChanges();
    }

    public static void RemoveTechnician(int id)
    {
        var db = DatabaseService.CreateContext();

        var technician = db.Technicians.Single(e => e.TechnicianId == id);
        db.Remove(technician);

        db.SaveChanges();
    }

    public static void RemoveWorkOrderTechnician(int id)
    {
        var db = DatabaseService.CreateContext();

        var workOrderTechnician = db.WorkOrderTechnicians.Single(e => e.WorkOrderTechnicianId == id);
        db.Remove(workOrderTechnician);

        db.SaveChanges();
    }

    public static void RemoveWaste(int id)
    {
        var db = DatabaseService.CreateContext();

        var waste = db.WorkOrderWastes.Single(e => e.WasteId == id);
        db.Remove(waste);

        db.SaveChanges();
    }

    public static void MarkCompleted(int workOrderId)
    {
        var db = DatabaseService.CreateContext();

        var now = DateTime.Now;
        var workOrder = db.WorkOrders.Single(e => e.WorkOrderId == workOrderId);

        if (workOrder.TotalDue != 0)
            throw new ArgumentException("Balance is non-zero, refusing to close");

        workOrder.Status = "Completed";
        workOrder.CompletedAt = now;
        workOrder.UpdatedAt = now;

        db.SaveChanges();
    }

    public static Invoice GetInvoice(int invoiceId)
    {
        var db = DatabaseService.CreateContext();

        var invoice = db.Invoices
            .Include(e => e.InvoiceLineItems)
            .SingleOrDefault(e => e.InvoiceId == invoiceId);

        if (invoice == null)
            throw new ArgumentException("Invoice doesn't exist");

        return invoice;
    }

    public static int GenerateInvoice(int workOrderId, UserSession user)
    {
        var db = DatabaseService.CreateContext();

        var workOrder = db.WorkOrders
            .Include(e => e.Customer)
            .Include(e => e.Vehicle)
            .Include(e => e.WorkOrderLabors)
            .Include(e => e.WorkOrderParts)
            .Include(e => e.WorkOrderWastes)
            .SingleOrDefault(e => e.WorkOrderId == workOrderId);
        if (workOrder == null)
            throw new ArgumentException("Work Order doesn't exist");

        // NOTE: When I was told to implement this method, I was told to return the existing invoice if it already
        //       existed. I'm confused on if invoices will ever need to be updated and how that factors into everything.
        //       For now, I'll just return the Invoice if it already exists.
        var potentialInvoice = db.Invoices.SingleOrDefault(e => e.InvoiceNumber == $"INV-{workOrderId}");
        if (potentialInvoice != null)
            return potentialInvoice.InvoiceId;

        var totalPaid = db.Payments.Where(e => e.WorkOrderId == workOrderId).Sum(e => e.PaymentAmount);
        var invoice = new Invoice
        {
            InvoiceNumber = $"INV-{workOrderId}",
            WorkOrderId = workOrderId,
            CreatedByUserId = user.Id,
            InvoiceDate = DateTime.Now,
            // TODO: We don't have anything that updates this. Additionally, we likely want to keep this in-sync with
            //       the work order status (we likely don't want to modify the invoice any further if the work order is
            //       marked as complete).
            IsFinalized = false,
            CustomerNameSnapshot = $"{workOrder.Customer.FirstName} {workOrder.Customer.LastName}",
            CustomerPhoneSnapshot = workOrder.Customer.Phone,
            VehicleDescriptionSnapshot = $"{workOrder.Vehicle.ModelYear} {workOrder.Vehicle.Make} {workOrder.Vehicle.Model}",
            Vinsnapshot = workOrder.Vehicle.Vin,
            Subtotal = workOrder.Subtotal,
            CardFees = workOrder.CardFees,
            TotalDue = workOrder.TotalDue,
            AmountPaid = totalPaid,
            RemainingBalance = workOrder.TotalDue - totalPaid,
            // InvoiceNotes = "" // TODO: Notes aren't implemented yet
        };

        db.Invoices.Add(invoice);

        foreach (var labor in workOrder.WorkOrderLabors)
            db.InvoiceLineItems.Add(new InvoiceLineItem
            {
                Invoice = invoice,
                LineType = "Labor",
                Description = labor.LaborTitle,
                Quantity = labor.LaborHours,
                UnitPrice = labor.HourlyRate,
                LineTotal = (decimal)labor.LaborHours * labor.HourlyRate
            });

        foreach (var part in workOrder.WorkOrderParts)
            db.InvoiceLineItems.Add(new InvoiceLineItem
            {
                Invoice = invoice,
                LineType = "Part",
                Description = part.PartName,
                PartNumber = part.PartNumber,
                Quantity = part.Quantity,
                UnitPrice = part.UnitPrice,
                LineTotal = (decimal)part.Quantity * part.UnitPrice
            });

        foreach (var waste in workOrder.WorkOrderWastes)
            db.InvoiceLineItems.Add(new InvoiceLineItem
            {
                Invoice = invoice,
                LineType = "Part",
                Description = waste.WasteTitle,
                Quantity = waste.Quantity,
                UnitPrice = waste.UnitPrice,
                LineTotal = (decimal)waste.Quantity * waste.UnitPrice
            });


        db.SaveChanges();
        return invoice.InvoiceId;
    }
}
