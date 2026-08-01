using Microsoft.EntityFrameworkCore;

namespace RAC.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Plan>               Planes              => Set<Plan>();
    public DbSet<Inmobiliaria>       Inmobiliarias       => Set<Inmobiliaria>();
    public DbSet<Usuario>            Usuarios            => Set<Usuario>();
    public DbSet<Inquilino>          Inquilinos          => Set<Inquilino>();
    public DbSet<Contrato>           Contratos           => Set<Contrato>();
    public DbSet<Pago>               Pagos               => Set<Pago>();
    public DbSet<Deuda>              Deudas              => Set<Deuda>();
    public DbSet<Juicio>             Juicios             => Set<Juicio>();
    public DbSet<ComentarioPrivado>  ComentariosPrivados => Set<ComentarioPrivado>();
    public DbSet<Zona>               Zonas               => Set<Zona>();
    public DbSet<ForoPost>           ForoPosts           => Set<ForoPost>();
    public DbSet<ForoComentario>     ForoComentarios     => Set<ForoComentario>();
    public DbSet<ChatGrupalMensaje>  ChatGrupalMensajes  => Set<ChatGrupalMensaje>();
    public DbSet<ChatPrivadoMensaje> ChatPrivadoMensajes => Set<ChatPrivadoMensaje>();
    public DbSet<Suscripcion>        Suscripciones       => Set<Suscripcion>();
    public DbSet<BusquedaLog>        BusquedaLogs        => Set<BusquedaLog>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // Índices únicos
        mb.Entity<Inquilino>().HasIndex(i => i.DNI).IsUnique();
        mb.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Inmobiliaria>().HasIndex(i => i.CUIT).IsUnique();

        // ChatPrivadoMensaje — dos FK a Inmobiliaria
        mb.Entity<ChatPrivadoMensaje>()
            .HasOne(c => c.InmobiliariaOrigen)
            .WithMany(i => i.MensajesEnviados)
            .HasForeignKey(c => c.InmobiliariaOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<ChatPrivadoMensaje>()
            .HasOne(c => c.InmobiliariaDestino)
            .WithMany(i => i.MensajesRecibidos)
            .HasForeignKey(c => c.InmobiliariaDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deuda — FK sin cascada para evitar ciclos
        mb.Entity<Deuda>()
            .HasOne(d => d.Inmobiliaria)
            .WithMany()
            .HasForeignKey(d => d.InmobiliariaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Juicio — FK sin cascada
        mb.Entity<Juicio>()
            .HasOne(j => j.Inmobiliaria)
            .WithMany()
            .HasForeignKey(j => j.InmobiliariaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Contrato — FK sin cascada
        mb.Entity<Contrato>()
            .HasOne(c => c.Inmobiliaria)
            .WithMany(i => i.Contratos)
            .HasForeignKey(c => c.InmobiliariaId)
            .OnDelete(DeleteBehavior.Restrict);
        // ForoComentario — evitar múltiples rutas de eliminación en cascada
        mb.Entity<ForoComentario>()
            .HasOne(c => c.Autor)
            .WithMany()
            .HasForeignKey(c => c.AutorId)
            .OnDelete(DeleteBehavior.Restrict);
        // Columnas decimal
        mb.Entity<Plan>().Property(p => p.PrecioMensual).HasColumnType("decimal(18,2)");
        mb.Entity<Contrato>().Property(c => c.MontoAlquiler).HasColumnType("decimal(18,2)");
        mb.Entity<Pago>().Property(p => p.Monto).HasColumnType("decimal(18,2)");
        mb.Entity<Deuda>().Property(d => d.Monto).HasColumnType("decimal(18,2)");

        // Propiedad calculada: no persistir en DB
        mb.Entity<Contrato>().Ignore(c => c.AutorizacionCargada);

        // ── Seed Planes ───────────────────────────────────
        mb.Entity<Plan>().HasData(
            new Plan { Id = 1, Nombre = "Free",    LimiteBusquedasMensuales = 10,  NotificacionesWhatsApp = false, ChatPrivado = false, ForosHabilitados = false, PrecioMensual = 0      },
            new Plan { Id = 2, Nombre = "ProBase", LimiteBusquedasMensuales = 50,  NotificacionesWhatsApp = false, ChatPrivado = true,  ForosHabilitados = true,  PrecioMensual = 5000   },
            new Plan { Id = 3, Nombre = "Pro",     LimiteBusquedasMensuales = 200, NotificacionesWhatsApp = false, ChatPrivado = true,  ForosHabilitados = true,  PrecioMensual = 12000  },
            new Plan { Id = 4, Nombre = "Premium", LimiteBusquedasMensuales = -1,  NotificacionesWhatsApp = true,  ChatPrivado = true,  ForosHabilitados = true,  PrecioMensual = 25000  }
        );

        // ── Seed Zonas ────────────────────────────────────
        mb.Entity<Zona>().HasData(
            new Zona { Id = 1, Nombre = "Buenos Aires - Norte",  Activa = true },
            new Zona { Id = 2, Nombre = "Buenos Aires - Sur",    Activa = true },
            new Zona { Id = 3, Nombre = "Buenos Aires - Oeste",  Activa = true },
            new Zona { Id = 4, Nombre = "CABA",                  Activa = true },
            new Zona { Id = 5, Nombre = "Córdoba",               Activa = true },
            new Zona { Id = 6, Nombre = "Rosario",               Activa = true }
        );
    }
}
