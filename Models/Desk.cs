namespace RestaurantDbPractica.Models;

public partial class Desk
{
    public int DeskId { get; set; }
    public string? Status { get; set; }
    public int? NumberTable { get; set; }
    public int? Amount { get; set; }
    public string? Zone { get; set; }
}