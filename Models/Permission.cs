using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.Models
{
    public class Permission
    {
        [Key]
        public int PermissionID { get; set; } // Clave primaria
        public string PermissionName { get; set; }
        public virtual ICollection<UserPermission> UserPermissions { get; set; }
    }
}
