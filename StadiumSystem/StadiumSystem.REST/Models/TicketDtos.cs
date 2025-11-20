using System;

namespace StadiumSystem.REST.Models
{
    public class TicketDto
    {
        public Guid Id { get; set; }
        public string EventName { get; set; }
        public double Price { get; set; }
        public string Type { get; set; } 
        public string Details { get; set; } 
    }


    public class CreateTicketDto
    {
        public string EventName { get; set; }
        public double Price { get; set; }
        public bool IsVip { get; set; }

        public string Sector { get; set; }
        public int Row { get; set; }
        public int Seat { get; set; }

        public string LoungeName { get; set; }
    }
}