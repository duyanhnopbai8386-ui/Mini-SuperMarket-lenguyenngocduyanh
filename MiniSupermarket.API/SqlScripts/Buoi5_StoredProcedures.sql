-- =========================================================================
-- Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
-- Mã sinh viên: 2124110340
-- Đề tài: Giải pháp Phần mềm Bán lẻ & Kiểm soát Hàng tồn kho tự động -- Cửa hàng Tiện lợi Circle K Express
-- Mô tả: Các Stored Procedure phục vụ Báo cáo Doanh thu & Top Sản phẩm (Buổi 5 - ADO.NET)
-- =========================================================================

USE CircleKExpressDb;
GO

-- 1. Stored Procedure chính (Tiết 3): Tổng hợp doanh thu theo nhân viên thu ngân
IF OBJECT_ID('dbo.sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByCashier;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM dbo.Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END;
GO

-- 2. Bài tập mở rộng 3.1: Báo cáo doanh thu theo khoảng ngày (có tham số)
IF OBJECT_ID('dbo.sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM dbo.Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END;
GO

-- 3. Bài tập mở rộng 3.2: Top 5 sản phẩm bán chạy nhất tại Circle K Express
IF OBJECT_ID('dbo.sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM dbo.OrderDetails od
    INNER JOIN dbo.Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END;
GO
