using Microsoft.AspNetCore.Mvc;
using MiniTdb.Web.Models;
using MiniTdb.Web.Services;
using MiniTdb.Web.ViewModels;
using System.Linq;

namespace MiniTdb.Web.Controllers
{
    public class TablesController : Controller
    {
        private readonly DatabaseService _db;

        public TablesController(DatabaseService db) => _db = db;

        public IActionResult Index() => View(_db.GetTables());

        public IActionResult Details(string name)
        {
            var t = _db.Database.GetTable(name);
            if (t == null) return NotFound();
            return View(t); 
        }


        [HttpGet]
        public IActionResult Create() => View(new CreateTableViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateTableViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.TableName))
            {
                ModelState.AddModelError("", "Вкажіть назву таблиці");
                return View(vm);
            }

            var schema = new TableSchema { TableName = vm.TableName };
            foreach (var c in vm.Columns)
            {
                if (string.IsNullOrWhiteSpace(c.Name)) continue;
                var col = new ColumnDefinition
                {
                    Name = c.Name.Trim(),
                    Type = c.Type,
                    IsRequired = c.IsRequired,
                    MaxLength = c.Type == DataType.String ? c.MaxLength : null
                };
                if (c.Type == DataType.Enumeration)
                {
                    var items = (c.EnumCsv ?? "")
                        .Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => s.Length > 0)
                        .Distinct(System.StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    col.AllowedValues = items;
                    if (items.Count == 0)
                        ModelState.AddModelError("", $"Поле '{c.Name}': додайте перелік значень для Enumeration (через ';')");
                }
                schema.Columns.Add(col);
            }

            if (!ModelState.IsValid) return View(vm);

            if (!_db.CreateTable(schema, out var error))
            {
                ModelState.AddModelError("", error ?? "Помилка створення таблиці");
                return View(vm);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(string name)
        {
            var t = _db.Database.GetTable(name);
            if (t == null) return NotFound();
            return View(t);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string name)
        {
            _db.DeleteTable(name);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Projection(string name)
        {
            var t = _db.Database.GetTable(name);
            if (t == null) return NotFound();
            var vm = new ProjectionViewModel
            {
                TableName = name,
                AllColumns = t.Schema.Columns.Select(c => c.Name).ToList()
            };
            return View(vm);
        }
    }
}
