using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class VwClientesSobrePromedio
{
    public int CostumerId { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public decimal? PromedioGeneral { get; set; }

    public decimal? GastoCliente { get; set; }
}
