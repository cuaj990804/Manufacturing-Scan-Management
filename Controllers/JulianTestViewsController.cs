using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;
using ClosedXML.Excel;
using CRUD_QRVALIDATE.DTO;

namespace CRUD_QRVALIDATE.Controllers
{
    public class JulianTestViewsController : Controller
    {
        private readonly ContextDB _context;

        public JulianTestViewsController(ContextDB context)
        {
            _context = context;
        }

        // GET: JulianTestViews
        public async Task<IActionResult> Index()
        {
            return View();

        }
        [HttpPost]
        public JsonResult index()
        {
            try
            {
                // Parámetros de DataTables
                int.TryParse(Request.Form["draw"].FirstOrDefault(), out int draw);
                int.TryParse(Request.Form["length"].FirstOrDefault(), out int pageSize);
                int.TryParse(Request.Form["start"].FirstOrDefault(), out int skip);

                // Filtros
                string baseFilter = Request.Form["basecode"].FirstOrDefault() ?? "";
                
                string partNumberFilter = Request.Form["partNumber"].FirstOrDefault() ?? "";
                string qrFilter = Request.Form["julianlabel"].FirstOrDefault() ?? "";
                string containerFilter = Request.Form["containerlabel"].FirstOrDefault() ?? "";
                string employeeFilter = Request.Form["employeeNumber"].FirstOrDefault() ?? "";

                // Manejo de fechas
                DateTime? startDate = DateTime.TryParse(Request.Form["startDate"].FirstOrDefault(), out var tempStart)
                    ? tempStart
                    : null;

                DateTime? endDate = DateTime.TryParse(Request.Form["endDate"].FirstOrDefault(), out var tempEnd)
                    ? tempEnd.AddDays(1).AddTicks(-1) // Incluir todo el día
                    : null;

                IQueryable<JulianTestView> query = _context.JulianTestView;

                // Aplicar filtros
                if (!string.IsNullOrEmpty(baseFilter))
                    query = query.Where(e => e.BaseCode.Contains(baseFilter));

                if (!string.IsNullOrEmpty(partNumberFilter))
                    query = query.Where(e => e.julian_PartNumber.Contains(partNumberFilter));

                if (!string.IsNullOrEmpty(qrFilter))
                    query = query.Where(e => e.JulianCode.Contains(qrFilter));

                if (!string.IsNullOrEmpty(containerFilter))
                    query = query.Where(e => e.julian_MasterCode.Contains(containerFilter));

                if (!string.IsNullOrEmpty(employeeFilter))
                    query = query.Where(e => e.julian_EmployeeNumber.Contains(employeeFilter));

                // Filtro de fechas
                if (startDate.HasValue)
                    query = query.Where(e => e.julian_Date >= startDate);

                if (endDate.HasValue)
                    query = query.Where(e => e.julian_Date <= endDate);

                // Conteos
                int totalRecords = _context.JulianTestView.Count();
                int filteredRecords = query.Count();

                // Ordenamiento y paginación
                var data = query
                    .OrderByDescending(e => e.julian_Date)
                    .ThenByDescending(e => e.julian_Time)
                    .Skip(skip)
                    .Take(pageSize)
                    .Select(e => new
                    {
                        e.BaseCode,
                        e.JulianCode,
                        e.julian_MasterCode,
                        e.julian_PartNumber,
                        e.julian_Customer,
                        e.julian_EmployeeNumber,
                        e.julian_Date,
                        e.julian_Time,
                        e.julian_Test
                    })
                    .ToList();

                return Json(new
                {
                    draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = filteredRecords,
                    data
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    draw = 0,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = new List<object>(),
                    error = ex.Message
                });
            }
        }

        // GET: JulianTestViews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var julianTestView = await _context.JulianTestView
                .FirstOrDefaultAsync(m => m.ID == id);
            if (julianTestView == null)
            {
                return NotFound();
            }

