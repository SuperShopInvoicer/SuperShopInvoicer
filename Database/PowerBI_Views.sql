/*
 Indy-3 Shop Invoicing: Power BI reporting views
 
 Run in SSMS against Indy_3_ShopInvoicingDb
 Power BI Import mode will load these three views 
 --------------------------------------------------
*/
USE Indy_3_ShopInvoicingDb;
GO

/*
 1. vw_PartUsage: top-selling / most-used parts

 One row per part (name + part number) across all work orders
 TimesUsed = number of work orders the part appeared on
----------------------------------------------------------------------------------------
*/
CREATE OR ALTER VIEW dbo.vw_PartUsage
AS
SELECT
    p.PartName,
    p.PartNumber,
    COUNT(DISTINCT p.WorkOrderID)                                AS TimesUsed,
    SUM(CAST(p.Quantity AS DECIMAL(18, 2)))                      AS TotalQuantity,
    CAST(SUM(CAST(p.Quantity AS DECIMAL(18, 2)) * p.UnitPrice) AS DECIMAL(18, 2)) AS TotalRevenue,
    CAST(SUM(CASE WHEN wo.Status = 'Completed'
             THEN CAST(p.Quantity AS DECIMAL(18, 2)) * p.UnitPrice
             ELSE 0 END) AS DECIMAL(18, 2))                      AS CompletedRevenue
FROM dbo.WorkOrderParts AS p
JOIN dbo.WorkOrders     AS wo ON wo.WorkOrderID = p.WorkOrderID
GROUP BY p.PartName, p.PartNumber;
GO

/*
 2. vw_RepeatCustomers: customers with more than one work order
--------------------------------------------------------------------------------------
*/
CREATE OR ALTER VIEW dbo.vw_RepeatCustomers
AS
SELECT
    c.CustomerID,
    c.FirstName + ' ' + c.LastName                                AS CustomerName,
    c.Phone,
    COUNT(*)                                                      AS WorkOrderCount,
    SUM(CASE WHEN wo.Status = 'Completed' THEN 1 ELSE 0 END)      AS CompletedCount,
    MIN(wo.StartedAt)                                             AS FirstVisit,
    MAX(wo.StartedAt)                                             AS LastVisit,
    SUM(CASE WHEN wo.Status = 'Completed' THEN wo.Subtotal + wo.CardFees ELSE 0 END) AS TotalSpent
FROM dbo.Customers  AS c
JOIN dbo.WorkOrders AS wo ON wo.CustomerID = c.CustomerID
GROUP BY c.CustomerID, c.FirstName, c.LastName, c.Phone
HAVING COUNT(*) > 1;
GO

/*
 3. vw_RevenueByCompletionDate: revenue trend

 Labor/Parts/Waste columns support the labor vs parts split.
-------------------------------------------------------------
*/
CREATE OR ALTER VIEW dbo.vw_RevenueByCompletionDate
AS
WITH Completed AS
(
    SELECT
        wo.WorkOrderID,
        CAST(wo.CompletedAt AS DATE) AS CompletionDate,
        wo.Subtotal,
        wo.CardFees,
        wo.Subtotal + wo.CardFees AS TotalDue,
        ISNULL((SELECT SUM(CAST(l.LaborHours AS DECIMAL(18, 2)) * l.HourlyRate)
                FROM dbo.WorkOrderLabor AS l WHERE l.WorkOrderID = wo.WorkOrderID), 0) AS LaborRevenue,
        ISNULL((SELECT SUM(CAST(p.Quantity AS DECIMAL(18, 2)) * p.UnitPrice)
                FROM dbo.WorkOrderParts AS p WHERE p.WorkOrderID = wo.WorkOrderID), 0) AS PartsRevenue,
        ISNULL((SELECT SUM(CAST(w.Quantity AS DECIMAL(18, 2)) * w.UnitPrice)
                FROM dbo.WorkOrderWaste AS w WHERE w.WorkOrderID = wo.WorkOrderID), 0) AS WasteRevenue
    FROM dbo.WorkOrders AS wo
    WHERE wo.Status = 'Completed'
      AND wo.CompletedAt IS NOT NULL
)
SELECT
    CompletionDate,
    COUNT(*)          AS OrdersCompleted,
    SUM(Subtotal)     AS Subtotal,
    SUM(CardFees)     AS CardFees,
    SUM(TotalDue)     AS TotalRevenue,
    CAST(SUM(LaborRevenue) AS DECIMAL(18, 2)) AS LaborRevenue,
    CAST(SUM(PartsRevenue) AS DECIMAL(18, 2)) AS PartsRevenue,
    CAST(SUM(WasteRevenue) AS DECIMAL(18, 2)) AS WasteRevenue
FROM Completed
GROUP BY CompletionDate;
GO

/*
 Quick checks (highlight and run after creating the views)
------------------------------------------------------------------------
SELECT TOP 10 * FROM dbo.vw_PartUsage ORDER BY TotalRevenue DESC;
SELECT * FROM dbo.vw_RepeatCustomers ORDER BY WorkOrderCount DESC;
SELECT * FROM dbo.vw_RevenueByCompletionDate ORDER BY CompletionDate;

SELECT wo.WorkOrderID, wo.Status, wo.Subtotal,
       CAST(r.LaborRevenue + r.PartsRevenue + r.WasteRevenue AS DECIMAL(18, 2)) AS LineItemTotal
FROM dbo.WorkOrders wo
CROSS APPLY (
    SELECT
        ISNULL((SELECT SUM(CAST(l.LaborHours AS DECIMAL(18,2)) * l.HourlyRate) FROM dbo.WorkOrderLabor l WHERE l.WorkOrderID = wo.WorkOrderID), 0) AS LaborRevenue,
        ISNULL((SELECT SUM(CAST(p.Quantity AS DECIMAL(18,2)) * p.UnitPrice) FROM dbo.WorkOrderParts p WHERE p.WorkOrderID = wo.WorkOrderID), 0) AS PartsRevenue,
        ISNULL((SELECT SUM(CAST(w.Quantity AS DECIMAL(18,2)) * w.UnitPrice) FROM dbo.WorkOrderWaste w WHERE w.WorkOrderID = wo.WorkOrderID), 0) AS WasteRevenue
) r;
*/
