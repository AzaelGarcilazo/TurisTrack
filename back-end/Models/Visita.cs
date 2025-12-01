using System;
using System.Collections.Generic;

namespace back_end.Models;

public partial class Visita
{
    public int Idvisita { get; set; }

    public int Idlugar { get; set; }

    public DateOnly Fechavisita { get; set; }

    public int Cantidadvisitantes { get; set; }

    public virtual LugarTuristico IdlugarNavigation { get; set; } = null!;
}
