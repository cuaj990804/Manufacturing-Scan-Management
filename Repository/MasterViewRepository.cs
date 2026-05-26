using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;

namespace CRUD_QRVALIDATE.Repository
{
    public class MasterViewRepository
    {
        private readonly ContextLabel _context;

        public MasterViewRepository(ContextLabel contexto)
        {
            _context = contexto;
        }

        public IEnumerable<MasterView> GetMaster()
        {
            return _context.masterView.ToList();
        }
    }
}
