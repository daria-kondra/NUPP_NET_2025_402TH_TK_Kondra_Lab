using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StadiumSystem.Common;
using StadiumSystem.Infrastructure.Models;
using StadiumSystem.Infrastructure.Repositories;

namespace StadiumSystem.Infrastructure
{
    public class DbVisitorService : ICrudServiceAsync<Visitor>
    {
        private readonly IRepository<VisitorModel> _repo;

        public DbVisitorService(IRepository<VisitorModel> repo)
        {
            _repo = repo;
        }

        public async Task<bool> CreateAsync(Visitor element)
        {
            var model = new VisitorModel
            {
                Id = element.Id,
                Name = element.Name,
                Email = element.Email
            };
            await _repo.AddAsync(model);
            return true;
        }

        public async Task<Visitor> ReadAsync(Guid id)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return null;
            return new Visitor(model.Name, 0) { Id = model.Id, Email = model.Email };
        }

        public async Task<IEnumerable<Visitor>> ReadAllAsync()
        {
            var all = await _repo.GetAllAsync();
            var list = new List<Visitor>();
            foreach (var item in all)
            {
                list.Add(new Visitor(item.Name, 0) { Id = item.Id, Email = item.Email });
            }
            return list;
        }

        public Task<IEnumerable<Visitor>> ReadAllAsync(int page, int amount) => throw new NotImplementedException();
        public Task<bool> UpdateAsync(Visitor element) => throw new NotImplementedException();
        public Task<bool> RemoveAsync(Visitor element) => throw new NotImplementedException();

        public async Task<bool> SaveAsync()
        {
            await _repo.SaveChangesAsync();
            return true;
        }

        public IEnumerator<Visitor> GetEnumerator() => throw new NotImplementedException();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => throw new NotImplementedException();
    }
}