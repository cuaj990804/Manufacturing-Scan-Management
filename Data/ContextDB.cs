using CRUD_QRVALIDATE.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using CRUD_QRVALIDATE.DTO;

namespace CRUD_QRVALIDATE.Data
{
    public class ContextDB: DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options)
        {
            Users = Set<Users>();
            Issues = Set<Issues>();
            Julian= Set<Julian>();
            containers_released = Set<containers_released>();
            UserView = Set<UserPermissionsView>();
            permissions=Set<Permission>();
            userPermission=Set<UserPermission>();
            JulianTestView = Set<JulianTestView>();



        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Issues> Issues { get;set; }
        public DbSet<Julian> Julian { get; set; }
        public DbSet<containers_released> containers_released { get; set; }
        public DbSet<UserPermissionsView> UserView { get; set; }
        public DbSet<Permission> permissions { get; set; }
        public DbSet<UserPermission> userPermission { get; set; }
        public DbSet<JulianTestView> JulianTestView { get; set; }
      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserPermissionsView>().HasNoKey();
            modelBuilder.Entity<JulianTestView>(entity =>
            {
                entity.HasNoKey(); // La vista no tiene clave primaria
                entity.ToView("JulianTestView", "dbo"); // Nombre de la vista y esquema
            });
            modelBuilder.Entity<UserPermission>()
            .HasKey(up => new { up.EmployeeID, up.PermissionID });

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.User) // Relación con User
                .WithMany(u => u.UserPermissions) // Relación inversa con UserPermissions
                .HasForeignKey(up => up.EmployeeID) // Clave externa
                .HasPrincipalKey(u => u.EmployeeID); // Clave primaria en Users

            base.OnModelCreating(modelBuilder);
            

        }


    }
}
