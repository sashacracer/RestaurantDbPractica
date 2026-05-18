namespace RestaurantDbPractica.Models;

public partial class AppUser
{
    public int UserId { get; set; }
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Role { get; set; } = null!;
    public int? ClientId { get; set; }
    public int? WaiterId { get; set; }
}