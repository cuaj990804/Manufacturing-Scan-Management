using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoBD")]
    public class SuppliersController : Controller
    {
        private readonly SuppliersRepository _context;

        public SuppliersController(SuppliersRepository context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            var supplier = _context.GetSupplier();
            var data = supplier.Select(i => new SuppliersDTO
            {
                supplier_id = i.supplier_id,
                supplier_name = i.supplier_name,
                supplier_address1 = i.supplier_address1,
                supplier_address2 = i.supplier_address2,

            }).ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public JsonResult Create(Suppliers supplierDTO)
        {
            try
            {

                // Verificar si ya existe un registro con el mismo ID
                var existingCustomer = _context.GetSupplier().FirstOrDefault(l => l.supplier_id == supplierDTO.supplier_id);

                if (existingCustomer != null)
                {
                    return Json(new { success = false, message = "Ya existe un elemento con el mismo ID." });
                }

                var supplier = new Suppliers
                {
                    supplier_id = supplierDTO.supplier_id,
                    supplier_name = supplierDTO.supplier_name,
                    supplier_address1 = supplierDTO.supplier_address1,
                    supplier_address2 = supplierDTO.supplier_address2,
                };

                _context.AddSupplier(supplier);
                return Json(new { success = true, message = "El elemento se ha creado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al crear el elemento: " + ex.Message });
            }

        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var juliana = _context.GetSupplier().FirstOrDefault(l => l.supplier_id == id);
            if (juliana == null)
                return NotFound();

            var julianaDTO = new SuppliersDTO
            {
                supplier_id = juliana.supplier_id,
                supplier_name = juliana.supplier_name,
                supplier_address1 = juliana.supplier_address1,
                supplier_address2 = juliana.supplier_address2,
            };
            return View(julianaDTO);
        }

        // POST: JulianLabelController/Edit/5
        [HttpPost]
        public JsonResult Edit(SuppliersDTO customerDTO)
        {

            try
            {
                var juliana = _context.GetSupplier().FirstOrDefault(l => l.supplier_id == customerDTO.supplier_id);
                if (juliana == null)
                    return Json(new { success = false, message = "No se encontró el elemento." });



                // Asignar solo las propiedades que han cambiado
                if (juliana.supplier_name != customerDTO.supplier_name)
                    juliana.supplier_name = customerDTO.supplier_name;

                if (juliana.supplier_address1 != customerDTO.supplier_address1)
                    juliana.supplier_address1 = customerDTO.supplier_address1;

                if (juliana.supplier_address2 != customerDTO.supplier_address2)
                    juliana.supplier_address2 = customerDTO.supplier_address2;

               

                // Llamada al repositorio para guardar los cambios
                _context.UpdateSupplier(juliana);

                return Json(new { success = true, message = "El elemento se ha actualizado exitosamente." });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al actualizar el elemento: " + ex.Message });
            }

        }

        [HttpDelete]
        public JsonResult Delete(int id)
        {
            try
            {
                _context.DeleteSuppliers(id);
                return Json(new { success = true, message = "El elemento se ha eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el elemento: " + ex.Message });
            }
        }
    }

}
