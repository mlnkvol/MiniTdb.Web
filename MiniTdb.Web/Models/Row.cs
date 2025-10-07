using System;
using System.Collections.Generic;

namespace MiniTdb.Web.Models
{
    // Зберігаємо значення як словник string->string (нормалізовані рядкові подання)
    public class Row
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Dictionary<string, string?> Cells { get; set; } = new();
    }
}
