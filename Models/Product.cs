using System;
using System.Collections.Generic;

namespace DepositoBackend.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Sku { get; set; }

    public string? Supplier { get; set; }

    public string? Category { get; set; }

    public string? Unit { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? SalePrice { get; set; }

    public int? CurrentStock { get; set; }

    public int? MinStock { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
