namespace fas_final.domain.entities;

public class SalesOrderDetail
{
    public int SalesOrderDetailId { get; set; }

    public int SalesOrderId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public SalesOrder SalesOrder { get; set; } = null!;

    public Product Product { get; set; } = null!;
}