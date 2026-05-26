using CRUD_QRVALIDATE.Models;
using CRUD_QRVALIDATE.Repository;

namespace CRUD_QRVALIDATE.Interface
{
    public interface Historial
    {
        void AddIssue(Issues issue);
        
    }
    public class HistorialService : Historial
    {
        private readonly IssuesRepository _issuesRepo;

        public HistorialService(IssuesRepository issuesRepo)
        {
            _issuesRepo = issuesRepo;
        }

        public void AddIssue(Issues issue)
        {
            _issuesRepo.AddIssue(issue);
        }
    }
}
