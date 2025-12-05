using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class Pago
{
    public int PayId { get; set; }

    public int? ReserveId { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateOnly? PayDate { get; set; }

    public int? ServiceId { get; set; }

    public int? ConsumeId { get; set; }

    public virtual Consumo? Consume { get; set; }

    public virtual Reserva? Reserve { get; set; }

    public virtual Servicio? Service { get; set; }
}
