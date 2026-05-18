namespace RestaurantDbPractica.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public DateTime? DateTime { get; set; }

    public string? PaymentStatus { get; set; }

    public string? PaymentMethod { get; set; }

    public int? OrderId { get; set; }

    public decimal? TotalAmount { get; set; }
}