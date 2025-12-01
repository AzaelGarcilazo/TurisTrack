using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace back_end.DTOs
{
    public class OpinionDTOCrear
    {
        public int Idlugar { get; set; }
        public int Idusuario { get; set; }
        public string? Comentario { get; set; }
        public int Valoracion { get; set; }
    }
}