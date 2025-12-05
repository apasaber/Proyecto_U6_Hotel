using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class UsuariosSistema
{
    public int UserId { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? Rol { get; set; }

    public int? EmployeeId { get; set; }

    public virtual Empleado? Employee { get; set; }
}
