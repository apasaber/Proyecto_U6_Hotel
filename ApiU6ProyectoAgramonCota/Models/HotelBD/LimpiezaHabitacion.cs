using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class LimpiezaHabitacion
{
    public int CleaningId { get; set; }

    public int? RoomId { get; set; }

    public int? EmployeeId { get; set; }

    public DateOnly? CleaningDate { get; set; }

    public virtual Empleado? Employee { get; set; }

    public virtual Habitacione? Room { get; set; }
}
