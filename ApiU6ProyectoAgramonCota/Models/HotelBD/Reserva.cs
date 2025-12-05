using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class Reserva
{
    public int ReservaId { get; set; }

    public int? CostumerId { get; set; }

    public DateOnly? EntryDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Estate { get; set; }

    public virtual ICollection<Consumo> Consumos { get; set; } = new List<Consumo>();

    public virtual Cliente? Costumer { get; set; }

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
