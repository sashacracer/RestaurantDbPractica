namespace RestaurantDbPractica.Models;

public partial class Order
{
    public int OrderId { get; set; }
    public DateTime? DateTimeOfCreation { get; set; }
    public DateTime? DateTimeOfClosing { get; set; }
    public string? CommentToOrder { get; set; }
    public int? DeskId { get; set; }
    public int? StatusOrderId { get; set; }
    public int? ClientId { get; set; }
    public int? WaiterId { get; set; }
}