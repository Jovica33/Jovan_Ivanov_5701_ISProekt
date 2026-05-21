namespace ComputerStore.Application.Dtos;

public class BasketDiscountRequest
{
    public List<BasketItemRequest> Items { get; set; } = new();
}

public class BasketItemRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}

public class BasketDiscountResult
{
    public decimal Subtotal { get; set; }

    public decimal DiscountTotal { get; set; }

    public decimal Total { get; set; }

    public List<BasketLineResult> Items { get; set; } = new();
}

public class BasketLineResult
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }

    public decimal LineTotal { get; set; }
}
