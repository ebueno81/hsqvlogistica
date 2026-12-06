using HsqvLogistica.Models.DTOs.Reportes;
using HsqvLogistica.Models.Entities.Store;
using Microsoft.EntityFrameworkCore;

namespace HsqvLogistica.Data;

public partial class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Almacen> Almacens { get; set; }

    public virtual DbSet<Articulo> Articulos { get; set; }

    public virtual DbSet<Configuracion> Configuracions { get; set; }

    public virtual DbSet<DocumentoAdjunto> DocumentoAdjuntos { get; set; }

    public virtual DbSet<GarantiaDetalle> GarantiaDetalles { get; set; }

    public virtual DbSet<FacturaServicio> FacturaServicios { get; set; }

    public virtual DbSet<FacturaServicioDetalle> FacturaServicioDetalles { get; set; }

    public virtual DbSet<Garantium> Garantia { get; set; }

    public virtual DbSet<Linea> Lineas { get; set; }

    public virtual DbSet<Motivo> Motivos { get; set; }

    public virtual DbSet<Movimiento> Movimientos { get; set; }

    public virtual DbSet<MovimientoDetalle> MovimientoDetalles { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<PedidoDetalle> PedidoDetalles { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<ReporteKardexDto> ReporteKardex { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReporteKardexDto>(entity =>
        {
            entity.HasNoKey();

            entity.ToView(null);
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Almacen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Almacen__3214EC07DAF2A424");

            entity.ToTable("Almacen");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Articulo__3214EC07953AB1D3");

            entity.ToTable("Articulo");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Detalles)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.PrecioMn).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUs).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RutaImagen)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Stock).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StockFijo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdLineaNavigation).WithMany(p => p.Articulos)
                .HasForeignKey(d => d.IdLinea)
                .HasConstraintName("FK_Articulo_Linea");
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Configur__3214EC07A89A1544");

            entity.ToTable("Configuracion");

            entity.HasIndex(e => e.Codigo, "IX_Configuracion_Codigo").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Valor)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentoAdjunto>(entity =>
        {
            entity.ToTable("DocumentoAdjunto");

            entity.HasIndex(e => new { e.Proceso, e.IdRegistro, e.Activo, e.Estado }, "IX_DocumentoAdjunto_ProcesoRegistro");

            entity.HasIndex(e => new { e.Proveedor, e.IdArchivoExterno }, "UX_DocumentoAdjunto_ArchivoExterno")
                .IsUnique()
                .HasFilter("([IdArchivoExterno] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("P")
                .IsFixedLength();
            entity.Property(e => e.Extension)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IdArchivoExterno).HasMaxLength(255);
            entity.Property(e => e.NombreAlmacenado).HasMaxLength(255);
            entity.Property(e => e.NombreOriginal).HasMaxLength(255);
            entity.Property(e => e.Proceso)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Proveedor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("GOOGLE_DRIVE");
            entity.Property(e => e.RutaExterna).HasMaxLength(1000);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("OTRO");
            entity.Property(e => e.TipoMime)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GarantiaDetalle>(entity =>
        {
            entity.ToTable("GarantiaDetalle");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Detalles)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.GarantiaDetalles)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GarantiaDetalle_Articulo");
        });


        modelBuilder.Entity<FacturaServicio>(entity =>
        {
            entity.ToTable("FacturaServicio");

            entity.HasKey(e => e.Id)
                .HasName("PK_GarantiaFactura");

            // Número de factura
            entity.HasIndex(e => e.NroFactura,
                "UX_GarantiaFactura_NroFactura")
                .IsUnique();

            entity.Property(e => e.NroFactura)
                .HasMaxLength(40)
                .IsRequired();

            // Fecha de emisión
            entity.Property(e => e.FechaFactura)
                .HasColumnType("date");

            // Moneda: MN / US
            entity.Property(e => e.Moneda)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("MN");

            // Importe total
            entity.Property(e => e.ImporteTotal)
                .HasColumnType("decimal(18, 2)");

            // Estado de facturación
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("R");

            entity.Property(e => e.EstadoPago)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("P");

            // Observaciones
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500);

            // Auditoría
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime2(7)")
                .HasDefaultValueSql("(sysdatetime())");

            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(100);

            entity.Property(e => e.FechaModifica)
                .HasColumnType("datetime2(7)");
        });



        modelBuilder.Entity<FacturaServicioDetalle>(entity =>
        {
            entity.ToTable("FacturaServicioDetalle");

            entity.HasKey(e => e.Id)
                .HasName("PK_GarantiaFacturaDetalle");

            // ========================================
            // IDENTIFICACIÓN DE LA OPERACIÓN
            // ========================================

            entity.Property(e => e.CodOperacion)
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.IdOperacion)
                .IsRequired();

            // ========================================
            // IMPORTE DEL SERVICIO
            // ========================================

            entity.Property(e => e.ImporteServicio)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Activo)
                .HasDefaultValue(true);

            // ========================================
            // ÍNDICE POR FACTURA
            // ========================================

            entity.HasIndex(e => e.IdFactura,
                "IX_GarantiaFacturaDetalle_Factura");

            // ========================================
            // EVITAR DOBLE FACTURACIÓN
            // ========================================

            entity.HasIndex(e => new
            {
                e.CodOperacion,
                e.IdOperacion
            }, "UX_FacturaServicioDetalle_OperacionActiva")
                .IsUnique()
                .HasFilter("([Activo]=(1))");

            // ========================================
            // RELACIÓN CABECERA - DETALLE
            // ========================================

            entity.HasOne(d => d.IdFacturaNavigation)
                .WithMany(p => p.FacturaServicioDetalles)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName(
                    "FK_GarantiaFacturaDetalle_Factura");
        });


        modelBuilder.Entity<Garantium>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cliente).HasMaxLength(300);
            entity.Property(e => e.CostoServicio).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Detalles)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.EmpServ).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.Moneda)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NroGuia)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.NroOrden).HasMaxLength(20);
            entity.Property(e => e.NroSerie)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Linea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Linea__3214EC071830FA29");

            entity.ToTable("Linea");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Motivo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Motivo__3214EC077CE6925A");

            entity.ToTable("Motivo");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoMov)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movimien__3214EC07E628E668");

            entity.ToTable("Movimiento");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cliente).HasMaxLength(300);
            entity.Property(e => e.Detalles)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.NroGuia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SerieGuia)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(10)
                .IsUnicode(false);


            // COSTO DEL SERVICIO LOGISTICO
            entity.Property(e => e.CostoServicio)
                .HasColumnType("decimal(18, 2)");

            // MONEDA DEL SERVICIO
            entity.Property(e => e.Moneda)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("MN");

            // ESTADO DE FACTURACION
            entity.Property(e => e.EstadoFacturacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("P");

            entity.HasOne(d => d.IdMotivoNavigation).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.IdMotivo)
                .HasConstraintName("FK_Movimiento_Motivo");
        });

        modelBuilder.Entity<MovimientoDetalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movimien__3214EC07F13319ED");

            entity.ToTable("MovimientoDetalle");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioMn).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioUs).HasColumnType("decimal(10, 2)");

            entity.Property(e => e.Observacion).HasMaxLength(250).IsUnicode(false);

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.MovimientoDetalles)
                .HasForeignKey(d => d.IdArticulo)
                .HasConstraintName("FK_MovimientoDetalle_Articulo");

            entity.HasOne(d => d.IdMovNavigation).WithMany(p => p.MovimientoDetalles)
                .HasForeignKey(d => d.IdMov)
                .HasConstraintName("FK_MovimientoDetalle_Movimiento");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pedido__3214EC07AD688CE3");

            entity.ToTable("Pedido");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cliente).HasMaxLength(300);
            entity.Property(e => e.Detalles)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.UsuaCreacion)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UsuaModifica)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PedidoDetalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PedidoDe__3214EC07477B5464");

            entity.ToTable("PedidoDetalle");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CantidadDevuelta).HasColumnType("decimal(10, 2)").HasDefaultValue(0m);

            entity.Property(e => e.PrecioMn).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioUs).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.PedidoDetalles)
                .HasForeignKey(d => d.IdArticulo)
                .HasConstraintName("FK_PedidoDetalle_Articulo");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.PedidoDetalles)
                .HasForeignKey(d => d.IdPedido)
                .HasConstraintName("FK_PedidoDetalle_Pedido");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TipoUsua__3214EC0776D6179D");

            entity.ToTable("TipoUsuario");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC070FA055A8");

            entity.ToTable("Usuario");

            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Correo).HasMaxLength(50);
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.Usuario1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Usuario");

            entity.HasOne(d => d.IdTipoNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdTipo)
                .HasConstraintName("FK_Usuario_TipoUsuario");


            modelBuilder.Entity<Usuario>(entity =>
            {
                // ==========================================
                // CONFIGURACIÓN ACTUAL
                // ==========================================

                entity.HasKey(e => e.Id)
                    .HasName("PK__Usuario__3214EC070FA055A8");

                entity.ToTable("Usuario");

                entity.Property(e => e.Clave)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Correo)
                    .HasMaxLength(50);

                entity.Property(e => e.Nombres)
                    .HasMaxLength(100);

                entity.Property(e => e.Usuario1)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Usuario");

                entity.HasOne(d => d.IdTipoNavigation)
                    .WithMany(p => p.Usuarios)
                    .HasForeignKey(d => d.IdTipo)
                    .HasConstraintName("FK_Usuario_TipoUsuario");

                // ==========================================
                // INTEGRACIÓN MARKETING → LOGÍSTICA
                // ==========================================

                // Identificador del usuario de Marketing.
                // NULL significa que no está vinculado a MER.
                entity.Property(e => e.IdUsuarioMarketing)
                    .HasColumnType("int");

                // Última sincronización desde Marketing.
                entity.Property(e => e.FechaSincronizacion)
                    .HasColumnType("datetime2");

                // Un usuario de Marketing no puede estar
                // vinculado a dos cuentas de Logística.
                entity.HasIndex(e => e.IdUsuarioMarketing)
                    .IsUnique()
                    .HasDatabaseName("UX_Usuario_IdUsuarioMarketing")
                    .HasFilter("[IdUsuarioMarketing] IS NOT NULL");
            });

        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
