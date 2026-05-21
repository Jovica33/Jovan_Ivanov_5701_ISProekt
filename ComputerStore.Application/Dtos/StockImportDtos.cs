namespace ComputerStore.Application.Dtos;

public class StockImportItemRequest
{
    public string Name { get; set; } = string.Empty;

    public List<string> Categories { get; set; } = new();

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}

public class StockImportResult
{
    public int ImportedProducts { get; set; }

    public int CreatedProducts { get; set; }

    public int CreatedCategories { get; set; }
}
