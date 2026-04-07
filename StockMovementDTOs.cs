public sealed class StockMovementCreateDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // entrada | saida | ajuste
    public int Quantity { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public sealed class StockMovementUpdateDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public sealed class StockMovementResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public int? PreviousStock { get; set; }
    public int? NewStock { get; set; }
    public DateTime? CreatedDate { get; set; }
}
