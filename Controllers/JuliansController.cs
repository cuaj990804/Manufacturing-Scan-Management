using ClosedXML.Excel;
using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Interface;
using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Security.Claims;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoValidacionQR")]
    public class JuliansController : Controller
    {
        private readonly JulianRepository _julianRepo;
        private readonly Historial _historialService;
        private readonly ContextDB _context;


        public JuliansController(JulianRepository repository, Historial historialService, ContextDB context)
        {
            _julianRepo = repository;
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
                string qrFilter = Request.Form["julianlabel"].FirstOrDefault() ?? "";
                string containerFilter = Request.Form["containerlabel"].FirstOrDefault() ?? "";
                string employeeNumberFilter = Request.Form["employeeNumber"].FirstOrDefault() ?? "";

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
                var queryEmpleado = _context.Julian.AsQueryable();



                // Filtros adicionales
                if (!string.IsNullOrEmpty(clienteFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_Customer.Contains(clienteFilter));
                }

                if (!string.IsNullOrEmpty(partNumberFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_PartNumber.Contains(partNumberFilter));
                }

                if (!string.IsNullOrEmpty(qrFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_QRCode.Contains(qrFilter));
                }
                if (!string.IsNullOrEmpty(containerFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_MasterCode.Contains(containerFilter));
                }

                if (!string.IsNullOrEmpty(employeeNumberFilter))
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_EmployeeNumber.Contains(employeeNumberFilter));
                }

                // Filtro de rango de fechas
                if (startDate.HasValue)
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_date >= startDate);
                }

                if (endDate.HasValue)
                {
                    queryEmpleado = queryEmpleado.Where(e => e.julian_date <= endDate);
                }

                // Total registros antes y después del filtro
                int TotalRegistros = _context.Julian.Count();
                int TotalRegistrosFiltrados = queryEmpleado.Count();
                // Ordenar por fecha y hora de manera descendente
                queryEmpleado = queryEmpleado.OrderByDescending(e => e.julian_date)
                                             .ThenByDescending(e => e.julian_Time);

                // Paginación
                var lista = queryEmpleado
                    .Skip(OmitirRegistros)
                    .Take(CantidadRegistros)
                    .Select(e => new
                    {
                        e.julian_QRCode,
                        e.julian_MasterCode,
                        e.julian_Base,
                        e.julian_PartNumber,
                        e.julian_Customer,
                        e.julian_EmployeeNumber,
                        e.julian_date,
                        e.julian_Time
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
                                            [FromQuery] string julianlabel,
                                            [FromQuery] string containerlabel,
                                            [FromQuery] string employeenumber)
        {
            try
            {
                var datos = _julianRepo.GetRecords(startDate, endDate, customer, partnumber, julianlabel, containerlabel, employeenumber)
                  .Select(e => new JuliansDTO
                  {
                      julian_date = e.julian_date,
                      julian_Customer = e.julian_Customer,
                      julian_PartNumber = e.julian_PartNumber,
                      julian_QRCode = e.julian_QRCode,
                      julian_MasterCode = e.julian_MasterCode,
                      julian_Base = e.julian_Base,
                      julian_EmployeeNumber = e.julian_EmployeeNumber
                  }).ToList();



                // Create the workbook
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Julians Data");

                    // Agregar encabezados a las columnas
                    worksheet.Cell(1, 1).Value = "Fecha";
                    worksheet.Cell(1, 2).Value = "Cliente";
                    worksheet.Cell(1, 3).Value = "Número de Parte";
                    worksheet.Cell(1, 4).Value = "Código QR";
                    worksheet.Cell(1, 5).Value = "Código Maestro";
                    worksheet.Cell(1, 6).Value = "Código Base";
                    worksheet.Cell(1, 7).Value = "Número de Empleado";
                    // Ajustar el ancho de las columnas
                    worksheet.Column(1).Width = 15; // Fecha
                    worksheet.Column(2).Width = 20; // Cliente
                    worksheet.Column(3).Width = 25; // Número de Parte
                    worksheet.Column(4).Width = 30; // Código QR
                    worksheet.Column(5).Width = 30; // Código Maestro
                    worksheet.Column(6).Width = 25; // Código Base
                    worksheet.Column(7).Width = 20; // Número de Empleado

                    // Rellenar filas con los datos
                    for (int i = 0; i < datos.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = datos[i].julian_date;
                        worksheet.Cell(i + 2, 2).Value = datos[i].julian_Customer;
                        worksheet.Cell(i + 2, 3).Value = datos[i].julian_PartNumber;
                        worksheet.Cell(i + 2, 4).Value = datos[i].julian_QRCode;
                        worksheet.Cell(i + 2, 5).Value = datos[i].julian_MasterCode;
                        worksheet.Cell(i + 2, 6).Value = datos[i].julian_Base;
                        worksheet.Cell(i + 2, 7).Value = datos[i].julian_EmployeeNumber;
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

        // GET: JuliansController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: JuliansController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: JuliansController/Create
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

        // GET: JuliansController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: JuliansController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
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

        [HttpDelete]
        public JsonResult DeleteConfirm(string code)
        {
            try
            {
                var employeeNumber = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                var julian = _julianRepo.GetQr(code); // Ahora devuelve solo un objeto
                if (julian != null)
                {
                    _julianRepo.DeleteJulians(julian.julian_QRCode); // Se pasa el código correcto

                    var issue = new Issues
                    {
                        issues_customer = julian.julian_Customer,
                        issues_master_code = julian.julian_MasterCode,
                        issues_juliana_code = julian.julian_QRCode,
                        issues_description = "Registro eliminado",
                        issues_auditor_employee_number = "N/A",
                        issues_supervisor_employee_number = employeeNumber,
                        issues_date = DateTime.Now,
                        issues_hour = DateTime.Now.TimeOfDay
                    };

                    _historialService.AddIssue(issue);

                    return Json(new { success = true, message = "El elemento se ha eliminado exitosamente." });
                }

                return Json(new { success = false, message = "El elemento no fue encontrado." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hubo un error al eliminar el elemento: " + ex.Message });
            }
        }
        public ActionResult SearchJulian(string julianQR)
        {
            var julian = _julianRepo.GetQr(julianQR); // Devuelve un solo objeto

            if (julian == null)
            {
                return PartialView("SearchResultsPartial", new List<JuliansDTO>()); // Retorna lista vacía si no hay resultados
            }

            var data = new List<JuliansDTO>
            {
                 new JuliansDTO
                {
                    ID = julian.ID,
                    julian_QRCode = julian.julian_QRCode,
                    julian_MasterCode = julian.julian_MasterCode,
                    julian_Base = julian.julian_Base,
                    julian_Time = julian.julian_Time,
                    julian_date = julian.julian_date,
                    julian_EmployeeNumber = julian.julian_EmployeeNumber,
                    julian_PartNumber = julian.julian_PartNumber,
                    julian_Customer = julian.julian_Customer,
                }
            };

            return PartialView("SearchResultsPartial", data);
        }







        public ActionResult SearchContainer(string code)
        {
            var julian = _julianRepo.GetQr(code); // Devuelve un solo objeto

            if (julian == null)
            {
                return PartialView("SearchContainerPartial", new List<JuliansDTO>()); // Retorna lista vacía si no se encuentra el contenedor
            }

            var data = new List<JuliansDTO>
            {
                new JuliansDTO
                {
                    ID = julian.ID,
                    julian_QRCode = julian.julian_QRCode,
                    julian_MasterCode = julian.julian_MasterCode,
                    julian_Base = julian.julian_Base,
                    julian_Time = julian.julian_Time,
                    julian_date = julian.julian_date,
                    julian_EmployeeNumber = julian.julian_EmployeeNumber,
                    julian_PartNumber = julian.julian_PartNumber,
                    julian_Customer = julian.julian_Customer,
                }
            };

            return PartialView("SearchContainerPartial", data);
        }

    }
}