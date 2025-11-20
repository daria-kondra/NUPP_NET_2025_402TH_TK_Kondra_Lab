using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace StadiumSystem.Common
{
    public class AsyncCrudService<T> : ICrudServiceAsync<T> where T : IEntity
    {
        private readonly List<T> _storage = new List<T>();
        private readonly string _filePath;

        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public AsyncCrudService(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                _storage.Add(element);
                return true;
            }
            finally
            {
                _semaphore.Release(); 
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _storage.FirstOrDefault(x => x.Id == id);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {    
                return new List<T>(_storage);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            await _semaphore.WaitAsync();
            try
            {
                return _storage
                    .Skip((page - 1) * amount)
                    .Take(amount)
                    .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                var existingIndex = _storage.FindIndex(x => x.Id == element.Id);
                if (existingIndex != -1)
                {
                    _storage[existingIndex] = element;
                    return true;
                }
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> RemoveAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                var item = _storage.FirstOrDefault(x => x.Id == element.Id);
                if (item != null)
                {
                    return _storage.Remove(item);
                }
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> SaveAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                using (FileStream fs = File.Create(_filePath))
                {
                    await JsonSerializer.SerializeAsync(fs, _storage, options);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving: {ex.Message}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            lock (_storage) 
            {
                return new List<T>(_storage).GetEnumerator();
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}