using System.Collections.Generic;

namespace MiniTdb.Web.ViewModels
{
    public class CreateTableViewModel
    {
        public string TableName { get; set; } = string.Empty;
        public List<ColumnEditorItem> Columns { get; set; } = new()
        {
            new ColumnEditorItem() // одразу один рядок для зручності
        };
    }
}
