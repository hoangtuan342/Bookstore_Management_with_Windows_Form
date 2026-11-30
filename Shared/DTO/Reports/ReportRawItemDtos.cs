using System;

namespace TrangSach.Shared.DTO
{
    /// <summary>
    /// DTO đại diện cho một hóa đơn bán hàng phục vụ thống kê báo cáo tài chính.
    /// </summary>
    public record OrderReportItemDto(
        string OrderId, 
        DateTime CreatedAt, 
        string CustomerId, 
        string CustomerName, 
        string? EmployeeId, 
        string EmployeeName, 
        decimal Total, 
        decimal Discount);

    /// <summary>
    /// DTO đại diện cho một dòng chi tiết sản phẩm bán ra trong kỳ đối soát.
    /// </summary>
    public record OrderLineReportItemDto(
        string OrderId, 
        string BookId, 
        string BookTitle, 
        string? CategoryName, 
        int Qty, 
        decimal UnitPrice, 
        decimal LineTotal);

    /// <summary>
    /// DTO đại diện cho một phiếu nhập kho trong kỳ đối soát.
    /// </summary>
    public record PurchaseReportItemDto(
        string Id, 
        DateTime CreatedAt, 
        decimal Total);
}
