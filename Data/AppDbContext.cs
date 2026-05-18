using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Data;

public partial class AppDbContext : DbContext
{
    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Desk> Desks { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderComposition> OrderCompositions { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<StatusOrder> StatusOrders { get; set; }

    public virtual DbSet<Waiter> Waiters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(
            "Server=10.211.55.2,1433;Database=RestaurantDB;User Id=sa;Password=StrongPass123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("AppUser");

            entity.Property(e => e.UserId)
                .HasColumnName("User_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Login)
                .HasMaxLength(50);

            entity.Property(e => e.Password)
                .HasMaxLength(100);

            entity.Property(e => e.Role)
                .HasMaxLength(30);

            entity.Property(e => e.ClientId)
                .HasColumnName("Client_id");

            entity.Property(e => e.WaiterId)
                .HasColumnName("Waiter_id");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Client", tb => tb.HasTrigger("ClientDeleteTrigger"));

            entity.HasKey(e => e.ClientId);

            entity.ToTable("Client");

            entity.Property(e => e.ClientId)
                .HasColumnName("Client_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.FullName)
                .HasColumnName("Full_Name")
                .HasMaxLength(100);

            entity.Property(e => e.Phone)
                .HasColumnName("Phone")
                .HasMaxLength(20);

            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100);
        });
            
        modelBuilder.Entity<Desk>(entity =>
        {
            entity.HasKey(e => e.DeskId);

            entity.ToTable("Desk");

            entity.Property(e => e.DeskId)
                .HasColumnName("Desk_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Status)
                .HasColumnName("status");

            entity.Property(e => e.NumberTable)
                .HasColumnName("numberTable");

            entity.Property(e => e.Amount)
                .HasColumnName("amount");

            entity.Property(e => e.Zone)
                .HasColumnName("zone");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId);

            entity.ToTable("Menu");

            entity.Property(e => e.MenuId)
                .HasColumnName("Menu_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Title)
                .HasColumnName("title");

            entity.Property(e => e.Description)
                .HasColumnName("description");

            entity.Property(e => e.Caloric)
                .HasColumnName("caloric");

            entity.Property(e => e.Price)
                .HasColumnName("price")
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CookingTime)
                .HasColumnName("cooking_time");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);

            entity.ToTable("Order");

            entity.Property(e => e.OrderId)
                .HasColumnName("Order_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.DateTimeOfCreation)
                .HasColumnName("date_time_of_creation");

            entity.Property(e => e.DateTimeOfClosing)
                .HasColumnName("date_time_of_closing");

            entity.Property(e => e.CommentToOrder)
                .HasColumnName("comment_to_order");

            entity.Property(e => e.DeskId)
                .HasColumnName("Desk_id");

            entity.Property(e => e.StatusOrderId)
                .HasColumnName("statusOrder_id");

            entity.Property(e => e.ClientId)
                .HasColumnName("Client_id");

            entity.Property(e => e.WaiterId)
                .HasColumnName("Waiter_id");
        });

        modelBuilder.Entity<OrderComposition>(entity =>
        {
            entity.HasKey(e => e.OrderComId);

            entity.ToTable("Order_Composition");

            entity.Property(e => e.OrderComId)
                .HasColumnName("OrderCom_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Amount)
                .HasColumnName("amount");

            entity.Property(e => e.CommentToDish)
                .HasColumnName("comment_to_dish");

            entity.Property(e => e.OrderId)
                .HasColumnName("Order_id");

            entity.Property(e => e.MenuId)
                .HasColumnName("Menu_id");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.ToTable("Payment");

            entity.Property(e => e.PaymentId)
                .HasColumnName("Payment_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.DateTime)
                .HasColumnName("dateTime");

            entity.Property(e => e.PaymentStatus)
                .HasColumnName("paymentStatus");

            entity.Property(e => e.PaymentMethod)
                .HasColumnName("paymentMethod");

            entity.Property(e => e.OrderId)
                .HasColumnName("Order_id");

            entity.Property(e => e.TotalAmount)
                .HasColumnName("TotalAmount")
                .HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<StatusOrder>(entity =>
        {
            entity.HasKey(e => e.StatusOrderId);

            entity.ToTable("Status_Order");

            entity.Property(e => e.StatusOrderId)
                .HasColumnName("statusOrder_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Title)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Waiter>(entity =>
        {
            entity.HasKey(e => e.WaiterId);

            entity.ToTable("Waiter");

            entity.Property(e => e.WaiterId)
                .HasColumnName("Waiter_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnName("name");

            entity.Property(e => e.Number)
                .HasColumnName("number");

            entity.Property(e => e.Change)
                .HasColumnName("change");
        });
    }
}