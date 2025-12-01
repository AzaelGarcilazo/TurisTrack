using System;
using System.Collections.Generic;

namespace back_end.Models;

public partial class Usuario
{
    public int Idusuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Opinion> Opiniones { get; set; } = new List<Opinion>();
}
