using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class Consumo
{
    public int ConsumeId { get; set; }

    public int? ReserveId { get; set; }

    public int? ServiceId { get; set; }

    public int? Count { get; set; }

    public DateOnly? ConsumeDate { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual Reserva? Reserve { get; set; }

    public virtual Servicio? Service { get; set; }
}
