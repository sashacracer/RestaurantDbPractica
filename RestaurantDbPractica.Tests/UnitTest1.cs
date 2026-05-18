using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;
using Xunit;

namespace RestaurantDbPractica.Tests;

public class RestaurantRequirementTests
{
    // =========================================================
    // Тест-требование 1. Авторизация пользователя
    // =========================================================

    [Fact]
    public void Auth_CorrectLoginAndPassword_ReturnsUser()
    {
        // Arrange
        var users = new List<AppUser>
        {
            new AppUser
            {
                UserId = 1,
                Login = "client",
                Password = HashHelper.HashPassword("Client123!"),
                Role = "client",
                ClientId = 10
            }
        };

        string login = "client";
        string password = "Client123!";
        string hash = HashHelper.HashPassword(password);

        // Act
        var user = users.FirstOrDefault(x =>
            x.Login == login &&
            x.Password == hash);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("client", user!.Role);
        Assert.Equal(10, user.ClientId);
    }

    [Fact]
    public void Auth_WrongPassword_ReturnsNull()
    {
        // Arrange
        var users = new List<AppUser>
        {
            new AppUser
            {
                UserId = 1,
                Login = "client",
                Password = HashHelper.HashPassword("Client123!"),
                Role = "client",
                ClientId = 10
            }
        };

        string login = "client";
        string wrongPassword = "Wrong123!";
        string hash = HashHelper.HashPassword(wrongPassword);

        // Act
        var user = users.FirstOrDefault(x =>
            x.Login == login &&
            x.Password == hash);

        // Assert
        Assert.Null(user);
    }

    // =========================================================
    // Тест-требование 2. Регистрация клиента
    // =========================================================

    [Fact]
    public void Register_ValidClientData_CreatesClientAndAppUser()
    {
        // Arrange
        var clients = new List<Client>();
        var users = new List<AppUser>();

        string name = "Михаил";
        string fullName = "Торговцев Михаил Алексеевич";
        string email = "client@mail.ru";
        string phone = "+79991234567";
        string login = "client1";
        string password = "Client123!";

        // Act
        bool isValid =
            IsEmailValid(email) &&
            IsPhoneValid(phone) &&
            IsPasswordValid(password) &&
            !users.Any(x => x.Login == login);

        Assert.True(isValid);

        var client = new Client
        {
            ClientId = 1,
            Name = name,
            FullName = fullName,
            Email = email,
            Phone = phone,
            Number = phone
        };

        clients.Add(client);

        users.Add(new AppUser
        {
            UserId = 1,
            Login = login,
            Password = HashHelper.HashPassword(password),
            Role = "client",
            ClientId = client.ClientId
        });

        // Assert
        Assert.Single(clients);
        Assert.Single(users);
        Assert.Equal("client", users[0].Role);
        Assert.Equal(client.ClientId, users[0].ClientId);
    }

    [Fact]
    public void Register_InvalidPassword_ReturnsFalse()
    {
        // Arrange
        string password = "client";

        // Act
        bool result = IsPasswordValid(password);

        // Assert
        Assert.False(result);
    }

    // =========================================================
    // Тест-требование 3. Бронирование столика клиентом
    // =========================================================

    [Fact]
    public void ReserveDesk_FreeDesk_CreatesOrderAndChangesDeskStatus()
    {
        // Arrange
        int clientId = 10;

        var desk = new Desk
        {
            DeskId = 1,
            NumberTable = 101,
            Status = "Свободен"
        };

        var orders = new List<Order>();

        // Act
        bool canReserve = CanClientReserveDesk(orders, clientId, desk.DeskId, desk);

        Assert.True(canReserve);

        var order = new Order
        {
            OrderId = 1,
            ClientId = clientId,
            DeskId = desk.DeskId,
            DateTimeOfCreation = DateTime.Now,
            DateTimeOfClosing = null,
            StatusOrderId = 1,
            CommentToOrder = "Бронь клиента"
        };

        orders.Add(order);
        desk.Status = "Забронирован";

        // Assert
        Assert.Single(orders);
        Assert.Equal("Забронирован", desk.Status);
        Assert.Equal(clientId, orders[0].ClientId);
        Assert.Equal(desk.DeskId, orders[0].DeskId);
    }

    [Fact]
    public void ReserveDesk_BusyDesk_ReturnsFalse()
    {
        // Arrange
        int clientId = 10;

        var desk = new Desk
        {
            DeskId = 1,
            NumberTable = 101,
            Status = "Занят"
        };

        var orders = new List<Order>();

        // Act
        bool canReserve = CanClientReserveDesk(orders, clientId, desk.DeskId, desk);

        // Assert
        Assert.False(canReserve);
    }

    // =========================================================
    // Тест-требование 4. Запрет нескольких броней
    // =========================================================

