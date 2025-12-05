using System;
using System.Collections.Generic;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class Empleado
{
    public int EmployeeId { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? Position { get; set; }

    public DateOnly? EntryDate { get; set; }

    public decimal? Salary { get; set; }

    public virtual ICollection<LimpiezaHabitacion> LimpiezaHabitacions { get; set; } = new List<LimpiezaHabitacion>();

    public virtual ICollection<UsuariosSistema> UsuariosSistemas { get; set; } = new List<UsuariosSistema>();
}
