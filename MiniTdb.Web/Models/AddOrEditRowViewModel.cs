using System.Collections.Generic;
using MiniTdb.Web.Models;

namespace MiniTdb.Web.ViewModels
{
    public class AddOrEditRowViewModel
    {
        public string TableName { get; set; } = string.Empty;
        public Dictionary<string, string?> Values { get; set; } = new();
        public List<ColumnDefinition> Columns { get; set; } = new();
        public System.Guid? RowId { get; set; } // null = Create, !null = Edit
    }
}
