using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StadiumSystem.Common;

namespace StadiumSystem.ConsoleApp
{
    class Program
    {
        private static readonly object _locker = new object();

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== LAB 2: ASYNC & PARALLEL ===\n");

            string filePath = "async_stadium_data.json";

            ICrudServiceAsync<TicketBase> service = new AsyncCrudService<TicketBase>(filePath);

            Console.WriteLine("1. Starting Parallel Generation of 1000 tickets...");

            Parallel.For(0, 1000, i =>
            {
                var ticket = StandardTicket.CreateNew();

                service.CreateAsync(ticket).Wait();
            });

            Console.WriteLine("Generation finished!");

            var allTickets = await service.ReadAllAsync();

            if (allTickets.Any())
            {
                double minPrice = allTickets.Min(t => t.Price);
                double maxPrice = allTickets.Max(t => t.Price);
                double avgPrice = allTickets.Average(t => t.Price);

                Console.WriteLine($"\n--- STATISTICS ---");
                Console.WriteLine($"Count: {allTickets.Count()}");
                Console.WriteLine($"Min Price: {minPrice:F2}");
                Console.WriteLine($"Max Price: {maxPrice:F2}");
                Console.WriteLine($"Avg Price: {avgPrice:F2}");
            }

            Console.WriteLine("\nSaving to file...");
            await service.SaveAsync();
            Console.WriteLine("Saved successfully.");

            Console.WriteLine("\n--- Pagination Check (Page 1, 5 items) ---");
            var page1 = await service.ReadAllAsync(1, 5);
            foreach (var t in page1)
            {
                Console.WriteLine($"Ticket: {t.EventName} - {t.Price:F2}$");
            }

            Console.WriteLine("\n--- Synchronization Primitives Demo ---");

            DemoLock();

            await DemoSemaphoreAsync();

            Console.WriteLine("\nLab 2 Completed.");
            Console.ReadKey();
        }

        static void DemoLock()
        {
            Console.WriteLine("\n[LOCK DEMO] Starting unsafe counter increment...");
            int counter = 0;

            Parallel.For(0, 10000, i =>
            {
                lock (_locker) /
                {
                    counter++;
                }
            });
            Console.WriteLine($"[LOCK DEMO] Final counter (expected 10000): {counter}");
        }

        static async Task DemoSemaphoreAsync()
        {
            Console.WriteLine("\n[SEMAPHORE DEMO] Limited access simulation (only 2 threads at once)...");

            using var semaphore = new SemaphoreSlim(2, 2);
            var tasks = new List<Task>();

            for (int i = 1; i <= 5; i++)
            {
                int id = i;
                tasks.Add(Task.Run(async () =>
                {
                    Console.WriteLine($"Task {id} waiting to enter...");
                    await semaphore.WaitAsync(); 

                    Console.WriteLine($"Task {id} ENTERED!");
                    await Task.Delay(1000); 

                    Console.WriteLine($"Task {id} LEAVING.");
                    semaphore.Release(); 
                }));
            }

            await Task.WhenAll(tasks);
            Console.WriteLine("[SEMAPHORE DEMO] Finished.");
        }
    }
}