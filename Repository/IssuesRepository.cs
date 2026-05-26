using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;

namespace CRUD_QRVALIDATE.Repository
{
    public class IssuesRepository
    {
        private readonly ContextDB _context;

        public IssuesRepository(ContextDB contexto)
        {
            _context = contexto;
        }

        public IEnumerable<Issues> GetIssues()
        {
            return _context.Issues.ToList();
        }

        public void AddIssue(Issues issue)
        {
            _context.Issues.Add(issue);
            _context.SaveChanges();
        }



    }
}
