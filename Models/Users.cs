using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.Models
{
    public class Users
    {
        [Key]
        public int EmployeeID { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Area { get; set; }
        public string UserRole { get; set; }
        public virtual ICollection<UserPermission> UserPermissions { get; set; }
    }
}
