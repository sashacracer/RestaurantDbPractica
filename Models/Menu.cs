namespace RestaurantDbPractica.Models;

public partial class Menu
{
    public int MenuId { get; set; }
    public string? Description { get; set; }
    public string? Title { get; set; }
    public int? Caloric { get; set; }
    public decimal? Price { get; set; }
    public int? CookingTime { get; set; }
}