            return View(julianTestView);
        }
        [HttpGet]
        public IActionResult SaveTestExcel([FromQuery] DateTime? startDate,
                                            [FromQuery] DateTime? endDate,
                                            [FromQuery] string customer,
                                            [FromQuery] string partnumber,
                                            [FromQuery] string julianCode,
                                            [FromQuery] string baseCode,
                                            [FromQuery] string containerlabel,
                                            [FromQuery] string employeenumber,
                                            [FromQuery] string result)
        {
            try
            {
                var datos = GetRecords(startDate, endDate, customer, partnumber, julianCode, baseCode, containerlabel, employeenumber,result)
                  .Select(e => new JulianTestView
                  {
                      julian_Date = e.julian_Date,
                      julian_Customer = e.julian_Customer,
                      julian_PartNumber = e.julian_PartNumber,
                      JulianCode = e.JulianCode,
                      BaseCode = e.BaseCode,
                      julian_MasterCode = e.julian_MasterCode,
                      julian_EmployeeNumber = e.julian_EmployeeNumber,
                      julian_Test=e.julian_Test
                  }).ToList();



                // Create the workbook
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Julians Data");

                    // Agregar encabezados a las columnas
                    worksheet.Cell(1, 1).Value = "Fecha";
                    worksheet.Cell(1, 2).Value = "Cliente";
                    worksheet.Cell(1, 3).Value = "Número de Parte";
                    worksheet.Cell(1, 4).Value = "Código Juliana";
                    worksheet.Cell(1, 5).Value = "Código Base";
                    worksheet.Cell(1, 6).Value = "Código Master";
                    worksheet.Cell(1, 7).Value = "Número de Empleado";
                    worksheet.Cell(1, 8).Value = "Resultado";
                    // Ajustar el ancho de las columnas
                    worksheet.Column(1).Width = 15; // Fecha
                    worksheet.Column(2).Width = 20; // Cliente
                    worksheet.Column(3).Width = 25; // Número de Parte
                    worksheet.Column(4).Width = 30; // Código QR
                    worksheet.Column(5).Width = 30; // Código Maestro
                    worksheet.Column(6).Width = 20; // Número de Empleado
                    worksheet.Column(7).Width = 20; // Número de Empleado
                    worksheet.Column(8).Width = 20; // Número de Empleado

                    // Rellenar filas con los datos
                    for (int i = 0; i < datos.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = datos[i].julian_Date;
                        worksheet.Cell(i + 2, 2).Value = datos[i].julian_Customer;
                        worksheet.Cell(i + 2, 3).Value = datos[i].julian_PartNumber;
                        worksheet.Cell(i + 2, 4).Value = datos[i].JulianCode;
                        worksheet.Cell(i + 2, 5).Value = datos[i].BaseCode;
                        worksheet.Cell(i + 2, 6).Value = datos[i].julian_MasterCode;
                        worksheet.Cell(i + 2, 7).Value = datos[i].julian_EmployeeNumber;
                        worksheet.Cell(i + 2, 8).Value = datos[i].julian_Test;
        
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

        public List<JulianTestView> GetRecords(
            DateTime? startDate,
            DateTime? endDate,
            string customer,
            string partNumber,
            string julianCode,
            string baseCode,
            string containerLabel,
            string employeeNumber,
            string result)
        {
            // Inicia la consulta base
            IQueryable<JulianTestView> query = _context.JulianTestView;

            // Agregar condiciones dinámicas según los valores de los parámetros
            if (startDate.HasValue)
            {
                query = query.Where(e => e.julian_Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.julian_Date <= endDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(customer))
            {
                query = query.Where(e => e.julian_Customer == customer);
            }

            if (!string.IsNullOrWhiteSpace(partNumber))
            {
                query = query.Where(e => e.julian_PartNumber == partNumber);
            }

            if (!string.IsNullOrWhiteSpace(julianCode))
            {
                query = query.Where(e => e.JulianCode == julianCode);
            }
            if (!string.IsNullOrWhiteSpace(baseCode))
            {
                query = query.Where(e => e.BaseCode == baseCode);
            }
            if (!string.IsNullOrWhiteSpace(result))
            {
                query = query.Where(e => e.julian_Test == result);
            }


            if (!string.IsNullOrWhiteSpace(containerLabel))
            {
                query = query.Where(e => e.julian_MasterCode == containerLabel);
            }

            if (!string.IsNullOrWhiteSpace(employeeNumber))
            {
                query = query.Where(e => e.julian_EmployeeNumber == employeeNumber);
            }

            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }

        // GET: JulianTestViews/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: JulianTestViews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,JulianCode,BaseCode,Julian_PartNumber,Julian_Customer,Julian_EmployeeNumber,Julian_Date,Julian_Time,Julian_MasterCode,Julian_Test")] JulianTestView julianTestView)
        {
            if (ModelState.IsValid)
            {
                _context.Add(julianTestView);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(julianTestView);
        }

        // GET: JulianTestViews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var julianTestView = await _context.JulianTestView.FindAsync(id);
            if (julianTestView == null)
            {
                return NotFound();
            }
            return View(julianTestView);
        }

        // POST: JulianTestViews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,JulianCode,BaseCode,Julian_PartNumber,Julian_Customer,Julian_EmployeeNumber,Julian_Date,Julian_Time,Julian_MasterCode,Julian_Test")] JulianTestView julianTestView)
        {
            if (id != julianTestView.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(julianTestView);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JulianTestViewExists(julianTestView.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(julianTestView);
        }

        // GET: JulianTestViews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var julianTestView = await _context.JulianTestView
                .FirstOrDefaultAsync(m => m.ID == id);
            if (julianTestView == null)
            {
                return NotFound();
            }

            return View(julianTestView);
        }

        // POST: JulianTestViews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var julianTestView = await _context.JulianTestView.FindAsync(id);
            if (julianTestView != null)
            {
                _context.JulianTestView.Remove(julianTestView);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JulianTestViewExists(int id)
        {
            return _context.JulianTestView.Any(e => e.ID == id);
        }
    }
}
