using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRUD_QRVALIDATE.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsersRepository _usersRepository;
        public LoginController(UsersRepository repository)
        {
            _usersRepository = repository;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(Users _User)
        {
            var user = _usersRepository.UsersValidate(_User.EmployeeNumber);
            if (user != null)
            {
                //2.- CONFIGURACION DE LA AUTENTICACION


                #region AUTENTICACTION
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.FirstName+" "+user.LastName),
                    new Claim(ClaimTypes.NameIdentifier, user.EmployeeNumber)
                    
                  
                    //new Claim("Usuario", usuario.Usuario),

                };

                foreach (string rol in user.UserRole.Split(','))
                {
                    claims.Add(new Claim(ClaimTypes.Role, rol.Trim()));
                }
                // Agregar permisos
                foreach (var permission in user.UserPermissions.Select(up => up.Permission.PermissionName))
                {
                    claims.Add(new Claim("Permission", permission));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                #endregion

                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }
        }
        public async Task<IActionResult> SignOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index");

        }
    }
}

