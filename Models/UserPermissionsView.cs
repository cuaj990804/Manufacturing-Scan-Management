using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_QRVALIDATE.Models
{
    [Table("UserPermissionsView")]
    public class UserPermissionsView
    {
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Area { get; set; }
        public string UserRole { get; set; }
        public string Permissions { get; set; }

    }
}
