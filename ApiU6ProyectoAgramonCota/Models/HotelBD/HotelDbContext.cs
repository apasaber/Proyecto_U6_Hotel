using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ApiU6ProyectoAgramonCota.Models.HotelBD;

public partial class HotelDbContext : DbContext
{
    public HotelDbContext()
    {
    }

    public HotelDbContext(DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Consumo> Consumos { get; set; }

    public virtual DbSet<DetalleReserva> DetalleReservas { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Habitacione> Habitaciones { get; set; }

    public virtual DbSet<LimpiezaHabitacion> LimpiezaHabitacions { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<UsuariosSistema> UsuariosSistemas { get; set; }

    public virtual DbSet<VwClientesSinPago> VwClientesSinPagos { get; set; }

    public virtual DbSet<VwClientesSobrePromedio> VwClientesSobrePromedios { get; set; }

    public virtual DbSet<VwPagosFormateado> VwPagosFormateados { get; set; }

    public virtual DbSet<VwPersonasConCorreo> VwPersonasConCorreos { get; set; }

    public virtual DbSet<VwTotalGastadoCliente> VwTotalGastadoClientes { get; set; }

    public virtual DbSet<VwTotalPagosPorCliente> VwTotalPagosPorClientes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:dbHotel");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.CostumerId).HasName("PK__clientes__1CEE368D3F1C571E");

            entity.ToTable("clientes");

            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.IneOrPassport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ineOrPassport");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telephone");
        });

        modelBuilder.Entity<Consumo>(entity =>
        {
            entity.HasKey(e => e.ConsumeId).HasName("PK__Consumos__283767886832C428");

            entity.Property(e => e.ConsumeId).HasColumnName("consumeID");
            entity.Property(e => e.ConsumeDate).HasColumnName("consumeDate");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.ReserveId).HasColumnName("reserveID");
            entity.Property(e => e.ServiceId).HasColumnName("serviceID");

            entity.HasOne(d => d.Reserve).WithMany(p => p.Consumos)
                .HasForeignKey(d => d.ReserveId)
                .HasConstraintName("FK__Consumos__reserv__72C60C4A");

            entity.HasOne(d => d.Service).WithMany(p => p.Consumos)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK__Consumos__servic__73BA3083");
        });

        modelBuilder.Entity<DetalleReserva>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__detalleR__83077839D015A5BE");

            entity.ToTable("detalleReserva");

            entity.Property(e => e.DetailId).HasColumnName("detailID");
            entity.Property(e => e.NightPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("nightPrice");
            entity.Property(e => e.ReserveId).HasColumnName("reserveID");
            entity.Property(e => e.RoomId).HasColumnName("roomID");

            entity.HasOne(d => d.Reserve).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.ReserveId)
                .HasConstraintName("FK__detalleRe__reser__693CA210");

            entity.HasOne(d => d.Room).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.RoomId)
                .HasConstraintName("FK__detalleRe__roomI__6A30C649");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__empleado__C134C9A18270B019");

            entity.ToTable("empleados");

            entity.Property(e => e.EmployeeId).HasColumnName("employeeID");
            entity.Property(e => e.EntryDate).HasColumnName("entryDate");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("position");
            entity.Property(e => e.Salary)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salary");
        });

        modelBuilder.Entity<Habitacione>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PK__habitaci__6C3BF5DE20FB20F9");

            entity.ToTable("habitaciones");

            entity.Property(e => e.RoomId).HasColumnName("roomID");
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.Estate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estate");
            entity.Property(e => e.NightPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("nightPrice");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.Costumer).WithMany(p => p.Habitaciones)
                .HasForeignKey(d => d.CostumerId)
                .HasConstraintName("FK__habitacio__costu__6383C8BA");
        });

        modelBuilder.Entity<LimpiezaHabitacion>(entity =>
        {
            entity.HasKey(e => e.CleaningId).HasName("PK__Limpieza__33E7AB410A86F5C1");

            entity.ToTable("LimpiezaHabitacion");

            entity.Property(e => e.CleaningId).HasColumnName("cleaningID");
            entity.Property(e => e.CleaningDate).HasColumnName("cleaningDate");
            entity.Property(e => e.EmployeeId).HasColumnName("employeeID");
            entity.Property(e => e.RoomId).HasColumnName("roomID");

            entity.HasOne(d => d.Employee).WithMany(p => p.LimpiezaHabitacions)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__LimpiezaH__emplo__6E01572D");

            entity.HasOne(d => d.Room).WithMany(p => p.LimpiezaHabitacions)
                .HasForeignKey(d => d.RoomId)
                .HasConstraintName("FK__LimpiezaH__roomI__6D0D32F4");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.PayId).HasName("PK__Pagos__082E8AE31681837B");

            entity.Property(e => e.PayId).HasColumnName("payID");
            entity.Property(e => e.ConsumeId).HasColumnName("consumeID");
            entity.Property(e => e.PayDate).HasColumnName("payDate");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("paymentMethod");
            entity.Property(e => e.ReserveId).HasColumnName("reserveID");
            entity.Property(e => e.ServiceId).HasColumnName("serviceID");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("totalAmount");

            entity.HasOne(d => d.Consume).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.ConsumeId)
                .HasConstraintName("FK__Pagos__consumeID__787EE5A0");

            entity.HasOne(d => d.Reserve).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.ReserveId)
                .HasConstraintName("FK__Pagos__reserveID__76969D2E");

            entity.HasOne(d => d.Service).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK__Pagos__serviceID__778AC167");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.ReservaId).HasName("PK__reservas__516D8009C2068BAF");

            entity.ToTable("reservas");

            entity.Property(e => e.ReservaId).HasColumnName("reservaID");
            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.EndDate).HasColumnName("endDate");
            entity.Property(e => e.EntryDate).HasColumnName("entryDate");
            entity.Property(e => e.Estate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estate");

            entity.HasOne(d => d.Costumer).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.CostumerId)
                .HasConstraintName("FK__reservas__costum__66603565");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Servicio__4550733F207F93E4");

            entity.Property(e => e.ServiceId).HasColumnName("serviceID");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
        });

        modelBuilder.Entity<UsuariosSistema>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__usuarios__CB9A1CFF9F6E1E84");

            entity.ToTable("usuarios_sistema");

            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.EmployeeId).HasColumnName("employeeID");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("rol");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.Employee).WithMany(p => p.UsuariosSistemas)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__usuarios___emplo__60A75C0F");
        });

        modelBuilder.Entity<VwClientesSinPago>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwClientesSinPagos");

            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<VwClientesSobrePromedio>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ClientesSobrePromedio");

            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.GastoCliente).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PromedioGeneral).HasColumnType("decimal(38, 6)");
        });

        modelBuilder.Entity<VwPagosFormateado>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwPagosFormateados");

            entity.Property(e => e.Cliente)
                .HasMaxLength(201)
                .IsUnicode(false);
            entity.Property(e => e.FechaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PayId).HasColumnName("payID");
            entity.Property(e => e.Servicio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("totalAmount");
        });

        modelBuilder.Entity<VwPersonasConCorreo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwPersonasConCorreo");

            entity.Property(e => e.Contacto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Tipo)
                .HasMaxLength(8)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwTotalGastadoCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwTotalGastadoCliente");

            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.TotalGastado).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<VwTotalPagosPorCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_TotalPagosPorCliente");

            entity.Property(e => e.Cliente)
                .HasMaxLength(201)
                .IsUnicode(false);
            entity.Property(e => e.CostumerId).HasColumnName("costumerID");
            entity.Property(e => e.TotalPagado).HasColumnType("decimal(38, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
