using Microsoft.AspNetCore.Mvc;
using MiniTdb.Web.Services;
using MiniTdb.Web.ViewModels;
using System.Linq;

namespace MiniTdb.Web.Controllers
{
    public class ProjectionController : Controller
    {
        private readonly DatabaseService _db;
        public ProjectionController(DatabaseService db) => _db = db;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Preview(ProjectionViewModel vm)
        {
            if (vm.SelectedColumns == null || vm.SelectedColumns.Count == 0)
            {
                ModelState.AddModelError("", "Оберіть щонайменше одну колонку");
                return RedirectToAction("Projection", "Tables", new { name = vm.TableName });
            }
            var proj = _db.Project(vm.TableName, vm.SelectedColumns);
            return View(proj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAsTable(ProjectionViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.NewTableName))
            {
                ModelState.AddModelError("", "Вкажіть назву нової таблиці");
                return RedirectToAction("Projection", "Tables", new { name = vm.TableName });
            }
            if (vm.SelectedColumns == null || vm.SelectedColumns.Count == 0)
            {
                ModelState.AddModelError("", "Оберіть колонки");
                return RedirectToAction("Projection", "Tables", new { name = vm.TableName });
            }

            var (ok, err) = _db.CreateTableFromProjection(vm.TableName, vm.SelectedColumns, vm.NewTableName);
            if (!ok)
            {
                TempData["Error"] = err ?? "Не вдалося створити таблицю з проєкції";
                return RedirectToAction("Projection", "Tables", new { name = vm.TableName });
            }
            return RedirectToAction("Index", "Tables");
        }
    }
}
