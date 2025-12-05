using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class VwTotalPagosPorCliente
{
    public int CostumerId { get; set; }

    public string? Cliente { get; set; }

    public decimal? TotalPagado { get; set; }

    public int? NumeroPagos { get; set; }
}
