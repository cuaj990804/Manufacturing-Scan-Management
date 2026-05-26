using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_QRVALIDATE.Models
{
    [Table("UserPermissions")]
    public class UserPermission
    {
        [Column("EmployeeID")]
        public int EmployeeID { get; set; }
        [Column("PermissionID")]
        public int PermissionID { get; set; } //

        public virtual Users User { get; set; } // Propiedad de navegación
        public virtual Permission Permission { get; set; } // Propiedad de navegación hacia Permission
    }
}
