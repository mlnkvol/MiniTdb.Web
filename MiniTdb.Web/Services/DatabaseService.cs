
using System;
using System.Collections.Generic;
using System.Linq;
using MiniTdb.Web.Models;

namespace MiniTdb.Web.Services
{

    public class DatabaseService
    {
        private readonly ValidationService _validator;
        private readonly StorageService _storage;

        public Database Database { get; private set; }

        public DatabaseService(ValidationService validator, StorageService storage)
        {
            _validator = validator;
            _storage = storage;
            Database = _storage.LoadOrCreate();
        }

        public void CreateDatabase(string name)
        {
            Database = new Database { Name = name };
            _storage.Save(Database);
        }

        public void Save() => _storage.Save(Database);
        public void Reload() => Database = _storage.LoadOrCreate(Database.Name);

        public void ReplaceDatabase(Database newDb)
        {
            if (newDb == null) throw new ArgumentNullException(nameof(newDb));

            Database = newDb;
            _storage.Save(Database);
        }

        public IEnumerable<Table> GetTables() => Database.Tables;

        public bool CreateTable(TableSchema schema, out string? error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(schema.TableName))
            {
                error = "Назва таблиці порожня";
                return false;
            }
            if (Database.GetTable(schema.TableName) != null)
            {
                error = "Така таблиця вже існує";
                return false;
            }
            if (schema.Columns.Count == 0)
            {
                error = "Таблиця повинна містити щонайменше один стовпець";
                return false;
            }

            var dup = schema.Columns
                .GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1);
            if (dup != null)
            {
                error = $"Назва поля '{dup.Key}' дублюється";
                return false;
            }

            foreach (var c in schema.Columns.Where(c => c.Type == DataType.Char))
                c.MaxLength = 1;

            Database.Tables.Add(new Table { Schema = schema, Rows = new List<Row>() });
            _storage.Save(Database);
            return true;
        }

        public bool DeleteTable(string tableName)
        {
            var ok = Database.RemoveTable(tableName);
            if (ok) _storage.Save(Database);
            return ok;
        }

        public (bool ok, string? error) AddRow(string tableName, Dictionary<string, string?> inputs)
        {
            var table = Database.GetTable(tableName);
            if (table == null) return (false, "Таблицю не знайдено");

            var newRow = new Row();
            foreach (var col in table.Schema.Columns)
            {
                inputs.TryGetValue(col.Name, out var val);
                var (ok, normalized, err) = _validator.ValidateValue(val, col);
                if (!ok) return (false, err);
                newRow.Cells[col.Name] = normalized;
            }

            table.Rows.Add(newRow);
            _storage.Save(Database);
            return (true, null);
        }

        public (bool ok, string? error) UpdateRow(string tableName, Guid id, Dictionary<string, string?> inputs)
        {
            var table = Database.GetTable(tableName);
            if (table == null) return (false, "Таблицю не знайдено");

            var row = table.Rows.FirstOrDefault(r => r.Id == id);
            if (row == null) return (false, "Рядок не знайдено");

            foreach (var col in table.Schema.Columns)
            {
                inputs.TryGetValue(col.Name, out var val);
                var (ok, normalized, err) = _validator.ValidateValue(val, col);
                if (!ok) return (false, err);
                row.Cells[col.Name] = normalized;
            }

            _storage.Save(Database);
            return (true, null);
        }

        public bool DeleteRow(string tableName, Guid id)
        {
            var table = Database.GetTable(tableName);
            if (table == null) return false;

            var row = table.Rows.FirstOrDefault(r => r.Id == id);
            if (row == null) return false;

            table.Rows.Remove(row);
            _storage.Save(Database);
            return true;
        }

        public Table Project(string tableName, List<string> selectedColumns, string? newTableName = null)
        {
            var table = Database.GetTable(tableName)
                        ?? throw new InvalidOperationException("Таблицю не знайдено");

            if (selectedColumns == null || selectedColumns.Count == 0)
                throw new ArgumentException("Список обраних колонок порожній", nameof(selectedColumns));

            var cols = table.Schema.Columns
                .Where(c => selectedColumns.Contains(c.Name))
                .ToList();

            var projSchema = new TableSchema
            {
                TableName = newTableName ?? $"{table.Schema.TableName}_proj",
                Columns = cols
            };

            var proj = new Table { Schema = projSchema, Rows = new List<Row>() };

            foreach (var r in table.Rows)
            {
                var nr = new Row { Id = r.Id };
                foreach (var c in cols)
                    nr.Cells[c.Name] = r.Cells.TryGetValue(c.Name, out var v) ? v : null;
                proj.Rows.Add(nr);
            }

            return proj;
        }

        public (bool ok, string? error) CreateTableFromProjection(
            string sourceTable,
            List<string> selectedColumns,
            string newTableName)
        {

            var proj = Project(sourceTable, selectedColumns, newTableName);

            if (!CreateTable(proj.Schema, out var err))
                return (false, err);

            var created = Database.GetTable(newTableName);
            if (created == null)
                return (false, "Не вдалося знайти нову таблицю після створення");

            created.Rows = proj.Rows;

            _storage.Save(Database);
            return (true, null);
        }
    }
}
