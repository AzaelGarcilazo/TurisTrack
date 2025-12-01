using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace back_end.DTOs
{
    public class VisitaDTOCrear
    {
        public int Idlugar { get; set; }
        public DateOnly Fechavisita { get; set; }
        public int Cantidadvisitantes { get; set; }
    }
}