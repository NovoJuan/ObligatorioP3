using Microsoft.EntityFrameworkCore;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.ValueObjects;

namespace ObligatorioP3.Logica.AccesoDatos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // PRECARGA DE DATOS (SOLO para entidades sin Value Objects)
            // =========================================================================

            // 1. PRECARGAR ROLES (OK - no tienen Value Objects)
            modelBuilder.Entity<Rol>().HasData(
                new Rol("Administrador") { Id = 1 },
                new Rol("Gerente") { Id = 2 },
                new Rol("Empleado") { Id = 3 }
            );

            // 2. PRECARGAR EQUIPOS (OK - no tienen Value Objects)
            modelBuilder.Entity<Equipo>().HasData(
                new Equipo("Desarrollo") { Id = 1 },
                new Equipo("Ventas") { Id = 2 },
                new Equipo("Marketing") { Id = 3 },
                new Equipo("Soporte") { Id = 4 }
            );

            // 3. PRECARGAR TIPOS DE GASTO (OK - no tienen Value Objects)
            modelBuilder.Entity<TipoGasto>().HasData(
                new TipoGasto("Transporte", "Combustible, taxi, pasajes") { Id = 1 },
                new TipoGasto("Alimentación", "Comidas, restaurantes") { Id = 2 },
                new TipoGasto("Materiales", "Insumos de oficina") { Id = 3 },
                new TipoGasto("Suscripciones", "Software, servicios cloud") { Id = 4 },
                new TipoGasto("Hardware", "Equipos informáticos") { Id = 5 },
                new TipoGasto("Capacitación", "Cursos, certificaciones") { Id = 6 },
                new TipoGasto("Eventos", "Conferencias, team building") { Id = 7 },
                new TipoGasto("Comunicaciones", "Internet, teléfono") { Id = 8 },
                new TipoGasto("Hosting", "Servidores, dominios") { Id = 9 },
                new TipoGasto("Otros", "Gastos varios") { Id = 10 }
            );

            // =========================================================================
            // CONFIGURACIONES DE ENTIDADES
            // =========================================================================

            // Configurar Value Objects para Usuario (MANTENER)
            modelBuilder.Entity<Usuario>().OwnsOne(u => u.NombreCompleto, n =>
            {
                n.Property(p => p.Nombre).HasColumnName("Nombre");
                n.Property(p => p.Apellido).HasColumnName("Apellido");
            });

            // Configurar Value Object Email (AGREGAR esta configuración)
            modelBuilder.Entity<Usuario>().OwnsOne(u => u.Email, e =>
            {
                e.Property(p => p.Valor).HasColumnName("Email");
            });

            // Configurar herencia de Pago
            modelBuilder.Entity<Pago>()
                .HasDiscriminator<string>("TipoPago")
                .HasValue<PagoUnico>("Unico")
                .HasValue<PagoRecurrente>("Recurrente");

            // Restricción UNIQUE para TipoGasto
            modelBuilder.Entity<TipoGasto>()
                .HasIndex(t => t.Nombre)
                .IsUnique();

            // Configurar relación Usuario-Rol
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey("RolId")
                .IsRequired();

            // Configurar relación Usuario-Equipo
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Equipo)
                .WithMany()
                .HasForeignKey(u => u.EquipoId)
                .IsRequired();
        
       
            // Configurar precisión para Monto en todas las entidades de pago
            modelBuilder.Entity<Pago>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PagoUnico>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PagoRecurrente>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            
        }
        // DbSets
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<PagoUnico> PagosUnicos { get; set; }
        public DbSet<PagoRecurrente> PagosRecurrentes { get; set; }
        public DbSet<TipoGasto> TiposGasto { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
    }
}