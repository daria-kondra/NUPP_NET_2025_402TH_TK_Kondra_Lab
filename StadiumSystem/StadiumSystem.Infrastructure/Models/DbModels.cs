using System;
using System.Collections.Generic;
using StadiumSystem.Common; 

namespace StadiumSystem.Infrastructure.Models
{
    public abstract class TicketModel
    {
        public Guid Id { get; set; }
        public string EventName { get; set; }
        public double Price { get; set; }

        public Guid VisitorId { get; set; }
        public VisitorModel Visitor { get; set; }
    }

    public class StandardTicketModel : TicketModel
    {
        public string Sector { get; set; }
        public int Row { get; set; }
        public int Seat { get; set; }
    }

    public class VipTicketModel : TicketModel
    {
        public string LoungeName { get; set; }
        public string AccessCode { get; set; }
    }

    public class VisitorModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public List<TicketModel> Tickets { get; set; } = new List<TicketModel>();
    }
}