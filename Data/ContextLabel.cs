using CRUD_QRVALIDATE.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using CRUD_QRVALIDATE.DTO;

namespace CRUD_QRVALIDATE.Data
{
    public class ContextLabel: DbContext
    {
        public ContextLabel(DbContextOptions<ContextLabel> options) : base(options)
        {
            julianas = Set<JulianLabel>();
            Customers = Set<Customers>();
            partnumbers = Set<PartNumbers>();
            masterView =Set<MasterView>();
            suppliers = Set<Suppliers>();
            julianview = Set<JulianView>();
            hideview= Set<HideView>();
           

        }

        public DbSet<JulianLabel> julianas { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<PartNumbers> partnumbers { get; set; }
        public DbSet<Suppliers> suppliers { get; set; }
        public DbSet<MasterView> masterView { get; set; }
        public DbSet<JulianView> julianview { get; set; }
        public DbSet<HideView> hideview { get; set; }
        

        public DbSet<CRUD_QRVALIDATE.DTO.JulianLabelDTO> JulianLabelDTO { get; set; }
        public DbSet<CRUD_QRVALIDATE.DTO.PartNumbersDTO> PartNumbersDTO { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MasterView>().HasNoKey();
            modelBuilder.Entity<JulianView>().HasNoKey();
            modelBuilder.Entity<HideView>().HasNoKey();
            // Configurar relación entre PartNumbers y Customers
            modelBuilder.Entity<PartNumbers>()
                .HasOne(p => p.Customer)  // Propiedad de navegación en PartNumbers
                .WithMany()               // Asume que Customers no tiene una lista de PartNumbers
                .HasForeignKey(p => p.customer_id);  // Llave foránea en PartNumbers

            base.OnModelCreating(modelBuilder);
        }


        



    }
}
