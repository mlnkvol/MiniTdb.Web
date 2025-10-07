using System.Collections.Generic;
using System.Linq;

namespace MiniTdb.Web.Models
{
    public class Database
    {
        public string Name { get; set; } = "DefaultDb";
        public List<Table> Tables { get; set; } = new();

        public Table? GetTable(string tableName) =>
            Tables.FirstOrDefault(t => t.Schema.TableName == tableName);

        public bool RemoveTable(string tableName)
        {
            var tb = GetTable(tableName);
            if (tb == null) return false;
            return Tables.Remove(tb);
        }
    }
}
