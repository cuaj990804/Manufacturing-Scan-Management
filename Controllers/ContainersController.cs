using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Interface;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Security.Claims;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using DocumentFormat.OpenXml.InkML;
using CRUD_QRVALIDATE.Data;
using ClosedXML.Excel;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoValidacionQR")]
    public class ContainersController : Controller
    {
        private readonly ContainersRepository _ContainerRepo;
        private readonly Historial _historialService;
        private readonly ContextDB _context;
        public ContainersController(ContainersRepository repository, Historial historialService, ContextDB context)
        {
            _ContainerRepo = repository;
            _historialService = historialService;
            _context = context;
        }
      

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ObtenerEmpleado()
        {
            try
            {
                int.TryParse(Request.Form["draw"].FirstOrDefault(), out int NroPeticion);
                int.TryParse(Request.Form["length"].FirstOrDefault(), out int CantidadRegistros);
                int.TryParse(Request.Form["start"].FirstOrDefault(), out int OmitirRegistros);


                // Obtener filtros adicionales desde los parámetros
                string clienteFilter = Request.Form["Customer"].FirstOrDefault() ?? "";
                string partNumberFilter = Request.Form["partNumber"].FirstOrDefault() ?? "";
                string standarpakcFilter = Request.Form["standarpack"].FirstOrDefault() ?? "";
                string containerFilter = Request.Form["containerlabel"].FirstOrDefault() ?? "";
                string employeeNumberFilter = Request.Form["employeeNumber"].FirstOrDefault() ?? "";
                string statusFilter = Request.Form["status"].FirstOrDefault() ?? "";

                // Obtener rango de fechas desde los parámetros
                string startDateStr = Request.Form["startDate"].FirstOrDefault();
                string endDateStr = Request.Form["endDate"].FirstOrDefault();

                DateTime? startDate = null, endDate = null;

                if (DateTime.TryParse(startDateStr, out DateTime parsedStartDate))
                {
                    startDate = parsedStartDate;
                }

                if (DateTime.TryParse(endDateStr, out DateTime parsedEndDate))
                {
                    endDate = parsedEndDate;
                }

                // Base query
                var queryEmpleado = _context.containers_released.AsQueryable();



                // Filtros adicionales
                if (!string.IsNullOrEmpty(clienteFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.containers_customer.Contains(clienteFilter));
                }

                if (!string.IsNullOrEmpty(partNumberFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.container_PartNumber.Contains(partNumberFilter));
                }

                int standardPackInt = 0;
                if (!string.IsNullOrEmpty(standarpakcFilter) && int.TryParse(standarpakcFilter, out standardPackInt))
                {
                    // El valor se convirtió correctamente a entero
                    queryEmpleado = queryEmpleado.Where(e => e.container_StandardPack == standardPackInt);
                }
                if (!string.IsNullOrEmpty(containerFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.container_master.Contains(containerFilter));
                }

                if (!string.IsNullOrEmpty(employeeNumberFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.container_EmployeeNumber.Contains(employeeNumberFilter));
                }
                if (!string.IsNullOrEmpty(statusFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.containers_Status.Contains(statusFilter));
                }

                // Filtro de rango de fechas
                if (startDate.HasValue)
                {
                    queryEmpleado = queryEmpleado.Where(e => e.container_Date >= startDate);
                }

                if (endDate.HasValue)
                {
                    queryEmpleado = queryEmpleado.Where(e => e.container_Date <= endDate);
                }

                // Total registros antes y después del filtro
                int TotalRegistros = _context.containers_released.Count();
                int TotalRegistrosFiltrados = queryEmpleado.Count();
                // Ordenar por fecha y hora de manera descendente
                queryEmpleado = queryEmpleado.OrderByDescending(e => e.container_Date)
                                             .ThenByDescending(e => e.container_Time);

                // Paginación
                var lista = queryEmpleado
                    .Skip(OmitirRegistros)
                    .Take(CantidadRegistros)
                    .Select(e => new
                    {
                        e.containers_Status,
                        e.container_StandardPack,
                        e.container_master,
                        e.container_wo,
                        e.container_PartNumber,
                        e.containers_customer,
                        e.container_EmployeeNumber,
                        e.container_Date,
                        e.container_Time
                    })
                    .ToList();




                // Respuesta al cliente
                return Json(new
                {
                    draw = NroPeticion,
                    recordsTotal = TotalRegistros,
                    recordsFiltered = TotalRegistrosFiltrados,
                    data = lista
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }


        }
        [HttpGet]
        public IActionResult SaveTestExcel([FromQuery] DateTime? startDate,
                                            [FromQuery] DateTime? endDate,
                                            [FromQuery] string customer,
                                            [FromQuery] string partnumber,
                                            [FromQuery] int standarPack,
                                            [FromQuery] string containerlabel,
                                            [FromQuery] string employeenumber,
                                            [FromQuery] string status)
        {
            try
            {
                var datos = _ContainerRepo.GetRecords(startDate, endDate, customer, partnumber, standarPack, containerlabel, employeenumber,status)
                  .Select(e => new container_releasedDTO
                  {
                      container_Date = e.container_Date,
                      containers_customer = e.containers_customer,
                      container_PartNumber = e.container_PartNumber,
                      container_StandardPack = e.container_StandardPack,
                      container_master = e.container_master,
                      container_EmployeeNumber = e.container_EmployeeNumber,
                      containers_Status = e.containers_Status
                  }).ToList();



                // Create the workbook
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Containers Data");

                    // Agregar encabezados a las columnas
                    worksheet.Cell(1, 1).Value = "Fecha";
                    worksheet.Cell(1, 2).Value = "Cliente";
                    worksheet.Cell(1, 3).Value = "Número de Parte";
                    worksheet.Cell(1, 4).Value = "Standar Pack";
                    worksheet.Cell(1, 5).Value = "Código Maestro";
                    worksheet.Cell(1, 6).Value = "Número de Empleado";
                    worksheet.Cell(1, 7).Value = "Estado";
                    // Ajustar el ancho de las columnas
                    worksheet.Column(1).Width = 15; // Fecha
                    worksheet.Column(2).Width = 20; // Cliente
                    worksheet.Column(3).Width = 25; // Número de Parte
                    worksheet.Column(4).Width = 30; // Código QR
                    worksheet.Column(5).Width = 30; // Código Maestro
                    worksheet.Column(6).Width = 20; // Número de Empleado

                    // Rellenar filas con los datos
                    for (int i = 0; i < datos.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = datos[i].container_Date;
                        worksheet.Cell(i + 2, 2).Value = datos[i].containers_customer;
                        worksheet.Cell(i + 2, 3).Value = datos[i].container_PartNumber;
                        worksheet.Cell(i + 2, 4).Value = datos[i].container_StandardPack;
                        worksheet.Cell(i + 2, 5).Value = datos[i].container_master;
                        worksheet.Cell(i + 2, 6).Value = datos[i].container_EmployeeNumber;
                        worksheet.Cell(i + 2, 7).Value = datos[i].containers_Status;
                    }

                    // Send the file
                    MemoryStream excelStream = new MemoryStream();
                    workbook.SaveAs(excelStream);
                    excelStream.Position = 0;
                    return File(excelStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MyFileName.xlsx");
                }


            }
            catch (Exception ex)
            {
                // Loguea la excepción para obtener más detalles
                Console.WriteLine($"Error al guardar el archivo: {ex.Message}");
                Console.WriteLine(ex.StackTrace); // Agrega esta línea para obtener más detalles

                // Retorna un mensaje detallado para el cliente
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: ContainersController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ContainersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ContainersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ContainersController/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {

            var container = _ContainerRepo.GetContainersID(id).FirstOrDefault(l => l.ID == id);
            if (container == null)
                return NotFound();

            var containerDTO = new container_releasedDTO
            {
                ID = container.ID,
                containers_customer = container.containers_customer,
                container_master = container.container_master,
                container_wo = container.container_wo,
                container_PartNumber = container.container_PartNumber,
                container_EmployeeNumber = container.container_EmployeeNumber,
                container_StandardPack = container.container_StandardPack,
                containers_Partials = container.containers_Partials,
                containers_Status = container.containers_Status,
                container_Date = container.container_Date,
                container_Time = container.container_Time

            };
            return View(containerDTO);

        }

        [HttpPost]
        public JsonResult Edit(container_releasedDTO containerDTO)
        {
            try
            {
                var userClaims = User.Claims;
                var employeeNumberClaim = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                var employeeNumber = employeeNumberClaim?.Value;

                if (ModelState.IsValid)
                {
                    var container = _ContainerRepo.GetContainersID(containerDTO.ID).FirstOrDefault(l => l.ID == containerDTO.ID);
                    if (container == null)
                        return Json(new { success = false, message = "No se encontró el contenedor." });

                    // Guardar el valor anterior de container_master
                    var oldContainerMaster = container.container_master;

                    // Actualizar solo los campos que han cambiado
                    if (container.container_master != containerDTO.container_master)
                        container.container_master = containerDTO.container_master;

                    if (container.container_wo != containerDTO.container_wo)
                        container.container_wo = containerDTO.container_wo;

                    if (container.container_StandardPack != containerDTO.container_StandardPack)
                        container.container_StandardPack = containerDTO.container_StandardPack;

                    if (container.containers_Partials != containerDTO.containers_Partials)
                        container.containers_Partials = containerDTO.containers_Partials;

                    if (container.containers_Status != containerDTO.containers_Status)
                        container.containers_Status = containerDTO.containers_Status;

                    // Los demás campos permanecen igual

                    _ContainerRepo.UpdateContainer(container);

                    // Actualizar registros en la tabla Julian con el nuevo valor
                    if (!string.IsNullOrEmpty(oldContainerMaster) && oldContainerMaster != containerDTO.container_master)
                    {
                        _ContainerRepo.UpdatejuliansByCode(oldContainerMaster, containerDTO.container_master);
                    }

                    // Registrar la edición
                    var issue = new Issues
                    {
                        issues_customer = container.containers_customer,
                        issues_master_code = container.container_master,
                        issues_juliana_code = "N/A",
                        issues_description = "Registro Editado",
                        issues_auditor_employee_number = "N/A", // Asigna valores según sea necesario
                        issues_supervisor_employee_number = employeeNumber,
                        issues_date = DateTime.Now,
                        issues_hour = DateTime.Now.TimeOfDay
                    };

                    _historialService.AddIssue(issue);

                    return Json(new { success = true, message = "El contenedor se ha actualizado exitosamente." });
                }

                return Json(new { success = false, message = "Hay errores en el formulario." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al actualizar el contenedor: " + ex.Message });
            }
        }






        [HttpDelete]
        public ActionResult Delete(string code)
        {
            try
            {
                var userClaims = User.Claims;
                var employeeNumberClaim = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                var employeeNumber = employeeNumberClaim?.Value;

                // Buscar el contenedor
                var container = _ContainerRepo.GetQRorContainer(code);
                if (container != null)
                {
                    // Eliminar el contenedor
                    _ContainerRepo.DeleteContainer(code); // Se pasa el código, no el objeto completo
                                                          // Eliminar registros de Julian asociados al código del contenedor
                    _ContainerRepo.DeletejuliansByCode(container.container_master);

                    // Crear y registrar un problema
                    var issue = new Issues
                    {
                        issues_customer = container.containers_customer,
                        issues_master_code = container.container_master,
                        issues_juliana_code = "N/A", // Este valor es fijo, ajustarlo si es necesario
                        issues_description = "Registro eliminado",
                        issues_auditor_employee_number = "N/A", // Asignar si es necesario
                        issues_supervisor_employee_number = employeeNumber,
                        issues_date = DateTime.Now,
                        issues_hour = DateTime.Now.TimeOfDay
                    };

                    _historialService.AddIssue(issue);

                    return Json(new { success = true, message = "El contenedor ha sido eliminado exitosamente." });
                }
                else
                {
                    return Json(new { success = false, message = "El contenedor no fue encontrado." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el contenedor: " + ex.Message });
            }
        }



        public ActionResult SearchContainer(string code)
        {
            var container = _ContainerRepo.GetContainers(code);

            // Filtrar por julianQR
            var data = container.Select(i => new container_releasedDTO
            {
                ID = i.ID,
                containers_customer = i.containers_customer,
                container_master = i.container_master,
                container_wo = i.container_wo,
                container_PartNumber = i.container_PartNumber,
                container_EmployeeNumber = i.container_EmployeeNumber,
                container_StandardPack = i.container_StandardPack,
                containers_Partials = i.containers_Partials,
                containers_Status = i.containers_Status,
                container_Date = i.container_Date,
                container_Time = i.container_Time
            }).ToList();

            // Retorna una vista parcial si estás actualizando una parte de la página
            return PartialView("SearchContainerPartial", data);
        }
    }
}
