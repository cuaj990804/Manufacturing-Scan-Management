using System.ComponentModel.DataAnnotations;

namespace CRUD_QRVALIDATE.DTO
{
    public class UsersDTO
    {
        [Key]
        public int EmployeeID { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Area { get; set; }
        public string UserRole { get; set; }

        public int[] SelectedPermissions { get; set; } // Permisos seleccionados

    }
}
