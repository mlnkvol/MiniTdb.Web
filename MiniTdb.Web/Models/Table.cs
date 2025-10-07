using System.Collections.Generic;

namespace MiniTdb.Web.Models
{
    public class Table
    {
        public TableSchema Schema { get; set; } = new();
        public List<Row> Rows { get; set; } = new();
    }
}
