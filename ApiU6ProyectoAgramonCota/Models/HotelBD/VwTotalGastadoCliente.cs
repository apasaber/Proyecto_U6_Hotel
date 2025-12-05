using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class VwTotalGastadoCliente
{
    public int CostumerId { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public decimal? TotalGastado { get; set; }
}
