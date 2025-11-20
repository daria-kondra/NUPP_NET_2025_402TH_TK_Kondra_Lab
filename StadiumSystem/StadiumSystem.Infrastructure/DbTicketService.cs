using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StadiumSystem.Common;
using StadiumSystem.Infrastructure.Models;
using StadiumSystem.Infrastructure.Repositories;

namespace StadiumSystem.Infrastructure
{
    public class DbTicketService : ICrudServiceAsync<TicketBase>
    {
        private readonly IRepository<TicketModel> _repository;
        private readonly IRepository<VisitorModel> _visitorRepo;

        public DbTicketService(IRepository<TicketModel> repository, IRepository<VisitorModel> visitorRepo)
        {
            _repository = repository;
            _visitorRepo = visitorRepo;
        }

        public async Task<bool> CreateAsync(TicketBase element)
        {
            var visitor = new VisitorModel { Id = Guid.NewGuid(), Name = "Default User", Email = "test@mail.com" };
            await _visitorRepo.AddAsync(visitor);

            TicketModel dbModel = MapToDb(element);
            dbModel.VisitorId = visitor.Id; 

            await _repository.AddAsync(dbModel);
            return true; 
        }

        public async Task<TicketBase> ReadAsync(Guid id)
        {
            var dbModel = await _repository.GetByIdAsync(id);
            return MapToDomain(dbModel);
        }

        public async Task<IEnumerable<TicketBase>> ReadAllAsync()
        {
            var dbModels = await _repository.GetAllAsync();
            return dbModels.Select(MapToDomain).ToList();
        }

        public async Task<IEnumerable<TicketBase>> ReadAllAsync(int page, int amount)
        {
            var all = await _repository.GetAllAsync();
            return all.Skip((page - 1) * amount).Take(amount).Select(MapToDomain).ToList();
        }

        public async Task<bool> UpdateAsync(TicketBase element)
        {
            var dbModel = await _repository.GetByIdAsync(element.Id);
            if (dbModel == null) return false;

            dbModel.Price = element.Price;
            dbModel.EventName = element.EventName;

            if (element is StandardTicket std && dbModel is StandardTicketModel stdDb)
            {
                stdDb.Sector = std.Sector;
                stdDb.Seat = std.Seat;
            }

            await _repository.Update(dbModel);
            return true;
        }

        public async Task<bool> RemoveAsync(TicketBase element)
        {
            var dbModel = await _repository.GetByIdAsync(element.Id);
            if (dbModel != null)
            {
                await _repository.Delete(dbModel);
                return true;
            }
            return false;
        }

        public async Task<bool> SaveAsync()
        {
            await _repository.SaveChangesAsync();
            return true;
        }

        private TicketModel MapToDb(TicketBase source)
        {
            if (source is StandardTicket s)
            {
                return new StandardTicketModel
                {
                    Id = source.Id,
                    EventName = source.EventName,
                    Price = source.Price,
                    Sector = s.Sector,
                    Row = s.Row,
                    Seat = s.Seat
                };
            }
            if (source is VipTicket v)
            {
                return new VipTicketModel
                {
                    Id = source.Id,
                    EventName = source.EventName,
                    Price = source.Price,
                    LoungeName = v.LoungeName,
                    AccessCode = v.AccessCode
                };
            }
            throw new Exception("Unknown ticket type");
        }

        private TicketBase MapToDomain(TicketModel source)
        {
            if (source == null) return null;

            if (source is StandardTicketModel s)
            {
                return new StandardTicket(s.EventName, s.Price, s.Sector, s.Row, s.Seat) { Id = s.Id };
            }
            if (source is VipTicketModel v)
            {
                return new VipTicket(v.EventName, v.Price / 2, v.LoungeName) { Id = v.Id };
            }
            return null;
        }

        public System.Collections.Generic.IEnumerator<TicketBase> GetEnumerator() => throw new NotImplementedException();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => throw new NotImplementedException();
    }
}