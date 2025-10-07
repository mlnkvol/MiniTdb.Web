
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using MiniTdb.Web.Services;

namespace MiniTdb.Web.Controllers
{
    public class StorageController : Controller
    {
        private readonly DatabaseService _db;
        public StorageController(DatabaseService db) => _db = db;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save()
        {
            _db.Save();
            TempData["Msg"] = "Базу збережено на диск (AppData/database.json).";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reload()
        {
            _db.Reload();
            TempData["Msg"] = "Базу перезавантажено з диска.";
            return RedirectToAction("Index", "Home");
        }

        // ===== Експорт: скачати JSON у браузер =====
        [HttpGet]
        public IActionResult Download()
        {
            var json = JsonSerializer.Serialize(_db.Database, new JsonSerializerOptions { WriteIndented = true });
            var bytes = Encoding.UTF8.GetBytes(json);
            var fileName = $"{_db.Database.Name}.json";
            return File(bytes, "application/json", fileName);
        }

        // ===== Імпорт: завантажити JSON користувачем =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Файл не вибрано.";
                return RedirectToAction("Index", "Home");
            }

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var json = reader.ReadToEnd();

            try
            {
                var db = JsonSerializer.Deserialize<MiniTdb.Web.Models.Database>(json);
                if (db == null) throw new Exception("Порожній об'єкт БД.");

                _db.ReplaceDatabase(db);

                TempData["Msg"] = $"Імпорт виконано. Поточна база: {db.Name}.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Помилка імпорту: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
