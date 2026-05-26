using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using CRUD_QRVALIDATE.DTO;
using Microsoft.AspNetCore.Authorization;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoBD")]
    public class CustomersController : Controller
    {
        private readonly CustomerRepository _context;

        public CustomersController(CustomerRepository context)
        {
            _context = context;
        }

        // GET: Customers
        public ActionResult Index()
        {
            var customer = _context.GetCustomer();
            var data = customer.Select(i => new CustomerDTO
            {
                customer_id = i.customer_id,
                Customer=i.Customer,
                customer_name = i.customer_name,
                customer_number = i.customer_number,
                customer_suppliernumber = i.customer_suppliernumber,
                customer_plantnumber = i.customer_plantnumber,
                customer_address1 = i.customer_address1,
                customer_address2 = i.customer_address2               
            }).ToList();
            return View(data);
        }

        public ActionResult Details(int id)
        {
            var juliana = _context.GetCustomer().FirstOrDefault(l => l.customer_id == id);
            if (juliana == null)
                return NotFound();

            var julianaDTO = new CustomerDTO
            {
                customer_id = juliana.customer_id,
                Customer = juliana.Customer,
                customer_name = juliana.customer_name,
                customer_number = juliana.customer_number,
                customer_suppliernumber = juliana.customer_suppliernumber,
                customer_plantnumber = juliana.customer_plantnumber,
                customer_address1 = juliana.customer_address1,
                customer_address2 = juliana.customer_address2,

            };
   
            return View(julianaDTO);
        }


        [HttpGet]
        public IActionResult Create()
        {
            // Obtener la lista de clientes únicos desde la base de datos
            var customerOptions = _context.GetCustomer()
                                          .Select(c => c.Customer)
                                          .Distinct()
                                          .ToList();
            ViewBag.CustomerOptions = customerOptions;

            return View();
        }


        [HttpPost]
        public JsonResult Create(CustomerDTO customerDTO)
        {
            try
            {
                
                // Verificar si ya existe un registro con el mismo ID
                var existingCustomer = _context.GetCustomer().FirstOrDefault(l => l.customer_id == customerDTO.customer_id);

                if (existingCustomer != null)
                {
                    return Json(new { success = false, message = "Ya existe un elemento con el mismo ID." });
                }

                var customer = new Customers
                {
                    customer_id = customerDTO.customer_id,
                    Customer=customerDTO.Customer,
                    customer_name = customerDTO.customer_name,
                    customer_number = customerDTO.customer_number,
                    customer_suppliernumber = customerDTO.customer_suppliernumber,
                    customer_plantnumber = string.IsNullOrEmpty(customerDTO.customer_plantnumber) ? "N/A" : customerDTO.customer_plantnumber,
                    customer_address1 = customerDTO.customer_address1,
                    customer_address2 = customerDTO.customer_address2
                };

                _context.AddCustomer(customer);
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
            var juliana = _context.GetCustomer().FirstOrDefault(l => l.customer_id == id);
            if (juliana == null)
                return NotFound();

            var julianaDTO = new CustomerDTO
            {
                customer_id = juliana.customer_id,
                Customer = juliana.Customer,
                customer_name = juliana.customer_name,
                customer_number = juliana.customer_number,
                customer_suppliernumber = juliana.customer_suppliernumber,
                customer_plantnumber = juliana.customer_plantnumber,
                customer_address1 = juliana.customer_address1,
                customer_address2 = juliana.customer_address2,
             

            };
            return View(julianaDTO);
        }

        // POST: JulianLabelController/Edit/5
        [HttpPost]
        public JsonResult Edit(CustomerDTO customerDTO)
        {

            try
            {
                var juliana = _context.GetCustomer().FirstOrDefault(l => l.customer_id == customerDTO.customer_id);
                if (juliana == null)
                    return Json(new { success = false, message = "No se encontró el elemento." });



                // Asignar solo las propiedades que han cambiado
                if (juliana.Customer != customerDTO.Customer)
                    juliana.Customer = customerDTO.Customer;

                if (juliana.customer_name != customerDTO.customer_name)
                    juliana.customer_name = customerDTO.customer_name;

                if (juliana.customer_number != customerDTO.customer_number)
                    juliana.customer_number = customerDTO.customer_number;

                if (juliana.customer_suppliernumber != customerDTO.customer_suppliernumber)
                    juliana.customer_suppliernumber = customerDTO.customer_suppliernumber;

                if (juliana.customer_plantnumber != customerDTO.customer_plantnumber)
                    juliana.customer_plantnumber = customerDTO.customer_plantnumber;

                if (juliana.customer_address1 != customerDTO.customer_address1)
                    juliana.customer_address1 = customerDTO.customer_address1;

                if (juliana.customer_address2 != customerDTO.customer_address2)
                    juliana.customer_address2 = customerDTO.customer_address2;

                // Llamada al repositorio para guardar los cambios
                _context.UpdateCustomer(juliana);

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
                _context.DeleteCustomer(id);
                return Json(new { success = true, message = "El elemento se ha eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el elemento: " + ex.Message });
            }
        }


    }

    
    }

