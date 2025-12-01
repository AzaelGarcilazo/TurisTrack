using System;
using System.Collections.Generic;

namespace back_end.Models;

public partial class Opinion
{
    public int Idopinion { get; set; }

    public int Idlugar { get; set; }

    public int Idusuario { get; set; }

    public string? Comentario { get; set; }

    public int Valoracion { get; set; }

    public DateTime Fechaopinion { get; set; }

    public virtual LugarTuristico IdlugarNavigation { get; set; } = null!;

    public virtual Usuario IdusuarioNavigation { get; set; } = null!;
}
