using System;
using System.Collections.Generic;

namespace back_end.Models;

public partial class LugarTuristico
{
    public int Idlugar { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal? Precioentrada { get; set; }

    public string? Direccion { get; set; }

    public decimal Latitud { get; set; }

    public decimal Longitud { get; set; }

    public string? Imagen { get; set; }

    public int Idcategoria { get; set; }

    public virtual Categoria IdcategoriaNavigation { get; set; } = null!;

    public virtual ICollection<Opinion> Opiniones { get; set; } = new List<Opinion>();

    public virtual ICollection<Visita> Visita { get; set; } = new List<Visita>();
}
