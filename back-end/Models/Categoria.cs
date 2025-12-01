using System;
using System.Collections.Generic;

namespace back_end.Models;

public partial class Categoria
{
    public int Idcategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<LugarTuristico> Lugaresturisticos { get; set; } = new List<LugarTuristico>();
}
