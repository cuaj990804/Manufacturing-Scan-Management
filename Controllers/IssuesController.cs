using CRUD_QRVALIDATE.DTO;
using CRUD_QRVALIDATE.Repository;
using CRUD_QRVALIDATE.Models;
using Microsoft.AspNetCore.Mvc;
using CRUD_QRVALIDATE.Interface;
using Microsoft.AspNetCore.Authorization;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoValidacionQR")]
    public class IssuesController : Controller
    {
        private readonly IssuesRepository _issuesrepo;
        private readonly Historial _historialService;
        public IssuesController(IssuesRepository repository, Historial historialService)
        {
            _issuesrepo = repository;
            _historialService = historialService;
        }
        public IActionResult Index()
        {
            var issues = _issuesrepo.GetIssues();
            var data = issues.Select(i => new IssuesDTO
            {
                issues_id = i.issues_id,
                issues_customer=i.issues_customer,
                issues_master_code = i.issues_master_code,
                issues_juliana_code = i.issues_juliana_code,
                issues_description = i.issues_description,
                issues_auditor_employee_number = i.issues_auditor_employee_number,
                issues_supervisor_employee_number = i.issues_supervisor_employee_number,
                issues_date = i.issues_date,
                issues_hour = i.issues_hour

            }).ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult AddIssue(Issues issue)
        {
            if (ModelState.IsValid)
            {
                _historialService.AddIssue(issue);
                return RedirectToAction("Index");
            }

            return View(issue);
        }
    }
}
