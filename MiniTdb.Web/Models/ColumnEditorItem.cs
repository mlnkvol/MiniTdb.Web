using System.Collections.Generic;
using MiniTdb.Web.Models;

namespace MiniTdb.Web.ViewModels
{
    public class ColumnEditorItem
    {
        public string Name { get; set; } = string.Empty;
        public DataType Type { get; set; }
        public bool IsRequired { get; set; }
        public int? MaxLength { get; set; } // для String
        public string? EnumCsv { get; set; } // AllowedValues як "val1;val2;val3"
    }
}
