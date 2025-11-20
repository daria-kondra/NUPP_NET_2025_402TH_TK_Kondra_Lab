using System;
using StadiumSystem.Common;

namespace StadiumSystem.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== STADIUM SYSTEM DEMO ===\n");

            ICrudService<TicketBase> ticketService = new MemoryCrudService<TicketBase>();

            var ticket1 = new StandardTicket("Final Match", 50.0, "A", 10, 15);

            ticket1.OnEnter += (msg) => Console.WriteLine($"[EVENT LOG]: {msg}");

            var ticket2 = VipTicket.CreateGoldPass("Final Match");

            ticketService.Create(ticket1);
            ticketService.Create(ticket2);

            Console.WriteLine("\n--- Reading All Tickets ---");
            foreach (var t in ticketService.ReadAll())
            {
                Console.WriteLine($"ID: {t.Id} | {t.GetInfo()} | Cost: {t.Price.ToCurrency()}");
            }

            Console.WriteLine("\n--- Testing Event ---");
            ticket1.EnterStadium();

            Console.WriteLine($"\nTotal tickets created globally: {TicketBase.TotalTicketsIssued}");

            Console.WriteLine("\n--- Testing Update ---");
            ticket1.Price = 75.0;
            ticketService.Update(ticket1);

            var updatedTicket = ticketService.Read(ticket1.Id);
            Console.WriteLine($"Updated Price: {updatedTicket.Price.ToCurrency()}");

            Console.WriteLine("\n--- Testing Remove ---");
            ticketService.Remove(ticket2);
            Console.WriteLine($"Count after remove: {((MemoryCrudService<TicketBase>)ticketService).ReadAll().Count()}");

            Console.WriteLine("\n--- Testing Save/Load ---");
            string fileName = "stadium_data.json";

            ticketService.Save(fileName);

            ticketService.Remove(ticket1);
            Console.WriteLine($"Count after manual remove: {ticketService.ReadAll().Count()}"); 

            ticketService.Load(fileName);

            Console.WriteLine($"Count after LOAD: {ticketService.ReadAll().Count()}"); 

            foreach (var t in ticketService.ReadAll())
            {
                Console.WriteLine($"Loaded ID: {t.Id} | {t.EventName}");
            }

            Console.WriteLine("\nEnd of Lab Work.");
            Console.ReadKey();
        }
    }
}