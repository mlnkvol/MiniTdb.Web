using System.Collections.Generic;

namespace MiniTdb.Web.Models
{
    public class ColumnDefinition
    {
        public string Name { get; set; } = string.Empty;
        public DataType Type { get; set; }

        // Для Enumeration: дозв. значення
        public List<string> AllowedValues { get; set; } = new();

        // Дрібні обмеження
        public bool IsRequired { get; set; } = false;
        public int? MaxLength { get; set; } // для String/Char (Char=1 фіксовано)
    }
}
