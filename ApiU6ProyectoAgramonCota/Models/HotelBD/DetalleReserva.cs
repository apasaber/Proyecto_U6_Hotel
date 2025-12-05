using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class DetalleReserva
{
    public int DetailId { get; set; }

    public int? ReserveId { get; set; }

    public int? RoomId { get; set; }

    public decimal? NightPrice { get; set; }

    public virtual Reserva? Reserve { get; set; }

    public virtual Habitacione? Room { get; set; }
}
