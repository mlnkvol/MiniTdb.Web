using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MiniTdb.Web.Models;

namespace MiniTdb.Web.Services
{
    public class StorageService
    {
        private readonly string _dbFile;

        public StorageService(IWebHostEnvironment env)
        {
            Directory.CreateDirectory(Path.Combine(env.ContentRootPath, "AppData"));
            _dbFile = Path.Combine(env.ContentRootPath, "AppData", "database.json");
        }

        public void Save(Database db)
        {
            var json = JsonSerializer.Serialize(db, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_dbFile, json);
        }

        public Database LoadOrCreate(string defaultName = "DefaultDb")
        {
            if (!File.Exists(_dbFile))
                return new Database { Name = defaultName };

            var json = File.ReadAllText(_dbFile);
            var db = JsonSerializer.Deserialize<Database>(json);
            return db ?? new Database { Name = defaultName };
        }
    }
}
