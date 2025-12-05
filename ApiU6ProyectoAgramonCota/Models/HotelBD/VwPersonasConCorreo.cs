using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class VwPersonasConCorreo
{
    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? Contacto { get; set; }

    public string Tipo { get; set; } = null!;
}
