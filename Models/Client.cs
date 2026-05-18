namespace RestaurantDbPractica.Models;

public partial class Client
{
    public int ClientId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Number { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
}