    [Fact]
    public void ReserveDesk_ClientAlreadyHasActiveOrder_ReturnsFalse()
    {
        // Arrange
        int clientId = 10;

        var desk = new Desk
        {
            DeskId = 2,
            NumberTable = 102,
            Status = "Свободен"
        };

        var orders = new List<Order>
        {
            new Order
            {
                OrderId = 1,
                ClientId = clientId,
                DeskId = 1,
                DateTimeOfClosing = null,
                StatusOrderId = 1
            }
        };

        // Act
        bool canReserve = CanClientReserveDesk(orders, clientId, desk.DeskId, desk);

        // Assert
        Assert.False(canReserve);
    }

    [Fact]
    public void ReserveDesk_ClientHasOnlyClosedOrder_ReturnsTrue()
    {
        // Arrange
        int clientId = 10;

        var desk = new Desk
        {
            DeskId = 2,
            NumberTable = 102,
            Status = "Свободен"
        };

        var orders = new List<Order>
        {
            new Order
            {
                OrderId = 1,
                ClientId = clientId,
                DeskId = 1,
                DateTimeOfClosing = DateTime.Now,
                StatusOrderId = 3
            }
        };

        // Act
        bool canReserve = CanClientReserveDesk(orders, clientId, desk.DeskId, desk);

        // Assert
        Assert.True(canReserve);
    }

    // =========================================================
    // Тест-требование 5. Оплата заказа через официанта
    // =========================================================

    [Fact]
    public void Payment_ClientSendsPaymentRequest_CreatesWaitingPayment()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            ClientId = 10,
            DeskId = 1,
            StatusOrderId = 2,
            DateTimeOfClosing = null
        };

        decimal total = 1000m;
        string method = "Карта";

        // Act
        var payment = CreatePaymentRequest(order, total, method);

        // Assert
        Assert.Equal("Ожидает подтверждения", payment.PaymentStatus);
        Assert.Equal("Карта", payment.PaymentMethod);
        Assert.Equal(1000m, payment.TotalAmount);
        Assert.Equal(5, order.StatusOrderId);
        Assert.Null(order.DateTimeOfClosing);
    }

    [Fact]
    public void Payment_WaiterAcceptsPayment_ClosesOrderAndFreesDesk()
    {
        // Arrange
        var desk = new Desk
        {
            DeskId = 1,
            NumberTable = 101,
            Status = "Занят"
        };

        var order = new Order
        {
            OrderId = 1,
            ClientId = 10,
            DeskId = desk.DeskId,
            StatusOrderId = 5,
            DateTimeOfClosing = null
        };

        var payment = new Payment
        {
            PaymentId = 1,
            OrderId = order.OrderId,
            PaymentMethod = "Карта",
            PaymentStatus = "Ожидает подтверждения",
            TotalAmount = 1000m
        };

        // Act
        AcceptPayment(payment, order, desk);

        // Assert
        Assert.Equal("Оплачено", payment.PaymentStatus);
        Assert.NotNull(payment.DateTime);
        Assert.NotNull(order.DateTimeOfClosing);
        Assert.Equal(3, order.StatusOrderId);
        Assert.Equal("Свободен", desk.Status);
    }

    // =========================================================
    // Вспомогательные методы только для тестов
    // =========================================================

    private static bool IsPasswordValid(string password)
    {
        return Regex.IsMatch(password, @"^(?=.*[A-ZА-Я])(?=.*\d)(?=.*[@$!%*?&]).{8,}$");
    }

    private static bool IsEmailValid(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private static bool IsPhoneValid(string phone)
    {
        return Regex.IsMatch(phone, @"^\+7\d{10}$");
    }

    private static bool CanClientReserveDesk(
        List<Order> orders,
        int clientId,
        int deskId,
        Desk desk)
    {
        bool clientAlreadyHasActiveOrder = orders.Any(x =>
            x.ClientId == clientId &&
            x.DateTimeOfClosing == null);

        if (clientAlreadyHasActiveOrder)
            return false;

        bool deskAlreadyHasActiveOrder = orders.Any(x =>
            x.DeskId == deskId &&
            x.DateTimeOfClosing == null);

        if (deskAlreadyHasActiveOrder)
            return false;

        return desk.Status?.Trim().ToLower() == "свободен";
    }

    private static Payment CreatePaymentRequest(Order order, decimal total, string method)
    {
        order.StatusOrderId = 5;

        return new Payment
        {
            PaymentId = 1,
            OrderId = order.OrderId,
            PaymentMethod = method,
            PaymentStatus = "Ожидает подтверждения",
            TotalAmount = total,
            DateTime = DateTime.Now
        };
    }

    private static void AcceptPayment(Payment payment, Order order, Desk desk)
    {
        payment.PaymentStatus = "Оплачено";
        payment.DateTime = DateTime.Now;

        order.DateTimeOfClosing = DateTime.Now;
        order.StatusOrderId = 3;

        desk.Status = "Свободен";
    }
}