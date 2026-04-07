using System;
using System.Collections.Generic;

namespace DepositoBackend.Models;

public partial class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Type { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public int? PreviousStock { get; set; }

    public int? NewStock { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Product Product { get; set; } = null!;
}
