namespace RestaurantDbPractica.Models;

public partial class OrderComposition
{
    public int OrderComId { get; set; }
    public int? Amount { get; set; }
    public string? CommentToDish { get; set; }
    public int? OrderId { get; set; }
    public int? MenuId { get; set; }
}