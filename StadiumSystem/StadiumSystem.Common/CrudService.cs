using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;            
using System.Text.Json;

namespace StadiumSystem.Common
{
    public interface ICrudService<T>
    {
        void Create(T element);
        T Read(Guid id);
        IEnumerable<T> ReadAll();
        void Update(T element);
        void Remove(T element);

        // Додаткове завдання
        void Save(string filePath);
        void Load(string filePath);
    }


    public class MemoryCrudService<T> : ICrudService<T> where T : IEntity
    {
        private readonly List<T> _storage = new List<T>();

        public void Create(T element)
        {
            _storage.Add(element);
            Console.WriteLine($"[CRUD] Created object with ID: {element.Id}");
        }

        public T Read(Guid id)
        {
            return _storage.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<T> ReadAll()
        {
            return _storage;
        }

        public void Update(T element)
        {
            var existing = Read(element.Id);
            if (existing != null)
            {
                _storage.Remove(existing);
                _storage.Add(element);
                Console.WriteLine($"[CRUD] Updated object ID: {element.Id}");
            }
        }

        public void Remove(T element)
        {
            var existing = Read(element.Id);
            if (existing != null)
            {
                _storage.Remove(existing);
                Console.WriteLine($"[CRUD] Removed object ID: {element.Id}");
            }
        }

        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            string json = JsonSerializer.Serialize(_storage, options);

            File.WriteAllText(filePath, json);
            Console.WriteLine($"[CRUD] Data saved to {filePath}");
        }

        public void Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"[CRUD] File {filePath} not found.");
                return;
            }

            string json = File.ReadAllText(filePath);

            var items = JsonSerializer.Deserialize<List<T>>(json);

            if (items != null)
            {
                _storage.Clear();       
                _storage.AddRange(items); 
                Console.WriteLine($"[CRUD] Loaded {items.Count} items from {filePath}");
            }
        }
    }
}