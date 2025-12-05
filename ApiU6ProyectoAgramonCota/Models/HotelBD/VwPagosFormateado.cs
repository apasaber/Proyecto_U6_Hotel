using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class VwPagosFormateado
{
    public int PayId { get; set; }

    public string? Cliente { get; set; }

    public string? Servicio { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? FechaPago { get; set; }
}
