using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoBD")]
    public class PartNumbersController : Controller
    {
        private readonly PartNumbersRepository _context;
        private readonly CustomerRepository _customerRepository;
        private readonly SuppliersRepository _supplierRepository;

        public PartNumbersController(PartNumbersRepository context, CustomerRepository customerRepository, SuppliersRepository supplierRepository)
        {
            _context = context;
            _customerRepository = customerRepository;
            _supplierRepository = supplierRepository;
        }
        // GET: PartNumbersController
        public ActionResult Index()
        {
            var partnumber = _context.Getpartnumber();
            var data = partnumber.Select(i => new PartNumbersDTO
            {
                partnumber_id = i.partnumber_id,
                partnumber = i.partnumber,
                partnumber_program = i.partnumber_program,
                partnumber_description = i.partnumber_description,
                partnumber_uom = i.partnumber_uom,
                partnumber_po=i.partnumber_po,
                partnumber_revision = i.partnumber_revision,
                partnumber_type = i.partnumber_type,
                partnumber_color = i.partnumber_color,
                partnumber_test=i.partnumber_test,
                partnumber_state = i.partnumber_state,
                supplier_id = i.supplier_id,
                Customer = new CustomerDTO
                {
                    customer_id = i.Customer.customer_id,
                    Customer = i.Customer.Customer
                   
                }

            }).ToList();
            return View(data);
        }

        // GET: PartNumbersController/Details/5
        public ActionResult Details(int id)
        {
            var partnumber = _context.Getpartnumber().FirstOrDefault(l => l.partnumber_id == id);
            if (partnumber == null)
                return NotFound();

            var partnumberDTO = new PartNumbersDTO
            {
                partnumber_id = partnumber.partnumber_id,
                partnumber = partnumber.partnumber,
                partnumber_program = partnumber.partnumber_program,
                partnumber_description = partnumber.partnumber_description,
                partnumber_uom = partnumber.partnumber_uom,
                partnumber_po= partnumber.partnumber_po,
                partnumber_revision = partnumber.partnumber_revision,
                partnumber_type = partnumber.partnumber_type,
                partnumber_color = partnumber.partnumber_color,
                partnumber_test = partnumber.partnumber_test,
                partnumber_state = partnumber.partnumber_state,
                customer_id = partnumber.customer_id,
                supplier_id = partnumber.supplier_id,
                Customer = new CustomerDTO
                {
                    customer_id = partnumber.Customer.customer_id,
                    Customer = partnumber.Customer.Customer

                }




            };
            return View(partnumberDTO);
        }

        // GET: PartNumbersController/Create
  

        [HttpGet]
        public IActionResult Create()
        {
            // Obtener la lista de la UOM únicos desde la base de datos
            var UOMOptions = _context.GetListPN()
                                          .Select(c => c.partnumber_uom)
                                          .Distinct()
                                          .ToList();
            var TypeOptions = _context.GetListPN()
                                          .Select(c => c.partnumber_type)
                                          .Distinct()
                                          .ToList();

            var TestOptions = _context.GetListPN()
                                          .Select(c => c.partnumber_test)
                                          .Distinct()
                                          .ToList();

            var ColorOptions = _context.GetListPN()
                                              .Select(c => c.partnumber_color)
                                              .Distinct()
                                              .ToList();


            // Obtén los datos de los clientes
            var customers = _customerRepository.GetCustomer()
                .Select(c => new SelectListItem
                {
                    Value = c.customer_id.ToString(),
                    Text = c.Customer
                }).ToList();

            // Pasa la lista de clientes a la vista
            ViewBag.Customers = customers;

            // Obtén los datos de los clientes
            var suppliers = _supplierRepository.GetSupplier()
                .Select(c => new SelectListItem
                {
                    Value = c.supplier_id.ToString(),
                    Text = c.supplier_name
                }).ToList();

            // Pasa la lista de clientes a la vista
            ViewBag.UOMOptions = UOMOptions;
            ViewBag.Suppliers = suppliers;
            ViewBag.Customers = customers;
            ViewBag.TypeOptions = TypeOptions;
            ViewBag.TestOptions = TestOptions;
            ViewBag.ColorOptions = ColorOptions;

            return View();
        }


        [HttpPost]
        public JsonResult Create(PartNumbersDTO PartNumberDTO)
        {
            try
            {

                // Verificar si ya existe un registro con el mismo ID
                var existingCustomer = _context.Getpartnumber().FirstOrDefault(l => l.partnumber == PartNumberDTO.partnumber);

                if (existingCustomer != null)
                {
                    return Json(new { success = false, message = "Ya fue registrado ese numero de parte." });
                }

                var customer = new PartNumbers
                {
                    partnumber = PartNumberDTO.partnumber,
                    partnumber_program= PartNumberDTO.partnumber_program,
                    partnumber_description = PartNumberDTO.partnumber_description,
                    partnumber_uom = PartNumberDTO.partnumber_uom,
                    partnumber_po = string.IsNullOrEmpty(PartNumberDTO.partnumber_po) ? "N/A" : PartNumberDTO.partnumber_po,
                    partnumber_revision = PartNumberDTO.partnumber_revision,
                    partnumber_type = PartNumberDTO.partnumber_type,               
                    partnumber_color = string.IsNullOrEmpty(PartNumberDTO.partnumber_color) ? "N/A" : PartNumberDTO.partnumber_color,
                    partnumber_test = PartNumberDTO.partnumber_test,
                    partnumber_state = PartNumberDTO.partnumber_state,
                    customer_id = PartNumberDTO.customer_id,
                    supplier_id = PartNumberDTO.supplier_id,
                };

                _context.Addpartnumber(customer);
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
            
            var partnumber = _context.Getpartnumber().FirstOrDefault(l => l.partnumber_id == id);
            if (partnumber == null)
                return NotFound();

            var partnumberDTO = new PartNumbersDTO
            {
                partnumber_id = partnumber.partnumber_id,
                partnumber = partnumber.partnumber,
                partnumber_program = partnumber.partnumber_program,
                partnumber_description = partnumber.partnumber_description,
                partnumber_uom = partnumber.partnumber_uom,
                partnumber_po=partnumber.partnumber_po,
                partnumber_revision = partnumber.partnumber_revision,
                partnumber_type = partnumber.partnumber_type,
                partnumber_color = partnumber.partnumber_color,
                partnumber_test = partnumber.partnumber_test,
                partnumber_state = partnumber.partnumber_state,
                customer_id=partnumber.customer_id,
                supplier_id=partnumber.supplier_id,
            };
            var UOMOptions = _context.GetListPN()
                                         .Select(c => c.partnumber_uom)
                                         .Distinct()
                                         .ToList();
            var TypeOptions = _context.GetListPN()
                                          .Select(c => c.partnumber_type)
                                          .Distinct()
                                          .ToList();

            var TestOptions = _context.GetListPN()
                                          .Select(c => c.partnumber_test)
                                          .Distinct()
                                          .ToList();

            var ColorOptions = _context.GetListPN()
                                              .Select(c => c.partnumber_color)
                                              .Distinct()
                                              .ToList();
            ViewBag.UOMOptions = UOMOptions;
            ViewBag.TypeOptions = TypeOptions;
            ViewBag.TestOptions = TestOptions;
            ViewBag.ColorOptions = ColorOptions;
            // Poblar ViewBag con los datos de clientes y proveedores
            ViewBag.Customers = _customerRepository.GetCustomer()
                .Select(c => new SelectListItem
                {
                    Value = c.customer_id.ToString(),
                    Text = c.Customer,
                    Selected = c.customer_id == partnumber.customer_id // Selecciona el actual
                }).ToList();

            ViewBag.Suppliers = _supplierRepository.GetSupplier()
                .Select(s => new SelectListItem
                {
                    Value = s.supplier_id.ToString(),
                    Text = s.supplier_name,
                    Selected = s.supplier_id == partnumber.supplier_id // Selecciona el actual
                }).ToList();

            return View(partnumberDTO);
        }

        // POST: JulianLabelController/Edit/5
        [HttpPost]
        public JsonResult Edit(PartNumbersDTO partnumberDTO)
        {

            try
            {
                var juliana = _context.Getpartnumber().FirstOrDefault(l => l.partnumber_id == partnumberDTO.partnumber_id);
                if (juliana == null)
                    return Json(new { success = false, message = "No se encontró el elemento." });



                // Asignar solo las propiedades que han cambiado
                if (juliana.partnumber != partnumberDTO.partnumber)
                    juliana.partnumber = partnumberDTO.partnumber;

                if (juliana.partnumber_program != partnumberDTO.partnumber_program)
                    juliana.partnumber_program = partnumberDTO.partnumber_program;

                if (juliana.partnumber_description != partnumberDTO.partnumber_description)
                    juliana.partnumber_description = partnumberDTO.partnumber_description;
                if(juliana.partnumber_po != partnumberDTO.partnumber_po)
                    juliana.partnumber_po= partnumberDTO.partnumber_po;
                if (juliana.partnumber_uom != partnumberDTO.partnumber_uom)
                    juliana.partnumber_uom = partnumberDTO.partnumber_uom;

                if (juliana.partnumber_revision != partnumberDTO.partnumber_revision)
                    juliana.partnumber_revision = partnumberDTO.partnumber_revision;

                if (juliana.partnumber_type != partnumberDTO.partnumber_type)
                    juliana.partnumber_type = partnumberDTO.partnumber_type;

                if (juliana.partnumber_color != partnumberDTO.partnumber_color)
                    juliana.partnumber_color = partnumberDTO.partnumber_color;

                if (juliana.partnumber_test != partnumberDTO.partnumber_test)
                    juliana.partnumber_test = partnumberDTO.partnumber_test;


                if (juliana.partnumber_state != partnumberDTO.partnumber_state)
                    juliana.partnumber_state = partnumberDTO.partnumber_state;

                if (juliana.customer_id != partnumberDTO.customer_id)
                    juliana.customer_id = partnumberDTO.customer_id;

                if (juliana.supplier_id != partnumberDTO.supplier_id)
                    juliana.supplier_id = partnumberDTO.supplier_id;



                // Llamada al repositorio para guardar los cambios
                _context.UpdatePartNumber(juliana);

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
                _context.Deletepartnumber(id);
                return Json(new { success = true, message = "El elemento se ha eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el elemento: " + ex.Message });
            }
        }

  
        //Obtiene las direcciones para insertarla en el formulario
        [HttpGet]
        public JsonResult GetCustomerAddress(int customerId)
        {
            var customer = _customerRepository.GetCustomer().FirstOrDefault(c => c.customer_id == customerId);
            if (customer == null)
            {
                return Json(new { success = false, message = "Cliente no encontrado" });
            }
            string address = $"{customer.customer_address1 ?? ""} {customer.customer_address2 ?? ""}".Trim();

            return Json(new { success = true, address });
        }

        [HttpGet]
        public JsonResult GetSupplierAddress(int supplierId)
        {
            var customer = _supplierRepository.GetSupplier().FirstOrDefault(c => c.supplier_id == supplierId);
            if (customer == null)
            {
                return Json(new { success = false, message = "Proveedor no encontrado" });
            }
            string address = $"{customer.supplier_address1 ?? ""} {customer.supplier_address2 ?? ""}".Trim();

            return Json(new { success = true, address });
        }

    }
}
