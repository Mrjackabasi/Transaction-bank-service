using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace queiz.DATA
{
    public class FileStorage<T> : IStorage<T>
    {
        private readonly string _filepath;

        public FileStorage(string fileName)
        {
            _filepath = fileName;
        }
        public List<T> GetAll()
        {
            if (string.IsNullOrWhiteSpace(_filepath) || !File.Exists(_filepath))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(_filepath);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public void save(List<T> Entity)
        {
            string? directory = Path.GetDirectoryName(_filepath);
            if(!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json=JsonSerializer.Serialize(Entity,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_filepath, json);
        }
    }
}
