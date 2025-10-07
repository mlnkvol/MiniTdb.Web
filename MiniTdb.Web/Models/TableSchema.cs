using System.Collections.Generic;
using System.Linq;

namespace MiniTdb.Web.Models
{
    public class TableSchema
    {
        public string TableName { get; set; } = string.Empty;
        public List<ColumnDefinition> Columns { get; set; } = new();

        public ColumnDefinition? GetColumn(string name) =>
            Columns.FirstOrDefault(c => c.Name == name);
    }
}
