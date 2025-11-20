using System;
using System.Threading.Tasks;
using StadiumSystem.Common;
using StadiumSystem.Infrastructure;
using StadiumSystem.Infrastructure.Models;
using StadiumSystem.Infrastructure.Repositories;

namespace StadiumSystem.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== LAB 3: ENTITY FRAMEWORK & SQLITE ===\n");

            var context = new StadiumContext();

            var ticketRepo = new Repository<TicketModel>(context);
            var visitorRepo = new Repository<VisitorModel>(context);

            ICrudServiceAsync<TicketBase> service = new DbTicketService(ticketRepo, visitorRepo);

            Console.WriteLine("Creating tickets...");
            await service.CreateAsync(StandardTicket.CreateNew());
            await service.CreateAsync(VipTicket.CreateGoldPass("DB Concert"));

            Console.WriteLine("Saving to Database...");
            await service.SaveAsync();
            Console.WriteLine("SUCCESS: Saved to SQLite!");

            Console.WriteLine("\nReading from Database:");
            var items = await service.ReadAllAsync();
            foreach (var item in items)
            {
                Console.WriteLine($"[DB] ID: {item.Id} | {item.GetInfo()}");
            }

            Console.ReadKey();
        }
    }
}