using System;
using System.Text.Json.Serialization;

namespace StadiumSystem.Common
{
    public delegate void TicketStatusHandler(string message);

    [JsonDerivedType(typeof(StandardTicket), typeDiscriminator: "std")]
    [JsonDerivedType(typeof(VipTicket), typeDiscriminator: "vip")]
    public abstract class TicketBase : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public double Price { get; set; }
        public string EventName { get; set; }

        public static int TotalTicketsIssued;

        public TicketBase() { }

        static TicketBase()
        {
            TotalTicketsIssued = 0;
        }

        public TicketBase(string eventName, double price)
        {
            EventName = eventName;
            Price = price;
            TotalTicketsIssued++;
        }

        public virtual string GetInfo()
        {
            return $"Event: {EventName}, Price: {Price}";
        }
    }

    public class StandardTicket : TicketBase
    {
        public string Sector { get; set; }
        public int Row { get; set; }
        public int Seat { get; set; }

        public event TicketStatusHandler OnEnter;
        
        public StandardTicket() { }

        public StandardTicket(string eventName, double price, string sector, int row, int seat)
            : base(eventName, price)
        {
            Sector = sector;
            Row = row;
            Seat = seat;
        }

        public void EnterStadium()
        {
            OnEnter?.Invoke($"Visitor entered sector {Sector}, seat {Seat}");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | STD Ticket: {Sector}-{Row}-{Seat}";
        }
    }

    public class VipTicket : TicketBase
    {
        public string LoungeName { get; set; }
        public bool HasFreeDrinks { get; set; }
        public string AccessCode { get; set; }

        public VipTicket() { }

        public VipTicket(string eventName, double price, string lounge)
            : base(eventName, price * 2) 
        {
            LoungeName = lounge;
            HasFreeDrinks = true;
            AccessCode = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
        }

        public static VipTicket CreateGoldPass(string eventName)
        {
            return new VipTicket(eventName, 500, "Gold Lounge");
        }
    }

    public class Visitor : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public Visitor() { }

        public Visitor(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    public static class PriceExtensions
    {
        // Метод расширения
        public static string ToCurrency(this double price)
        {
            return $"{price:F2} USD";
        }
    }
}