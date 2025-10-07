using Microsoft.AspNetCore.Mvc;
using MiniTdb.Web.Services;
using MiniTdb.Web.ViewModels;
using System;
using System.Linq;

namespace MiniTdb.Web.Controllers
{
    public class RowsController : Controller
    {
        private readonly DatabaseService _db;
        public RowsController(DatabaseService db) => _db = db;

        public IActionResult Index(string table, int page = 1, int pageSize = 25)
        {
            var t = _db.Database.GetTable(table);
            if (t == null) return NotFound();

            var total = t.Rows.Count;
            var items = t.Rows
                .OrderBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Table = t;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            return View(items);
        }

        [HttpGet]
        public IActionResult Create(string table)
        {
            var t = _db.Database.GetTable(table);
            if (t == null) return NotFound();
            var vm = new AddOrEditRowViewModel
            {
                TableName = table,
                Columns = t.Schema.Columns
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AddOrEditRowViewModel vm)
        {
            var (ok, err) = _db.AddRow(vm.TableName, vm.Values);
            if (!ok)
            {
                var t = _db.Database.GetTable(vm.TableName);
                vm.Columns = t?.Schema.Columns ?? vm.Columns;
                ModelState.AddModelError("", err ?? "Помилка додавання");
                return View(vm);
            }
            return RedirectToAction(nameof(Index), new { table = vm.TableName });
        }

        [HttpGet]
        public IActionResult Edit(string table, Guid id)
        {
            var t = _db.Database.GetTable(table);
            if (t == null) return NotFound();
            var row = t.Rows.FirstOrDefault(r => r.Id == id);
            if (row == null) return NotFound();

            var vm = new AddOrEditRowViewModel
            {
                TableName = table,
                RowId = id,
                Columns = t.Schema.Columns
            };
            foreach (var c in t.Schema.Columns)
                vm.Values[c.Name] = row.Cells.TryGetValue(c.Name, out var v) ? v : null;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AddOrEditRowViewModel vm)
        {
            if (vm.RowId == null) return BadRequest();
            var (ok, err) = _db.UpdateRow(vm.TableName, vm.RowId.Value, vm.Values);
            if (!ok)
            {
                var t = _db.Database.GetTable(vm.TableName);
                vm.Columns = t?.Schema.Columns ?? vm.Columns;
                ModelState.AddModelError("", err ?? "Помилка редагування");
                return View(vm);
            }
            return RedirectToAction(nameof(Index), new { table = vm.TableName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string table, Guid id)
        {
            _db.DeleteRow(table, id);
            return RedirectToAction(nameof(Index), new { table });
        }
    }
}
