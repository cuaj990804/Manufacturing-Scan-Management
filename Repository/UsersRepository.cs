using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Data;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Repository
{
    public class UsersRepository
    {
        private readonly ContextDB _context;

        public UsersRepository(ContextDB context)
        {
            _context = context;
        }
        public List<Users> GetUsers()
        {
            return _context.Users.ToList();
        }

        public Users UsersValidate(String EmployeeNumber)
        {
            return _context.Users
                .Include(u => u.UserPermissions)  // Incluir UserPermissions
                .ThenInclude(up => up.Permission) // Incluir Permission desde UserPermissions
                .FirstOrDefault(u => u.EmployeeNumber == EmployeeNumber);
        }

        public int AddUser(Users user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            // Retorna el ID del nuevo usuario
            return user.EmployeeID;
        }

        public void UpdateUser(Users user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
        // Método para eliminar los permisos asociados a un usuario
        public void DeleteUserPermissions(int userId)
        {
            var userPermissions = _context.userPermission.Where(up => up.EmployeeID == userId).ToList();
            if (userPermissions.Any())
            {
                _context.userPermission.RemoveRange(userPermissions);  // Elimina todos los permisos asociados
                _context.SaveChanges();
            }
        }
        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

        public async Task<UserPermissionsView> GetUserByEmployeeNumberAsync(string employeeNumber)
        {
            return await _context.UserView.FirstOrDefaultAsync(u => u.EmployeeNumber == employeeNumber);
        }

        public List<Permission> GetAllPermissions()
        {
            return _context.permissions.ToList();
        }

        public void AddUserPermission(UserPermission userPermission)
        {
            _context.userPermission.Add(userPermission);
            _context.SaveChanges();

        }

        public List<UserPermission> GetUserPermissionsByEmployeeId(int employeeId)
        {
            return _context.userPermission
                           .Where(up => up.EmployeeID == employeeId)
                           .ToList();
        }


        public Users GetUserById(string employeeNumber)
        {
            return _context.Users.FirstOrDefault(u => u.EmployeeNumber == employeeNumber);
        }

        public void UpdateUserPermissions(int employeeID, int[] selectedPermissions)
        {
            // Eliminar permisos existentes
            var currentPermissions = _context.userPermission.Where(up => up.EmployeeID == employeeID).ToList();
            _context.userPermission.RemoveRange(currentPermissions);

            // Agregar los nuevos permisos seleccionados
            var newPermissions = selectedPermissions.Select(permissionID => new UserPermission
            {
                EmployeeID = employeeID,
                PermissionID = permissionID
            }).ToList();

            _context.userPermission.AddRange(newPermissions);

            // Guardar los cambios en la base de datos
            _context.SaveChanges();
        }

        // Método para obtener el ID del usuario basado en el número de empleado
        public int GetUserIdByEmployeeNumber(string employeeNumber)
        {
            var user = _context.Users.FirstOrDefault(u => u.EmployeeNumber == employeeNumber);
            return user.EmployeeID;  // Devuelve el ID del usuario si lo encuentra, o null si no lo encuentra
        }



    }
}
