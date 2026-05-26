using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Roles = "ADMINISTRATOR")]
    public class PanelControlController : Controller
    {
        // GET: PanelControlController

        private readonly UsersRepository _usersrepo;
        private readonly ContextDB _context;
        public PanelControlController(UsersRepository repository, ContextDB context)
        {
            _usersrepo = repository;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userview = await _context.UserView.ToListAsync();
            return View(userview);
        }

        // GET: PanelControlController/Details/5
        public  ActionResult Details(string employeeNumber)
        {
            var user = _context.UserView.FirstOrDefault(u => u.EmployeeNumber == employeeNumber);
            if (user == null)
            {
                return NotFound();
            }
            return PartialView("Details", user);

            
        }

        // GET: PanelControlController/Create
        public ActionResult Create()
        {
            var permissions = _usersrepo.GetAllPermissions(); // Obtén todos los permisos.
            ViewBag.Permissions = permissions.Select(p => new SelectListItem
            {
                Value = p.PermissionID.ToString(),
                Text = p.PermissionName
            }).ToList();

            return View();
        }

        // POST: PanelControlController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsersDTO userDTO, int[] selectedPermissions)
        {
            if (selectedPermissions == null || !selectedPermissions.Any())
            {
                ModelState.AddModelError("SelectedPermissions", "Debes seleccionar al menos un permiso.");
            }
            if (ModelState.IsValid)
            {
                // Crear el usuario
                var user = new Users
                {
                    FirstName = userDTO.FirstName,
                    LastName = userDTO.LastName,
                    EmployeeNumber = userDTO.EmployeeNumber,
                    Area = userDTO.Area,
                    UserRole = userDTO.UserRole
                };

                // Guardar el usuario en la base de datos
                var newUserId = _usersrepo.AddUser(user);

                // Asignar los permisos seleccionados
                if (selectedPermissions != null && selectedPermissions.Any())
                {
                    foreach (var permissionId in selectedPermissions)
                    {
                        var userPermission = new UserPermission
                        {
                            EmployeeID = newUserId, // ID del usuario recién creado
                            PermissionID = permissionId
                        };

                        _usersrepo.AddUserPermission(userPermission);
                    }
                }

                TempData["SuccessMessage"] = "El usuario y los permisos se han creado exitosamente.";
                return RedirectToAction("Index");
            }

            // Si hay un error, recargar los permisos para la vista
            var permissions = _usersrepo.GetAllPermissions();
            ViewBag.Permissions = permissions.Select(p => new SelectListItem
            {
                Value = p.PermissionID.ToString(),
                Text = p.PermissionName
            }).ToList();

            return View(userDTO);
        }

        // GET: PanelControlController/Edit/5
        public ActionResult Edit(string id)
        {
            var user = _usersrepo.GetUserById(id);  // Obtener usuario por ID
            if (user == null)
                return NotFound();  // Si el usuario no existe, retornar NotFound

            var userPermissions = _usersrepo.GetUserPermissionsByEmployeeId(user.EmployeeID);  // Obtener permisos asociados al usuario

            var userDTO = new UsersDTO
            {
                EmployeeID = user.EmployeeID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmployeeNumber = user.EmployeeNumber,
                Area = user.Area,
                UserRole = user.UserRole,
                SelectedPermissions = userPermissions.Select(p => p.PermissionID).ToArray()  // Asignar permisos seleccionados
            };

            // Cargar permisos disponibles
            ViewBag.Permissions = _usersrepo.GetAllPermissions().Select(p => new SelectListItem
            {
                Value = p.PermissionID.ToString(),
                Text = p.PermissionName,
                Selected = userPermissions.Any(up => up.PermissionID == p.PermissionID)  // Marcar los permisos ya seleccionados
            }).ToList();

            return View(userDTO);  // Pasar el DTO a la vista
        }

        // POST: PanelControlController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsersDTO userDTO, int[] selectedPermissions)
        {
            if (selectedPermissions == null || !selectedPermissions.Any())
            {
                ModelState.AddModelError("SelectedPermissions", "Debes seleccionar al menos un permiso.");
            }
            if (ModelState.IsValid)
            {
                var user = new Users
                {
                    EmployeeID = userDTO.EmployeeID,
                    FirstName = userDTO.FirstName,
                    LastName = userDTO.LastName,
                    EmployeeNumber = userDTO.EmployeeNumber,
                    Area = userDTO.Area,
                    UserRole = userDTO.UserRole,
                };

                // Actualizar usuario
                _usersrepo.UpdateUser(user);


                // Actualizar permisos del usuario
                _usersrepo.UpdateUserPermissions(userDTO.EmployeeID, selectedPermissions);

                TempData["SuccessMessage"] = "El elemento se ha actualizado exitosamente.";
                return RedirectToAction("Index");
            }
            return View(userDTO);
        }

        // GET: PanelControlController/Delete/5

        [HttpDelete]
        public JsonResult Delete(string employeeNumber)
        {
            var id = _usersrepo.GetUserIdByEmployeeNumber(employeeNumber);
            try
            {
                _usersrepo.DeleteUserPermissions(id);
                _usersrepo.DeleteUser(id);
                return Json(new { success = true, message = "El elemento se ha eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el elemento: " + ex.Message });
            }
        }
      

        
    }
}
