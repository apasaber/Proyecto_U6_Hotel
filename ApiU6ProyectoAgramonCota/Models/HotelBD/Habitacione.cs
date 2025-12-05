using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class Habitacione
{
    public int RoomId { get; set; }

    public int? Number { get; set; }

    public string? Type { get; set; }

    public int? Capacity { get; set; }

    public decimal? NightPrice { get; set; }

    public string? Estate { get; set; }

    public int? CostumerId { get; set; }

    public virtual Cliente? Costumer { get; set; }

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual ICollection<LimpiezaHabitacion> LimpiezaHabitacions { get; set; } = new List<LimpiezaHabitacion>();
}
