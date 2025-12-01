using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace back_end.DTOs
{
    public class CategoriaDTOCrear
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
    }
}