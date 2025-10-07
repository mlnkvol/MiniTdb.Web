using System.Collections.Generic;

namespace MiniTdb.Web.ViewModels
{
    public class ProjectionViewModel
    {
        public string TableName { get; set; } = string.Empty;
        public List<string> AllColumns { get; set; } = new();
        public List<string> SelectedColumns { get; set; } = new();
        public string? NewTableName { get; set; } // якщо хочемо зберегти проєкцію як нову таблицю
    }
}
